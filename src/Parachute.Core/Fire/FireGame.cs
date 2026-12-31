namespace Parachute.Core;

/// <summary>
/// People jump from a burning building. Two firemen with a net have to bounce each of them three
/// times, once in each lane, to get them into the ambulance. In Game B they jump from two floors.
/// </summary>
public sealed class FireGame(FireRules rules, IJumpSchedule jumpSchedule) : ArcadeGame(rules)
{
    private readonly FireRules _rules = rules;
    private readonly List<Jumper> _jumpers = [];
    private int _ticksUntilNextJump;
    private Jump _nextJump;
    private int _nextJumperId;

    public event Action<Jumper>? JumperBounced;
    public event Action<Jumper>? JumperRescued;
    public event Action<Jumper>? JumperMissed;

    public Lane NetLane { get; private set; } = Lane.Left;
    public IReadOnlyList<Jumper> Jumpers => _jumpers;

    public void MoveNetLeft() => MoveNetTo(NetLane - 1);

    public void MoveNetRight() => MoveNetTo(NetLane + 1);

    /// <summary>How far someone is between their last bounce and their next landing, from 0 to 1.</summary>
    public double GetArcProgress(Jumper jumper) =>
        Math.Min(1, (jumper.StepsIntoArc + TickProgress) / _rules.GetArcSteps(jumper.Floor, jumper.Bounces));

    protected override void Reset()
    {
        _jumpers.Clear();
        NetLane = Lane.Left;
        QueueNextJump();
    }

    protected override void RunTick()
    {
        foreach (var jumper in _jumpers) jumper.RunTick();

        LandJumpers();
        if (Status != GameStatus.Playing) return;

        JumpWhenDue();
        if (_jumpers.Count > 0) AnnounceStep();
    }

    private void MoveNetTo(Lane lane)
    {
        if (Status == GameStatus.Playing && Enum.IsDefined(lane)) NetLane = lane;
    }

    private void LandJumpers()
    {
        var landed = _jumpers
            .Where(jumper => jumper.StepsIntoArc >= _rules.GetArcSteps(jumper.Floor, jumper.Bounces))
            .ToList();
        foreach (var jumper in landed)
        {
            if (jumper.IsHeadingForAmbulance) Rescue(jumper);
            else if (jumper.NextLane == NetLane) Bounce(jumper);
            else Miss(jumper);
        }
    }

    private void Rescue(Jumper jumper)
    {
        _jumpers.Remove(jumper);
        AddPoints(1);
        JumperRescued?.Invoke(jumper);
    }

    private void Bounce(Jumper jumper)
    {
        jumper.Bounce();
        JumperBounced?.Invoke(jumper);
    }

    private void Miss(Jumper jumper)
    {
        _jumpers.Remove(jumper);
        AddMiss();
        JumperMissed?.Invoke(jumper);
    }

    private void JumpWhenDue()
    {
        _ticksUntilNextJump--;
        if (_ticksUntilNextJump > 0) return;

        // If jumping now would be unfair, they wait at the window and try again next tick.
        var jumper = new Jumper(_nextJumperId, _nextJump.Floor);
        if (!CanNetReachEveryLandingOf(jumper)) return;

        _nextJumperId++;
        _jumpers.Add(jumper);
        QueueNextJump();
    }

    /// <summary>
    /// Everyone lands three times, so two people could easily come down together in different lanes.
    /// This keeps landings far enough apart to move the net one lane per tick.
    /// </summary>
    private bool CanNetReachEveryLandingOf(Jumper newJumper)
    {
        var otherLandings = _jumpers.SelectMany(jumper => jumper.GetLandings(_rules)).ToList();
        return newJumper.GetLandings(_rules).All(landing => otherLandings.All(other =>
            Math.Abs(other.Ticks - landing.Ticks) >= Math.Max(1, Math.Abs(other.Lane - landing.Lane))));
    }

    private void QueueNextJump()
    {
        _nextJump = jumpSchedule.GetNextJump(Mode);
        _ticksUntilNextJump = _nextJump.DelayTicks;
    }
}

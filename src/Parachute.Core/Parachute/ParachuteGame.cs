namespace Parachute.Core;

/// <summary>
/// People jump from a helicopter, and a boat has to be underneath them when they land. In Game B,
/// some of them get caught in a palm tree on the way down.
/// </summary>
public sealed class ParachuteGame(ParachuteRules rules, IDropSchedule dropSchedule) : ArcadeGame(rules)
{
    private readonly ParachuteRules _rules = rules;
    private readonly List<Parachutist> _parachutists = [];
    private int _ticksUntilNextDrop;
    private Drop _nextDrop;
    private int _nextParachutistId;

    public event Action<Parachutist>? ParachutistCaught;
    public event Action<Parachutist>? ParachutistMissed;

    public Lane BoatLane { get; private set; } = Lane.Middle;
    public IReadOnlyList<Parachutist> Parachutists => _parachutists;

    public void MoveBoatLeft() => MoveBoatTo(BoatLane - 1);

    public void MoveBoatRight() => MoveBoatTo(BoatLane + 1);

    /// <summary>How far down a parachutist is, from 0 (helicopter) to 1 (water).</summary>
    public double GetFallProgress(Parachutist parachutist)
    {
        var tickProgress = parachutist.IsSnagged ? 0 : TickProgress;
        return Math.Min(1, (parachutist.StepsFallen + tickProgress) / _rules.FallSteps);
    }

    private void MoveBoatTo(Lane lane)
    {
        if (Status == GameStatus.Playing && Enum.IsDefined(lane)) BoatLane = lane;
    }

    protected override void Reset()
    {
        _parachutists.Clear();
        BoatLane = Lane.Middle;
        QueueNextDrop();
    }

    protected override void RunTick()
    {
        foreach (var parachutist in _parachutists) parachutist.RunTick(_rules.SnagStep);

        LandParachutists();
        if (Status != GameStatus.Playing) return;

        FreeSnaggedParachutists();
        DropWhenDue();
        if (_parachutists.Count > 0) AnnounceStep();
    }

    private void LandParachutists()
    {
        var landed = _parachutists.Where(parachutist => parachutist.StepsFallen >= _rules.FallSteps).ToList();
        foreach (var parachutist in landed)
        {
            _parachutists.Remove(parachutist);
            if (parachutist.Lane == BoatLane) Catch(parachutist);
            else Miss(parachutist);
        }
    }

    private void Catch(Parachutist parachutist)
    {
        AddPoints(1);
        ParachutistCaught?.Invoke(parachutist);
    }

    private void Miss(Parachutist parachutist)
    {
        AddMiss();
        ParachutistMissed?.Invoke(parachutist);
    }

    private void FreeSnaggedParachutists()
    {
        foreach (var parachutist in _parachutists)
        {
            if (parachutist.IsReadyToDropFromTree && CanBoatReachLandingOf(parachutist)) parachutist.DropFromTree();
        }
    }

    /// <summary>
    /// Time in the tree could make two people land together, which nobody could catch if they
    /// were in different lanes. This keeps landings far enough apart to row one lane per tick,
    /// and never lets two people land on the same tick.
    /// </summary>
    private bool CanBoatReachLandingOf(Parachutist snagged) => _parachutists
        .Where(other => !other.IsSnagged)
        .All(other =>
        {
            var ticksBetweenLandings = Math.Abs(other.StepsFallen - snagged.StepsFallen);
            var lanesToRow = Math.Abs(other.Lane - snagged.Lane);
            return ticksBetweenLandings >= Math.Max(1, lanesToRow);
        });

    private void DropWhenDue()
    {
        _ticksUntilNextDrop--;
        if (_ticksUntilNextDrop > 0) return;

        // There is only room for one in the tree, so anyone else falls straight past it.
        var isTreeTaken = _parachutists.Any(other =>
            other.IsHeadingThroughTree && (other.IsSnagged || other.StepsFallen < _rules.SnagStep));
        var snagTicks = isTreeTaken ? 0 : _nextDrop.SnagTicks;

        _parachutists.Add(new Parachutist(_nextParachutistId++, _nextDrop.Lane, snagTicks));
        QueueNextDrop();
    }

    private void QueueNextDrop()
    {
        _nextDrop = dropSchedule.GetNextDrop(Mode);
        _ticksUntilNextDrop = _nextDrop.DelayTicks;
    }
}

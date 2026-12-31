namespace Parachute.Core;

/// <summary>
/// The whole game, with no knowledge of graphics. Like the original, the rules only change
/// once per tick. <see cref="GetFallProgress"/> fills in the time between ticks, which lets a
/// renderer show smooth movement on top of stepped rules.
/// </summary>
public sealed class ParachuteGame(GameRules rules, IDropSchedule dropSchedule)
{
    private readonly List<Parachutist> _parachutists = [];
    private double _secondsIntoTick;
    private int _ticksUntilNextDrop;
    private Drop _nextDrop;
    private int _nextParachutistId;

    /// <summary>Raised on every tick that leaves someone in the air. The original beeps on each one.</summary>
    public event Action? StepTaken;

    public event Action<Parachutist>? ParachutistCaught;
    public event Action<Parachutist>? ParachutistMissed;
    public event Action? GameEnded;

    public GameStatus Status { get; private set; } = GameStatus.ReadyToStart;
    public GameMode Mode { get; private set; } = GameMode.GameA;
    public Difficulty Difficulty { get; private set; } = Difficulty.Normal;
    public int Score { get; private set; }
    public int Misses { get; private set; }
    public Lane BoatLane { get; private set; } = Lane.Middle;
    public IReadOnlyList<Parachutist> Parachutists => _parachutists;

    private double TickSeconds => rules.GetTickSeconds(Score, Difficulty);

    public void Start(GameMode mode, Difficulty difficulty = Difficulty.Normal)
    {
        Mode = mode;
        Difficulty = difficulty;
        _parachutists.Clear();
        _secondsIntoTick = 0;
        Score = 0;
        Misses = 0;
        BoatLane = Lane.Middle;
        Status = GameStatus.Playing;
        QueueNextDrop();
    }

    public void MoveBoatLeft() => MoveBoatTo(BoatLane - 1);

    public void MoveBoatRight() => MoveBoatTo(BoatLane + 1);

    /// <summary>Call once per frame. Runs however many ticks are due, which is usually none.</summary>
    public void Advance(double elapsedSeconds)
    {
        if (Status != GameStatus.Playing) return;

        _secondsIntoTick += elapsedSeconds;
        while (Status == GameStatus.Playing && _secondsIntoTick >= TickSeconds)
        {
            _secondsIntoTick -= TickSeconds;
            RunTick();
        }
    }

    /// <summary>How far down a parachutist is, from 0 (helicopter) to 1 (water).</summary>
    public double GetFallProgress(Parachutist parachutist)
    {
        var tickProgress = parachutist.IsSnagged
            ? 0
            : Math.Min(1, _secondsIntoTick / TickSeconds);
        return Math.Min(1, (parachutist.StepsFallen + tickProgress) / rules.FallSteps);
    }

    private void MoveBoatTo(Lane lane)
    {
        if (Status == GameStatus.Playing && Enum.IsDefined(lane)) BoatLane = lane;
    }

    private void RunTick()
    {
        foreach (var parachutist in _parachutists) parachutist.RunTick(rules.SnagStep);

        LandParachutists();
        if (Status != GameStatus.Playing) return;

        FreeSnaggedParachutists();
        DropWhenDue();
        if (_parachutists.Count > 0) StepTaken?.Invoke();
    }

    private void LandParachutists()
    {
        var landed = _parachutists.Where(parachutist => parachutist.StepsFallen >= rules.FallSteps).ToList();
        foreach (var parachutist in landed)
        {
            _parachutists.Remove(parachutist);
            if (parachutist.Lane == BoatLane) Catch(parachutist);
            else Miss(parachutist);
        }
    }

    private void Catch(Parachutist parachutist)
    {
        Score++;
        if (rules.ScoresThatClearMisses.Contains(Score)) Misses = 0;
        ParachutistCaught?.Invoke(parachutist);
    }

    private void Miss(Parachutist parachutist)
    {
        Misses++;
        if (Misses >= rules.MaxMisses) Status = GameStatus.GameOver;
        ParachutistMissed?.Invoke(parachutist);
        if (Status == GameStatus.GameOver) GameEnded?.Invoke();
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
            other.IsHeadingThroughTree && (other.IsSnagged || other.StepsFallen < rules.SnagStep));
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

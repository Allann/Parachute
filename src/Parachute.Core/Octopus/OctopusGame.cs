namespace Parachute.Core;

/// <summary>
/// Three divers take turns to swim from their boat to a treasure chest and back, past the tentacles
/// of an octopus. Filling the bag again and again scores more, but means staying in reach for longer.
/// Game B is the same but faster.
/// </summary>
public sealed class OctopusGame(OctopusRules rules, ITentacleSchedule tentacleSchedule) : ArcadeGame(rules)
{
    private readonly OctopusRules _rules = rules;
    private readonly List<Tentacle> _tentacles = [];
    private int _ticksUntilNextDiver;
    private int _grabTicksLeft;
    private int _ticksIntoRound;

    public event Action? TreasureGrabbed;
    public event Action? TreasureReturned;

    /// <summary>Raised before the next diver takes over, so it says where this one was caught.</summary>
    public event Action<DiverSpot>? DiverCaught;

    public DiverSpot DiverSpot { get; private set; } = DiverSpot.Boat;

    /// <summary>How many times this diver has filled the bag since leaving the boat.</summary>
    public int TreasureCarried { get; private set; }

    /// <summary>False for a moment after someone is caught.</summary>
    public bool IsDiverReady => _ticksUntilNextDiver == 0;

    public bool IsGrabbing => _grabTicksLeft > 0;

    /// <summary>How many more divers are waiting in the boat.</summary>
    public int DiversWaiting => Math.Max(0, _rules.MaxMisses - Misses - 1);

    public IReadOnlyList<Tentacle> Tentacles => _tentacles;

    /// <summary>Swims one spot towards the treasure, or starts to fill the bag if already there.</summary>
    public void MoveRight()
    {
        if (!CanMove) return;

        if (DiverSpot == DiverSpot.Treasure) StartGrabbing();
        else MoveTo(DiverSpot + 1);
    }

    /// <summary>Swims one spot towards the boat. Letting go of a half-filled bag is allowed.</summary>
    public void MoveLeft()
    {
        if (!CanMove || DiverSpot == DiverSpot.Boat) return;

        _grabTicksLeft = 0;
        MoveTo(DiverSpot - 1);
        if (DiverSpot == DiverSpot.Boat && TreasureCarried > 0) ReturnTreasure();
    }

    private bool CanMove => Status == GameStatus.Playing && IsDiverReady;

    protected override void Reset()
    {
        _tentacles.Clear();
        _tentacles.AddRange(_rules.Tentacles.Select(paths => new Tentacle(paths)));
        _ticksUntilNextDiver = 0;
        _ticksIntoRound = 0;
        SendNextDiver();
    }

    protected override void RunTick()
    {
        if (!IsDiverReady)
        {
            // The octopus has its hands full, so the tentacles stay where they are.
            _ticksUntilNextDiver--;
            return;
        }

        var move = tentacleSchedule.GetNextMove(_tentacles.Count);
        _tentacles[move.Tentacle].Move(move.Path);
        CatchDiverInReach();
        if (!CanMove) return;

        KeepGrabbing();
        AnnounceRound();
    }

    private void MoveTo(DiverSpot spot)
    {
        DiverSpot = spot;
        CatchDiverInReach();
    }

    private void CatchDiverInReach()
    {
        if (_tentacles.All(tentacle => tentacle.Threatens != DiverSpot)) return;

        var spot = DiverSpot;
        _ticksUntilNextDiver = _rules.CaughtTicks;
        SendNextDiver();
        AddMiss();
        DiverCaught?.Invoke(spot);
    }

    private void SendNextDiver()
    {
        DiverSpot = DiverSpot.Boat;
        TreasureCarried = 0;
        _grabTicksLeft = 0;
    }

    private void StartGrabbing()
    {
        if (!IsGrabbing) _grabTicksLeft = _rules.GrabTicks;
    }

    private void KeepGrabbing()
    {
        if (!IsGrabbing) return;

        _grabTicksLeft--;
        if (IsGrabbing) return;

        TreasureCarried++;
        AddPoints(_rules.PointsPerGrab);
        TreasureGrabbed?.Invoke();
    }

    private void ReturnTreasure()
    {
        TreasureCarried = 0;
        AddPoints(_rules.PointsForReturning);
        TreasureReturned?.Invoke();
    }

    /// <summary>Ticks are short in this game, so it beeps once per round of tentacles instead of every time.</summary>
    private void AnnounceRound()
    {
        _ticksIntoRound = (_ticksIntoRound + 1) % _tentacles.Count;
        if (_ticksIntoRound == 0) AnnounceStep();
    }
}

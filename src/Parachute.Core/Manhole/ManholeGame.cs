namespace Parachute.Core;

/// <summary>
/// People walk along two roads with two holes in each, and there is only one manhole cover. It has to
/// be under each of them as they cross. In Game B the roads are much busier.
/// </summary>
public sealed class ManholeGame(ManholeRules rules, IWalkerSchedule walkerSchedule) : ArcadeGame(rules)
{
    private readonly ManholeRules _rules = rules;
    private readonly List<Walker> _walkers = [];
    private int _ticksUntilNextArrival;
    private Arrival _nextArrival;
    private int _nextWalkerId;

    public event Action<Walker>? WalkerCrossed;
    public event Action<Walker>? WalkerFell;

    public Hole CoveredHole { get; private set; } = Hole.UpperLeft;
    public IReadOnlyList<Walker> Walkers => _walkers;

    /// <summary>How far through their current step a walker is, from 0 to 1. Everyone walks in time.</summary>
    public double StepProgress => TickProgress;

    public void Cover(Hole hole)
    {
        if (Status == GameStatus.Playing) CoveredHole = hole;
    }

    protected override void Reset()
    {
        _walkers.Clear();
        CoveredHole = Hole.UpperLeft;
        QueueNextArrival();
    }

    protected override void RunTick()
    {
        foreach (var walker in _walkers) walker.RunTick();

        _walkers.RemoveAll(walker => walker.StepsWalked >= _rules.WalkSteps);
        CrossHoles();
        if (Status != GameStatus.Playing) return;

        ArriveWhenDue();
        if (_walkers.Count > 0) AnnounceStep();
    }

    private void CrossHoles()
    {
        foreach (var walker in _walkers.ToList())
        {
            if (walker.GetHoleUnderfoot(_rules) is not { } hole) continue;

            if (hole == CoveredHole) Cross(walker);
            else Fall(walker);
        }
    }

    private void Cross(Walker walker)
    {
        AddPoints(1);
        WalkerCrossed?.Invoke(walker);
    }

    private void Fall(Walker walker)
    {
        _walkers.Remove(walker);
        AddMiss();
        WalkerFell?.Invoke(walker);
    }

    private void ArriveWhenDue()
    {
        _ticksUntilNextArrival--;
        if (_ticksUntilNextArrival > 0) return;

        // If arriving now would be unfair, they wait out of sight and try again next tick.
        var walker = new Walker(_nextWalkerId, _nextArrival.Road);
        if (!CanCoverEveryCrossingOf(walker)) return;

        _nextWalkerId++;
        _walkers.Add(walker);
        QueueNextArrival();
    }

    /// <summary>One cover can't be in two places, so this keeps crossings apart on both roads.</summary>
    private bool CanCoverEveryCrossingOf(Walker newWalker)
    {
        var minTicks = _rules.GetMinTicksBetweenCrossings(Mode);
        var otherCrossings = _walkers.SelectMany(walker => walker.GetTicksUntilCrossings(_rules)).ToList();
        return newWalker.GetTicksUntilCrossings(_rules).All(crossing =>
            otherCrossings.All(other => Math.Abs(other - crossing) >= minTicks));
    }

    private void QueueNextArrival()
    {
        _nextArrival = walkerSchedule.GetNextArrival(Mode);
        _ticksUntilNextArrival = _nextArrival.DelayTicks;
    }
}

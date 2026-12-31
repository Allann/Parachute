namespace Parachute.Core;

/// <param name="Lane">Where the parachutist will come down.</param>
/// <param name="DelayTicks">Ticks to wait after the previous drop. Must be at least 1.</param>
/// <param name="SnagTicks">Shortest time to hang in the palm tree. Zero means missing the tree.</param>
public readonly record struct Drop(Lane Lane, int DelayTicks, int SnagTicks = 0);

/// <summary>Decides who jumps next. Tests swap in a fixed list so that they are predictable.</summary>
public interface IDropSchedule
{
    Drop GetNextDrop(GameMode mode);
}

public sealed class RandomDropSchedule(Random random) : IDropSchedule
{
    // Everyone falls at the same speed, so this gap is also the time the player
    // has to row between two landings.
    private const int ShortestDelayTicks = 2;
    private const int LongestDelayTicks = 4;

    private const int MaxConsecutiveDropsInLane = 3;

    private const double SnagChance = 0.5;
    private const int ShortestSnagTicks = 3;
    private const int LongestSnagTicks = 9;

    private static readonly Lane[] Lanes = Enum.GetValues<Lane>();

    private Lane _previousLane;
    private int _consecutiveDropsInLane;

    public Drop GetNextDrop(GameMode mode)
    {
        var lane = PickLane();
        var delayTicks = random.Next(ShortestDelayTicks, LongestDelayTicks + 1);

        // The palm tree only reaches over the right lane.
        var isSnagged = mode == GameMode.GameB && lane == Lane.Right && random.NextDouble() < SnagChance;
        var snagTicks = isSnagged ? random.Next(ShortestSnagTicks, LongestSnagTicks + 1) : 0;

        return new Drop(lane, delayTicks, snagTicks);
    }

    private Lane PickLane()
    {
        var allowedLanes = _consecutiveDropsInLane >= MaxConsecutiveDropsInLane
            ? Lanes.Where(lane => lane != _previousLane).ToArray()
            : Lanes;
        var nextLane = allowedLanes[random.Next(allowedLanes.Length)];

        _consecutiveDropsInLane = nextLane == _previousLane ? _consecutiveDropsInLane + 1 : 1;
        _previousLane = nextLane;
        return nextLane;
    }
}

namespace Parachute.Core;

/// <param name="Road">Which road to walk along.</param>
/// <param name="DelayTicks">Ticks to wait after the previous person. Must be at least 1.</param>
public readonly record struct Arrival(Road Road, int DelayTicks);

/// <summary>Decides who walks by next. Tests swap in a fixed list so that they are predictable.</summary>
public interface IWalkerSchedule
{
    Arrival GetNextArrival(GameMode mode);
}

public sealed class RandomWalkerSchedule(Random random) : IWalkerSchedule
{
    private const int ShortestDelayTicks = 5;
    private const int LongestDelayTicks = 8;

    private const int GameBShortestDelayTicks = 2;
    private const int GameBLongestDelayTicks = 5;

    private static readonly Road[] Roads = Enum.GetValues<Road>();

    public Arrival GetNextArrival(GameMode mode)
    {
        var road = Roads[random.Next(Roads.Length)];
        var delayTicks = mode == GameMode.GameB
            ? random.Next(GameBShortestDelayTicks, GameBLongestDelayTicks + 1)
            : random.Next(ShortestDelayTicks, LongestDelayTicks + 1);

        return new Arrival(road, delayTicks);
    }
}

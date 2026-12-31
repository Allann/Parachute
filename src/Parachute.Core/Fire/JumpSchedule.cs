namespace Parachute.Core;

/// <param name="Floor">Which window to jump from.</param>
/// <param name="DelayTicks">Ticks to wait after the previous jump. Must be at least 1.</param>
public readonly record struct Jump(Floor Floor, int DelayTicks);

/// <summary>Decides who jumps next. Tests swap in a fixed list so that they are predictable.</summary>
public interface IJumpSchedule
{
    Jump GetNextJump(GameMode mode);
}

public sealed class RandomJumpSchedule(Random random) : IJumpSchedule
{
    private const int ShortestDelayTicks = 6;
    private const int LongestDelayTicks = 9;

    private const int GameBShortestDelayTicks = 4;
    private const int GameBLongestDelayTicks = 7;
    private const double LowerFloorChance = 0.5;

    public Jump GetNextJump(GameMode mode)
    {
        if (mode == GameMode.GameA) return new Jump(Floor.Top, random.Next(ShortestDelayTicks, LongestDelayTicks + 1));

        var floor = random.NextDouble() < LowerFloorChance ? Floor.Lower : Floor.Top;
        return new Jump(floor, random.Next(GameBShortestDelayTicks, GameBLongestDelayTicks + 1));
    }
}

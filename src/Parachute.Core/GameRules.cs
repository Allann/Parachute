namespace Parachute.Core;

/// <summary>Every number that affects difficulty, in one place so it is easy to tune.</summary>
public sealed record GameRules
{
    /// <summary>How many ticks a parachutist takes to fall from the helicopter to the water.</summary>
    public int FallSteps { get; init; } = 8;

    /// <summary>In Game B, how many steps into the fall the palm tree is.</summary>
    public int SnagStep { get; init; } = 4;

    public int MaxMisses { get; init; } = 3;

    /// <summary>Reaching one of these scores wipes the misses, as a reward.</summary>
    public IReadOnlySet<int> ScoresThatClearMisses { get; init; } = new HashSet<int> { 200, 500 };

    public double StartingTickSeconds { get; init; } = 0.55;
    public double FastestTickSeconds { get; init; } = 0.22;
    public double TickSecondsRemovedPerPoint { get; init; } = 0.004;

    /// <summary>Ticks get shorter as the score rises, so everything speeds up together.</summary>
    public double GetTickSeconds(int score) =>
        Math.Max(FastestTickSeconds, StartingTickSeconds - score * TickSecondsRemovedPerPoint);
}

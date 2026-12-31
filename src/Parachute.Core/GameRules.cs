namespace Parachute.Core;

/// <summary>
/// The numbers that affect difficulty in every game. Each game adds its own and changes these
/// defaults in its own rules, such as <see cref="FireRules"/>.
/// </summary>
public record GameRules
{
    public int MaxMisses { get; init; } = 3;

    /// <summary>Reaching one of these scores wipes the misses, as a reward.</summary>
    public IReadOnlySet<int> ScoresThatClearMisses { get; init; } = new HashSet<int> { 200, 500 };

    public double StartingTickSeconds { get; init; } = 0.55;
    public double FastestTickSeconds { get; init; } = 0.22;
    public double TickSecondsRemovedPerPoint { get; init; } = 0.004;

    /// <summary>How many times faster Game B is. Most games make it harder in some other way.</summary>
    public double GameBSpeedup { get; init; } = 1;

    /// <summary>
    /// How many times slower kids mode is. At 2.5, its top speed is about the speed a normal game starts at.
    /// </summary>
    public double KidsSlowdown { get; init; } = 2.5;

    /// <summary>Ticks get shorter as the score rises, so everything speeds up together.</summary>
    public double GetTickSeconds(int score, GameMode mode, Difficulty difficulty)
    {
        var normalSeconds = Math.Max(FastestTickSeconds, StartingTickSeconds - score * TickSecondsRemovedPerPoint);
        var modeSeconds = mode == GameMode.GameB ? normalSeconds / GameBSpeedup : normalSeconds;
        return difficulty == Difficulty.Kids ? modeSeconds * KidsSlowdown : modeSeconds;
    }
}

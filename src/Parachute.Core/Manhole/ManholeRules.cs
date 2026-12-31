namespace Parachute.Core;

public sealed record ManholeRules : GameRules
{
    public ManholeRules()
    {
        StartingTickSeconds = 0.45;
        TickSecondsRemovedPerPoint = 0.002;
        ScoresThatClearMisses = new HashSet<int> { 300 };
    }

    /// <summary>How many ticks it takes to walk the whole road.</summary>
    public int WalkSteps { get; init; } = 12;

    /// <summary>How many steps along the road each hole is, in the order that a walker meets them.</summary>
    public IReadOnlyList<int> HoleSteps { get; init; } = [4, 8];

    /// <summary>The shortest time in which the player can be asked to cover two holes.</summary>
    public int MinTicksBetweenCrossings { get; init; } = 2;

    public int GameBMinTicksBetweenCrossings { get; init; } = 1;

    public int GetMinTicksBetweenCrossings(GameMode mode) =>
        mode == GameMode.GameB ? GameBMinTicksBetweenCrossings : MinTicksBetweenCrossings;
}

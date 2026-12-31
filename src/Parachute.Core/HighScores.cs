namespace Parachute.Core;

/// <summary>One kind of game that has its own best score.</summary>
public readonly record struct GameChoice(GameTitle Title, GameMode Mode, Difficulty Difficulty)
{
    public static IEnumerable<GameChoice> All =>
        from title in Enum.GetValues<GameTitle>()
        from mode in Enum.GetValues<GameMode>()
        from difficulty in Enum.GetValues<Difficulty>()
        select new GameChoice(title, mode, difficulty);
}

/// <summary>The best score for each <see cref="GameChoice"/>. Knows nothing about where scores are saved.</summary>
public sealed class HighScores
{
    private readonly Dictionary<GameChoice, int> _bestScores = [];

    public int GetBest(GameChoice choice) => _bestScores.GetValueOrDefault(choice);

    /// <summary>Records the score if it is a new best.</summary>
    /// <returns>True if it was.</returns>
    public bool TryBeat(GameChoice choice, int score)
    {
        if (score <= GetBest(choice)) return false;

        _bestScores[choice] = score;
        return true;
    }
}

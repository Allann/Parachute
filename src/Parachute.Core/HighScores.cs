namespace Parachute.Core;

/// <summary>The best score for each game mode at each difficulty. Knows nothing about where scores are saved.</summary>
public sealed class HighScores
{
    private readonly Dictionary<(GameMode, Difficulty), int> _bestScores = [];

    public int GetBest(GameMode mode, Difficulty difficulty) =>
        _bestScores.GetValueOrDefault((mode, difficulty));

    /// <summary>Records the score if it is a new best.</summary>
    /// <returns>True if it was.</returns>
    public bool TryBeat(GameMode mode, Difficulty difficulty, int score)
    {
        if (score <= GetBest(mode, difficulty)) return false;

        _bestScores[(mode, difficulty)] = score;
        return true;
    }
}

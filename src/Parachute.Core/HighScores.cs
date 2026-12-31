namespace Parachute.Core;

/// <summary>The best score for each game mode. Knows nothing about where scores are saved.</summary>
public sealed class HighScores
{
    private readonly Dictionary<GameMode, int> _bestScores = [];

    public int GetBest(GameMode mode) => _bestScores.GetValueOrDefault(mode);

    /// <summary>Records the score if it is a new best.</summary>
    /// <returns>True if it was.</returns>
    public bool TryBeat(GameMode mode, int score)
    {
        if (score <= GetBest(mode)) return false;

        _bestScores[mode] = score;
        return true;
    }
}

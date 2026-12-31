using Godot;
using Parachute.Core;

namespace Parachute.Game;

/// <summary>Keeps high scores in a small text file in the player's own app data folder.</summary>
public static class HighScoreStorage
{
    // Godot maps user:// to %APPDATA%\Godot\app_userdata\Parachute on Windows.
    private const string FilePath = "user://high_scores.cfg";

    public static HighScores Load()
    {
        var highScores = new HighScores();
        if (!Godot.FileAccess.FileExists(FilePath)) return highScores;

        var file = new ConfigFile();
        var error = file.Load(FilePath);
        if (error != Error.Ok)
        {
            GD.PushWarning($"Could not read high scores, so starting from zero: {error}");
            return highScores;
        }

        foreach (var (mode, difficulty) in GetEveryKindOfGame())
        {
            var best = file.GetValue(GetSection(difficulty), mode.ToString(), 0).AsInt32();
            highScores.TryBeat(mode, difficulty, best);
        }

        return highScores;
    }

    public static void Save(HighScores highScores)
    {
        var file = new ConfigFile();
        foreach (var (mode, difficulty) in GetEveryKindOfGame())
        {
            file.SetValue(GetSection(difficulty), mode.ToString(), highScores.GetBest(mode, difficulty));
        }

        var error = file.Save(FilePath);
        if (error != Error.Ok) GD.PushWarning($"Could not save high scores: {error}");
    }

    private static IEnumerable<(GameMode Mode, Difficulty Difficulty)> GetEveryKindOfGame() =>
        from mode in Enum.GetValues<GameMode>()
        from difficulty in Enum.GetValues<Difficulty>()
        select (mode, difficulty);

    // Normal scores keep the section name from before kids mode existed, so that they still load.
    private static string GetSection(Difficulty difficulty) => difficulty == Difficulty.Kids ? "best_kids" : "best";
}

using Godot;
using Parachute.Core;

namespace Parachute.Game;

/// <summary>Keeps high scores in a small text file in the player's own app data folder.</summary>
public static class HighScoreStorage
{
    // Godot maps user:// to %APPDATA%\Godot\app_userdata\Parachute on Windows.
    private const string FilePath = "user://high_scores.cfg";
    private const string Section = "best";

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

        foreach (var mode in Enum.GetValues<GameMode>())
        {
            highScores.TryBeat(mode, file.GetValue(Section, mode.ToString(), 0).AsInt32());
        }

        return highScores;
    }

    public static void Save(HighScores highScores)
    {
        var file = new ConfigFile();
        foreach (var mode in Enum.GetValues<GameMode>())
        {
            file.SetValue(Section, mode.ToString(), highScores.GetBest(mode));
        }

        var error = file.Save(FilePath);
        if (error != Error.Ok) GD.PushWarning($"Could not save high scores: {error}");
    }
}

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

        foreach (var choice in GameChoice.All)
        {
            var best = file.GetValue(GetSection(choice), choice.Mode.ToString(), 0).AsInt32();
            highScores.TryBeat(choice, best);
        }

        return highScores;
    }

    public static void Save(HighScores highScores)
    {
        var file = new ConfigFile();
        foreach (var choice in GameChoice.All)
        {
            file.SetValue(GetSection(choice), choice.Mode.ToString(), highScores.GetBest(choice));
        }

        var error = file.Save(FilePath);
        if (error != Error.Ok) GD.PushWarning($"Could not save high scores: {error}");
    }

    // Parachute keeps the section names from when it was the only game, so that old scores still load.
    private static string GetSection(GameChoice choice)
    {
        var section = choice.Difficulty == Difficulty.Kids ? "best_kids" : "best";
        return choice.Title == GameTitle.Parachute ? section : $"{choice.Title}_{section}";
    }
}

using Godot;
using Parachute.Core;

namespace Parachute.Game;

/// <summary>The text on top of every game.</summary>
public partial class Hud : CanvasLayer
{
    [Export] public required Label ScoreLabel { get; set; }
    [Export] public required Label MissesLabel { get; set; }
    [Export] public required Label ModeLabel { get; set; }
    [Export] public required Label MessageLabel { get; set; }

    /// <summary>Darkens the game behind the message, so that it is easy to read.</summary>
    [Export] public required Control MessageShade { get; set; }

    public void ShowGame(ArcadeGame game, int best, bool isNewBest)
    {
        ScoreLabel.Text = game.Score.ToString();
        MissesLabel.Text = game.Misses == 0 ? "" : $"MISS  {string.Join(' ', Enumerable.Repeat("X", game.Misses))}";
        ModeLabel.Text = $"{GetDifficultyPrefix(game.Difficulty)}{GetModeName(game.Mode)}   BEST {best}";
        MessageShade.Visible = game.Status == GameStatus.GameOver;
        MessageLabel.Text = game.Status == GameStatus.GameOver ? GetGameOverMessage(game.Score, isNewBest) : "";
    }

    private static string GetGameOverMessage(int score, bool isNewBest) =>
        $"{(isNewBest ? "NEW HIGH SCORE!" : "GAME OVER")}\nYou scored {score}\nSpace to play again\nEsc to choose another game";

    private static string GetDifficultyPrefix(Difficulty difficulty) => difficulty == Difficulty.Kids ? "KIDS   " : "";

    private static string GetModeName(GameMode mode) => mode == GameMode.GameB ? "GAME B" : "GAME A";
}

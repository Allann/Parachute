using Godot;
using Parachute.Core;

namespace Parachute.Game;

public partial class Hud : CanvasLayer
{
    [Export] public required Label ScoreLabel { get; set; }
    [Export] public required Label MissesLabel { get; set; }
    [Export] public required Label ModeLabel { get; set; }
    [Export] public required Label MessageLabel { get; set; }

    public void ShowGame(ParachuteGame game, HighScores highScores, bool isNewBest)
    {
        ScoreLabel.Text = game.Score.ToString();
        MissesLabel.Text = game.Misses == 0 ? "" : $"MISS  {string.Join(' ', Enumerable.Repeat("X", game.Misses))}";
        ModeLabel.Text = game.Status == GameStatus.ReadyToStart
            ? $"BEST   A {highScores.GetBest(GameMode.GameA)}   B {highScores.GetBest(GameMode.GameB)}"
            : $"{GetModeName(game.Mode)}   BEST {highScores.GetBest(game.Mode)}";
        MessageLabel.Text = GetMessage(game, isNewBest);
    }

    private static string GetMessage(ParachuteGame game, bool isNewBest) =>
        game.Status switch
        {
            GameStatus.ReadyToStart => "PARACHUTE\nPress 1 for Game A, or 2 for Game B\nLeft / Right to row\nEsc to quit",
            GameStatus.GameOver => $"{(isNewBest ? "NEW HIGH SCORE!" : "GAME OVER")}\nYou saved {game.Score}\nSpace to play again\n1 for Game A, 2 for Game B\nEsc to quit",
            _ => "",
        };

    private static string GetModeName(GameMode mode) => mode == GameMode.GameB ? "GAME B" : "GAME A";
}

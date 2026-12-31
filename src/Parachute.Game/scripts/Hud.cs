using Godot;
using Parachute.Core;

namespace Parachute.Game;

public partial class Hud : CanvasLayer
{
    [Export] public required Label ScoreLabel { get; set; }
    [Export] public required Label MissesLabel { get; set; }
    [Export] public required Label ModeLabel { get; set; }
    [Export] public required Label MessageLabel { get; set; }

    public void ShowGame(ParachuteGame game, HighScores highScores, bool isNewBest, Difficulty difficulty)
    {
        ScoreLabel.Text = game.Score.ToString();
        MissesLabel.Text = game.Misses == 0 ? "" : $"MISS  {string.Join(' ', Enumerable.Repeat("X", game.Misses))}";
        ModeLabel.Text = GetDifficultyPrefix(difficulty) + (game.Status == GameStatus.ReadyToStart
            ? $"BEST   A {highScores.GetBest(GameMode.GameA, difficulty)}   B {highScores.GetBest(GameMode.GameB, difficulty)}"
            : $"{GetModeName(game.Mode)}   BEST {highScores.GetBest(game.Mode, difficulty)}");
        MessageLabel.Text = GetMessage(game, isNewBest, GetDifficultyHint(difficulty));
    }

    private static string GetMessage(ParachuteGame game, bool isNewBest, string difficultyHint) =>
        game.Status switch
        {
            GameStatus.ReadyToStart => $"PARACHUTE\nPress 1 for Game A, or 2 for Game B\nLeft / Right to row\n{difficultyHint}\nEsc to quit",
            GameStatus.GameOver => $"{(isNewBest ? "NEW HIGH SCORE!" : "GAME OVER")}\nYou saved {game.Score}\nSpace to play again\n1 for Game A, 2 for Game B\n{difficultyHint}\nEsc to quit",
            _ => "",
        };

    private static string GetDifficultyPrefix(Difficulty difficulty) => difficulty == Difficulty.Kids ? "KIDS   " : "";

    private static string GetDifficultyHint(Difficulty difficulty) =>
        $"Kids mode is {(difficulty == Difficulty.Kids ? "ON" : "OFF")}, press K to change";

    private static string GetModeName(GameMode mode) => mode == GameMode.GameB ? "GAME B" : "GAME A";
}

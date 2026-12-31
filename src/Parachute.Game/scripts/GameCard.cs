using Godot;
using Parachute.Core;

namespace Parachute.Game;

/// <summary>One game on the title screen. Looks pressed in while it is the chosen one.</summary>
public partial class GameCard : Button
{
    [Export] public required TextureRect Picture { get; set; }
    [Export] public required Label NameLabel { get; set; }
    [Export] public required Label GoalLabel { get; set; }
    [Export] public required Label BestLabel { get; set; }

    public void ShowGame(GameInfo game)
    {
        Picture.Texture = GD.Load<Texture2D>(game.PicturePath);
        NameLabel.Text = game.Name;
        GoalLabel.Text = game.Goal;
    }

    public void ShowBest(int gameA, int gameB) => BestLabel.Text = $"BEST   A {gameA}   B {gameB}";
}

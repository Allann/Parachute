using Godot;
using Parachute.Core;

namespace Parachute.Game;

/// <summary>
/// The root of every game's scene. Handles what they all share: starting, ending, the score display
/// and the best scores. Each game adds its own controls and shows its own characters. Views pass
/// key presses to the game and show whatever it says. They contain no rules of their own.
/// </summary>
public abstract partial class GameView : Node3D
{
    private readonly HighScores _highScores = HighScoreStorage.Load();
    private bool _isNewBest;

    // [Export] makes these show up in the editor's Inspector, a little like dependency injection.
    [Export] public required Hud Hud { get; set; }
    [Export] public required SoundEffects Sounds { get; set; }

    protected abstract GameTitle Title { get; }
    protected abstract ArcadeGame CurrentGame { get; }

    private GameChoice Choice => new(Title, CurrentGame.Mode, CurrentGame.Difficulty);

    /// <summary>Godot calls this once, when the scene has loaded.</summary>
    public override void _Ready()
    {
        CurrentGame.StepTaken += Sounds.PlayStep;
        CurrentGame.GameEnded += EndGame;
        StartGame();
    }

    /// <summary>Godot calls this for every key press that nothing else has handled.</summary>
    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("go_back")) GetTree().ChangeSceneToFile(TitleScreen.ScenePath);
        else if (@event.IsActionPressed("toggle_mute")) SoundEffects.ToggleMute();
        else if (CurrentGame.Status == GameStatus.Playing) HandleControls(@event);
        else if (@event.IsActionPressed("play_again")) StartGame();
    }

    /// <summary>Godot calls this every frame. <paramref name="delta"/> is the seconds since the last one.</summary>
    public override void _Process(double delta)
    {
        CurrentGame.Advance(delta);
        ShowCharacters();
        Hud.ShowGame(CurrentGame, _highScores.GetBest(Choice), _isNewBest);
    }

    /// <summary>Only called while a game is being played.</summary>
    protected abstract void HandleControls(InputEvent @event);

    /// <summary>Called every frame, to put everyone where the game says they are.</summary>
    protected abstract void ShowCharacters();

    /// <summary>Removes anyone left over from the last game.</summary>
    protected abstract void ClearCharacters();

    private void StartGame()
    {
        ClearCharacters();
        _isNewBest = false;
        CurrentGame.Start(GameSession.Mode, GameSession.Difficulty);
    }

    private void EndGame()
    {
        Sounds.PlayGameOver();
        _isNewBest = _highScores.TryBeat(Choice, CurrentGame.Score);
        if (_isNewBest) HighScoreStorage.Save(_highScores);
    }
}

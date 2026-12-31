using Godot;
using Parachute.Core;

namespace Parachute.Game;

/// <summary>
/// The root of the main scene. Passes key presses to the game, then shows whatever the game
/// says. It contains no rules of its own.
/// </summary>
public partial class GameView : Node3D
{
    private readonly ParachuteGame _game = new(new GameRules(), new RandomDropSchedule(Random.Shared));
    private readonly Dictionary<int, ParachutistView> _parachutistViews = [];
    private readonly HighScores _highScores = HighScoreStorage.Load();
    private bool _isNewBest;
    private Difficulty _chosenDifficulty = Difficulty.Normal;

    // [Export] makes these show up in the editor's Inspector, a little like dependency injection.
    [Export] public required PackedScene ParachutistScene { get; set; }
    [Export] public required PackedScene SharkScene { get; set; }
    [Export] public required BoatView Boat { get; set; }
    [Export] public required Hud Hud { get; set; }
    [Export] public required SoundEffects Sounds { get; set; }

    /// <summary>One curve per lane, in the same order as <see cref="Lane"/>. Drag their points in the editor.</summary>
    [Export] public required Godot.Collections.Array<Path3D> FallPaths { get; set; }

    /// <summary>The way down for anyone who gets caught in the palm tree.</summary>
    [Export] public required Path3D TreePath { get; set; }

    /// <summary>The beaches that people swim to in kids mode. Drag them in the editor.</summary>
    [Export] public required Godot.Collections.Array<Node3D> Beaches { get; set; }

    /// <summary>Godot calls this once, when the scene has loaded.</summary>
    public override void _Ready()
    {
        _game.ParachutistCaught += ShowCatch;
        _game.ParachutistMissed += ShowMiss;
        _game.StepTaken += Sounds.PlayStep;
        _game.GameEnded += EndGame;
    }

    /// <summary>Godot calls this for every key press that nothing else has handled.</summary>
    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("quit_game")) GetTree().Quit();
        else if (@event.IsActionPressed("toggle_mute")) Sounds.ToggleMute();
        else if (_game.Status == GameStatus.Playing) RowBoat(@event);
        else UseMenu(@event);
    }

    /// <summary>Godot calls this every frame. <paramref name="delta"/> is the seconds since the last one.</summary>
    public override void _Process(double delta)
    {
        _game.Advance(delta);

        Boat.RowTo(Stage.GetLaneX(_game.BoatLane));
        ShowParachutists();
        Hud.ShowGame(_game, _highScores, _isNewBest, _chosenDifficulty);
    }

    private void RowBoat(InputEvent @event)
    {
        if (@event.IsActionPressed("move_left")) _game.MoveBoatLeft();
        else if (@event.IsActionPressed("move_right")) _game.MoveBoatRight();
    }

    private void UseMenu(InputEvent @event)
    {
        if (@event.IsActionPressed("toggle_kids_mode")) ToggleKidsMode();
        else StartChosenGame(@event);
    }

    private void ToggleKidsMode() =>
        _chosenDifficulty = _chosenDifficulty == Difficulty.Kids ? Difficulty.Normal : Difficulty.Kids;

    private void StartChosenGame(InputEvent @event)
    {
        if (@event.IsActionPressed("start_game_a")) StartGame(GameMode.GameA);
        else if (@event.IsActionPressed("start_game_b")) StartGame(GameMode.GameB);
        else if (@event.IsActionPressed("play_again")) StartGame(_game.Mode);
    }

    private void StartGame(GameMode mode)
    {
        foreach (var view in _parachutistViews.Values) view.QueueFree();
        _parachutistViews.Clear();
        _isNewBest = false;
        _game.Start(mode, _chosenDifficulty);
    }

    private void EndGame()
    {
        Sounds.PlayGameOver();
        _isNewBest = _highScores.TryBeat(_game.Mode, _game.Difficulty, _game.Score);
        if (_isNewBest) HighScoreStorage.Save(_highScores);
    }

    private void ShowParachutists()
    {
        foreach (var parachutist in _game.Parachutists)
        {
            if (!_parachutistViews.TryGetValue(parachutist.Id, out var view))
            {
                view = ParachutistScene.Instantiate<ParachutistView>();
                _parachutistViews.Add(parachutist.Id, view);
                AddChild(view);
                view.PrepareToFall(parachutist.IsHeadingThroughTree);
            }

            ShowFall(view, parachutist);
        }
    }

    private void ShowFall(ParachutistView view, Parachutist parachutist)
    {
        var progress = (float)_game.GetFallProgress(parachutist);
        var path = parachutist.IsHeadingThroughTree ? TreePath : FallPaths[(int)parachutist.Lane];
        var curve = path.Curve;

        // The curve has a point for each step, so progress moves from point to point at an even pace.
        view.ShowFall(curve.Samplef(progress * (curve.PointCount - 1)), progress, parachutist.IsSnagged);
    }

    private void ShowCatch(Parachutist parachutist)
    {
        Sounds.PlayCatch();
        Boat.Hop();
        if (_parachutistViews.Remove(parachutist.Id, out var view)) view.LandIn(Boat);
    }

    private void ShowMiss(Parachutist parachutist)
    {
        Sounds.PlayMiss();
        if (!_parachutistViews.Remove(parachutist.Id, out var view)) return;

        view.SplashDown();
        if (_game.Difficulty == Difficulty.Kids) view.SwimAshore(GetNearestBeach(view.Position));
        else SendShark(view);
    }

    private Vector3 GetNearestBeach(Vector3 swimmer) =>
        Beaches.Select(beach => beach.Position).MinBy(swimmer.DistanceSquaredTo);

    private void SendShark(ParachutistView swimmer)
    {
        var shark = SharkScene.Instantiate<SharkView>();
        AddChild(shark);
        shark.Chase(swimmer);
    }
}

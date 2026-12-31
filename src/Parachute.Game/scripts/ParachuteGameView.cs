using Godot;
using Parachute.Core;

namespace Parachute.Game;

public partial class ParachuteGameView : GameView
{
    private readonly ParachuteGame _game = new(new ParachuteRules(), new RandomDropSchedule(Random.Shared));
    private readonly Dictionary<int, ParachutistView> _parachutistViews = [];

    [Export] public required PackedScene ParachutistScene { get; set; }
    [Export] public required PackedScene SharkScene { get; set; }
    [Export] public required BoatView Boat { get; set; }

    /// <summary>One curve per lane, in the same order as <see cref="Lane"/>. Drag their points in the editor.</summary>
    [Export] public required Godot.Collections.Array<Path3D> FallPaths { get; set; }

    /// <summary>The way down for anyone who gets caught in the palm tree.</summary>
    [Export] public required Path3D TreePath { get; set; }

    /// <summary>The beaches that people swim to in kids mode. Drag them in the editor.</summary>
    [Export] public required Godot.Collections.Array<Node3D> Beaches { get; set; }

    protected override GameTitle Title => GameTitle.Parachute;
    protected override ArcadeGame CurrentGame => _game;

    public override void _Ready()
    {
        _game.ParachutistCaught += ShowCatch;
        _game.ParachutistMissed += ShowMiss;
        base._Ready();
    }

    protected override void HandleControls(InputEvent @event)
    {
        if (@event.IsActionPressed("move_left")) _game.MoveBoatLeft();
        else if (@event.IsActionPressed("move_right")) _game.MoveBoatRight();
    }

    protected override void ClearCharacters()
    {
        foreach (var view in _parachutistViews.Values) view.QueueFree();
        _parachutistViews.Clear();
    }

    protected override void ShowCharacters()
    {
        Boat.RowTo(Stage.GetLaneX(_game.BoatLane));
        ShowParachutists();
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

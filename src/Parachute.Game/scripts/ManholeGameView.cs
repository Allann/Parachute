using Godot;
using Parachute.Core;

namespace Parachute.Game;

public partial class ManholeGameView : GameView
{
    /// <summary>How far people walk in one tick.</summary>
    public const float StepLength = 2.2f;

    private const float OffScreenX = 12.5f;
    private const float WaterDepthBelowRoad = 2.1f;

    private readonly ManholeRules _rules = new();
    private readonly ManholeGame _game;
    private readonly Dictionary<int, WalkerView> _walkerViews = [];

    public ManholeGameView() => _game = new ManholeGame(_rules, new RandomWalkerSchedule(Random.Shared));

    [Export] public required PackedScene WalkerScene { get; set; }
    [Export] public required CoverView Cover { get; set; }

    /// <summary>The middle of each hole at road level, in the same order as <see cref="Hole"/>.</summary>
    [Export] public required Godot.Collections.Array<Node3D> Holes { get; set; }

    protected override GameTitle Title => GameTitle.Manhole;
    protected override ArcadeGame CurrentGame => _game;

    public override void _Ready()
    {
        _game.WalkerCrossed += ShowCrossing;
        _game.WalkerFell += ShowFall;
        base._Ready();
    }

    protected override void HandleControls(InputEvent @event)
    {
        if (@event.IsActionPressed("cover_upper_left")) _game.Cover(Hole.UpperLeft);
        else if (@event.IsActionPressed("cover_upper_right")) _game.Cover(Hole.UpperRight);
        else if (@event.IsActionPressed("cover_lower_left")) _game.Cover(Hole.LowerLeft);
        else if (@event.IsActionPressed("cover_lower_right")) _game.Cover(Hole.LowerRight);
    }

    protected override void ClearCharacters()
    {
        foreach (var view in _walkerViews.Values) view.QueueFree();
        _walkerViews.Clear();
    }

    protected override void ShowCharacters()
    {
        Cover.DashTo(Holes[(int)_game.CoveredHole].Position);
        RemoveWalkersWhoHaveLeft();
        foreach (var walker in _game.Walkers)
        {
            if (!_walkerViews.TryGetValue(walker.Id, out var view))
            {
                view = WalkerScene.Instantiate<WalkerView>();
                _walkerViews.Add(walker.Id, view);
                AddChild(view);
                view.Face(GetDirection(walker.Road));
            }

            view.ShowWalk(GetPositionOnRoad(walker));
        }
    }

    private void RemoveWalkersWhoHaveLeft()
    {
        var idsOnRoads = _game.Walkers.Select(walker => walker.Id).ToHashSet();
        foreach (var id in _walkerViews.Keys.Where(id => !idsOnRoads.Contains(id)).ToList())
        {
            _walkerViews.Remove(id, out var view);
            view?.QueueFree();
        }
    }

    private static float GetDirection(Road road) => road == Road.Upper ? 1 : -1;

    private float GetRoadY(Road road) => Holes[(int)(road == Road.Upper ? Hole.UpperLeft : Hole.LowerLeft)].Position.Y;

    /// <summary>
    /// One even speed all the way, because easing any step looks like a stutter. They reach the middle
    /// of a hole exactly on the tick that checks the cover.
    /// </summary>
    private Vector3 GetPositionOnRoad(Walker walker)
    {
        var stepsFromMiddle = walker.StepsWalked + (float)_game.StepProgress - _rules.WalkSteps / 2f;
        return new Vector3(stepsFromMiddle * StepLength * GetDirection(walker.Road), GetRoadY(walker.Road), 0);
    }

    private void ShowCrossing(Walker walker)
    {
        Sounds.PlayCatch();
        Cover.Dip();
    }

    private void ShowFall(Walker walker)
    {
        Sounds.PlayMiss();
        if (!_walkerViews.Remove(walker.Id, out var view)) return;

        // The last frame may have been a little short of the hole.
        view.ShowWalk(GetPositionOnRoad(walker));
        var roadY = GetRoadY(walker.Road);
        var waterY = roadY - WaterDepthBelowRoad;
        if (_game.Difficulty == Difficulty.Kids) view.FallAndClimbOut(waterY, roadY, OffScreenX * GetDirection(walker.Road));
        else view.FallAndSink(waterY);
    }
}

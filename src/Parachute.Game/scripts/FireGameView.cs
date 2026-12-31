using Godot;
using Parachute.Core;

namespace Parachute.Game;

public partial class FireGameView : GameView
{
    private const float ExitX = 14;

    // How high each arc rises above a straight line, in units: the first fall, then the three bounces.
    // Later ones are lower because they are quicker.
    private static readonly float[] ArcHeights = [1.5f, 5, 3.2f, 2.2f];

    private readonly FireGame _game = new(new FireRules(), new RandomJumpSchedule(Random.Shared));
    private readonly Dictionary<int, JumperView> _jumperViews = [];

    [Export] public required PackedScene JumperScene { get; set; }
    [Export] public required NetView Net { get; set; }
    [Export] public required AmbulanceView Ambulance { get; set; }

    /// <summary>Where people jump from, in the same order as <see cref="Floor"/>. Drag them in the editor.</summary>
    [Export] public required Godot.Collections.Array<Node3D> Ledges { get; set; }

    /// <summary>Where people land in the net. Only the height matters.</summary>
    [Export] public required Node3D NetLanding { get; set; }

    [Export] public required Node3D AmbulanceLanding { get; set; }

    protected override GameTitle Title => GameTitle.Fire;
    protected override ArcadeGame CurrentGame => _game;

    public override void _Ready()
    {
        _game.JumperBounced += ShowBounce;
        _game.JumperRescued += ShowRescue;
        _game.JumperMissed += ShowMiss;
        base._Ready();
    }

    protected override void HandleControls(InputEvent @event)
    {
        if (@event.IsActionPressed("move_left")) _game.MoveNetLeft();
        else if (@event.IsActionPressed("move_right")) _game.MoveNetRight();
    }

    protected override void ClearCharacters()
    {
        foreach (var view in _jumperViews.Values) view.QueueFree();
        _jumperViews.Clear();
    }

    protected override void ShowCharacters()
    {
        Net.RunTo(Stage.GetLaneX(_game.NetLane));
        foreach (var jumper in _game.Jumpers)
        {
            if (!_jumperViews.TryGetValue(jumper.Id, out var view))
            {
                view = JumperScene.Instantiate<JumperView>();
                _jumperViews.Add(jumper.Id, view);
                AddChild(view);
            }

            var progress = (float)_game.GetArcProgress(jumper);
            view.ShowArc(GetPositionInArc(jumper, progress), progress);
        }
    }

    private Vector3 GetPositionInArc(Jumper jumper, float progress)
    {
        var start = jumper.Bounces == 0 ? Ledges[(int)jumper.Floor].Position : GetNetLanding(jumper.NextLane - 1);
        var end = jumper.IsHeadingForAmbulance ? AmbulanceLanding.Position : GetNetLanding(jumper.NextLane);
        var rise = ArcHeights[jumper.Bounces] * 4 * progress * (1 - progress);
        return start.Lerp(end, progress) + Vector3.Up * rise;
    }

    private Vector3 GetNetLanding(Lane lane) => NetLanding.Position with { X = Stage.GetLaneX(lane) };

    private void ShowBounce(Jumper jumper)
    {
        Sounds.PlayBounce();
        Net.Dip();
    }

    private void ShowRescue(Jumper jumper)
    {
        Sounds.PlayCatch();
        Ambulance.Welcome();
        if (_jumperViews.Remove(jumper.Id, out var view)) view.ClimbInto(Ambulance);
    }

    private void ShowMiss(Jumper jumper)
    {
        Sounds.PlayMiss();
        if (!_jumperViews.Remove(jumper.Id, out var view)) return;

        if (_game.Difficulty == Difficulty.Kids) view.RunAway(ExitX);
        else view.BecomeAngel();
    }
}

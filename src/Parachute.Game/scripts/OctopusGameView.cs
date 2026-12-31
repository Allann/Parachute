using Godot;
using Parachute.Core;

namespace Parachute.Game;

public partial class OctopusGameView : GameView
{
    private const double DraggingSeconds = 1.4;
    private const float AboveScreenY = 12;

    private readonly OctopusRules _rules = new();
    private readonly OctopusGame _game;

    public OctopusGameView() => _game = new OctopusGame(_rules, new RandomTentacleSchedule(Random.Shared));

    /// <summary>Used for divers who are caught, while the next one gets ready.</summary>
    [Export] public required PackedScene DiverScene { get; set; }

    [Export] public required DiverView Diver { get; set; }
    [Export] public required OctopusView Octopus { get; set; }

    /// <summary>One for each <see cref="DiverSpot"/>, in the same order. Drag them in the editor.</summary>
    [Export] public required Godot.Collections.Array<Node3D> Spots { get; set; }

    [Export] public required Godot.Collections.Array<Node3D> WaitingDivers { get; set; }

    protected override GameTitle Title => GameTitle.Octopus;
    protected override ArcadeGame CurrentGame => _game;

    public override void _Ready()
    {
        _game.TreasureGrabbed += Sounds.PlayBounce;
        _game.TreasureReturned += Sounds.PlayCatch;
        _game.DiverCaught += ShowCaught;
        base._Ready();
    }

    protected override void HandleControls(InputEvent @event)
    {
        if (@event.IsActionPressed("move_left")) _game.MoveLeft();
        else if (@event.IsActionPressed("move_right")) _game.MoveRight();
    }

    protected override void ClearCharacters() => Diver.AppearAt(GetPosition(DiverSpot.Boat));

    protected override void ShowCharacters()
    {
        ShowDiver();
        for (var i = 0; i < WaitingDivers.Count; i++) WaitingDivers[i].Visible = i < _game.DiversWaiting;
        for (var i = 0; i < _game.Tentacles.Count; i++)
        {
            var tentacle = _game.Tentacles[i];
            Octopus.ShowTentacle(i, tentacle, _rules.Tentacles[i][tentacle.PathIndex].Segments);
        }
    }

    private void ShowDiver()
    {
        Diver.Visible = _game.IsDiverReady && _game.Status == GameStatus.Playing;
        Diver.SwimTo(GetPosition(_game.DiverSpot));
        Diver.Carry(_game.TreasureCarried);
        if (_game.IsGrabbing) Diver.Scoop();
        else Diver.StandUp();
    }

    private Vector3 GetPosition(DiverSpot spot) => Spots[(int)spot].Position;

    private void ShowCaught(DiverSpot spot)
    {
        Sounds.PlayMiss();
        Octopus.Gloat();

        var caughtDiver = DiverScene.Instantiate<DiverView>();
        AddChild(caughtDiver);
        caughtDiver.AppearAt(GetPosition(spot));
        if (_game.Difficulty == Difficulty.Kids) caughtDiver.FloatAway(AboveScreenY);
        else caughtDiver.GetDraggedTo(Octopus.Mouth.GlobalPosition, DraggingSeconds);

        Diver.AppearAt(GetPosition(DiverSpot.Boat));
    }
}

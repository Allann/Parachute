using Godot;
using Parachute.Core;

namespace Parachute.Game;

public partial class OctopusView : Node3D
{
    private const float BobSize = 0.1f;
    private const float BobSpeed = 1.6f;

    private Vector3 _restingPosition;
    private double _secondsBobbing;

    [Export] public required Node3D Head { get; set; }

    /// <summary>In the same order as in the rules, from left to right.</summary>
    [Export] public required Godot.Collections.Array<TentacleView> Tentacles { get; set; }

    /// <summary>These only sway. They never reach for anyone.</summary>
    [Export] public required Godot.Collections.Array<TentacleView> RestingTentacles { get; set; }

    /// <summary>Where it holds a diver it has caught.</summary>
    [Export] public required Node3D Mouth { get; set; }

    public override void _Ready()
    {
        _restingPosition = Head.Position;
        foreach (var tentacle in RestingTentacles) tentacle.StretchTo(0, 1);
    }

    public override void _Process(double delta)
    {
        _secondsBobbing += delta;
        Head.Position = _restingPosition + Vector3.Up * BobSize * Mathf.Sin((float)_secondsBobbing * BobSpeed);
    }

    public void ShowTentacle(int index, Tentacle tentacle, int segmentsInPath) =>
        Tentacles[index].StretchTo(tentacle.PathIndex, tentacle.SegmentsOut / (float)segmentsInPath);

    /// <summary>Puffs up its head, very pleased with itself.</summary>
    public void Gloat()
    {
        var tween = CreateTween();
        tween.TweenProperty(Head, "scale", new Vector3(1.12f, 1.12f, 1.12f), 0.15);
        tween.TweenProperty(Head, "scale", Vector3.One, 0.5).SetTrans(Tween.TransitionType.Elastic).SetEase(Tween.EaseType.Out);
    }
}

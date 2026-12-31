using Godot;

namespace Parachute.Game;

public partial class SharkView : Node3D
{
    private const float DivingDepth = -4;
    private const float OpenJawRadians = 0.45f;

    [Export] public required Node3D UpperJaw { get; set; }
    [Export] public required Node3D LowerJaw { get; set; }

    /// <summary>Circles in from the right with only its fins showing, then leaps, bites and dives.</summary>
    public void Chase(Node3D swimmer)
    {
        var target = swimmer.Position with { Y = 0 };
        Position = target + new Vector3(8, 0, 1);

        // A tween animates properties over time. Its steps run one after another,
        // except where Parallel() says to run alongside the step before.
        var tween = CreateTween();
        tween.TweenProperty(this, "position", target + new Vector3(3.2f, 0, 0.6f), 0.9);

        tween.TweenProperty(this, "position", target + new Vector3(1.6f, 1.1f, 0.3f), 0.25);
        tween.Parallel().TweenProperty(UpperJaw, "rotation:z", -OpenJawRadians, 0.2);
        tween.Parallel().TweenProperty(LowerJaw, "rotation:z", OpenJawRadians, 0.2);

        tween.TweenProperty(this, "position", target + new Vector3(-0.5f, DivingDepth, 0), 0.5);
        tween.Parallel().TweenProperty(this, "rotation:z", 0.7f, 0.4);
        tween.Parallel().TweenProperty(UpperJaw, "rotation:z", 0, 0.1);
        tween.Parallel().TweenProperty(LowerJaw, "rotation:z", 0, 0.1);
        tween.Parallel().TweenProperty(swimmer, "position:y", DivingDepth, 0.4);

        tween.TweenCallback(Callable.From(swimmer.QueueFree));
        tween.TweenCallback(Callable.From(QueueFree));
    }
}

using Godot;

namespace Parachute.Game;

public partial class WalkerView : Node3D
{
    // Two paces per tick, so that a foot lands on every beep.
    private const float PaceLength = ManholeGameView.StepLength / Mathf.Tau;

    private const float FallSeconds = 0.35f;
    private const float RunningSpeed = 6;

    // Closer to the camera than the walls, to get back out of the hole and past other people.
    private const float InFrontOfWallZ = 1.9f;

    private WalkCycle? _limbs;
    private bool _isRunning;

    [Export] public required Node3D Figure { get; set; }

    /// <summary>Hidden until needed.</summary>
    [Export] public required Node3D RubberRing { get; set; }

    public override void _Ready() => _limbs = new WalkCycle(Figure);

    public override void _Process(double delta)
    {
        if (_isRunning) SwingLimbs(0.9f);
    }

    /// <summary>The figure looks to the right, so mirror it to walk left.</summary>
    public void Face(float direction) => Scale = new Vector3(direction, 1, 1);

    public void ShowWalk(Vector3 position)
    {
        Position = position;
        SwingLimbs(0.6f);
    }

    /// <summary>Drops into the water, waves for help and sinks.</summary>
    public void FallAndSink(float waterY)
    {
        var tween = FallInto(waterY);
        tween.TweenProperty(this, "position:y", waterY - 0.6f, 0.4);
        tween.TweenProperty(this, "position:y", waterY - 0.4f, 0.3);
        tween.TweenProperty(this, "scale:y", 0.01f, 0.5);
        tween.TweenCallback(Callable.From(QueueFree));
    }

    /// <summary>For kids mode. Bobs about in a rubber ring, then hops out and runs off.</summary>
    public void FallAndClimbOut(float waterY, float roadY, float exitX)
    {
        var tween = FallInto(waterY);
        tween.Parallel().TweenCallback(Callable.From(RubberRing.Show));
        for (var bob = 0; bob < 2; bob++)
        {
            tween.TweenProperty(this, "position:y", waterY - 0.3f, 0.25);
            tween.TweenProperty(this, "position:y", waterY - 0.5f, 0.25);
        }

        tween.TweenProperty(this, "position:z", InFrontOfWallZ, 0.15);
        tween.TweenProperty(this, "position:y", roadY + 0.7f, 0.3).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
        tween.TweenCallback(Callable.From(RubberRing.Hide));
        tween.TweenProperty(this, "position:y", roadY, 0.15);
        tween.TweenCallback(Callable.From(() => _isRunning = true));
        tween.TweenProperty(this, "position:x", exitX, Mathf.Abs(exitX - Position.X) / RunningSpeed);
        tween.TweenCallback(Callable.From(QueueFree));
    }

    private Tween FallInto(float waterY)
    {
        _limbs?.SwingLegs(1, 0.6f);
        _limbs?.RaiseArms(2.6f);
        var tween = CreateTween();
        tween.TweenProperty(this, "position:y", waterY - 0.5f, FallSeconds)
            .SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
        return tween;
    }

    private void SwingLimbs(float stride)
    {
        // The figure is mirrored when walking left, so distance has to count up either way.
        // The quarter turn has the legs furthest apart, with a foot landing, on the tick.
        var phase = Position.X * Scale.X / PaceLength + Mathf.Pi / 2;
        _limbs?.SwingLegs(phase, stride);
        _limbs?.SwingArms(phase, stride);
    }
}

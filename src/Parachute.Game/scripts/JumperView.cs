using Godot;

namespace Parachute.Game;

public partial class JumperView : Node3D
{
    private const float FlailsPerArc = 3;
    private const float LyingHeight = 0.35f;
    private const float SittingHeight = 0.75f;
    private const float RunningHeight = 1.05f;
    private const float RunningSpeed = 6;
    private const float PaceLength = 0.4f;

    // Closer to the camera than the firemen, who carry on running past.
    private const float InFrontOfNetZ = 2;

    private WalkCycle? _limbs;
    private bool _isRunning;

    /// <summary>Turns the figure around its middle.</summary>
    [Export] public required Node3D Pivot { get; set; }
    [Export] public required Node3D Figure { get; set; }

    /// <summary>Halo and wings, hidden until needed.</summary>
    [Export] public required Node3D AngelParts { get; set; }

    public override void _Ready() => _limbs = new WalkCycle(Figure);

    public override void _Process(double delta)
    {
        if (!_isRunning) return;

        _limbs?.SwingLegs(Position.X / PaceLength, 0.9f);
        _limbs?.SwingArms(Position.X / PaceLength, 0.9f);
    }

    /// <summary>One somersault for each arc, so they are always the right way up when they land.</summary>
    public void ShowArc(Vector3 position, float progress)
    {
        Position = position;
        Pivot.Rotation = new Vector3(0, 0, -Mathf.Tau * Mathf.SmoothStep(0.1f, 0.9f, progress));

        var flail = progress * FlailsPerArc * Mathf.Tau;
        _limbs?.SwingLegs(flail, 0.7f);
        _limbs?.RaiseArms(2.1f + 0.5f * Mathf.Sin(flail));
    }

    /// <summary>Drops through the open roof, out of sight.</summary>
    public void ClimbInto(Node3D ambulance)
    {
        Pivot.Rotation = Vector3.Zero;
        var tween = CreateTween();
        tween.TweenProperty(this, "position:y", ambulance.Position.Y + 1, 0.2);
        tween.TweenCallback(Callable.From(QueueFree));
    }

    /// <summary>Hits the ground, then floats away as an angel.</summary>
    public void BecomeAngel()
    {
        Position = new Vector3(Position.X, LyingHeight, InFrontOfNetZ);
        Pivot.Rotation = new Vector3(0, 0, Mathf.Pi / 2);
        _limbs?.SwingLegs(0, 0);

        var tween = CreateTween();
        tween.TweenInterval(0.8);
        tween.TweenCallback(Callable.From(AngelParts.Show));
        tween.TweenProperty(Pivot, "rotation:z", 0, 0.3);
        tween.Parallel().TweenProperty(this, "position:y", 2, 0.5);
        tween.TweenProperty(this, "position:y", 13, 3).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
        tween.TweenCallback(Callable.From(QueueFree));
    }

    /// <summary>For kids mode. Lands on their bottom, bounces, then gets up and runs off.</summary>
    public void RunAway(float exitX)
    {
        Position = new Vector3(Position.X, SittingHeight, InFrontOfNetZ);
        Pivot.Rotation = new Vector3(0, 0, 0.3f);
        _limbs?.RaiseArms(1.2f);

        var tween = CreateTween();
        foreach (var bounceHeight in new[] { 0.9f, 0.4f })
        {
            tween.TweenProperty(this, "position:y", SittingHeight + bounceHeight, 0.18).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
            tween.TweenProperty(this, "position:y", SittingHeight, 0.18).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
        }

        tween.TweenProperty(this, "position:y", RunningHeight, 0.2).SetDelay(0.3);
        tween.Parallel().TweenProperty(Pivot, "rotation:z", -0.15f, 0.2);
        tween.TweenCallback(Callable.From(() => _isRunning = true));
        tween.TweenProperty(this, "position:x", exitX, Mathf.Abs(exitX - Position.X) / RunningSpeed);
        tween.TweenCallback(Callable.From(QueueFree));
    }
}

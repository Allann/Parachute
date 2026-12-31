using Godot;

namespace Parachute.Game;

/// <summary>The sewer worker, who holds the only manhole cover above their head.</summary>
public partial class CoverView : Node3D
{
    private const float MovingSpeed = 24;
    private const float DipDepth = 0.18f;

    private Vector3 _target;

    /// <summary>The worker and the cover, which move together.</summary>
    [Export] public required Node3D Body { get; set; }

    public override void _Ready() => _target = Position;

    /// <summary>The rules move the cover instantly. This makes it dash there instead.</summary>
    public void DashTo(Vector3 holdingSpot) => _target = holdingSpot;

    /// <summary>Sags for a moment under someone's weight.</summary>
    public void Dip()
    {
        var tween = CreateTween();
        tween.TweenProperty(Body, "position:y", -DipDepth, 0.05);
        tween.TweenProperty(Body, "position:y", 0, 0.2);
    }

    public override void _Process(double delta)
    {
        // Covers the same share of the remaining distance per second at any frame rate.
        var glideShare = 1 - Mathf.Exp(-MovingSpeed * (float)delta);
        Position = Position.Lerp(_target, glideShare);
    }
}

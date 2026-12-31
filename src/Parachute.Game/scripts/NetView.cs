using Godot;

namespace Parachute.Game;

/// <summary>Two firemen carrying a net.</summary>
public partial class NetView : Node3D
{
    private const float RunningSpeed = 18;
    private const float PaceLength = 0.35f;
    private const float LongestStride = 0.8f;
    private const float DipDepth = 0.45f;

    private WalkCycle? _leftWalk;
    private WalkCycle? _rightWalk;
    private float _targetX;
    private float _restingNetHeight;

    [Export] public required Node3D LeftFireman { get; set; }
    [Export] public required Node3D RightFireman { get; set; }
    [Export] public required Node3D Net { get; set; }

    public override void _Ready()
    {
        _leftWalk = new WalkCycle(LeftFireman);
        _rightWalk = new WalkCycle(RightFireman);
        _targetX = Position.X;
        _restingNetHeight = Net.Position.Y;
    }

    /// <summary>The rules move the net instantly. This makes the firemen run there instead.</summary>
    public void RunTo(float x) => _targetX = x;

    public void Dip()
    {
        var tween = CreateTween();
        tween.TweenProperty(Net, "position:y", _restingNetHeight - DipDepth, 0.06);
        tween.TweenProperty(Net, "position:y", _restingNetHeight, 0.35)
            .SetTrans(Tween.TransitionType.Elastic).SetEase(Tween.EaseType.Out);
    }

    public override void _Process(double delta)
    {
        // Covers the same share of the remaining distance per second at any frame rate.
        var glideShare = 1 - Mathf.Exp(-RunningSpeed * (float)delta);
        Position = Position with { X = Mathf.Lerp(Position.X, _targetX, glideShare) };

        var stride = Mathf.Min(LongestStride, Mathf.Abs(_targetX - Position.X));
        _leftWalk?.SwingLegs(Position.X / PaceLength, stride);

        // This one is mirrored, so his legs have to go the other way around.
        _rightWalk?.SwingLegs(-Position.X / PaceLength, stride);
    }
}

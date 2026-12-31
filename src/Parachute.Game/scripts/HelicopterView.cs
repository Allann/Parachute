using Godot;

namespace Parachute.Game;

public partial class HelicopterView : Node3D
{
    private const float RotorRadiansPerSecond = 22;

    private float _restingHeight;
    private double _secondsHovering;

    [Export] public required Node3D FrontRotor { get; set; }
    [Export] public required Node3D RearRotor { get; set; }

    public override void _Ready() => _restingHeight = Position.Y;

    public override void _Process(double delta)
    {
        _secondsHovering += delta;
        FrontRotor.RotateY(RotorRadiansPerSecond * (float)delta);
        RearRotor.RotateY(-RotorRadiansPerSecond * (float)delta);
        Position = Position with { Y = _restingHeight + 0.1f * Mathf.Sin((float)_secondsHovering * 1.5f) };
    }
}

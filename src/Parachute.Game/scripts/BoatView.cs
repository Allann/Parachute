using Godot;

namespace Parachute.Game;

public partial class BoatView : Node3D
{
    private const float RowingSpeed = 16;
    private const float HopHeight = 0.35f;
    private const float HopSeconds = 0.25f;

    private float _targetX;
    private float _hopSecondsLeft;
    private double _secondsAfloat;

    [Export] public required AnimationPlayer Animations { get; set; }

    public override void _Ready() => Animations.Play("Idle");

    /// <summary>The rules move the boat instantly. This makes it glide there instead.</summary>
    public void RowTo(float x)
    {
        if (Mathf.IsEqualApprox(x, _targetX)) return;

        _targetX = x;
        Animations.Stop();
        Animations.Play("Row");
        Animations.Queue("Idle");
    }

    public void Hop() => _hopSecondsLeft = HopSeconds;

    public override void _Process(double delta)
    {
        _secondsAfloat += delta;
        _hopSecondsLeft = Mathf.Max(0, _hopSecondsLeft - (float)delta);

        // Covers the same share of the remaining distance per second at any frame rate.
        var glideShare = 1 - Mathf.Exp(-RowingSpeed * (float)delta);
        var x = Mathf.Lerp(Position.X, _targetX, glideShare);
        var bob = 0.06f * Mathf.Sin((float)_secondsAfloat * 2.2f);
        var hop = HopHeight * Mathf.Sin(Mathf.Pi * _hopSecondsLeft / HopSeconds);

        Position = new Vector3(x, bob + hop, 0);
        Rotation = new Vector3(0, 0, 0.03f * Mathf.Sin((float)_secondsAfloat * 1.7f));

        // The boat may still be gliding into place after a late catch. Closing the gap at the same
        // rate makes it slide in underneath people, instead of pushing them along.
        foreach (var passenger in GetChildren().OfType<ParachutistView>()) passenger.MoveTowardsLandingSpot(glideShare);
    }
}

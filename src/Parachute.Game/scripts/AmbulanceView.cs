using Godot;

namespace Parachute.Game;

public partial class AmbulanceView : Node3D
{
    private const double FlashSeconds = 1.2;
    private const double SecondsPerFlash = 0.15;

    private double _flashSecondsLeft;

    /// <summary>The siren while it is lit. It covers the unlit one.</summary>
    [Export] public required Node3D LitSiren { get; set; }

    /// <summary>Bounces on its springs and flashes the siren.</summary>
    public void Welcome()
    {
        _flashSecondsLeft = FlashSeconds;
        var tween = CreateTween();
        tween.TweenProperty(this, "scale", new Vector3(1.04f, 0.92f, 1), 0.08).SetDelay(0.1);
        tween.TweenProperty(this, "scale", Vector3.One, 0.4)
            .SetTrans(Tween.TransitionType.Elastic).SetEase(Tween.EaseType.Out);
    }

    public override void _Process(double delta)
    {
        _flashSecondsLeft = Math.Max(0, _flashSecondsLeft - delta);
        LitSiren.Visible = (int)Math.Ceiling(_flashSecondsLeft / SecondsPerFlash) % 2 == 1;
    }
}

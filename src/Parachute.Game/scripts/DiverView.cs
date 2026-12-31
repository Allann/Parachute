using Godot;

namespace Parachute.Game;

public partial class DiverView : Node3D
{
    private const float SwimmingSpeed = 14;
    private const float PaceLength = 0.35f;
    private const float LongestStride = 0.9f;
    private const float SmallestBag = 0.7f;
    private const float BiggestBag = 1.6f;
    private const float BagGrowth = 0.15f;
    private const float FlailSpeed = 14;

    private WalkCycle? _limbs;
    private Vector3 _target;
    private float _facing = 1;
    private bool _isFlailing;
    private double _secondsUnderWater;

    [Export] public required Node3D Figure { get; set; }

    /// <summary>The treasure on their back. Hidden while empty.</summary>
    [Export] public required Node3D Bag { get; set; }

    /// <summary>Hidden until needed.</summary>
    [Export] public required Node3D Bubble { get; set; }

    public override void _Ready()
    {
        _limbs = new WalkCycle(Figure);
        _target = Position;
    }

    public override void _Process(double delta)
    {
        _secondsUnderWater += delta;
        if (_isFlailing) Flail();
        else Swim((float)delta);
    }

    /// <summary>The rules move the diver instantly. This makes them swim there instead.</summary>
    public void SwimTo(Vector3 spot)
    {
        if (spot.IsEqualApprox(_target)) return;

        _facing = spot.X < _target.X ? -1 : 1;
        _target = spot;
    }

    /// <summary>Starts again somewhere else, without swimming there.</summary>
    public void AppearAt(Vector3 spot)
    {
        Position = spot;
        _target = spot;
        _facing = 1;
    }

    /// <summary>The more treasure, the bigger the bag.</summary>
    public void Carry(int treasure)
    {
        Bag.Visible = treasure > 0;
        Bag.Scale = Vector3.One * Mathf.Min(BiggestBag, SmallestBag + BagGrowth * treasure);
    }

    /// <summary>Leans into the chest and scoops.</summary>
    public void Scoop() => Figure.Rotation = new Vector3(0, 0, -0.55f + 0.2f * Mathf.Sin((float)_secondsUnderWater * 18));

    public void StandUp() => Figure.Rotation = Vector3.Zero;

    /// <summary>Gets pulled up to the octopus, struggles, and is gone.</summary>
    public void GetDraggedTo(Vector3 mouth, double seconds)
    {
        _isFlailing = true;
        var tween = CreateTween();
        tween.TweenProperty(this, "position", mouth, seconds * 0.35).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
        tween.TweenInterval(seconds * 0.45);
        tween.TweenProperty(this, "scale", Vector3.One * 0.01f, seconds * 0.2);
        tween.TweenCallback(Callable.From(QueueFree));
    }

    /// <summary>For kids mode. Wriggles free and floats up and away in a bubble.</summary>
    public void FloatAway(float surfaceY)
    {
        _isFlailing = true;
        Bubble.Show();
        var tween = CreateTween();
        tween.TweenProperty(this, "position", new Vector3(Position.X, Position.Y + 0.5f, 2), 0.4);
        tween.TweenProperty(this, "position:y", surfaceY, 2.5).SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
        tween.TweenCallback(Callable.From(QueueFree));
    }

    private void Swim(float delta)
    {
        // Covers the same share of the remaining distance per second at any frame rate.
        Position = Position.Lerp(_target, 1 - Mathf.Exp(-SwimmingSpeed * delta));
        Scale = new Vector3(_facing, 1, 1);

        var distanceLeft = Position.DistanceTo(_target);
        _limbs?.SwingLegs(distanceLeft / PaceLength, Mathf.Min(LongestStride, distanceLeft + 0.25f));
        _limbs?.RaiseArms(0.8f + 0.25f * Mathf.Sin((float)_secondsUnderWater * 3));
    }

    private void Flail()
    {
        var phase = (float)_secondsUnderWater * FlailSpeed;
        _limbs?.SwingLegs(phase, 0.8f);
        _limbs?.RaiseArms(2 + 0.7f * Mathf.Sin(phase));
    }
}

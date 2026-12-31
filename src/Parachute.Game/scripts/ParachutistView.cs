using Godot;

namespace Parachute.Game;

/// <summary>
/// The poses live in the "Fall" animations, with one keyframe for each step of the original
/// game. Open Parachutist.tscn and select the AnimationPlayer to see or change them.
/// </summary>
public partial class ParachutistView : Node3D
{
    private const int StepsInFall = 8;

    /// <summary>
    /// The share of each step spent holding a pose before flicking to the next one.
    /// 0 blends all the time. Close to 1 snaps, like the original.
    /// </summary>
    private const float PoseHoldShare = 0.6f;

    private const float SwimmingHeight = -1.05f;
    private static readonly Vector3 CollapsedCanopy = new(1.2f, 0.05f, 1.2f);

    // Where the snagged canopy is hooked, which is the point it swings around.
    private static readonly Vector3 SnagPoint = new(0, 2.75f, 0);
    private const float SwingRadians = 0.3f;
    private const float SwingSpeed = 4;
    private const float SwingFadeSpeed = 4;

    private StringName _fallAnimation = "Fall";
    private bool _isDangling;
    private float _swingStrength;
    private float _swingSeconds;

    [Export] public required Node3D Canopy { get; set; }
    [Export] public required AnimationPlayer Animations { get; set; }

    public void PrepareToFall(bool isHeadingThroughTree)
    {
        _fallAnimation = isHeadingThroughTree ? "FallThroughTree" : "Fall";
        HoldFallAnimation();
    }

    public void ShowFall(Vector3 position, float progress, bool isSnagged)
    {
        if (isSnagged != _isDangling)
        {
            _isDangling = isSnagged;
            if (isSnagged) Animations.Play("Dangle");
            else HoldFallAnimation();
        }

        if (!isSnagged) Animations.Seek(HoldPoses(progress), update: true);
        Swing(position);
    }

    /// <summary>Lands in the boat and rides along while the canopy folds up.</summary>
    public void LandIn(Node3D boat)
    {
        Reparent(boat);
        var tween = CreateTween();
        tween.TweenProperty(Canopy, "scale", CollapsedCanopy, 0.2);
        tween.TweenCallback(Callable.From(QueueFree)).SetDelay(0.1);
    }

    public void SplashDown()
    {
        Animations.Play("Swim");
        var tween = CreateTween().SetParallel();
        tween.TweenProperty(this, "position:y", SwimmingHeight, 0.25);
        tween.TweenProperty(Canopy, "scale", CollapsedCanopy, 0.25);
        tween.Chain().TweenCallback(Callable.From(Canopy.Hide));
    }

    /// <summary>Turns steady progress into hold, flick, hold, flick. The path down stays smooth.</summary>
    private static float HoldPoses(float progress)
    {
        var steps = progress * StepsInFall;
        var poseIndex = Mathf.Floor(steps);
        return (poseIndex + Mathf.SmoothStep(PoseHoldShare, 1, steps - poseIndex)) / StepsInFall;
    }

    private void HoldFallAnimation()
    {
        // Paused, because the game decides how far through the fall we are.
        Animations.Play(_fallAnimation);
        Animations.Pause();
    }

    private void Swing(Vector3 position)
    {
        var delta = (float)GetProcessDeltaTime();
        _swingStrength = Mathf.MoveToward(_swingStrength, _isDangling ? 1 : 0, SwingFadeSpeed * delta);
        _swingSeconds = _swingStrength > 0 ? _swingSeconds + delta : 0;

        var angle = SwingRadians * _swingStrength * Mathf.Sin(_swingSeconds * SwingSpeed);
        Rotation = new Vector3(0, 0, angle);
        Position = position + SnagPoint - SnagPoint.Rotated(Vector3.Back, angle);
    }
}

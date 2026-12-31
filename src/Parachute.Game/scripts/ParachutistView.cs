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
    private const float SplashSeconds = 0.25f;
    private const float SwimmingSpeed = 2.5f;

    // Far enough towards the camera to swim past the boat instead of through it.
    private const float SwimmingLaneZ = 2;

    // Where people stand in the boat, measured from the middle of the boat.
    private static readonly Vector3 LandingSpot = new(0, 0.45f, 0);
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

    /// <param name="share">How much of the remaining distance to cover, from 0 to 1.</param>
    public void MoveTowardsLandingSpot(float share) => Position = Position.Lerp(LandingSpot, share);

    public void SplashDown()
    {
        Animations.Play("Swim");
        var tween = CreateTween().SetParallel();
        tween.TweenProperty(this, "position:y", SwimmingHeight, SplashSeconds);
        tween.TweenProperty(Canopy, "scale", CollapsedCanopy, SplashSeconds);
        tween.Chain().TweenCallback(Callable.From(Canopy.Hide));
    }

    /// <summary>Call after <see cref="SplashDown"/>. Swims to the beach, jumps for joy and leaves.</summary>
    public void SwimAshore(Vector3 beach)
    {
        // The figure looks to the right, so mirror it to swim left.
        if (beach.X < Position.X) Scale = new Vector3(-1, 1, 1);

        var start = Position with { Y = SwimmingHeight };
        var pastTheBoat = new Vector3(Mathf.Lerp(start.X, beach.X, 0.3f), SwimmingHeight, SwimmingLaneZ);
        var shallows = new Vector3(Mathf.Lerp(start.X, beach.X, 0.8f), SwimmingHeight, SwimmingLaneZ);

        var tween = CreateTween();
        tween.TweenInterval(SplashSeconds);
        tween.TweenProperty(this, "position", pastTheBoat, start.DistanceTo(pastTheBoat) / SwimmingSpeed);
        tween.TweenProperty(this, "position", shallows, pastTheBoat.DistanceTo(shallows) / SwimmingSpeed);
        tween.TweenProperty(this, "position", beach, shallows.DistanceTo(beach) / SwimmingSpeed);
        for (var jump = 0; jump < 2; jump++)
        {
            tween.TweenProperty(this, "position:y", beach.Y + 0.5f, 0.2).SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Quad);
            tween.TweenProperty(this, "position:y", beach.Y, 0.2).SetEase(Tween.EaseType.In).SetTrans(Tween.TransitionType.Quad);
        }

        tween.TweenCallback(Callable.From(QueueFree)).SetDelay(0.3);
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

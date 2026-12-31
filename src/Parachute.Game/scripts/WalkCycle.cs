using Godot;

namespace Parachute.Game;

/// <summary>Swings the arms and legs of a Figure.tscn, for anyone who walks, runs or waves their legs about.</summary>
public sealed class WalkCycle(Node3D figure)
{
    private readonly Node3D _legLeft = figure.GetNode<Node3D>("LegLeft");
    private readonly Node3D _shinLeft = figure.GetNode<Node3D>("LegLeft/Lower");
    private readonly Node3D _legRight = figure.GetNode<Node3D>("LegRight");
    private readonly Node3D _shinRight = figure.GetNode<Node3D>("LegRight/Lower");
    private readonly Node3D _armLeft = figure.GetNode<Node3D>("ArmLeft");
    private readonly Node3D _armRight = figure.GetNode<Node3D>("ArmRight");

    /// <param name="phase">Where in the cycle to be, in radians. Every 2 pi is two paces.</param>
    /// <param name="stride">How far each leg swings, in radians. Zero stands still.</param>
    public void SwingLegs(float phase, float stride)
    {
        var swing = Mathf.Sin(phase);
        SetTurn(_legLeft, stride * swing);
        SetTurn(_legRight, -stride * swing);

        // Each knee bends while its leg comes forward.
        var bend = Mathf.Cos(phase);
        SetTurn(_shinLeft, -1.6f * stride * Mathf.Max(0, bend));
        SetTurn(_shinRight, -1.6f * stride * Mathf.Max(0, -bend));
    }

    public void SwingArms(float phase, float stride)
    {
        SetTurn(_armLeft, -stride * Mathf.Sin(phase));
        SetTurn(_armRight, stride * Mathf.Sin(phase));
    }

    /// <summary>Throws both arms up and out. An angle of pi points straight up.</summary>
    public void RaiseArms(float angle)
    {
        SetTurn(_armLeft, -angle);
        SetTurn(_armRight, angle);
    }

    private static void SetTurn(Node3D joint, float angle) => joint.Rotation = new Vector3(0, 0, angle);
}

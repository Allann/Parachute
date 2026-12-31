using Godot;

namespace Parachute.Game;

/// <summary>
/// A row of balls along a curve, thick at the body and thin at the tip. Drag the points of the
/// curves in the editor to change where it reaches. There is one curve for each of its paths.
/// </summary>
public partial class TentacleView : Node3D
{
    private const int BallsPerPath = 34;
    private const float StretchingSpeed = 14;
    private const float SwaySize = 0.09f;
    private const float SwaySpeed = 2.5f;

    /// <summary>How much stays out when it is all the way in, so that it never disappears.</summary>
    private const float ShortestReach = 0.22f;

    private readonly List<MeshInstance3D> _balls = [];
    private readonly List<MeshInstance3D> _suckers = [];
    private float _reach = ShortestReach;
    private float _targetReach = ShortestReach;
    private int _pathIndex;
    private double _secondsSwaying;

    [Export] public required Godot.Collections.Array<Path3D> Paths { get; set; }
    [Export] public required Mesh Ball { get; set; }
    [Export] public required Mesh Sucker { get; set; }
    [Export] public float BaseSize { get; set; } = 0.42f;
    [Export] public float TipSize { get; set; } = 0.13f;

    public override void _Ready()
    {
        for (var i = 0; i < BallsPerPath; i++)
        {
            _balls.Add(AddMesh(Ball));
            _suckers.Add(AddMesh(Sucker));
        }
    }

    /// <param name="share">How far out it is, from 0 to 1. The end of the curve is 1.</param>
    public void StretchTo(int pathIndex, float share)
    {
        _pathIndex = pathIndex;
        _targetReach = Mathf.Lerp(ShortestReach, 1, share);
    }

    public override void _Process(double delta)
    {
        _secondsSwaying += delta;
        _reach = Mathf.Lerp(_reach, _targetReach, 1 - Mathf.Exp(-StretchingSpeed * (float)delta));

        var curve = Paths[_pathIndex].Curve;
        var length = curve.GetBakedLength();
        for (var i = 0; i < BallsPerPath; i++) PlaceBall(i, curve, length);
    }

    private void PlaceBall(int index, Curve3D curve, float length)
    {
        // The balls always share out whatever is showing, so it stretches smoothly.
        var alongTentacle = index / (BallsPerPath - 1f);
        var alongPath = alongTentacle * _reach;
        var sway = SwaySize * alongPath * Mathf.Sin((float)_secondsSwaying * SwaySpeed + alongPath * 6);
        var position = curve.SampleBaked(alongPath * length) + new Vector3(sway, sway, 0);
        var size = Mathf.Lerp(BaseSize, TipSize, alongTentacle);

        _balls[index].Position = position;
        _balls[index].Scale = Vector3.One * size;
        _suckers[index].Position = position + new Vector3(0, 0, size * 0.8f);
        _suckers[index].Scale = Vector3.One * size * 0.42f;
        _suckers[index].Visible = index % 3 == 1;
    }

    private MeshInstance3D AddMesh(Mesh mesh)
    {
        var instance = new MeshInstance3D { Mesh = mesh };
        AddChild(instance);
        return instance;
    }
}

namespace Parachute.Core;

/// <summary>Stretches out one segment at a time, then pulls back in the same way.</summary>
public sealed class Tentacle
{
    private readonly IReadOnlyList<TentaclePath> _paths;
    private bool _isPullingBack;

    internal Tentacle(IReadOnlyList<TentaclePath> paths) => _paths = paths;

    /// <summary>Which of its paths it is on. Only changes when it is all the way in.</summary>
    public int PathIndex { get; private set; }

    public int SegmentsOut { get; private set; }

    /// <summary>Where it is dangerous to be right now, if anywhere.</summary>
    public DiverSpot? Threatens => SegmentsOut == Path.Segments ? Path.Target : null;

    private TentaclePath Path => _paths[PathIndex];

    /// <param name="nextPath">The path to take if it is about to set off. Wraps around if there are fewer.</param>
    internal void Move(int nextPath)
    {
        if (SegmentsOut == 0)
        {
            _isPullingBack = false;
            PathIndex = nextPath % _paths.Count;
        }
        else if (SegmentsOut == Path.Segments)
        {
            _isPullingBack = true;
        }

        SegmentsOut += _isPullingBack ? -1 : 1;
    }
}

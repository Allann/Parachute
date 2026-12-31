using Parachute.Core;

namespace Parachute.Game;

/// <summary>Turns lanes into positions in the 3D world.</summary>
public static class Stage
{
    private const float LaneSpacing = 4.5f;

    public static float GetLaneX(Lane lane) => (lane - Lane.Middle) * LaneSpacing;
}

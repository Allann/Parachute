using Parachute.Core;

namespace Parachute.Game;

/// <summary>What was picked on the title screen. Static, so that it survives changing scenes.</summary>
public static class GameSession
{
    public static GameTitle Title { get; set; } = GameTitle.Parachute;
    public static GameMode Mode { get; set; } = GameMode.GameA;
    public static Difficulty Difficulty { get; set; } = Difficulty.Normal;
}

using Parachute.Core;

namespace Parachute.Game;

/// <param name="Goal">What the player has to do, in one line.</param>
/// <param name="GameBTwist">What makes Game B harder.</param>
public sealed record GameInfo(
    GameTitle Title,
    string Name,
    string Goal,
    string Controls,
    string GameBTwist,
    string ScenePath,
    string PicturePath);

/// <summary>The games on the title screen, in order. To add a game, add it here.</summary>
public static class GameCatalogue
{
    public static IReadOnlyList<GameInfo> Games { get; } =
    [
        new(
            GameTitle.Parachute,
            "PARACHUTE",
            "Row under everyone who jumps",
            "Left / Right to row",
            "some get caught in the palm tree",
            "res://scenes/Parachute.tscn",
            "res://images/parachute.png"),
        new(
            GameTitle.Fire,
            "FIRE",
            "Bounce them to the ambulance",
            "Left / Right to run",
            "people jump from two floors",
            "res://scenes/Fire.tscn",
            "res://images/fire.png"),
        new(
            GameTitle.Manhole,
            "MANHOLE",
            "Cover the holes as they cross",
            "Q  P  A  L, one key for each hole",
            "the roads are much busier",
            "res://scenes/Manhole.tscn",
            "res://images/manhole.png"),
        new(
            GameTitle.Octopus,
            "OCTOPUS",
            "Grab the treasure, get back",
            "Left / Right to swim. Right again at the chest fills the bag, and you can fill it more than once",
            "the octopus is faster",
            "res://scenes/Octopus.tscn",
            "res://images/octopus.png"),
    ];
}

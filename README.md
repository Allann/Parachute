# Parachute

A 3D take on the 1981 Game & Watch game, written in C# with Godot. A personal project for
learning Godot and 3D.

Row the boat to catch the parachutists. Three misses and the game is over.
A slower kids mode, for ages 5 to 12, lets anyone you miss swim ashore.

## Getting started

Requires the .NET 10 SDK or later, and Godot 4.8 **.NET edition**
(`winget install GodotEngine.GodotEngine.Mono`).

```
.\run.ps1            # play
.\run.ps1 -Editor    # open in the Godot editor
.\publish.ps1        # build a standalone dist\Parachute.exe
dotnet test          # test the rules
```

See the [developer quick start](docs/quick-start.md) for the controls, how to build the exe and
what to do when something goes wrong.

## Layout

- `src/Parachute.Core`: the rules. Plain C#, with no Godot. Difficulty settings are in `GameRules.cs`.
- `src/Parachute.Game`: the Godot project, which shows the game and passes on key presses.
  - `models`: one scene per 3D model, built from simple shapes.
    `Figure.tscn` is the jointed character shared by the rower and the parachutists. The poses are
    keyframes in the AnimationPlayer of `Parachutist.tscn` and `Boat.tscn`.
  - `scenes/Main.tscn`: the camera, light, water, layout and the curve each lane falls along.
  - `sounds`: the beeps, as .wav files.
  - `scripts`: C# attached to the scenes.
- `tests/Parachute.Core.Tests`: tests for the rules.

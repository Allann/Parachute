# Parachute

The goal of the game is to save the men parachuting from the helicopter. To do so, position the boat below the place where the men are parachuting towards. In Game B, sometimes men will get stuck on the palm tree to the right. For every man you save, you get one point. The maximum score is 999 points. If a man parachutes into the water, an animation plays of them getting chased by a shark, and you get one miss. The game ends when you get three misses.

<img width="1200" height="720" alt="image" src="https://github.com/user-attachments/assets/a09ba3c9-627a-4458-8654-a822c4f2982e" />

Alternate kids mode, the men are not eaten instead they swim ashore, but still registers as a miss.  Game also plays at a slower speed.

A 3D take on the 1981 Game & Watch game, written in C# with Godot. A personal project for learning Godot and 3D.

## Getting started

Requires the .NET 10 SDK or later, and Godot 4.8 **.NET edition**
(`winget install GodotEngine.GodotEngine.Mono`).

```
.\run.ps1            # play
.\run.ps1 -Editor    # open in the Godot editor
.\publish.ps1        # build a standalone dist\Parachute.exe
dotnet test          # test the rules
```

See the [developer quick start](docs/quick-start.md) for the controls, how to build the exe and what to do when something goes wrong.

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

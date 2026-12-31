# Parachute

3D takes on four classic Game & Watch games, written in C# with Godot. A personal project for learning Godot and 3D. Pick a game on the title screen, then Game A or the harder Game B, with or without kids mode.

<img width="1200" height="720" alt="image" src="https://github.com/user-attachments/assets/a09ba3c9-627a-4458-8654-a822c4f2982e" />

## The games

Three misses end any game, and everything speeds up as you score.

**Parachute** (1981). Row the boat under the men jumping from the helicopter. You get a point for each one you catch. Anyone you miss gets chased by a shark. In Game B, some get stuck in the palm tree on the right and drop without warning.

**Fire** (1980). Two firemen carry a net under people jumping from a burning building. Everyone has to be bounced three times, on the left, in the middle and on the right, to reach the ambulance and score a point. In Game B, they jump from two floors.

**Manhole** (1981). People walk along two roads with two holes in each, and you have the only cover. You get a point each time someone crosses safely. Each hole has its own key. In Game B, the roads are much busier.

**Octopus** (1981). Three divers take turns to swim from their boat to a treasure chest, past the tentacles of an octopus. You get a point each time you fill the bag, and three more for getting back to the boat with it. Staying to fill it again scores more, but is riskier. Game B is faster.

**Kids mode** plays any of them at a slower speed, and nobody gets hurt: they swim ashore, get up and run off, climb out with a rubber ring, or float away in a bubble. It still counts as a miss.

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

- `src/Parachute.Core`: the rules. Plain C#, with no Godot.
  - `ArcadeGame.cs`: the clock, score and misses that every game shares.
  - `Parachute`, `Fire`, `Manhole` and `Octopus`: one folder per game. Difficulty settings are in each game's
    `...Rules.cs`, and the ones they share are in `GameRules.cs`.
- `src/Parachute.Game`: the Godot project, which shows the games and passes on key presses.
  - `scenes`: the title screen, one scene per game, and the score display and sounds they share.
  - `models`: one scene per 3D model, built from simple shapes.
    `Figure.tscn` is the jointed character shared by everyone. The rower's and parachutists' poses
    are keyframes in the AnimationPlayer of `Boat.tscn` and `Parachutist.tscn`. Everyone else is
    moved by `WalkCycle.cs`. The octopus reaches along the curves in `Octopus.tscn`.
  - `images`: the pictures on the title screen.
  - `sounds`: the beeps, as .wav files.
  - `scripts`: C# attached to the scenes.
- `tests/Parachute.Core.Tests`: tests for the rules.

## Adding a game

1. Add its name to `GameTitle.cs`. Best scores are then kept for it automatically.
2. Write its rules in a new folder in `Parachute.Core`, as a class based on `ArcadeGame`.
3. Make a scene with a script based on `GameView`, and add `Hud.tscn` and `Sounds.tscn` to it.
   If someone new appears during play, also hide a copy in the scenery, as `MirroredFigureInsideWall` does in
   `Manhole.tscn`. Their shaders are then built while the scene loads, not as they walk on.
4. Add it to the list in `GameCatalogue.cs`, with a picture. It then appears on the title screen.

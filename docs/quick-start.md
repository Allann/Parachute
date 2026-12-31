# Developer quick start

Get the game running, play it, and build an `.exe` to share. All commands run in PowerShell from
the repository folder.

## 1. Install the tools (once)

```
winget install Microsoft.DotNet.SDK.10
winget install GodotEngine.GodotEngine.Mono
```

## 2. Run

```
.\run.ps1
```

This builds the code and starts the game. To open the project in the Godot editor, use
`.\run.ps1 -Editor` and press **F5** to play.

## 3. Play

Choose a game on the title screen with the arrow keys or the mouse. Three misses end a game, and
everything speeds up as you score. The [README](../README.md#the-games) explains each game.

On the title screen:

| Key | Action |
|---|---|
| Left / Right, or A / D | Choose a game |
| 1, Space or Enter | Start Game A |
| 2 | Start Game B |
| K | Kids mode on or off |
| Esc | Quit |

In a game:

| Key | Action |
|---|---|
| Left / Right, or A / D | Parachute and Fire: move the boat or the net. Octopus: swim |
| Right, at the treasure chest | Octopus: fill the bag. Do it again for more points |
| Q, P, A, L, or 7, 9, 1, 3 on the number pad | Manhole: cover the upper left, upper right, lower left or lower right hole |
| Space or Enter | After a game ends, play the same one again |
| M | Sound on or off, which also works on the title screen |
| Esc | Back to the title screen. A game in progress is not counted towards the best score |

Some scores clear your misses: 200 and 500 in Parachute, Fire and Octopus, and 300 in Manhole.

**Kids mode** is for ages 5 to 12. Everything runs 2.5 times slower, and nobody gets hurt when you
miss. It still counts as a miss. Kids mode has its own best scores and is off each time the program
opens. To change the speed, edit `KidsSlowdown` in `GameRules.cs`.

The best scores are saved in `%APPDATA%\Godot\app_userdata\Parachute\high_scores.cfg`.
Delete that file to reset them.

## 4. Test

```
dotnet test
```

## 5. Build a standalone exe

Install the export templates first (once for each Godot version). They are the empty Windows
player that Godot puts the game into:

1. Run `.\run.ps1 -Editor`.
2. Choose **Editor > Manage Export Templates**.
3. Click **Download and Install**.

Then run:

```
.\publish.ps1
```

The result is `dist\Parachute.exe`. It's one file with .NET included, so you can copy it to the
desktop or to another 64-bit Windows PC and double-click it.

Windows may show "Windows protected your PC" on another computer, because the file isn't signed.
Choose **More info > Run anyway**.

## If something goes wrong

| Problem | Fix |
|---|---|
| `.NET: Assemblies not found`, then a crash | You ran winget's `godot` command. Use `run.ps1`, which starts Godot from its real folder |
| `running scripts is disabled on this system` | Run `Set-ExecutionPolicy -Scope CurrentUser RemoteSigned` |
| `Export templates ... are missing` | Follow step 5 |
| Code changes don't show up | Close the game and run `.\run.ps1` again, which rebuilds it |

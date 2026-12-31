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

Row under each parachutist before they land. You score a point for each catch, and three misses
end the game. Everything speeds up as you score. Reaching 200 or 500 points clears your misses.
No more than three parachutists in a row jump into the same lane.

| Key | Action |
|---|---|
| 1 | Start Game A |
| 2 | Start Game B: some parachutists get caught in the palm tree and drop without warning |
| K | Kids mode on or off, before starting a game |
| Space or Enter | Play the same game again |
| Left / Right, or A / D | Row |
| M | Sound on or off |
| Esc | Quit. A game in progress is not counted towards the best score |

**Kids mode** is for ages 5 to 12. Everything runs 2.5 times slower, and anyone you miss swims to
the beach instead of meeting the shark. It still counts as a miss. Kids mode has its own best scores
and is off each time the game opens. To change the speed, edit `KidsSlowdown` in `GameRules.cs`.

The best score for each game is saved in `%APPDATA%\Godot\app_userdata\Parachute\high_scores.cfg`.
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

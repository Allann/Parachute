# Builds the game, then plays it, or opens it in the Godot editor with -Editor.
param([switch]$Editor)
$ErrorActionPreference = 'Stop'

$godot = Get-ChildItem "$env:LOCALAPPDATA\Microsoft\WinGet\Packages\GodotEngine.GodotEngine.Mono_*\Godot_v*\Godot_v*.exe" |
    Where-Object Name -NotLike '*_console.exe' |
    Sort-Object LastWriteTime |
    Select-Object -Last 1
if (-not $godot) { throw 'Godot .NET edition not found. Run: winget install GodotEngine.GodotEngine.Mono' }

dotnet build "$PSScriptRoot\Parachute.sln" --verbosity quiet
if ($LASTEXITCODE -ne 0) { throw 'The build failed.' }

$godotArguments = @('--path', "`"$PSScriptRoot\src\Parachute.Game`"")
if ($Editor) { $godotArguments += '--editor' }
Start-Process $godot.FullName -ArgumentList $godotArguments

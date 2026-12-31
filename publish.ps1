# Builds a standalone dist\Parachute.exe that runs on any 64-bit Windows PC, with nothing to install.
$ErrorActionPreference = 'Stop'

$godot = Get-ChildItem "$env:LOCALAPPDATA\Microsoft\WinGet\Packages\GodotEngine.GodotEngine.Mono_*\Godot_v*\Godot_v*_console.exe" |
    Sort-Object LastWriteTime |
    Select-Object -Last 1
if (-not $godot) { throw 'Godot .NET edition not found. Run: winget install GodotEngine.GodotEngine.Mono' }

# For example "4.8.stable.mono.official.6b1d9928d" becomes "4.8.stable.mono".
$version = (& $godot.FullName --version | Select-Object -Last 1) -replace '\.official.*$'
$template = "$env:APPDATA\Godot\export_templates\$version\windows_release_x86_64.exe"
if (-not (Test-Path $template)) {
    throw "Export templates for $version are missing. In the Godot editor, choose Editor > Manage Export Templates > Download and Install."
}

$exe = "$PSScriptRoot\dist\Parachute.exe"
New-Item -ItemType Directory -Force "$PSScriptRoot\dist" | Out-Null
if (Test-Path $exe) { Remove-Item $exe }

& $godot.FullName --headless --path "$PSScriptRoot\src\Parachute.Game" --export-release Windows $exe
if ($LASTEXITCODE -ne 0 -or -not (Test-Path $exe)) { throw 'The export failed. See the messages above.' }

Write-Host "`nBuilt $exe ($([math]::Round((Get-Item $exe).Length / 1MB)) MB)"

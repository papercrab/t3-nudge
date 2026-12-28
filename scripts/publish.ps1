# Publish T3 Nudge for Windows.
# Self-contained by default so a colleague can run it without the .NET SDK.

param(
  [switch]$FrameworkDependent
)

$ErrorActionPreference = "Stop"
Set-Location (Split-Path -Parent $PSScriptRoot)

$runtime = "win-x64"
$selfContained = -not $FrameworkDependent
$out = if ($selfContained) { "artifacts/win-x64-selfcontained" } else { "artifacts/win-x64" }

dotnet publish src/T3Nudge/T3Nudge.csproj `
  -c Release `
  -r $runtime `
  --self-contained $selfContained `
  -p:PublishSingleFile=$selfContained `
  -o $out

Write-Host "Published to $out"

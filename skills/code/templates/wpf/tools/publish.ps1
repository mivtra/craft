# Publishes StarterApp and (optionally) compiles the installer.
#
# Script comments and messages are English only: .ps1 encoding for Arabic is not
# reliable across PowerShell hosts, regardless of the application's own language.
#
# Usage:
#   .\tools\publish.ps1                 # publish only
#   .\tools\publish.ps1 -Installer      # publish, then compile the Inno Setup installer
#
# Output:
#   deployment\publish\win-x64\StarterApp\   (self-contained folder, ReadyToRun)
#   deployment\packages\StarterAppSetup.exe  (when -Installer is passed)

[CmdletBinding()]
param(
    [switch]$Installer,
    [string]$Configuration = 'Release'
)

$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root 'src\StarterApp\StarterApp.csproj'
$issFile = Join-Path $root 'deployment\installer\StarterApp.iss'
$distDir = Join-Path $root 'deployment\publish\win-x64\StarterApp'

Write-Host "Publishing StarterApp ($Configuration)..." -ForegroundColor Cyan

# Deployment policy (RID, self-contained, ReadyToRun, PublishDir) lives in
# build\Publish.props. Do not repeat any of it here - a second source of truth
# drifts silently and ships a different build than the one that was tested.
dotnet publish $project -c $Configuration
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed with exit code $LASTEXITCODE." }

if (-not (Test-Path $distDir)) { throw "Publish directory not found: $distDir" }

$size = (Get-ChildItem $distDir -Recurse -File | Measure-Object -Property Length -Sum).Sum / 1MB
Write-Host ("Published to {0} ({1:N1} MB)" -f $distDir, $size) -ForegroundColor Green

if (-not $Installer) { return }

# The installer must be compiled AFTER publishing - never the other way round,
# or it packages the previous build.
$iscc = @(7, 6 | ForEach-Object {
    "$env:ProgramFiles\Inno Setup $_\ISCC.exe"
    "${env:ProgramFiles(x86)}\Inno Setup $_\ISCC.exe"
}) | Where-Object { Test-Path $_ } | Select-Object -First 1

if (-not $iscc) {
    throw "ISCC.exe not found. Install Inno Setup 6 or 7, or compile $issFile manually."
}

Write-Host 'Compiling installer...' -ForegroundColor Cyan
& $iscc $issFile
if ($LASTEXITCODE -ne 0) { throw "ISCC failed with exit code $LASTEXITCODE." }

Write-Host 'Installer written to deployment\packages\.' -ForegroundColor Green

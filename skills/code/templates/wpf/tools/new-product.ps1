# Creates a new product from this template: copies the folder, renames StarterApp to the
# product name in file names and file contents, and gives the installer its own AppId.
#
# Script comments and messages are English only: .ps1 encoding for Arabic is not reliable
# across PowerShell hosts. Files are read and written through .NET with explicit UTF-8,
# never Get-Content / Set-Content, which corrupt Arabic text on Windows PowerShell 5.1.
#
# Usage (from the template folder):
#   .\tools\new-product.ps1 -Name Expenses -Destination $env:USERPROFILE\Projects
#   -> $env:USERPROFILE\Projects\Expenses\Expenses.slnx, src\Expenses\..., data folder %AppData%\Expenses

[CmdletBinding()]
param(
    [Parameter(Mandatory)][ValidatePattern('^[A-Za-z][A-Za-z0-9]{1,40}$')][string]$Name,
    [Parameter(Mandatory)][string]$Destination
)

$ErrorActionPreference = 'Stop'
$template = Split-Path -Parent $PSScriptRoot
$target = Join-Path $Destination $Name
if (Test-Path $target) { throw "Target already exists: $target" }

$skip = '\\(bin|obj|\.vs|deployment\\publish|deployment\\packages)(\\|$)'
$textExt = '.cs', '.xaml', '.csproj', '.slnx', '.props', '.iss', '.ps1', '.md', '.json', '.txt', '.xml', '.manifest'
$utf8 = New-Object System.Text.UTF8Encoding($false)

Get-ChildItem $template -Recurse -File | Where-Object { $_.FullName -notmatch $skip } | ForEach-Object {
    $rel = $_.FullName.Substring($template.Length).TrimStart('\')
    $relNew = $rel -replace 'StarterApp', $Name
    $dest = Join-Path $target $relNew
    New-Item -ItemType Directory -Force -Path (Split-Path $dest) | Out-Null
    if ($textExt -contains $_.Extension.ToLowerInvariant()) {
        $bytes = [System.IO.File]::ReadAllBytes($_.FullName)
        $bom = $bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF
        $text = [System.IO.File]::ReadAllText($_.FullName, [System.Text.Encoding]::UTF8)
        $text = $text.Replace('StarterApp', $Name).Replace('STARTERAPP', $Name.ToUpperInvariant())
        $encoding = if ($bom) { New-Object System.Text.UTF8Encoding($true) } else { $utf8 }
        [System.IO.File]::WriteAllText($dest, $text, $encoding)
    } else {
        Copy-Item $_.FullName $dest
    }
}

# A fixed, unique installer identity from the first release.
$iss = Join-Path $target "deployment\installer\$Name.iss"
$text = [System.IO.File]::ReadAllText($iss, [System.Text.Encoding]::UTF8)
$text = $text.Replace('00000000-0000-0000-0000-000000000000', [guid]::NewGuid().ToString().ToUpperInvariant())
[System.IO.File]::WriteAllText($iss, $text, (New-Object System.Text.UTF8Encoding($true)))

Write-Host "Created $target" -ForegroundColor Green
Write-Host "Next: set the product name and description in src\$Name\Lang\ar.xaml and en.xaml (L_AppName, L_AppShortName, L_DeveloperName), the support e-mail in AppInfo.cs, and the mark in Assets\Brand.xaml + App.ico."
Write-Host "Build: dotnet build $Name.slnx"

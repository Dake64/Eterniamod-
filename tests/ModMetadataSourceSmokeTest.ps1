$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$description = Get-Content -Raw (Join-Path $repoRoot "description.txt")
$workshop = Get-Content -Raw (Join-Path $repoRoot "description_workshop.txt")
$build = Get-Content -Raw (Join-Path $repoRoot "build.txt")

foreach ($pair in @(
    @{Name="description.txt"; Content=$description},
    @{Name="description_workshop.txt"; Content=$workshop})) {
    if ($pair.Content -match "Modify this file|This description will show up") {
        throw "$($pair.Name) should not contain the default tModLoader template text."
    }

    foreach ($term in @("Soul", "Warrior", "Mage", "Ranger", "Summoner", "promotion")) {
        if ($pair.Content -notmatch $term) {
            throw "$($pair.Name) should describe the core Eternia class/Soul loop and mention '$term'."
        }
    }
}

if ($build -notmatch "displayName = Eternia" -or
    $build -notmatch "version = 0\.1") {
    throw "build.txt should keep the current Eternia display name and version metadata."
}

# The .tmod ships whatever buildIgnore does not exclude. docs\ (650 KB) and tests\ (830 KB)
# were being packed into the mod for nothing; tools\ was already excluded.
foreach ($folder in @('tools', 'docs', 'tests')) {
    if ($build -notmatch ("buildIgnore = .*" + $folder + '\\\*')) {
        throw "build.txt buildIgnore should exclude $folder\* from the .tmod."
    }
}

# The mod icon was tModLoader's "MOD" placeholder logo (and its "M" for the small one) -- the
# first thing anyone installing the mod saw. tools/gen_icon.ps1 draws the mod's own: the
# Empty Soul lit in the four class colours. Pinned by size and by NOT being the placeholder.
Add-Type -AssemblyName System.Drawing
foreach ($pair in @(
    @{ File = "icon.png";       Size = 80; Placeholder = "73D5BFAC3CAEB689017238C2556BF42C" },
    @{ File = "icon_small.png"; Size = 30; Placeholder = "B6312497F1D2820F337AA8EC14209077" })) {
    $path = Join-Path $repoRoot $pair.File
    if (-not (Test-Path $path)) { throw "$($pair.File) is missing; tModLoader would show no icon." }
    if ((Get-FileHash $path -Algorithm MD5).Hash -eq $pair.Placeholder) { throw "$($pair.File) is still tModLoader's placeholder logo." }
    $img = [System.Drawing.Image]::FromFile($path)
    try {
        if ($img.Width -ne $pair.Size -or $img.Height -ne $pair.Size) { throw "$($pair.File) is $($img.Width)x$($img.Height); tModLoader requires $($pair.Size)x$($pair.Size)." }
    } finally { $img.Dispose() }
}

Write-Host "Mod metadata source smoke test passed."

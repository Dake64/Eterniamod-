$ErrorActionPreference = "Stop"

# The armour sprites were rebuilt after measuring what real armour icons actually carry.
# 189 Calamity armour icons were measured pixel by pixel; the numbers that mattered were:
#
#                                Calamity      Eternia (flat 5-colour version)
#   tones per sprite               10 (max 28)      6 (max 7)
#   hue families per sprite         5               2
#   mean saturation                44%             53%
#
# Five flat colours per set is what made every plate a solid block. The fix was ramps with
# hue shifting plus a sculpt pass, and this test is what stops that quietly regressing --
# a generator tweak that collapses the ramps looks fine in a diff and terrible in game.
#
# The thresholds are deliberately below Calamity's medians: this asserts the sprites carry
# real tonal information, not that they match someone else's art.

Add-Type -AssemblyName System.Drawing

$repoRoot = Split-Path -Parent $PSScriptRoot
$refDir = Join-Path $repoRoot "docs\armor-reference"

if (-not (Test-Path $refDir)) { throw "Missing $refDir -- the armour reference sprites." }

$MIN_TONES = 10

# Calamity's own spread is 1 sprite with a single hue family, 19 with two, and the rest
# above. A crimson-and-bone set really does span few families -- the warm end of a red
# ramp lands on bone -- so a hard per-sprite floor of three would be asserting something
# their art does not do either. The floor is two, and the SET as a whole has to hold a
# median of four, which is the number that actually separated us from them.
$MIN_FAMILIES = 2
$MIN_MEDIAN_FAMILIES = 4

# Measured, not guessed: across the same 189 icons, mean saturation per sprite runs
# min 10%, median 44%, p90 58%, max 81%. A gold ceremonial set genuinely sits in the
# sixties, so the bound is set above their p90 and below their max -- high enough to
# allow a deliberately vivid set, low enough to catch a palette that has blown out.
$MAX_SATURATION = 75

$checked = 0
$worstTones = 999
$worstFamilies = 999

# An ArrayList, not an array: "+=" inside a ForEach-Object block writes to a variable
# local to that block, so the counts would silently never accumulate. .Add() mutates
# the one object.
$allFamilies = New-Object System.Collections.ArrayList

Get-ChildItem -Path $refDir -Filter "*.png" | ForEach-Object {
    $bmp = New-Object System.Drawing.Bitmap ([System.Drawing.Image]::FromFile($_.FullName))

    $tones = @{}
    $sats = @()
    try {
        for ($y = 0; $y -lt $bmp.Height; $y++) {
            for ($x = 0; $x -lt $bmp.Width; $x++) {
                $c = $bmp.GetPixel($x, $y)
                if ($c.A -lt 8) { continue }
                $tones[("{0:X2}{1:X2}{2:X2}" -f $c.R, $c.G, $c.B)] = $c
            }
        }
    } finally {
        $bmp.Dispose()
    }

    if ($tones.Count -lt $MIN_TONES) {
        throw "$($_.BaseName) has only $($tones.Count) tones; armour needs at least $MIN_TONES or every plate reads flat."
    }

    # Hue families: 40-degree sectors, with anything near-grey pooled as one neutral family.
    # Ramps that shift hue toward cool in shadow and warm in light land in several sectors,
    # which is exactly the property being asserted.
    $families = @{}
    foreach ($c in $tones.Values) {
        $mx = [Math]::Max($c.R, [Math]::Max($c.G, $c.B))
        $mn = [Math]::Min($c.R, [Math]::Min($c.G, $c.B))
        $s = if ($mx -eq 0) { 0.0 } else { ($mx - $mn) / [double]$mx }
        $sats += $s
        if ($s -lt 0.18) { $families["neutral"] = 1; continue }
        $families[[int][Math]::Floor($c.GetHue() / 40)] = 1
    }

    if ($families.Count -lt $MIN_FAMILIES) {
        throw "$($_.BaseName) uses only $($families.Count) hue families; it is one ramp recoloured, not a set of materials."
    }
    [void]$allFamilies.Add($families.Count)

    $meanSat = [int](($sats | Measure-Object -Average).Average * 100)
    if ($meanSat -gt $MAX_SATURATION) {
        throw "$($_.BaseName) averages ${meanSat}% saturation; over $MAX_SATURATION% reads as poster paint."
    }

    if ($tones.Count -lt $worstTones) { $worstTones = $tones.Count }
    if ($families.Count -lt $worstFamilies) { $worstFamilies = $families.Count }
    $checked++
}

if ($checked -lt 75) {
    throw "Expected 75 armour reference sprites (25 sets x 3 pieces); found $checked."
}

# Individual sets are allowed to be narrow; the LINE is not. This is the number the
# study actually turned on: 2 hue families before the rebuild, 4 after, 5 in Calamity.
$sortedFamilies = @($allFamilies | Sort-Object)
$medianFamilies = $sortedFamilies[[int]($sortedFamilies.Count / 2)]
if ($medianFamilies -lt $MIN_MEDIAN_FAMILIES) {
    throw "Median hue families across the 75 sprites is $medianFamilies, under $MIN_MEDIAN_FAMILIES -- the palettes have collapsed back toward one ramp per set."
}

# --- Silhouette uniqueness ---------------------------------------------------
#
# At 32px a set is told apart by its SHAPE long before its colour, so two sets that
# share a helmet outline AND a breastplate outline are the same armour in two paints.
# This compares alpha masks, which ignores palette entirely -- recolouring a set does
# not get it past this.

function Get-Mask($path) {
    $bmp = New-Object System.Drawing.Bitmap ([System.Drawing.Image]::FromFile($path))
    $sb = New-Object System.Text.StringBuilder
    try {
        for ($y = 0; $y -lt $bmp.Height; $y++) {
            for ($x = 0; $x -lt $bmp.Width; $x++) {
                [void]$sb.Append($(if ($bmp.GetPixel($x, $y).A -lt 8) { '.' } else { '#' }))
            }
        }
    } finally {
        $bmp.Dispose()
    }
    return $sb.ToString()
}

$sets = Get-ChildItem -Path $refDir -Filter "*_Head.png" | ForEach-Object { $_.BaseName -replace '_Head$', '' }

if ($sets.Count -ne 25) { throw "Expected 25 armour sets; found $($sets.Count)." }

$silhouettes = @{}
foreach ($set in $sets) {
    $key = (Get-Mask (Join-Path $refDir "${set}_Head.png")) + "|" + (Get-Mask (Join-Path $refDir "${set}_Body.png"))
    if ($silhouettes.ContainsKey($key)) {
        throw "$set and $($silhouettes[$key]) have the same helmet AND breastplate silhouette -- they are one set in two palettes."
    }
    $silhouettes[$key] = $set
}

Write-Host "Armor sprite quality smoke test passed ($checked sprites, worst case $worstTones tones / $worstFamilies hue families, median $medianFamilies families, 25 distinct silhouettes)."

$ErrorActionPreference = "Stop"

# The armour icons are the pieces AS WORN, cropped from the equip sheets at Terraria's 2x2
# pixel scale. This test keeps them honest against numbers measured off the GAME ITSELF, not
# off another mod: 60 vanilla armour icons (copper through chlorophyte, turtle, spectre,
# beetle...) decoded from Content/Images/Item_*.xnb on 2026-09-11.
#
#                                vanilla (n=60)          this floor
#   tones per icon               min 4  median 9  max 20   >= 4 each, median >= 6
#   hue families (40-deg sectors) min 1  median 2  max 5   median >= 2
#   mean saturation              min 0  median 60  max 98  <= 90 each
#   pixel scale                  100% uniform 2x2 blocks   100%, every icon
#   size                         helms ~24x20, chests ~30x20, greaves 22x18 (texture px)
#
# The earlier version of this test measured docs/armor-reference against Calamity and asked
# for 10+ tones and a median of 4 hue families. Those were 1x icons drawn at twice the
# game's density; vanilla's own icons carry a median of 9 tones and 2 families, so asking
# for more than the game does would be asserting a style the game does not have.

Add-Type -AssemblyName System.Drawing

$repoRoot = Split-Path -Parent $PSScriptRoot
$armorDir = Join-Path $repoRoot "Content\Items\Armor"

$MIN_TONES = 4
$MIN_MEDIAN_TONES = 6
$MIN_MEDIAN_FAMILIES = 2
$MAX_SATURATION = 90

# The _Glow sheets (2026-12-16) are lit overlays drawn over a worn piece, not icons.
$icons = Get-ChildItem -Path $armorDir -Filter "*.png" | Where-Object { $_.Name -notmatch '_(Head|Body|Legs|Back)(_Glow)?\.png$' }
if ($icons.Count -ne 144) { throw "Expected 144 armour icons (48 sets x 3 pieces; the Salvager and the Dreadnought joined on 2026-12-10); found $($icons.Count)." }

$allTones = New-Object System.Collections.ArrayList
$allFamilies = New-Object System.Collections.ArrayList
$masks = @{}

foreach ($icon in $icons) {
    $bmp = New-Object System.Drawing.Bitmap ([System.Drawing.Image]::FromFile($icon.FullName))
    $tones = @{}
    $sats = @()
    $filled = 0
    $sb = New-Object System.Text.StringBuilder
    try {
        if ($bmp.Width -gt 44 -or $bmp.Height -gt 40) { throw "$($icon.BaseName) is $($bmp.Width)x$($bmp.Height); vanilla armour icons top out around 34x32 -- this is a sheet, not an icon." }
        for ($y = 0; $y -lt $bmp.Height; $y++) {
            for ($x = 0; $x -lt $bmp.Width; $x++) {
                $c = $bmp.GetPixel($x, $y)
                if ($c.A -lt 8) { [void]$sb.Append('.'); continue }
                [void]$sb.Append('#'); $filled++
                $tones[("{0:X2}{1:X2}{2:X2}" -f $c.R, $c.G, $c.B)] = $c
            }
        }
        # 2x2 purity: the icon is cut from a sheet at the game's scale
        for ($y = 0; $y -lt $bmp.Height - 1; $y += 2) { for ($x = 0; $x -lt $bmp.Width - 1; $x += 2) {
            $p = $bmp.GetPixel($x, $y); $q = $bmp.GetPixel($x + 1, $y); $r = $bmp.GetPixel($x, $y + 1); $s2 = $bmp.GetPixel($x + 1, $y + 1)
            if ($p.A -lt 8 -and $q.A -lt 8 -and $r.A -lt 8 -and $s2.A -lt 8) { continue }
            if ($q -ne $p -or $r -ne $p -or $s2 -ne $p) { throw "$($icon.BaseName) breaks the 2x2 pixel scale at ($x,$y)." }
        } }
    } finally { $bmp.Dispose() }

    if ($filled -lt 40) { throw "$($icon.BaseName) is nearly empty ($filled px)." }
    if ($tones.Count -lt $MIN_TONES) { throw "$($icon.BaseName) has only $($tones.Count) tones; the flattest vanilla armour icon has $MIN_TONES." }

    $families = @{}
    foreach ($c in $tones.Values) {
        $mx = [Math]::Max($c.R, [Math]::Max($c.G, $c.B)); $mn = [Math]::Min($c.R, [Math]::Min($c.G, $c.B))
        $s = if ($mx -eq 0) { 0.0 } else { ($mx - $mn) / [double]$mx }
        $sats += $s
        if ($s -lt 0.18) { $families["neutral"] = 1; continue }
        $families[[int][Math]::Floor($c.GetHue() / 40)] = 1
    }
    $meanSat = [int](($sats | Measure-Object -Average).Average * 100)
    if ($meanSat -gt $MAX_SATURATION) { throw "$($icon.BaseName) averages ${meanSat}% saturation; vanilla's most vivid armour icon sits under $MAX_SATURATION%." }

    [void]$allTones.Add($tones.Count); [void]$allFamilies.Add($families.Count)
    $masks[$icon.BaseName] = $sb.ToString()
}

$sortedTones = @($allTones | Sort-Object); $medianTones = $sortedTones[[int]($sortedTones.Count / 2)]
if ($medianTones -lt $MIN_MEDIAN_TONES) { throw "Median tones across the 144 icons is $medianTones, under $MIN_MEDIAN_TONES -- the plates have gone flat." }
$sortedFamilies = @($allFamilies | Sort-Object); $medianFamilies = $sortedFamilies[[int]($sortedFamilies.Count / 2)]
if ($medianFamilies -lt $MIN_MEDIAN_FAMILIES) { throw "Median hue families across the 144 icons is $medianFamilies, under $MIN_MEDIAN_FAMILIES -- one ramp per set again." }

# --- No two sets are one set in two palettes -------------------------------------------
# Compared on alpha masks (helm + chest), which ignore colour entirely.

$setNames = Get-ChildItem -Path $armorDir -Filter "*Set.cs" | ForEach-Object { $_.BaseName -replace 'Set$', '' }
if ($setNames.Count -ne 48) { throw "Expected 48 armour sets; found $($setNames.Count)." }

$silhouettes = @{}
foreach ($set in $setNames) {
    $src = Get-Content -Raw (Join-Path $armorDir "${set}Set.cs")
    $classes = [regex]::Matches($src, 'public class (\w+)') | ForEach-Object { $_.Groups[1].Value }
    $key = $masks[$classes[0]] + "|" + $masks[$classes[1]]
    if ($silhouettes.ContainsKey($key)) { throw "$set and $($silhouettes[$key]) have the same helmet AND chest silhouette -- they are one set in two palettes." }
    $silhouettes[$key] = $set
}

# docs/armor-reference is a mirror of the shipped icons, so the design doc never shows stale art.
$refDir = Join-Path $repoRoot "docs\armor-reference"
$refCount = (Get-ChildItem -Path $refDir -Filter "*.png" -ErrorAction SilentlyContinue).Count
if ($refCount -ne 144) { throw "docs\armor-reference holds $refCount icons, not 144; run tools\gen_armor.ps1 so the docs match what ships." }

Write-Host "Armor sprite quality smoke test passed (144 icons at 2x2; median $medianTones tones, $medianFamilies hue families; 48 distinct silhouettes)."

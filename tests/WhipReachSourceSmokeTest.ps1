$ErrorActionPreference = "Stop"

# THE WHIPS ARE AS THIN AS VANILLA'S, AND REACH AS FAR AS THEIR STAGE'S (D-088, 2026-12-26). The owner: "los latigos los
# hicieras un poco mas delgados como los de terraria vanilla porque los siento muy gruesos y tmb metele mas rango de
# ataque algunos".
#
# How far a whip lashes, in pixels, at full stretch (Projectile.FillWhipControlPoints, 1.4.4.9's tModLoader.dll):
#   shootSpeed x useAnimation x 2 x RangeMultiplier
# So a short use shortens the whip, and ours are quick: from the Wall of Flesh on they reached half of vanilla's. Now each
# stays between 0.7x and 1.05x the vanilla whip of its stage (the same pairs WhipMovesSourceSmokeTest weighs their damage by).
# The Nullsteel Lash alone is short, and says why: its tip goes through a rift 24 tiles away.
#
# How thick: vanilla's lashes are 3 to 5 art px across, outline and all, measured on its textures; ours were 5 to 8.

$repoRoot = Split-Path -Parent $PSScriptRoot
function Src($rel) { $p = Join-Path $repoRoot $rel; if (-not (Test-Path $p)) { throw "Missing $rel" }; return Get-Content -Raw $p }
function Num($text, $pattern, $what) { $m = [regex]::Match($text, $pattern); if (-not $m.Success) { throw "$what not found." }; return [double]$m.Groups[1].Value }
$items = "Content\Items\Weapons\Summoner"; $gifts = "Content\Items\Weapons\Promotion"; $lashes = "Content\Projectiles\Summoner"

# vanilla: shootSpeed, useAnimation (Item.SetDefaults), RangeMultiplier (Projectile.VanillaWhipSettings), in tiles
$vanilla = @{}
foreach ($v in @(@('BlandWhip', 4, 30, 0.75), @('ThornWhip', 4, 30, 1.0), @('BoneWhip', 5, 30, 0.95), @('FireWhip', 4, 30, 1.4), @('CoolWhip', 4, 30, 1.5),
                 @('SwordWhip', 4, 28, 1.75), @('ScytheWhip', 4, 27, 2.15), @('RainbowWhip', 4, 30, 2.2))) { $vanilla[$v[0]] = $v[1] * $v[2] * 2 * $v[3] / 16 }

$whips = @(
    @('TrainingWhip', 'TrainingWhip', 'BlandWhip'), @('LeatherLash', 'LeatherWhip', 'ThornWhip'), @('ThornLash', 'ThornWhip', 'BoneWhip'), @('BloodfangWhip', 'BloodfangWhip', 'BoneWhip'),
    @('ReveniteLash', 'ReveniteLash', 'BoneWhip'), @('MoltenLash', 'MoltenWhip', 'FireWhip'), @('NullsteelLash', 'NullsteelLash', ''),
    @('BeastWhip', 'BeastWhip', 'CoolWhip'), @('FusionWhip', 'FusionWhip', 'CoolWhip'), @('TechWhip', 'TechWhip', 'CoolWhip'),
    @('BeastcallerWhip', 'BeastcallerWhip', 'CoolWhip'), @('FusionLash', 'FusionLash', 'CoolWhip'), @('CircuitLash', 'CircuitLash', 'CoolWhip'),
    @('FeralLash', 'FeralWhip', 'SwordWhip'), @('SavageLash', 'SavageWhip', 'ScytheWhip'), @('WildmendLash', 'WildmendWhip', 'ScytheWhip'),
    @('AlphasLash', 'AlphaWhip', 'RainbowWhip'), @('LegionLash', 'LegionWhip', 'RainbowWhip'), @('OmegaLash', 'OmegaWhip', 'RainbowWhip'))

$known = @($whips | ForEach-Object { $_[1] + 'Projectile' })
foreach ($f in Get-ChildItem (Join-Path $repoRoot $lashes) -Filter *.cs) {
    if ((Get-Content -Raw $f.FullName) -match 'class (\w+) : BaseEterniaWhipProjectile' -and $known -notcontains $Matches[1]) { throw "$($Matches[1]) is a new lash: add it here, with the vanilla whip of its stage." }
}

Add-Type -AssemblyName System.Drawing
$normal = [double][regex]::Match((Src "$items\SummonerWhip.cs"), 'float shootSpeed = ([\d.]+)f\)').Groups[1].Value
$told = @()
foreach ($w in $whips) {
    $folder = if (@('BeastWhip', 'FusionWhip', 'TechWhip') -contains $w[0]) { $gifts } else { $items }
    $item = Src "$folder\$($w[0]).cs"; $lash = Src "$lashes\$($w[1])Projectile.cs"
    $m = [regex]::Match($item, 'SetWhipDefaults\(\d+, (\d+),([^;]*)\)')
    if ($m.Success) { $use = [double]$m.Groups[1].Value; $own = [regex]::Match($m.Groups[2].Value, 'shootSpeed: ([\d.]+)f'); $speed = if ($own.Success) { [double]$own.Groups[1].Value } else { $normal } }
    else { $use = Num $item 'Item\.useAnimation = (\d+);' "$($w[0])'s use"; $speed = Num $item 'Item\.shootSpeed = ([\d.]+)f;' "$($w[0])'s speed" }
    $joints = Num $lash 'override int SegmentCount => (\d+);' "$($w[1])'s joints"
    $reach = $speed * $use * 2 * (Num $lash 'override float RangeMultiplier => ([\d.]+)f;' "$($w[1])'s reach")

    # --- its reach ---
    if ($w[2]) {
        $part = $reach / 16 / $vanilla[$w[2]]; $told += "{0} {1:0.0} ({2:0.00}x)" -f $w[0], ($reach / 16), $part
        if ($part -lt 0.7 -or $part -gt 1.05) { throw ("{0} reaches {1:0.0} tiles, {2:0.00}x the {3} ({4:0.0}): between 0.7x and 1.05x (D-088)." -f $w[0], ($reach / 16), $part, $w[2], $vanilla[$w[2]]) }
    } elseif ($item -notmatch 'public const float RiftReach = 384f;') { throw "$($w[0]) is short because its rift is what reaches far." }
    # a joint is a frame of the sheet, 19 px long, and a point that hits, 18 px wide
    if ($reach / $joints -gt 15) { throw ("{0}: {1:0.0} px between joints; more than 15 and the lash opens (raise SegmentCount)." -f $w[1], ($reach / $joints)) }

    # --- how thick it is, in art px, outline and all: each length's mean width ---
    $b = [System.Drawing.Bitmap]::FromFile((Join-Path $repoRoot "$lashes\$($w[1])Projectile.png"))
    try {
        $wide = @()
        for ($f = 0; $f -lt 5; $f++) {
            $sum = 0; $rows = 0
            for ($y = $f * 28; $y -lt $f * 28 + 28; $y += 2) { $n = 0; for ($x = 0; $x -lt 22; $x += 2) { if ($b.GetPixel($x, $y).A -gt 0) { $n++ } }; if ($n) { $sum += $n; $rows++ } }
            $wide += $sum / $rows
        }
    } finally { $b.Dispose() }
    if ($wide[1] -gt 6.05 -or $wide[2] -gt 5.05 -or $wide[3] -gt 4.65) { throw ("{0} is thick again ({1:0.0}, {2:0.0} and {3:0.0} art px; at most 6, 5 and 4.6: D-088)." -f $w[1], $wide[1], $wide[2], $wide[3]) }
    if ($wide[1] -lt $wide[2] -or $wide[2] -lt $wide[3]) { throw "$($w[1]) must get thinner towards its tip." }
    if ($wide[0] -gt 5.6) { throw ("{0}'s grip is {1:0.0} art px across: the lash is thinner than that (D-088)." -f $w[1], $wide[0]) }
}

# the long lash of the Molten Lash's ring too
$molten = Src "$lashes\MoltenWhipProjectile.cs"
$long = (Num $molten 'RangeMultiplier => ([\d.]+)f;' 'the Molten Lash') * (Num $molten 'LongReach = ([\d.]+)f;' 'its long lash') * $normal * 24 * 2 / 16
if ($long -gt $vanilla.FireWhip * 1.05) { throw "The Molten Lash's long lash passes the Firecracker's." }

# and the cord under the sheet never shows at its sides
$cord = [regex]::Match((Src "$lashes\BaseEterniaWhipProjectile.cs"), '(?s)float thickness =\s*MathHelper\.Lerp\(\s*([\d.]+)f,\s*([\d.]+)f,')
if (-not $cord.Success -or [double]$cord.Groups[1].Value -gt 2 -or [double]$cord.Groups[2].Value -gt 1) { throw "The cord under the lash is 2 px at the hand and 1 at the tip, at most." }

$told | ForEach-Object { Write-Host "  $_" }
Write-Host "Whip reach source smoke test passed."

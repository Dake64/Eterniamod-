$ErrorActionPreference = "Stop"

# GUN DPS (2026-10-07, the Gunslinger pass; the plan the owner took: "bajar las 15 armas a entre 0.85x
# y 1x de vanilla, cada una con su firma", then "haz todo lo necesario para tener la subclase lista").
# The audit found the Gunner's guns running from 0.88x (the Vortex Ripper, beside the S.D.M.G.) to
# 2.16x (the Twin Vortex SMG, beside the Megashark): fast guns at full damage, and the bullet's own
# damage, counted on every shot, multiplied them -- 13 of the 15 were hoses.
#
# The rule (BowDps's): a Gunslinger gun's damage per second -- (its damage + the bullet's) x the
# bullets a shot lands on one foe x shots a second -- sits between 0.85x and 1x the vanilla bullet
# gun of its stage, measured the same way with the same bullet. The weak points, the tree and the
# gear go on top, so the gun alone must not carry it.
#
# The vanilla guns, read from Terraria 1.4.4.9's own code (the game tModLoader runs; the scratchpad
# ilitems tool): one bullet a shot at the item's use time -- except the Boomstick (three or four
# pellets, 3.5) and the Shotgun (four or five, 4.5), counted point blank like the Tsunami's arrows.
# The bullet, the same on both sides: the musket ball (7) to start, the meteor or silver shot (9)
# from the evil biomes to the Wall, cursed bullets (12) through hardmode, nano or venom (15) after
# Plantera, luminite (20) after the Moon Lord.
#
# What a signature adds on ONE foe counts (MagicDps's and BowDps's rule): the Scrap Pistol's heavy
# round (60% harder, one shot in five), the Chatterbox's point blank (+20%, counted in full: a
# scattergun is fired up close), the Autoloader's two extra pellets (one blast in three), the Storm
# Minigun's thunder round (twice as hard, one bullet in eight), the Singularity's collapse (three
# times the bullet, one in twenty). What the others add elsewhere -- burns, poison, frost, pierce,
# spores, a bigger sight, Dead Eye's rest, the walls -- is a status or another foe's, not this foe's.

$repoRoot = Split-Path -Parent $PSScriptRoot
$guns = Join-Path $repoRoot "Content\Items\Weapons\Ranger"
$floor = 0.85
$cap = 1.0

function Read-Gun($name) {
    $path = Join-Path $guns "$name.cs"
    if (-not (Test-Path $path)) { throw "Missing expected file: $name.cs" }
    Get-Content -Raw $path
}
function Const($src, $name, $gun) {
    $m = [regex]::Match($src, "public const (?:float|int) $name = ([0-9.]+)f?;")
    if (-not $m.Success) { throw "$gun has no constant $name (GunDps reads it)." }
    [double]$m.Groups[1].Value
}

# Vanilla 1.4.4.9: damage, ticks between shots, bullets a shot.
$vanilla = @{
    'Flintlock Pistol' = @(13, 16, 1.0)
    'Minishark'        = @(6, 8, 1.0)
    'Boomstick'        = @(14, 40, 3.5)
    'Phoenix Blaster'  = @(30, 14, 1.0)
    'Shotgun'          = @(24, 45, 4.5)
    'Uzi'              = @(30, 9, 1.0)
    'Megashark'        = @(25, 7, 1.0)
    'Venus Magnum'     = @(50, 9, 1.0)
    'Chain Gun'        = @(31, 4, 1.0)
    'S.D.M.G.'         = @(85, 5, 1.0)
}

$src = @{}
foreach ($g in @("ScrapPistol", "TwinDerringer", "RattlerSMG", "Chatterbox", "HellfireRepeater", "Autoloader", "MythrilRipper", "Suppressor",
                 "TwinVortexSMG", "FrostSweeper", "ChlorophyteAutogun", "SpectralShredder", "StormMinigun", "VortexRipper", "SingularityBarrage")) {
    $src[$g] = Read-Gun $g
}

$scrap = 1 + ((Const $src.ScrapPistol "HeavyRound" "ScrapPistol") - 1) / (Const $src.ScrapPistol "HeavyEvery" "ScrapPistol")
$close = 1 + (Const $src.Chatterbox "CloseBonus" "Chatterbox")
$extra = (Const $src.Autoloader "ExtraPellets" "Autoloader") / (Const $src.Autoloader "ExtraEvery" "Autoloader")
$thunder = 1 + ((Const $src.StormMinigun "ThunderRound" "StormMinigun") - 1) / (Const $src.StormMinigun "ThunderEvery" "StormMinigun")
# A round the Vortex Ripper let go from its stasis hits a little harder (D-077): counted as if all did.
$letGo = Const $src.VortexRipper "LetGoBonus" "VortexRipper"
$collapse = 1 + (Const $src.SingularityBarrage "CollapseShare" "SingularityBarrage") / (Const $src.SingularityBarrage "CollapseEvery" "SingularityBarrage")

$line = @(
    # The start: iron, wood, the first ores, the Arms Dealer.
    @{ Gun = 'ScrapPistol';        Vs = 'Flintlock Pistol'; Bullet = 7;  Mult = $scrap },
    @{ Gun = 'TwinDerringer';      Vs = 'Flintlock Pistol'; Bullet = 7;  Mult = 1 },
    @{ Gun = 'RattlerSMG';         Vs = 'Minishark';        Bullet = 7;  Mult = 1 },
    # The evil biomes; the Underworld.
    @{ Gun = 'Chatterbox';         Vs = 'Boomstick';        Bullet = 9;  Mult = $close },
    @{ Gun = 'HellfireRepeater';   Vs = 'Phoenix Blaster';  Bullet = 9;  Mult = 1 },
    # Early hardmode: the first bars and Souls of Light.
    @{ Gun = 'Autoloader';         Vs = 'Shotgun';          Bullet = 12; Mult = 1; Extra = $extra },
    @{ Gun = 'MythrilRipper';      Vs = 'Uzi';              Bullet = 12; Mult = 1 },
    # After the mechanical bosses, and chlorophyte before Plantera.
    @{ Gun = 'Suppressor';         Vs = 'Megashark';        Bullet = 12; Mult = 1 },
    @{ Gun = 'TwinVortexSMG';      Vs = 'Megashark';        Bullet = 12; Mult = 1 },
    @{ Gun = 'FrostSweeper';       Vs = 'Megashark';        Bullet = 12; Mult = 1 },
    @{ Gun = 'ChlorophyteAutogun'; Vs = 'Megashark';        Bullet = 12; Mult = 1 },
    # After Plantera; the Martian Saucer and the pillars (the Chain Gun is the last single-bullet gun
    # before the Moon Lord: the Vortex Beater fires from its held projectile on its own clock).
    @{ Gun = 'SpectralShredder';   Vs = 'Venus Magnum';     Bullet = 15; Mult = 1 },
    @{ Gun = 'StormMinigun';       Vs = 'Chain Gun';        Bullet = 15; Mult = $thunder },
    @{ Gun = 'VortexRipper';       Vs = 'Chain Gun';        Bullet = 15; Mult = $letGo },
    # After the Moon Lord.
    @{ Gun = 'SingularityBarrage'; Vs = 'S.D.M.G.';         Bullet = 20; Mult = $collapse }
)

$report = @()
foreach ($row in $line) {
    $s = $src[$row.Gun]
    $m = [regex]::Match($s, 'SetGunDefaults\((\d+), (\d+),')
    if (-not $m.Success) { throw "$($row.Gun) must set its damage and use time through SetGunDefaults(damage, useTime, ...)." }
    $damage = [double]$m.Groups[1].Value
    $useTime = [double]$m.Groups[2].Value
    $b = [regex]::Match($s, 'BulletsPerShot => (\d+);')
    $bullets = if ($b.Success) { [double]$b.Groups[1].Value } else { 1.0 }
    if ($row.Extra) { $bullets += $row.Extra }

    $ours = ($damage + $row.Bullet) * $bullets * $row.Mult * 60 / $useTime
    $v = $vanilla[$row.Vs]
    $theirs = ($v[0] + $row.Bullet) * $v[2] * 60 / $v[1]
    $ratio = $ours / $theirs
    $report += "{0} {1:0.00}x {2}" -f $row.Gun, $ratio, $row.Vs

    if ($ratio -lt $floor - 0.0001 -or $ratio -gt $cap + 0.0001) {
        throw ("{0}: {1:0} DPS is {2:0.00}x the {3}'s {4:0} -- a Gunslinger gun sits between {5}x and {6}x the vanilla gun of its stage." -f $row.Gun, $ours, $ratio, $row.Vs, $theirs, $floor, $cap)
    }
}

# Every family is in the arsenal: four pistols, four rifles, three shotguns, four hoses.
$counts = @{ Pistol = 0; Rifle = 0; Shotgun = 0; Suppression = 0 }
foreach ($g in $src.Keys) {
    $f = [regex]::Match($src[$g], 'public override GunFamily Family => GunFamily\.(\w+);')
    if (-not $f.Success) { throw "$g must say its family (GunFamily) -- how it reads the weak points." }
    $counts[$f.Groups[1].Value]++
}
if ($counts.Pistol -ne 4 -or $counts.Rifle -ne 4 -or $counts.Shotgun -ne 3 -or $counts.Suppression -ne 4) {
    throw "The arsenal is 4 pistols, 4 rifles, 3 shotguns and 4 hoses (found $($counts.Pistol)/$($counts.Rifle)/$($counts.Shotgun)/$($counts.Suppression))."
}
foreach ($g in @("Chatterbox", "Autoloader", "FrostSweeper")) {
    if ($src[$g] -notmatch 'BulletsPerShot => [3-9];') { throw "$g is a shotgun: three pellets or more a blast (POINT BLANK needs three)." }
}
if ($src.VortexRipper -match 'LunarBar') { throw "The Vortex Ripper is the pillars' gun: vortex fragments, no Luminite (the Moon Lord's)." }

Write-Host ("Gun DPS source smoke test passed: " + ($report -join "; "))

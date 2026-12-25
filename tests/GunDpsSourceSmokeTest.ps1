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
# What a signature adds on ONE foe counts (MagicDps's and BowDps's rule), and since every gun fights in its own
# way (D-077, 2026-12-24) it is counted twice:
#
#   PLAIN, the trigger held and nothing else, 0.85x to 1x. In it is what comes by itself: the Scrap Pistol's eight
#   rounds, its throw and the time its bits take to come home; the Chatterbox's point blank (+20%: a scattergun is
#   fired up close); the Autoloader's extra pellets (one blast in three); the Mythril's cylinder filling; the storm's
#   bolts once it is whole; the Singularity's five cannons once they are open.
#   PLAYED, its gesture done well over and over, at most 1.7x (D-025) and more than plain: the owner wants the
#   way each one fights to pay.
#
# What the others add elsewhere -- burns, poison, frost, pierce, spores, a bigger sight, Dead Eye's rest, the
# walls -- is a status or another foe's, not this foe's.

$repoRoot = Split-Path -Parent $PSScriptRoot
$guns = Join-Path $repoRoot "Content\Items\Weapons\Ranger"
$floor = 0.85
$cap = 1.0
$most = 1.7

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

function C($gun, $name) { Const $src[$gun] $name $gun }
function UseOf($gun) { [double][regex]::Match($src[$gun], 'SetGunDefaults\(\d+, (\d+),').Groups[1].Value }

# eight rounds and the throw, over their time and the time it takes to be a pistol again
$rounds = C ScrapPistol Rounds; $t = UseOf ScrapPistol
$scrap = ($rounds + (C ScrapPistol ThrowShare)) * $t / ($rounds * $t + (C ScrapPistol RebuildTicks))
# six rounds, and the cylinder fills by itself
$six = C MythrilRipper Rounds; $t = UseOf MythrilRipper
$fill = $six * $t / ($six * $t + (C MythrilRipper FillTicks))
$close = 1 + (Const $src.Chatterbox "CloseBonus" "Chatterbox")
$extra = (Const $src.Autoloader "ExtraPellets" "Autoloader") / (Const $src.Autoloader "ExtraEvery" "Autoloader")
$storm = 1 + (C StormMinigun BoltShare) / (C StormMinigun BoltEvery)
# A round the Vortex Ripper let go from its stasis hits a little harder (D-077): counted as if all did.
$letGo = Const $src.VortexRipper "LetGoBonus" "VortexRipper"
$cannons = 1 + (C SingularityBarrage Cannons) * (C SingularityBarrage CannonShare) * (UseOf SingularityBarrage) / (C SingularityBarrage CannonEvery)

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
    @{ Gun = 'MythrilRipper';      Vs = 'Uzi';              Bullet = 12; Mult = $fill },
    # After the mechanical bosses, and chlorophyte before Plantera.
    @{ Gun = 'Suppressor';         Vs = 'Megashark';        Bullet = 12; Mult = 1 },
    @{ Gun = 'TwinVortexSMG';      Vs = 'Megashark';        Bullet = 12; Mult = 1 },
    @{ Gun = 'FrostSweeper';       Vs = 'Megashark';        Bullet = 12; Mult = 1 },
    @{ Gun = 'ChlorophyteAutogun'; Vs = 'Megashark';        Bullet = 12; Mult = 1 },
    # After Plantera; the Martian Saucer and the pillars (the Chain Gun is the last single-bullet gun
    # before the Moon Lord: the Vortex Beater fires from its held projectile on its own clock).
    @{ Gun = 'SpectralShredder';   Vs = 'Venus Magnum';     Bullet = 15; Mult = 1 },
    @{ Gun = 'StormMinigun';       Vs = 'Chain Gun';        Bullet = 15; Mult = $storm },
    @{ Gun = 'VortexRipper';       Vs = 'Chain Gun';        Bullet = 15; Mult = $letGo },
    # After the Moon Lord.
    @{ Gun = 'SingularityBarrage'; Vs = 'S.D.M.G.';         Bullet = 20; Mult = $cannons }
)

$report = @(); $plain = @{}; $scale = @{}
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
    # one bullet of this gun a tick, in times the vanilla gun: what the played cycles are counted in
    $plain[$row.Gun] = $ratio; $scale[$row.Gun] = ($damage + $row.Bullet) * 60 / $theirs

    if ($ratio -lt $floor - 0.0001 -or $ratio -gt $cap + 0.0001) {
        throw ("{0}: {1:0} DPS is {2:0.00}x the {3}'s {4:0} -- a Gunslinger gun sits between {5}x and {6}x the vanilla gun of its stage." -f $row.Gun, $ours, $ratio, $row.Vs, $theirs, $floor, $cap)
    }
}

# --- Played well: bullets' worth on one foe over the ticks they take ------------------------------------------
function Played($gun, $worth, $ticks) {
    $r = $worth * $scale[$gun] / $ticks
    $script:report += "{0} played {1:0.00}x" -f $gun, $r
    if ($r -gt $most + 0.0001) { throw ("{0}: played well it is {1:0.00}x the vanilla gun of its stage -- {2}x is the most (D-025)." -f $gun, $r, $most) }
    if ($r -lt $plain[$gun] - 0.0001) { throw ("{0}: played well it is {1:0.00}x and with the trigger held {2:0.00}x -- its own way must pay (D-018)." -f $gun, $r, $plain[$gun]) }
}
# thrown whole: the share and what every round left adds
Played ScrapPistol ((C ScrapPistol ThrowShare) + (C ScrapPistol RoundShare) * $rounds) (C ScrapPistol RebuildTicks)
# five shots in, both hands in turn
Played TwinDerringer 2 ((UseOf TwinDerringer) / (1 + (C TwinDerringer RhythmMost) * (C TwinDerringer RhythmPace)))
# the viper on the foe all its time, and every fang harder while it is
$v = C RattlerSMG ViperTicks; $t = UseOf RattlerSMG
Played RattlerSMG ((C RattlerSMG ViperShare) + (1 + (C RattlerSMG MarkBonus)) * ($v - $t) / $t) $v
# a bite, Both Barrels at twice the pace, and plain blasts until it is hungry again
$t = UseOf Chatterbox; $rest = C Chatterbox BiteRest
Played Chatterbox ((C Chatterbox BiteShare) + (C Chatterbox BothBarrelsPellets) * $close + 4 * $close * ($rest - $t) / $t) $rest
# the lever, then the hot round and its blast (its foe in the ring too: the most it can be)
$t = UseOf HellfireRepeater
Played HellfireRepeater ((C HellfireRepeater TwirlShare) + (C HellfireRepeater HotShare) + (C HellfireRepeater BlastShare)) ($t + (C HellfireRepeater TwirlTicks))
# off the ground every blast has them all
Played Autoloader (5 + (C Autoloader ExtraPellets)) (UseOf Autoloader)
# shut in the bright stretch: a golden round and five more; and the same six fanned
$t = UseOf MythrilRipper; $shut = (C MythrilRipper GlintFrom) * (C MythrilRipper FillTicks); $worth = $six - 1 + (C MythrilRipper GoldenShare)
Played MythrilRipper $worth ($six * $t + $shut)
$pace = [regex]::Match($src.MythrilRipper, 'const float FanPace = 1f / (\d)f;'); if (-not $pace.Success) { throw "MythrilRipper has no FanPace (1f / Nf)." }
Played MythrilRipper ($worth * (C MythrilRipper FanShare)) ($six * $t / [double]$pace.Groups[1].Value + $shut)
# a shot out of the shadow, again and again
Played Suppressor (C Suppressor ShadowShare) ((UseOf Suppressor) + (C Suppressor VanishTicks))
# both guns on one foe through the kata (they look for others first), then the trigger until the next
$k = C TwinVortexSMG KataTicks; $rest = C TwinVortexSMG KataRest
Played TwinVortexSMG (2 * (C TwinVortexSMG KataShare) * $k / (C TwinVortexSMG BeatTicks) + 2 * $rest / (UseOf TwinVortexSMG)) ($k + $rest)
# the flower and the ghost shoot when it does
Played ChlorophyteAutogun (1 + (C ChlorophyteAutogun SeedShare)) (UseOf ChlorophyteAutogun)
Played SpectralShredder (1 + (C SpectralShredder GhostShare)) (UseOf SpectralShredder)
# gathered from nothing, its bolts half of what they will be, and let go
$t = UseOf StormMinigun; $shots = 1 / (C StormMinigun ChargePerShot)
Played StormMinigun ($shots * (1 + (C StormMinigun BoltShare) / (C StormMinigun BoltEvery) / 2) + (C StormMinigun BreakShare)) ($shots * $t + (C StormMinigun LetGoTicks))
# five cannons opened one after another, and called into one
$n = C SingularityBarrage Cannons; $t = UseOf SingularityBarrage; $open = $n * (C SingularityBarrage CannonOpens)
Played SingularityBarrage ($open / $t * (1 + ($cannons - 1) / 2) + $n * (C SingularityBarrage CollapseShare)) ($open + (C SingularityBarrage CallTicks))
# a wall broken is worth no more than the blast it took to raise it: it is a wall
if ((C FrostSweeper Splinters) * (C FrostSweeper SplinterShare) -gt 6) { throw "The Frost Sweeper's splinters outdo the blast its wall costs." }

# The Training Pistol (the Gunslinger's promotion, the first of hardmode) beside the Phoenix Blaster, cursed bullets on both.
$tp = Get-Content -Raw (Join-Path $repoRoot "Content\Items\Weapons\Promotion\TrainingPistol.cs")
$d = [double][regex]::Match($tp, 'Item\.damage = (\d+);').Groups[1].Value; $t = [double][regex]::Match($tp, 'Item\.useTime = (\d+);').Groups[1].Value
$p = $vanilla['Phoenix Blaster']; $theirs = ($p[0] + 12) * 60 / $p[1]; $one = ($d + 12) * 60 / $theirs
$bell = ((Const $tp BellLeast TrainingPistol) + (Const $tp BellMost TrainingPistol)) / 2; $rest = Const $tp DuelRest TrainingPistol
$r = $one / $t; $duel = ((Const $tp DrawShare TrainingPistol) + $rest / $t) * $one / ($bell + $rest)
$report += "TrainingPistol {0:0.00}x Phoenix Blaster, its duels {1:0.00}x" -f $r, $duel
if ($r -lt $floor -or $r -gt $cap -or $duel -gt $most -or $duel -lt $r) { throw ("The Training Pistol is {0:0.00}x the Phoenix Blaster, {1:0.00}x with its duels won: between {2} and {3}, and at most {4}." -f $r, $duel, $floor, $cap, $most) }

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

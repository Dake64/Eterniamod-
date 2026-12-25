$ErrorActionPreference = "Stop"

# BOW DPS (2026-10-02, the Archer pass; the plan the owner took: "balancear los 16 arcos entre
# 0,85x y 1x del arco vanilla de su etapa"). The audit found the Archer's bows running from 0.5x
# (Temple Judgement, beside the Tsunami) to 2.4x (the Falcon Bow, beside the Demon Bow): the early
# ones were fast bows at full damage, and the arrow's own damage, counted on every shot, doubled
# them; the late ones had never been set beside the Tsunami's five arrows.
#
# The rule: an Archer bow's damage per second -- (its damage + the arrow's) x the hits a shot lands
# on one foe x shots a second -- sits between 0.85x and 1x the vanilla bow of its stage, measured
# the same way with the same arrow. The class (Concentration, the prey, the Hawk's Eye, the
# distance), the tree and the gear go on top, so the bow alone must not carry it.
#
# The vanilla bows, read from Terraria 1.4.4.9's own code (the game tModLoader runs):
#   * one arrow a shot, at the item's use time -- except
#   * the Chlorophyte Shotbow: two arrows, and a third one shot in three (7/3);
#   * the Tsunami: five arrows a shot, side by side on parallel courses (only their starting
#     points fan out, 23 pixels at most), so all five strike one foe;
#   * the Phantasm: four arrows a shot, every 24 ticks at first, then 22, 20, and every 18 once it
#     has been drawn for two seconds -- counted at 18.
# The arrow, the same on both sides: wooden (5) to start, flaming (7) through the first bosses,
# hellfire (13) from the Underworld to the Wall, cursed or ichor (16) through hardmode, luminite
# (15) after the Moon Lord.
#
# What a signature adds on ONE foe counts (MagicDps's rule): the Woodland Longbow's distance (+20%,
# counted in full), the Falcon Bow's third arrow (+30% one shot in three), the Jungle Stinger's bite
# into poison (+15%), the Dragonbone's dragon (60% of the arrow, once a foe). A signature of the
# PERFECT SHOT -- every arrow inside the Hawk's Eye since 2026-10-02 -- counts at the eye's share
# of the time with nothing bought (five seconds of every fifteen): the Celestial Horizon's rain
# (five stars at 40%, every eighth Perfect Shot) and the Eternal Horizon's Constellation Arrow
# (every third Perfect Shot, up to twice as hard). What the others add elsewhere -- the blasts, the
# shockwaves, the pierce, the freeze, the debuffs -- is a group's or a status, not this foe's damage.

$repoRoot = Split-Path -Parent $PSScriptRoot
$weapons = Join-Path $repoRoot "Content\Items\Weapons"
$floor = 0.85
$cap = 1.0

function Read-File($relative) {
    $path = Join-Path $repoRoot $relative
    if (-not (Test-Path $path)) { throw "Missing expected file: $relative" }
    Get-Content -Raw $path
}

function Const($relative, $name) {
    $m = [regex]::Match((Read-File $relative), "public const (?:float|int) $name = ([0-9.]+)f?;")
    if (-not $m.Success) { throw "$relative has no constant $name (BowDps reads it)." }
    [double]$m.Groups[1].Value
}

# Vanilla 1.4.4.9: damage, ticks between shots, arrows a shot.
$vanilla = @{
    'Iron Bow'            = @(8, 28, 1.0)
    'Demon Bow'           = @(14, 25, 1.0)
    "Bee's Knees"         = @(23, 23, 1.0)
    'Molten Fury'         = @(31, 22, 1.0)
    'Cobalt Repeater'     = @(35, 23, 1.0)
    'Mythril Repeater'    = @(39, 20, 1.0)
    'Adamantite Repeater' = @(42, 18, 1.0)
    'Chlorophyte Shotbow' = @(34, 19, (7.0 / 3.0))
    'Tsunami'             = @(53, 24, 5.0)
    'Phantasm'            = @(50, 18, 4.0)
}

# The signatures' numbers, read from the code that does them.
$bows = "Content\Items\Weapons\Ranger"
$hunt = "Content\Progression\ArcherHunt.cs"
$eyeShare = (Const $hunt "EyeTicks") / ((Const $hunt "EyeTicks") + (Const $hunt "EyeRest"))
$far = Const "$bows\WoodlandLongbow.cs" "FarBonus"
$falcon = (Const "$bows\FalconBow.cs" "Bonus") / (Const "$bows\FalconBow.cs" "Every")
$wasp = Const "$bows\JungleStinger.cs" "WaspShare"                                                              # a wasp an arrow, once the hive hangs
$break = (Const "$bows\Frostpiercer.cs" "BreakShare") / ((Const "$bows\Frostpiercer.cs" "IceArrows") + 1)     # the arrow after the fourth breaks the ice
$dragon = Const "$bows\DragonboneBow.cs" "DragonShare"
$rain = (Const "$bows\CelestialHorizon.cs" "Stars") * (Const "$bows\CelestialHorizon.cs" "StarShare") / (Const "$bows\CelestialHorizon.cs" "StarRainEvery")
$constellation = (1 + (Const "Content\Projectiles\Ranger\ConstellationArrow.cs" "MaxDistanceBonus")) / (Const "$bows\EternalHorizon.cs" "ConstellationEvery")

$line = @(
    # The start: wood and gel, the first ores.
    @{ Bow = 'Ranger\HuntersBranch';        Vs = 'Iron Bow';            Arrow = 5;  Hits = 1 },
    # The Eye of Cthulhu and the evil bars: the Merchant, the sky, the jungle.
    @{ Bow = 'Ranger\WoodlandLongbow';      Vs = 'Demon Bow';           Arrow = 7;  Hits = 1 + $far },
    @{ Bow = 'Ranger\FalconBow';            Vs = 'Demon Bow';           Arrow = 7;  Hits = 1 + $falcon },
    @{ Bow = 'Ranger\WindWhisper';          Vs = 'Demon Bow';           Arrow = 7;  Hits = 1 },
    @{ Bow = 'Ranger\JungleStinger';        Vs = 'Demon Bow';           Arrow = 7;  Hits = 1 + $wasp },
    # The Eater of Worlds and the Brain (their scales and samples), the Queen Bee's stage.
    @{ Bow = 'Ranger\CorruptHunter';        Vs = "Bee's Knees";         Arrow = 7;  Hits = 1 },
    @{ Bow = 'Ranger\CrimsonHunter';        Vs = "Bee's Knees";         Arrow = 7;  Hits = 1 },
    # The Underworld; the Wall and the promotion.
    @{ Bow = 'Ranger\MoltenLongbow';        Vs = 'Molten Fury';         Arrow = 13; Hits = 1 },
    @{ Bow = 'Promotion\Longbow';           Vs = 'Cobalt Repeater';     Arrow = 13; Hits = 1 },
    # Hardmode: the bars, the mimics, the mechanical bosses.
    @{ Bow = 'Ranger\MythrilPrecisionBow';  Vs = 'Mythril Repeater';    Arrow = 16; Hits = 1 },
    @{ Bow = 'Ranger\Frostpiercer';         Vs = 'Adamantite Repeater'; Arrow = 16; Hits = 1 + $break },
    @{ Bow = 'Ranger\ChlorophyteSniperBow'; Vs = 'Chlorophyte Shotbow'; Arrow = 16; Hits = 1 },
    # After Plantera: Mothron, Golem, Duke Fishron, the pillars.
    @{ Bow = 'Ranger\EclipseRecurve';       Vs = 'Tsunami';             Arrow = 16; Hits = 1 },
    @{ Bow = 'Ranger\TempleJudgement';      Vs = 'Tsunami';             Arrow = 16; Hits = 1 },
    @{ Bow = 'Ranger\DragonboneBow';        Vs = 'Tsunami';             Arrow = 16; Hits = 1 + $dragon },
    @{ Bow = 'Ranger\CelestialHorizon';     Vs = 'Tsunami';             Arrow = 16; Hits = 1 + $rain * $eyeShare },
    # The Moon Lord.
    @{ Bow = 'Ranger\EternalHorizon';       Vs = 'Phantasm';            Arrow = 15; Hits = 1 + $constellation * $eyeShare }
)

# Every Archer bow is measured: a new one joins the list with its stage.
$listed = @($line | ForEach-Object { Split-Path -Leaf $_.Bow })
foreach ($file in Get-ChildItem -Path (Join-Path $weapons "Ranger") -Filter *.cs) {
    if ($file.BaseName -eq 'ArcherBow') { continue }
    if ((Get-Content -Raw $file.FullName) -match ':\s*ArcherBow\b' -and $listed -notcontains $file.BaseName) {
        throw "$($file.BaseName) is an Archer bow with no stage here: add it to BowDps with the vanilla bow it stands beside."
    }
}

$report = @()
foreach ($w in $line) {
    $c = Get-Content -Raw (Join-Path $weapons "$($w.Bow).cs")
    $m = [regex]::Match($c, 'SetBowDefaults\((\d+),\s*(\d+)')
    if ($m.Success) {
        $damage = [int]$m.Groups[1].Value
        $useTime = [int]$m.Groups[2].Value
    }
    else {
        $damage = [int][regex]::Match($c, 'Item\.damage = (\d+);').Groups[1].Value
        $useTime = [int][regex]::Match($c, 'Item\.useTime = (\d+);').Groups[1].Value
    }
    if ($damage -le 0 -or $useTime -le 0) { throw "$($w.Bow): no damage or use time found." }

    $v = $vanilla[$w.Vs]
    $ref = ($v[0] + $w.Arrow) * $v[2] * 60.0 / $v[1]
    $dps = ($damage + $w.Arrow) * $w.Hits * 60.0 / $useTime
    $ratio = $dps / $ref
    $report += "{0} {1:0.00}x" -f (Split-Path -Leaf $w.Bow), $ratio
    if ($ratio -gt $cap + 1e-9 -or $ratio -lt $floor - 1e-9) {
        throw ("{0}: {1:0} damage per second (({2} + {3}) x {4:0.###} hits every {5} ticks) is {6:0.00}x the {7} ({8} + {3}, {9:0.##} arrows every {10} ticks: {11:0}); a bow sits at {12}x to {13}x its stage." -f `
            $w.Bow, $dps, $damage, $w.Arrow, $w.Hits, $useTime, $ratio, $w.Vs, $v[0], $v[2], $v[1], $ref, $floor, $cap)
    }
}

# --- The signatures count what they do --------------------------------------------------------------
$falconBow = Read-File "$bows\FalconBow.cs"
if ($falconBow -match 'override void ModifyWeapon(Damage|Crit)' -or
    $falconBow -notmatch 'prey == null \|\| \+\+shotCounter % Every != 0' -or $falconBow -notmatch 'cast\.Cast<Falcon>\([^;]*, 1f \+ Bonus,' -or $falconBow -notmatch 'made\.CritChance \+= BonusCrit;') {
    throw "The Falcon Bow counts its arrows where they are loosed (Gesture), and the third is a falcon, Bonus harder: ModifyWeaponDamage is asked for every tooltip, and the rhythm drifted."
}
$celestial = Read-File "$bows\CelestialHorizon.cs"
if ($celestial -notmatch 'if \(perfect && \+\+perfectShots % StarRainEvery == 0 &&' -or $celestial -notmatch 'shot\.signatureShot = false;' -or
    $celestial -notmatch 'for \(int i = 0; i < Stars; i\+\+\)' -or $celestial -notmatch '\(int\)\(arrow\.damage \* StarShare\)') {
    throw "The Celestial Horizon calls its rain every StarRainEvery Perfect Shots, Stars stars at StarShare, once an arrow."
}
$eternal = Read-File "$bows\EternalHorizon.cs"
if ($eternal -notmatch '\+\+perfectShots % ConstellationEvery != 0') { throw "The Eternal Horizon looses a Constellation Arrow every ConstellationEvery Perfect Shots." }
foreach ($proj in @("SpectralDragon", "ConstellationArrow")) {
    if ((Read-File "Content\Projectiles\Ranger\$proj.cs") -notmatch 'Projectile\.localNPCHitCooldown = -1;') { throw "$proj strikes every foe once: on a cooldown it struck a boss again while crossing it." }
}
if ((Read-File "Content\Projectiles\Ranger\ConstellationArrow.cs") -notmatch 'return 1f \+ MathHelper\.Clamp\(blocks / FullDistanceTiles, 0f, 1f\) \* MaxDistanceBonus;') {
    throw "The Constellation Arrow's distance bonus is MaxDistanceBonus at most (BowDps counts it in full)."
}
if ((Read-File "Content\Projectiles\Ranger\BowMoves\DragonDraw.cs") -notmatch 'Send<SpectralDragon>\([^;]*DragonboneBow\.DragonShare\)') { throw "The dragon strikes for DragonShare of the arrow." }
if ((Read-File "Content\Projectiles\Ranger\BowMoves\StingerHive.cs") -notmatch 'JungleStinger\.WaspShare') { throw "The Jungle Stinger's wasps strike for WaspShare of the arrow." }
if ((Read-File "$bows\WoodlandLongbow.cs") -notmatch '\* FarBonus;') { throw "The Woodland Longbow's distance bonus is FarBonus at most." }

# --- The arrow knows its bow on every client ----------------------------------------------------------
$bowGlobal = Read-File "Content\Globals\ArcherBowGlobalProjectile.cs"
if ($bowGlobal -notmatch 'public override bool AppliesToEntity\(Projectile entity, bool lateInstantiation\) => lateInstantiation && entity\.arrow;' -or
    $bowGlobal -notmatch 'source is not EntitySource_ItemUse_WithAmmo use \|\| use\.Item\?\.ModItem is not ArcherBow' -or
    $bowGlobal -notmatch 'binaryWriter\.Write\(bowType\);\s*bitWriter\.WriteBit\(perfectArrow\);' -or
    $bowGlobal -notmatch 'bowType = binaryReader\.ReadInt32\(\);\s*perfectArrow = bitReader\.ReadBit\(\);') {
    throw "An Archer bow's arrow learns its bow where it is loosed (OnSpawn, before it is sent) and carries it to every client (Send/ReceiveExtraAI)."
}
if ((Read-File "$bows\ArcherBow.cs") -match 'g\.bowType = Type;') { throw "ArcherBow.Shoot no longer sets the bow after the arrow is sent: OnSpawn does, before." }

# --- The tooltips say it, with the numbers ------------------------------------------------------------
$hjson = Read-File "en-US.hjson"
foreach ($promise in @(
    "striking every foe in its path once for 60% of the arrow's damage.",
    "Every eighth Perfect Shot calls a rain of five stars onto the target, each 40% of the arrow's damage.",
    "Every third Perfect Shot looses a Constellation Arrow:")) {
    if ($hjson -notmatch [regex]::Escape($promise)) { throw "A bow's tooltip no longer says '$promise'." }
}
if ($hjson -match "Every Perfect Shot looses a Constellation Arrow|Perfect Shots call a rain of stars|A starter bow\. Fast") { throw "A bow's tooltip still promises the old signature." }

# What a bow does (D-077) is said by BowSignatures, with the constants its code uses.
$signs = Read-File "Content\Progression\BowSignatures.cs"
foreach ($pin in 'WoodlandLongbow.FarBonus', '1f + FalconBow.Bonus', 'FalconBow.BonusCrit', 'JungleStinger.WaspShare', 'Frostpiercer.BreakShare', 'MythrilPrecisionBow.DepthBonus', 'DragonboneBow.CoilShare', 'EternalHorizon.CutShare') {
    if (-not $signs.Contains($pin)) { throw "BowSignatures must say $pin (D-040)." }
}

# --- PLAYED (D-077, 2026-12-24): the most each bow gives ONE foe with its gesture done well, over its plain string ---
# Never past 1.7x the vanilla bow of its stage (D-025).
function B($bow, $name) { Const "$bows\$bow.cs" $name }
$mythDepth = 0; for ($i = 1; $i -lt (B 'MythrilPrecisionBow' 'Deepest'); $i++) { $mythDepth += $i * (B 'MythrilPrecisionBow' 'DepthBonus') }
$longThree = [double][regex]::Match((Read-File "Content\Items\Weapons\Promotion\Longbow.cs"), '(?:3|>= 3|_) => ([0-9.]+)f').Groups[1].Value
$played = @{
    HuntersBranch        = [Math]::Max((B 'HuntersBranch' 'MovingPace'), 1 + (B 'HuntersBranch' 'StillBonus'))
    WoodlandLongbow      = (B 'WoodlandLongbow' 'HighShare')
    FalconBow            = (3 * (B 'FalconBow' 'Every') + 3 * (B 'FalconBow' 'Bonus') + 3 * (B 'FalconBow' 'WhistleShare')) / (3 * (B 'FalconBow' 'Every') + (B 'FalconBow' 'Bonus') * 3 + 0.8)
    WindWhisper          = 1 + (B 'WindWhisper' 'SpeedBonus')
    CorruptHunter        = (B 'CorruptHunter' 'LeapShare')
    CrimsonHunter        = ((B 'CrimsonHunter' 'Barbs') * (1 + (B 'CrimsonHunter' 'BarbShare'))) / ((B 'CrimsonHunter' 'Barbs') + 1)
    MoltenLongbow        = 1 + (B 'MoltenLongbow' 'AlightBonus') + (B 'MoltenLongbow' 'CurtainShare')
    Longbow              = $longThree / (3 * (Const "Content\Items\Weapons\Promotion\Longbow.cs" 'BreathUses'))
    MythrilPrecisionBow  = ((B 'MythrilPrecisionBow' 'Deepest') + $mythDepth + (B 'MythrilPrecisionBow' 'ThroughShare')) / (B 'MythrilPrecisionBow' 'Deepest')
    ChlorophyteSniperBow = ((B 'ChlorophyteSniperBow' 'RootDepth') * (1 + (B 'ChlorophyteSniperBow' 'SqueezeShare'))) / ((B 'ChlorophyteSniperBow' 'RootDepth') + 1)
    EclipseRecurve       = ((B 'EclipseRecurve' 'Most') + 1 + (B 'EclipseRecurve' 'Most') * (B 'EclipseRecurve' 'EclipseShare')) / ((B 'EclipseRecurve' 'Most') + 1)
    TempleJudgement      = 1 + (B 'TempleJudgement' 'BeamShare') * 15 / (B 'TempleJudgement' 'BeamEvery')
    DragonboneBow        = (1 + 2 * (B 'DragonboneBow' 'CoilShare')) / ((B 'DragonboneBow' 'DrawUses') * (1 + $dragon))
    CelestialHorizon     = (B 'CelestialHorizon' 'Falling') * (B 'CelestialHorizon' 'FallShare')
    EternalHorizon       = (B 'EternalHorizon' 'CutShare') / ((B 'EternalHorizon' 'DrawUses') * (1 + $constellation * $eyeShare))
}
$best = @()
foreach ($row in $report) {
    $name, $x = $row -split ' '
    if (-not $played.ContainsKey($name)) { continue }
    $worth = [double]($x.TrimEnd('x')) * $played[$name]
    $best += "{0} {1:0.00}x" -f $name, $worth
    if ($worth -gt 1.7) { throw ("{0} played well is worth {1:0.00}x the vanilla bow of its stage: 1.7x at most (D-025)." -f $name, $worth) }
}

Write-Host ("Bow DPS source smoke test passed ($($line.Count) bows at ${floor}x to ${cap}x the vanilla bow of their stage: " + ($report -join ", ") + "; played well: " + ($best -join ", ") + ").")

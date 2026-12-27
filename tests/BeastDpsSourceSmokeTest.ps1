$ErrorActionPreference = "Stop"

# BEAST TAMER DPS (2026-12-08, D-053 step 8; the owner: "haz todo el beast tamer ya luego lo pruebo",
# the plan in docs/beast-tamer-taming.md section 8). Two things are weighed against vanilla 1.4.4.9:
#
# 1. EVERY TAMEABLE SPECIES, fresh (quality 0, level 1), per minion SLOT, on ONE foe: its damage x
#    the strikes a second (a biter, flyer or swimmer touches the foe every ContactHitCooldown ticks,
#    on its own clock, so the two small ones of a slot both strike; the Hornet stings every
#    StingTicks) + its plain shot (ShotDamage of its damage every ShotTicks), divided by its slots,
#    sits at 0.85x-1x the vanilla summon of its stage -- the same peers as the Advanced Summoner's
#    legion staves (tests/SummonDpsSourceSmokeTest.ps1), so two Summoners of one stage weigh alike.
#    Quality and level add up to +15% each on top (a perfect creature at its ceiling: 1.3x at most,
#    under D-025's 1.7x); the branch, the gear and the PRIMAL FORM go on top of that.
#
# 2. THE BEAST TAMER'S WHIPS, damage x swings a second: a COMBAT whip (it opens the beast wound) at
#    0.85x-1x the vanilla whip of its stage; a TAMER whip (it heals your creatures) at 0.70x-0.85x --
#    the heal is what it is for.
#
# What it measured on 2026-12-08, before the step: the surface creatures 1.07x-1.29x the Finch
# Staff; the cavern ones 0.63x-0.88x the Flinx Staff and the Hornet 0.25x (a sting every 45 ticks);
# the Hydra 0.49x and the Star Dragon 0.66x their peers; the Feral Lash 1.44x Durendal; the Savage
# Lash, chlorophyte alone (after the mechanical bosses), 1.94x Durendal -- past D-025's cap; the
# Beastcaller, a tamer whip, 1.33x the Cool Whip. And every level gave +3% (a Star Dragon at its
# 30: +87%).
#
# What does NOT count, as in SummonDps: a burn, a poison, a chill or a slow on the foe (the Hellbat,
# the Phoenix, the Ice Bat), the beast wound's bleeding, knockback, a shot that strikes OTHER foes,
# and the PRIMAL FORM (the spender, D-018).
#
# The vanilla numbers, read from Terraria 1.4.4.9's own code (tools\xnbdump --itemstats / --projstats):
#   summons (damage, ticks between one minion's hits on one foe) -- see SummonDpsSourceSmokeTest:
#     Finch 7/15, Flinx 8/10, Vampire Frog 11/10, Spider 26/15, Pirate 40/18, Raven 55/10
#   whips (DefaultToWhip damage, useTime): Cool Whip 45/30 (Souls of Light and Night and a Frost
#     Core, early hardmode), Durendal (SwordWhip) 55/28 (Hallowed Bars), Dark Harvest (ScytheWhip)
#     100/27 (the Pumpkin Moon, after Plantera), Kaleidoscope (RainbowWhip) 180/30 (the Empress).
# The Moon Lord's stage has no simple vanilla peer: 1.2x the Raven Staff for a creature (as the
# legion's), and the Kaleidoscope -- the strongest whip vanilla gives -- for a whip. PROVISIONAL.

$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-File($relative) {
    $path = Join-Path $repoRoot $relative
    if (-not (Test-Path $path)) { throw "Missing expected file: $relative" }
    Get-Content -Raw $path
}

function Const($src, $name, $where) {
    $m = [regex]::Match($src, "public const (?:float|int) $name = ([0-9.]+)f?;")
    if (-not $m.Success) { throw "$where has no constant $name (BeastDps reads it)." }
    [double]$m.Groups[1].Value
}

$rules = Read-File "Content\Taming\TamingRules.cs"
$contact = Const $rules "ContactHitCooldown" "TamingRules"
$sting = Const $rules "StingTicks" "TamingRules"
$perQuality = Const $rules "DamagePerQuality" "TamingRules"
$levelCap = Const $rules "LevelDamageCap" "TamingRules"

# --- The rules the window was weighed with ------------------------------------------------------
if ([Math]::Abs($perQuality * 100 - 0.15) -gt 1e-9 -or [Math]::Abs($levelCap - 0.15) -gt 1e-9) {
    throw "Quality 100 and a creature at its ceiling add +15% each (D-053 section 8); raising either re-weighs every species."
}
if ($rules -notmatch 'LevelDamageCap \* \(Math\.Clamp\(level, 1, maxLevel\) - 1\) / \(maxLevel - 1\)' -or
    $rules -notmatch 'species\.BaseDamage \* \(1f \+ DamageBonus\(quality, level, species\.MaxLevel\)\)') {
    throw "The level's share is spread over the species' own ceiling, and added to the quality's (not multiplied)."
}
if ($rules -match 'DamagePerLevel') { throw "+3% for every level is gone: a Star Dragon at its 30 hit 87% harder." }
$minion = Read-File "Content\Projectiles\Summoner\TamedCreatureMinion.cs"
if ($minion -notmatch 'Projectile\.localNPCHitCooldown = TamingRules\.ContactHitCooldown;' -or
    $minion -notmatch '\+\+shootTimer >= TamingRules\.StingTicks') {
    throw "The tamed creature strikes on TamingRules' clocks (the window was weighed with them)."
}
if ($minion -notmatch 'Projectile\.usesLocalNPCImmunity = true;') { throw "Each creature keeps its own hit clock on a foe (two small ones in a slot both strike)." }

# --- 1. The species ------------------------------------------------------------------------------
$vanilla = [ordered]@{
    'Finch Staff'        = 7 * 60.0 / 15
    'Flinx Staff'        = 8 * 60.0 / 10
    'Vampire Frog Staff' = 11 * 60.0 / 10
    'Spider Staff'       = 26 * 60.0 / 15
    'Pirate Staff'       = 40 * 60.0 / 18
    'Raven Staff'        = 55 * 60.0 / 10
    'Moon Lord (1.2x Raven Staff)' = 1.2 * 55 * 60.0 / 10
}

# Its stage is where you first meet it.
$stage = [ordered]@{
    # The surface, from the first night.
    'Slime' = 'Finch Staff'; 'DemonEye' = 'Finch Staff'; 'CaveBat' = 'Finch Staff'; 'Vulture' = 'Finch Staff'; 'Crab' = 'Finch Staff'
    # The caverns and the biomes (spider nests, the underground desert and snow, the jungle, the ocean, the evil).
    'WallCreeper' = 'Flinx Staff'; 'AntlionCharger' = 'Flinx Staff'; 'SnowFlinx' = 'Flinx Staff'; 'IceBat' = 'Flinx Staff'
    'JungleBat' = 'Flinx Staff'; 'Hornet' = 'Flinx Staff'; 'Shark' = 'Flinx Staff'; 'EaterOfSouls' = 'Flinx Staff'; 'Crimera' = 'Flinx Staff'
    # The Underworld, before the Wall.
    'Hellbat' = 'Vampire Frog Staff'
    # Early hardmode.
    'Unicorn' = 'Spider Staff'; 'Pigron' = 'Spider Staff'; 'Basilisk' = 'Spider Staff'; 'Griffin' = 'Spider Staff'
    # After a mechanical boss.
    'Manticore' = 'Pirate Staff'; 'Phoenix' = 'Pirate Staff'
    # After Plantera.
    'Hydra' = 'Raven Staff'
    # After the Moon Lord.
    'StarDragon' = 'Moon Lord (1.2x Raven Staff)'
}

$speciesSrc = Read-File "Content\Taming\TameSpecies.cs"
$defaultShotTicks = Const ($speciesSrc -replace 'public (int|float) ShotTicks = ', 'public const $1 ShotTicks = ') "ShotTicks" "TameSpecies"
$defaultShotDamage = Const ($speciesSrc -replace 'public float ShotDamage = ', 'public const float ShotDamage = ') "ShotDamage" "TameSpecies"

$registry = Read-File "Content\Taming\TameSpeciesRegistry.cs"
$blocks = [regex]::Split($registry, 'new TameSpecies\s*\{') | Select-Object -Skip 1
if ($blocks.Count -ne $stage.Count) { throw "The registry holds $($blocks.Count) species and BeastDps weighs $($stage.Count): a new creature joins the list with its stage." }

$report = @()
foreach ($block in $blocks) {
    $id = [regex]::Match($block, 'Id = "(\w+)"').Groups[1].Value
    if (-not $stage.Contains($id)) { throw "$id has no stage in BeastDps: add it with the vanilla summon it stands beside." }
    $family = [regex]::Match($block, 'Family = TameFamily\.(\w+)').Groups[1].Value
    $damage = [double][regex]::Match($block, 'BaseDamage = (\d+)').Groups[1].Value
    $m = [regex]::Match($block, 'Slots = ([0-9.]+)f'); $slots = if ($m.Success) { [double]$m.Groups[1].Value } else { 1.0 }
    $m = [regex]::Match($block, 'ShotTicks = (\d+)'); $shotTicks = if ($m.Success) { [double]$m.Groups[1].Value } else { $defaultShotTicks }
    $m = [regex]::Match($block, 'ShotDamage = ([0-9.]+)f'); $shotShare = if ($m.Success) { [double]$m.Groups[1].Value } else { $defaultShotDamage }
    $shoots = $block -match '\bShot = ModContent'

    $strikes = if ($family -eq 'Shooter') { $damage * 60.0 / $sting } else { $damage * 60.0 / $contact }
    $shots = if ($shoots -and $shotTicks -gt 0) { $shotShare * $damage * 60.0 / $shotTicks } else { 0.0 }
    $perSlot = ($strikes + $shots) / $slots
    $ref = $vanilla[$stage[$id]]
    $ratio = $perSlot / $ref
    $report += "{0} {1:0.00}x" -f $id, $ratio

    if ($ratio -lt 0.85 - 1e-9 -or $ratio -gt 1.0 + 1e-9) {
        throw ("{0}: {1:0.0} damage a second a slot ({2} damage, {3} slots) is {4:0.00}x the {5} ({6:0.0}); a fresh creature sits at 0.85x-1x its stage." -f `
            $id, $perSlot, $damage, $slots, $ratio, $stage[$id], $ref)
    }
}

# --- 2. The whips --------------------------------------------------------------------------------
$whipPeers = @{
    'Cool Whip'    = 45 * 60.0 / 30
    'Durendal'     = 55 * 60.0 / 28
    'Dark Harvest' = 100 * 60.0 / 27
    'Kaleidoscope' = 180 * 60.0 / 30
}
$whips = @(
    @{ Name = 'BeastWhip';       Path = 'Content\Items\Weapons\Promotion\BeastWhip.cs'; Kind = 'tamer';  Vs = 'Cool Whip' }
    @{ Name = 'BeastcallerWhip'; Path = 'Content\Items\Weapons\Summoner\BeastcallerWhip.cs'; Kind = 'tamer';  Vs = 'Cool Whip' }
    @{ Name = 'FeralLash';       Path = 'Content\Items\Weapons\Summoner\FeralLash.cs';       Kind = 'combat'; Vs = 'Durendal' }
    @{ Name = 'SavageLash';      Path = 'Content\Items\Weapons\Summoner\SavageLash.cs';      Kind = 'combat'; Vs = 'Dark Harvest' }
    @{ Name = 'WildmendLash';    Path = 'Content\Items\Weapons\Summoner\WildmendLash.cs';    Kind = 'tamer';  Vs = 'Dark Harvest' }
    @{ Name = 'AlphasLash';      Path = 'Content\Items\Weapons\Summoner\AlphasLash.cs';      Kind = 'combat'; Vs = 'Kaleidoscope' }
)
foreach ($w in $whips) {
    $src = Read-File $w.Path
    $m = [regex]::Match($src, 'SetWhipDefaults\((\d+), (\d+)')
    if ($m.Success) { $damage = [double]$m.Groups[1].Value; $use = [double]$m.Groups[2].Value }
    else {
        $damage = [double][regex]::Match($src, 'Item\.damage = (\d+);').Groups[1].Value
        $use = [double][regex]::Match($src, 'Item\.useTime = (\d+);').Groups[1].Value
        if ($damage -le 0 -or $use -le 0) { throw "$($w.Name): no damage or use time found." }
    }
    $dps = $damage * 60.0 / $use
    $ratio = $dps / $whipPeers[$w.Vs]
    $lo = if ($w.Kind -eq 'combat') { 0.85 } else { 0.70 }
    $hi = if ($w.Kind -eq 'combat') { 1.0 } else { 0.85 }
    $report += "{0} {1:0.00}x" -f $w.Name, $ratio
    if ($ratio -lt $lo - 1e-9 -or $ratio -gt $hi + 1e-9) {
        throw ("{0} ({1} whip): {2} every {3} ticks is {4:0.0} a second, {5:0.00}x the {6}; a {1} whip sits at {7}x-{8}x its stage." -f `
            $w.Name, $w.Kind, $damage, $use, $dps, $ratio, $w.Vs, $lo, $hi)
    }
}

# The stage of a whip is its recipe's: when a player can hold it.
$savage = Read-File 'Content\Items\Weapons\Summoner\SavageLash.cs'
$wild = Read-File 'Content\Items\Weapons\Summoner\WildmendLash.cs'
foreach ($post in @(@{ N = 'SavageLash'; S = $savage }, @{ N = 'WildmendLash'; S = $wild })) {
    if ($post.S -notmatch 'AddIngredient\(ItemID\.Ectoplasm, \d+\)') { throw "$($post.N) is a post-Plantera whip: its Ectoplasm keeps it there (chlorophyte alone comes after the mechanical bosses)." }
}
if ((Read-File 'Content\Items\Weapons\Summoner\FeralLash.cs') -notmatch 'ItemID\.SwordWhip') { throw "The Feral Lash is the mechanical bosses': made from Durendal itself, which is twelve Hallowed Bars (D-094)." }
if ((Read-File 'Content\Items\Weapons\Summoner\AlphasLash.cs') -notmatch 'ItemID\.LunarBar') { throw "The Alpha's Lash is the Moon Lord's (Luminite)." }

Write-Host ("Beast DPS source smoke test passed ($($blocks.Count) species at 0.85x-1x their stage per slot, the whips in their windows: " + ($report -join ", ") + ").")

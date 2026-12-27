$ErrorActionPreference = "Stop"

# TECH SUMMONER DPS (2026-12-10, D-054 step 8; the owner: "si a todo", the plan in
# docs/tech-summoner-assemble.md). Three things are weighed against vanilla 1.4.4.9, the same way as the
# other two Summoners (tests/SummonDpsSourceSmokeTest.ps1, tests/BeastDpsSourceSmokeTest.ps1), so three
# Summoners of one stage weigh alike:
#
# 1. EVERY DRONE, per minion SLOT, on ONE foe: the kit's damage x the shots a second (one every
#    ShotCooldown ticks; a bolt, a railshot or a missile strikes that foe once), over the slots it takes
#    (one each until D-091, 2026-12-26: SummonSize), sits at 0.85x-1x the
#    vanilla summon of its stage. The suit (ASSEMBLE), the branch, the gear and the tiers go on top; the
#    drone alone matches vanilla at best. Each drone keeps its own rhythm (the Omega and the Repeater
#    quick, the Rail and the Missile slow and heavy); only the damage was moved.
#
# 2. THE TECH WHIPS, damage x swings a second: a combat whip at 0.85x-1x the vanilla whip of its stage.
#    As for the Beast Tamer's, the whip's flat TagDamage (added to its OWN lash, it marks nothing) goes
#    on top -- but even with it a whip stays under D-025's 1.7x.
#
# 3. Two fixes the measuring found: a drone kit (and a legion staff) set the minion's originalDamage
#    to the damage the Shoot hook receives, which ALREADY carries the player's summon bonuses, and the
#    minion adds them again every tick: every bonus counted twice (+50% summon damage made a drone hit
#    2.25x). And a drone's bolt (DroneLaser) was not a minion shot, so a vanilla whip's tag did nothing
#    to it (docs/PENDIENTES_Y_RIESGOS.md, P3 since step 2): it is one now, like the missiles and the
#    suit's shots.
#
# What it measured on 2026-12-10, before the step: the Scout 0.26x the Flinx Staff, the Repeater 0.63x,
# the Tesla 0.45x the Vampire Frog Staff, the Plasma 0.43x the Spider Staff, the Rail 0.35x the Pirate
# Staff, the Missile 0.19x the Raven Staff, the Omega 0.40x the Moon Lord's peer -- the double bonus
# hid part of it. The Tech Whip 0.81x the Cool Whip, the Circuit Lash 1.33x, the Omega Lash 0.83x the
# Kaleidoscope.
#
# What does NOT count, as in SummonDps: the Tesla's and the Omega's Electrified (8 defense off), the
# Plasma's burn, the Rail's and the Omega's pierce through OTHER foes, the Missile's blast on OTHER foes,
# knockback, and the Rapid Cycling node (the Tech branch).
#
# The vanilla numbers, read from Terraria 1.4.4.9's own code (tools\xnbdump --itemstats / --projstats):
#   summons (damage, ticks between one minion's hits on one foe) -- see SummonDpsSourceSmokeTest:
#     Flinx 8/10, Vampire Frog 11/10, Spider 26/15, Pirate 40/18, Raven 55/10
#   whips (DefaultToWhip damage, useTime): Cool Whip 45/30 (early hardmode), Kaleidoscope (RainbowWhip)
#     180/30 (the Empress; the strongest whip vanilla gives).
# The Moon Lord's stage has no simple vanilla peer: 1.2x the Raven Staff for a drone (as the legion's),
# the Kaleidoscope for a whip. PROVISIONAL.

$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-File($relative) {
    $path = Join-Path $repoRoot $relative
    if (-not (Test-Path $path)) { throw "Missing expected file: $relative" }
    Get-Content -Raw $path
}

$vanilla = [ordered]@{
    'Flinx Staff'        = 8 * 60.0 / 10
    'Vampire Frog Staff' = 11 * 60.0 / 10
    'Spider Staff'       = 26 * 60.0 / 15
    'Pirate Staff'       = 40 * 60.0 / 18
    'Raven Staff'        = 55 * 60.0 / 10
    'Moon Lord (1.2x Raven Staff)' = 1.2 * 55 * 60.0 / 10
}

# --- 1. The drones -----------------------------------------------------------------------------------
# Its stage is its recipe's: when a player can hold it. Every drone part needs Damaged Circuits (the
# Cursed Skulls of the Dungeon, after Skeletron) and the first ones Energetic Fragments (the Meteor
# Heads): no drone flies before the Dungeon, the Spirit Banner's stage.
$line = @(
    # One of each part at an anvil: the Dungeon.
    @{ Kit = 'ScoutDroneKit';    Drone = 'ScoutDrone';    Vs = 'Flinx Staff' },
    # Twice the parts and Energetic Fragments: the same stage.
    @{ Kit = 'RepeaterDroneKit'; Drone = 'RepeaterDrone'; Vs = 'Flinx Staff' },
    # Plasma Cores (one Meteor Head in fifteen): the end of pre-hardmode.
    @{ Kit = 'TeslaDroneKit';    Drone = 'TeslaDrone';    Vs = 'Vampire Frog Staff' },
    # Mythril at a Mythril Anvil: early hardmode.
    @{ Kit = 'PlasmaDroneKit';   Drone = 'PlasmaDrone';   Vs = 'Spider Staff' },
    # Hallowed Bars: the mechanical bosses.
    @{ Kit = 'RailDroneKit';     Drone = 'RailDrone';     Vs = 'Pirate Staff' },
    # Ectoplasm: after Plantera.
    @{ Kit = 'MissileDroneKit';  Drone = 'MissileDrone';  Vs = 'Raven Staff' },
    # Luminite: after the Moon Lord.
    @{ Kit = 'OmegaDroneKit';    Drone = 'OmegaDrone';    Vs = 'Moon Lord (1.2x Raven Staff)' }
)

# Every drone kit is measured: a new one joins the list with its stage.
$listed = @($line | ForEach-Object { $_.Kit })
foreach ($file in Get-ChildItem -Path (Join-Path $repoRoot "Content\Items\Weapons\Summoner") -Filter *.cs) {
    if ($file.BaseName -eq 'DroneKit') { continue }
    if ((Get-Content -Raw $file.FullName) -match ':\s*DroneKit\b' -and $listed -notcontains $file.BaseName) {
        throw "$($file.BaseName) is a drone kit with no stage here: add it to TechDps with the vanilla summon it stands beside."
    }
}

$droneBase = Read-File "Content\Projectiles\Summoner\DroneMinion.cs"
if ($droneBase -notmatch 'Projectile\.minionSlots = Slots;') { throw "A drone takes the minion slots of its size (TechDps weighs it by them)." }
$sizes = @{ Small = 0.5; Normal = 1.0; Large = 2.0; Huge = 3.0 }
if ($droneBase -notmatch 'if \(Projectile\.ai\[0\] < cooldown \|\| Main\.myPlayer != Projectile\.owner\)' -or
    $droneBase -notmatch 'ShotType,\s*Projectile\.damage,') {
    throw "A drone fires one shot of its own damage every ShotCooldown ticks (TechDps reads them so)."
}

$report = @()
foreach ($d in $line) {
    $kitSrc = Read-File "Content\Items\Weapons\Summoner\$($d.Kit).cs"
    $m = [regex]::Match($kitSrc, 'SetKitDefaults\((\d+),')
    if (-not $m.Success) { throw "$($d.Kit): no SetKitDefaults damage found." }
    $damage = [double]$m.Groups[1].Value
    if ($kitSrc -notmatch "ProjectileType<$($d.Drone)>") { throw "$($d.Kit) deploys the $($d.Drone)." }

    $droneSrc = Read-File "Content\Projectiles\Summoner\$($d.Drone).cs"
    $m = [regex]::Match($droneSrc, 'override int ShotCooldown => (\d+);')
    if (-not $m.Success) { throw "$($d.Drone): no ShotCooldown found." }
    $ticks = [double]$m.Groups[1].Value

    $size = [regex]::Match($droneSrc, 'override float Slots => SummonSize\.(\w+);').Groups[1].Value
    $slots = if ($size) { $sizes[$size] } else { 1.0 }
    $dps = $damage * 60.0 / $ticks / $slots
    $ref = $vanilla[$d.Vs]
    $ratio = $dps / $ref
    $report += "{0} {1:0.00}x" -f $d.Drone, $ratio
    if ($ratio -lt 0.85 - 1e-9 -or $ratio -gt 1.0 + 1e-9) {
        throw ("{0}: {1} damage every {2} ticks is {3:0.0} a second a slot, {4:0.00}x the {5} ({6:0.0}); a drone sits at 0.85x-1x its stage." -f `
            $d.Drone, $damage, $ticks, $dps, $ratio, $d.Vs, $ref)
    }
}

# --- 2. The whips ------------------------------------------------------------------------------------
$whipPeers = @{
    'Cool Whip'    = 45 * 60.0 / 30
    'Kaleidoscope' = 180 * 60.0 / 30
}
$whips = @(
    # The promotion's reward: the Wall of Flesh.
    @{ Name = 'TechWhip';    Path = 'Content\Items\Weapons\Promotion\TechWhip.cs';  Proj = 'TechWhipProjectile';  Vs = 'Cool Whip' }
    # Mythril at a Mythril Anvil: early hardmode.
    @{ Name = 'CircuitLash'; Path = 'Content\Items\Weapons\Summoner\CircuitLash.cs'; Proj = 'CircuitLashProjectile'; Vs = 'Cool Whip' }   # its own whip since 2026-12-13 (D-065), the Tech Whip's tag
    # Luminite: after the Moon Lord.
    @{ Name = 'OmegaLash';   Path = 'Content\Items\Weapons\Summoner\OmegaLash.cs';   Proj = 'OmegaWhipProjectile'; Vs = 'Kaleidoscope' }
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
    $proj = Read-File "Content\Projectiles\Summoner\$($w.Proj).cs"
    $tag = [double][regex]::Match($proj, 'override int TagDamage => (\d+);').Groups[1].Value

    $dps = $damage * 60.0 / $use
    $ratio = $dps / $whipPeers[$w.Vs]
    $withTag = ($damage + $tag) * 60.0 / $use / $whipPeers[$w.Vs]
    $report += "{0} {1:0.00}x" -f $w.Name, $ratio
    if ($ratio -lt 0.85 - 1e-9 -or $ratio -gt 1.0 + 1e-9) {
        throw ("{0}: {1} every {2} ticks is {3:0.0} a second, {4:0.00}x the {5}; a combat whip sits at 0.85x-1x its stage." -f `
            $w.Name, $damage, $use, $dps, $ratio, $w.Vs)
    }
    if ($withTag -gt 1.7 + 1e-9) {
        throw ("{0}: with its +{1} tag it is {2:0.00}x the {3}, past D-025's 1.7x." -f $w.Name, $tag, $withTag, $w.Vs)
    }
}
if ((Read-File 'Content\Items\Weapons\Summoner\CircuitLash.cs') -notmatch 'EterniaMythril') { throw "The Circuit Lash is Mythril's (early hardmode), the Cool Whip's stage." }
if ((Read-File 'Content\Items\Weapons\Summoner\OmegaLash.cs') -notmatch 'ItemID\.LunarBar') { throw "The Omega Lash is the Moon Lord's (Luminite)." }

# --- 3. The fixes ------------------------------------------------------------------------------------
# A minion's damage is rebuilt every tick from originalDamage and the owner's bonuses: originalDamage is
# the ITEM's damage (tModLoader sets it so for an item's projectile; ExampleMod's minion staff does too).
foreach ($staff in @('Content\Items\Weapons\Summoner\DroneKit.cs', 'Content\Items\Weapons\Summoner\LegionStaff.cs')) {
    $src = Read-File $staff
    if ($src -notmatch '\.originalDamage = Item\.damage;') { throw "$staff must give its minion the item's own damage (originalDamage = Item.damage)." }
}
# An item's Shoot receives the damage WITH the bonuses (the Beast Tamer's whistle passes a creature's raw
# damage, outside Content\Items, and is right).
foreach ($file in Get-ChildItem -Path (Join-Path $repoRoot "Content\Items") -Filter *.cs -Recurse) {
    if ((Get-Content -Raw $file.FullName) -match '\.originalDamage = damage;') {
        throw "$($file.Name) sets a minion's originalDamage to the damage Shoot receives, which already carries the summon bonuses: they count twice. Use Item.damage."
    }
}
if ((Read-File 'Content\Projectiles\Summoner\DroneLaser.cs') -notmatch 'ProjectileID\.Sets\.MinionShot\[Type\] = true;') {
    throw "A drone's bolt is a minion shot: a vanilla whip's tag counts on it."
}

Write-Host ("Tech DPS source smoke test passed (" + ($report -join ", ") + ").")

$ErrorActionPreference = "Stop"

# ENERGY DPS (2026-12-05; docs/PENDIENTES_Y_RIESGOS.md had it open: "the energy arsenal has no DPS
# test against vanilla, rule D-025"). Bows, guns, magic and swords had theirs; the 21 energy
# weapons of the Energy Gunner (an IN-PROGRESS subclass) had none.
#
# The rule here is D-025's, not the finished subclasses' tighter window: a weapon's damage per
# second on ONE foe -- its damage x the bolts a shot lands x shots a second -- is at most 1.7x the
# vanilla bullet gun of its stage. The Temperature bonus (+10/+20% at Hot/Critical), the tree and
# the gear go on top, so the weapon alone must not carry it. When the Energy Gunner gets its pass,
# this test should get the Gunslinger's window (GunDpsSourceSmokeTest: 0.85x to 1x).
#
# Energy weapons use no ammo, so nothing is added to their damage; the vanilla gun is counted WITH
# its bullet, as GunDps does: cursed bullets (12) through hardmode, nano or venom (15) after
# Plantera, luminite (20) after the Moon Lord. Vanilla 1.4.4.9 numbers are GunDps's own, read from
# tModLoader.dll (damage, ticks between shots).
#
# The STAGE is the recipe's, not the comment's: it is when a player can hold the weapon.
#   Energy Crystals, Plasma Cores, Ancient Batteries (meteor heads, the dungeon) + the first souls
#     at a Mythril Anvil = early hardmode -> the Uzi.
#   Souls of Might/Sight/Fright, Hallowed Bars, CHLOROPHYTE (mined before Plantera) -> the Megashark.
#   Spectre Bars (after Plantera) -> the Venus Magnum.
#   Luminite and fragments -> the S.D.M.G.
#
# On one foe: the plasma splash and the chain lightning strike OTHER foes (they skip the target),
# pierce goes through to others, and homing changes the aim, not the damage -- none of them count.
# Several bolts a shot (the Plasma Shotgun's five, the Reactor Cannon's two) count in full, as the
# Shotgun's pellets do in GunDps.

$repoRoot = Split-Path -Parent $PSScriptRoot
$dir = Join-Path $repoRoot "Content\Items\Weapons\Ranger"
$cap = 1.7

# Vanilla 1.4.4.9: damage, ticks between shots, the bullet counted with it.
$vanilla = @{
    'Uzi'          = @(30, 9, 12)
    'Megashark'    = @(25, 7, 12)
    'Venus Magnum' = @(50, 9, 15)
    'S.D.M.G.'     = @(85, 5, 20)
}

$line = [ordered]@{
    # Early hardmode.
    'PulseSMG'             = 'Uzi'
    'PlasmaCarbine'        = 'Uzi'
    'LaserRifle'           = 'Uzi'
    'BeamPistol'           = 'Uzi'
    'RailgunMkII'          = 'Uzi'
    # After the mechanical bosses; chlorophyte before Plantera.
    'PlasmaShotgun'        = 'Megashark'
    'TeslaCannon'          = 'Megashark'
    'IonRifle'             = 'Megashark'
    'PhotonBlaster'        = 'Megashark'
    'HyperBeam'            = 'Megashark'
    'PulseAccelerator'     = 'Megashark'
    'QuantumRifle'         = 'Megashark'
    'ArcCannon'            = 'Megashark'
    # Spectre, after Plantera.
    'FusionRifle'          = 'Venus Magnum'
    'NeutronLauncher'      = 'Venus Magnum'
    'NovaCannon'           = 'Venus Magnum'
    # After the Moon Lord.
    'CelestialBeam'        = 'S.D.M.G.'
    'AntimatterCannon'     = 'S.D.M.G.'
    'EterniaReactorCannon' = 'S.D.M.G.'
    'SingularityRifle'     = 'S.D.M.G.'
    'StellarRailgun'       = 'S.D.M.G.'
}

# Every EnergyWeapon in the folder is on the line: a new one must say its stage here.
$found = Get-ChildItem $dir -Filter *.cs | Where-Object { (Get-Content -Raw $_.FullName) -match ':\s*EnergyWeapon\b' } | ForEach-Object { $_.BaseName }
foreach ($name in $found) {
    if (-not $line.Contains($name)) { throw "$name is an EnergyWeapon with no stage in EnergyDps: add it to the line, beside the vanilla gun its recipe reaches." }
}
foreach ($name in $line.Keys) {
    if ($found -notcontains $name) { throw "EnergyDps lists $name, but no EnergyWeapon has that name any more." }
}

$report = @()
foreach ($name in $line.Keys) {
    $src = Get-Content -Raw (Join-Path $dir "$name.cs")
    $m = [regex]::Match($src, 'SetEnergyDefaults\((\d+), (\d+),')
    if (-not $m.Success) { throw "$name must set its damage and use time through SetEnergyDefaults(damage, useTime, ...)." }
    $damage = [double]$m.Groups[1].Value
    $useTime = [double]$m.Groups[2].Value
    $s = [regex]::Match($src, 'ShotCount => (\d+);')
    $shots = if ($s.Success) { [double]$s.Groups[1].Value } else { 1.0 }

    $ours = $damage * $shots * 60 / $useTime
    $v = $vanilla[$line[$name]]
    $theirs = ($v[0] + $v[2]) * 60 / $v[1]
    $ratio = $ours / $theirs
    $report += "{0} {1:0.00}x" -f $name, $ratio

    if ($ratio -gt $cap + 0.0001) {
        throw ("{0}: {1:0} DPS is {2:0.00}x the {3}'s {4:0} -- no weapon passes {5}x the vanilla gun of its stage (D-025)." -f $name, $ours, $ratio, $line[$name], $theirs, $cap)
    }
}

Write-Host ("Energy DPS source smoke test passed: " + ($report -join "; "))

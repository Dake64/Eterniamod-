$ErrorActionPreference = "Stop"

# ENERGY DPS (2026-12-05; docs/PENDIENTES_Y_RIESGOS.md had it open: "the energy arsenal has no DPS
# test against vanilla, rule D-025"). Bows, guns, magic and swords had theirs; the 21 energy
# weapons of the Energy Gunner had none.
#
# THE WINDOW (D-051, Energy Gunner step 5, 2026-12-05): a weapon's damage per second on ONE foe --
# its damage x the bolts a shot lands x shots a second, x what its SIGNATURE adds on that one foe --
# sits between 0.85x and 1x the vanilla bullet gun of its stage, the Gunslinger's window
# (GunDpsSourceSmokeTest). The heat's payoff is the Discharge, on top (tools/sim_energy_discharge.ps1);
# the weapon alone matches vanilla at best. (Until step 5 the cap was D-025's 1.7x, and the arsenal
# ran from 0.36x to 1.62x.)
#
# What a signature adds on one foe counts at its best (EnergySignatureRules): the Plasma Shotgun's
# point-blank +25%, the Ion Rifle's five charges (+15%; it fires five a second, the charges last 4 s),
# the Pulse Accelerator's +20% fire rate (ten shots in a row), the Quantum Rifle's twin (one in five:
# +20%), the Fusion Rifle's +25% past the red line, the Nova Cannon's blast on the target (+1/3), the
# Celestial Beam's star (twice the shot, one in eight: +25%), the Singularity's well (a tenth of the
# shot four times, one in five: +8%) and the Stellar Railgun's trail (+50%). What a signature adds on
# the OTHERS -- a leap, a blast, a pull, a pierce -- is what a group is worth, and does not count; nor
# do knockback, a burn, or 8 defense off.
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
$floor = 0.85
$ceiling = 1.0

# What a signature adds on ONE foe, and the rule in the weapon that says it does (so the factor can
# never outlive its signature).
$signature = @{
    'PlasmaShotgun'    = @(1.25, 'EnergySignatureRules.PointBlank')
    'IonRifle'         = @(1.15, 'EnergySignatureRules.IonCharge')
    'PulseAccelerator' = @(1.20, 'EnergySignatureRules.AccelBonus')
    'QuantumRifle'     = @(1.20, 'EnergySignatureRules.QuantumEvery')
    'FusionRifle'      = @(1.25, 'EnergySignatureRules.FusionRedLineDamage')
    'NovaCannon'       = @((4.0 / 3.0), 'EnergySignatureRules.Nova;')
    'CelestialBeam'    = @(1.25, 'EnergySignatureRules.StarCaller')
    'SingularityRifle' = @(1.08, 'EnergySignatureRules.WellOpener')
    'StellarRailgun'   = @(1.50, 'EnergySignatureRules.StellarTrail')
}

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

    $factor = 1.0
    if ($signature.Contains($name)) {
        if ($src -notmatch $signature[$name][1]) { throw "$name counts a signature ($($signature[$name][1])) its code no longer has: drop the factor or put the signature back." }
        $factor = $signature[$name][0]
    }

    $ours = $damage * $shots * 60 / $useTime * $factor
    $v = $vanilla[$line[$name]]
    $theirs = ($v[0] + $v[2]) * 60 / $v[1]
    $ratio = $ours / $theirs
    $report += "{0} {1:0.00}x" -f $name, $ratio

    if ($ratio -gt $ceiling + 0.0001) {
        throw ("{0}: {1:0} DPS is {2:0.00}x the {3}'s {4:0} -- an energy weapon sits at most at 1x the vanilla gun of its stage; the Discharge is the payoff (D-051)." -f $name, $ours, $ratio, $line[$name], $theirs)
    }
    if ($ratio -lt $floor - 0.0001) {
        throw ("{0}: {1:0} DPS is {2:0.00}x the {3}'s {4:0} -- an energy weapon sits at least at 0.85x the vanilla gun of its stage (D-051)." -f $name, $ours, $ratio, $line[$name], $theirs)
    }

    # THE HEAT RULE (step 6, tools\sim_energy_discharge.ps1): every energy gun fills its heat in
    # EnergyDischargeRules.FillSeconds (5) of fire -- its heat a shot is its use time over it -- so
    # every gun Discharges about as often, and the Discharge's gain does not hang on the gun's speed.
    # The hot-running ones are 30% over (the Railgun Mk II's literal; the Fusion Rifle's base x FusionHeat).
    $h = [regex]::Match($src, 'public override float HeatPerShot => ([\d.]+)f( \* EnergySignatureRules\.FusionHeat)?;')
    if (-not $h.Success) { throw "$name must set its heat as a literal (HeatPerShot => N.Nf;)." }
    $heat = [double]$h.Groups[1].Value
    $rule = $useTime * 100 / (60 * 5) * $(if ($name -eq 'RailgunMkII') { 1.3 } else { 1.0 })
    if ([Math]::Abs($heat - $rule) -gt 0.051) {
        throw ("{0}: {1} heat a shot, but the 5-second rule says {2:0.0} (its use time {3} x 100 / 300{4})." -f $name, $heat, $rule, $useTime, $(if ($name -eq 'RailgunMkII') { ', x1.3: it runs hot' } else { '' }))
    }
}

Write-Host ("Energy DPS source smoke test passed: " + ($report -join "; "))

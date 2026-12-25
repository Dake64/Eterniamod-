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
# PLAYED (D-077, 2026-12-25): the window above is the trigger held and nothing else. Since then each weapon has a gesture
# of its own, and done well over and over on one foe it is worth more than plain (D-018) and never past 1.7x the
# vanilla gun (D-025). The last part of this test does that sum for each.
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

$report = @(); $plain = @{}; $raw = @{}; $ticks = @{}; $code = @{}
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
    $plain[$name] = $ratio; $raw[$name] = $ratio / $factor / $shots; $ticks[$name] = $useTime; $code[$name] = $src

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

# --- played well: on one foe, shots' worth (one bolt without its signature is 1) over the uses it takes ------------------
function C($gun, $name) {
    $m = [regex]::Match($code[$gun], "public const (?:float|int) $name = ([0-9.]+)f?;")
    if (-not $m.Success) { throw "$gun has no constant $name (EnergyDps reads it)." }
    [double]$m.Groups[1].Value
}
function S($gun) { $signature[$gun][0] }
function Played($gun, $worth, $uses, $how) {
    $r = $raw[$gun] * $worth / $uses
    $script:report += "{0}, {1}, {2:0.00}x" -f $gun, $how, $r
    if ($r -gt 1.7001) { throw ("{0}: {1}, it is {2:0.00}x the {3} -- 1.7x is the most (D-025)." -f $gun, $how, $r, $line[$gun]) }
    if ($r -lt $plain[$gun] - 0.0001) { throw ("{0}: {1}, it is {2:0.00}x and with the trigger held {3:0.00}x -- its own way must pay (D-018)." -f $gun, $how, $r, $plain[$gun]) }
}
# (the third shot is the line, in place of a bolt)
$n = C LaserRifle LineEvery; Played LaserRifle ($n - 1 + (C LaserRifle LineShare)) $n 'the foe on its line'
Played BeamPistol (C BeamPistol SabreShare) 1 'as a sabre'
$n = C PulseSMG SteamFull; Played PulseSMG ($n + (C PulseSMG SteamShare)) ($n + (C PulseSMG SteamPace)) 'vented full'
$n = C PlasmaCarbine Drops; Played PlasmaCarbine ($n + (C PlasmaCarbine PopShare)) $n 'every drop on it'
$n = C RailgunMkII Rods; Played RailgunMkII ($n + $n * (C RailgunMkII RecallShare)) ($n + 1) 'six rods home through it'
# the ball beside it all its life, and shots meanwhile
$life = (C TeslaCannon BallTicks) / $ticks.TeslaCannon; $n = C TeslaCannon BallShots
Played TeslaCannon ([Math]::Floor((C TeslaCannon BallTicks) / (C TeslaCannon ZapEvery)) * (C TeslaCannon ZapShare) + (C TeslaCannon LastShare) + $life - $n) $life 'the ball beside it'
$n = C IonRifle RayHits; Played IonRifle ($n * (S IonRifle) + [Math]::Floor((C IonRifle RayTicks) / (C IonRifle RayEvery)) * (C IonRifle RayShare)) ($n + 1) 'under its ray'
Played PlasmaShotgun ((5 + (C PlasmaShotgun EatMost)) * (S PlasmaShotgun)) 1 'three shots eaten every time'
# (the first bolt leaves at once, and the charge starts with it)
foreach ($step in 'First', 'Second', 'Third') { Played PhotonBlaster (1 + (C PhotonBlaster "${step}Share")) ((C PhotonBlaster "${step}Uses") + 0.5) "let go at its $($step.ToLower()) step" }
$n = C HyperBeam KiUses; Played HyperBeam ($n * (C HyperBeam KiPerUse)) ($n + (C HyperBeam WaveTicks) / $ticks.HyperBeam) 'gathered whole'
Played PulseAccelerator ((S PulseAccelerator) * (1 + (C PulseAccelerator GearPace) * ((C PulseAccelerator Gears) - 1))) 1 'in its last gear'
$rest = (C QuantumRifle FlashRest) / $ticks.QuantumRifle; Played QuantumRifle (($rest - (C QuantumRifle FlashPace)) * (S QuantumRifle) + (C QuantumRifle FlashShare)) $rest 'through a door beside it every time'
Played ArcCannon (1 + (C ArcCannon BiteBonus)) 1 'its stream at its hardest'
$n = C FusionRifle Slugs; Played FusionRifle ($n * (C FusionRifle SlugShare) * (S FusionRifle)) (C FusionRifle ChargeUses) 'whole'
# the stars that fit in the heavy one's life
$life = (C NeutronLauncher StarTicks) / $ticks.NeutronLauncher; $n = [Math]::Min((C NeutronLauncher MostStars), [Math]::Floor($life - (C NeutronLauncher StarShots)))
Played NeutronLauncher ((C NeutronLauncher BlastShare) + $n * (C NeutronLauncher SharePerStar)) ((C NeutronLauncher StarShots) + $n) "with $n stars in it"
# the sun grown whole beside it (four fifths of its life), shots meanwhile, and one to set it off
$life = (12 + 0.8 * (C NovaCannon SunTicks)) / $ticks.NovaCannon; $n = $life - (C NovaCannon SunShots)
Played NovaCannon ($n * (S NovaCannon) + [Math]::Floor($life * $ticks.NovaCannon / (C NovaCannon BurnEvery)) * (C NovaCannon BurnShare) + (C NovaCannon MostShare)) ($life + 1) 'its sun full'
# seven colours on the one there is; the ray goes no further
$life = (C CelestialBeam PrismTicks) / $ticks.CelestialBeam; Played CelestialBeam (($life - (C CelestialBeam PrismPace)) * 7 * (C CelestialBeam ColourShare)) $life 'through its prism'
Played AntimatterCannon (C AntimatterCannon HollowShare) 2 'the two halves together'
Played EterniaReactorCannon (2 + 2 * (C EterniaReactorCannon WingShare)) 1 'with its wings out'
# (a hole with nothing to eat is a shield nobody needed: what is measured is the one that ate its fill)
$life = (C SingularityRifle HoleTicks) / $ticks.SingularityRifle
Played SingularityRifle (($life - (C SingularityRifle HoleShots)) * (S SingularityRifle) + ((C SingularityRifle HoleLeast) + (C SingularityRifle HoleMost)) * (C SingularityRifle SpitShare)) $life 'its hole full'
Played StellarRailgun (C StellarRailgun BlowShare) (C StellarRailgun QuietShots) 'in silence'

# The Energy Sidearm is the subclass's gift, under any stage's gun: what is measured is that its beat pays, even caught late.
$side = Get-Content -Raw (Join-Path $repoRoot 'Content\Items\Weapons\Promotion\EnergySidearm.cs'); $code.EnergySidearm = $side
$use = [double][regex]::Match($side, 'Item\.useTime = (\d+);').Groups[1].Value; $n = C EnergySidearm Clip
$beat = ($n - 1 + (C EnergySidearm BeatShare)) / (($n - 1) * $use + (C EnergySidearm BeatTicks) + (C EnergySidearm BeatSlack)) * $use
$report += "EnergySidearm, on its beat, {0:0.00}x itself" -f $beat
if ($beat -lt 1.0 -or $beat -gt 1.7) { throw ("The Energy Sidearm on its beat is {0:0.00}x with the trigger held: the beat must pay (D-018)." -f $beat) }

Write-Host ("Energy DPS source smoke test passed: " + ($report -join "; "))

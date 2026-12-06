# tools/sim_energy_discharge.ps1 -- the Energy Gunner against a boss, tick by tick (60 a second), to
# balance THE DISCHARGE (D-051, Energy Gunner step 6, 2026-12-05; the owner: "haz todo el energy
# gunner"; docs/energy-gunner-discharge.md, section 8).
#
# It mirrors EnergyShooterPlayer, EnergyDischargeRules, EnergyDischarge and EnergySignatureRules on one
# boss that stands in the line of fire:
#   * every energy shot adds its heat (its signature's: the Pulse SMG's cold burst, the Fusion Rifle's
#     +30%; the gear's and Thermal Feedback's multipliers) and STORES its damage (the weapon's damage
#     with your bonuses, every bolt; no defense, no crit);
#   * the heat waits VentDelay ticks after a shot (Heat Sink: a second more), then falls VentPerTick a
#     tick, and what it stored falls in the same proportion (Coilwright and the Array keep a share);
#   * holding heat gives fire rate only (+5% from 40%, Overclock 30%; +10% from 70%);
#   * at 100% it OVERHEATS: locked until it cools to 30% (60% from Plantera; Emergency Vent a quarter
#     sooner); from the Moon Lord it never locks, it vents to 40% at once (it still burns);
#   * the DISCHARGE (the key, from 30% heat; Capacitor 25, Coilwright 10 less): Share of what the heat
#     stored, x (1 + the gear's and the tiers' power), x the OVERLOAD (from Plantera, at the red line:
#     x1.5; Overload Coil x1.75; Fusion Exo +0.25), in strikes every 10 ticks over the ray (60 ticks;
#     90 from the Moon Lord; Long Exposure and the Laser Rifle a third longer); a strike loses the
#     boss's half defense and never crits. ("before": the guns waited while the ray was out, and the
#     same total was cut into the longer ray's strikes.) An
#     OVERLOAD leaves its line burning (3 s, a tenth of a strike every half second; Burning Ground
#     twice as long and twice as hard). The heat drops to 0 (Afterglow: 15%), the stored damage too.
#     Lingering Charge: 3 s after the ray, energy shots +15% damage.
#
# Three numbers a build:
#   "burst"  the weapon as if heat did not exist -- what tests\EnergyDpsSourceSmokeTest.ps1 measures
#            (0.85x-1x the vanilla gun of its stage);
#   "never"  holds the trigger and never presses the key: it overheats and waits;
#   "well"   holds the trigger and Discharges when the next shot would overheat (from Plantera that is
#            past the red line: an OVERLOAD).
# The GAIN is "well" against "never" (what the key is worth) and "well" against "burst" (what the class
# adds on top of a vanilla-matching gun -- the Gunslinger's gain is the same idea: its weak points
# against the same gun that never hits one). RayHit: the share of the ray's strikes that land on a
# moving boss (a fixed ray before the Moon Lord; the sweeping ray -- and the Hyper Beam's -- lands all
# of them). LineHit: the share of the burning line's strikes that land.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\sim_energy_discharge.ps1          (both)
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\sim_energy_discharge.ps1 -Rules now
#
# The references are the siblings' (tools\sim_gunslinger_weakpoints.ps1: +11/+16/+44/+50/+94%; the
# Archer's hunt +16/+30/+33/+79/+114%), measured the same way: the mechanic against the same gun alone.
#
# "before": as steps 1 to 5 left it (2026-12-05). Played well, the Discharge LOST to the gun alone
# almost everywhere (-5% to -58%), and after the Moon Lord it lost to never pressing the key: the hot
# fast guns filled in about a second and the ray stopped them for a second and a half; a slow gun
# cooled between its own shots (the heat waited 8 ticks); and a longer ray only spread the same total
# thinner. "now": the step 6 pass --
#   * the heat waits HALF A SECOND after a shot (30 ticks), so every gun keeps its heat while it fires;
#   * every gun FILLS IN FIVE SECONDS of fire: its heat a shot is its use time over 3 (the Railgun Mk II
#     and the Fusion Rifle run hot, 30% over; the Pulse SMG's cold burst halves it after a second);
#   * the guns FIRE THROUGH THE RAY: the Discharge's cost is the heat (the owner's rule 3);
#   * a strike is a sixth of the pay whatever the ray's length, so a LONGER RAY STRIKES MORE (the Moon
#     Lord's +50%, Long Exposure and the Laser Rifle +33%);
#   * the Discharge pays a FIFTH of what the heat stored (0.30 -> 0.20), and the Reactor Cannon's two
#     rays half each (0.6 ran +140% on a boss).
# Played well: +14 to +22% at the Wall, +20 to +28% after the mechs, +38% after Plantera, +57% at the
# Moon Lord fight, +77 to +121% after it. Never pressing the key costs about half the gun before the
# Moon Lord (it overheats and waits); after it an overheat no longer locks, so "never" matches the gun
# (for 150-170 life a minute in burns). The builds are estimates of a typical outfit at each stage.
param([string]$Rules = "both", [double]$RayHit = 0.8, [double]$LineHit = 0.5, [int]$Seconds = 120)
$ErrorActionPreference = "Stop"

# EnergyDischargeRules' numbers this pass did not move (tests\EnergyDischargeRulesSmokeTest.ps1 pins them).
$E = @{
    MaxHeat = 100.0; HotPercent = 40.0; CriticalPercent = 70.0; HotFireRate = 0.05; CriticalFireRate = 0.10
    ReadyPercent = 30.0; ReadyFloor = 10.0; RedLine = 90.0; HitTicks = 10
    ScorchTicks = 180; ScorchHitTicks = 30; ScorchShare = 0.10
    Release = @(0.30, 0.60, 0.40); EmergencyVentShare = 0.75; OverheatBurn = 30
    HeatSinkDelay = 60; CapacitorReady = 25.0; ThermalFeedback = 1.15; OverclockHot = 30.0; ExpandedCore = 20.0
    AfterglowPercent = 15.0; LongExposure = (4.0 / 3.0); RedZone = 85.0; OverloadMult = 1.5; OverloadCoil = 1.75
    LingeringTicks = 180; LingeringDamage = 0.15; BurningGround = 2.0
    StreakGap = 15; PulseColdAfter = 60; PulseColdHeat = 0.5; AccelPerShot = 0.02; AccelMax = 10
}

# The energy weapons the builds hold: damage, ticks a shot, heat a shot (Heat: the code's since step 6;
# Old: steps 1 to 5), bolts a shot, and what the signature adds on ONE foe (EnergyDpsSourceSmokeTest's
# factors). Special: the Pulse SMG's cold burst, the Pulse Accelerator's streak, the Fusion Rifle's red
# line, the Laser Rifle's longer ray, the Hyper Beam's sweep, the Reactor Cannon's two rays.
$guns = @{
    'Laser Rifle'       = @{ Damage = 43;  UseTime = 10; Heat = 3.3;  Old = 4;    Bolts = 1; Sig = 1.0;  Length = (4.0 / 3.0) }
    'Pulse SMG'         = @{ Damage = 26;  UseTime = 6;  Heat = 2;    Old = 3;    Bolts = 1; Sig = 1.0;  Cold = $true }
    'Railgun Mk II'     = @{ Damage = 130; UseTime = 30; Heat = 13;   Old = 12;   Bolts = 1; Sig = 1.0 }
    'Arc Cannon'        = @{ Damage = 69;  UseTime = 14; Heat = 4.7;  Old = 9;    Bolts = 1; Sig = 1.0 }
    'Pulse Accelerator' = @{ Damage = 25;  UseTime = 6;  Heat = 2;    Old = 6;    Bolts = 1; Sig = 1.0;  Accel = $true }
    'Hyper Beam'        = @{ Damage = 34;  UseTime = 7;  Heat = 2.3;  Old = 11;   Bolts = 1; Sig = 1.0;  Sweeps = $true }
    'Nova Cannon'       = @{ Damage = 81;  UseTime = 16; Heat = 5.3;  Old = 14;   Bolts = 1; Sig = (4.0 / 3.0) }
    'Fusion Rifle'      = @{ Damage = 60;  UseTime = 11; Heat = 4.81; Old = 15.6; Bolts = 1; Sig = 1.0;  Fusion = $true }
    'Celestial Beam'    = @{ Damage = 94;  UseTime = 6;  Heat = 2;    Old = 16;   Bolts = 1; Sig = 1.25 }
    'Stellar Railgun'   = @{ Damage = 443; UseTime = 34; Heat = 11.3; Old = 22;   Bolts = 1; Sig = 1.5 }
    'Singularity Rifle' = @{ Damage = 362; UseTime = 20; Heat = 6.7;  Old = 20;   Bolts = 1; Sig = 1.08 }
    'Reactor Cannon'    = @{ Damage = 117; UseTime = 12; Heat = 4;    Old = 18;   Bolts = 2; Sig = 1.0;  Rays = 2 }
}

function Run($b, [string]$policy, $r) {
    $g = $guns[$b.Gun]
    $t = $b.Tree
    $steps = $b.Steps
    $tier = $steps + 1
    $gunHeat = if ($r.OldHeat) { [double]$g.Old } else { [double]$g.Heat }

    $maxHeat = $E.MaxHeat + $(if ($t -contains "Expanded Core") { $E.ExpandedCore } else { 0 })
    $ventDelay = $r.VentDelay + $(if ($t -contains "Heat Sink") { $E.HeatSinkDelay } else { 0 })
    $ready = [Math]::Max($E.ReadyFloor, $(if ($t -contains "Capacitor") { $E.CapacitorReady } else { $E.ReadyPercent }) - $b.ReadyDrop)
    $heatMult = $(if ($t -contains "Thermal Feedback") { $E.ThermalFeedback } else { 1.0 }) * $b.HeatMult
    $hotFrom = if ($t -contains "Overclock") { $E.OverclockHot } else { $E.HotPercent }
    $redLine = [Math]::Max($E.CriticalPercent, $(if ($t -contains "Red Zone") { $E.RedZone } else { $E.RedLine }) - $b.RedLineDrop)
    $ovlMult = $(if ($t -contains "Overload Coil") { $E.OverloadCoil } else { $E.OverloadMult }) + $b.OverloadBonus
    $power = $b.Power + $r.TierPower * $steps
    $lengthMult = $(if ($t -contains "Long Exposure") { $E.LongExposure } else { 1.0 }) * $(if ($g.Length) { $g.Length } else { 1.0 })
    $rayTicks = [int][Math]::Round($(if ($tier -ge 3) { $r.PerfRayTicks } else { $r.RayTicks }) * $lengthMult)
    $strikes = [Math]::Max(1, [int][Math]::Floor($rayTicks / $E.HitTicks))
    $baseStrikes = [Math]::Max(1, [int][Math]::Floor($r.RayTicks / $E.HitTicks))
    $blockTicks = if ($r.Blocks) { $rayTicks } else { 0 }
    $rayLands = if ($tier -ge 3 -or $g.Sweeps) { 1.0 } else { $RayHit }
    $rays = if ($g.Rays) { $g.Rays * $r.ReactorRayShare } else { 1.0 }
    $release = $E.Release[$tier - 1]
    if ($tier -lt 3 -and $t -contains "Emergency Vent") { $release = 1 - (1 - $release) * $E.EmergencyVentShare }
    $burning = if ($t -contains "Burning Ground") { $E.BurningGround } else { 1.0 }
    $burn = [Math]::Round($E.OverheatBurn * $(if ($t -contains "Refractory Lining") { 2.0 / 3.0 } else { 1.0 }) * $b.BurnMult)
    $halfDef = [Math]::Max(0.0, $b.Defense - $b.Pen) * 0.5
    $critMult = 1 + [Math]::Min(100.0, $b.Crit) / 100.0

    $heat = 0.0; $stored = 0.0; $over = $false; $ray = 0; $block = 0; $charged = 0
    $sinceFire = 99; $firing = 0; $streak = 0
    $shotTimer = 0.0; $dmg = 0.0; $rayDmg = 0.0; $discharges = 0; $overloads = 0; $overheats = 0; $hp = 0
    $total = 60 * $Seconds

    for ($tick = 0; $tick -lt $total; $tick++) {
        $pct = $heat / $maxHeat * 100

        # --- the key (ProcessTriggers runs before the item) ---------------------------------------
        if ($policy -eq "well" -and $ray -eq 0 -and -not $over -and $stored -gt 0 -and $pct -ge $ready -and $shotTimer -le 1) {
            $next = $gunHeat * $(if ($g.Cold -and $firing -ge $E.PulseColdAfter) { $E.PulseColdHeat } else { 1.0 }) * $heatMult
            if ($heat + $next -ge $maxHeat) {
                $overload = $tier -ge 2 -and $pct -ge $redLine
                $sum = $stored * $r.Share * (1 + $power) * $(if ($overload) { $ovlMult } else { 1.0 })
                # LengthPays: a strike is a sixth of the sum whatever the ray's length, so a longer ray
                # (the Moon Lord's, Long Exposure, the Laser Rifle) strikes more times; else the same sum
                # is cut into more, smaller strikes.
                $per = [Math]::Max(1.0, [Math]::Round($sum / $(if ($r.LengthPays) { $baseStrikes } else { $strikes })))
                $rayDmg += [Math]::Max(1.0, $per - $halfDef) * $strikes * $rayLands * $rays
                if ($overload) {
                    $overloads++
                    $lineHits = [Math]::Floor($E.ScorchTicks * $burning / $E.ScorchHitTicks)
                    $rayDmg += [Math]::Max(1.0, [Math]::Round($per * $E.ScorchShare * $burning) - $halfDef) * $lineHits * $LineHit
                }
                $discharges++
                $heat = if ($t -contains "Afterglow") { $maxHeat * $E.AfterglowPercent / 100 } else { 0.0 }
                $stored = 0.0; $ray = $rayTicks; $block = $blockTicks; $streak = 0; $firing = 0
                $charged = if ($t -contains "Lingering Charge") { $rayTicks + $E.LingeringTicks } else { 0 }
                $pct = $heat / $maxHeat * 100
            }
        }

        # --- the item ---------------------------------------------------------------------------------
        # (A blocked weapon does not bank its shots: the timer waits at 0.)
        $shotTimer -= 1
        if ($shotTimer -le 0 -and ($block -gt 0 -or $over)) { $shotTimer = 0.0 }
        if ($block -eq 0 -and -not $over -and $shotTimer -le 0) {
            $speed = $b.FireRate
            if ($pct -ge $E.CriticalPercent) { $speed *= 1 + $E.CriticalFireRate } elseif ($pct -ge $hotFrom) { $speed *= 1 + $E.HotFireRate }
            $streak++
            if ($g.Accel) { $speed *= 1 + $E.AccelPerShot * [Math]::Min($E.AccelMax, $streak) }
            $shotTimer += $g.UseTime / $speed
            $sinceFire = 0

            $addMult = 1 + $b.Ranged + $(if ($charged -gt 0) { $E.LingeringDamage } else { 0 })
            $weapon = $g.Damage * $addMult
            if ($g.Fusion -and $tier -ge 2 -and $pct -ge $redLine) { $weapon *= 1.25 }
            $dmg += [Math]::Max(1.0, $weapon - $halfDef) * $critMult * $g.Sig * $g.Bolts

            $heat += $gunHeat * $(if ($g.Cold -and $firing -ge $E.PulseColdAfter) { $E.PulseColdHeat } else { 1.0 }) * $heatMult
            $stored += $weapon * $g.Bolts
            if ($heat -ge $maxHeat) {
                $heat = $maxHeat; $overheats++; $hp += $burn
                if ($tier -ge 3) {
                    $before = $heat; $heat = $maxHeat * $release
                    $stored = $stored * (1 - (1 - $heat / $before) * (1 - [Math]::Min(0.9, $b.Keep)))
                } else { $over = $true }
            }
        }

        # --- PostUpdate ------------------------------------------------------------------------------
        if ($ray -gt 0) { $ray-- }
        if ($block -gt 0) { $block-- }
        if ($charged -gt 0) { $charged-- }
        $sinceFire++
        if ($sinceFire -gt $E.StreakGap) { $firing = 0; $streak = 0 } else { $firing++ }
        if ($sinceFire -gt $ventDelay -and $heat -gt 0) {
            $before = $heat
            $heat = [Math]::Max(0.0, $heat - $r.VentPerTick * $b.CoolMult)
            $stored = if ($heat -le 0) { 0.0 } else { $stored * (1 - (1 - $heat / $before) * (1 - [Math]::Min(0.9, $b.Keep))) }
        }
        if ($over -and $heat -le $maxHeat * $release) { $over = $false }
    }

    @{ DPS = ($dmg + $rayDmg) / $Seconds; Ray = $(if ($dmg + $rayDmg -gt 0) { $rayDmg / ($dmg + $rayDmg) } else { 0 })
       Discharges = $discharges; Overloads = $overloads; Overheats = $overheats; HpPerMin = $hp * 60.0 / $Seconds }
}

function Burst($b) {
    $g = $guns[$b.Gun]
    $weapon = $g.Damage * (1 + $b.Ranged)
    [Math]::Max(1.0, $weapon - [Math]::Max(0.0, $b.Defense - $b.Pen) * 0.5) * (1 + [Math]::Min(100.0, $b.Crit) / 100.0) * $g.Sig * $g.Bolts * 60 * $b.FireRate / $g.UseTime * $(if ($g.Accel) { 1 + $E.AccelPerShot * $E.AccelMax } else { 1.0 })
}

# A typical outfit at each stage. Ranged: every additive ranged damage bonus (the Energy nodes' plain
# Ranger shares included); Crit: the ranged crit chance; FireRate: the plain attack speed (Capacitor
# +4%, Overclock +8%); Pen: flat armour penetration; Defense: the boss's. The gear's Discharge hooks:
# HeatMult (Coolant Rig and its heirs x0.90, Reactor Suit x0.85, Reactor Covenant x0.765), Keep
# (Coilwright 0.5, Heat Sink Array / Arc Condenser / Covenant 0.25), Power (Reactor Suit 0.20, Arc
# Condenser 0.15, Reactor Covenant 0.45), ReadyDrop (Coilwright 10), RedLineDrop and OverloadBonus
# (Fusion Exo 10 and 0.25), BurnMult (Refractory Plating, the Condenser, the Covenant x0.5). Steps: the
# tier (0 before Plantera, 1 to the Moon Lord, 2 after). Tree: the Energy nodes taken (MELTDOWN left
# out: it Discharges by itself at 100%, so "never" and "well" meet).
$early = @("Heat Sink", "Capacitor", "Focused Lens", "Thermal Feedback", "Overclock")
$mid = $early + @("Refractory Lining", "Expanded Core", "Scorch", "Afterglow")
$late = $mid + @("Red Zone", "Plasma Conduits", "Emergency Vent", "Overload Coil", "Lingering Charge")
$full = $late + @("Long Exposure", "Chain Reaction", "Burning Ground", "Pressure Valve", "Twin Coils")
$none = @{ HeatMult = 1.0; CoolMult = 1.0; Keep = 0.0; Power = 0.0; ReadyDrop = 0.0; RedLineDrop = 0.0; OverloadBonus = 0.0; BurnMult = 1.0 }
function Build($name, $gun, $ranged, $crit, $fireRate, $pen, $def, $steps, $tree, $gear) {
    $b = @{ Name = $name; Gun = $gun; Ranged = $ranged; Crit = $crit; FireRate = $fireRate; Pen = $pen; Defense = $def; Steps = $steps; Tree = $tree }
    foreach ($k in $none.Keys) { $b[$k] = if ($gear.ContainsKey($k)) { $gear[$k] } else { $none[$k] } }
    $b
}
$coilRig = @{ ReadyDrop = 10.0; Keep = 0.5; HeatMult = 0.90 }                                    # Coilwright + Coolant Rig
$suitArray = @{ HeatMult = (0.85 * 0.90); Keep = 0.25; Power = 0.20 }                             # Reactor Suit + Heat Sink Array
$exoCond = @{ HeatMult = 0.90; Keep = 0.25; Power = 0.15; RedLineDrop = 10.0; OverloadBonus = 0.25; BurnMult = 0.5 }  # Fusion Exo + Arc Condenser
$exoCov = @{ HeatMult = 0.765; Keep = 0.25; Power = 0.45; RedLineDrop = 10.0; OverloadBonus = 0.25; BurnMult = 0.5 }  # Fusion Exo + Reactor Covenant
$builds = @(
    (Build "Early HM, Laser Rifle, Coilwright+Rig"         'Laser Rifle'       0.5 25 1.12 0  25 0 $early $coilRig),
    (Build "Early HM, Pulse SMG, Coilwright+Rig"           'Pulse SMG'         0.5 25 1.12 0  25 0 $early $coilRig),
    (Build "Early HM, Railgun Mk II, Coilwright+Rig"       'Railgun Mk II'     0.5 25 1.12 0  25 0 $early $coilRig),
    (Build "Post-mech, Arc Cannon, Suit+Array"             'Arc Cannon'        0.7 35 1.12 0  30 0 $mid $suitArray),
    (Build "Post-mech, Pulse Accelerator, Suit+Array"      'Pulse Accelerator' 0.7 35 1.12 0  30 0 $mid $suitArray),
    (Build "Post-mech, Hyper Beam, Suit+Array"             'Hyper Beam'        0.7 35 1.12 0  30 0 $mid $suitArray),
    (Build "After Plantera, Nova Cannon, Exo+Condenser"    'Nova Cannon'       0.9 45 1.12 5  26 1 $late $exoCond),
    (Build "Moon Lord fight, Fusion Rifle, Exo+Condenser"  'Fusion Rifle'      1.1 55 1.12 5  50 1 $late $exoCond),
    (Build "After Moon Lord, Celestial Beam, Exo+Cov."     'Celestial Beam'    1.3 60 1.12 5  50 2 $full $exoCov),
    (Build "After Moon Lord, Stellar Railgun, Exo+Cov."    'Stellar Railgun'   1.3 60 1.12 5  50 2 $full $exoCov),
    (Build "After Moon Lord, Singularity Rifle, Exo+Cov."  'Singularity Rifle' 1.3 60 1.12 5  50 2 $full $exoCov),
    (Build "After Moon Lord, Reactor Cannon, Exo+Cov."     'Reactor Cannon'    1.3 60 1.12 5  50 2 $full $exoCov)
)

$ruleSets = [ordered]@{
    # As steps 1 to 5 left it (2026-12-05).
    "before" = @{ Share = 0.30; VentPerTick = 0.55; VentDelay = 8; RayTicks = 60; PerfRayTicks = 90; TierPower = 0.10; OldHeat = $true; Blocks = $true; LengthPays = $false; ReactorRayShare = 0.6 }
    # Step 6, the game's now (tests\EnergyDischargeRulesSmokeTest.ps1 checks this line against the code).
    "now"    = @{ Share = 0.20; VentPerTick = 0.55; VentDelay = 30; RayTicks = 60; PerfRayTicks = 90; TierPower = 0.10; OldHeat = $false; Blocks = $false; LengthPays = $true; ReactorRayShare = 0.5 }
}

$names = if ($Rules -eq "both") { @($ruleSets.Keys) } else { @($Rules -split ",") }
foreach ($name in $names) {
    $r = $ruleSets[$name]
    ""
    "rules: $name (Share $($r.Share), vent $($r.VentPerTick)/tick after $($r.VentDelay) ticks; a fixed ray lands $([int]($RayHit * 100))%, the burning line $([int]($LineHit * 100))%)"
    "{0,-46} {1,6} {2,6} {3,6} {4,7} {5,7} {6,5} {7,5} {8,5} {9,6}" -f "build", "burst", "never", "well", "w/never", "w/burst", "ray", "disch", "ovl", "hp/min"
    foreach ($b in $builds) {
        $burst = Burst $b
        $never = Run $b "never" $r
        $well = Run $b "well" $r
        "{0,-46} {1,6:0} {2,6:0} {3,6:0} {4,6:0}% {5,6:0}% {6,4:0}% {7,5} {8,5} {9,6:0}" -f $b.Name, $burst, $never.DPS, $well.DPS, (100 * ($well.DPS / $never.DPS - 1)), (100 * ($well.DPS / $burst - 1)), (100 * $well.Ray), $well.Discharges, $well.Overloads, $never.HpPerMin
    }
}

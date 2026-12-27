# tools/sim_tech_assemble.ps1 -- the Tech Summoner's fleet against a boss, tick by tick (60 a second), to
# balance SCRAP and ASSEMBLE (D-054 step 9, 2026-12-10; the owner: "si a todo";
# docs/tech-summoner-assemble.md).
#
# It mirrors AssembleRules, TechSummonerPlayer, SuitWeapon and the drones (DroneMinion) on ONE boss:
#   * every drone fires on its own clock: a shot every ShotCooldown ticks (Rapid Cycling: x0.87) of the
#     kit's damage x (1 + the summon damage bonus), less half the boss's defense;
#   * a drone's shot knocks a piece of scrap off the boss PieceChance of the time; you pick up PICKUP of
#     them (an estimate: they fall at the boss and fly to you from MagnetRange x the magnet -- the
#     Targeting Uplink x2, the Salvager set x1.5); a piece fills ScrapPerPiece x the gain (the Bank's
#     share x1.3 in each piece that carries it, the Salvager set x1.25, Salvage Protocol x1.25);
#   * ASSEMBLE (the key, with the bar full): the drones stick to you for DurationTicks (+2 s Extended
#     Frame, +2 s the Exoframe set, the Fusion Capacitor and the Core, ...); while suited they do not
#     fire and drop no scrap -- the suit's WEAPON does: a shot every Cadence ticks that carries
#     ShotSeconds of the fleet's damage a second x SuitPower x the suit's damage (Calibrated Arms +10%,
#     Steady Arms +15% with the plates over half, the Dreadnought set +15%, the Covenant +10%), each of
#     its missiles or burst shots less half the defense; from Plantera the TURRETS add TurretShare of
#     their kind's damage a second (Turret Servos: a quarter faster, the same damage a second); the
#     world's tier adds its own (MechanicTierPlayer): scrap +0.2 and the weapon +10% a step past the Wall;
#   * then the key rests RestTicks (Quick Release 3 s less, the Core and the Covenant 2 s less, never
#     under MinRestTicks), and the bar fills again from nothing (Full Load: a fifth stays).
#   * ENDLESS ASSEMBLY (the keystone): in the suit the scrap still falls from what its weapon hits;
#     full when the suit ends on the clock, it goes on once more without resting.
#
# "before": as steps 1 to 8 left it (2026-12-10). The suit carried x1.5 the fleet at every tier for
# 10/12/14 s, the key rested 15/12/10 s, the turrets half their kind, and a drone's shot knocked a piece
# off 30% of the time: the bar filled in 1-5 s, so the scrap never mattered (the rest was the clock),
# and with the gear's seconds and cuts the suit was on 71-88% of a fight from Plantera. The key was
# worth +41/+57/+70/+95/+174% -- twice its siblings at every stage. "now": the step 9 pass --
#   * the suit holds 10 s and the key rests 15 s at EVERY tier: what grows is its power -- x1.1 the
#     fleet before Plantera, x1.3 from it -- and its turrets (now 0.4 of their kind);
#   * the scrap comes at a rate a DRONE-SECOND (0.14 pieces), not a shot, so a slow Rail scavenges as
#     much as a quick Omega; with the stage's gear the bar takes 4-11 s, about the rest: the gear that
#     fills it now counts;
#   * the Dreadnought set's "the suit's weapon and its turrets hit X% harder" is 10%, not 15%.
# Played well: +17/+25/+46/+53/+112%, beside the siblings.
#
# Two numbers a build: "never" -- the same fleet, never pressing the key -- and "well" -- presses it the
# moment it can. The GAIN is "well" against "never": what the key is worth. The siblings, measured the
# same way: the Advanced Summoner +17/+44/+52/+51/+98% (tools\sim_advanced_ascension.ps1), the Beast
# Tamer +20/+16/+51/+49/+111% (tools\sim_beast_primal.ps1). The target, as theirs: +15-20% early in
# hardmode, near +100% after the Moon Lord.
#
# Left out, the same in both columns: the player's own whip, knockback, the burns and the Electrified,
# the shots that strike OTHER foes. And the plates: the suit is counted as lasting its clock (a boss that
# breaks them ends it sooner, and the drones reboot 5 s). The suit's weapon is counted as always aimed at
# the boss and firing (you hold the click), every missile of a salvo striking it.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\sim_tech_assemble.ps1
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\sim_tech_assemble.ps1 -Rules now
param([string]$Rules = "both", [int]$Seconds = 180, [string]$Trial = "")
$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-Code($relative) { Get-Content -Raw (Join-Path $repoRoot $relative) }
function Const($src, $name) {
    $m = [regex]::Match($src, "(?:const|static readonly) (?:float|int) $name = ([0-9.]+)f?(?: \* (\d+))?;")
    if (-not $m.Success) { throw "No constant $name in the code (the simulation reads it)." }
    [double]$m.Groups[1].Value * $(if ($m.Groups[2].Success) { [double]$m.Groups[2].Value } else { 1.0 })
}

# --- The game's numbers, read off the code ---------------------------------------------------------
$ar = Read-Code "Content\Tech\AssembleRules.cs"
$A = @{}
foreach ($n in 'MaxScrap', 'ScrapPerPiece', 'PieceChance', 'PiecesPerDroneSecond', 'SuitTicks', 'RestTicks', 'TurretShare', 'MinRestTicks', 'RepeaterSlowTicks',
               'RailChargeTicks', 'OmegaBurst', 'MissileCadence', 'MissileSalvo', 'CoreRestCutTicks', 'SalvageScrapBonus',
               'UplinkMagnetMult', 'CalibratedDamage', 'ExtendedFrameTicks', 'QuickReleaseTicks', 'TurretServosCadence',
               'RapidCyclingCadence', 'FullLoadScrap', 'SteadyArmsDamage', 'EndlessAssemblyChains') {
    $A[$n] = Const $ar $n
}
# The durations, rests and turret kinds by tier ("tier >= MechanicTier.Perfected ? 14 * 60 : ... : 10 * 60;").
function Tiers($method, [switch]$Plain) {
    $unit = if ($Plain) { '' } else { ' \* 60' }
    $m = [regex]::Match($ar, "$method\(int tier\) =>\s*tier >= MechanicTier\.Perfected \? (\d+)$unit :\s*tier >= MechanicTier\.Deepened \? (\d+)$unit :\s*(\d+)$unit;")
    if (-not $m.Success) { throw "AssembleRules.$method is not the three-tier shape the simulation reads." }
    $k = if ($Plain) { 1 } else { 60 }
    @(($k * [int]$m.Groups[3].Value), ($k * [int]$m.Groups[2].Value), ($k * [int]$m.Groups[1].Value))
}
$turretKinds = Tiers 'TurretKinds' -Plain
# The suit's power by tier ("SuitPower(int tier) => tier >= MechanicTier.Deepened ? 1.3f : 1.1f;").
$m = [regex]::Match($ar, 'SuitPower\(int tier\) => tier >= MechanicTier\.Deepened \? ([0-9.]+)f : ([0-9.]+)f;')
if (-not $m.Success) { throw "AssembleRules.SuitPower is not the two-step shape the simulation reads." }
$codePower = @([double]$m.Groups[2].Value, [double]$m.Groups[1].Value, [double]$m.Groups[1].Value)

# The suit's weapon: its cadence, the seconds of fleet fire one projectile carries, and how many
# projectiles a volley throws (AssembleRules.Cadence / ShotSeconds; SuitWeapon). Checked against the code.
foreach ($pin in @('SuitKind\.Tesla => 24,', 'SuitKind\.Plasma => 36,', 'SuitKind\.Rail => RailChargeTicks,', 'SuitKind\.Missile => MissileCadence,',
                   'SuitKind\.Omega => 30,', '_ => 12,', 'SuitKind\.Rail => RailChargeTicks / 60f \* 1\.15f,', 'SuitKind\.Omega => 30f / 60f / OmegaBurst,',
                   'SuitKind\.Missile => MissileCadence / 60f / MissileSalvo,')) {
    if ($ar -notmatch $pin) { throw "AssembleRules' suit cadence changed ('$pin'): update the simulation." }
}
function Cadence($kind) { switch ($kind) { 'Repeater' { $A.RepeaterSlowTicks } 'Tesla' { 24 } 'Plasma' { 36 } 'Rail' { $A.RailChargeTicks } 'Missile' { $A.MissileCadence } 'Omega' { 30 } default { 12 } } }
function ShotSeconds($kind) { switch ($kind) { 'Rail' { $A.RailChargeTicks / 60.0 * 1.15 } 'Omega' { 30.0 / 60 / $A.OmegaBurst } 'Missile' { $A.MissileCadence / 60.0 / $A.MissileSalvo } default { (Cadence $kind) / 60.0 } } }
function Volley($kind) { switch ($kind) { 'Omega' { $A.OmegaBurst } 'Missile' { $A.MissileSalvo } default { 1 } } }
$turretCadence = @{}
foreach ($k in 'Repeater', 'Tesla', 'Plasma', 'Rail', 'Missile', 'Omega') {
    $m = [regex]::Match($ar, "TurretCadence\(SuitKind kind\) => kind switch[\s\S]*?SuitKind\.$k => (\d+),")
    if (-not $m.Success) { throw "No turret cadence for $k in AssembleRules." }
    $turretCadence[$k] = [double]$m.Groups[1].Value
}
$turretCadence['Scout'] = [double][regex]::Match($ar, "TurretCadence\(SuitKind kind\) => kind switch[\s\S]*?_ => (\d+),").Groups[1].Value

# The drones (tests\TechDpsSourceSmokeTest.ps1 reads them the same way): the kit's damage, the ticks.
$order = @('Scout', 'Repeater', 'Tesla', 'Plasma', 'Rail', 'Missile', 'Omega')   # SuitKind: a tie goes to the later
$drone = @{}
foreach ($k in $order) {
    $kit = Read-Code "Content\Items\Weapons\Summoner\${k}DroneKit.cs"
    $src = Read-Code "Content\Projectiles\Summoner\${k}Drone.cs"
    $drone[$k] = @{ Damage = [double][regex]::Match($kit, 'SetKitDefaults\((\d+),').Groups[1].Value
                    Ticks = [double][regex]::Match($src, 'override int ShotCooldown => (\d+);').Groups[1].Value
                    Slots = $(switch ([regex]::Match($src, 'override float Slots => SummonSize\.(\w+);').Groups[1].Value) { 'Small' { 0.5 } 'Large' { 2.0 } 'Huge' { 3.0 } default { 1.0 } }) }
}

# --- One fight ------------------------------------------------------------------------------------------
function Run($b, [string]$policy, $r) {
    $t = $b.Tree; $g = $b.Gear; $tier = $b.Tier; $steps = $tier - 1
    $has = @{}; foreach ($n in $t) { $has[$n] = $true }
    $halfDef = $b.Defense * 0.5

    # The fleet, and the suit it makes (the kind you have most of; the next kinds ride as turrets).
    $fleet = @(); $i = 0; $count = @{}
    foreach ($k in $b.Fleet) {
        $cd = if ($has["Rapid Cycling"]) { [Math]::Floor($drone[$k].Ticks * $A.RapidCyclingCadence) } else { $drone[$k].Ticks }
        $pd = [Math]::Floor($drone[$k].Damage * $r.DroneMult * (1 + $b.Summon))
        $chance = if ($r.PiecesPerDroneSecond -gt 0) { $r.PiecesPerDroneSecond * $drone[$k].Slots * $drone[$k].Ticks / 60.0 } else { $r.PieceChance }
        $fleet += @{ Kind = $k; Pd = $pd; Cd = $cd; Off = ($i * 7) % $cd; Chance = $chance }
        $count[$k] = $drone[$k].Slots + $(if ($count.Contains($k)) { $count[$k] } else { 0 })
        $i++
    }
    $kinds = @($count.Keys | Sort-Object @{ Expression = { $count[$_] }; Descending = $true }, @{ Expression = { $order.IndexOf($_) }; Descending = $true })
    $suit = $kinds[0]
    $turrets = @($kinds | Select-Object -Skip 1 -First $r.TurretKinds[$tier - 1])
    $fleetDps = 0.0; $kindDps = @{}
    foreach ($d in $fleet) {
        $dps = $d.Pd * 60.0 / $d.Cd; $fleetDps += $dps
        $kindDps[$d.Kind] = $dps + $(if ($kindDps.Contains($d.Kind)) { $kindDps[$d.Kind] } else { 0.0 })
    }

    $dreadAdj = if ($g.Parts -contains 'Dreadnought') { $r.Dread - $dread } else { 0.0 }
    $mult = 1 + $g.SuitDamage + $dreadAdj + 0.1 * $steps + $(if ($has["Calibrated Arms"]) { $A.CalibratedDamage } else { 0.0 }) + $(if ($has["Steady Arms"]) { $A.SteadyArmsDamage } else { 0.0 })
    $duration = $r.Durations[$tier - 1] + $(if ($has["Extended Frame"]) { $A.ExtendedFrameTicks } else { 0 }) + $g.SuitTicks
    $rest = [Math]::Max($A.MinRestTicks, $r.Rests[$tier - 1] - $g.RestCut - $(if ($has["Quick Release"]) { $A.QuickReleaseTicks } else { 0 }))
    $magnet = $g.Magnet * $(if ($has["Targeting Uplink"]) { $A.UplinkMagnetMult } else { 1.0 })
    $pickup = [Math]::Min(0.85, 0.35 * $magnet)
    $perPiece = $A.ScrapPerPiece * ($g.Gain + 0.2 * $steps) * $(if ($has["Salvage Protocol"]) { 1 + $A.SalvageScrapBonus } else { 1.0 })
    $perPiece *= $pickup                                 # what one piece knocked off is worth, on average
    $suitHit = $r.PieceChance * $perPiece                # a suit's shot (ENDLESS ASSEMBLY)
    $endless = $has["ENDLESS ASSEMBLY"] -eq $true
    $power = $r.SuitPower[$tier - 1]

    $shot = [Math]::Max(1, [Math]::Round($fleetDps * $power * $mult * (ShotSeconds $suit)))
    $cad = Cadence $suit; $volley = Volley $suit
    $tur = foreach ($k in $turrets) {
        $c = [Math]::Max(1, [Math]::Round($turretCadence[$k] * $(if ($has["Turret Servos"]) { $A.TurretServosCadence } else { 1.0 })))
        @{ Kind = $k; Cad = $c; Dmg = [Math]::Max(1, [Math]::Round($kindDps[$k] * $r.TurretShare * $mult * $c / 60.0)) }
    }

    $scrap = 0.0; $suited = 0; $cooldown = 0; $since = 0; $chains = 0
    $dmg = 0.0; $suitTicks = 0; $suits = 0; $firstFull = -1
    $total = 60 * $Seconds
    for ($tick = 0; $tick -lt $total; $tick++) {
        # --- the key -----------------------------------------------------------------------------------
        if ($policy -eq "well" -and $suited -eq 0 -and $cooldown -eq 0 -and $scrap -ge $A.MaxScrap) {
            $scrap = if ($has["Full Load"]) { $A.MaxScrap * $A.FullLoadScrap } else { 0.0 }
            $suited = $duration; $since = 0; $cooldown = $duration + $rest; $suits++; $chains = 0
        }

        if ($suited -eq 0) {
            # --- the drones fire, and knock scrap off ---------------------------------------------------------
            foreach ($d in $fleet) {
                if ((($tick + $d.Off) % $d.Cd) -eq 0) {
                    $dmg += [Math]::Max(1.0, $d.Pd - $halfDef)
                    $scrap = [Math]::Min($A.MaxScrap, $scrap + $d.Chance * $perPiece)
                    if ($firstFull -lt 0 -and $scrap -ge $A.MaxScrap) { $firstFull = $tick }
                }
            }
        }
        else {
            # --- the suit: its weapon and its turrets ----------------------------------------------------------
            $fire = if ($suit -eq 'Rail') { $since -gt 0 -and ($since % $cad) -eq 0 } else { ($since % $cad) -eq 0 }
            if ($fire) {
                $dmg += $volley * [Math]::Max(1.0, $shot - $halfDef)
                if ($endless) { $scrap = [Math]::Min($A.MaxScrap, $scrap + $volley * $suitHit) }
            }
            foreach ($tu in $tur) {
                if (($since % $tu.Cad) -eq 0) {
                    $dmg += [Math]::Max(1.0, $tu.Dmg - $halfDef)
                    if ($endless) { $scrap = [Math]::Min($A.MaxScrap, $scrap + $suitHit) }
                }
            }
            $since++; $suitTicks++; $suited--
            # --- the clock runs out: ENDLESS ASSEMBLY goes on once with the bar full --------------------------
            if ($suited -eq 0) {
                $cooldown = $rest
                if ($endless -and $scrap -ge $A.MaxScrap -and $chains -lt $A.EndlessAssemblyChains) {
                    $scrap = if ($has["Full Load"]) { $A.MaxScrap * $A.FullLoadScrap } else { 0.0 }
                    $suited = $duration; $since = 0; $cooldown = $duration + $rest; $suits++; $chains++
                }
            }
        }
        if ($cooldown -gt 0) { $cooldown-- }
    }

    $firstSeconds = if ($firstFull -ge 0) { $firstFull / 60.0 } else { [double]::PositiveInfinity }
    @{ DPS = $dmg / $Seconds; Uptime = $suitTicks / $total; Suits = $suits; Duration = $duration; Rest = $rest
       Fill = $firstSeconds; Suit = $suit; Turrets = $turrets.Count; Mult = $mult }
}

# --- The builds -----------------------------------------------------------------------------------------
# The same stages, slots, summon damage and boss defense as the Advanced Summoner's and the Beast Tamer's,
# so the three Summoners weigh alike (a Missile and an Omega fill two slots: D-091). Every slot holds a drone of the stage (step 8's peers): Plasma early
# in hardmode, Rail after the mechanical bosses, Missiles after Plantera with Rails to ride as the turret,
# Omegas after the Moon Lord with Missiles and Rails. Gear: the hooks the outfit sets -- Gain (the Bank's
# x1.3 in each piece that carries it: the Fusion Capacitor and the Reactive Plating each, the Core once,
# the Crown x1.3, the Covenant x1.69; the Salvager set x1.25), Magnet (the Salvager set x1.5), SuitTicks
# (the Exoframe set, the Capacitor, the Core and the Covenant +120 each), RestCut (the Core and the
# Covenant 120), SuitDamage (the Dreadnought set +0.15, the Covenant +0.10).
$early = @("Salvage Protocol", "Targeting Uplink", "Spare Chassis", "Reinforced Plating", "Calibrated Arms")
$mid = $early + @("Extended Frame", "Field Repairs", "Hangar Bay", "Quick Release", "Turret Servos")
$late = $mid + @("Rapid Cycling", "Reactive Armor", "Assembly Line", "Self-Repair", "Full Load")
$full = $late + @("Steady Arms", "Scrap Furnace", "Grand Hangar", "Final Plate", "ENDLESS ASSEMBLY")
# The Dreadnought set's "the suit's weapon and its turrets hit X% harder", read off the set.
$dread = [double][regex]::Match((Read-Code "Content\Items\Armor\DreadnoughtSet.cs"), 'tech\.AccSuitDamage \+= ([0-9.]+)f;').Groups[1].Value
if ($dread -le 0) { throw "No AccSuitDamage in the Dreadnought set (the simulation reads it)." }
$trialDread = if ($Trial -match 'Dread=([0-9.]+)') { [double]$Matches[1] } else { $dread }
function Gear($parts) {
    $g = @{ Gain = 1.0; Magnet = 1.0; SuitTicks = 0; RestCut = 0; SuitDamage = 0.0; Parts = $parts }
    foreach ($p in $parts) {
        switch ($p) {
            'Salvager'    { $g.Gain *= 1.25; $g.Magnet *= 1.5 }
            'Exoframe'    { $g.SuitTicks += 120 }
            'Dreadnought' { $g.SuitDamage += $dread }
            'Capacitor'   { $g.Gain *= 1.30; $g.SuitTicks += 120 }
            'Plating'     { $g.Gain *= 1.30 }
            'Core'        { $g.Gain *= 1.30; $g.SuitTicks += 120; $g.RestCut += $A.CoreRestCutTicks }
            'Crown'       { $g.Gain *= 1.30 }
            'Covenant'    { $g.Gain *= 1.69; $g.SuitTicks += 120; $g.RestCut += $A.CoreRestCutTicks; $g.SuitDamage += 0.10 }
        }
    }
    $g
}
function Build($name, $fleet, $summon, $def, $tier, $tree, $parts) {
    @{ Name = $name; Fleet = $fleet; Summon = $summon; Defense = $def; Tier = $tier; Tree = $tree; Gear = (Gear $parts) }
}
function Many($kind, $n) { @(1..$n | ForEach-Object { $kind }) }
$builds = @(
    (Build "Early HM, 7 Plasma, Salvager+Cap+Plating"       (Many 'Plasma' 7) 0.50 25 1 $early @('Salvager', 'Capacitor', 'Plating')),
    (Build "Post-mech, 9 Rail, Exoframe+Cap+Plating"        (Many 'Rail' 9) 0.75 30 1 $mid @('Exoframe', 'Capacitor', 'Plating')),
    (Build "After Plantera, 3 Missile+4 Rail, Exoframe+Core" ((Many 'Missile' 3) + (Many 'Rail' 4)) 0.95 26 2 $late @('Exoframe', 'Core')),
    (Build "Moon Lord fight, 4 Mis.+5 Rail, Dread.+Core+Crn" ((Many 'Missile' 4) + (Many 'Rail' 5)) 1.15 50 2 $late @('Dreadnought', 'Core', 'Crown')),
    (Build "After Moon Lord, 5 Omega+1 Mis.+3 Rail, Dr.+Cov" ((Many 'Omega' 5) + (Many 'Missile' 1) + (Many 'Rail' 3)) 1.35 50 3 $full @('Dreadnought', 'Covenant'))
)

$ruleSets = [ordered]@{
    # As steps 1 to 8 left it: the suit x1.5 the fleet, 10/12/14 s, a rest of 15/12/10 s, turrets at half
    # their kind, a piece on 30% of the shots.
    "before" = @{ SuitPower = @(1.5, 1.5, 1.5); Durations = @(600, 720, 840); Rests = @(900, 720, 600); TurretShare = 0.5; PieceChance = 0.30
                  PiecesPerDroneSecond = 0.0; TurretKinds = @(0, 1, 7); DroneMult = 1.0; Dread = 0.15 }
    # Step 9, the game's now (read off AssembleRules).
    "now"    = @{ SuitPower = $codePower; PiecesPerDroneSecond = $A.PiecesPerDroneSecond; Durations = @($A.SuitTicks, $A.SuitTicks, $A.SuitTicks); Rests = @($A.RestTicks, $A.RestTicks, $A.RestTicks); Dread = $dread; TurretShare = $A.TurretShare; PieceChance = $A.PieceChance
                  TurretKinds = $turretKinds; DroneMult = 1.0 }
}

# A trial while balancing: -Trial "SP=1.2,1.4,1.5;Dur=8,12,14;Rest=15,12,10;Turret=0.4;PPS=0.12"
if ($Trial) {
    $tr = @{}; foreach ($k in $ruleSets["now"].Keys) { $tr[$k] = $ruleSets["now"][$k] }
    foreach ($part in $Trial -split ';') {
        $kv = $part -split '='; $v = @($kv[1] -split ',' | ForEach-Object { [double]$_ })
        switch ($kv[0]) { 'SP' { $tr.SuitPower = $v } 'Dur' { $tr.Durations = @($v | % { 60 * $_ }) } 'Rest' { $tr.Rests = @($v | % { 60 * $_ }) }
                          'Turret' { $tr.TurretShare = $v[0] } 'PPS' { $tr.PiecesPerDroneSecond = $v[0] } 'PC' { $tr.PieceChance = $v[0] } 'Dread' { $tr.Dread = $trialDread } }
    }
    $ruleSets["trial"] = $tr; $Rules = "trial"
}
$names = if ($Rules -eq "both") { @($ruleSets.Keys) } else { @($Rules -split ",") }
foreach ($name in $names) {
    $r = $ruleSets[$name]
    ""
    "rules: $name (suit x$(($r.SuitPower | % { '{0:0.##}' -f $_ }) -join '/') the fleet, $(($r.Durations | % { $_ / 60 }) -join '/') s, rest $(($r.Rests | % { $_ / 60 }) -join '/') s, turrets x$($r.TurretShare) their kind, $(if ($r.PiecesPerDroneSecond -gt 0) { "$($r.PiecesPerDroneSecond) pieces a drone-second" } else { "a piece on $([Math]::Round(100 * $r.PieceChance))% of the shots" }); a lone boss)"
    "{0,-50} {1,6} {2,6} {3,6} {4,6} {5,5} {6,-12} {7,6} {8,5} {9,5} {10,5}" -f "build", "never", "well", "gain", "uptime", "suits", "suit", "x suit", "fill", "on", "rest"
    foreach ($b in $builds) {
        $never = Run $b "never" $r
        $well = Run $b "well" $r
        $suitName = $well.Suit + $(if ($well.Turrets -gt 0) { "+$($well.Turrets)" } else { "" })
        "{0,-50} {1,6:0} {2,6:0} {3,5:0}% {4,5:0}% {5,5} {6,-12} {7,6:0.00} {8,4:0.0}s {9,4:0}s {10,4:0}s" -f $b.Name, $never.DPS, $well.DPS, (100 * ($well.DPS / $never.DPS - 1)), (100 * $well.Uptime), $well.Suits, $suitName, $well.Mult, $well.Fill, ($well.Duration / 60.0), ($well.Rest / 60.0)
    }
}

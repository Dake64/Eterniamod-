# tools/sim_advanced_ascension.ps1 -- the Advanced Summoner's army against a boss, tick by tick (60 a
# second), to balance THE ASCENSION (D-052, Advanced Summoner step 6, 2026-12-06; the owner: "continua
# con todo hasta que quede completo"; docs/advanced-summoner-ascension.md, sections 2 and 7).
#
# It mirrors AscensionRules, AdvancedSummonerPlayer, AscensionEcho and the legion (LegionMinion) on ONE
# boss, marked (the whip or the staff's right click), with every slot filled by the legion staff of
# the stage:
#   * every legionnaire lunges on its own clock (AttackTicks, staggered) for the staff's damage x
#     (1 + the summon damage bonus) x the swarm synergy (+5% for every other one alive, up to +30%);
#     the boss's defense is halved (the game's rule), x the staff's DefenseKept (the Golem 0.75, the
#     Wraith 0.5), less the armour penetration (the Sentinel's Electrified: 8);
#   * COMMAND fills every tick the army is fighting: 100 in FullArmySeconds with every slot filled,
#     x the gear's and Rallying Cry's rate, x the marked foe's (x2; Herald's Mark x2.5; the Herald set
#     +1); it does not fill during the Ascension nor while the key rests;
#   * the ASCENSION (the key, with the bar full): 6/7/8 s by tier (+1 s Bright Halo, the Herald's Horn,
#     the Banner, Legion Regalia); the tier's summon damage bonus (Exaltation +10%, the Covenant +10%;
#     Judgment +10% on the marked foe) -- ADDED to the other summon bonuses, or MULTIPLYING them;
#     every hit throws an ECHO of the tier's share of the hit's source damage (Deep Echo +10%, the
#     gear more) -- on a lone boss, one echo a hit, at the boss -- that loses the boss's half defense;
#     one echo a legionnaire every 10 ticks at most (they lunge every 30 or more: every hit);
#   * as it ends: from the Moon Lord (First Light: at every tier, at half before it) every summon --
#     12 at most -- bursts upon the boss for its full hit (the LAST LIGHT); Fading Glory keeps +10% for
#     3 s; ETERNAL HOST leaves the bar at a quarter (on a lone boss no kill prolongs it);
#   * then the key RESTS the tier's time (Short Vigil 3 s less; the Banner 2 s less, never under 3)
#     and the bar waits.
#
# "before": as steps 1 to 5 left it (2026-12-06). The gear and the mark filled the bar in one or two
# seconds, so only the 10 s rest held the Ascension back: it was up 41-60% of every fight from the
# start of Hardmode. Its +20%, added to every other summon bonus, thinned as they grew (+17% beside
# the late gear). Played well: +24/+56/+61/+56/+59% from the Wall to after the Moon Lord -- too much
# early, too little late. "now": the step 6 pass --
#   * the bar takes 20 s of a full army (10 s on the marked foe), so filling it is part of the cycle;
#   * the Ascension MULTIPLIES summon damage: x1.2, x1.3 from the Moon Lord;
#   * the echo is 20% of the hit, 40% from the Moon Lord (it was 30% at every tier);
#   * the key rests 15 s, 12 from Plantera, 10 from the Moon Lord (it was 10 at every tier).
# Played well: +17/+44/+52/+51/+98%; marking the boss is worth twice what it was (unmarked:
# +9/+28/+32/+31/+62%). The post-mech build stays over the siblings (+44% against +16-30%): there
# the mid-tree nodes and three Ascension pieces stack on tier I; with the early tree it is +27%
# (docs/PENDIENTES_Y_RIESGOS.md, for the owner).
#
# Two numbers a build: "never" -- the same army, the same gear, never pressing the key -- and "well"
# -- presses it the moment the bar is full. The GAIN is "well" against "never": what the key is worth.
# The siblings, measured the same way (the mechanic against the same weapon alone): the Gunslinger
# +11/+16/+44/+50/+94%, the Archer +16/+30/+33/+79/+114%, the Energy Gunner +14-22/+20-28/+38/+57/
# +77-121%. The design's target (section 2): +15-20% early in hardmode, near +100% after the Moon Lord.
#
# Left out, the same in both columns: the whip's own hits and its tag (Echoing Lash's echoes are the
# whip's), crits (summons do not crit), knockback, the burns and slows of the staves' signatures.
# Crowds are left out too: on a crowd the echo leaps to other foes (two from Plantera, three with
# Choir of Echoes), Far Echo and Rippling Echo reach farther, ETERNAL HOST is prolonged by the kills
# -- the Ascension is worth more there than on a lone boss.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\sim_advanced_ascension.ps1
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\sim_advanced_ascension.ps1 -Unmarked
param([string]$Rules = "both", [switch]$Unmarked, [int]$Seconds = 120)
$ErrorActionPreference = "Stop"

# AscensionRules' numbers (tests\AscensionRulesSmokeTest.ps1 pins them in the code).
$A = @{
    MaxCommand = 100.0; MarkedMult = 2.0; HeraldsMarkMult = 2.5; RallyingCryRate = 1.15
    JudgmentBonus = 0.10; BrightHaloTicks = 60; DeepEchoExtra = 0.10; ShortVigilCutTicks = 180; ExaltationExtra = 0.10
    FadingGloryTicks = 180; FadingGloryBonus = 0.10; FirstLightShare = 0.5; EternalHostCommand = 25.0
    EchoCooldownTicks = 10; MaxNovas = 12; MinRestTicks = 180; BannerRestCutTicks = 120
}

# LegionMinion: the swarm synergy (a legionnaire's slots are its size: D-091).
$L = @{ SwarmPer = 0.05; SwarmCap = 0.30 }

# The legion staves (SummonDpsSourceSmokeTest weighs them): damage, ticks between lunges, the share of
# defense the hit still meets, the armour penetration its signature leaves on the boss.
$staves = @{
    'Fusion Matrix'     = @{ Slots = 1.0; Damage = 48; Ticks = 42; DefKept = 0.75; Pen = 0 }
    'Sentinel Beacon'   = @{ Slots = 1.0; Damage = 53; Ticks = 36; DefKept = 1.0;  Pen = 8 }
    'Phantom Reliquary' = @{ Slots = 1.0; Damage = 114; Ticks = 30; DefKept = 1.0;  Pen = 0 }
    'Singularity Core'  = @{ Slots = 1.0; Damage = 138; Ticks = 30; DefKept = 0.5;  Pen = 0 }
}

function Run($b, [string]$policy, $r) {
    $s = $staves[$b.Staff]
    $t = $b.Tree
    $g = $b.Gear
    $tier = $b.Tier

    $count = [int]($b.Slots / $s.Slots)
    $synergy = 1 + [Math]::Min($L.SwarmCap, ($count - 1) * $L.SwarmPer)
    $marked = -not $Unmarked

    # The bar: per tick, a full army.
    $rate = $g.Rate * $(if ($t -contains "Rallying Cry") { $A.RallyingCryRate } else { 1.0 })
    $markedMult = $(if ($t -contains "Herald's Mark") { $A.HeraldsMarkMult } else { $A.MarkedMult }) + $g.MarkedBonus
    $fill = $A.MaxCommand / (60 * $r.FullArmySeconds) * $rate * $(if ($marked) { $markedMult } else { 1.0 })

    # The Ascension.
    $duration = $r.Durations[$tier - 1] + $g.BonusTicks + $(if ($t -contains "Bright Halo") { $A.BrightHaloTicks } else { 0 })
    $ascBonus = $r.DamageBonus[$tier - 1] + $(if ($t -contains "Exaltation") { $A.ExaltationExtra } else { 0.0 }) + $g.AscDamage
    $mult = $r.Multiply
    $echoShare = $r.EchoShare[$tier - 1] + $(if ($t -contains "Deep Echo") { $A.DeepEchoExtra } else { 0.0 }) + $g.EchoShare
    $judgment = if ($marked -and $t -contains "Judgment") { 1 + $A.JudgmentBonus } else { 1.0 }
    $rest = [Math]::Max($A.MinRestTicks, ($r.RestTicks[$tier - 1] - $(if ($t -contains "Short Vigil") { $A.ShortVigilCutTicks } else { 0 })) - $g.RestCut)
    $firstLight = $t -contains "First Light"
    $novaShare = if ($tier -ge 3) { 1.0 } elseif ($firstLight) { $A.FirstLightShare } else { 0.0 }
    $glory = $t -contains "Fading Glory"
    $eternalHost = $t -contains "Eternal Host"

    $halfDef = [Math]::Max(0.0, $b.Defense - $s.Pen) * 0.5
    $halfDefAsc = [Math]::Max(0.0, $b.Defense - $s.Pen - $g.AscPen) * 0.5

    $command = 0.0; $asc = 0; $cooldown = 0; $gloryLeft = 0; $fighting = $false
    $dmg = 0.0; $echoDmg = 0.0; $novaDmg = 0.0; $ascTicks = 0; $ascensions = 0
    $total = 60 * $Seconds

    for ($tick = 0; $tick -lt $total; $tick++) {
        # --- the key (ProcessTriggers runs before the hits) ---------------------------------------
        if ($policy -eq "well" -and $asc -eq 0 -and $cooldown -eq 0 -and $command -ge $A.MaxCommand) {
            $command = 0.0; $asc = $duration; $cooldown = $duration + $rest; $gloryLeft = 0; $ascensions++
        }

        # --- the lunges -----------------------------------------------------------------------------
        $bonus = $b.Summon + $(if ($asc -gt 0) { $(if ($mult) { 0.0 } else { $ascBonus }) } elseif ($gloryLeft -gt 0) { $A.FadingGloryBonus } else { 0.0 })
        $hd = if ($asc -gt 0) { $halfDefAsc } else { $halfDef }
        for ($i = 0; $i -lt $count; $i++) {
            if (($tick + $i * 7) % $s.Ticks -ne 0) { continue }
            $source = [Math]::Floor($s.Damage * (1 + $bonus)) * $(if ($mult -and $asc -gt 0) { 1 + $ascBonus } else { 1.0 }) * $synergy * $(if ($asc -gt 0) { $judgment } else { 1.0 })
            $dmg += [Math]::Max(1.0, $source - $hd * $s.DefKept)
            $fighting = $true
            if ($asc -gt 0) {
                # One echo a hit (they lunge far slower than the echo's 10 ticks): at the boss, alone.
                $echo = [Math]::Max(1.0, [Math]::Round($source * $echoShare))
                $echoDmg += [Math]::Max(1.0, $echo - $halfDef)
            }
        }
        if ($asc -gt 0) { $ascTicks++ }

        # --- PostUpdate --------------------------------------------------------------------------------
        if ($gloryLeft -gt 0) { $gloryLeft-- }
        if ($asc -gt 0) {
            $asc--
            if ($asc -eq 0) {
                if ($novaShare -gt 0) {
                    $hit = $(if ($mult) { [Math]::Floor($s.Damage * (1 + $b.Summon)) * (1 + $ascBonus) } else { [Math]::Floor($s.Damage * (1 + $b.Summon + $ascBonus)) })
                    $novaDmg += [Math]::Min($A.MaxNovas, $count) * [Math]::Max(1.0, [Math]::Round($hit * $novaShare) - $halfDef)
                }
                if ($glory) { $gloryLeft = $A.FadingGloryTicks }
                if ($eternalHost) { $command = $A.EternalHostCommand }
            }
        }
        elseif ($cooldown -gt 0) { }
        elseif ($fighting) { $command = [Math]::Min($A.MaxCommand, $command + $fill) }
        if ($cooldown -gt 0) { $cooldown-- }
    }

    $sum = $dmg + $echoDmg + $novaDmg
    @{ DPS = $sum / $Seconds; Uptime = $ascTicks / $total; Ascensions = $ascensions
       Echo = $(if ($sum -gt 0) { $echoDmg / $sum } else { 0 }); Nova = $(if ($sum -gt 0) { $novaDmg / $sum } else { 0 })
       Cycle = $duration + $rest + [Math]::Ceiling(($A.MaxCommand - $(if ($eternalHost) { $A.EternalHostCommand } else { 0 })) / $fill) }
}

# A typical outfit at each stage. Slots: every minion slot (1 base, the promotion's +1, the Host nodes,
# the armour, the accessories, a Pygmy Necklace), all filled with the stage's staff. Summon: every
# additive summon damage bonus (the Fusion nodes' plain shares included). Defense: the boss's.
# Tier: I (the Wall), II (Plantera), III (the Moon Lord). Gear: the hooks the outfit sets --
# Rate (the Sigil's share x1.3 in each piece that carries it, the Herald set x1.25, the Crown x1.3),
# MarkedBonus (the Herald set +1), BonusTicks (the Horn, the Banner, the Covenant, Legion Regalia: 60
# each), EchoShare (Standard +0.10, Banner +0.10, Regalia +0.10, Crown +0.05, Covenant +0.15),
# RestCut (the Banner and the Covenant: 120), AscDamage (the Covenant +0.10), AscPen (Ascendant +10).
$early = @("Rallying Cry", "Herald's Mark", "Swelling Ranks", "Judgment", "Bright Halo")
$mid = $early + @("Deep Echo", "Far Echo", "Gathering Host", "Short Vigil", "Exaltation")
$late = $mid + @("Fading Glory", "Rippling Echo", "Rising Host", "Echoing Lash", "Unbroken Command")
$full = $late + @("Choir of Echoes", "Endless Chorus", "Countless Host", "First Light", "Eternal Host")
$none = @{ Rate = 1.0; MarkedBonus = 0.0; BonusTicks = 0; EchoShare = 0.0; RestCut = 0; AscDamage = 0.0; AscPen = 0 }
function Gear($parts) {
    $g = @{}; foreach ($k in $none.Keys) { $g[$k] = $none[$k] }
    foreach ($p in $parts) {
        switch ($p) {
            'Herald set'  { $g.Rate *= 1.25; $g.MarkedBonus += 1.0 }
            'Regalia set' { $g.BonusTicks += 60; $g.EchoShare += 0.10 }
            'Ascendant'   { $g.AscPen += 10 }
            'Standard'    { $g.Rate *= 1.30; $g.EchoShare += 0.10 }
            'Horn'        { $g.Rate *= 1.30; $g.BonusTicks += 60 }
            'Banner'      { $g.Rate *= 1.30; $g.EchoShare += 0.10; $g.BonusTicks += 60; $g.RestCut += $A.BannerRestCutTicks }
            'Crown'       { $g.Rate *= 1.30; $g.EchoShare += 0.05 }
            'Covenant'    { $g.Rate *= 1.69; $g.EchoShare += 0.15; $g.BonusTicks += 60; $g.RestCut += $A.BannerRestCutTicks; $g.AscDamage += 0.10 }
        }
    }
    $g
}
function Build($name, $staff, $slots, $summon, $def, $tier, $tree, $parts) {
    @{ Name = $name; Staff = $staff; Slots = $slots; Summon = $summon; Defense = $def; Tier = $tier; Tree = $tree; Gear = (Gear $parts) }
}
$builds = @(
    (Build "Early HM, Fusion Matrix, Herald+Standard"       'Fusion Matrix'     7  0.50 25 1 $early @('Herald set', 'Standard')),
    (Build "Post-mech, Sentinel Beacon, Regalia+Std+Horn"   'Sentinel Beacon'   9  0.75 30 1 $mid @('Regalia set', 'Standard', 'Horn')),
    (Build "After Plantera, Phantom Reliquary, Regalia+Bnr" 'Phantom Reliquary' 10 0.95 26 2 $late @('Regalia set', 'Banner')),
    (Build "Moon Lord fight, Phantom Rel., Ascend.+Bnr+Crn" 'Phantom Reliquary' 13 1.15 50 2 $late @('Ascendant', 'Banner', 'Crown')),
    (Build "After Moon Lord, Singularity Core, Asc.+Cov."   'Singularity Core'  15 1.35 50 3 $full @('Ascendant', 'Covenant'))
)

$ruleSets = [ordered]@{
    # As steps 1 to 5 left it: the bar in 10 s, +20% ADDED to the other summon bonuses, a 30% echo, a 10 s rest.
    "before" = @{ Durations = @(360, 420, 480); DamageBonus = @(0.20, 0.20, 0.20); Multiply = $false; EchoShare = @(0.30, 0.30, 0.30); RestTicks = @(600, 600, 600); FullArmySeconds = 10.0 }
    # Step 6, the game's now (tests\AscensionRulesSmokeTest.ps1 checks this line against the code).
    "now"    = @{ Durations = @(360, 420, 480); DamageBonus = @(0.20, 0.20, 0.30); Multiply = $true; EchoShare = @(0.20, 0.20, 0.40); RestTicks = @(900, 720, 600); FullArmySeconds = 20.0 }
}

$names = if ($Rules -eq "both") { @($ruleSets.Keys) } else { @($Rules -split ",") }
foreach ($name in $names) {
    $r = $ruleSets[$name]
    ""
    "rules: $name (Ascension $($r.Durations -join '/') ticks, $(if ($r.Multiply) { 'x' } else { '+' })$(($r.DamageBonus | % { [int]($_ * 100) }) -join '/')%, echo $(($r.EchoShare | % { [int]($_ * 100) }) -join '/')%, rest $($r.RestTicks -join '/') ticks, bar $($r.FullArmySeconds) s; the boss $(if ($Unmarked) { 'NOT marked' } else { 'marked' }))"
    "{0,-48} {1,6} {2,6} {3,6} {4,6} {5,5} {6,5} {7,6} {8,5}" -f "build", "never", "well", "gain", "uptime", "asc", "echo", "burst", "cycle"
    foreach ($b in $builds) {
        $never = Run $b "never" $r
        $well = Run $b "well" $r
        "{0,-48} {1,6:0} {2,6:0} {3,5:0}% {4,5:0}% {5,5} {6,4:0}% {7,5:0}% {8,4:0.0}s" -f $b.Name, $never.DPS, $well.DPS, (100 * ($well.DPS / $never.DPS - 1)), (100 * $well.Uptime), $well.Ascensions, (100 * $well.Echo), (100 * $well.Nova), ($well.Cycle / 60.0)
    }
}

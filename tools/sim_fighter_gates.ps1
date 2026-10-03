# tools/sim_fighter_gates.ps1 -- the Peleador in a fight, tick by tick (60 a second), to balance the
# GATES (2026-10-03; a player in #suggestions, Solar Knight: "the melee class weapons are a bit too
# OP ... I beat Skeletron Prime with the hallowed gauntlets in roughly 30 seconds", Master Mode).
# The owner chose "Simular al Peleador": if it came out of range, adjust it in 0.8.
#
# It mirrors FighterPlayer, FighterSkillPlayer and FighterGates: the COMBO every landed punch builds
# (1, Rapid Blows and Bare-Knuckle +1 point-blank, One-Two +1 every third on the same foe, the Gate
# of Breath +1 inside a gate) up to its cap (20, Unbroken Chain +10, the gear's, the tier's +3 a
# step), its damage as a melee stat (Combo Instinct and Limit Breaker, +1% each a point), Flow State
# (+0.6% attack speed a point), the keystone's FRENZY at max Combo (+15% damage, +10% speed); and
# the skill key at max Combo SACRIFICING the chain (Relentless keeps 10, the Ironchain gives a
# quarter of the rest back) to OPEN A GATE -- the next one on top while one is open, the last one
# stoked -- its power (per Combo sacrificed, 40 at most, and a step per gate; Inner Gate a quarter
# more), its time (3 s + 0.1 s a Combo; Open Stance and the Titanfist longer), the Gancho thrown
# with every sacrifice ((30 + 10 a Combo) x the gear's), the rest after the gates close. A blow
# every few seconds halves the chain (Thousand Cuts keeps it, the Ironchain three quarters). The
# fists' signatures on one foe: the Hallowed Knuckles' crits burst for 60%; the Eternal Fury's
# punches stack +3% speed to +30%.
#
# One boss, no defense, point-blank (every punch at full damage); you punch whenever the fist is
# ready and press the key whenever it does something (at the last gate, only while a sacrifice
# still adds power: holding the chain beats a stoke that only throws the Gancho). What the gates
# do to OTHER foes (the Pulse, the Gancho's launch, the burst on the boss's parts) is not counted,
# nor the Gate of Blood's healing nor the fists' poisons. Two minutes per build, with and without
# ever pressing the key -- without it the chain sits at its cap, with its damage and the Frenzy.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\sim_fighter_gates.ps1             (both)
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\sim_fighter_gates.ps1 -Rules now
#
# Columns: damage a second without the key and with it, the gain, the share of the fight with a
# gate open, the highest gate reached, the sacrifices, the Combo's cap, and the attack speed and
# melee damage the gates add at their height. The references are the siblings after their balance
# passes: the Cursed Burst (tools\sim_cursed_burst.ps1: +18% to +31% at the Wall, +30% to +40%
# after Plantera, +71% at the Moon Lord fight, +109% after it), the Elementalist's infusion
# (tools\sim_elemental_infusion.ps1: +12% to +37% early, +26% to +38% after Plantera, +53% to +74%
# at the Moon Lord fight, +88% to +125% after it) and the Archer's hunt (tools\sim_archer_hunt.ps1:
# +16% / +30% / +33% / +79% / +114%).
#
# "before": the gates as written on 2026-09-17 -- +83% to +136% at every stage, a gate open 94% to
# 99% of the fight: every sacrifice at the last gate set its clock again, the Gate of Breath
# refilled the chain in two seconds, and the rest after the gates closed was a second and a half,
# so they never closed. "now": after the balance pass -- the FIRST sacrifice sets the clock and
# every gate opened on top adds a second (a stoke adds power, never time), the gates rest ten
# seconds after they close (Ring General eight), the power per Combo and per gate is lower, the
# world's tiers and the Titanfist make it grow again (a quarter after Plantera, three quarters after
# the Moon Lord; the Titanfist a quarter), and the Hallowed Knuckles' burst no longer hits the foe
# the punch hit (it struck it twice). The builds are estimates of a typical outfit at each stage;
# change them to match what you play.
param([string]$Rules = "both", [int]$BlowEvery = 300)
$ErrorActionPreference = "Stop"

$ruleSets = [ordered]@{
    before = @{
        Rest = 90; RingRest = 60; StokeTime = $true; NewGateTicks = -1
        SpentDmg = 0.015; SpentSpd = 0.01; GateDmg = 0.10; GateSpd = 0.08
        TierPower = @(1.0, 1.0, 1.0); TitanPower = 1.0; HallowedHitsTarget = $true
    }
    now = @{
        Rest = 600; RingRest = 480; StokeTime = $false; NewGateTicks = 60
        SpentDmg = 0.01; SpentSpd = 0.005; GateDmg = 0.05; GateSpd = 0.05
        TierPower = @(1.0, 1.25, 1.75); TitanPower = 1.25; HallowedHitsTarget = $false
    }
}

# FighterPlayer / FighterSkillPlayer / FighterGates numbers the balance did not move.
$G = @{ BaseMaxCombo = 20; UnbrokenChain = 10; SpentCap = 40; BaseDuration = 180; DurationPerCombo = 6; RelentlessKeep = 10; FrenzyDamage = 0.15; FrenzySpeed = 0.10 }

function Run($b, $r, [bool]$useKey) {
    $has = @{}; foreach ($n in $b.Tree) { $has[$n] = $true }
    $maxCombo = $G.BaseMaxCombo + $(if ($has["Unbroken Chain"]) { $G.UnbrokenChain } else { 0 }) + $b.MaxBonus + 3 * $b.Steps
    $perCombo = $(if ($has["Combo Instinct"]) { 0.01 } else { 0 }) + $(if ($has["Limit Breaker"]) { 0.01 } else { 0 })
    $flow = if ($has["Flow State"]) { 0.006 } else { 0 }
    $keystone = [bool]$has["Perpetual Motion"]
    $highest = @(3, 4, 5)[$b.Steps]
    $powerMult = $(if ($has["Inner Gate"]) { 1.25 } else { 1 }) * $(if ($b.Titanfist) { $r.TitanPower } else { 1 })
    $tierMult = $r.TierPower[$b.Steps]
    $durationMult = $(if ($b.Titanfist) { 1.25 } else { 1 }) * $(if ($has["Open Stance"]) { 1.25 } else { 1 })
    $cooldown = if ($has["Ring General"]) { $r.RingRest } else { $r.Rest }
    $keep = if ($has["Thousand Cuts"]) { 1.0 } else { $b.HurtKeep }
    $gainBase = 1 + $(if ($has["Rapid Blows"]) { 1 } else { 0 }) + $(if ($has["Bare-Knuckle"]) { 1 } else { 0 })
    $crit = [Math]::Min(1.0, $b.Crit / 100.0)
    $burst = if ($r.HallowedHitsTarget) { $b.CritBurst } else { 0 }

    $combo = 0; $gate = 0; $gateLeft = 0; $spentTotal = 0; $rest = 0
    $punchTimer = 0.0; $dmg = 0.0; $open = 0; $sacrifices = 0; $topGate = 0; $streak = 0; $fury = 0
    $peakSpeed = 0.0; $peakDamage = 0.0
    $total = 60 * 120
    for ($tick = 0; $tick -lt $total; $tick++) {
        if ($rest -gt 0) { $rest-- }
        if ($gate -gt 0) {
            $open++
            if (--$gateLeft -le 0) { $gate = 0; $spentTotal = 0; $rest = $cooldown }
        }
        if ($BlowEvery -gt 0 -and $tick % $BlowEvery -eq ($BlowEvery - 1)) { $combo = [int][Math]::Floor($combo * $keep) }

        # The key at max Combo: open a gate, or the next, or stoke the last (when it still gives).
        if ($useKey -and $combo -ge $maxCombo -and ($gate -gt 0 -or $rest -eq 0) -and
            ($gate -eq 0 -or $gate -lt $highest -or $r.StokeTime -or $spentTotal -lt $G.SpentCap)) {
            $spent = $combo
            $kept = if ($has["Relentless"]) { [Math]::Min($G.RelentlessKeep, $spent) } else { 0 }
            $kept += [int][Math]::Floor(($spent - $kept) * $b.Refund)
            $combo = $kept
            $fresh = $gate -eq 0
            $climb = -not $fresh -and $gate -lt $highest
            $gate = if ($fresh) { 1 } elseif ($climb) { $gate + 1 } else { $gate }
            $spentTotal = [Math]::Min($(if ($fresh) { 0 } else { $spentTotal }) + $spent, $G.SpentCap)
            $duration = [int](($G.BaseDuration + $G.DurationPerCombo * [Math]::Min($spent, $G.SpentCap)) * $durationMult)
            if ($fresh) { $gateLeft = $duration }
            elseif ($r.NewGateTicks -lt 0) { $gateLeft = [Math]::Max($gateLeft, $duration) }
            elseif ($climb) { $gateLeft += [int]($r.NewGateTicks * $durationMult) }
            $sacrifices++; $topGate = [Math]::Max($topGate, $gate)
            $dmg += (30 + $spent * 10) * $b.RemateMult     # the Gancho, raw
        }

        $gateDamage = if ($gate -gt 0) { ($r.SpentDmg * $spentTotal + $r.GateDmg * $gate) * $powerMult * $tierMult } else { 0 }
        $gateSpeed = if ($gate -gt 0) { ($r.SpentSpd * $spentTotal + $r.GateSpd * $gate) * $powerMult * $tierMult } else { 0 }
        $atMax = $combo -ge $maxCombo
        $speed = 1 + $b.Speed + $flow * $combo + $gateSpeed + $(if ($keystone -and $atMax) { $G.FrenzySpeed } else { 0 })
        $speed *= 1 + 0.03 * $fury * $b.Fury
        if ($gate -gt 0) { $peakSpeed = [Math]::Max($peakSpeed, $gateSpeed); $peakDamage = [Math]::Max($peakDamage, $gateDamage) }

        $punchTimer -= 1
        if ($punchTimer -gt 0) { continue }
        $punchTimer += $b.UseTime / $speed

        $damage = 1 + $b.Damage + $perCombo * $combo + $gateDamage + $(if ($keystone -and $atMax) { $G.FrenzyDamage } else { 0 })
        $punch = $b.Weapon * $damage
        $dmg += $punch * (1 + $crit) + $punch * $crit * $burst
        $fury = [Math]::Min(10, $fury + 1)

        # The chain the punch builds.
        $gain = $gainBase
        if ($has["One-Two"]) { $streak++; if ($streak % 3 -eq 0) { $gain++ } }
        if ($gate -gt 0) { $gain++ }
        $combo = [Math]::Min($maxCombo, $combo + $gain)
    }

    @{ DPS = $dmg / 120.0; Open = $open / $total; Top = $topGate; Sacrifices = $sacrifices; Max = $maxCombo; PeakSpeed = $peakSpeed; PeakDamage = $peakDamage }
}

# A typical outfit at each stage. Weapon / UseTime: the fist. Speed / Damage / Crit: every other
# melee attack speed, melee damage and crit (the promotion's +12% speed, the Combo affinity, the
# gear, the milestones, the stats). MaxBonus: the gear's Combo cap (Ironknuckle +8, Brawler's Wraps
# +3, Ironchain +6, Chain Breaker +8, Unbroken Wraps +11, Titanfist +10, Iron Covenant +16).
# HurtKeep / Refund: what a blow leaves of the chain without Thousand Cuts and the share of a
# sacrifice that comes back (the Ironchain: three quarters, a quarter). Titanfist: the Gancho x1.5,
# the gates' time x1.25 (and their power, now). Steps: the tier. Tree: the Combo nodes taken.
# CritBurst: the Hallowed Knuckles' 60%. Fury: the Eternal Fury's stacking speed.
$early = @("Combo Instinct", "Adrenaline Rush", "Limit Breaker", "Flow State", "Perfect Rhythm", "Rapid Blows", "Unbroken Chain")
$mid = $early + @("Thousand Cuts", "Counterpunch", "Follow-Through", "Second Wind", "Sure Footing", "Open Stance")
$late = $mid + @("Relentless", "Rope-a-Dope", "One-Two", "Inner Gate")
$full = $late + @("Bare-Knuckle", "Ring General", "Perpetual Motion")
$builds = @(
    @{ Name = "Early HM, Mythril Brawlers, Ironknuckle"; Weapon = 42; UseTime = 13; Speed = 0.40; Damage = 0.30; Crit = 15; MaxBonus = 11; HurtKeep = 0.5; Refund = 0
       Titanfist = $false; RemateMult = 1; Steps = 0; Tree = $early; CritBurst = 0; Fury = 0 },
    @{ Name = "Post-mech, Hallowed Knuckles, Ironchain"; Weapon = 54; UseTime = 13; Speed = 0.46; Damage = 0.36; Crit = 29; MaxBonus = 14; HurtKeep = 0.75; Refund = 0.25
       Titanfist = $false; RemateMult = 1; Steps = 0; Tree = $mid; CritBurst = 0.6; Fury = 0 },
    @{ Name = "After Plantera, Nightfall, Ironchain+Wraps"; Weapon = 64; UseTime = 13; Speed = 0.52; Damage = 0.51; Crit = 25; MaxBonus = 17; HurtKeep = 0.75; Refund = 0.25
       Titanfist = $false; RemateMult = 1; Steps = 1; Tree = $late; CritBurst = 0; Fury = 0 },
    @{ Name = "Moon Lord fight, Plaguebringer, Titanfist"; Weapon = 78; UseTime = 13; Speed = 0.57; Damage = 0.72; Crit = 30; MaxBonus = 21; HurtKeep = 0.5; Refund = 0
       Titanfist = $true; RemateMult = 1.5; Steps = 1; Tree = $full; CritBurst = 0; Fury = 0 },
    @{ Name = "After Moon Lord, Eternal Fury, Titanfist+Cov"; Weapon = 116; UseTime = 12; Speed = 0.60; Damage = 0.91; Crit = 30; MaxBonus = 26; HurtKeep = 0.5; Refund = 0
       Titanfist = $true; RemateMult = 1.5; Steps = 2; Tree = $full; CritBurst = 0; Fury = 1 }
)

foreach ($name in $ruleSets.Keys) {
    if ($Rules -ne "both" -and $Rules -ne $name) { continue }
    $r = $ruleSets[$name]
    ""
    "rules: $name (a blow every $($BlowEvery / 60.0) s)"
    "{0,-46} {1,8} {2,8} {3,6} {4,6} {5,4} {6,5} {7,4} {8,7} {9,7}" -f "build", "DPS no Q", "DPS Q", "gain", "open", "gate", "sacr", "cap", "+speed", "+damage"
    foreach ($b in $builds) {
        $without = Run $b $r $false
        $with = Run $b $r $true
        "{0,-46} {1,8:0} {2,8:0} {3,5:0}% {4,5:0}% {5,4} {6,5} {7,4} {8,6:0}% {9,6:0}%" -f $b.Name, $without.DPS, $with.DPS, (100 * ($with.DPS / $without.DPS - 1)), (100 * $with.Open), $with.Top, $with.Sacrifices, $with.Max, (100 * $with.PeakSpeed), (100 * $with.PeakDamage)
    }
}

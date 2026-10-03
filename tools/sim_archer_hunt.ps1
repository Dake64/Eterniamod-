# tools/sim_archer_hunt.ps1 -- the Archer in a fight, tick by tick (60 a second), to balance the
# HUNT (2026-10-02, the Archer pass; the plan the owner took ended "al final la simulación del
# balance, como hice con el Elementalista").
#
# It mirrors ArcherPlayer, ArcherGlobalProjectile and ArcherHunt: CONCENTRATION filled by every
# arrow that strikes the prey (5, Tracker 8; times the gear's and the tier's share; the Stalker's
# and the Steady Nerve's prey share; never inside the eye), a blow every few seconds rattling it;
# the bar's own bonus (31+: +5%, 61+: +10% and +5% crit; Full Draw doubles it); the skill key at a
# full bar (the HAWK'S EYE: five seconds, the tiers', the gear's and Long Watch's on top; the key
# rests ten after it, Unblinking less, the gear less); every arrow inside it a PERFECT SHOT (35%
# harder, Storm of Arrows more, the gear's, the tiers' and Sky Sovereign's on top; more crit),
# every eighth a LEGENDARY with the keystone (80%, +50% crit); Flurry's 15% faster bow; Sunhawk's
# Concentration left as it closes. The prey's share on every arrow (10%, Hunter's Mark 20%, the
# Stalker's and the covenant's on top) and the sniper's distance (30 tiles: +20%, Marksman +30%).
# The bows' Perfect-Shot signatures on one foe: the Celestial Horizon's rain (five stars at 40%)
# and the Eternal Horizon's Constellation Arrow (every third, half again as hard at 30 tiles).
#
# One boss, no defense, never at full health (no Volley); you shoot whenever the bow is ready, so
# patience never fills (a drawn bow is not holding fire) and nothing else dies (no Hunter
# Instinct, no Tireless Pursuit, no LEGEND OF THE HUNT's longer eye). Two minutes per build, with
# and without ever pressing the key -- without it the bar sits full, and its bonus with it.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\sim_archer_hunt.ps1             (both)
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\sim_archer_hunt.ps1 -Rules now
#
# Columns: damage a second without the key and with it, the gain, the share of the fight inside the
# Hawk's Eye, the eyes opened, the seconds an empty bar takes to fill by hunting, the eye's and the
# rest's lengths. The references are the Cursed Mage's Burst (tools\sim_cursed_burst.ps1: +18% to
# +31% at the Wall, +30% to +40% after Plantera, +71% at the Moon Lord fight, +109% after it) and
# the Elementalist's infusion (tools\sim_elemental_infusion.ps1: +12% to +37% early, +26% to +38%
# after Plantera, +53% to +74% at the Moon Lord fight, +88% to +125% after it).
#
# "before": the hunt as first written (2026-10-02) -- +146% at the Moon Lord fight and +170% after
# it, twice its siblings': with every arrow of the eye a Perfect Shot, the gear, the tree and the
# tiers stacked on one multiplier, and Flurry sped the bow inside the eye on top of it all.
# "now": after the balance pass -- Storm of Arrows 45% (not 55%), the Perfect Shot's crit 20 (not
# 25), Sky Sovereign 10% (not 15%), Unblinking's rest 8 s (not 7), Flurry after the eye (not in
# it), the Sunhawk 1 s and 15% (not 1.5 s and 20%), the Celestial Horizon's rain every eighth
# Perfect Shot (not every fourth). The builds are estimates of a typical outfit at each stage;
# change them to match what you play.
param([string]$Rules = "both", [double]$Tiles = 30, [int]$BlowEvery = 300)
$ErrorActionPreference = "Stop"

# ArcherHunt's numbers that the balance did not move (tests\ArcherConcentrationSourceSmokeTest.ps1 pins them).
$H = @{
    PreyFocus = 5; TrackerPreyFocus = 8; HurtLoss = 30; MaxFocus = 100
    MidBar = 31; HighBar = 61; MidBonus = 0.05; HighBonus = 0.10; HighCrit = 5; FullDrawMult = 2
    EyeTicks = 300; EyeRest = 600; MinEyeRest = 60; LongWatchTicks = 60
    PerfectDamage = 1.35; LegendaryEvery = 8; LegendaryDamage = 1.80; LegendaryCrit = 50; FlurrySpeed = 1.15
    PreyBonus = 0.10; HuntersMarkPreyBonus = 0.10; DistanceStart = 10; DistanceFull = 50; DistanceBonus = 0.40; MarksmanDistance = 1.5
}

function Run($b, [bool]$useKey, $r) {
    $t = $b.Tree
    $steps = $b.Steps
    $sunhawk = $b.Sunhawk
    $regenMult = $b.Regen + 0.20 * $steps
    $lossMult = $b.Loss * (1 - 0.15 * $steps) * $(if ($t -contains "Steady Hands") { 0.5 } else { 1 })
    $perfectAcc = $b.Perfect + $(if ($sunhawk) { $r.SunPerfect } else { 0 }) + 0.10 * $steps + $(if ($t -contains "Sky Sovereign") { $r.Sky } else { 0 })
    $eyeTicks = $H.EyeTicks + $b.EyeBonus + $(if ($sunhawk) { $r.SunEye } else { 0 }) + 60 * $steps + $(if ($t -contains "Long Watch") { $H.LongWatchTicks } else { 0 })
    $restTicks = [Math]::Max($H.MinEyeRest, $(if ($t -contains "Unblinking") { $r.Unblink } else { $H.EyeRest }) - $b.RestCut)
    $fullDraw = if ($t -contains "Full Draw") { $H.FullDrawMult } else { 1 }
    $perfectMult = $(if ($t -contains "Storm of Arrows") { $r.Storm } else { $H.PerfectDamage })
    $preyShare = $H.PreyBonus + $b.PreyBonus + $(if ($t -contains "Hunter's Mark") { $H.HuntersMarkPreyBonus } else { 0 })
    $fill = $(if ($t -contains "Tracker") { $H.TrackerPreyFocus } else { $H.PreyFocus }) * $regenMult * (1 + $b.PreyFocus)
    $distT = [Math]::Min(1.0, [Math]::Max(0.0, ($Tiles - $H.DistanceStart) / ($H.DistanceFull - $H.DistanceStart)))
    $dist = 1 + $distT * $H.DistanceBonus * $(if ($t -contains "Marksman") { $H.MarksmanDistance } else { 1 })
    $keystone = $t -contains "Legend of the Hunt"
    $flurry = $t -contains "Flurry"
    $rainEvery = if ($b.Rain -gt 0 -and $b.RainEvery -eq 0) { $r.RainEvery } else { $b.RainEvery }

    $focus = if ($useKey) { 0.0 } else { 100.0 }
    $eye = 0; $rest = 0; $perfects = 0; $signature = 0
    $shotTimer = 0.0; $dmg = 0.0; $under = 0; $uses = 0
    $total = 60 * 120
    for ($tick = 0; $tick -lt $total; $tick++) {
        if ($rest -gt 0) { $rest-- }
        if ($eye -gt 0) {
            $under++; $eye--
            if ($eye -eq 0) { $focus = [Math]::Min(100.0, $focus + $b.Keep) }
        }
        if ($useKey -and $eye -eq 0 -and $rest -eq 0 -and $focus -ge $H.MaxFocus) {
            $eye = $eyeTicks; $rest = $eyeTicks + $restTicks; $focus = 0.0; $perfects = 0; $uses++
        }
        if ($BlowEvery -gt 0 -and $tick % $BlowEvery -eq ($BlowEvery - 1)) {
            $focus = [Math]::Max(0.0, $focus - $H.HurtLoss * $lossMult)
        }

        $fast = if ($r.FlurryInEye) { $eye -gt 0 } else { $eye -eq 0 -and $rest -gt 0 }
        $shotTimer -= $(if ($fast -and $flurry) { $H.FlurrySpeed } else { 1 })
        if ($shotTimer -gt 0) { continue }
        $shotTimer += $b.UseTime

        $perfect = $eye -gt 0
        $legendary = $false
        if ($perfect) { $perfects++; $legendary = $keystone -and ($perfects % $H.LegendaryEvery -eq 0) }

        $bar = if ($focus -ge $H.HighBar) { $H.HighBonus * $fullDraw } elseif ($focus -ge $H.MidBar) { $H.MidBonus * $fullDraw } else { 0 }
        $crit = $b.Crit + $(if ($focus -ge $H.HighBar) { $H.HighCrit * $fullDraw } else { 0 })
        $mult = 1 + $b.Ranged + $bar
        if ($legendary) { $mult *= $H.LegendaryDamage + $perfectAcc; $crit += $H.LegendaryCrit }
        elseif ($perfect) { $mult *= $perfectMult + $perfectAcc; $crit += $r.PerfectCrit }
        $critMult = 1 + [Math]::Min(100, $crit) / 100.0

        $arrow = ($b.Damage + $b.Arrow) * $mult
        $dmg += $arrow * (1 + $preyShare) * $dist * $critMult
        if ($perfect -and $b.Rain -gt 0 -and (++$signature % $rainEvery -eq 0)) { $dmg += $arrow * $b.Rain * $critMult }

        if ($eye -eq 0) { $focus = [Math]::Min(100.0, $focus + $fill) }
    }

    @{ DPS = $dmg / 120.0; Under = $under / $total; Uses = $uses; Fill = 100.0 / ($fill * 60.0 / $b.UseTime); Eye = $eyeTicks / 60.0; Rest = $restTicks / 60.0 }
}

# A typical outfit at each stage. Ranged: every additive ranged damage bonus (promotion, affinity,
# tree, gear, emblems); Crit: the ranged crit chance before the hunt's own. Regen / Loss: the gear's
# Concentration multipliers (the Hunter's Lens x1.25 in every family piece, the Hawkeye Garb x1.40,
# the covenant x1.625; the Steady Nerve and the family x0.35); PreyFocus / PreyBonus: the Stalker's
# (+50% / +10%), the Nerve's and the family's (+25%), the covenant's (+10%); Perfect / EyeBonus /
# RestCut / Keep: the Falcon Eye and the family (+15%, +60 ticks), the covenant (+30%), the Hawkeye
# Garb (-120), the scope (-60), the Sunhawk (the rules' share; keeps 30). Steps: the tier (0 before
# Plantera, 1 to the Moon Lord, 2 after). Tree: the Bow nodes taken. Rain / RainEvery: what a
# signature adds on the Perfect Shot that calls it (0 = the rules' rain).
$early = @("Bow Precision", "Eagle Eye", "Hunter Instinct", "Piercing Shot", "Storm of Arrows", "Marksman")
$mid = $early + @("True Flight", "Volley", "Hunter's Mark", "Tracker")
$late = $mid + @("Steady Hands", "Keen Talons", "Long Watch", "Tireless Pursuit", "Exposed Prey", "Full Draw")
$full = $late + @("Flurry", "Unblinking", "Sky Sovereign", "Legend of the Hunt")
$builds = @(
    @{ Name = "Early HM, Mythril Precision, Stalker+Lens"; Damage = 25; UseTime = 16; Arrow = 16; Ranged = 0.5; Crit = 25; Steps = 0; Tree = $early; Sunhawk = $false
       Regen = 1.25; Loss = 1; PreyFocus = 0.5; PreyBonus = 0.10; Perfect = 0; EyeBonus = 0; RestCut = 0; Keep = 0; Rain = 0; RainEvery = 1 },
    @{ Name = "Post-mech, Chlorophyte, Hawkeye+Falcon+Nerve"; Damage = 58; UseTime = 13; Arrow = 16; Ranged = 0.7; Crit = 35; Steps = 0; Tree = $mid; Sunhawk = $false
       Regen = (1.25 * 1.25 * 1.40); Loss = 0.35; PreyFocus = 0.25; PreyBonus = 0; Perfect = 0.15; EyeBonus = 60; RestCut = 120; Keep = 0; Rain = 0; RainEvery = 1 },
    @{ Name = "After Plantera, Temple, Hawkeye+Scope"; Damage = 174; UseTime = 15; Arrow = 16; Ranged = 0.9; Crit = 45; Steps = 1; Tree = $late; Sunhawk = $false
       Regen = (1.25 * 1.40); Loss = 0.35; PreyFocus = 0.25; PreyBonus = 0; Perfect = 0.15; EyeBonus = 60; RestCut = 180; Keep = 0; Rain = 0; RainEvery = 1 },
    @{ Name = "Moon Lord fight, Celestial, Sunhawk+Scope"; Damage = 144; UseTime = 14; Arrow = 16; Ranged = 1.1; Crit = 55; Steps = 1; Tree = $full; Sunhawk = $true
       Regen = 1.25; Loss = 0.35; PreyFocus = 0.25; PreyBonus = 0; Perfect = 0.15; EyeBonus = 60; RestCut = 60; Keep = 30; Rain = 2.0; RainEvery = 0 },
    @{ Name = "After Moon Lord, Eternal, Sunhawk+Covenant"; Damage = 147; UseTime = 14; Arrow = 15; Ranged = 1.3; Crit = 60; Steps = 2; Tree = $full; Sunhawk = $true
       Regen = 1.625; Loss = 0.35; PreyFocus = 0.25; PreyBonus = 0.10; Perfect = 0.30; EyeBonus = 60; RestCut = 60; Keep = 30; Rain = 1.5; RainEvery = 3 }
)

$ruleSets = [ordered]@{
    "before" = @{ Storm = 1.55; PerfectCrit = 25; Sky = 0.15; Unblink = 420; FlurryInEye = $true; SunPerfect = 0.20; SunEye = 90; RainEvery = 4 }
    "now"    = @{ Storm = 1.45; PerfectCrit = 20; Sky = 0.10; Unblink = 480; FlurryInEye = $false; SunPerfect = 0.15; SunEye = 60; RainEvery = 8 }
}

$names = if ($Rules -eq "both") { @($ruleSets.Keys) } else { @($Rules) }
foreach ($name in $names) {
    $r = $ruleSets[$name]
    ""
    "rules: $name (distance $Tiles tiles, a blow every $($BlowEvery / 60.0) s)"
    "{0,-46} {1,8} {2,8} {3,6} {4,6} {5,5} {6,6} {7,5} {8,5}" -f "build", "DPS no Q", "DPS Q", "gain", "eye", "uses", "fill s", "eye s", "rest"
    foreach ($b in $builds) {
        $without = Run $b $false $r
        $with = Run $b $true $r
        "{0,-46} {1,8:0} {2,8:0} {3,5:0}% {4,5:0}% {5,5} {6,6:0.0} {7,5:0.0} {8,5:0.0}" -f $b.Name, $without.DPS, $with.DPS, (100 * ($with.DPS / $without.DPS - 1)), (100 * $with.Under), $with.Uses, $with.Fill, $with.Eye, $with.Rest
    }
}

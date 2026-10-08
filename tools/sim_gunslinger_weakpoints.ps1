# tools/sim_gunslinger_weakpoints.ps1 -- the Gunslinger against a boss, tick by tick (60 a second), to
# balance the WEAK POINTS (2026-10-07, the Gunslinger pass; the owner: "haz todo lo necesario para
# tener la subclase lista").
#
# It mirrors GunslingerPlayer, WeakPointGlobalNPC and WeakPointRules on one boss with three points:
# a CORE (Shatter: hits ignore part of its defense), a HEAD (Expose, from Plantera: it takes more
# damage) and an ATTACK PART that shoots every 1.5 s (Interrupt; from the Moon Lord its point opens
# as a WINDOW when it shoots, and a hit as the ring touches it is a COUNTERSHOT: a burst of five
# bullets -- High Noon half again -- and BROKEN, half the boss's defense gone three seconds). A point
# that acted SCARS (six seconds, the gear's and the tiers' cut); a boss caps the verbs (Shatter,
# Expose) and rests 20 s between interrupts. The player lands an open point about LandDelay ticks
# after it opens (a 60% hit rate on a point two tiles across, at range); DEAD EYE's called shot lands
# at once, on the core if it is whole, else the head -- and it is the one bullet the class aims with
# its key. NO BLIND SPOT readies Dead Eye after an interrupt or a countershot.
#
# Damage: (the gun + the bullet) x (1 + ranged), the boss's defense halved (normal mode) after the
# Shatter's and BROKEN's share and the flat armour penetration, times the Expose, times the crit
# expectation. The gain is the weak points against the same build that never hits one.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\sim_gunslinger_weakpoints.ps1          (both)
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\sim_gunslinger_weakpoints.ps1 -Rules now
#
# The references are the siblings' (tools\sim_archer_hunt.ps1: +16/+30/+33/+79/+114%; the Cursed
# Mage's Burst and the Elementalist's infusion: +12% to +37% early, +26% to +40% after Plantera,
# +53% to +79% at the Moon Lord fight, +88% to +125% after it).
#
# "before": the weak points as first written (2026-10-07) -- +4%, +2%, +9%, +10% and +18%. Their
# verbs are control (a boss's Shatter ignores a quarter of its defense, its Expose is +8%), and the
# owner's design forbids "Weak Point = +50% damage": the points alone cannot carry a subclass.
# "now": after the balance pass -- THE DEAD EYE SHOT: the called bullet hits five times as hard (six
# after the Moon Lord), Dead Eye's rest never under four seconds, used the moment the key is ready;
# the Marshal +50% on it (not +30%), the covenant +20%; and, since every second off the key is
# damage now, fewer cuts -- the Rig's gone (its scars 35% shorter instead), the Regulator one second
# (not two), the Holster and the covenant two (not three). +11%, +16%, +44%, +50% and +94% with a
# rifle; a hose gains less from one decisive bullet (+33% after the Moon Lord): the precise guns are
# the class's. The boss's caps did not move. The builds are estimates of a typical outfit at each
# stage; change them to match what you play.
param([string]$Rules = "both", [int]$LandDelay = 45, [int]$BossFireEvery = 90)
$ErrorActionPreference = "Stop"

# WeakPointRules' numbers the balance did not move (tests\WeakPointRulesSmokeTest.ps1 and the
# Gunslinger test pin them).
$W = @{
    ScarTicks = 360; MinScar = 120; ShatterTicks = 360; BossShatterTicks = 300; ExposeTicks = 240
    WindowTicks = 50; ContraTicks = 12; HammerBackContra = 20; BossRest = 1200
    ContraShare = 5; HighNoonShare = 1.5; BrokenTicks = 180; HighNoonBroken = 60; BrokenShare = 0.5
    DeadEyeRest = @(600, 480, 360); QuickTriggerCut = 60
}

function Run($b, [bool]$points, $r) {
    $t = $b.Tree
    $steps = $b.Steps
    $tier = $steps + 1
    $effMult = $b.Effect + $(if ($t -contains "Steady Aim") { 0.15 } else { 0 })
    $bonus = 60 * $steps
    $scarMult = $b.Scar * (1 - 0.15 * $steps) * $(if ($t -contains "Second Wound") { 0.75 } else { 1 })
    $scar = [Math]::Max($W.MinScar, [int]($W.ScarTicks * $scarMult))
    $restCut = $b.RestCut + $(if ($t -contains "Quick Trigger") { $W.QuickTriggerCut } else { 0 })
    $rest = [Math]::Max($r.MinRest, $r.Rests[$steps] - $restCut)
    $shatterTicks = [Math]::Min($W.BossShatterTicks, [int]($W.ShatterTicks * $effMult * $b.Family) + $bonus)
    $exposeTicks = [int]($W.ExposeTicks * $effMult * $b.Family) + $bonus
    $calledShatter = [Math]::Min($W.BossShatterTicks, [int]($W.ShatterTicks * $effMult * [Math]::Max(1.0, $b.Family) * $(if ($t -contains "Dead Man's Hand") { 2 } else { 1 }) * $b.CalledMult) + $bonus)
    $calledExpose = [int]($W.ExposeTicks * $effMult * [Math]::Max(1.0, $b.Family) * $(if ($t -contains "Dead Man's Hand") { 2 } else { 1 }) * $b.CalledMult) + $bonus
    $contraTicks = if ($t -contains "Hammer Back") { $W.HammerBackContra } else { $W.ContraTicks }
    $highNoon = $t -contains "High Noon"
    $keystone = $t -contains "No Blind Spot"
    $raw = ($b.Damage + $b.Bullet) * (1 + $b.Ranged)
    $critMult = 1 + [Math]::Min(100.0, $b.Crit) / 100.0

    $shatter = 0; $expose = 0; $broken = 0
    $scarCore = 0; $scarHead = 0
    $openCore = 0; $openHead = 0          # ticks a point has been open, waiting to be landed
    $window = 0; $bossRest = 0; $deadEye = 0; $openWindow = 0
    $shotTimer = 0.0; $dmg = 0.0; $calls = 0; $contras = 0; $shatterUp = 0; $exposeUp = 0; $pending = 0.0
    $total = 60 * 120

    for ($tick = 0; $tick -lt $total; $tick++) {
        if ($shatter -gt 0) { $shatter--; $shatterUp++ }
        if ($expose -gt 0) { $expose--; $exposeUp++ }
        if ($broken -gt 0) { $broken-- }
        if ($scarCore -gt 0) { $scarCore-- }
        if ($scarHead -gt 0) { $scarHead-- }
        if ($bossRest -gt 0) { $bossRest-- }
        if ($deadEye -gt 0) { $deadEye-- }
        if ($window -gt 0) { $window-- }

        # The attack part shoots: its window opens (Weak Point III), if closed.
        if ($tier -ge 3 -and $tick % $BossFireEvery -eq 0 -and $window -eq 0) { $window = $W.WindowTicks }

        if ($points) {
            # DEAD EYE: the called shot -- "before", only to mend a point that is down; "now", the moment
            # the key is ready, on any open point (the core first) -- and its bullet is the next one.
            if ($deadEye -eq 0) {
                $target = if ($r.OnCooldown) {
                    if ($scarCore -eq 0) { "core" } elseif ($tier -ge 2 -and $scarHead -eq 0) { "head" } else { "" }
                } else {
                    if ($scarCore -eq 0 -and $shatter -lt 60) { "core" } elseif ($tier -ge 2 -and $scarHead -eq 0 -and $expose -lt 60) { "head" } else { "" }
                }
                if ($target -ne "") {
                    $deadEye = $rest; $calls++
                    $pending += [Math]::Max(0.0, $r.Called[$steps] * (1 + $b.CalledDamage) - 1)
                    if ($target -eq "core") { $shatter = $calledShatter; $scarCore = $scar } else { $expose = $calledExpose; $scarHead = $scar }
                }
            }

            # The open points the player lands with its bullets, LandDelay ticks after they open.
            if ($scarCore -eq 0) { $openCore++ } else { $openCore = 0 }
            if ($openCore -ge $LandDelay) { $shatter = [Math]::Max($shatter, $shatterTicks); $scarCore = $scar; $openCore = 0 }
            if ($tier -ge 2) {
                if ($scarHead -eq 0) { $openHead++ } else { $openHead = 0 }
                if ($openHead -ge $LandDelay) { $expose = [Math]::Max($expose, $exposeTicks); $scarHead = $scar; $openHead = 0 }
            }

            # The window: aimed at the ring's end; 60% of them land in it as a COUNTERSHOT.
            if ($tier -ge 3 -and $window -gt 0 -and $bossRest -eq 0 -and $window -eq $contraTicks) {
                $openWindow++
                $bossRest = $W.BossRest
                if ($openWindow % 5 -lt 3) {
                    $contras++
                    $share = $W.ContraShare * $(if ($highNoon) { $W.HighNoonShare } else { 1 })
                    $burst = $raw * $share
                    $dmg += [Math]::Max(1.0, $burst - [Math]::Max(0.0, $b.Defense * (1 - $(if ($shatter -gt 0) { $r.BossShatter } else { 0 })) - $b.Pen) * 0.5) * (1 + $(if ($expose -gt 0) { $r.BossExpose } else { 0 })) * $critMult
                    $broken = $W.BrokenTicks + $(if ($highNoon) { $W.HighNoonBroken } else { 0 })
                }
                if ($keystone) { $deadEye = 0 }
            }
        }

        $shotTimer -= 1
        if ($shotTimer -gt 0) { continue }
        $shotTimer += $b.UseTime

        $share = $(if ($shatter -gt 0) { $r.BossShatter } else { 0 }) + $(if ($broken -gt 0) { $W.BrokenShare } else { 0 })
        $defense = [Math]::Max(0.0, $b.Defense * (1 - [Math]::Min(1.0, $share)) - $b.Pen)
        $hit = [Math]::Max(1.0, $raw - $defense * 0.5) * (1 + $(if ($expose -gt 0) { $r.BossExpose } else { 0 })) * $critMult
        $dmg += $hit * $b.Bullets
        if ($pending -gt 0) { $dmg += $hit * $pending; $pending = 0.0 }
    }

    @{ DPS = $dmg / 120.0; Shatter = $shatterUp / $total; Expose = $exposeUp / $total; Calls = $calls; Contras = $contras; Rest = $rest / 60.0 }
}

# A typical outfit at each stage (the guns are tests\GunDpsSourceSmokeTest.ps1's; bullets: cursed 12,
# nano 15, luminite 20). Ranged: every additive ranged damage bonus; Crit: the ranged crit chance; Pen:
# flat armour penetration (Armor Piercing, Second Wound, Jammed); Defense: the boss's. Effect / Scar /
# RestCut: the gear's verbs, scars and Dead Eye's rest (the Duelist +0.20, the Regulator +0.15 and -60,
# the Rig x0.65, the Hot Streak x0.80, the holster -60 (and the Regulator's -60), the covenant
# +0.25 / x0.80 / -120). (The Regulator gives -60 since the balance pass.)
# Family: the gun's share of a verb (pistol 1, rifle 1.5, hose 0.5). CalledMult / CalledDamage: the
# Marshal's (+0.5 / +0.50) and the covenant's (+0.20). Steps: the tier (0 before Plantera, 1 to the
# Moon Lord, 2 after). Tree: the Gun nodes taken.
$early = @("Quick Trigger", "Rapid Chamber", "Deadshot", "Hair Trigger", "Bullet Storm", "Full Auto")
$mid = $early + @("Armor Piercing", "Executioner", "Hamstring", "Trick Shot")
$late = $mid + @("Steady Aim", "Second Wound", "Powder Keg", "Marked for Death", "Jammed", "Dead Man's Hand")
$full = $late + @("Ricochet", "Hammer Back", "High Noon", "No Blind Spot")
$builds = @(
    @{ Name = "Early HM, Mythril Ripper (pistol), Duelist"; Damage = 40; UseTime = 12; Bullets = 1; Bullet = 12; Ranged = 0.5; Crit = 25; Pen = 0; Defense = 25; Steps = 0; Tree = $early
       Family = 1; Effect = 1.20; Scar = 1; RestCut = 0; CalledMult = 1; CalledDamage = 0 },
    @{ Name = "Post-mech, Chlorophyte Autogun (rifle), Rig"; Damage = 86; UseTime = 20; Bullets = 1; Bullet = 12; Ranged = 0.7; Crit = 35; Pen = 5; Defense = 30; Steps = 0; Tree = $mid
       Family = 1.5; Effect = 1.15; Scar = (0.65 * 0.80); RestCut = 60; CalledMult = 1; CalledDamage = 0 },
    @{ Name = "After Plantera, Spectral Shredder (rifle), Rig"; Damage = 145; UseTime = 24; Bullets = 1; Bullet = 15; Ranged = 0.9; Crit = 45; Pen = 15; Defense = 26; Steps = 1; Tree = $late
       Family = 1.5; Effect = 1.15; Scar = (0.65 * 0.80); RestCut = 120; CalledMult = 1; CalledDamage = 0 },
    @{ Name = "Moon Lord fight, Vortex Ripper (rifle), Marshal"; Damage = 180; UseTime = 18; Bullets = 1; Bullet = 15; Ranged = 1.1; Crit = 55; Pen = 15; Defense = 50; Steps = 1; Tree = $full
       Family = 1.5; Effect = 1.15; Scar = 0.80; RestCut = 120; CalledMult = 1.5; CalledDamage = 0.50 },
    @{ Name = "After Moon Lord, Vortex Ripper (rifle), Marshal+Cov."; Damage = 180; UseTime = 18; Bullets = 1; Bullet = 20; Ranged = 1.3; Crit = 60; Pen = 15; Defense = 50; Steps = 2; Tree = $full
       Family = 1.5; Effect = 1.25; Scar = 0.80; RestCut = 120; CalledMult = 1.5; CalledDamage = 0.70 },
    @{ Name = "After Moon Lord, Singularity (hose), Marshal+Cov."; Damage = 50; UseTime = 4; Bullets = 1; Bullet = 20; Ranged = 1.3; Crit = 60; Pen = 15; Defense = 50; Steps = 2; Tree = $full
       Family = 0.5; Effect = 1.25; Scar = 0.80; RestCut = 120; CalledMult = 1.5; CalledDamage = 0.70 }
)

$ruleSets = [ordered]@{
    # As first written: the boss's caps (Shatter 25%, Expose +8%) and a called shot that only did its verb.
    "before" = @{ BossShatter = 0.25; BossExpose = 0.08; Called = @(1, 1, 1); Rests = @(600, 480, 360); MinRest = 120; OnCooldown = $false }
    "now"    = @{ BossShatter = 0.25; BossExpose = 0.08; Called = @(5, 5, 6); Rests = @(600, 480, 360); MinRest = 240; OnCooldown = $true }
}

$names = if ($Rules -eq "both") { @($ruleSets.Keys) } else { @($Rules) }
foreach ($name in $names) {
    $r = $ruleSets[$name]
    ""
    "rules: $name (a point landed $LandDelay ticks after it opens; the boss shoots every $($BossFireEvery / 60.0) s)"
    "{0,-52} {1,7} {2,7} {3,6} {4,8} {5,7} {6,5} {7,7} {8,5}" -f "build", "DPS", "DPS wp", "gain", "shatter", "expose", "calls", "counter", "rest"
    foreach ($b in $builds) {
        $without = Run $b $false $r
        $with = Run $b $true $r
        "{0,-52} {1,7:0} {2,7:0} {3,5:0}% {4,7:0}% {5,6:0}% {6,5} {7,7} {8,5:0.0}" -f $b.Name, $without.DPS, $with.DPS, (100 * ($with.DPS / $without.DPS - 1)), (100 * $with.Shatter), (100 * $with.Expose), $with.Calls, $with.Contras, $with.Rest
    }
}

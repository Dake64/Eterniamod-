# tools/sim_cursed_burst.ps1 -- the Cursed Mage in a fight, tick by tick (60 a second), to balance the
# Cursed Burst (2026-10-01, the owner: "hazlo equilibrado en cuestion jugabilidad y checalo").
#
# It mirrors CursedMagePlayer and CursedCorruption: what you wear and the climb back after a Burst,
# the Energy regen by Corruption band, the per-point magic damage and cast speed, the Collapse drain,
# the Burst's power, price and rest, the weapon's own Corruption scaling. A boss with no defense; you
# cast whenever the weapon is ready and you have the Energy; the Burst goes off every time the key is
# ready and the load is (nearly) full; a 150 healing potion a minute and 2 life a second of regen while
# nothing drains you. Two minutes per build, with and without ever pressing the key.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\sim_cursed_burst.ps1           (both)
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\sim_cursed_burst.ps1 -Rules now
#
# Columns: damage a second without the key and with it, the gain, the share of the fight under the
# power, the life a second the Burst and the Collapse take, the share of ticks the weapon was ready
# and the Energy was not, the Bursts used, and the lowest life reached (negative = dead).
# The builds are estimates of a typical outfit at each stage; change them to match what you play.
param([string]$Rules = "both")
$ErrorActionPreference = "Stop"

function Band($c) { if ($c -ge 151) { 12 } elseif ($c -ge 101) { 8 } elseif ($c -ge 76) { 6 } elseif ($c -ge 51) { 4 } elseif ($c -ge 26) { 2 } elseif ($c -ge 1) { 1 } else { 0 } }

function Run($b, [bool]$useBurst, $r) {
    $spent = [double]$b.W; $energy = [double]$b.Emax; $life = [double]$b.Lmax
    $cooldown = 0; $powerTicks = 0; $power = 0.0; $points = 0; $castTimer = 0.0
    $dmg = 0.0; $burstDrain = 0.0; $collapseDrain = 0.0; $starved = 0; $under = 0; $uses = 0; $minLife = $life
    $totalTicks = 60 * 120
    for ($tick = 0; $tick -lt $totalTicks; $tick++) {
        $c = [Math]::Max(0, $b.W - [int][Math]::Ceiling($spent))
        $over = $c -ge $b.Line
        $empowered = $powerTicks -gt 0
        if ($spent -gt 0) { $spent = [Math]::Max(0.0, $spent - $b.W * $b.Regrow / 600.0) }
        if ($tick % 60 -eq 0) {
            $basis = $c
            if ($empowered -and $r.EnergyWhileUnleashed) { $basis = [Math]::Max($c, $points) }
            if ($basis -gt 0) { $energy = [Math]::Min($b.Emax, $energy + (Band $basis) + $b.RegenBonus) }
        }
        if ($powerTicks -gt 0) { $powerTicks--; if ($powerTicks -eq 0) { $power = 0.0 } }
        if ($cooldown -gt 0) { $cooldown-- }
        if ($useBurst -and $powerTicks -eq 0 -and $cooldown -eq 0 -and $c -ge 25 -and $c -ge [Math]::Floor($b.W * 0.95)) {
            $bonus = $(if ($r.LateBonuses) { $b.BonusNow } else { $b.BonusBefore }) + $(if ($over -and $b.Pact) { $r.PactPower } else { 0 })
            $power = $c * 0.005 * $b.Tier * (1 + $bonus)
            $powerTicks = [int](480 * $b.DurationMult)
            $points = $c; $uses++
            $cooldown = $powerTicks + [Math]::Max(60, $b.Rest)
            $spent = $b.W - $(if ($b.Residual) { [int]($c / 4) } else { 0 })
            $energy = [Math]::Min($b.Emax, $energy + $b.Refund)
            $c = [Math]::Max(0, $b.W - [int][Math]::Ceiling($spent)); $over = $c -ge $b.Line; $empowered = $true
        }
        if ($empowered -and $life -gt 1) {
            $perSecond = [Math]::Floor($points / $r.PointsPerLife)
            if ($r.ProfaneHalves -and $b.ProfaneWard) { $perSecond = [Math]::Floor($perSecond / 2) }
            $drop = $perSecond / 60.0; $life = [Math]::Max(1.0, $life - $drop); $burstDrain += $drop; $under++
        }
        $collapsing = $over -and -not $empowered -and ((-not $r.CollapseOnlyWhenReady) -or $cooldown -eq 0)
        if ($collapsing) { $life -= 24 / 60.0; $collapseDrain += 24 / 60.0 }
        if ($tick % 3600 -eq 1800 -and $life -lt $b.Lmax - 150) { $life += 150 }
        if (-not $empowered -and -not $collapsing) { $life = [Math]::Min($b.Lmax, $life + 2 / 60.0) }
        if ($life -lt $minLife) { $minLife = $life }
        $castTimer -= 1
        if ($castTimer -le 0) {
            if ($energy -ge $b.Cost) {
                $energy -= $b.Cost
                $castTimer += $b.UseTime / (1 + $c * $b.CastPerPoint)
                $passive = $c * $b.DamagePerPoint + $(if ($c -ge 100 -and $b.BlackSacrament) { 0.10 } else { 0 }) + $(if ($collapsing -and $b.Pact) { 0.30 } else { 0 })
                $dmg += $b.Damage * $b.Hits * (& $b.Scale $c) * (1 + $b.Magic + $passive + $power)
            } else { $starved++; $castTimer = 0 }
        }
    }
    @{ DPS = $dmg / 120.0; BurstHPs = $burstDrain / 120.0; CollapseHPs = $collapseDrain / 120.0; Under = $under / $totalTicks; Starved = $starved / $totalTicks; Uses = $uses; MinLife = $minLife }
}

$staff = { param($c) if ($c -gt 50) { 1.3 } else { 1.0 } }
$book = { param($c) if ($c -gt 150) { 1.5 } else { 1.0 } }
$necro = { param($c) 1 + 0.004 * $c }
$builds = @(
    @{ Name = "Wall, 90 worn (Cursed Staff, Hexbinder)"; W = 90; Regrow = 1.2; Line = 175; Pact = $false; BlackSacrament = $false; DamagePerPoint = 0.00375; CastPerPoint = 0.001
       Magic = 0.6; Damage = 57; UseTime = 22; Cost = 8; Hits = 1.3; Scale = $staff; Emax = 300; RegenBonus = 4; Lmax = 400; Tier = 1.0; Rest = 600; DurationMult = 1.0
       BonusBefore = 0.25; BonusNow = 0.25; Refund = 40; Residual = $false; ProfaneWard = $false },
    @{ Name = "Wall, 130 worn (Cursed Staff, Hexbinder)"; W = 130; Regrow = 1.2; Line = 175; Pact = $false; BlackSacrament = $true; DamagePerPoint = 0.00375; CastPerPoint = 0.001
       Magic = 0.6; Damage = 57; UseTime = 22; Cost = 8; Hits = 1.3; Scale = $staff; Emax = 300; RegenBonus = 5; Lmax = 400; Tier = 1.0; Rest = 600; DurationMult = 1.0
       BonusBefore = 0.25; BonusNow = 0.25; Refund = 70; Residual = $false; ProfaneWard = $false },
    @{ Name = "Plantera, 155 worn (Book of Collapse)"; W = 155; Regrow = 1.75; Line = 200; Pact = $false; BlackSacrament = $true; DamagePerPoint = 0.00375; CastPerPoint = 0.0015
       Magic = 0.9; Damage = 80; UseTime = 24; Cost = 14; Hits = 1; Scale = $book; Emax = 360; RegenBonus = 6; Lmax = 500; Tier = 1.5; Rest = 420; DurationMult = 1.0
       BonusBefore = 0.45; BonusNow = 0.35; Refund = 70; Residual = $false; ProfaneWard = $false },
    @{ Name = "Plantera, 170 worn (Book, Widening Doom)"; W = 170; Regrow = 1.75; Line = 200; Pact = $false; BlackSacrament = $true; DamagePerPoint = 0.00375; CastPerPoint = 0.0015
       Magic = 0.9; Damage = 80; UseTime = 24; Cost = 14; Hits = 1; Scale = $book; Emax = 360; RegenBonus = 6; Lmax = 500; Tier = 1.5; Rest = 420; DurationMult = 1.25
       BonusBefore = 0.45; BonusNow = 0.35; Refund = 70; Residual = $false; ProfaneWard = $false },
    @{ Name = "Moon Lord fight, 200 worn, Pact, Ruinsworn"; W = 200; Regrow = 1.75; Line = 190; Pact = $true; BlackSacrament = $true; DamagePerPoint = 0.00375; CastPerPoint = 0.0015
       Magic = 1.0; Damage = 80; UseTime = 24; Cost = 14; Hits = 1; Scale = $book; Emax = 400; RegenBonus = 7; Lmax = 500; Tier = 1.5; Rest = 300; DurationMult = 1.4375
       BonusBefore = 0.70; BonusNow = 0.50; Refund = 110; Residual = $true; ProfaneWard = $true },
    @{ Name = "After the Moon Lord, 200, Pact, Necronomicon"; W = 200; Regrow = 1.75; Line = 190; Pact = $true; BlackSacrament = $true; DamagePerPoint = 0.00375; CastPerPoint = 0.0015
       Magic = 1.1; Damage = 130; UseTime = 20; Cost = 18; Hits = 1; Scale = $necro; Emax = 400; RegenBonus = 8; Lmax = 600; Tier = 2.0; Rest = 180; DurationMult = 1.4375
       BonusBefore = 0.95; BonusNow = 0.65; Refund = 110; Residual = $true; ProfaneWard = $true }
)

# "before": the Burst as power, first numbers (2026-10-01 morning). "now": after the balance pass.
$ruleSets = [ordered]@{
    "before" = @{ PointsPerLife = 10; CollapseOnlyWhenReady = $false; EnergyWhileUnleashed = $false; ProfaneHalves = $false; LateBonuses = $false; PactPower = 0.25 }
    "now"    = @{ PointsPerLife = 20; CollapseOnlyWhenReady = $true; EnergyWhileUnleashed = $true; ProfaneHalves = $true; LateBonuses = $true; PactPower = 0.15 }
}

$names = if ($Rules -eq "both") { @($ruleSets.Keys) } else { @($Rules) }
foreach ($name in $names) {
    $r = $ruleSets[$name]
    ""
    "rules: $name"
    "{0,-46} {1,8} {2,8} {3,6} {4,6} {5,10} {6,10} {7,8} {8,5} {9,8}" -f "build", "DPS no Q", "DPS Q", "gain", "under", "Burst HP/s", "Coll HP/s", "starved", "uses", "min life"
    foreach ($b in $builds) {
        $without = Run $b $false $r
        $with = Run $b $true $r
        "{0,-46} {1,8:0} {2,8:0} {3,5:0}% {4,5:0}% {5,10:0.0} {6,10:0.0} {7,7:0}% {8,5} {9,8:0}" -f $b.Name, $without.DPS, $with.DPS, (100 * ($with.DPS / $without.DPS - 1)), (100 * $with.Under), $with.BurstHPs, $with.CollapseHPs, (100 * $with.Starved), $with.Uses, $with.MinLife
    }
}

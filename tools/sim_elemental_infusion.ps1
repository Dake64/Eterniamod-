# tools/sim_elemental_infusion.ps1 -- the Elementalist in a fight, tick by tick (60 a second), to
# balance the INFUSION (2026-10-01, the owner chose "Simular y terminar": simulate it, fix what is
# broken, and call the Elementalist finished).
#
# It mirrors ElementalistPlayer and ElementalAttunement: the Elemental Link every cast fills (times
# the tree's, the gear's and the tier's share; the Attuner's Link a second; the Apprentice's Link a
# strike; never while infused), the skill key at a full Link (it rests a second after), the
# infusion's length (by tier, the gear's share, AVATAR's) and its power (the element's share, +5% a
# mastery level past the first, the tier's, the gear's), the Cyclone's haste, the Elemental Surge as
# it fades, and the staff AWAKENED while it runs (a fan of bolts, a fourfold cast every second
# cast). Your element on every hit: Fire's +12% magic damage and +15% to what burns (Pyromancer:
# +30%), Wind's cast speed (Eye of the Storm: 10% more).
#
# One boss, no defense, always burning; you cast whenever the staff is ready (mana keeps up); the
# key goes off whenever the Link is full. Two minutes per build, with and without ever pressing it.
# What the infusion does to OTHER foes -- the Inferno's blast, the Earthquake's shards, the Tidal
# Wave's freezes and heal, the Cyclone's seeking -- is not counted, nor the Earthquake's Ichor.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\sim_elemental_infusion.ps1            (both)
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\sim_elemental_infusion.ps1 -Rules now
#
# Columns: damage a second without the key and with it, the gain, the share of the fight infused,
# the infusions used, the seconds an empty Link takes to fill, and the infusion's power and length.
# The reference is the Cursed Mage's Burst after its balance pass (tools\sim_cursed_burst.ps1): +18%
# to +31% at the Wall, +30% to +40% after Plantera, +71% at the Moon Lord fight, +109% after it --
# and the infusion is a WINDOW (the owner: "que eso dure solo un tiempo"), not a state.
# The builds are estimates of a typical outfit at each stage; change them to match what you play.
param([string]$Rules = "both")
$ErrorActionPreference = "Stop"

$elementNames = @("Fire", "Water", "Wind", "Earth")

function Run($b, [string]$element, [bool]$useKey, $r) {
    $fire = $element -eq "Fire"; $wind = $element -eq "Wind"
    $effect = if ($b.Avatar) { 2 } else { 1 }
    $tierMult = @(1.0, 1.5, 2.0)[$b.Steps]
    $power = $r.Shares[$element] * (1 + 0.05 * ($b.Mastery - 1)) * $tierMult * (1 + $b.Power)
    $length = [int]((480 + 120 * $b.Steps) * (1 + $b.Duration) * $(if ($b.Avatar) { $r.AvatarDuration } else { 1 }))
    $linkGain = 1 + $b.LinkGain + $r.TierLink * $b.Steps + $(if ($b.Primordial) { 0.25 } else { 0 })
    $perCast = if ($r.LinkPerSecond -gt 0) { $r.LinkPerSecond * $b.UseTime / 60.0 } else { 2 + 0.1 * $b.Mana }
    $keep = if ($r.Keep) { $b.Keep } else { 0 }
    $surgeTicks = 300 + 60 * $b.Steps + $b.SurgeBonus
    $vsBurning = if ($fire) { if ($b.Pyromancer) { 1.30 } else { 1.15 } } else { 1.0 }
    $baseSpeed = 1 + $(if ($wind) { 0.15 + $(if ($b.Eye) { 0.10 } else { 0 }) } else { 0 })
    $haste = $r.CycloneHaste + $(if ($b.Eye) { 0.10 } else { 0 })
    if ($r.AvatarHaste) { $haste *= $effect }
    $awakenedHits = if ($b.Apprentice) { 2 * $r.DualShare } else { $b.AwakenedHits }

    $link = 0.0; $infused = 0; $rest = 0; $surge = 0; $castTimer = 0.0
    $dmg = 0.0; $under = 0; $uses = 0
    $totalTicks = 60 * 120
    for ($tick = 0; $tick -lt $totalTicks; $tick++) {
        if ($rest -gt 0) { $rest-- }
        if ($surge -gt 0) { $surge-- }
        if ($infused -gt 0) {
            $under++; $infused--
            if ($infused -eq 0 -and $b.Surge) { $surge = $surgeTicks }
        }
        elseif ($b.LinkRegen -gt 0) { $link = [Math]::Min(100.0, $link + $b.LinkRegen / 60.0) }

        if ($useKey -and $infused -eq 0 -and $rest -eq 0 -and $link -ge 100) {
            $infused = $length; $rest = 60; $uses++
            $link = [Math]::Min(50.0, $keep)
        }

        $castTimer -= 1
        if ($castTimer -le 0) {
            $on = $infused -gt 0
            $speed = $baseSpeed + $(if ($on -and $wind) { $haste } else { 0 })
            $castTimer += $b.UseTime / $speed
            $hits = if ($on) { $awakenedHits } else { $b.Hits }
            $magic = $b.Magic + $(if ($fire) { 0.12 } else { 0 }) + $(if ($surge -gt 0) { 0.20 } else { 0 })
            $dmg += $b.Damage * $hits * (1 + $magic) * $vsBurning * $(if ($on) { 1 + $power } else { 1 })
            if (-not $on) {
                $link = [Math]::Min(100.0, $link + $perCast * $linkGain + $(if ($b.Apprentice) { $r.ApprenticeLink * $b.Hits } else { 0 }))
            }
        }
    }

    $castsPerSecond = 60.0 / ($b.UseTime / $baseSpeed)
    $perSecond = $perCast * $linkGain * $castsPerSecond + $b.LinkRegen + $(if ($b.Apprentice) { $r.ApprenticeLink * $castsPerSecond } else { 0 })
    @{ DPS = $dmg / 120.0; Under = $under / $totalTicks; Uses = $uses; Fill = (100.0 - $keep) / $perSecond; Power = $power; Length = $length / 60.0 }
}

# A typical outfit at each stage. Magic: every additive magic damage bonus (promotion, affinity,
# tree, gear, emblems). Hits / AwakenedHits: what a cast lands on one foe, and awakened. LinkGain:
# the gear's share (Attuner 25%, the family's 10%); LinkRegen: the Attuner's Link a second; Keep:
# the Quintessence's 20; Power / Duration: the gear's (Quintessence 25% / 15%, Nexus 20% long,
# Covenant 25% / 20%); SurgeBonus: ticks (Prismatic 180, Nexus 240, Covenant 360).
$builds = @(
    @{ Name = "Early HM, Phoenix Staff, Attuner"; Damage = 75; UseTime = 22; Mana = 10; Hits = 1; AwakenedHits = 1; Apprentice = $false
       Magic = 0.6; Mastery = 4; Steps = 0; LinkGain = 0.35; LinkRegen = 1; Keep = 0; Power = 0; Duration = 0; SurgeBonus = 0
       Surge = $false; Primordial = $false; Avatar = $false; Pyromancer = $false; Eye = $false },
    @{ Name = "Early HM, promotion staff, Attuner"; Damage = 66; UseTime = 20; Mana = 8; Hits = 1; AwakenedHits = 1.5; Apprentice = $true
       Magic = 0.6; Mastery = 4; Steps = 0; LinkGain = 0.35; LinkRegen = 1; Keep = 0; Power = 0; Duration = 0; SurgeBonus = 0
       Surge = $false; Primordial = $false; Avatar = $false; Pyromancer = $false; Eye = $false },
    @{ Name = "After Plantera, Hurricane, Prismatic+Nexus"; Damage = 73; UseTime = 20; Mana = 12; Hits = 1; AwakenedHits = 1; Apprentice = $false
       Magic = 0.9; Mastery = 6; Steps = 1; LinkGain = 0.10; LinkRegen = 0; Keep = 0; Power = 0; Duration = 0.20; SurgeBonus = 420
       Surge = $true; Primordial = $false; Avatar = $false; Pyromancer = $true; Eye = $true },
    @{ Name = "Moon Lord fight, Grimoire, Quint+Nexus"; Damage = 95; UseTime = 22; Mana = 14; Hits = 1.15; AwakenedHits = 1.3; Apprentice = $false
       Magic = 1.1; Mastery = 8; Steps = 1; LinkGain = 0.10; LinkRegen = 0; Keep = 20; Power = 0.25; Duration = 0.35; SurgeBonus = 240
       Surge = $true; Primordial = $true; Avatar = $true; Pyromancer = $true; Eye = $true },
    @{ Name = "After Moon Lord, Heart, Quint+Covenant"; Damage = 156; UseTime = 18; Mana = 16; Hits = 1.15; AwakenedHits = 1.3; Apprentice = $false
       Magic = 1.3; Mastery = 10; Steps = 2; LinkGain = 0.10; LinkRegen = 0; Keep = 20; Power = 0.50; Duration = 0.35; SurgeBonus = 360
       Surge = $true; Primordial = $true; Avatar = $true; Pyromancer = $true; Eye = $true }
)

# "before": the infusion as first written (2026-10-01). "now": after the balance pass.
$ruleSets = [ordered]@{
    "before" = @{ Shares = @{ Fire = 0.30; Water = 0.20; Wind = 0.20; Earth = 0.40 }; LinkPerSecond = 0; TierLink = 0.20; Keep = $true
               AvatarDuration = 1.5; AvatarHaste = $true; CycloneHaste = 0.25; DualShare = 0.75; ApprenticeLink = 1 }
    "now" = @{ Shares = @{ Fire = 0.30; Water = 0.20; Wind = 0.10; Earth = 0.30 }; LinkPerSecond = 10; TierLink = 0; Keep = $true
               AvatarDuration = 1.25; AvatarHaste = $false; CycloneHaste = 0.25; DualShare = 0.6; ApprenticeLink = 1 }
}

$names = if ($Rules -eq "both") { @($ruleSets.Keys) } else { @($Rules) }
foreach ($name in $names) {
    $r = $ruleSets[$name]
    ""
    "rules: $name"
    "{0,-44} {1,-5} {2,8} {3,8} {4,6} {5,6} {6,5} {7,6} {8,6} {9,6}" -f "build", "elem", "DPS no Q", "DPS Q", "gain", "under", "uses", "fill s", "power", "len s"
    foreach ($b in $builds) {
        foreach ($element in $elementNames) {
            $without = Run $b $element $false $r
            $with = Run $b $element $true $r
            "{0,-44} {1,-5} {2,8:0} {3,8:0} {4,5:0}% {5,5:0}% {6,5} {7,6:0.0} {8,5:0}% {9,6:0.0}" -f $b.Name, $element, $without.DPS, $with.DPS, (100 * ($with.DPS / $without.DPS - 1)), (100 * $with.Under), $with.Uses, $with.Fill, (100 * $with.Power), $with.Length
        }
    }
}

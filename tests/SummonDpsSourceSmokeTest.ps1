$ErrorActionPreference = "Stop"

# SUMMON DPS (2026-12-06, D-052 step 5; the plan the owner took: "cada criatura golpea como la
# invocacion vanilla de su etapa"). Before step 5 a legionnaire did contact damage every 15 ticks
# at the staff's full damage: the Wisp Lantern to the Sentinel Beacon ran 2.3x to 2.6x the vanilla
# summon of their stage per slot, and 3.7x to 4.1x with the swarm synergy at its cap (then +6% a
# member, up to +60%).
#
# THE WINDOW: a legion staff's damage per second on ONE foe, per minion SLOT -- its damage x the
# lunges a second (one every AttackInterval ticks) x the swarm synergy AT ITS CAP x the
# legionnaires a slot holds (SummonSize: two of the small ones, one of the others; two of any until D-091,
# 2026-12-26) -- sits between 0.85x and 1x the vanilla
# summon of its stage, per slot, each minion hitting as often as its own hit cooldown lets it.
# The Command bar, the Ascension, the tree and the gear go on top; the staff alone matches vanilla
# at best.
#
# Counted at the cap (+30%, seven legionnaires alive) on purpose: that is the best a slot does.
# With fewer alive a slot does less (two Wisps: x1.05 instead of x1.3).
#
# What does NOT count, as in EnergyDps: a burn (the Wisp's On Fire!, the Wraith's Shadowflame), a
# slow (the Construct's ballast), defense ignored or taken off (the Golem's 25%, the Wraith's 50%,
# the Sentinel's Electrified), the Lancer's charge through OTHER foes, and the Spirit Soldier's
# Vanguard (x2 on the first strike at a foe -- once a fight on one foe).
#
# The vanilla summons, read from Terraria 1.4.4.9's own code (tools\xnbdump --itemstats <staff>,
# --projstats <minion id>): damage, ticks between one minion's hits on one foe.
#   Finch Staff (BabyBirdStaff)  7, localNPCHitCooldown 15 (projectile 759)
#   Flinx Staff                  8, idStaticNPCHitCooldown 10 (951)
#   Vampire Frog Staff          11, idStaticNPCHitCooldown 10 (758)
#   Spider Staff                26, idStaticNPCHitCooldown 15 (390; 391 and 392 the same)
#   Pirate Staff                40, localNPCHitCooldown 18 (393; 394 and 395 the same)
#   Raven Staff                 55, localNPCHitCooldown 10 (317)
# CAUTION: the Flinx, the Vampire Frog and the Spider use "ID-static" immunity -- every minion of
# one projectile type shares ONE hit clock on a foe. A whole army of them strikes one foe no more
# often than one does (the Spider's three types: three times). Per slot they are measured as one
# minion, their best; against a lone boss with a full army the legion pulls ahead of them
# (docs/PENDIENTES_Y_RIESGOS.md: the owner measures it with the DPS Meter).
#
# The Singularity Core's stage (Luminite, after the Moon Lord) has no simple vanilla peer yet: the
# Stardust Dragon's segments and the Stardust Cell's clinging cells do not reduce to "damage every
# N ticks". PROVISIONAL peer: 1.2x the Raven Staff, until the owner measures the Stardust Dragon.

$repoRoot = Split-Path -Parent $PSScriptRoot
$floor = 0.85
$cap = 1.0

function Read-File($relative) {
    $path = Join-Path $repoRoot $relative
    if (-not (Test-Path $path)) { throw "Missing expected file: $relative" }
    Get-Content -Raw $path
}

function Const($relative, $name) {
    $m = [regex]::Match((Read-File $relative), "public const (?:float|int) $name = ([0-9.]+)f?;")
    if (-not $m.Success) { throw "$relative has no constant $name (SummonDps reads it)." }
    [double]$m.Groups[1].Value
}

# Vanilla 1.4.4.9: damage, ticks between one minion's hits on one foe (one minion = one slot).
$vanilla = [ordered]@{
    'Finch Staff'        = @(7, 15)
    'Flinx Staff'        = @(8, 10)
    'Vampire Frog Staff' = @(11, 10)
    'Spider Staff'       = @(26, 15)
    'Pirate Staff'       = @(40, 18)
    'Raven Staff'        = @(55, 10)
}
$provisional = @{ 'Moon Lord (1.2x Raven Staff)' = 1.2 * 55 * 60.0 / 10 }

# The legion's own numbers, read from the code that uses them.
$base = "Content\Projectiles\Summoner\LegionMinion.cs"
$swarmCap = Const $base "SwarmBonusCap"
$swarmPer = Const $base "SwarmBonusPer"
if ((Read-File $base) -notmatch 'Projectile\.minionSlots = Slots;') { throw "A legionnaire takes the minion slots of its size (SummonDps weighs it by them)." }
$sizes = @{ Small = 0.5; Normal = 1.0; Large = 2.0; Huge = 3.0 }

# Its stage is its recipe's: when a player can hold it.
$line = @(
    # Wood and torches at a workbench: the very start.
    @{ Staff = 'WispLantern';      Minion = 'WispMinion';              Vs = 'Finch Staff' },
    # Bones (the Dungeon, after Skeletron).
    @{ Staff = 'SpiritBanner';     Minion = 'SpiritSoldierMinion';     Vs = 'Flinx Staff' },
    # Hellstone, before the Wall.
    @{ Staff = 'ConstructCore';    Minion = 'ArcaneConstructMinion';   Vs = 'Vampire Frog Staff' },
    # Souls of Light at a Mythril Anvil: early hardmode.
    @{ Staff = 'FusionMatrix';     Minion = 'FusionGolemMinion';       Vs = 'Spider Staff' },
    # Hallowed Bars and Souls of Sight: the mechanical bosses.
    @{ Staff = 'SentinelBeacon';   Minion = 'ArcSentinelMinion';       Vs = 'Pirate Staff' },
    # Spectre Bars: after Plantera.
    @{ Staff = 'PhantomReliquary'; Minion = 'PhantomLancerMinion';     Vs = 'Raven Staff' },
    # Luminite and Nebula fragments: after the Moon Lord.
    @{ Staff = 'SingularityCore';  Minion = 'SingularityWraithMinion'; Vs = 'Moon Lord (1.2x Raven Staff)' }
)

# Every legion staff is measured: a new one joins the list with its stage.
$listed = @($line | ForEach-Object { $_.Staff })
foreach ($file in Get-ChildItem -Path (Join-Path $repoRoot "Content\Items\Weapons\Summoner") -Filter *.cs) {
    if ($file.BaseName -eq 'LegionStaff') { continue }
    if ((Get-Content -Raw $file.FullName) -match ':\s*LegionStaff\b' -and $listed -notcontains $file.BaseName) {
        throw "$($file.BaseName) is a legion staff with no stage here: add it to SummonDps with the vanilla summon it stands beside."
    }
}

$synergy = 1.0 + $swarmCap
$report = @()
foreach ($w in $line) {
    $staffSrc = Read-File "Content\Items\Weapons\Summoner\$($w.Staff).cs"
    $m = [regex]::Match($staffSrc, 'SetStaffDefaults\((\d+),')
    if (-not $m.Success) { throw "$($w.Staff): no SetStaffDefaults damage found." }
    $damage = [int]$m.Groups[1].Value

    $minionSrc = Read-File "Content\Projectiles\Summoner\$($w.Minion).cs"
    if ($minionSrc -notmatch 'AttackInterval\s*=>\s*AttackTicks;') { throw "$($w.Minion) strikes on AttackTicks (SummonDps reads it)." }
    $ticks = Const "Content\Projectiles\Summoner\$($w.Minion).cs" "AttackTicks"
    $size = [regex]::Match($minionSrc, 'override float Slots => SummonSize\.(\w+);').Groups[1].Value
    $perSlot = 1.0 / $(if ($size) { $sizes[$size] } else { 1.0 })

    if ($vanilla.Contains($w.Vs)) {
        $v = $vanilla[$w.Vs]
        $ref = $v[0] * 60.0 / $v[1]
    }
    else {
        $ref = $provisional[$w.Vs]
    }

    $dps = $damage * 60.0 / $ticks * $synergy * $perSlot
    $ratio = $dps / $ref
    $report += "{0} {1:0.00}x" -f $w.Staff, $ratio
    if ($ratio -gt $cap + 1e-9 -or $ratio -lt $floor - 1e-9) {
        throw ("{0}: {1:0.0} damage per second a slot ({2} x {3:0.#} lunges a second x {4:0.##} synergy x {5} legionnaires) is {6:0.00}x the {7} ({8:0.0} a slot); a legion staff sits at {9}x to {10}x its stage." -f `
            $w.Staff, $dps, $damage, (60.0 / $ticks), $synergy, $perSlot, $ratio, $w.Vs, $ref, $floor, $cap)
    }
}

# The synergy and the hit clock the window was measured with.
if ($swarmPer -gt 0.05 + 1e-9 -or $swarmCap -gt 0.30 + 1e-9) {
    throw "The swarm synergy was set at +5% a member, up to +30%, when the staves were weighed: raising it re-weighs all seven."
}
if ((Read-File $base) -notmatch 'CanDamage\(\)\s*=>\s*lungeLeft\s*>\s*0\s*\?\s*null\s*:\s*false') {
    throw "A legionnaire strikes only in its lunge: contact damage every 15 ticks is what made them 2.3x-2.6x vanilla."
}

Write-Host ("Summon DPS source smoke test passed ($($line.Count) legion staves at ${floor}x to ${cap}x the vanilla summon of their stage, per slot: " + ($report -join ", ") + ").")

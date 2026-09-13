$ErrorActionPreference = "Stop"

# The Swordsman's hardmode armour LADDER (owner, 2026-09-12: "en hardmode se ocupa la misma
# armadura, la Hemocarnage... agregar mas... y una armadura definitiva pre-Moon Lord").
#
# Three sets, three identities, rising defense, each gated one rung later than the last:
#
#   Hemocarnage  Adamantite + Soul of Night      the ECONOMY    Trail x1.6
#   Gorewrought  Hallowed + Soul of Fright       the WOUND      +20% vs bleeding, +3 s bleed,
#                                                                execution x2
#   Carnifex     Beetle Husk + Nullsteel + Fright the EXECUTIONER Trail x1.3, +25% vs bleeding,
#                                                                execution x2.5, 15 Trail per kill
#
# The set bonuses reach the mechanic through equipment hooks on the players, so this test
# also pins that every hook is actually CONSUMED where it matters -- a hook that is set but
# never read is a set bonus that silently does nothing.

$repoRoot = Split-Path -Parent $PSScriptRoot
$armorDir = Join-Path $repoRoot "Content\Items\Armor"
$playerDir = Join-Path $repoRoot "Content\Players"

function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    return Get-Content -Raw $path
}

function Defense-Total($src, $setName) {
    $m = [regex]::Matches($src, "defense:\s*(\d+)")
    if ($m.Count -ne 3) { throw "$setName should have exactly three pieces with a defense value (found $($m.Count))." }
    $sum = 0
    foreach ($x in $m) { $sum += [int]$x.Groups[1].Value }
    return $sum
}

$hemo = Read-File (Join-Path $armorDir "HemocarnageSet.cs")
$gore = Read-File (Join-Path $armorDir "GorewroughtSet.cs")
$carn = Read-File (Join-Path $armorDir "CarnifexSet.cs")

# --- 1. The ladder rises ---------------------------------------------------------------

$dHemo = Defense-Total $hemo "Hemocarnage"
$dGore = Defense-Total $gore "Gorewrought"
$dCarn = Defense-Total $carn "Carnifex"

if (-not ($dHemo -lt $dGore -and $dGore -lt $dCarn)) {
    throw "Swordsman armour defense must rise up the ladder: Hemocarnage $dHemo < Gorewrought $dGore < Carnifex $dCarn."
}

# Carnifex is the definitive PRE-Moon Lord set: around vanilla Beetle (68-73), never Solar Flare (78).
if ($dCarn -lt 66 -or $dCarn -gt 75) {
    throw "Carnifex total defense should sit at Beetle tier (66-75); found $dCarn."
}

# Rarity climbs with the rung.
if ($gore -notmatch "ItemRarityID\.Lime") { throw "Gorewrought (Hallowed tier) should be Lime rarity." }
if ($carn -notmatch "ItemRarityID\.Cyan") { throw "Carnifex (post-Golem) should be Cyan rarity." }

# --- 2. Each rung is gated one boss later ----------------------------------------------

if ($gore -notmatch "ItemID\.HallowedBar" -or $gore -notmatch "ItemID\.SoulofFright") {
    throw "Gorewrought is the post-mechanical-bosses rung: Hallowed Bars + Souls of Fright."
}
if ($gore -match "BeetleHusk|NullsteelBar|LunarBar|FragmentSolar") {
    throw "Gorewrought must not need post-Golem or Lunar materials."
}

if ($carn -notmatch "ItemID\.BeetleHusk" -or $carn -notmatch "AddIngredient<NullsteelBar>" -or $carn -notmatch "ItemID\.SoulofFright") {
    throw "Carnifex is the post-Golem rung: Beetle Husks + Nullsteel Bars + Souls of Fright."
}
if ($carn -match "LunarBar|Fragment") {
    throw "Carnifex is PRE-Moon Lord: no Luminite, no fragments."
}

foreach ($set in @(@{ N = "Gorewrought"; S = $gore }, @{ N = "Carnifex"; S = $carn })) {
    if (([regex]::Matches($set.S, "TileID\.MythrilAnvil")).Count -ne 3) {
        throw "$($set.N): all three pieces are forged at the Mythril Anvil."
    }
}

# --- 3. Three identities, not three stat blocks ------------------------------------------

if ($hemo -notmatch "AccTrailGainMult \*= 1\.60f") {
    throw "Hemocarnage keeps the economy identity: Trail x1.60."
}

if ($gore -notmatch "AccBleedingTargetDamage \+= 0\.20f" -or
    $gore -notmatch "AccBleedDurationBonus \+= 180" -or
    $gore -notmatch "AccExecutionDamageMult \*= 2f") {
    throw "Gorewrought is the WOUND: +20% vs bleeding, +180 ticks of bleed, execution x2."
}
if ($gore -match "AccTrailGainMult") {
    throw "Gorewrought gives up Trail gain on purpose -- it is the 'harder hits' answer to Hemocarnage's 'more executions'."
}

if ($carn -notmatch "AccTrailGainMult \*= 1\.30f" -or
    $carn -notmatch "AccBleedingTargetDamage \+= 0\.25f" -or
    $carn -notmatch "AccExecutionDamageMult \*= 2\.5f" -or
    $carn -notmatch "AccExecutionKillRefund \+= 15") {
    throw "Carnifex is the EXECUTIONER: Trail x1.30, +25% vs bleeding, execution x2.5, 15 Trail per kill."
}

# Its Trail gain must stay BELOW Hemocarnage's: moving up the ladder must not undo the
# 2026-09-12 "the bar fills too fast" playtest.
if ([regex]::Match($carn, "AccTrailGainMult \*= ([\d.]+)f").Groups[1].Value -as [double] -ge 1.60) {
    throw "Carnifex's Trail gain must stay below Hemocarnage's x1.60."
}

# --- 4. Every hook is CONSUMED where it matters ------------------------------------------

$bleed = Read-File (Join-Path $playerDir "WarriorBleedPlayer.cs")
$skill = Read-File (Join-Path $playerDir "SwordsmanSkillPlayer.cs")
$trail = Read-File (Join-Path $playerDir "CrimsonTrailPlayer.cs")

# +X% vs bleeding: on the direct swing AND on the thrown slash (both ModifyHit paths).
if (([regex]::Matches($bleed, "modifiers\.SourceDamage \+= AccBleedingTargetDamage;")).Count -lt 2) {
    throw "AccBleedingTargetDamage must be added on both the item and the projectile bleeding-target paths."
}

# Longer wounds: the duration formula reads the bonus.
if ($bleed -notmatch "return duration \+ full \* 6 \+ extra \* 2 \+ AccBleedDurationBonus;") {
    throw "GetBleedDuration must add AccBleedDurationBonus."
}

# The burst reads the multiplier.
if ($skill -notmatch "\(50 \+ affinity \* 5\) \* AccExecutionDamageMult") {
    throw "Crimson Execution's damage must scale by AccExecutionDamageMult."
}

# The toll: kills only, and refunded through Refund (NOT Add, which would let the Trail-gain
# multipliers inflate a fixed number).
if ($skill -notmatch "bool killed = !npc\.active \|\| npc\.life <= 0;[\s\S]{0,160}refund \+= AccExecutionKillRefund;") {
    throw "The kill refund must only trigger on a kill (!npc.active || npc.life <= 0)."
}
if ($skill -notmatch "crimson\.Refund\(refund\)") {
    throw "The toll must go back through CrimsonTrailPlayer.Refund, not Add."
}
if ($trail -notmatch "public void Refund\(int amount\)" -or
    $trail -notmatch "CrimsonTrail = System\.Math\.Min\(CrimsonTrail \+ amount, MaxCrimsonTrail\);") {
    throw "CrimsonTrailPlayer.Refund must add the raw amount, clamped to the gauge, outside AccTrailGainMult."
}

# --- 5. Every piece has a name and a tooltip -------------------------------------------

$hjson = Read-File (Join-Path $repoRoot "en-US.hjson")
foreach ($piece in @("GorewroughtHelm", "GorewroughtChest", "GorewroughtGreaves", "CarnifexHood", "CarnifexPlate", "CarnifexGreaves")) {
    # tModLoader may rewrite the file in either form: a block (Piece: { DisplayName: ... })
    # or flat keys (Piece.DisplayName: ...). The block is read up to ITS closing brace, so a
    # neighbour's Tooltip can never satisfy this piece.
    $block = [regex]::Match($hjson, "(?m)^\s*$piece\s*:\s*\{([^}]*)\}").Groups[1].Value

    foreach ($key in @("DisplayName", "Tooltip")) {
        if ($block -notmatch "(?m)^\s*$key\s*:\s*\S" -and $hjson -notmatch "(?m)^\s*$piece\.$key\s*:\s*\S") {
            throw "$piece needs a $key in en-US.hjson."
        }
    }
}

Write-Host "Swordsman armor ladder source smoke test passed (Hemocarnage $dHemo < Gorewrought $dGore < Carnifex $dCarn)."

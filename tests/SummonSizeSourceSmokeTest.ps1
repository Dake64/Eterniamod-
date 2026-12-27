$ErrorActionPreference = "Stop"

# THE ROOM A SUMMON TAKES (D-091, 2026-12-26). The owner: "el espacio que ocupan los minions, balancealos". Every
# legionnaire took half a slot and every drone one, whatever it was: thirty Singularity Wraiths and a wedge of fifteen
# Omega drones that went into the floor. Now each takes the slots of its size (SummonSize): half the small ones and the
# spears of the phalanx, one those of your size, two the great beasts and the machines of war, three the beasts of
# legend. What a slot deals is weighed in SummonDps, BeastDps and TechDps; here, that the sizes hold together:
#   - no summon shrinks along its own ladder (a later one never takes less than the one it is made from);
#   - what a drone gives by the head (the plates of the suit, the scrap, which suit it is) goes by the SLOT;
#   - the staffs and the kits say it, the Stable says it, and the guides' tables say the game's numbers.

$repoRoot = Split-Path -Parent $PSScriptRoot
function Read-File($relative) { Get-Content -Raw -Encoding UTF8 (Join-Path $repoRoot $relative) }

$rule = Read-File "Content\Progression\SummonSize.cs"
$sizes = @{}
foreach ($m in [regex]::Matches($rule, 'public const float (\w+) = ([0-9.]+)f;')) { $sizes[$m.Groups[1].Value] = [double]$m.Groups[2].Value }
if ($sizes.Small -ne 0.5 -or $sizes.Normal -ne 1 -or $sizes.Large -ne 2 -or $sizes.Huge -ne 3) { throw "The sizes are half a slot, one, two and three: the simulations weighed the armies with them." }

$ladders = [ordered]@{
    LegionMinion = @('WispMinion', 'SpiritSoldierMinion', 'ArcaneConstructMinion', 'FusionGolemMinion', 'ArcSentinelMinion', 'PhantomLancerMinion', 'SingularityWraithMinion')
    DroneMinion  = @('ScoutDrone', 'RepeaterDrone', 'TeslaDrone', 'PlasmaDrone', 'RailDrone', 'MissileDrone', 'OmegaDrone')
}
$said = @()
foreach ($base in $ladders.Keys) {
    if ((Read-File "Content\Projectiles\Summoner\$base.cs") -notmatch 'protected virtual float Slots => SummonSize\.Normal;') { throw "$base takes one slot unless it says otherwise." }
    $before = 0.0
    foreach ($name in $ladders[$base]) {
        $size = [regex]::Match((Read-File "Content\Projectiles\Summoner\$name.cs"), 'protected override float Slots => SummonSize\.(\w+);').Groups[1].Value
        $slots = if ($size) { $sizes[$size] } else { 1.0 }
        if ($slots -lt $before) { throw "$name takes $slots slots, less than the one before it ($before)." }
        $before = $slots
        $said += "$name $slots"
    }
}

# By the slot, not by the head.
$assemble = Read-File "Content\Tech\AssembleRules.cs"
if ($assemble -notmatch 'lifeMax \* PlatePerSlot \* slots \* plateMult') { throw "The suit's plates are a share of your life for every SLOT of drones (three Missiles protect as six Rails)." }
$tech = Read-File "Content\Players\TechSummonerPlayer.cs"
if ($tech -notmatch 'AssembleRules\.Plates\(SlotsOf\(drones\)' -or $tech -notmatch 'counts\.GetValueOrDefault\(drone\.Suit\) \+ drone\.Projectile\.minionSlots') { throw "The plates and the kind of the suit go by the slots the drones fill." }

# The beasts: the great ones in twos, those of legend in threes, and their life with them.
$registry = Read-File "Content\Taming\TameSpeciesRegistry.cs"
$beasts = @{ Griffin = 2; Manticore = 2; Phoenix = 2; Hydra = 3; StarDragon = 3; Shark = 2 }
foreach ($beast in $beasts.Keys) {
    if ($registry -notmatch "Id = `"$beast`"[\s\S]{0,420}?Slots = $($beasts[$beast])f") { throw "The $beast takes $($beasts[$beast]) slots." }
}
if ((Read-File "Content\Taming\TamingRules.cs") -notmatch 'slots > SummonSize\.Large \? HugeLifeShare : slots > 1f \? LargeLifeShare') { throw "The life of a creature goes by its size." }

# Said where they are read.
foreach ($pair in @(@('LegionStaff', 'MinionType'), @('DroneKit', 'DroneType'))) {
    if ((Read-File "Content\Items\Weapons\Summoner\$($pair[0]).cs") -notmatch "SummonSize\.LineOf\($($pair[1])\)") { throw "$($pair[0]) should say how many slots each takes." }
}
if ((Read-File "en-US.hjson") -match 'Legion minions cost half a slot') { throw "Not every legion minion takes half a slot." }
foreach ($guide in @('docs\beast-tamer-guide.md', 'docs\en\beast-tamer-guide.md')) {
    foreach ($row in @('Griffin\*\* .*\| 2 \| ', 'Manticore\*\* .*\| 2 \| ', 'Phoenix\*\* .*\| 2 \| ', 'Hydra\*\* .*\| 3 \| ', 'Star Dragon\*\* .*\| 3 \| ')) {
        if ((Read-File $guide) -notmatch "\*\*$row") { throw "$guide should give the slots the game does ($row)." }
    }
}

Write-Host "Summon size source smoke test passed ($($said -join ', '))."

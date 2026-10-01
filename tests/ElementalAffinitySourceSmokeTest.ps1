$ErrorActionPreference = "Stop"

# The Elementalist's ONE element (2026-10-01). It switched between five elements (Fire / Ice /
# Lightning / Wind / Earth) with the mode key until the owner chose "que el elementalista se
# especialice solo en un elemento" -- four, "fuego agua viento y tierra" -- picked by the tree: the
# chain of the Elemental branch fed most. While promoted, YOUR element reshapes practically every
# magic weapon. This pins that mechanic to source.

$repoRoot = Split-Path -Parent $PSScriptRoot
$c = Join-Path $repoRoot "Content"

$player = Get-Content -Raw (Join-Path $c "Players\ElementalistPlayer.cs")
$numbers = Get-Content -Raw (Join-Path $c "Progression\ElementalAttunement.cs")
$proj = Get-Content -Raw (Join-Path $c "Globals\ElementalAffinityGlobalProjectile.cs")
$item = Get-Content -Raw (Join-Path $c "Globals\ElementalAffinityGlobalItem.cs")

function Get-Block($source, $signature) {
    return [regex]::Match($source, [regex]::Escape($signature) + "[\s\S]+?\n {8}\}").Value
}

# --- Four elements, the tree's chains ----------------------------------------------------------
if ($numbers -notmatch 'public static readonly string\[\] Names = \{ "Fire", "Water", "Wind", "Earth" \};' -or
    $numbers -notmatch 'public const int Fire = 0;\s*public const int Water = 1;\s*public const int Wind = 2;\s*public const int Earth = 3;\s*public const int Count = 4;') {
    throw "ElementalAttunement must name the four elements, Fire 0, Water 1, Wind 2, Earth 3."
}
if ($numbers -match 'public const int (Ice|Lightning)\b') { throw "Ice became Water and Lightning went (2026-10-01): no constant may name them." }
$chains = [regex]::Match($numbers, 'public static readonly string\[\]\[\] Chains =\s*\{([\s\S]+?)\};').Groups[1].Value
foreach ($chain in @('"Kindling", "Ember Fury", "Pyromancer", "Wildfire"', '"Ripple", "Undertow", "Frozen Tide", "Tidecaller"',
                     '"Zephyr", "Gale Force", "Tempest Winds", "Eye of the Storm"', '"Stone Skin", "Tremor", "Tectonic", "Mountain Heart"')) {
    if ($chains -notmatch [regex]::Escape("new[] { $chain }")) { throw "ElementalAttunement.Chains must carry the chain { $chain }, in ring order." }
}
$order = [regex]::Matches($chains, 'new\[\] \{ "([^"]+)"') | ForEach-Object { $_.Groups[1].Value }
if (($order -join ",") -ne "Kindling,Ripple,Zephyr,Stone Skin") { throw "The chains go in the elements' order: Fire, Water, Wind, Earth." }

# --- Your element is the chain fed most, read every tick -----------------------------------------
$fromTree = Get-Block $player "public int ElementFromTree()"
if ($fromTree -notmatch "stats\.UnlockedPassives\.IndexOf\(node\)" -or
    $fromTree -notmatch "PassiveRegistry\.IsPassiveAllowedForSoul\(soul, node\)" -or
    $fromTree -notmatch "if \(count > bestCount \|\| \(count > 0 && count == bestCount && first < bestFirst\)\)" -or
    $fromTree -notmatch "int best = ElementalAttunement\.Fire;") {
    throw "ElementFromTree: the chain with the most nodes bought; a tie goes to the chain bought into first; none reads as Fire."
}
$reset = Get-Block $player "public override void ResetEffects()"
if ($reset -notmatch "Element = ElementFromTree\(\);") { throw "Your element is read from the tree every tick (ResetEffects)." }
if ($player -match "public int CurrentElement|TrySwitch|SwitchTimer|ChangeNote") { throw "There is no switching any more: no CurrentElement, no TrySwitch, no switch timer, no mode key." }

# --- What your element does to you -------------------------------------------------------------------
$equips = Get-Block $player "public override void PostUpdateEquips()"
if ($equips -notmatch "IsActiveElementalist\(\)") {
    throw "The element's stat effects must be gated on being a promoted Elementalist."
}
foreach ($pin in @(
    @{ P = 'case ElementalAttunement\.Fire:\s*Player\.GetDamage\(DamageClass\.Magic\) \+= ElementalAttunement\.FireDamage;'; N = "Fire: more magic damage" },
    @{ P = 'case ElementalAttunement\.Water:[\s\S]*?Player\.lifeRegen \+= ElementalAttunement\.WaterRegen'; N = "Water: life regeneration with magic in hand" },
    @{ P = 'case ElementalAttunement\.Wind:[\s\S]*?Player\.manaCost -= ElementalAttunement\.WindManaCost;[\s\S]*?Player\.moveSpeed \+= ElementalAttunement\.WindMoveSpeed'; N = "Wind: cheaper casting, and you move faster" },
    @{ P = 'case ElementalAttunement\.Earth:[\s\S]*?Player\.statDefense \+= ElementalAttunement\.EarthDefense'; N = "Earth: defense" })) {
    if ($equips -notmatch $pin.P) { throw "Your element's stat effect is missing -- $($pin.N)." }
}

# --- Your element reshapes ALL magic weapons (global hooks) ------------------------------------------
if ($proj -notmatch "class ElementalAffinityGlobalProjectile\s*:\s*GlobalProjectile") {
    throw "There should be a GlobalProjectile applying the element to magic projectiles."
}
if ($proj -notmatch "CountsAsClass\(DamageClass\.Magic\)" -or
    $proj -notmatch "IsActiveElementalist\(\)") {
    throw "The element's global should only affect an active Elementalist's magic projectiles."
}
# On-hit behaviour per element: burn, soak and chill (and the freeze), the rock burst -- every one
# REAL. Until 2026-09-24 the chill and the freeze were vanilla's Chilled / Frozen: PLAYER debuffs,
# which an NPC does not have.
if ($proj -notmatch "BuffID\.OnFire" -or
    $proj -notmatch "BuffID\.Wet" -or
    $proj -notmatch "BuffID\.Frostburn" -or
    $proj -notmatch "ElementalStatusGlobalNPC\.Chill\(" -or
    $proj -notmatch "ElementalStatusGlobalNPC\.Freeze\(" -or
    $proj -notmatch "EarthBurst\(") {
    throw "The element's global should apply each element's on-hit effects."
}
if ($proj -match "BuffID\.(Electrified|Chilled|Frozen)") {
    throw "Chilled, Frozen and Electrified are player debuffs: on an NPC they do nothing."
}
if ($proj -match "ChainLightning|ElementalAttunement\.Lightning") { throw "Lightning went with its element (2026-10-01)." }
# The rock burst onto the NEAREST few, never every foe around (it was several times any other
# element in a pack, or on a worm's segments).
$burst = Get-Block $proj "private static void EarthBurst(NPC source, int damageDone, float radius, float shareOfHit, int targets)"
$nearest = Get-Block $proj "private static List<NPC> Nearest(NPC source, float radius)"
if ($nearest -notmatch "near\.Sort\(" -or $burst -notmatch "List<NPC> near = Nearest\(source, radius\);" -or
    $burst -notmatch "for \(int i = 0; i < near\.Count && i < targets; i\+\+\)" -or
    $proj -notmatch "EarthBurst\(target, damageDone, radius, ElementalAttunement\.BurstShare, targets\);") {
    throw "The Earth burst strikes the nearest few foes (BurstTargets), at its share of the hit."
}
if ($numbers -notmatch "public const int BurstTargets = 3;" -or $numbers -notmatch "public const float BurstShare = 0\.5f;") { throw "The Earth burst: half the hit, onto the nearest three." }
if ($proj -notmatch "private static bool Burstable\(NPC npc, NPC source\)[\s\S]*?!npc\.CountsAsACritter") { throw "A burst never strikes a critter." }
# Fire's bonus against what burns, and Wind's pierce.
if ($proj -notmatch "ModifyHitNPC" -or $proj -notmatch "ElementalAttunement\.FireVsBurning" -or $proj -notmatch "penetrate") {
    throw "The element's global should add Fire's bonus against burning foes and Wind's pierce."
}

# Wind's faster projectiles (item side).
if ($item -notmatch "class ElementalAffinityGlobalItem\s*:\s*GlobalItem" -or
    $item -notmatch "ModifyShootStats" -or
    $item -notmatch "if \(ele\.Element == ElementalAttunement\.Wind\)" -or
    $item -notmatch "velocity \*=") {
    throw "ElementalAffinityGlobalItem should speed up Wind's magic projectiles."
}

Write-Host "Elemental affinity source smoke test passed."

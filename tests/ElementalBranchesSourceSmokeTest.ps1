$ErrorActionPreference = "Stop"

# THE MAGE'S TREE HAS THREE ROUTES, AND THE ELEMENTAL ONE IS A FAN.
# Owner, 2026-09-19: "el arbol de pasivas tiene que haber 3 rutas: infinity, elemental y
# curse; en el elemental poner las afinidades de elementos juntos", then "despues del Elemental
# Flux esa se divida, 1 para cada elemento". Until then Fire, Ice, Lightning, Wind and Earth
# were affinity spokes of their own (three real nodes each, padded to twenty with filler and a
# nameless keystone: 160 nodes, 85 of them filler, and the name collision that crashed the
# tree). Now the branch declares its own shape (PassiveNode.Tier / Requires / RequiresAny):
# Flux opens, five chains of three run side by side (each node needs only the one below it in
# ITS element), Momentum Shift merges them needing ANY ONE mastery, then Grand Attunement,
# Primordial Tide (the Ultimate's node, 2026-09-24: it was a generated path node) and Cataclysm.
# The Elementalist still finds the element nodes by name.

$repoRoot = Split-Path -Parent $PSScriptRoot
$c = Join-Path $repoRoot "Content"

$registry = Get-Content -Raw (Join-Path $c "Passives\PassiveRegistry.cs")
$progression = Get-Content -Raw (Join-Path $c "Progression\ProgressionService.cs")
$proj = Get-Content -Raw (Join-Path $c "Globals\ElementalAffinityGlobalProjectile.cs")
$item = Get-Content -Raw (Join-Path $c "Globals\ElementalAffinityGlobalItem.cs")
$ui = Get-Content -Raw (Join-Path $c "UI\PassiveUI.cs")

# --- 1. The Mage list carries its routes: Elemental, Curse, Infinity, Shadow (the Necromancer,
#        its own since 2026-09-19) and the hidden Arcane --------------------------------------
$mageBody = [regex]::Match($registry, '(?s)List<PassiveNode> MagePassives =\s*new List<PassiveNode>\(\)\s*\{(.*?)\n\};').Groups[1].Value
if ([string]::IsNullOrEmpty($mageBody)) { throw "Could not read MagePassives." }

$nodes = [regex]::Matches($mageBody, 'new PassiveNode\(\s*"([^"]+)",\s*"(?:[^"\\]|\\.)*",\s*(\d+),\s*"([^"]+)",\s*(\d+)') |
    ForEach-Object { [pscustomobject]@{ Name = $_.Groups[1].Value; Cost = [int]$_.Groups[2].Value; Affinity = $_.Groups[3].Value; Amount = [int]$_.Groups[4].Value } }

$affinities = $nodes | ForEach-Object { $_.Affinity } | Sort-Object -Unique
foreach ($gone in @("Fire", "Ice", "Lightning", "Wind", "Earth")) {
    if ($affinities -contains $gone) { throw "'$gone' must not be an affinity spoke any more: its nodes belong to the Elemental branch." }
}
foreach ($route in @("Elemental", "Curse", "Infinity", "Shadow", "Arcane")) {
    if ($affinities -notcontains $route) { throw "The Mage list should still carry the '$route' affinity." }
}

# --- 2. The Elemental branch: Flux, five chains side by side, the merge, the summit ------------
$elemental = @($nodes | Where-Object { $_.Affinity -eq "Elemental" } | ForEach-Object { $_.Name })
$expected = @(
    "Elemental Flux",
    "Kindling", "Frost Touch", "Static Charge", "Zephyr", "Stone Skin",
    "Ember Fury", "Deep Freeze", "Chain Master", "Gale Force", "Tremor",
    "Pyromancer", "Absolute Zero", "Tempest", "Tempest Winds", "Tectonic",
    "Momentum Shift",
    "Grand Attunement",
    "Primordial Tide"
)
if ($elemental.Count -ne 19) { throw "The Elemental branch should have 19 hand nodes (3 core + 15 element + the Ultimate's node), found $($elemental.Count)." }
for ($i = 0; $i -lt $expected.Count; $i++) {
    if ($elemental[$i] -ne $expected[$i]) { throw "Elemental branch order: position $($i + 1) should be '$($expected[$i])', found '$($elemental[$i])'." }
}

# The shape, node by node: ring (Tier) and what it needs (Requires). A chain's node needs only
# the node below it in ITS element; the merge needs any one mastery.
function Shape($name) {
    # Searched in the Mage list: the Warrior has a "Tremor" of its own (the Guardian node). The
    # initializer may nest one array ({ Tier = 1, Requires = new[] { "..." } }).
    $m = [regex]::Match($mageBody, 'new PassiveNode\(\s*"' + [regex]::Escape($name) + '"[\s\S]*?\)\s*\{((?:[^{}]|\{[^{}]*\})*)\}')
    if (-not $m.Success) { throw "'$name' must declare its shape with { Tier = ..., Requires = ... }." }
    return $m.Groups[1].Value
}
if ((Shape "Elemental Flux") -notmatch 'Tier = 0') { throw "Elemental Flux is ring 0." }
$chains = @{
    "Fire"      = @("Kindling", "Ember Fury", "Pyromancer")
    "Ice"       = @("Frost Touch", "Deep Freeze", "Absolute Zero")
    "Lightning" = @("Static Charge", "Chain Master", "Tempest")
    "Wind"      = @("Zephyr", "Gale Force", "Tempest Winds")
    "Earth"     = @("Stone Skin", "Tremor", "Tectonic")
}
foreach ($pair in $chains.GetEnumerator()) {
    $chain = $pair.Value
    $first = Shape $chain[0]
    if ($first -notmatch 'Tier = 1' -or $first -notmatch 'Requires = new\[\] \{ "Elemental Flux" \}') { throw "$($pair.Key): '$($chain[0])' must sit on ring 1 and need Elemental Flux alone." }
    $second = Shape $chain[1]
    if ($second -notmatch 'Tier = 2' -or $second -notmatch ('Requires = new\[\] \{ "' + [regex]::Escape($chain[0]) + '" \}')) { throw "$($pair.Key): '$($chain[1])' must sit on ring 2 and need only '$($chain[0])'." }
    $third = Shape $chain[2]
    if ($third -notmatch 'Tier = 3' -or $third -notmatch ('Requires = new\[\] \{ "' + [regex]::Escape($chain[1]) + '" \}')) { throw "$($pair.Key): '$($chain[2])' must sit on ring 3 and need only '$($chain[1])'." }
}
$merge = Shape "Momentum Shift"
if ($merge -notmatch 'Tier = 4' -or $merge -notmatch 'RequiresAny = true') { throw "Momentum Shift is the merge on ring 4 and needs ANY ONE of the masteries." }
foreach ($mastery in @("Pyromancer", "Absolute Zero", "Tempest", "Tempest Winds", "Tectonic")) {
    if ($merge -notmatch ('"' + [regex]::Escape($mastery) + '"')) { throw "Momentum Shift must list the mastery '$mastery' among its options." }
}
if ((Shape "Grand Attunement") -notmatch 'Tier = 5' -or (Shape "Grand Attunement") -notmatch 'Requires = new\[\] \{ "Momentum Shift" \}') { throw "Grand Attunement is ring 5, off Momentum Shift." }
if ((Shape "Primordial Tide") -notmatch 'Tier = 6' -or (Shape "Primordial Tide") -notmatch 'Requires = new\[\] \{ "Grand Attunement" \}') { throw "Primordial Tide is ring 6, off Grand Attunement: the keystone follows it." }

# The machinery behind the shape: explicit tiers lay out the branch, explicit prerequisites
# replace the lattice's, the padding continues the rings, and ONE rule answers "can I take it".
$node = Get-Content -Raw (Join-Path $c "Passives\PassiveNode.cs")
if ($node -notmatch 'public int Tier = -1;' -or $node -notmatch 'public string\[\] Requires;' -or $node -notmatch 'public bool RequiresAny;' -or $node -notmatch 'public bool HasExplicitShape => Tier >= 0;') { throw "PassiveNode needs Tier / Requires / RequiresAny / HasExplicitShape for an explicit shape." }
if ($registry -notmatch 'if \(branch\.Count > 0 && branch\[0\]\.HasExplicitShape\)') { throw "BuildTiers must lay out a branch with an explicit shape by its Tier values." }
if ($registry -notmatch 'if \(node\.Requires != null\)\s*\{\s*return new List<string>\(node\.Requires\);') { throw "GetPrerequisites must honour a node's explicit Requires." }
if ($registry -notmatch 'public static bool PrerequisitesMet\(' -or $registry -notmatch 'if \(node\.RequiresAny\)\s*\{\s*return prerequisites\.Exists\(unlocked\.Contains\);') { throw "PrerequisitesMet must treat RequiresAny as any-one-of." }
if ($registry -notmatch 'minor\.Tier = nextTier\+\+;\s*minor\.Requires = new\[\] \{ previous \};' -or $registry -notmatch 'keystone\.Tier = nextTier;\s*keystone\.Requires = new\[\] \{ previous \};') { throw "PadBranchesTo must continue an explicit shape ring by ring for the path node and the keystone." }
if ($progression -notmatch 'PassiveRegistry\.PrerequisitesMet\(soul\.ActiveSoul, passive, stats\.UnlockedPassives\)') { throw "TryUnlockPassive must ask PrerequisitesMet." }
if ($ui -notmatch 'PassiveRegistry\.PrerequisitesMet\(soul, passive, stats\.UnlockedPassives\)' -or $ui -notmatch 'PassiveRegistry\.PrerequisitesMet\(activeSoul, layout\.Node, stats\.UnlockedPassives\)') { throw "The card's state and the connectors must ask PrerequisitesMet too." }
if ($ui -notmatch 'passive\.RequiresAny \? "Requires ANY ONE of:" : "Requires ALL of:"') { throw "The tooltip must say ANY ONE for a merge." }

# --- 3. The affinity credit is plain Elemental; the old element routes are gone ----------------
foreach ($element in @("Fire", "Ice", "Lightning", "Wind", "Earth")) {
    if ($progression -match ('case "' + $element + '":')) { throw "ProgressionService.AddAffinity still routes '$element': the element nodes carry the Elemental affinity themselves now." }
}
if ($progression -notmatch 'case "Elemental":\s*stats\.ElementalAffinity \+= amount;') { throw "Elemental nodes must accumulate into ElementalAffinity." }

# --- 4. The tree draws the Mage's three routes, no element spokes ------------------------------
$allow = [regex]::Match($ui, 'V1VisibleAffinities\s*=\s*new HashSet<string>\s*\{([\s\S]+?)\};').Groups[1].Value
foreach ($element in @("Fire", "Ice", "Lightning", "Wind", "Earth")) {
    if ($allow -match ('"' + $element + '"')) { throw "The tree's allowlist must not list '$element' as a spoke." }
}
foreach ($route in @("Elemental", "Curse", "Infinity")) {
    if ($allow -notmatch ('"' + $route + '"')) { throw "The tree's allowlist must show the Mage route '$route'." }
}

# --- 5. Hardmode synergies: the nodes still supercharge the active element, by name -----------
foreach ($node in @("Ember Fury", "Pyromancer", "Absolute Zero", "Chain Master", "Tempest", "Gale Force")) {
    if ($proj -notmatch ('HasElementNode\("' + [regex]::Escape($node) + '"\)')) {
        throw "The affinity global should let '$node' supercharge its element."
    }
}
if ($item -notmatch 'HasElementNode\("Tempest Winds"\)') {
    throw "The affinity item global should let 'Tempest Winds' speed Wind projectiles further."
}

Write-Host "Elemental branches source smoke test passed."

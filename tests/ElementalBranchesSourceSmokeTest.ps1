$ErrorActionPreference = "Stop"

# THE MAGE'S TREE HAS THREE ROUTES, AND THE ELEMENTS LIVE INSIDE THE ELEMENTAL ONE.
# Owner, 2026-09-19: "el arbol de pasivas tiene que haber 3 rutas: infinity, elemental y
# curse; en el elemental poner las afinidades de elementos juntos". Until then Fire, Ice,
# Lightning, Wind and Earth were affinity spokes of their own (three real nodes each, padded
# to twenty with filler and a nameless keystone: 160 nodes, 85 of them filler, and the name
# collision that crashed the tree). Now the fifteen element nodes are hand nodes of the
# Elemental affinity, in a fixed order so the lattice reads as a climb, and the Elementalist
# still finds them by name.

$repoRoot = Split-Path -Parent $PSScriptRoot
$c = Join-Path $repoRoot "Content"

$registry = Get-Content -Raw (Join-Path $c "Passives\PassiveRegistry.cs")
$progression = Get-Content -Raw (Join-Path $c "Progression\ProgressionService.cs")
$proj = Get-Content -Raw (Join-Path $c "Globals\ElementalAffinityGlobalProjectile.cs")
$item = Get-Content -Raw (Join-Path $c "Globals\ElementalAffinityGlobalItem.cs")
$ui = Get-Content -Raw (Join-Path $c "UI\PassiveUI.cs")

# --- 1. The Mage list carries exactly three visible routes' affinities plus the hidden Arcane --
$mageBody = [regex]::Match($registry, '(?s)List<PassiveNode> MagePassives =\s*new List<PassiveNode>\(\)\s*\{(.*?)\n\};').Groups[1].Value
if ([string]::IsNullOrEmpty($mageBody)) { throw "Could not read MagePassives." }

$nodes = [regex]::Matches($mageBody, 'new PassiveNode\(\s*"([^"]+)",\s*"(?:[^"\\]|\\.)*",\s*(\d+),\s*"([^"]+)",\s*(\d+)') |
    ForEach-Object { [pscustomobject]@{ Name = $_.Groups[1].Value; Cost = [int]$_.Groups[2].Value; Affinity = $_.Groups[3].Value; Amount = [int]$_.Groups[4].Value } }

$affinities = $nodes | ForEach-Object { $_.Affinity } | Sort-Object -Unique
foreach ($gone in @("Fire", "Ice", "Lightning", "Wind", "Earth")) {
    if ($affinities -contains $gone) { throw "'$gone' must not be an affinity spoke any more: its nodes belong to the Elemental branch." }
}
foreach ($route in @("Elemental", "Curse", "Infinity", "Arcane")) {
    if ($affinities -notcontains $route) { throw "The Mage list should still carry the '$route' affinity." }
}

# --- 2. The Elemental branch: the opener, the fifteen element nodes and the mastery, in order --
$elemental = @($nodes | Where-Object { $_.Affinity -eq "Elemental" } | ForEach-Object { $_.Name })
$expected = @(
    "Elemental Flux",
    "Kindling",
    "Frost Touch", "Static Charge",
    "Zephyr",
    "Stone Skin", "Ember Fury", "Deep Freeze",
    "Momentum Shift",
    "Chain Master",
    "Gale Force",
    "Tremor", "Pyromancer",
    "Absolute Zero",
    "Tempest", "Tempest Winds", "Tectonic",
    "Grand Attunement"
)
if ($elemental.Count -ne 18) { throw "The Elemental branch should have 18 hand nodes (3 core + 15 element), found $($elemental.Count)." }
for ($i = 0; $i -lt $expected.Count; $i++) {
    if ($elemental[$i] -ne $expected[$i]) { throw "Elemental branch order: position $($i + 1) should be '$($expected[$i])', found '$($elemental[$i])' (the lattice is built from list order: 1-1-2-1-3-1-1-1-2-1-3-1 for this branch)." }
}

# The element nodes keep their identity: three per element, in the chain order the
# Elementalist reads by name.
$chains = @{
    "Fire"      = @("Kindling", "Ember Fury", "Pyromancer")
    "Ice"       = @("Frost Touch", "Deep Freeze", "Absolute Zero")
    "Lightning" = @("Static Charge", "Chain Master", "Tempest")
    "Wind"      = @("Zephyr", "Gale Force", "Tempest Winds")
    "Earth"     = @("Stone Skin", "Tremor", "Tectonic")
}
foreach ($pair in $chains.GetEnumerator()) {
    $positions = $pair.Value | ForEach-Object { [array]::IndexOf($elemental, $_) }
    if ($positions -contains -1) { throw "An element node of $($pair.Key) is missing from the Elemental branch." }
    if (-not ($positions[0] -lt $positions[1] -and $positions[1] -lt $positions[2])) { throw "$($pair.Key)'s three nodes must climb in order (first rank before second before mastery)." }
}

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

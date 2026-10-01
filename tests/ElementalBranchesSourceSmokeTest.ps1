$ErrorActionPreference = "Stop"

# THE MAGE'S TREE HAS THREE ROUTES, AND THE ELEMENTAL ONE IS A FAN.
# Owner, 2026-09-19: "el arbol de pasivas tiene que haber 3 rutas: infinity, elemental y
# curse; en el elemental poner las afinidades de elementos juntos", then "despues del Elemental
# Flux esa se divida, 1 para cada elemento". The branch declares its own shape (PassiveNode.Tier /
# Requires / RequiresAny).
#
# ONE ELEMENT (2026-10-01): the owner chose "que el elementalista se especialice solo en un
# elemento", with "fuego agua viento y tierra", chosen by the tree: the chain you feed most IS your
# element. So Flux opens, FOUR chains of FOUR run side by side (each node needs only the one below
# it in ITS element; the fourth crowns the element), Elemental Surge merges them needing ANY ONE
# crown, then Primordial Tide (the Ultimate's node) and the keystone AVATAR. Lightning's chain went
# with its element, Ice's became Water's, the switch's nodes went with the switch, and CATACLYSM
# became AVATAR: RetiredPassives hands their points back.

$repoRoot = Split-Path -Parent $PSScriptRoot
$c = Join-Path $repoRoot "Content"

$registry = Get-Content -Raw (Join-Path $c "Passives\PassiveRegistry.cs")
$progression = Get-Content -Raw (Join-Path $c "Progression\ProgressionService.cs")
$proj = Get-Content -Raw (Join-Path $c "Globals\ElementalAffinityGlobalProjectile.cs")
$item = Get-Content -Raw (Join-Path $c "Globals\ElementalAffinityGlobalItem.cs")
$player = Get-Content -Raw (Join-Path $c "Players\ElementalistPlayer.cs")
$numbers = Get-Content -Raw (Join-Path $c "Progression\ElementalAttunement.cs")
$ui = Get-Content -Raw (Join-Path $c "UI\PassiveUI.cs")

# --- 1. The Mage list carries its routes: Elemental, Curse, Infinity, Shadow (the Necromancer,
#        its own since 2026-09-19) and the hidden Arcane --------------------------------------
$mageBody = [regex]::Match($registry, '(?s)List<PassiveNode> MagePassives =\s*new List<PassiveNode>\(\)\s*\{(.*?)\n\};').Groups[1].Value
if ([string]::IsNullOrEmpty($mageBody)) { throw "Could not read MagePassives." }

$nodes = [regex]::Matches($mageBody, 'new PassiveNode\(\s*"([^"]+)",\s*"(?:[^"\\]|\\.)*",\s*(\d+),\s*"([^"]+)",\s*(\d+)') |
    ForEach-Object { [pscustomobject]@{ Name = $_.Groups[1].Value; Cost = [int]$_.Groups[2].Value; Affinity = $_.Groups[3].Value; Amount = [int]$_.Groups[4].Value } }

$affinities = $nodes | ForEach-Object { $_.Affinity } | Sort-Object -Unique
foreach ($gone in @("Fire", "Ice", "Water", "Lightning", "Wind", "Earth")) {
    if ($affinities -contains $gone) { throw "'$gone' must not be an affinity spoke: its nodes belong to the Elemental branch." }
}
foreach ($route in @("Elemental", "Curse", "Infinity", "Shadow", "Arcane")) {
    if ($affinities -notcontains $route) { throw "The Mage list should still carry the '$route' affinity." }
}

# --- 2. The Elemental branch: Flux, four chains of four side by side, the merge, the summit -----
$elementalNodes = @($nodes | Where-Object { $_.Affinity -eq "Elemental" })
$elemental = @($elementalNodes | ForEach-Object { $_.Name })
$expected = @(
    "Elemental Flux",
    "Kindling", "Ripple", "Zephyr", "Stone Skin",
    "Ember Fury", "Undertow", "Gale Force", "Tremor",
    "Pyromancer", "Frozen Tide", "Tempest Winds", "Tectonic",
    "Wildfire", "Tidecaller", "Eye of the Storm", "Mountain Heart",
    "Elemental Surge",
    "Primordial Tide"
)
if ($elemental.Count -ne 19) { throw "The Elemental branch should have 19 hand nodes (BranchTarget 20 with the keystone), found $($elemental.Count)." }
for ($i = 0; $i -lt $expected.Count; $i++) {
    if ($elemental[$i] -ne $expected[$i]) { throw "Elemental branch order: position $($i + 1) should be '$($expected[$i])', found '$($elemental[$i])'." }
}
# The whole branch is a hundred Elemental affinity, the keystone's 3 with it.
$sum = ($elementalNodes | Measure-Object -Property Amount -Sum).Sum + 3
if ($sum -ne 100) { throw "The Elemental branch grants a hundred affinity in all (the keystone's 3 included), found $sum." }
# The chain's ranks cost 1, 2, 3 and 4.
foreach ($rank in @(@{ R = 0; Cost = 1 }, @{ R = 1; Cost = 2 }, @{ R = 2; Cost = 3 }, @{ R = 3; Cost = 4 })) {
    foreach ($e in 0..3) {
        $node = $elementalNodes[1 + 4 * $rank.R + $e]
        if ($node.Cost -ne $rank.Cost) { throw "'$($node.Name)' is rank $($rank.R + 1) of its chain: it costs $($rank.Cost)." }
    }
}

# The shape, node by node: ring (Tier) and what it needs (Requires). A chain's node needs only
# the node below it in ITS element; the merge needs any one crown.
function Shape($name) {
    # Searched in the Mage list: the Warrior has a "Tremor" of its own (the Guardian node). The
    # initializer may nest one array ({ Tier = 1, Requires = new[] { "..." } }).
    $m = [regex]::Match($mageBody, 'new PassiveNode\(\s*"' + [regex]::Escape($name) + '"[\s\S]*?\)\s*\{((?:[^{}]|\{[^{}]*\})*)\}')
    if (-not $m.Success) { throw "'$name' must declare its shape with { Tier = ..., Requires = ... }." }
    return $m.Groups[1].Value
}
if ((Shape "Elemental Flux") -notmatch 'Tier = 0') { throw "Elemental Flux is ring 0." }
$chains = [ordered]@{
    "Fire"  = @("Kindling", "Ember Fury", "Pyromancer", "Wildfire")
    "Water" = @("Ripple", "Undertow", "Frozen Tide", "Tidecaller")
    "Wind"  = @("Zephyr", "Gale Force", "Tempest Winds", "Eye of the Storm")
    "Earth" = @("Stone Skin", "Tremor", "Tectonic", "Mountain Heart")
}
foreach ($pair in $chains.GetEnumerator()) {
    $chain = $pair.Value
    $first = Shape $chain[0]
    if ($first -notmatch 'Tier = 1' -or $first -notmatch 'Requires = new\[\] \{ "Elemental Flux" \}') { throw "$($pair.Key): '$($chain[0])' must sit on ring 1 and need Elemental Flux alone." }
    for ($k = 1; $k -lt 4; $k++) {
        $shape = Shape $chain[$k]
        if ($shape -notmatch ('Tier = ' + ($k + 1)) -or $shape -notmatch ('Requires = new\[\] \{ "' + [regex]::Escape($chain[$k - 1]) + '" \}')) {
            throw "$($pair.Key): '$($chain[$k])' must sit on ring $($k + 1) and need only '$($chain[$k - 1])'."
        }
    }
    # The same chain is the one ElementalAttunement reads your element from.
    if ($numbers -notmatch [regex]::Escape('new[] { "' + ($chain -join '", "') + '" }')) { throw "ElementalAttunement.Chains must list the $($pair.Key) chain as the tree has it." }
}
$merge = Shape "Elemental Surge"
if ($merge -notmatch 'Tier = 5' -or $merge -notmatch 'RequiresAny = true') { throw "Elemental Surge is the merge on ring 5 and needs ANY ONE of the crowns." }
foreach ($crown in @("Wildfire", "Tidecaller", "Eye of the Storm", "Mountain Heart")) {
    if ($merge -notmatch ('"' + [regex]::Escape($crown) + '"')) { throw "Elemental Surge must list the crown '$crown' among its options." }
}
if ((Shape "Primordial Tide") -notmatch 'Tier = 6' -or (Shape "Primordial Tide") -notmatch 'Requires = new\[\] \{ "Elemental Surge" \}') { throw "Primordial Tide is ring 6, off Elemental Surge: the keystone follows it." }

# The ring-1 cards tell a Mage that this chain IS the element.
foreach ($pair in @(@{ N = "Kindling"; E = "FIRE" }, @{ N = "Ripple"; E = "WATER" }, @{ N = "Zephyr"; E = "WIND" }, @{ N = "Stone Skin"; E = "EARTH" })) {
    $card = [regex]::Match($mageBody, 'new PassiveNode\(\s*"' + [regex]::Escape($pair.N) + '",\s*"([^"]+)"').Groups[1].Value
    if ($card -notmatch "an Elementalist's element is the chain fed most: this one is $($pair.E)") { throw "'$($pair.N)' must say its chain is $($pair.E): an Elementalist's element is the chain fed most." }
}

# --- 3. What went, and gave its points back --------------------------------------------------------
$retired = [regex]::Match($registry, 'public static readonly Dictionary<string, int> RetiredPassives =\s*new Dictionary<string, int>\s*\{([\s\S]+?)\};').Groups[1].Value
foreach ($pair in @(@{ N = "Static Charge"; C = 1 }, @{ N = "Chain Master"; C = 2 }, @{ N = "Tempest"; C = 3 },
                    @{ N = "Frost Touch"; C = 1 }, @{ N = "Deep Freeze"; C = 2 }, @{ N = "Absolute Zero"; C = 3 },
                    @{ N = "Momentum Shift"; C = 3 }, @{ N = "Grand Attunement"; C = 4 }, @{ N = "Cataclysm"; C = 6 })) {
    if ($retired -notmatch ('\["' + [regex]::Escape($pair.N) + '"\] = ' + $pair.C + ',')) { throw "RetiredPassives must hand back '$($pair.N)' at the $($pair.C) it cost." }
    if ($mageBody -match ('new PassiveNode\(\s*"' + [regex]::Escape($pair.N) + '"')) { throw "'$($pair.N)' is retired: it must not be in the tree any more." }
}
$rewritten = [regex]::Match($registry, 'RewrittenKeystones =\s*new Dictionary<string, \(string Predecessor, int OldCost\)>\s*\{([\s\S]+?)\};').Groups[1].Value
if ($rewritten -match '\["Cataclysm"\]') { throw "Cataclysm is retired (6 points back), not a rewritten keystone any more." }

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

# --- 4. The affinity credit is plain Elemental; the old element routes are gone ----------------
foreach ($element in @("Fire", "Ice", "Water", "Lightning", "Wind", "Earth")) {
    if ($progression -match ('case "' + $element + '":')) { throw "ProgressionService.AddAffinity still routes '$element': the element nodes carry the Elemental affinity themselves." }
}
if ($progression -notmatch 'case "Elemental":\s*stats\.ElementalAffinity \+= amount;') { throw "Elemental nodes must accumulate into ElementalAffinity." }

# --- 5. The tree draws the Mage's three routes, no element spokes ------------------------------
$allow = [regex]::Match($ui, 'V1VisibleAffinities\s*=\s*new HashSet<string>\s*\{([\s\S]+?)\};').Groups[1].Value
foreach ($element in @("Fire", "Ice", "Water", "Lightning", "Wind", "Earth")) {
    if ($allow -match ('"' + $element + '"')) { throw "The tree's allowlist must not list '$element' as a spoke." }
}
foreach ($route in @("Elemental", "Curse", "Infinity")) {
    if ($allow -notmatch ('"' + $route + '"')) { throw "The tree's allowlist must show the Mage route '$route'." }
}

# --- 6. The nodes sharpen your element, read by name -----------------------------------------------
# The element on every hit and the infusion's blow are the global's (since the infusion took the
# Ultimate's place, 2026-10-01, the masteries sharpen the infusion there); what you carry is the
# player's.
foreach ($node in @("Ember Fury", "Pyromancer", "Wildfire", "Undertow", "Frozen Tide", "Gale Force", "Tremor", "Tectonic", "Mountain Heart", "Tempest Winds")) {
    if ($proj -notmatch ('HasElementNode\("' + [regex]::Escape($node) + '"\)')) {
        throw "The affinity global should let '$node' sharpen its element."
    }
}
foreach ($node in @("Tidecaller", "Eye of the Storm", "Mountain Heart", "Elemental Surge", "Elemental Flux", "Primordial Tide")) {
    if ($player -notmatch ('HasElementNode\("' + [regex]::Escape($node) + '"\)')) {
        throw "ElementalistPlayer should read '$node'."
    }
}
if ($item -notmatch 'HasElementNode\("Tempest Winds"\)') {
    throw "The affinity item global should let 'Tempest Winds' speed Wind projectiles further."
}

Write-Host "Elemental branches source smoke test passed."

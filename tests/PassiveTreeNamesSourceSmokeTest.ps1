$ErrorActionPreference = "Stop"

# EVERY NODE NAME IN A SOUL'S TREE IS UNIQUE -- generated path nodes included (2026-09-19).
# PassiveRegistry pads each affinity branch to BranchTarget with generated "<affinity> <title>"
# nodes. The title list had fourteen entries and the Mage's element spokes (three hand nodes
# each) needed sixteen, so the names wrapped: "Fire Adept" twice, "Fire Focus" twice.
# PassiveUI.DrawTree built a dictionary by name and threw; an exception in an interface layer
# aborts the rest of the interface, cursor included -- every Mage saw an empty tree and no
# mouse ("i cannot spend passive points, the mouse disappears when i try", Workshop, 2026-09-18;
# reproduced by the owner on 2026-09-19). This test REPLAYS the padding from the source and
# fails on any duplicate, so a hand-authored collision or a short title list never reaches a
# player again; it also pins the two defenses (a tolerant dictionary, a guarded draw).

$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    return Get-Content -Raw $path
}

$registry = Read-File (Join-Path $repoRoot "Content\Passives\PassiveRegistry.cs")
$passiveUi = Read-File (Join-Path $repoRoot "Content\UI\PassiveUI.cs")
$eterniaUi = Read-File (Join-Path $repoRoot "Content\UI\EterniaUI.cs")

# --- 1. The generator's own pieces ---------------------------------------------------------------
$target = [int][regex]::Match($registry, 'public const int BranchTarget = (\d+);').Groups[1].Value
if ($target -le 0) { throw "BranchTarget not found." }

$titlesBlock = [regex]::Match($registry, 'MasteryTitles =\s*\{([^}]*)\}').Groups[1].Value
$titles = [regex]::Matches($titlesBlock, '"([^"]+)"') | ForEach-Object { $_.Groups[1].Value }
if ($titles.Count -lt 18) { throw "MasteryTitles needs at least 18 titles (a branch with one hand node takes BranchTarget - 2 = 18 path nodes); found $($titles.Count)." }
if (($titles | Sort-Object -Unique).Count -ne $titles.Count) { throw "MasteryTitles repeats a title." }

if ($registry -notmatch 'public static string PathNodeName\(string affinity, int step\)') { throw "The path-node name must come from PathNodeName(affinity, step)." }
if ($registry -notmatch 'int lap = step / MasteryTitles\.Length;' -or $registry -notmatch 'new string\(''I'', lap \+ 1\)') { throw "PathNodeName must add a numeral once the titles wrap, so generated names can never collide." }
if ($registry -notmatch 'string name = PathNodeName\(affinity, step\);') { throw "PadBranchesTo must name its path nodes through PathNodeName." }

$keystones = @{}
$keystoneBlock = [regex]::Match($registry, 'public static string KeystoneName\(string affinity\)([\s\S]+?)\n        \}').Groups[1].Value
foreach ($m in [regex]::Matches($keystoneBlock, '"([^"]+)" => "([^"]+)"')) { $keystones[$m.Groups[1].Value] = $m.Groups[2].Value }
if ($keystones.Count -lt 10) { throw "KeystoneName should map every affinity (found $($keystones.Count))." }

function Path-NodeName($affinity, $step) {
    $title = $titles[$step % $titles.Count]
    $lap = [math]::Floor($step / $titles.Count)
    if ($lap -eq 0) { return "$affinity $title" }
    return "$affinity $title " + ("I" * ($lap + 1))
}

# --- 2. Replay the padding for every soul and demand unique names --------------------------------
foreach ($soul in @("Warrior", "Ranger", "Mage", "Summoner")) {
    $body = [regex]::Match($registry, "(?s)List<PassiveNode> ${soul}Passives =\s*new List<PassiveNode>\(\)\s*\{(.*?)\n\};").Groups[1].Value
    if ([string]::IsNullOrEmpty($body)) { throw "Could not read the ${soul}Passives list." }

    $hand = [regex]::Matches($body, 'new PassiveNode\(\s*"([^"]+)",\s*"(?:[^"\\]|\\.)*",\s*(\d+),\s*"([^"]+)"') |
        ForEach-Object { [pscustomobject]@{ Name = $_.Groups[1].Value; Cost = [int]$_.Groups[2].Value; Affinity = $_.Groups[3].Value } }
    if ($hand.Count -eq 0) { throw "No hand-authored nodes parsed for $soul." }

    $names = @{}
    foreach ($node in $hand) {
        if ($names.ContainsKey($node.Name)) { throw "${soul}: the hand-authored node '$($node.Name)' is defined twice." }
        $names[$node.Name] = "hand ($($node.Affinity))"
    }

    $order = @()
    foreach ($node in $hand) { if ($order -notcontains $node.Affinity) { $order += $node.Affinity } }

    foreach ($affinity in $order) {
        $have = @($hand | Where-Object { $_.Affinity -eq $affinity }).Count
        for ($i = $have; $i -lt $target - 1; $i++) {
            $name = Path-NodeName $affinity ($i - $have)
            if ($names.ContainsKey($name)) { throw "${soul}: the generated path node '$name' collides with a $($names[$name]) node." }
            $names[$name] = "path ($affinity)"
        }
        # KeystoneName falls back to "<affinity> Keystone" for the Mage's element spokes.
        $keystone = if ($keystones.ContainsKey($affinity)) { $keystones[$affinity] } else { "$affinity Keystone" }
        if ($names.ContainsKey($keystone)) { throw "${soul}: the keystone '$keystone' collides with a $($names[$keystone]) node." }
        $names[$keystone] = "keystone ($affinity)"
    }
}

# --- 3. The defenses: the tree survives a data fault, and a fault never takes the cursor ---------
if ($passiveUi -match 'layouts\.ToDictionary\(') { throw "PassiveUI must not build the name dictionary with ToDictionary: a duplicate name threw and killed the whole interface." }
if ($passiveUi -notmatch 'byName\.TryAdd\(layout\.Node\.Name, layout\);') { throw "PassiveUI builds byName tolerantly (TryAdd: the first layout wins)." }
if ($eterniaUi -notmatch 'public static bool GuardedDraw\(string layer, Func<bool> draw\)' -or $eterniaUi -notmatch 'reportedDrawFaults\.Add\(layer\)') { throw "EterniaUI.GuardedDraw must catch a page's exception and report it once." }
foreach ($page in @('Passive UI', 'Stats UI', 'Boss Codex', 'Soul UI')) {
    $file = switch ($page) { 'Passive UI' { "PassiveUI.cs" } 'Stats UI' { "StatsUI.cs" } 'Boss Codex' { "BossLogUI.cs" } 'Soul UI' { "SoulUISystem.cs" } }
    $content = Read-File (Join-Path $repoRoot "Content\UI\$file")
    if ($content -notmatch ('EterniaUI\.GuardedDraw\("' + [regex]::Escape($page) + '"')) { throw "The $page layer must draw through EterniaUI.GuardedDraw." }
}

Write-Host "Passive tree names source smoke test passed."

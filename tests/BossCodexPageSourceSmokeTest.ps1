# THE BOSS CODEX'S PAGE (D-074, 2026-12-23). It was a list to scroll with the boss's map icon blown
# up on a card; now it is a road with every boss in sight and, beside it, the boss itself in its
# own land, how to call it, what it opens and how much it raises the level cap.
#
# What breaks in silence, and this watches:
#  - a boss added to the Codex without its call, its scene or its cap: the page would show "???",
#    a bare first frame or "+0" and nobody would notice until a player did;
#  - a road with one row more than fits: the names under the stones disappear;
#  - drops this world cannot give (the Codex promised Normal's loose loot in Expert until today).

$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-File($rel) {
    $p = Join-Path $repoRoot $rel
    if (-not (Test-Path $p)) { throw "Missing expected file: $rel" }
    return (Get-Content -Raw $p) -replace "`r`n", "`n"
}

$codex = Read-File "Content\Progression\BossCodex.cs"
$guide = Read-File "Content\Progression\BossGuide.cs"
$rules = Read-File "Content\Progression\LevelCapRules.cs"
$loot = Read-File "Content\Progression\BossLoot.cs"
$scene = Read-File "Content\UI\BossScene.cs"
$road = Read-File "Content\UI\BossRoad.cs"
$page = Read-File "Content\UI\BossLogUI.cs"
$eterniaUI = Read-File "Content\UI\EterniaUI.cs"

# --- Every boss of the Codex is known to the guide, the scene and the level caps ---------------

$entries = [regex]::Matches($codex, 'new BossCodexEntry\(\s*(-1|NPCID\.\w+|ModContent\.NPCType<\w+>\(\)|\w+),\s*"([^"]+)",\s*(true|false)')
if ($entries.Count -lt 21) { throw "Expected the Codex's 21 entries, read $($entries.Count): the test no longer understands BossCodex.cs." }

$capNames = @([regex]::Matches($rules, 'new Boss\("([^"]+)", "[^"]+", (\d+), (?:true|false)\)') | ForEach-Object { $_.Groups[1].Value })
if ($capNames.Count -lt 19) { throw "Expected the 19 bosses of LevelCapRules, read $($capNames.Count)." }

$gate = -1
$usedCaps = @{}

for ($i = 0; $i -lt $entries.Count; $i++) {
    $id = $entries[$i].Groups[1].Value
    $name = $entries[$i].Groups[2].Value

    if ($id -eq "-1") { continue }

    if ($id -like "NPCID.*") {
        if ($guide -notmatch "case $([regex]::Escape($id)): return new Call\(") { throw "$name has no call in BossGuide.CallOf: the page would say ???." }
        if ($scene -notmatch "case $([regex]::Escape($id)):") { throw "$name has no scene in BossScene.Compose." }
    }
    else {
        $type = [regex]::Match($name, '\d+').Value
        if ($guide -notmatch "entry\.Id == ModContent\.NPCType<Prototype$type>\(\)") { throw "$name has no call in BossGuide.CallOf." }
        if ($scene -notmatch "id == ModContent\.NPCType<Prototype$type>\(\)") { throw "$name has no scene in BossScene.Compose." }
    }

    # The guide finds a boss's cap by its name, whole, in the first rule that has it (FindByName).
    $cap = -1
    for ($c = 0; $c -lt $capNames.Count -and $cap -lt 0; $c++) {
        if ($capNames[$c].IndexOf($name, [StringComparison]::OrdinalIgnoreCase) -ge 0) { $cap = $c }
    }
    if ($cap -lt 0) { throw "$name is not in LevelCapRules.Bosses by that name: its card would say +0." }
    $usedCaps[$cap] = 1 + [int]$usedCaps[$cap]

    if ($id -eq "NPCID.WallofFlesh") { $gate = $i }
}

if ($usedCaps.Count -ne $capNames.Count) { throw "Every boss that raises the cap must be on the road: $($usedCaps.Count) of $($capNames.Count) are." }
if (@($usedCaps.Values | Where-Object { $_ -gt 1 }).Count -ne 1) { throw "Only the Eater of Worlds and the Brain of Cthulhu share a level cap step; two other names now find the same one." }

if ($guide -notmatch 'LevelCapRules\.Bosses\[cap\]\.Step' -or $guide -notmatch 'LevelCapRules\.PromotionLevel') {
    throw "The guide's numbers must come from LevelCapRules, not be written again."
}

# --- The road fits with its names --------------------------------------------------------------

$columns = [int][regex]::Match($road, 'private const int Columns = (\d+);').Groups[1].Value
$pageHeight = [int][regex]::Match($eterniaUI, 'HubPageHeight = (\d+);').Groups[1].Value
$needed = [int][regex]::Match($road, 'public static bool NamesFit => pitch >= (\d+);').Groups[1].Value
if ($gate -lt 1 -or $columns -lt 1 -or $pageHeight -lt 1 -or $needed -lt 1) { throw "The test no longer understands the road's measures." }

# BossLogUI.Draw's content (68 above, 18 below), DrawJourney's road (68 less), BossRoad.Place's rows.
$height = $pageHeight - 68 - 18 - 68
$gateHeight = [Math]::Min(92, [Math]::Max(60, [Math]::Floor($height / 5)))
$rows = [Math]::Ceiling($gate / $columns) + [Math]::Ceiling(($entries.Count - $gate - 1) / $columns)
$pitch = [Math]::Floor(($height - $gateHeight - 6) / $rows)
if ($pitch -lt $needed) { throw "The road has $rows rows at $pitch px: under $needed the names vanish at the page's own size." }

# --- The scene and the road stay inside their frames, on the interface's own batch ---------------

foreach ($pair in @(@("BossScene", $scene), @("BossRoad", $road))) {
    if ($pair[1] -match 'ScissorRectangle|spriteBatch\.(End|Begin)\(') { throw "$($pair[0]) must cut with EterniaUI.DrawClipped, not end the interface's sprite batch." }
    if ($pair[1] -notmatch 'EterniaUI\.DrawClipped\(') { throw "$($pair[0]) must cut its pictures at its frame." }
}

# Terraria's pictures are taken from the running game; a copy in the mod would be Re-Logic's art.
if ($scene -notmatch 'TextureAssets\.MapBGs\[' -or $scene -notmatch 'Main\.instance\.LoadNPC\(type\)' -or $scene -notmatch 'Images/UI/Bestiary/NPCs/NPC_') {
    throw "The scene must take its lands and bosses from the running game."
}

# A boss you have not beaten is only a shadow.
if ($scene -notmatch 'else if \(!known\)' -or $page -notmatch 'BossScene\.Draw\(spriteBatch, scene, entry, defeated,') {
    throw "A boss the player has not beaten must be drawn as a shadow."
}

# The mod's textures must not outlive it.
if ($page -notmatch 'BossScene\.Forget\(\);' -or $scene -notmatch 'portraits\.Clear\(\);') { throw "Unload must forget the scene's pictures." }

# --- The next boss -----------------------------------------------------------------------------

if ($page -notmatch 'BossGuide\.NextEntry\(fallen, WorldGen\.crimson\)' -or $page -notmatch 'Select\(next >= 0 \? next :') {
    throw "The Codex must open on the next boss that raises this world's level cap."
}
if ($guide -notmatch 'crimson \? NPCID\.EaterofWorldsHead : NPCID\.BrainofCthulhu' -or $guide -notmatch 'NextEntry[\s\S]{0,400}LivesHere\(i, crimson\)') {
    throw "The next boss must be the one this world has: never the Brain in a Corruption world."
}

# The Eater and the Brain are ONE boss (the owner, 2026-12-23: "cuentalos como uno"): a world has
# only one of them, so counting both left the Codex at 19 of 20 for ever.
if ($guide -notmatch 'public static int TwinOf\(int entryIndex\)' -or
    $page -notmatch 'bool second = twin >= 0 && twin < i;' -or
    $page -notmatch 'if \(entries\[i\]\.IsMystery \|\| second\)' -or
    $page -notmatch 'int total = beforeAll \+ afterAll;') {
    throw "The Eater of Worlds and the Brain of Cthulhu must count as one boss."
}

# --- The drops: what this world can give, and what the bag holds --------------------------------

if ($loot -notmatch 'CanShowItemDropInUI\(\)' -or $loot -notmatch 'CanDropHere\(info\)') { throw "The Codex must list only what can drop at this world's difficulty." }
if ($loot -notmatch 'ItemID\.Sets\.BossBag\[' -or $loot -notmatch 'GetRulesForItemID\(') { throw "The Codex must open the treasure bag: in Expert the loot is inside it." }
if ($page -notmatch '\$"\{selectedEntry\}\|\{Main\.GameMode\}\|\{WorldGen\.crimson\}"') { throw "The drops must be read again when the boss or the world changes." }

Write-Host "Boss Codex page smoke test passed ($($entries.Count) bosses, $rows rows at $pitch px)."

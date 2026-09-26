$ErrorActionPreference = "Stop"

# The live, in-game-resolving localization file is the ROOT en-US.hjson (tModLoader-managed),
# and its texts live under Mods.ETERNIA.*: tModLoader names the mod after its source FOLDER,
# spelled exactly (ModSources/ETERNIA), and looks every text up by that exact name -- text keys
# are case-sensitive. Up to 0.4 the folder was spelled "Eternia" (tML's log: "Construyendo:
# Eternia") and the file said Mods.Eternia; from 0.5 (2026-09-23) the folder, and so the mod, is
# "ETERNIA", and every text of the file stopped showing -- no tooltips, the items named after
# their classes, the buffs blank -- until 2026-09-25, when the owner found the Starwell Charm
# with no description. Finding the MOD by name ignores case (assets, saves); a text key does not,
# and neither does an item tag: [i:ETERNIA/Item], never [i:Eternia/Item].
#
# Localization/en-US_Mods.ETERNIA.hjson is where tML writes whatever keys the root file is
# missing (blank tooltips, labels made from class names). It stays EMPTY: a key there is a text
# the root file lacks, and a duplicate once the root carries it.
#
# The test also guards the LIVE file against the localization regressions we hit before:
#   - self-referential Description/Tooltip values (value equal to its own key),
#   - auto-generated double-spaced labels (e.g. "Toggle Soul U I"),
#   - the no-Soul penalty debuff losing its intended English name.

$repoRoot = Split-Path -Parent $PSScriptRoot
$livePath = Join-Path $repoRoot "en-US.hjson"

if (!(Test-Path $livePath)) {
    throw "Live localization file missing: $livePath"
}

$content = Get-Content -Raw $livePath

# 1. No self-referential Description/Tooltip (value equals a Mods.* key path).
if ($content -match "(?m)(Description|Tooltip)\s*:\s*Mods\.[A-Za-z0-9_.]+\s*$") {
    throw "Live localization contains a self-referential Description/Tooltip pointing at its own key."
}

# 2. No auto-generated double-spaced labels.
if ($content -match "  U I|Toggle  |Class  Skill|Change  Note|Elemental  Ultimate|Cursed  Burst") {
    throw "Live localization contains auto-generated double-spaced labels."
}

# 3. The no-Soul penalty debuff keeps its intended English name.
if ($content -notmatch "(?ms)\bSoulLessDebuff:\s*\{[^}]*DisplayName:\s*Lost Soul") {
    throw "SoulLessDebuff should display as 'Lost Soul'."
}

# 4. The texts sit under the mod's exact name, and the folder keeps that name.
if ($content -cnotmatch '\AMods:\s*\{\s*\r?\n\tETERNIA:\s*\{') {
    throw "en-US.hjson must open with Mods: { ETERNIA: { -- tML finds the texts by the mod's exact name (the folder's)."
}
if ($content -cmatch '(?m)^\t(?!ETERNIA:)[A-Za-z]+:\s*\{') {
    throw "en-US.hjson has a second mod block beside ETERNIA (a wrong-case Eternia: is never read)."
}
$folder = Split-Path -Leaf $repoRoot
if ($folder -ieq 'ETERNIA' -and $folder -cne 'ETERNIA') {
    throw "The mod's folder is spelled '$folder': tML names the mod after it, and every text of en-US.hjson (Mods.ETERNIA) would go blank. Spell the folder ETERNIA."
}

# 5. Item tags name the mod exactly, in the texts and in the code's fallbacks.
if ($content -cmatch '\[i:(?!ETERNIA/)[A-Za-z]+/') {
    throw "An item tag in en-US.hjson names the mod in the wrong case: [i:ETERNIA/Item] (a tag finds the item by its exact full name)."
}
foreach ($file in Get-ChildItem -Path (Join-Path $repoRoot "Content") -Recurse -Filter *.cs) {
    $code = Get-Content -Raw $file.FullName
    if ($code -cmatch '\[i:Eternia/|"Mods\.Eternia\.') {
        throw "$($file.Name) names the mod as 'Eternia' in an item tag or a text key: the mod is ETERNIA (or use Mod.Name)."
    }
}

# 6. The file tML fills with what the root lacks stays empty.
$retiredPath = Join-Path $repoRoot "Localization\en-US_Mods.ETERNIA.hjson"
if (Test-Path $retiredPath) {
    $retired = @(Get-Content $retiredPath | Where-Object { $_ -match '\S' -and $_ -notmatch '^\s*(//|#)' })
    if ($retired.Count -gt 0) {
        throw "tML wrote keys into Localization/en-US_Mods.ETERNIA.hjson (first: '$($retired[0].Trim())'): en-US.hjson is missing them. Give them their texts in en-US.hjson under Mods.ETERNIA and empty that file."
    }
}

# 7. Every armour piece says what it gives. The game shows only its defense; the piece's own
#    bonuses reach the player through its tooltip alone. Nine pieces (Everflow, Ironknuckle,
#    Wardplate) said nothing until 2026-09-26 -- the owner's "no te dice que hace", on armour.
$armorDir = Join-Path $repoRoot "Content\Items\Armor"
$pieces = 0
foreach ($file in Get-ChildItem -Path $armorDir -Filter *.cs) {
    $code = Get-Content -Raw $file.FullName
    foreach ($m in [regex]::Matches($code, 'public class (\w+)\s*:\s*(?:Warrior|Mage|Ranger|Summoner|SoulMetal)Armor\b')) {
        $name = $m.Groups[1].Value
        $pieces++
        $block = [regex]::Match($content, "(?ms)^\t\t\t$name`:\s*\{\s*\r?\n(.*?)^\t\t\t\}").Groups[1].Value
        $tooltip = [regex]::Match($block, '(?m)^\s*Tooltip:[ \t]*(.*?)\s*$').Groups[1].Value
        if (-not $block) { $tooltip = [regex]::Match($content, "(?m)^\t\t\t$name\.Tooltip:[ \t]*(.*?)\s*$").Groups[1].Value }
        if (-not $tooltip -or $tooltip -eq '""') { throw "$name (armour) has no tooltip in en-US.hjson: write what the piece gives (its UpdateEquip)." }
    }
}
if ($pieces -lt 100) { throw "Only $pieces armour pieces found: the armour classes moved (the rule reads Content\Items\Armor)." }

Write-Host "Localization integrity source smoke test passed."

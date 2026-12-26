$ErrorActionPreference = "Stop"

# D-081 (2026-12-25): a rarity is recognised by its SHAPE, not only by its colour. Before, the seven
# were one ring of tinted copies and one title card, in seven colours.
#
#   1. each rarity has its own aura and, for bosses, its own scene on the screen;
#   2. the scene leaves the fight to be seen: the Nightmare's dimness goes with its name;
#   3. of several bosses arriving together, the rarest has the screen, and only near the player;
#   4. nothing of it runs on a server, and nothing of it is random between machines;
#   5. the odds it prints are read from the table that rolls them.

$repoRoot = Split-Path -Parent $PSScriptRoot
function Read-Code([string]$path) { (Get-Content -Raw (Join-Path $repoRoot $path)) -replace "`r`n", "`n" }

$aura = Read-Code "Content\Rarities\RarityAura.cs"
$scenes = Read-Code "Content\Rarities\BossRarityScenes.cs"
$banner = Read-Code "Content\UI\BossRarityBannerUI.cs"
$global = Read-Code "Content\Globals\EterniaGlobalNPC.cs"
$title = Read-Code "Content\UI\PrototypeTitleUI.cs"

foreach ($tier in @("Rare", "SuperRare", "Legendary", "Mythic", "Ancient", "Nightmare")) {
    if ($scenes -notmatch "case RarityLook\.${tier}:\s*\n\s*$tier\(spriteBatch, shot, look\);") {
        throw "A $tier boss should arrive with a scene of its own."
    }
    if ($aura -notmatch "RarityLook\.$tier") {
        throw "The $tier rarity should have a mark of its own around the body."
    }
}

if ($scenes -notmatch 'shot\.After < 0 \? 0\.42f \* shot\.Rise : 0\.42f \* \(1f - shot\.Since\(4, 40f\)\)') {
    throw "The Nightmare may only dim the middle of the screen until its name lands: the boss is already hitting."
}

if ($banner -notmatch 'if \(playing && rarity <= tier\)' -or $banner -notmatch '> Reach\)') {
    throw "The rarest of several bosses should have the screen, and a boss far away should not take it."
}

if ($banner -notmatch 'Main\.dedServ') {
    throw "The arrival screen must not run on a server."
}

if ($scenes -match "Main\.rand") {
    throw "A scene is a function of its tick: dice would make it flicker."
}

if ($global -notmatch 'OneBossIn\(rarity\)' -or $global -notmatch 'foreach \(EnemyRarityProfile profile in BossProfiles\)') {
    throw "The odds under the name must come from BossProfiles, not from a number written by hand."
}

# The Prototype writes its own name at the end of its entrance (D-071): never both.
if ($global -notmatch 'prototype\.TicksToTitle' -or $title -notmatch 'BossRarityBannerUI\.Announces\(npc\)') {
    throw "A rare Prototype's rarity should land on its own entrance's tick and replace its title."
}

foreach ($sheet in @("Marks", "Star", "Seal", "Halo", "Shards", "Slabs", "Tablet", "Eye", "GreatEye")) {
    if (-not (Test-Path (Join-Path $repoRoot "Content\Rarities\Rarity$sheet.png"))) {
        throw "Content/Rarities/Rarity$sheet.png is missing: run node tools/gen_rarity.js."
    }
}

Write-Host "Rarity looks source smoke test passed."

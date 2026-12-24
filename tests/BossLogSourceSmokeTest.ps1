$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-File($rel) {
    $p = Join-Path $repoRoot $rel
    if (-not (Test-Path $p)) { throw "Missing expected file: $rel" }
    return Get-Content -Raw $p
}

$codex = Read-File "Content\Progression\BossCodex.cs"
$player = Read-File "Content\Players\BossLogPlayer.cs"
$global = Read-File "Content\Globals\BossLogGlobalNPC.cs"
$ui = Read-File "Content\UI\BossLogUI.cs"
$loot = Read-File "Content\Progression\BossLoot.cs"
$keybinds = Read-File "Content\Systems\EterniaKeybinds.cs"

# --- The codex: a curated, ordered boss list, with completion detection ------

if ($codex -notmatch "WallofFlesh" -or $codex -notmatch "MoonLordCore") {
    throw "BossCodex should span the whole ladder (Wall of Flesh through Moon Lord)."
}

# Multi-part fights must list every piece so a kill only logs when the LAST one falls.
if ($codex -notmatch "EaterofWorldsHead" -or $codex -notmatch "EaterofWorldsBody") {
    throw "BossCodex should list worm segments so partial deaths don't count as a kill."
}

if ($codex -notmatch "Retinazer" -or $codex -notmatch "Spazmatism") {
    throw "BossCodex should group both Twins so the fight completes only when both are dead."
}

if ($codex -notmatch "TryResolveCompletion" -or
    $codex -notmatch "other\.active" -or
    $codex -notmatch "return false") {
    throw "BossCodex completion should require no other piece of the fight to still be active."
}

# The dangling Eternia final boss is present as a locked mystery.
if ($codex -notmatch "IsMystery" -or $codex -notmatch "not yet risen") {
    throw "BossCodex should tease the not-yet-existing Eternia final boss as a locked entry."
}

# --- The record: kills, best time, highest rarity, persisted -----------------

foreach ($field in @("Kills", "BestKillTicks", "HighestRarity")) {
    if ($player -notmatch $field) {
        throw "BossLogPlayer should track $field."
    }
}

# Best time keeps the FASTEST, rarity keeps the HIGHEST.
if ($player -notmatch "durationTicks\s*<\s*record\.BestKillTicks") {
    throw "BossLogPlayer should keep the fastest clear, not overwrite with the latest."
}

if ($player -notmatch "rarity\s*>\s*record\.HighestRarity") {
    throw "BossLogPlayer should keep the highest rarity ever faced."
}

if ($player -notmatch "SaveData" -or $player -notmatch "LoadData" -or $player -notmatch "BossLogIds") {
    throw "BossLogPlayer should persist the log with the character."
}

# --- The recorder: times the fight, reads the rarity, singleplayer-scoped ----

if ($global -notmatch "GameUpdateCount") {
    throw "BossLogGlobalNPC should time the fight from spawn to kill."
}

if ($global -notmatch "GetGlobalNPC<EterniaGlobalNPC>\(\)\.rarity") {
    throw "BossLogGlobalNPC should read the boss's rolled rarity from EterniaGlobalNPC."
}

if ($global -notmatch "TryResolveCompletion") {
    throw "BossLogGlobalNPC should only log a completed fight."
}

# A dedicated server has no local player and no codex: OnKill runs there online, so the entry
# travels to every player who fought (2026-09-13; it used to bail out and credit nobody).
if ($global -match "if \(Main\.dedServ\)\s*\{\s*return;") {
    throw "BossLogGlobalNPC must not bail on a dedicated server; it has to send the record to the players instead."
}
if ($global -notmatch "NetmodeID\.Server" -or $global -notmatch "EterniaMessageType\.BossLogRecord" -or $global -notmatch "npc\.playerInteraction\[i\]") {
    throw "On a server BossLogGlobalNPC should send a BossLogRecord to every player who fought the boss."
}

# --- The UI: a page reached from the hub -------------------------------------
# The Codex no longer owns a keybind; it is a page of the Eternia menu, opened by its tab.

if ($keybinds -notmatch "ToggleEterniaMenu") {
    throw "The hub keybind should exist -- it is now the only way in to the Codex."
}

$hub = Read-File "Content\UI\EterniaHubUI.cs"

if ($hub -notmatch "MajorPanel\.Bosses" -or $hub -notmatch "BossLogUI\.Visible") {
    throw "The hub should expose the Boss Codex as one of its pages."
}

if ($ui -notmatch "ScrollWheel") {
    throw "BossLogUI should scroll the drops (a treasure bag can hold more than fits)."
}

foreach ($shown in @("Kills", "best", "Not defeated", "RarityName")) {
    if ($ui -notmatch $shown) {
        throw "BossLogUI should surface '$shown'."
    }
}

# --- Interactive + visual master/detail codex --------------------------------

# The road (D-074, 2026-12-23): every boss in sight at once, so there is nothing to filter. It
# replaced the scrolling list and its All / Pre-HM / Hardmode / Defeated tabs.
if ($ui -notmatch "BossRoad\.Draw\(" -or $ui -match "enum Filter") {
    throw "BossLogUI should show every boss on one road, without filters."
}

# Clickable stones that drive a selection.
if ($ui -notmatch "BossRoad\.Under\(mouse\)" -or $ui -notmatch "selectedEntry" -or $ui -notmatch "mouseLeftRelease") {
    throw "The road's stones should be clickable and select a boss."
}

# The boss's map face on its stone, and the boss itself in its land on the card.
if ($ui -notmatch "BossHeadTextures" -or $ui -notmatch "BossScene\.Draw\(") {
    throw "BossLogUI should show each boss's face on the road and the boss itself on its card."
}

# A detail card and an overall progress bar.
if ($ui -notmatch "DrawDetail" -or $ui -notmatch "DrawStatTile") {
    throw "BossLogUI should show a detail card with stat tiles for the selected boss."
}

if ($ui -notmatch "DrawProgressBar") {
    throw "BossLogUI should show overall boss-completion progress."
}

# Real drops + drop rates, pulled from the game's drop database (works for modded bosses too).
if ($ui -notmatch "BossLoot\.Of\(entry\)" -or $loot -notmatch "ItemDropsDB" -or $loot -notmatch "ReportDroprates") {
    throw "BossLogUI should read real drops from the drop database (BossLoot)."
}

if ($ui -notmatch "RateText" -or $ui -notmatch "DrawItemIcon") {
    throw "BossLogUI should show each drop's icon and its drop rate."
}

# The Codex lost its own keybind when it became a page of the hub, so what has to be
# localised now is the single menu key. A leftover "Toggle Boss Codex" entry would show a
# dead binding in the Controls menu.
$loc = Read-File "en-US.hjson"

if ($loc -match '"Toggle Boss Codex\.DisplayName"') {
    throw "The retired Boss Codex keybind should no longer be localised."
}

if ($loc -notmatch '"Open Eternia Menu\.DisplayName"') {
    throw "en-US.hjson should localize the hub keybind that now opens the Codex."
}

# --- BY RARITY (2026-09-18): what a boss is at each rarity ------------------------------------
# Owner: "en el codex muestres mas informacion de los bosses, dividido en rarezas, donde muestre
# su vida, su defensa, su dano". The card's lower half has two tabs, DROPS and BY RARITY; the
# table is one row per boss rarity (Common to Nightmare) with the odds, the level band and the
# life / defense / damage the boss spawns with -- from the SAME table and formulas
# EterniaGlobalNPC applies at spawn, on a bare NPC of the type under the world's difficulty.
$rarityGlobal = Read-File "Content\Globals\EterniaGlobalNPC.cs"
if ($ui -notmatch 'private enum DetailTab \{ Drops, Rarities \}' -or $ui -notmatch '\(DetailTab\.Drops, "DROPS"\)' -or $ui -notmatch '\(DetailTab\.Rarities, "BY RARITY"\)' -or $ui -notmatch 'detailTab = tabs\[i\]\.tab;') {
    throw "The boss card's lower half must offer DROPS and BY RARITY tabs, swapped by a click."
}
if ($ui -notmatch 'private static void DrawRarityTable\(' -or $ui -notmatch 'string\[\] heads = \{ "RARITY", "ODDS", "LEVEL", "LIFE", "DEF", "DMG", "TIME" \};' -or $ui -notmatch 'cachedRarityRows = Globals\.EterniaGlobalNPC\.RarityStatsFor\(entry\.Id\);') {
    throw "The BY RARITY table lists rarity, odds, level, life, defense and damage from EterniaGlobalNPC.RarityStatsFor."
}
if ($ui -notmatch 'bool beaten = defeated && rarityIndex <= highest;') { throw "The rarities already beaten (up to the record's highest) are marked on the table." }
if ($ui -notmatch 'string key = \$"\{Main\.GameMode\}\|\{Main\.hardMode\}\|\{NPC\.downedMoonlord\}";') { throw "The table is recomputed when the difficulty or the world's progression changes (its numbers depend on both)." }
# The source: the spawn formulas, mirrored exactly, on a dummy that rolls no rarity.
$apply = [regex]::Match($rarityGlobal, 'private void ApplyRarityProfile\([\s\S]+?\n        \}').Value
if ($apply -notmatch 'npc\.lifeMax =\s*\(int\)\(npc\.lifeMax \* lifeMultiplier\) \+\s*enemyLevel \* 5;' -or $apply -notmatch 'npc\.damage =\s*\(int\)\(npc\.damage \* damageMultiplier\) \+\s*enemyLevel / 2;' -or $apply -notmatch 'npc\.defense =\s*\(int\)\(npc\.defense \* defenseMultiplier\) \+\s*enemyLevel / 3;') {
    throw "ApplyRarityProfile's formulas moved; update RarityStatsFor (the Codex mirrors them) and this test."
}
$stats = [regex]::Match($rarityGlobal, 'public static List<RarityStatRow> RarityStatsFor\(int npcType\)[\s\S]+?\n        \}').Value
if ($stats -notmatch '\(int\)\(baseLife \* profile\.LifeMultiplier\) \+ levelMin \* 5,' -or $stats -notmatch '\(int\)\(baseDamage \* profile\.DamageMultiplier\) \+ levelMin / 2,' -or $stats -notmatch '\(int\)\(baseDefense \* profile\.DefenseMultiplier\) \+ levelMin / 3,') {
    throw "RarityStatsFor must mirror ApplyRarityProfile: base x multiplier + level x 5 / 2 / 3."
}
if ($stats -notmatch 'float levelScale = BossLevelProgressionScale\(\);' -or $stats -notmatch 'profile\.MinLevel \* levelScale' -or $stats -notmatch '\(profile\.MaxLevelExclusive - 1\) \* levelScale') { throw "The table's level band is the profile's, scaled by the world's progression like a real boss's." }
if ($stats -notmatch 'SuppressRarityRoll = true;[\s\S]{0,200}dummy\.SetDefaults\(npcType\);[\s\S]{0,300}SuppressRarityRoll = false;' -or $rarityGlobal -notmatch 'if \(Main\.netMode == NetmodeID\.MultiplayerClient \|\| SuppressRarityRoll\)') {
    throw "The Codex's dummy NPC must not roll a rarity (SuppressRarityRoll around SetDefaults, honoured by GlobalNPC.SetDefaults)."
}
if ($stats -notmatch 'float odds = profile\.MaxRoll - rarerCeiling;') { throw "Each rarity's odds are its band of the roll (its ceiling minus the rarer ones')." }
# TIME: the balance lens -- seconds to kill it with the weapon in your hand, from the weapon's
# tooltip damage minus half the boss's defense, at the weapon's real pace (a shield's pulses at
# the Guardian's rate, a swing's animation at your attack speed) and your crit.
$dps = [regex]::Match($ui, 'public static float EstimateDps\(Player player, Item held, int defense\)[\s\S]+?\n        \}').Value
if ($dps -notmatch 'int damage = player\.GetWeaponDamage\(held\);' -or $dps -notmatch 'float perHit = System\.Math\.Max\(1f, damage - defense \* 0\.5f\);') { throw "EstimateDps must use the weapon's tooltip damage minus half the defense, one at least (how NPCs take a hit)." }
if ($dps -notmatch 'held\.ModItem is Items\.IShieldWeapon shield' -or $dps -notmatch 'shield\.AuraPulseInterval \* guardian\.AuraPulseMultiplier\(\)' -or $dps -notmatch 'return perHit \* \(60f / interval\);') { throw "A shield's DPS is its pulse at the Guardian's pace." }
if ($dps -notmatch 'player\.GetTotalAttackSpeed\(held\.DamageType\)' -or $dps -notmatch 'player\.GetWeaponCrit\(held\)' -or $dps -notmatch 'return perHit \* \(60f / animation\) \* \(1f \+ crit\);') { throw "Any other weapon's DPS is its swing at your attack speed, with your crit." }
if ($ui -notmatch 'TimeToKill\(Main\.LocalPlayer, held, \(row\.LifeMin \+ row\.LifeMax\) / 2, \(row\.DefenseMin \+ row\.DefenseMax\) / 2\)' -or $ui -notmatch 'TIME: to kill it with \{held\.Name\}') { throw "The TIME column is the time to kill the row's middle life against its middle defense, with the held weapon named under the table." }

Write-Host "Boss log source smoke test passed."

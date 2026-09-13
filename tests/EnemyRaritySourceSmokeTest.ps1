$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$globalNpcPath = Join-Path $repoRoot "Content\Globals\EterniaGlobalNPC.cs"
$content = Get-Content -Raw $globalNpcPath

foreach ($required in @(
    "EnemyRarityProfile",
    "NormalProfiles",
    "BossProfiles",
    "ApplyRarityProfile",
    "RollRarityProfile",
    "DrawEnemyBadge")) {
    if ($content -notmatch $required) {
        throw "EterniaGlobalNPC should use structured rarity profile flow: missing $required."
    }
}

if ($content -match "lifeMultiplier\s*=\s*8f" -or
    $content -match "damageMultiplier\s*=\s*4f" -or
    $content -match "defenseMultiplier\s*=\s*4f") {
    throw "Normal enemy rarity scaling should not use old extreme 8x/4x multipliers."
}

if ($content -notmatch "rarity\s*==\s*EnemyRarity\.Common[\s\S]*return;") {
    throw "Common enemies should not draw rarity badges; it creates too much screen clutter."
}

# --- A boss's level must follow world progression ----------------------------
# Found in playtest: bosses roll level 20-100 from rarity alone, so a Legendary King Slime
# (the FIRST boss) came out ~level 60 -> ~+20 defense. Terraria subtracts defense/2 from every
# hit, which floored early gear to 1 damage and made the fight unwinnable.

if ($content -notmatch "BossLevelProgressionScale") {
    throw "A boss's rolled level must be scaled by world progression, or early bosses become immune to early gear."
}

if ($content -notmatch "if \(npc\.boss\)[\s\S]{0,200}BossLevelProgressionScale") {
    throw "The progression scale should apply to the boss's enemyLevel."
}

if ($content -notmatch "Main\.hardMode \? 0\.6f : 0\.2f") {
    throw "Pre-Hardmode bosses should stay low-level; the level ceiling opens up with the world."
}

# --- Boss rarity should be RARE ----------------------------------------------
# It used to be more generous than the normal table (only 32% Common). A boss is a deliberate,
# re-summonable encounter: Common must be the norm.

if ($content -notmatch "0\.005f, EnemyRarity\.Nightmare") {
    throw "Nightmare bosses should be a genuine rarity, not a 2% coin flip."
}

# EXP is split by damage share since 2026-09-13 (ExperienceShareSourceSmokeTest pins the split);
# the last interacting player is the fallback when nothing was tallied, and AddExperience stays
# the one gate through which EXP enters a character.
if ($content -notmatch "npc\.lastInteraction" -or
    $content -notmatch "AddExperience\(share\)") {
    throw "EXP must still fall back to the last interacting player and enter through AddExperience."
}

# --- Ordinary enemies climb with the world ---------------------------------------------
# Owner, 2026-09-13: "cuando se pase a hardmode todos los mobs enemigos tambien suban de nivel y
# ya no salgan de niveles bajos". Rarity alone set a mob's level, so a hardmode zombie was
# still Lv.1-4. A world-progression floor is now ADDED to the rarity roll for non-boss spawns.

$floor = [regex]::Match($content, "private static int WorldLevelOffset\(\)\s*\{(.*?)\n        \}", 'Singleline').Groups[1].Value
if ([string]::IsNullOrEmpty($floor)) { throw "EterniaGlobalNPC needs WorldLevelOffset(): the world's progression as a level floor for ordinary enemies." }

# The ladder, top down: Moon Lord 60, Golem 50, Plantera 40, all three mechs 30, hardmode 20,
# pre-hardmode 0 (that balance was tuned by hand and stays).
$ladder = [regex]::Matches($floor, "return (\d+);") | ForEach-Object { [int]$_.Groups[1].Value }
if (($ladder -join ",") -ne "60,50,40,30") {
    throw "WorldLevelOffset's ladder should be 60 / 50 / 40 / 30 (Moon Lord, Golem, Plantera, three mechs); found $($ladder -join ' / ')."
}
if ($floor -notmatch "return Main\.hardMode \? 20 : 0;") {
    throw "Entering hardmode must lift ordinary enemies by 20 levels; pre-hardmode stays at 0."
}
foreach ($gate in @("NPC.downedMoonlord", "NPC.downedGolemBoss", "NPC.downedPlantBoss", "NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3")) {
    if ($floor -notmatch [regex]::Escape($gate)) { throw "WorldLevelOffset should gate a rung on '$gate'." }
}

# Applied to NON-boss spawns only (bosses keep BossLevelProgressionScale), and BEFORE the
# level feeds life/damage/defense -- otherwise the floor would be a badge with no teeth.
$apply = [regex]::Match($content, "if \(npc\.boss\)\s*\{[^}]*BossLevelProgressionScale\(\)[^}]*\}\s*else\s*\{[^}]*enemyLevel \+= WorldLevelOffset\(\);[^}]*\}", 'Singleline')
if (-not $apply.Success) {
    throw "The world floor must be added to enemyLevel in the non-boss branch, right where the boss branch scales its own level."
}
$applyBody = [regex]::Match($content, "private void ApplyRarityProfile\(.*?\n        \}", 'Singleline').Value
if ([string]::IsNullOrEmpty($applyBody)) { throw "Could not find ApplyRarityProfile." }
$floorAt = $applyBody.IndexOf("enemyLevel += WorldLevelOffset();")
$lifeAt = $applyBody.IndexOf("npc.lifeMax =")
if ($floorAt -lt 0 -or $lifeAt -lt 0 -or $floorAt -gt $lifeAt) {
    throw "The world floor must be added before enemyLevel feeds lifeMax / damage / defense."
}

Write-Host "Enemy rarity source smoke test passed."

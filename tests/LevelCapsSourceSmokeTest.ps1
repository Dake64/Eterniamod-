$ErrorActionPreference = "Stop"

# THE LEVEL CAPS (2026-10-06). goober in #suggestions: "It would be cool if there were level caps
# for different progression stages or for killing bosses for the first time." The owner chose
# fixed caps tied to the bosses, no config option ("Planearlo, sin ajustes"), then "haz lo mas
# recomendado": the main road's bosses raise the cap the first time they fall in the world, EXP
# over the cap is kept (never lost) and paid out when the cap rises, and the Awakening waits for
# level 20 as well as the Wall.
#
# Part 1 compiles Content/Progression/LevelCapRules.cs (no Terraria types) and runs the table.
# Part 2 checks that the game reads it where it must.

$repoRoot = Split-Path -Parent $PSScriptRoot
$c = Join-Path $repoRoot "Content"
function Read-Src($rel) { Get-Content -Raw (Join-Path $c $rel) }

$rulesPath = Join-Path $c "Progression\LevelCapRules.cs"
if (!(Test-Path $rulesPath)) { throw "Missing Content\Progression\LevelCapRules.cs." }
$rules = Get-Content -Raw $rulesPath
if ($rules -match 'using Terraria') { throw "LevelCapRules must stay free of Terraria types (this test compiles it alone); the world is read in LevelCaps." }

# --- 1. The table, compiled and run ---------------------------------------------------------

$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("eternia-levelcaps-test-" + [System.Guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $tempRoot | Out-Null

try {
    @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>disable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <Compile Include="$rulesPath" Link="LevelCapRules.cs" />
  </ItemGroup>
</Project>
"@ | Set-Content -Path (Join-Path $tempRoot "LevelCapsTest.csproj") -Encoding UTF8

    @'
using Eternia.Content.Progression;

static void Eq(int expected, int actual, string scenario)
{
    if (expected != actual) throw new Exception($"{scenario}: expected {expected}, got {actual}");
}

static void EqS(string expected, string actual, string scenario)
{
    if (!string.Equals(expected, actual, StringComparison.Ordinal)) throw new Exception($"{scenario}: expected '{expected}', got '{actual}'");
}

// eye, evil, skeletron, wall, mechs, plantera, golem, cultist, moonLord
Eq(10, LevelCapRules.For(false, false, false, false, 0, false, false, false, false), "a new world");
Eq(13, LevelCapRules.For(true, false, false, false, 0, false, false, false, false), "the Eye of Cthulhu");
Eq(16, LevelCapRules.For(true, true, false, false, 0, false, false, false, false), "the evil boss");
Eq(20, LevelCapRules.For(true, true, true, false, 0, false, false, false, false), "Skeletron: the cap before the Wall");
Eq(30, LevelCapRules.For(true, true, true, true, 0, false, false, false, false), "the Wall of Flesh");
Eq(35, LevelCapRules.For(true, true, true, true, 1, false, false, false, false), "one mechanical boss");
Eq(40, LevelCapRules.For(true, true, true, true, 2, false, false, false, false), "two mechanical bosses");
Eq(45, LevelCapRules.For(true, true, true, true, 3, false, false, false, false), "all three mechanical bosses");
Eq(45, LevelCapRules.For(true, true, true, true, 7, false, false, false, false), "a mech count past three counts three");
Eq(55, LevelCapRules.For(true, true, true, true, 3, true, false, false, false), "Plantera");
Eq(60, LevelCapRules.For(true, true, true, true, 3, true, true, false, false), "Golem");
Eq(65, LevelCapRules.For(true, true, true, true, 3, true, true, true, false), "the Lunatic Cultist: the cap before the Moon Lord");
Eq(100, LevelCapRules.For(true, true, true, true, 3, true, true, true, true), "the Moon Lord");
Eq(100, LevelCapRules.For(false, false, false, false, 0, false, false, false, true), "the Moon Lord opens the last stretch whatever was skipped");

// Any order: the steps add up, they are not a ladder that a skipped boss blocks.
Eq(20, LevelCapRules.For(false, false, false, true, 0, false, false, false, false), "the Wall alone");
Eq(17, LevelCapRules.For(true, false, true, false, 0, false, false, false, false), "Eye + Skeletron, no evil boss");

// The Awakening's level is the cap before the Wall.
Eq(LevelCapRules.PromotionLevel, LevelCapRules.For(true, true, true, false, 0, false, false, false, false), "PromotionLevel = the pre-Wall cap");
Eq(20, LevelCapRules.PromotionLevel, "the Awakening waits for level 20");
Eq(100, LevelCapRules.MaxLevel, "the highest level");

// What raises it next.
EqS("the Eye of Cthulhu", LevelCapRules.NextBreaker(false, false, false, false, 0, false, false, false, false), "next: the Eye");
EqS("the Eater of Worlds or the Brain of Cthulhu", LevelCapRules.NextBreaker(true, false, false, false, 0, false, false, false, false), "next: the evil boss");
EqS("Skeletron", LevelCapRules.NextBreaker(true, true, false, false, 0, false, false, false, false), "next: Skeletron");
EqS("the Wall of Flesh", LevelCapRules.NextBreaker(true, true, true, false, 0, false, false, false, false), "next: the Wall");
EqS("a mechanical boss", LevelCapRules.NextBreaker(true, true, true, true, 2, false, false, false, false), "next: a mech");
EqS("Plantera", LevelCapRules.NextBreaker(true, true, true, true, 3, false, false, false, false), "next: Plantera");
EqS("Golem", LevelCapRules.NextBreaker(true, true, true, true, 3, true, false, false, false), "next: Golem");
EqS("the Lunatic Cultist", LevelCapRules.NextBreaker(true, true, true, true, 3, true, true, false, false), "next: the Cultist");
EqS("the Moon Lord", LevelCapRules.NextBreaker(true, true, true, true, 3, true, true, true, false), "next: the Moon Lord");
EqS("", LevelCapRules.NextBreaker(true, true, true, true, 3, true, true, true, true), "nothing after the Moon Lord");
EqS("Eater/Brain", LevelCapRules.NextBreaker(true, false, false, false, 0, false, false, false, false, shortName: true), "short names for the EXP bar");
EqS("a mech boss", LevelCapRules.NextBreaker(true, true, true, true, 0, false, false, false, false, shortName: true), "short mech name");

Console.WriteLine("Level cap rules OK.");
'@ | Set-Content -Path (Join-Path $tempRoot "Program.cs") -Encoding UTF8

    dotnet run --project (Join-Path $tempRoot "LevelCapsTest.csproj")
    if ($LASTEXITCODE -ne 0) { throw "The level cap rules failed (see above)." }
}
finally {
    Remove-Item -Recurse -Force $tempRoot -ErrorAction SilentlyContinue
}

# --- 2. Level 20 is the head of a branch ------------------------------------------------------
# 19 passive points (one a level) buy exactly the eight hand-written nodes at the head of every
# branch but the Elemental fan: the Awakening comes with a path truly chosen.

$registry = Read-Src "Passives\PassiveRegistry.cs"
$branches = [ordered]@{}
foreach ($m in [regex]::Matches($registry, 'new PassiveNode\(\s*"[^"]+",\s*"(?:[^"\\]|\\.)*",\s*(\d+),\s*"([^"]+)"')) {
    $b = $m.Groups[2].Value
    if (-not $branches.Contains($b)) { $branches[$b] = @() }
    $branches[$b] += [int]$m.Groups[1].Value
}
$promotion = [int][regex]::Match($rules, 'PromotionLevel = (\d+);').Groups[1].Value
foreach ($b in $branches.Keys) {
    if ($b -eq "Elemental") { continue }
    $head = ($branches[$b] | Select-Object -First 8 | Measure-Object -Sum).Sum
    if ($head -ne $promotion - 1) { throw "The $b branch's first eight nodes cost $head; level $promotion gives $($promotion - 1) points. Keep the Awakening's level and the branch heads in step." }
}

# --- 3. The world is read where every client has it --------------------------------------------

$caps = Read-Src "Progression\LevelCaps.cs"
foreach ($flag in @('NPC\.downedBoss1', 'NPC\.downedBoss2', 'NPC\.downedBoss3', 'Main\.hardMode', 'NPC\.downedMechBoss1', 'NPC\.downedMechBoss2', 'NPC\.downedMechBoss3', 'NPC\.downedPlantBoss', 'NPC\.downedGolemBoss', 'NPC\.downedAncientCultist', 'NPC\.downedMoonlord')) {
    if ($caps -notmatch $flag) { throw "LevelCaps must read the world flag $flag (per world, like MechanicTier)." }
}
if ($caps -match 'downedSlimeKing|downedQueenBee|downedDeerclops|downedQueenSlime|downedFishron|downedEmpressOfLight') { throw "The optional bosses raise no cap: nobody has to fight them to grow." }

# --- 4. EXP over the cap is kept, and paid out when the cap rises -----------------------------

$level = Read-Src "Players\EterniaLevelPlayer.cs"
$add = [regex]::Match($level, 'public bool AddExperience\(int amount\)([\s\S]*?)\n        \}').Groups[1].Value
if ($add -notmatch 'currentExp \+= amount;\s*[\s\S]{0,400}LevelCapRules\.MaxStoredExp[\s\S]{0,200}GrowToCap\(\);') { throw "AddExperience banks the EXP (guarded against overflow) and grows only to the cap." }
if ($add -match 'while \(currentExp >= expToNextLevel\)') { throw "AddExperience must not level past the cap: the loop lives in GrowToCap." }
$grow = [regex]::Match($level, 'private void GrowToCap\(\)([\s\S]*?)\n        \}').Groups[1].Value
if ($grow -notmatch 'int cap = LevelCaps\.Current\(\);' -or $grow -notmatch 'while \(currentExp >= expToNextLevel && level < cap\)') { throw "GrowToCap levels up only while below the world's cap." }
$post = [regex]::Match($level, 'public override void PostUpdate\(\)([\s\S]*?)\n        \}').Groups[1].Value
if ($post -notmatch 'Player\.whoAmI != Main\.myPlayer' -or $post -notmatch 'bool rose = knownCap > 0 && cap > knownCap;' -or $post -notmatch 'LevelUpBannerUI\.ShowLimitBreak\(cap\);\s*GrowToCap\(\);') { throw "When the world's cap rises, the owner's client shows LIMIT BROKEN and pays out the kept EXP." }
if ($level -notmatch 'public override void OnEnterWorld\(\)\s*\{\s*knownCap = LevelCaps\.Current\(\);\s*GrowToCap\(\);') { throw "Entering a world learns its cap and pays out what it already allows." }
if ($level -notmatch 'public bool AtCap => level >= LevelCaps\.Current\(\);' -or $level -notmatch 'public int StoredExp => AtCap \? currentExp : 0;') { throw "AtCap / StoredExp feed the EXP bar and the character sheet." }

$banner = Read-Src "UI\LevelUpBannerUI.cs"
if ($banner -notmatch 'public static void ShowLimitBreak\(int cap\)' -or $banner -notmatch '"LIMIT BROKEN"' -or $banner -notmatch 'your soul can grow to') { throw "The banner announces the limit break and the new cap." }

# --- 5. The Awakening waits for level 20 --------------------------------------------------------

$sub = Read-Src "Players\SubclassPlayer.cs"
if ($sub -notmatch 'bool awakened =\s*Main\.hardMode &&\s*\(ClassPromotionRules\.IsPromotionForSoul\(soulPlayer\.ActiveSoul, locked\) \|\|\s*Player\.GetModPlayer<EterniaLevelPlayer>\(\)\.level >= LevelCapRules\.PromotionLevel\);') {
    throw "DetectSubclass promotes at the Wall AND level 20; a promotion already locked stays."
}
if ($sub -notmatch 'ResolveSubclass\(\s*soulPlayer\.ActiveSoul,\s*awakened,') { throw "The resolved subclass must use the level-gated flag, not Main.hardMode alone." }

# --- 6. Everyone who shows the level shows the cap ------------------------------------------

$expBar = Read-Src "UI\ExpBarUI.cs"
if ($expBar -notmatch 'bool capped = levelPlayer\.AtCap;' -or $expBar -notmatch 'LEVEL CAP' -or $expBar -notmatch 'LevelCaps\.NextBreaker\(shortName: true\)' -or $expBar -notmatch 'EXP kept') { throw "The EXP bar shows LEVEL CAP, the boss that raises it and the EXP kept." }

$eternal = Read-Src "NPCs\EternalNPC.cs"
if ($eternal -notmatch 'This world lets your soul grow to level \{cap\}' -or $eternal -notmatch 'nothing you earn meanwhile is lost' -or $eternal -notmatch 'At level \{LevelCapRules\.PromotionLevel\} you will awaken as \{predicted\}' -or $eternal -notmatch 'but your soul is too young to awaken') {
    throw "The Eternal says how far the soul can grow, what raises it, and that the Awakening waits for level 20."
}

$soulUi = Read-Src "UI\SoulUI.cs"
if ($soulUi -notmatch 'AWAKENS: WALL \+ LV \{LevelCapRules\.PromotionLevel\}' -or $soulUi -notmatch 'LEVEL CAP \{sheet\.Level\}' -or $soulUi -notmatch 'The Wall of Flesh and level \{LevelCapRules\.PromotionLevel\} grant your subclass') {
    throw "The character sheet shows the cap and the Awakening's level."
}

# --- 7. The Codex keeps your level at the first win (what the caps are tuned from) ------------

$log = Read-Src "Players\BossLogPlayer.cs"
if ($log -notmatch 'if \(record\.Kills == 0\)\s*\{\s*record\.FirstKillLevel = Player\.GetModPlayer<EterniaLevelPlayer>\(\)\.level;' -or $log -notmatch 'tag\["BossLogFirstLevel"\] = firstLevel;' -or $log -notmatch 'tag\.ContainsKey\("BossLogFirstLevel"\)') {
    throw "The Codex records the level of the first win, saves it, and reads old saves without it."
}
$logUi = Read-Src "UI\BossLogUI.cs"
if ($logUi -notmatch 'first at Lv\.\{record\.FirstKillLevel\}') { throw "The boss card shows the level of your first win." }

Write-Host "Level caps source smoke test passed (10 / 20 before the Wall / 30 / 45 / 65 / 100; the Awakening at level $promotion)."

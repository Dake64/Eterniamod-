$ErrorActionPreference = "Stop"

# THE LEVEL CAPS (2026-10-06). goober in #suggestions: "It would be cool if there were level caps
# for different progression stages or for killing bosses for the first time." The owner chose
# fixed caps tied to the bosses, no config option ("Planearlo, sin ajustes"), "haz lo mas
# recomendado", and then the shape: "cada vez que mates a un boss de la lista o sea solo el primero
# del mundo te quite tu level cap ... pero quiero que sea balanceado". Every boss of the Boss
# Codex's list raises the cap the first time it falls in the world; a new world starts at 10 and
# the whole list adds up to 100; EXP over the cap is kept (never lost) and paid out when the cap
# rises; the Awakening waits for level 20 as well as the Wall.
#
# Part 1 compiles Content/Progression/LevelCapRules.cs (no Terraria types) and runs the table.
# The rest checks that the game reads it where it must.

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

var b = LevelCapRules.Bosses;
int Mask(params string[] names)
{
    int m = 0;
    foreach (string n in names)
    {
        int i = Array.FindIndex(b, x => x.Name == n);
        if (i < 0) throw new Exception($"no boss named '{n}' on the list");
        m |= 1 << i;
    }
    return m;
}
int Where(Func<LevelCapRules.Boss, bool> pick)
{
    int m = 0;
    for (int i = 0; i < b.Length; i++) if (pick(b[i])) m |= 1 << i;
    return m;
}

// The list: the Codex's bosses in its order, the Eater and the Brain as one step.
EqS("King Slime | the Eye of Cthulhu | the Eater of Worlds or the Brain of Cthulhu | the Queen Bee | Skeletron | Deerclops | Prototype-01 | the Wall of Flesh | the Queen Slime | Prototype-02 | the Twins | the Destroyer | Skeletron Prime | Plantera | Golem | Duke Fishron | the Empress of Light | the Lunatic Cultist | the Moon Lord",
    string.Join(" | ", b.Select(x => x.Name)), "the list, in the Codex's order");
EqS("2 3 3 2 4 2 2 10 3 3 5 5 5 10 5 4 4 5 13", string.Join(" ", b.Select(x => x.Step)), "the steps");

int all = (1 << b.Length) - 1;
int wall = Mask("the Wall of Flesh");
int moonLord = Mask("the Moon Lord");
int road = Where(x => x.MainRoad);
int preHardmode = Mask("King Slime", "the Eye of Cthulhu", "the Eater of Worlds or the Brain of Cthulhu", "the Queen Bee", "Skeletron", "Deerclops", "Prototype-01");

Eq(10, LevelCapRules.For(0), "a new world");
Eq(12, LevelCapRules.For(Mask("King Slime")), "King Slime alone");
Eq(100, LevelCapRules.For(all), "the whole list adds up to exactly 100");
Eq(90, b.Sum(x => x.Step), "the steps share 90 levels");

// The main road keeps the stage bands; the optional bosses add a bonus on top.
Eq(20, LevelCapRules.For(road & preHardmode), "the road before the Wall: the Awakening's level");
Eq(LevelCapRules.PromotionLevel, LevelCapRules.For(road & preHardmode), "PromotionLevel = the road's cap before the Wall");
Eq(28, LevelCapRules.For(preHardmode), "every boss before the Wall");
Eq(30, LevelCapRules.For((road & preHardmode) | wall), "the road through the Wall");
Eq(45, LevelCapRules.For((road & preHardmode) | wall | Mask("the Twins", "the Destroyer", "Skeletron Prime")), "the road through the mechanical bosses");
Eq(65, LevelCapRules.For(road & ~moonLord), "the road before the Moon Lord");
Eq(87, LevelCapRules.For(all & ~moonLord), "every boss but the Moon Lord");
Eq(78, LevelCapRules.For(road), "the road through the Moon Lord");

// No optional boss is worth more than a main-road boss of its stage, and none is worth a stage.
foreach (var x in b.Where(x => !x.MainRoad)) if (x.Step > 4) throw new Exception($"{x.Name} is optional and worth {x.Step}: an optional boss adds a bonus, never a stage");

// Any order: the steps add up, nothing blocks.
Eq(20, LevelCapRules.For(wall), "the Wall alone");

// What raises it next: the first boss of the list the world has not beaten.
EqS("King Slime", LevelCapRules.NextBreaker(0), "next in a new world");
EqS("the Eye of Cthulhu", LevelCapRules.NextBreaker(Mask("King Slime")), "next after King Slime");
EqS("the Queen Bee", LevelCapRules.NextBreaker(Mask("King Slime", "the Eye of Cthulhu", "the Eater of Worlds or the Brain of Cthulhu")), "next skips nothing on the list");
EqS("the Moon Lord", LevelCapRules.NextBreaker(all & ~moonLord), "next: the Moon Lord");
EqS("", LevelCapRules.NextBreaker(all), "nothing once every boss has fallen");
EqS("Eater/Brain", LevelCapRules.NextBreaker(Mask("King Slime", "the Eye of Cthulhu"), shortName: true), "short names for the EXP bar");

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
    $br = $m.Groups[2].Value
    if (-not $branches.Contains($br)) { $branches[$br] = @() }
    $branches[$br] += [int]$m.Groups[1].Value
}
$promotion = [int][regex]::Match($rules, 'PromotionLevel = (\d+);').Groups[1].Value
foreach ($br in $branches.Keys) {
    if ($br -eq "Elemental") { continue }
    $head = ($branches[$br] | Select-Object -First 8 | Measure-Object -Sum).Sum
    if ($head -ne $promotion - 1) { throw "The $br branch's first eight nodes cost $head; level $promotion gives $($promotion - 1) points. Keep the Awakening's level and the branch heads in step." }
}

# --- 3. THE LIST is the Codex's, and the world is read in its order ----------------------------

$names = @([regex]::Matches($rules, 'new Boss\("([^"]+)",') | ForEach-Object { $_.Groups[1].Value })
$codex = Read-Src "Progression\BossCodex.cs"
$codexNames = @([regex]::Matches($codex, 'new BossCodexEntry\([^,]+,\s*"([^"]+)"') | ForEach-Object { $_.Groups[1].Value } | Where-Object { $_ -notmatch 'Eternal' })
foreach ($n in $codexNames) {
    $plain = $n -replace '^The ', ''
    if (-not ($names | Where-Object { $_ -match [regex]::Escape($plain) })) { throw "The Codex's '$n' is missing from the level-cap list: the list IS the Codex's." }
}

$caps = Read-Src "Progression\LevelCaps.cs"
$flagFor = [ordered]@{
    "King Slime" = 'NPC\.downedSlimeKing'; "the Eye of Cthulhu" = 'NPC\.downedBoss1'
    "the Eater of Worlds or the Brain of Cthulhu" = 'NPC\.downedBoss2'; "the Queen Bee" = 'NPC\.downedQueenBee'
    "Skeletron" = 'NPC\.downedBoss3'; "Deerclops" = 'NPC\.downedDeerclops'
    "Prototype-01" = 'EterniaDownedBosses\.DownedPrototype01'; "the Wall of Flesh" = 'Main\.hardMode'
    "the Queen Slime" = 'NPC\.downedQueenSlime'; "Prototype-02" = 'EterniaDownedBosses\.DownedPrototype02'
    "the Twins" = 'NPC\.downedMechBoss2'; "the Destroyer" = 'NPC\.downedMechBoss1'; "Skeletron Prime" = 'NPC\.downedMechBoss3'
    "Plantera" = 'NPC\.downedPlantBoss'; "Golem" = 'NPC\.downedGolemBoss'; "Duke Fishron" = 'NPC\.downedFishron'
    "the Empress of Light" = 'NPC\.downedEmpressOfLight'; "the Lunatic Cultist" = 'NPC\.downedAncientCultist'; "the Moon Lord" = 'NPC\.downedMoonlord'
}
$read = @([regex]::Matches($caps, '\(\) => ([A-Za-z.0-9]+),\s*// ([^\r\n]+)') | ForEach-Object { @{ Flag = $_.Groups[1].Value; Name = $_.Groups[2].Value.Trim() } })
if ($read.Count -ne $names.Count) { throw "LevelCaps reads $($read.Count) flags for $($names.Count) bosses on the list." }
for ($i = 0; $i -lt $names.Count; $i++) {
    if ($read[$i].Name -ne $names[$i]) { throw "LevelCaps flag $i is commented '$($read[$i].Name)' but the list's boss $i is '$($names[$i])': keep the same order." }
    if ($read[$i].Flag -notmatch ('^' + $flagFor[$names[$i]] + '$')) { throw "'$($names[$i])' must be read from $($flagFor[$names[$i]]), not $($read[$i].Flag)." }
}

# --- 4. EXP over the cap is kept, and paid out when the cap rises -----------------------------

$level = Read-Src "Players\EterniaLevelPlayer.cs"
$add = [regex]::Match($level, 'public bool AddExperience\(int amount\)([\s\S]*?)\n        \}').Groups[1].Value
if ($add -notmatch 'currentExp \+= amount;\s*[\s\S]{0,400}LevelCapRules\.MaxStoredExp[\s\S]{0,200}GrowToCap\(\);') { throw "AddExperience banks the EXP (guarded against overflow) and grows only to the cap." }
if ($add -match 'while \(currentExp >= expToNextLevel\)') { throw "AddExperience must not level past the cap: the loop lives in GrowToCap." }
$grow = [regex]::Match($level, 'private void GrowToCap\(\)([\s\S]*?)\n        \}').Groups[1].Value
if ($grow -notmatch 'int cap = LevelCaps\.Current\(\);' -or $grow -notmatch 'while \(currentExp >= expToNextLevel && level < cap\)') { throw "GrowToCap levels up only while below the world's cap." }
$post = [regex]::Match($level, 'public override void PostUpdate\(\)([\s\S]*?)\n        \}').Groups[1].Value
if ($post -notmatch 'Player\.whoAmI != Main\.myPlayer' -or $post -notmatch 'bool rose = knownCap > 0 && cap > knownCap;' -or $post -notmatch 'LimitBreakUI\.Fire\(breakFrom, cap, Player\.Center\);\s*breakIn = LimitBreakUI\.BreakAt;') { throw "When the world's cap rises, the owner's client shows the padlock and starts the countdown to its break." }
if ($post -notmatch 'if \(breakIn > 0 && --breakIn == 0\)\s*\{\s*LevelUpBannerUI\.ShowLimitBreak\(knownCap\);\s*LimitBreakBurst\(knownCap - breakFrom\);\s*GrowToCap\(\);') { throw "At the break: the LIMIT BROKEN banner, the burst, and the kept EXP paid out as levels." }
if ($level -notmatch 'public override void OnEnterWorld\(\)\s*\{\s*knownCap = LevelCaps\.Current\(\);\s*breakIn = 0;\s*GrowToCap\(\);') { throw "Entering a world learns its cap and pays out what it already allows, with no animation." }

# The animation (owner, 2026-10-06: "agregale animacion para dar entender que ya puedes subir
# mas"): a padlock with the old cap shakes and breaks over the player, the new cap counts up out
# of it, the screen flashes, the camera takes the blow, the EXP bar glows and is swept by light,
# the world gets dust and the sound of a lock giving way -- all of it bigger for a bigger step.
$limit = Read-Src "UI\LimitBreakUI.cs"
if ($limit -notmatch 'public static float PowerFor\(int step\) => MathHelper\.Clamp\(step / 10f, 0\.4f, 1\.3f\);') { throw "The limit break scales with the step: +2 the least, +10 and up the most." }
foreach ($piece in @('DrawPadlock\(spriteBatch, pixel, lockAt \+ shake, 1f, fadeIn\);', 'DrawBrokenPadlock\(spriteBatch, pixel, lockAt, broken, alpha\);', 'Vector2 at = lockAt \+ shardVelocity\[i\] \* since', 'DrawRing\(spriteBatch, lockAt,', '"LEVEL CAP"', 'int shown = oldCap \+ \(int\)System\.Math\.Round\(\(newCap - oldCap\) \* ease\);', 'if \(elapsed == BreakAt\)\s*\{\s*Main\.instance\.CameraModifiers\.Add\(\s*new PunchCameraModifier\(')) {
    if ($limit -notmatch $piece) { throw "LimitBreakUI lost a piece of the animation: $piece" }
}
$expBarSrc = Read-Src "UI\ExpBarUI.cs"
if ($expBarSrc -notmatch 'LimitBreakUI\.BarGlow' -or $expBarSrc -notmatch 'LimitBreakUI\.BarSweep') { throw "The EXP bar glows and is swept by light when the cap breaks." }
$burst = [regex]::Match($level, 'private void LimitBreakBurst\(int step\)([\s\S]*?)\n        \}').Groups[1].Value
if ($burst -notmatch 'LimitBreakUI\.PowerFor\(step\)' -or $burst -notmatch 'SoundID\.Unlock' -or $burst -notmatch 'SoundID\.Shatter' -or $burst -notmatch 'DustID\.GoldFlame' -or $burst -notmatch 'DustID\.Enchanted_Gold') { throw "The break sounds like a lock giving way and throws gold off the body, scaled by the step." }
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
if ($expBar -notmatch 'bool capped = levelPlayer\.AtCap;' -or $expBar -notmatch 'LEVEL CAP' -or $expBar -notmatch 'LevelCaps\.NextBreaker\(shortName: true\)' -or $expBar -notmatch 'or any new boss' -or $expBar -notmatch 'EXP kept') { throw "The EXP bar shows LEVEL CAP, that any new boss raises it (naming the next) and the EXP kept." }

$eternal = Read-Src "NPCs\EternalNPC.cs"
if ($eternal -notmatch 'This world lets your soul grow to level \{cap\}' -or $eternal -notmatch 'Every boss it has not yet beaten raises the limit' -or $eternal -notmatch 'nothing you earn meanwhile is lost' -or $eternal -notmatch 'At level \{LevelCapRules\.PromotionLevel\} you will awaken as \{predicted\}' -or $eternal -notmatch 'but your soul is too young to awaken') {
    throw "The Eternal says how far the soul can grow, that every boss not yet beaten raises it, and that the Awakening waits for level 20."
}

$soulUi = Read-Src "UI\SoulUI.cs"
# Since 2026-12-20 the Awakening's level is the caption under the Wall of Flesh on the sheet's path
# (it was the pill "AWAKENS: WALL + LV 20", which read as a code).
if ($soulUi -notmatch 'notes\[1\] = \$"\+ level \{LevelCapRules\.PromotionLevel\}"' -or $soulUi -notmatch 'LEVEL CAP \{sheet\.Level\}' -or $soulUi -notmatch 'The Wall of Flesh and level \{LevelCapRules\.PromotionLevel\} grant your subclass') {
    throw "The character sheet shows the cap and the Awakening's level."
}

# --- 7. The Codex keeps your level at the first win (what the caps are tuned from) ------------

$log = Read-Src "Players\BossLogPlayer.cs"
if ($log -notmatch 'if \(record\.Kills == 0\)\s*\{\s*record\.FirstKillLevel = Player\.GetModPlayer<EterniaLevelPlayer>\(\)\.level;' -or $log -notmatch 'tag\["BossLogFirstLevel"\] = firstLevel;' -or $log -notmatch 'tag\.ContainsKey\("BossLogFirstLevel"\)') {
    throw "The Codex records the level of the first win, saves it, and reads old saves without it."
}
$logUi = Read-Src "UI\BossLogUI.cs"
if ($logUi -notmatch 'first at Lv\.\{record\.FirstKillLevel\}') { throw "The boss card shows the level of your first win." }

Write-Host "Level caps source smoke test passed ($($names.Count) bosses on the list: 10 at first, 20 on the road before the Wall, 100 with every boss; the Awakening at level $promotion)."

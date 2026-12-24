$ErrorActionPreference = "Stop"

# The stats panel used to show only the PER-POINT rate ("+0.3% all damage"), never what your
# invested points were actually giving you. It shows:
#  - the CURRENT total effect per stat,
#  - the per-point rate as secondary text,
#  - a "Next point:" preview in the tooltip,
#  - EXP progress toward the next level,
#  - a pulse on unspent Stats/Passives points.
#
# 2026-09-17 (owner, on a screenshot with 66 points in Precision: "crees que esto se puede
# mejorar o implementar de mejor forma?"):
#  - every per-point number lives ONCE, in StatCatalog, and the maths, the row text and the
#    tooltip all read it (it was written three times, with a test that only noticed drift);
#  - click +1, right-click +10, Shift-click everything, and the panel says so;
#  - a stat that does nothing for your class is dimmed and says why; an advice line names
#    your subclass's order;
#  - stat points are permanent, and the panel says that too.

$repoRoot = Split-Path -Parent $PSScriptRoot
$stats = Get-Content -Raw (Join-Path $repoRoot "Content\UI\StatsUI.cs")
$catalog = Get-Content -Raw (Join-Path $repoRoot "Content\Progression\StatCatalog.cs")
$player = Get-Content -Raw (Join-Path $repoRoot "Content\Players\EterniaStatsPlayer.cs")
$service = Get-Content -Raw (Join-Path $repoRoot "Content\Progression\ProgressionService.cs")

# --- What the panel shows ------------------------------------------------------------------
foreach ($token in @("Now: ", "Per point: ", "Next point: ")) {
    if ($stats -notmatch [regex]::Escape($token)) {
        throw "StatsUI tooltip should show '$token' so the player sees value and the next-point preview."
    }
}
if ($stats -notmatch "Not invested yet") { throw "StatsUI should read clearly when a stat has no points invested." }
if ($stats -notmatch "expToNextLevel" -or $stats -notmatch "currentExp" -or $stats -notmatch "EterniaUI\.DrawProgressBar") {
    throw "StatsUI should show EXP progress toward the next level."
}
if ($stats -notmatch "unspent") { throw "StatsUI should highlight unspent Stats/Passives points." }
if ($stats -notmatch 'points to spend') { throw "The stats pill says what the number is: 'N points to spend'." }

# --- One source of truth --------------------------------------------------------------------
# The catalogue holds the rates; the maths applies them; the panel prints them. None of the
# three may carry its own copy of a number.
foreach ($const in @('VitalityHpPerPoint = 3;', 'VitalityEndurancePerPoint = 0\.0005f;', 'PowerDamagePerPoint = 0\.0025f;', 'PrecisionCritPerPoint = 0\.1f;', 'AgilityMoveSpeedPerPoint = 0\.005f;', 'AgilityRunSpeedPerPoint = 0\.01f;', 'FocusManaPerPoint = 3;', 'FocusPointsPerManaRegen = 2;')) {
    if ($catalog -notmatch $const) { throw "StatCatalog must hold the rate '$const' (the one place a stat's number lives)." }
}
if ($catalog -notmatch 'public string PerPoint;' -or $catalog -notmatch 'public Func<int, string> Describe;' -or $catalog -notmatch 'public Action<Player, int> Apply;' -or $catalog -notmatch 'public Func<SoulId, string> IdleFor;') {
    throw "A StatDefinition carries its words (PerPoint, Describe), its maths (Apply) and who it is idle for (IdleFor)."
}
if ($player -notmatch 'foreach \(StatDefinition stat in StatCatalog\.All\)\s*\{\s*stat\.Apply\(Player, StatCatalog\.PointsIn\(this, stat\.Id\)\);') {
    throw "EterniaStatsPlayer.PostUpdateEquips must apply every stat through StatCatalog (stat.Apply), not with its own arithmetic."
}
foreach ($own in @('Vitality \* 3', 'Power \* PowerDamagePerPoint', 'Precision \* 0\.1f', 'Agility \* 0\.005f', 'Focus \* 3')) {
    if ($player -match $own) { throw "EterniaStatsPlayer still carries its own stat arithmetic ('$own'); the catalogue is the only copy." }
}
if ($player -notmatch 'public const float PowerDamagePerPoint = StatCatalog\.PowerDamagePerPoint;') {
    throw "EterniaStatsPlayer.PowerDamagePerPoint stays as an alias of the catalogue's (PowerTooltipGlobalItem reads it)."
}
if ($stats -notmatch 'StatCatalog\.All' -or $stats -notmatch 'stat\.Describe\(value\)' -or $stats -notmatch 'stat\.Describe\(value \+ 1\)' -or $stats -notmatch 'stat\.PerPoint') {
    throw "StatsUI must print the catalogue's words (Describe, PerPoint) for every stat in StatCatalog.All."
}
if ($stats -match '"\+3 max HP|0\.25f|0\.1f\}% crit|0\.005f|\+3 max mana|private static string CurrentEffect') {
    throw "StatsUI must not carry its own copy of a stat's rate or a CurrentEffect mirror: the catalogue is the only copy."
}

# --- Bulk spending ----------------------------------------------------------------------------
if ($service -notmatch 'public static int TrySpendStatPoints\(\s*Player player,\s*StatId stat,\s*int count\)[\s\S]{0,200}while \(spent < count && TrySpendStatPoint\(player, stat\)\)') {
    throw "ProgressionService.TrySpendStatPoints(player, stat, count) spends up to count points through TrySpendStatPoint."
}
if ($stats -notmatch 'private const int RightClickPoints = 10;' -or $stats -notmatch 'Keys\.LeftShift' -or $stats -notmatch 'Main\.mouseRight && Main\.mouseRightRelease' -or $stats -notmatch 'toSpend = shift \? int\.MaxValue : 1;' -or $stats -notmatch 'toSpend = shift \? int\.MaxValue : RightClickPoints;' -or $stats -notmatch 'ProgressionService\.TrySpendStatPoints\(player, stat\.Id, toSpend\)') {
    throw "StatsUI: click +1, right-click +10, Shift-click everything, through TrySpendStatPoints."
}
if ($stats -notmatch 'Right-click \+\{RightClickPoints\}' -or $stats -notmatch 'Shift-click: all') { throw "The panel tells the player how to spend in bulk (a hint line)." }
if ($stats -notmatch 'Main\.mouseRightRelease = false;') { throw "A right-click spent on the button must be consumed, or it repeats every frame." }

# --- Relevance and advice ---------------------------------------------------------------------
if ($catalog -notmatch 'IdleFor = soul => soul == SoulId\.Summoner \? "minions never crit" : null,') { throw "Precision is idle for a Summoner (minions never crit)." }
if ($catalog -notmatch 'SoulId\.Warrior => "a Warrior spends no mana",' -or $catalog -notmatch 'SoulId\.Ranger => "a Ranger spends no mana",') { throw "Focus is idle for a Warrior and a Ranger." }
if ($stats -notmatch 'string idle = stat\.IdleFor\(soul\);' -or $stats -notmatch 'Does nothing for you: \{idle\}' -or $stats -notmatch '"NO EFFECT FOR YOU"') { throw "An idle stat is dimmed, wears a NO EFFECT FOR YOU tag by its name and says why, on the card." }
# 2026-09-17, second pass (owner: "se ve muy amontonado... toda la letra un poquito mas grande"):
# the panel is 560 wide, the cards may grow to 84 px, and every text is a size up. Its HEIGHT is
# the hub's page height: at 660 it slid up under the hub's tab strip ("ahora tapa con lo de
# arriba"), which is anchored just above the tallest page.
if ($stats -notmatch 'EterniaUI\.GetCenteredPanel\(EterniaUI\.HubPageWidth, EterniaUI\.HubPageHeight, 32\)' -or $stats -notmatch 'System\.Math\.Clamp\(fittedRowHeight, 28, 84\)' -or $stats -notmatch 'compact \? 0\.58f : 0\.78f' -or $stats -notmatch 'compact \? 0\.5f : 0\.64f' -or $stats -notmatch 'const int HintHeight = 40;') { throw "The panel is the roomy hub-page layout (HubPageWidth x HubPageHeight; 560 wide until 2026-12-20) with the larger text (title 0.78, effect 0.64, cards up to 84 px, a 40 px foot)." }
$hub = Get-Content -Raw (Join-Path $repoRoot "Content\UI\EterniaHubUI.cs")
$ui = Get-Content -Raw (Join-Path $repoRoot "Content\UI\EterniaUI.cs")
if ($ui -notmatch 'public const int HubPageHeight = 628;' -or $ui -notmatch 'public const int HubPageWidth = 960;' -or $hub -notmatch 'EterniaUI\.GetCenteredPanel\(EterniaUI\.HubPageWidth, EterniaUI\.HubPageHeight, 32\)') { throw "EterniaUI.HubPageHeight (628) is the height every hub page shares (it lives in EterniaUI: pages must not know the hub), and the tab strip is anchored above it." }
foreach ($page in @('PassiveUI.cs', 'BossLogUI.cs')) {
    $src = Get-Content -Raw (Join-Path (Join-Path $repoRoot "Content\UI") $page)
    foreach ($m in [regex]::Matches($src, 'GetCenteredPanel\(\d+, (\d+)')) { if ([int]$m.Groups[1].Value -gt 628) { throw "$page is taller than the hub's page height (628): it would slide up under the tab strip." } }
}
if ($catalog -notmatch 'public static string Advice\(SoulId soul, string subclass\)' -or $catalog -notmatch 'case "Fighter":' -or $catalog -notmatch 'case "Swordsman":' -or $catalog -notmatch 'SoulId\.Summoner => "Summoner: ') {
    throw "StatCatalog.Advice names the order to raise for the subclasses with a guide and for every class."
}
if ($stats -notmatch 'StatCatalog\.Advice\(soul, subclass\)') { throw "The panel shows the advice line for your class and subclass." }
if ($stats -notmatch 'Stat points are permanent: the Soul Reforge refunds passives, not stats\.') { throw "The panel says stat points are permanent (the Soul Reforge refunds passives only)." }

# The weapon tooltip shows what Power adds, so the stat is visible even when rounding hides it.
$powerTip = Get-Content -Raw (Join-Path $repoRoot "Content\Globals\PowerTooltipGlobalItem.cs")
if ($powerTip -notmatch "class PowerTooltipGlobalItem\s*:\s*GlobalItem" -or
    $powerTip -notmatch "override void ModifyTooltips" -or
    $powerTip -notmatch "EterniaStatsPlayer\.PowerDamagePerPoint" -or
    $powerTip -notmatch 'item\.damage <= 0' -or
    $powerTip -notmatch 'stats\.Power <= 0' -or
    $powerTip -notmatch '"EterniaPower"') {
    throw "PowerTooltipGlobalItem should add an EterniaPower tooltip line on damaging items from EterniaStatsPlayer.PowerDamagePerPoint, and nothing when Power is 0."
}

Write-Host "Stats panel clarity source smoke test passed."

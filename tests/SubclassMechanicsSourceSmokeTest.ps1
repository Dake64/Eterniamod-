$ErrorActionPreference = "Stop"

# The five subclasses that used to be flat "+stat" only now each carry a real
# signature mechanic (a built resource + an active/continuous payoff), in the
# same spirit as the Swordsman's Crimson Trail. This test pins those mechanics
# to their source so they can't silently regress back to plain stat blocks.

$repoRoot = Split-Path -Parent $PSScriptRoot
$players = Join-Path $repoRoot "Content\Players"

function Load($name) {
    $path = Join-Path $players $name
    if (-not (Test-Path $path)) {
        throw "Missing subclass mechanic file: $name"
    }
    return Get-Content -Raw $path
}

# --- Infinity Mage: casting builds Overflow -> free-cast Overload window -------
$inf = Load "InfinityMagePlayer.cs"
if ($inf -notmatch "IsActiveInfinityMage" -or
    $inf -notmatch "Overflow" -or
    $inf -notmatch "OverloadTicksLeft" -or
    $inf -notmatch "manaCost" -or
    $inf -notmatch "SkillKey") {
    throw "InfinityMagePlayer should build Overflow from casting and spend it on a free-cast Overload window."
}

# --- Arcane Bard: magic hits build a decaying Crescendo momentum ---------------
$bard = Load "ArcaneBardPlayer.cs"
if ($bard -notmatch "IsActiveArcaneBard" -or
    $bard -notmatch "Crescendo" -or
    $bard -notmatch "DamageClass\.Magic" -or
    $bard -notmatch "moveSpeed") {
    throw "ArcaneBardPlayer should build and decay Crescendo momentum that scales magic power and speed."
}

# --- Beast Tamer: blood fills Ferocity -> the PRIMAL FORM (D-053 step 4) ---------
# Until 2026-12-08 minion hits built Ferocity for a Primal Roar frenzy.
$beast = Load "BeastTamerPlayer.cs"
if ($beast -notmatch "IsActiveBeastTamer" -or
    $beast -notmatch "Ferocity" -or
    $beast -notmatch "BeastWound" -or
    $beast -notmatch "BeginPrimal" -or
    $beast -notmatch "SkillKey") {
    throw "BeastTamerPlayer should fill Ferocity with blood and spend it on the PRIMAL FORM."
}

# --- Advanced Summoner: Command from the army's hits -> the ASCENSION (D-052) ---
$adv = Load "AdvancedSummonerPlayer.cs"
if ($adv -notmatch "IsActiveAdvancedSummoner" -or
    $adv -notmatch "Command" -or
    $adv -notmatch "AscensionRules\.FillPerTick\(Player\.slotsMinions, Player\.maxMinions" -or
    $adv -notmatch "private void Echo\(" -or
    $adv -notmatch "SkillKey") {
    throw "AdvancedSummonerPlayer should fill Command from its army's hits (by slots filled) and spend it on the Ascension and its echo."
}

# --- Tech Summoner: SCRAP from the drones' hits -> ASSEMBLE, a suit with plates (D-054) -----
# (A Power Core that charged by itself, spent on an Overdrive of damage and defense, until 2026-12-09.)
$tech = Load "TechSummonerPlayer.cs"
if ($tech -notmatch "IsActiveTechSummoner" -or
    $tech -notmatch "public float Scrap" -or
    $tech -notmatch "ScrapSystem\.Drop" -or
    $tech -notmatch "ConsumableDodge" -or
    $tech -notmatch "BeginDock" -or
    $tech -notmatch "SkillKey") {
    throw "TechSummonerPlayer should fill SCRAP from its drones' hits and spend it on ASSEMBLE: the drones stick to you as a suit whose plates take the blows."
}

Write-Host "Subclass mechanics source smoke test passed."

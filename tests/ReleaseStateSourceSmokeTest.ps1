$ErrorActionPreference = "Stop"

# What the published build says is FINISHED. Owner, 2026-09-16 (publishing 0.2): "la unica
# subclase que sirve es la del espadachin de sangrado y las demas siguen en proceso". One fact,
# three places that must agree: ReleaseState.FinishedSubclasses in code, the READY / IN PROGRESS
# lines of both descriptions, and the Eternal, who warns a player whose soul leans toward a path
# still being built. The roster itself comes from ClassPromotionRules, so a subclass added to
# the game has to be placed in one of the two lists.
# Owner, 2026-12-12 (D-061): the unfinished subclasses are for future versions -- "no quiero que
# las muestres". The player texts count and name only the finished ones; IN PROGRESS says more
# are coming without naming them.

$repoRoot = Split-Path -Parent $PSScriptRoot
$state = Get-Content -Raw (Join-Path $repoRoot "Content\Progression\ReleaseState.cs")
$rules = Get-Content -Raw (Join-Path $repoRoot "Content\Progression\ClassPromotionRules.cs")
$eternal = Get-Content -Raw (Join-Path $repoRoot "Content\NPCs\EternalNPC.cs")
$workshop = Get-Content -Raw (Join-Path $repoRoot "description_workshop.txt")
$ingame = Get-Content -Raw (Join-Path $repoRoot "description.txt")
$uploadNotes = Get-Content -Raw (Join-Path $repoRoot "changelog.txt")

# --- 1. The roster, from the code ----------------------------------------------------------------

$roster = @()
foreach ($class in @('Warrior', 'Mage', 'Ranger', 'Summoner')) {
    $block = [regex]::Match($rules, "public static readonly string\[\] ${class}Promotions =\s*\{([^}]*)\}").Groups[1].Value
    if ([string]::IsNullOrEmpty($block)) { throw "ClassPromotionRules.${class}Promotions is missing." }
    foreach ($m in [regex]::Matches($block, '"([^"]+)"')) { $roster += $m.Groups[1].Value }
}
if ($roster.Count -lt 12) { throw "Expected the full promotion roster; found $($roster.Count)." }

$finished = @()
$set = [regex]::Match($state, 'FinishedSubclasses = new HashSet<string>\s*\{([^}]*)\}').Groups[1].Value
if ([string]::IsNullOrEmpty($set)) { throw "ReleaseState.FinishedSubclasses is missing." }
foreach ($m in [regex]::Matches($set, '"([^"]+)"')) { $finished += $m.Groups[1].Value }
if ($finished.Count -eq 0) { throw "ReleaseState must name at least one finished subclass." }
foreach ($name in $finished) {
    if ($roster -notcontains $name) { throw "ReleaseState says '$name' is finished, but it is not a promotion in ClassPromotionRules." }
}
if ($state -notmatch 'public static string InProgressNote\(string subclass\)' -or $state -notmatch 'only " \+\s*\$"\{FinishedList\(\)\} are finished today' -or $state -notmatch 'public static string FinishedList\(\)') {
    throw "ReleaseState.InProgressNote must name the finished subclasses from the set itself (FinishedList), so the note never goes stale."
}
# The count word both descriptions use, from the set: ONE, TWO, THREE...
$countWord = @('NONE', 'ONE', 'TWO', 'THREE', 'FOUR', 'FIVE', 'SIX', 'SEVEN', 'EIGHT', 'NINE', 'TEN', 'ELEVEN', 'TWELVE')[[Math]::Min(12, $finished.Count)]

# --- 2. The descriptions name the finished ones and never the unfinished (D-061) ---------------

$readyLine = [regex]::Match($workshop, '(?s)- READY:(.*?)\n- IN PROGRESS:').Groups[1].Value
$progressLine = [regex]::Match($workshop, '(?s)- IN PROGRESS:(.*?)\n- EXPERIMENTAL:').Groups[1].Value
if ([string]::IsNullOrEmpty($readyLine) -or [string]::IsNullOrEmpty($progressLine)) { throw "description_workshop.txt's STATE OF THE MOD needs READY, IN PROGRESS and EXPERIMENTAL bullets, in that order." }
foreach ($name in $finished) {
    if ($readyLine -notmatch [regex]::Escape($name)) { throw "description_workshop.txt: '$name' is finished (ReleaseState) but the READY line does not name it." }
    if ($ingame -notmatch [regex]::Escape($name)) { throw "description.txt (in-game) must name the finished subclass '$name'." }
}
$texts = @{ 'description_workshop.txt' = $workshop; 'description.txt' = $ingame; 'changelog.txt' = $uploadNotes }
foreach ($name in $roster) {
    if ($finished -contains $name) { continue }
    foreach ($file in $texts.Keys) {
        if ($texts[$file] -match ('\b' + [regex]::Escape($name) + '\b')) { throw "${file} names '$name', a subclass still being built: the player texts show only the finished ones (D-061)." }
    }
}
if ($readyLine -notmatch ($countWord + ' subclass')) { throw "The Workshop page should say plainly that $countWord subclass(es) are ready (ReleaseState lists $($finished.Count))." }
$countTitle = $countWord.Substring(0, 1) + $countWord.Substring(1).ToLower()
if ($workshop -notmatch ($countTitle + ' subclasses, each with its own mechanic') -or $workshop -match '(?i)eighteen subclasses') { throw "The Workshop page should count the subclasses as $countTitle, the finished ones (D-061)." }
if ($progressLine -notmatch 'future versions') { throw "The IN PROGRESS line should say more subclasses are coming in future versions, without naming them." }

if ($ingame -notmatch ($countWord + ' subclass(es)? (is|are) ready') -or $ingame -notmatch 'More subclasses are in progress, for future versions') { throw "description.txt must say $countWord subclass(es) are ready and that more are in progress, for future versions." }
if ($ingame -notmatch ('one of ' + $countWord.ToLower() + ' subclasses') -or $ingame -match '(?i)eighteen subclasses') { throw "description.txt should count the subclasses as $($countWord.ToLower()), the finished ones (D-061)." }

# --- 3. The Eternal warns before the Wall seals an unfinished path -----------------------------

if ($eternal -notmatch 'string predicted = sub\.PredictedSubclass\(\);' -or $eternal -notmatch 'string note = ReleaseState\.InProgressNote\(predicted\);' -or $eternal -notmatch 'if \(note\.Length > 0\)\s*\{\s*Main\.NewText\(note, 255, 170, 80\);') {
    throw "The Eternal's soul reading must add ReleaseState.InProgressNote for the predicted subclass, so a player hears it before the Wall of Flesh."
}

Write-Host "Release state source smoke test passed ($($finished.Count) of $($roster.Count) subclasses finished: $($finished -join ', '))."

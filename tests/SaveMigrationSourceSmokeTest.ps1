$ErrorActionPreference = "Stop"

# Roadmap P1, "Migracion de saves": SubclassPlayer and PromotionRewardPlayer store raw promotion
# NAMES. Rename or fold a promotion and an old save holds a name no rule recognises -- a
# character in a state the game cannot reproduce. What has to stay true:
#   - both players write a SaveVersion and tolerate its absence (version 0 = older saves);
#   - the promotion names live in ONE place (ClassPromotionRules.*Promotions arrays) and
#     IsPromotionForSoul reads them, so a rename is one edit;
#   - LegacyPromotions carries retired names to their successor (it carried "Infinity Mage" ->
#     "Necromancer" from 2026-07-10 to 2026-09-19; empty since the Infinity Mage returned);
#   - SubclassPlayer sanitises every locked promotion on load through
#     SanitizeLockedPromotion (legacy -> successor, unknown -> None) and logs what changed;
#   - PromotionRewardPlayer drops awarded names with no reward, collapses duplicates, and does
#     NOT map legacy awards to the successor (the successor's reward was never received).

$repoRoot = Split-Path -Parent $PSScriptRoot
$rules = Get-Content -Raw (Join-Path $repoRoot "Content\Progression\ClassPromotionRules.cs")
$subclass = Get-Content -Raw (Join-Path $repoRoot "Content\Players\SubclassPlayer.cs")
$reward = Get-Content -Raw (Join-Path $repoRoot "Content\Players\PromotionRewardPlayer.cs")

# --- one source of truth for the names -----------------------------------------------------
foreach ($arr in @('WarriorPromotions', 'MagePromotions', 'RangerPromotions', 'SummonerPromotions')) {
    if ($rules -notmatch "public static readonly string\[\] $arr") { throw "ClassPromotionRules should declare $arr." }
}
if ($rules -notmatch 'IsPromotionForSoul\([\s\S]*?IndexOf\(PromotionsFor\(activeSoul\), promotion\)') {
    throw "IsPromotionForSoul must read the *Promotions arrays (PromotionsFor), not a hand-written chain of == comparisons."
}
if ($rules -match 'promotion == "Swordsman" \|\|') { throw "ClassPromotionRules still enumerates promotion names inline; the arrays are the source of truth." }

# every name the reward roster and the lock rules know must agree
$rosterNames = [regex]::Matches($reward, '"([A-Z][A-Za-z ]+)" => new PromotionReward') | ForEach-Object { $_.Groups[1].Value }
$ruleNames = [regex]::Matches($rules, 'string\[\] \w+Promotions =\s*\{([^}]*)\}') | ForEach-Object { [regex]::Matches($_.Groups[1].Value, '"([^"]+)"') | ForEach-Object { $_.Groups[1].Value } }
foreach ($n in $ruleNames) { if ($rosterNames -notcontains $n) { throw "Promotion '$n' is lockable but has no reward on the roster." } }

# --- legacy names ----------------------------------------------------------------------------
# 2026-09-19: the Infinity Mage is a live promotion again (the Infinity path is its own), so
# the legacy map must NOT fold it into the Necromancer any more -- the map exists, empty.
if ($rules -notmatch 'LegacyPromotions' -or $rules -match '\{ "Infinity Mage", "Necromancer" \}') {
    throw "ClassPromotionRules.LegacyPromotions must not fold 'Infinity Mage' into 'Necromancer': the Infinity Mage is a promotion of its own again."
}
if ($rules -notmatch 'public static string SanitizeLockedPromotion\(' -or
    $rules -notmatch 'LegacyPromotions\.TryGetValue\(saved, out string successor\)' -or
    $rules -notmatch 'return IsPromotionForSoul\(soul, saved\) && IsPromotionOpen\(saved\) \? saved : None;') {
    throw "SanitizeLockedPromotion must map legacy names to their successor and drop anything that is not a promotion of that Soul, or a subclass still being built (D-061)."
}

# --- SubclassPlayer: versioned, sanitised on load --------------------------------------------
if ($subclass -notmatch 'public const int SaveVersion = 1;' -or $subclass -notmatch 'tag\["SaveVersion"\] = SaveVersion;') {
    throw "SubclassPlayer must write SaveVersion."
}
if ($subclass -notmatch 'tag\.ContainsKey\("SaveVersion"\) \? tag\.GetInt\("SaveVersion"\) : 0') {
    throw "SubclassPlayer must treat a save without SaveVersion as version 0, not fail on it."
}
if ($subclass -notmatch 'ClassPromotionRules\.SanitizeLockedPromotion\(soul, saved\)') {
    throw "SubclassPlayer.LoadData must run every locked promotion through SanitizeLockedPromotion."
}
foreach ($pair in @(@('LockedWarriorPromotion', 'SoulId.Warrior'), @('LockedMagePromotion', 'SoulId.Mage'), @('LockedRangerPromotion', 'SoulId.Ranger'), @('LockedSummonerPromotion', 'SoulId.Summoner'))) {
    if ($subclass -notmatch ('GetSavedPromotion\(tag, "' + $pair[0] + '", ' + [regex]::Escape($pair[1]))) { throw "SubclassPlayer must sanitise $($pair[0]) against $($pair[1])." }
}
if ($subclass -notmatch 'Mod\.Logger\.Info\([\s\S]*?\[save\]') { throw "SubclassPlayer should log a migrated or dropped lock so a changed character can be explained." }

# --- PromotionRewardPlayer: versioned, roster-checked, deduplicated ---------------------------
if ($reward -notmatch 'public const int SaveVersion = 1;' -or $reward -notmatch 'tag\["SaveVersion"\] = SaveVersion;') {
    throw "PromotionRewardPlayer must write SaveVersion."
}
if ($reward -notmatch 'public static string SanitizeAwardedPromotion\(string name\)' -or
    $reward -notmatch 'return GetReward\(name\)\.ItemType != 0 \? name : null;') {
    throw "SanitizeAwardedPromotion must keep only names the reward roster knows."
}
if ($reward -match 'SanitizeAwardedPromotion\([\s\S]*?LegacyPromotions') {
    throw "Awarded promotions must not be mapped to a successor: the successor's reward was never handed out."
}
if ($reward -notmatch '!awardedPromotions\.Contains\(sanitized\)') { throw "PromotionRewardPlayer.LoadData must collapse duplicate awards." }

Write-Host "Save migration source smoke test passed."

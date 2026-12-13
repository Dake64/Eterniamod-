$ErrorActionPreference = "Stop"

# v1 scope: the passive tree shows only 3 subclass branches per base class. The rest
# are HIDDEN (not deleted) via a single allowlist in PassiveUI, so re-enabling a
# subclass later is just editing that set. This pins the v1 allowlist to source.
# 2026-12-12 (D-061): a branch also needs its subclass FINISHED (ClassPromotionRules.IsAffinityOpen,
# from ReleaseState); Shadow, the Necromancer's route, left the allowlist.

$repoRoot = Split-Path -Parent $PSScriptRoot
$ui = Get-Content -Raw (Join-Path $repoRoot "Content\UI\PassiveUI.cs")

# --- The allowlist exists and both draw paths honour it ----------------------
if ($ui -notmatch "V1VisibleAffinities") {
    throw "PassiveUI should gate visible branches through a V1VisibleAffinities allowlist."
}
if ($ui -notmatch "IsAffinityVisible") {
    throw "PassiveUI should expose an IsAffinityVisible helper."
}
if ($ui -notmatch 'private static bool IsAffinityVisible\(string affinity\) =>\s*V1VisibleAffinities\.Contains\(affinity\) &&\s*ClassPromotionRules\.IsAffinityOpen\(affinity\);') {
    throw "IsAffinityVisible must also ask ClassPromotionRules.IsAffinityOpen: a closed branch is never drawn (D-061)."
}

# GroupPassivesByAffinity (the radial branches) must filter by visibility.
$group = [regex]::Match(
    $ui,
    "private static List<AffinityGroup> GroupPassivesByAffinity\([\s\S]+?\n {8}\}",
    [System.Text.RegularExpressions.RegexOptions]::Singleline).Value
if ($group -notmatch "IsAffinityVisible") {
    throw "GroupPassivesByAffinity should hide non-v1 branches (filter by IsAffinityVisible)."
}

# GetAffinities (the sidebar meters) must filter by visibility too.
$affinities = [regex]::Match(
    $ui,
    "private static IEnumerable<AffinityInfo> GetAffinities\([\s\S]+?\n {8}\}",
    [System.Text.RegularExpressions.RegexOptions]::Singleline).Value
if ($affinities -notmatch "IsAffinityVisible") {
    throw "GetAffinities should hide non-v1 affinity meters (filter by IsAffinityVisible)."
}

# --- The allowlist contents: 3 per base class --------------------------------
$set = [regex]::Match(
    $ui,
    "V1VisibleAffinities\s*=\s*new HashSet<string>\s*\{[\s\S]+?\};",
    [System.Text.RegularExpressions.RegexOptions]::Singleline).Value

$visible = @(
    "Bleed", "Combo", "Defense",       # Warrior: Swordsman / Fighter / Guardian
    "Elemental",                       # Mage: Elementalist (the five elements live inside it)
    "Curse", "Infinity",               # Mage: Cursed Mage / Infinity Mage
    "Energy", "Bow", "Gun",            # Ranger
    "Beast", "Fusion", "Tech"          # Summoner: Beast Tamer / Advanced / Tech
)
$hidden = @(
    "Precision", "Rage", "Control",    # Warrior: Yoyo / Berserker / Stunner
    "Arcane", "Shadow",                # Mage: Arcane Bard / Necromancer (closed until finished, D-061)
    "Fire", "Ice", "Lightning", "Wind", "Earth",  # no longer spokes: nodes of Elemental (2026-09-19)
    "Music"                            # Ranger: Virtuoso
)

foreach ($a in $visible) {
    if ($set -notmatch ('"' + $a + '"')) {
        throw "v1 allowlist should include the shipped branch '$a'."
    }
}
foreach ($a in $hidden) {
    if ($set -match ('"' + $a + '"')) {
        throw "v1 allowlist must NOT include the hidden branch '$a'."
    }
}

Write-Host "Passive tree v1 visibility source smoke test passed."

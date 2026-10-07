$ErrorActionPreference = "Stop"

# THE DEEPENING must be ANNOUNCED. MechanicTier moves every subclass mechanic up a rung when
# Plantera and the Moon Lord die, and the Swordsman's execution changes behaviour outright --
# but it all happened in silence (owner, 2026-09-12: "cuando derroto a Plantera no me dice
# nada de la hemorragia que desbloquie"). This pins the ceremony that now fires, once per rung
# per character, and that its words match the numbers the code actually applies.

$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    return Get-Content -Raw $path
}

$deep   = Read-File (Join-Path $repoRoot "Content\Players\MechanicDeepeningPlayer.cs")
$cerem  = Read-File (Join-Path $repoRoot "Content\Systems\AwakeningCeremony.cs")
$banner = Read-File (Join-Path $repoRoot "Content\UI\PromotionBannerUI.cs")
$tierP  = Read-File (Join-Path $repoRoot "Content\Players\MechanicTierPlayer.cs")
$skill  = Read-File (Join-Path $repoRoot "Content\Players\SwordsmanSkillPlayer.cs")

# --- 1. Once per rung, per CHARACTER: the announced tier is saved --------------------------

if ($deep -notmatch 'tag\["AnnouncedMechanicTier"\] = announcedTier' -or
    $deep -notmatch 'tag\.GetInt\("AnnouncedMechanicTier"\)') {
    throw "MechanicDeepeningPlayer must save and load the announced tier, or the banner fires on every login."
}
if ($deep -notmatch ': MechanicTier\.Awakened;') {
    throw "A character saved before this existed must start at Awakened, so an old save still hears about the rung its world stands on."
}
if ($deep -notmatch 'announcedTier = tier;') {
    throw "The announced tier must be raised when the ceremony fires."
}

# --- 2. Gated: local player, a PROMOTED subclass, and never over the Awakening ------------

if ($deep -notmatch 'Main\.dedServ \|\| Player\.whoAmI != Main\.myPlayer') {
    throw "The deepening is UI: local player only, never on a dedicated server."
}
if ($deep -notmatch 'ClassPromotionRules\.IsPromotionForSoul\(soul\.ActiveSoul, subclass\)' -or
    $deep -notmatch 'subclass != ClassPromotionRules\.None' -or
    $deep -notmatch 'subclass != baseClass') {
    throw "The deepening must wait for a real promotion (not None, not the bare base class), the same test PromotionRewardPlayer uses."
}
if ($deep -notmatch 'AwakeningCeremony\.IsRunning \|\| PromotionBannerUI\.IsShowing') {
    throw "The deepening must queue behind a running Awakening / a banner still on screen."
}
if ($deep -notmatch 'AwakeningCeremony\.BeginDeepening\(subclass, tier\)') {
    throw "MechanicDeepeningPlayer should fire the ceremony through AwakeningCeremony.BeginDeepening."
}

# --- 3. The ceremony reuses the Awakening, with its own eyebrow, and repeats itself in chat --

if ($cerem -notmatch 'public static bool BeginDeepening\(string subclass, int tier\)') {
    throw "AwakeningCeremony needs a BeginDeepening entry point."
}
if ($cerem -notmatch 'eyebrow: "YOUR MECHANIC DEEPENS"') {
    throw "The deepening banner must say YOUR MECHANIC DEEPENS, not THE SOUL HAS CHOSEN."
}
if ($cerem -notmatch 'Main\.NewText\(\$"Your mechanic deepens: \{title\}') {
    throw "The deepening must be repeated in chat (a boss just died; the banner is easy to miss)."
}
if ($banner -notmatch 'string eyebrow = AwakeningEyebrow\)' -or
    $banner -notmatch 'public static bool IsShowing => remainingTicks > 0;' -or
    $banner -notmatch 'eyebrowLine,') {
    throw "PromotionBannerUI must take an eyebrow, draw it, and expose IsShowing."
}

# --- 4. The Swordsman's words match the execution's real numbers ------------------------

$radiusHem = [int][regex]::Match($skill, "RadiusHemorrhage = (\d+)f").Groups[1].Value
$radiusAnn = [int][regex]::Match($skill, "RadiusAnnihilation = (\d+)f").Groups[1].Value
$threshold = [double][regex]::Match($skill, "return ([\d.]+)f \+ [\d.]+f \* soulTier;").Groups[1].Value

$hemTiles = [int]($radiusHem / 16)
$annTiles = [int]($radiusAnn / 16)
$pct = [int]($threshold * 100)

if ($cerem -notmatch '"HEMORRHAGE"' -or $cerem -notmatch "bleeds everything within $hemTiles tiles BY ITSELF") {
    throw "The Swordsman's Plantera lesson must be titled HEMORRHAGE and quote the real Hemorrhage radius ($hemTiles tiles)."
}
if ($cerem -notmatch '"ANNIHILATION"' -or $cerem -notmatch "reaches $annTiles tiles and outright KILLS anything under $pct% life") {
    throw "The Swordsman's Moon Lord lesson must be titled ANNIHILATION and quote the real radius ($annTiles tiles) and threshold ($pct%)."
}

# --- 5. Every subclass the tier actually touches has a lesson, with the tier's own numbers --

$playerToSubclass = @{
    "CrimsonTrailPlayer"     = "Swordsman"
    "FighterPlayer"          = "Fighter"
    "GuardianPlayer"         = "Guardian"
    "ElementalistPlayer"     = "Elementalist"
    "NecromancerPlayer"      = "Necromancer"
    "EnergyShooterPlayer"    = "Energy Gunner"
    "ArcherPlayer"           = "Archer"
    "GunslingerPlayer"       = "Gunslinger"
    "BeastTamerPlayer"       = "Beast Tamer"
    "AdvancedSummonerPlayer" = "Advanced Summoner"
    "TechSummonerPlayer"     = "Tech Summoner"
}

$lessons = [regex]::Match($cerem, "string how = subclass switch\s*\{(.*?)\n\s*\};", 'Singleline').Groups[1].Value
if ([string]::IsNullOrEmpty($lessons)) { throw "TryDeepening should build the lesson from a 'subclass switch'." }

foreach ($m in [regex]::Matches($tierP, "GetModPlayer<(\w+)>\(\)")) {
    $p = $m.Groups[1].Value
    if (-not $playerToSubclass.ContainsKey($p)) { throw "MechanicTierPlayer touches $p, which this test does not map to a subclass -- add it." }
    $sub = $playerToSubclass[$p]
    if ($lessons -notmatch "`"$sub`" =>") {
        throw "MechanicTierPlayer deepens $sub, but the ceremony has no lesson for it -- that player would be told nothing."
    }
}

# The generic numbers are the tier's numbers: +20% build, x0.85 decay, +10% payoff, +1 s per step.
if ($tierP -notmatch '0\.20f \* steps' -or $tierP -notmatch '0\.15f \* steps' -or
    $tierP -notmatch '0\.10f \* steps' -or $tierP -notmatch '60 \* steps') {
    throw "MechanicTierPlayer's shared curves moved; update the lesson numbers in AwakeningCeremony.TryDeepening and this test."
}
if ($cerem -notmatch 'int gain = 20 \* steps;' -or $cerem -notmatch 'int slower = 15 \* steps;' -or
    $cerem -notmatch 'int power = 10 \* steps;') {
    throw "The lesson's numbers must mirror MechanicTierPlayer (20 / 15 / 10 per step)."
}

# A subclass the tier does nothing for gets NO banner rather than a false promise.
if ($cerem -notmatch '_ => null,' -or $cerem -notmatch 'return how != null;') {
    throw "TryDeepening must return false for a subclass the tier does not touch."
}

Write-Host "Mechanic deepening source smoke test passed (Hemorrhage $hemTiles tiles, Annihilation $annTiles tiles / $pct%)."

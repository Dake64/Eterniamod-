$ErrorActionPreference = "Stop"

# Crimson Trail (Rastro Carmesi) is the Swordsman's EXCLUSIVE resource:
#  - it only exists while an active Swordsman (Warrior Soul + Swordsman subclass),
#  - it is earned in combat (applying bleed / hitting bleeding enemies),
#  - it has NO automatic regeneration,
#  - it is spent only by a Swordsman technique bound to the class Skill key,
#  - it is shown via its own on-screen bar,
#  - its logic is kept separate from the bleed system.

$repoRoot = Split-Path -Parent $PSScriptRoot
$contentRoot = Join-Path $repoRoot "Content"

$resource = Get-Content -Raw (Join-Path $contentRoot "Players\CrimsonTrailPlayer.cs")
$swordsman = Get-Content -Raw (Join-Path $contentRoot "Players\SwordsmanPlayer.cs")
$skill = Get-Content -Raw (Join-Path $contentRoot "Players\SwordsmanSkillPlayer.cs")
$ui = Get-Content -Raw (Join-Path $contentRoot "UI\CrimsonTrailUI.cs")

# --- Resource: Swordsman-only, no auto-regen, persisted ---------------------
if ($resource -notmatch "public int CrimsonTrail" -or
    $resource -notmatch "MaxCrimsonTrail") {
    throw "CrimsonTrailPlayer should expose the CrimsonTrail resource with a cap."
}

if ($resource -notmatch "IsActiveSwordsman\(\)") {
    throw "CrimsonTrail should only exist for an active Swordsman."
}

if ($resource -notmatch "CrimsonTrail = 0") {
    throw "CrimsonTrail should reset to 0 when the player is not an active Swordsman."
}

# The clear MUST live in PostUpdate, not ResetEffects: ResetEffects runs before the class Soul
# re-activates each frame, so gating the wipe on IsActiveSwordsman() there wiped the resource the
# instant it was earned (playtest bug 2026-07-16).
if ($resource -notmatch "public override void PostUpdate") {
    throw "CrimsonTrail should be cleared in PostUpdate (late), not ResetEffects."
}

# It must never regenerate on its own -- the only gain is Add(), called from combat hooks.
if ($resource -match "CrimsonTrail \+=" -and $resource -notmatch "public void Add") {
    throw "CrimsonTrail must not regenerate automatically; the only gain is Add()."
}

if ($resource -notmatch "public void Add\(" -or
    $resource -notmatch "public bool TrySpend\(") {
    throw "CrimsonTrailPlayer should expose Add(...) and TrySpend(...)."
}

if ($resource -notmatch 'tag\["CrimsonTrail"\]' -or
    $resource -notmatch "SaveData" -or
    $resource -notmatch "LoadData") {
    throw "CrimsonTrailPlayer should persist the resource via SaveData/LoadData."
}

# --- Earned in combat via the Swordsman on-hit hook -------------------------
if ($swordsman -notmatch "GetModPlayer<CrimsonTrailPlayer>\(\)" -or
    $swordsman -notmatch "\.Add\(") {
    throw "SwordsmanPlayer should grant Crimson Trail on bleed hits."
}

# Trail is banked ONLY from blood already running: the strike that opens a wound earns
# nothing. Both entry points (direct strike and the thrown slash) must bail on !wasBleeding
# BEFORE granting, or the subclass goes back to paying most for hit-and-move-on crowd farming.
$grants = [regex]::Matches($swordsman, 'if \(!wasBleeding\)')

if ($grants.Count -lt 2) {
    throw "Both the direct hit and the slash should refuse Trail when the target was not already bleeding."
}

foreach ($hook in @("OnHitNPCWithItem", "OnHitNPCWithProj")) {
    $body = [regex]::Match(
        $swordsman,
        "public override void $hook\([\s\S]+?\n\s{8}\}",
        [System.Text.RegularExpressions.RegexOptions]::Singleline).Value

    $bail = $body.IndexOf("if (!wasBleeding)")
    $grant = $body.IndexOf(".Add(")

    if ($bail -lt 0 -or $grant -lt 0 -or $bail -gt $grant) {
        throw "$hook should bail on a non-bleeding target before granting Crimson Trail."
    }

    # These hooks fire once PER ENEMY STRUCK, so a wide swing through a crowd banked once per
    # enemy it clipped -- +30 from a single swing, which is what made hordes fill instantly.
    $window = $body.IndexOf("CanBankTrail()")

    if ($window -lt 0 -or $window -gt $grant) {
        throw "$hook should pass the per-swing window before granting, or a cleave banks per enemy."
    }
}

if ($swordsman -notmatch "MaxTrailGainsPerWindow" -or
    $swordsman -notmatch "TrailWindowFrames") {
    throw "The per-swing cap should stay tunable through named constants."
}

# The old first-blood bonus paid DOUBLE for opening a wound -- the exact opposite of the rule.
if ($swordsman -match "FirstBloodGain") {
    throw "The first-blood bonus contradicts banking from existing bleed; it should stay removed."
}

# --- Standing bleed income ------------------------------------------------------
# Blood already drawn keeps paying, so the resource flows from the field bleeding rather
# than only from swinging at it.
$income = [regex]::Match(
    $swordsman,
    'public override void PostUpdate\(\)[\s\S]+?\n\s{8}\}',
    [System.Text.RegularExpressions.RegexOptions]::Singleline).Value

if ($income -notmatch "TrailPerBleedingEnemy") {
    throw "Bleeding enemies should feed the Trail over time, not only on hit."
}

if ($income -notmatch "BleedOwner != Player\.whoAmI") {
    throw "Only your own bleeds should pay you; another Warrior's bleed is their income."
}

# The Hemorrhage tier bleeds a whole 32-tile zone. Uncapped, an event would refill the bar
# faster than the technique's cooldown and turn it into a held button.
if ($income -notmatch "BleedingEnemyCap\(\)") {
    throw "Bleed income must be capped, or mass bleeding trivialises the technique's cost."
}

if ($swordsman -notmatch "MaxBleedingEnemiesCounted = 3") {
    throw "The bleed income cap should stay low; at 8 the technique refilled itself in ~6s."
}

# --- The tree must actually feed the subclass's own resource --------------------
# Every node above these was generic melee/bleed power: the signature mechanic had no
# passive support at all in its own branch.
foreach ($node in @("Blood Tithe", "Open Veins")) {
    if ($swordsman -notmatch [regex]::Escape($node)) {
        throw "The Bleed branch node '$node' should have a runtime effect on the Trail."
    }
}

if ($skill -notmatch "Merciless" -or $skill -notmatch "public int EffectiveCost") {
    throw "The execution's cost should be dynamic so Merciless and the keystone can move it."
}

# The keystone used to cost attack speed, which starved the very resource it sits on.
if ($skill -notmatch "Hemorrhagic Frenzy") {
    throw "The Bleed keystone should pay its price at the finisher, not with attack speed."
}

$ui = Get-Content -Raw (Join-Path $contentRoot "UI\CrimsonTrailUI.cs")

if ($ui -notmatch "EffectiveCost\(\)") {
    throw "The gauge's fire line must track the real cost, or it points at a stale number."
}

# --- Spent only by a Skill-key technique ------------------------------------
if ($skill -notmatch "ProcessTriggers") {
    throw "SwordsmanSkillPlayer should handle the technique in ProcessTriggers."
}

if ($skill -notmatch "IsActiveSwordsman\(\)") {
    throw "SwordsmanSkillPlayer should require an active Swordsman."
}

if ($skill -notmatch "EterniaKeybinds\.SkillKey") {
    throw "SwordsmanSkillPlayer should bind the technique to the class Skill key."
}

if ($skill -notmatch "TrySpend\(") {
    throw "The technique should consume Crimson Trail via TrySpend."
}

if ($skill -notmatch "SetCooldown\(") {
    throw "The technique should use the shared skill cooldown."
}

# 1 second (60 ticks), the owner's 2026-09-12 playtest call (it was 1.5 s). The 70-Trail cost
# is the real limiter; the timer only stops a double-press from eating two charges.
if ($skill -notmatch "public const int TechniqueCost = 70;") {
    throw "The Crimson Execution should cost 70 of the 100-point gauge (owner, 2026-09-12: 50 was reached too fast)."
}
if ($skill -notmatch "private const int TechniqueCooldown = 60;") {
    throw "The Crimson Execution cooldown should be 60 ticks (1 s)."
}

if ($skill -notmatch "SimpleStrikeNPC" -or
    $skill -notmatch "EXECUTE") {
    throw "The technique should deal the reborn EXECUTE burst to bleeding enemies."
}

# --- The key must never feel dead: loud feedback on EVERY failed press ---------
# Playtest 2026-07-16: the only feedback was tiny combat text, so the player read a
# non-firing press as "the key does nothing".
if ($skill -notmatch "ON COOLDOWN" -or
    $skill -notmatch "CRIMSON \{" -or
    $skill -notmatch "NOTHING BLEEDING") {
    throw "Every failed technique press should announce WHY it did not fire."
}

# The mod ships in English; player-facing strings must not drift into another language just
# because the author and I discuss it in Spanish. Matched as "any non-ASCII character" rather
# than by listing accented letters, so this file stays pure ASCII and cannot be corrupted by
# the UTF-8/ANSI mismatch in Windows PowerShell 5.1.
if ($skill -match '[^\x00-\x7F]') {
    throw "SwordsmanSkillPlayer contains non-ASCII text; player-facing strings should be English."
}

if ($skill -notmatch "SoundEngine\.PlaySound\(SoundID\.MenuClose") {
    throw "A denied technique press should play an audible sound, not just draw text."
}

# CombatText's dramatic flag is what makes the announcement big enough to notice.
if ($skill -notmatch "CombatText\.NewText\(Player\.Hitbox, color, text, true\)") {
    throw "Technique announcements should use dramatic (large) combat text."
}

# The target check MUST come before TrySpend: a mistimed press with nothing bleeding
# used to burn the full 50 Trail for zero effect.
$targetCheck = $skill.IndexOf("CountTargetsInRange(tier, radius) == 0")
$spend = $skill.IndexOf("TrySpend(")

if ($targetCheck -lt 0 -or $spend -lt 0 -or $targetCheck -gt $spend) {
    throw "The technique should verify a valid target BEFORE spending Crimson Trail."
}

# --- Hardmode escalation ladder ------------------------------------------------
# The Swordsman only exists in hardmode (subclasses resolve off Main.hardMode), so the
# power fantasy is staged across hardmode milestones, NOT pre-hardmode -> hardmode.
if ($skill -notmatch "TierFinisher" -or
    $skill -notmatch "TierHemorrhage" -or
    $skill -notmatch "TierAnnihilation") {
    throw "Crimson Execution should define its three hardmode escalation tiers."
}

# The gates themselves now live in the shared MechanicTier ladder, so the execution, the
# central Acc* growth and the Eternal's advice can never disagree about the player's progress.
if ($skill -notmatch "MechanicTier\.Current\(\)") {
    throw "Execution tiers should come from the shared MechanicTier ladder, not a private copy."
}

$tierLadder = Get-Content -Raw (Join-Path $contentRoot "Progression\MechanicTier.cs")

if ($tierLadder -notmatch "NPC\.downedPlantBoss" -or
    $tierLadder -notmatch "NPC\.downedMoonlord") {
    throw "The tiers should be gated on hardmode milestones (Plantera, Moon Lord)."
}

# Compare against code only -- the comments legitimately explain the Main.hardMode gate.
$skillCode = ($skill -split "`n" | Where-Object { $_ -notmatch '^\s*//' }) -join "`n"

if ($skillCode -match "Main\.hardMode") {
    throw "Do not gate a tier on Main.hardMode: the Swordsman already requires hardmode to exist."
}

# The radius must GROW with the tier, otherwise the endgame never feels different.
$radii = [regex]::Matches($skill, "Radius(?:Finisher|Hemorrhage|Annihilation) = (\d+)f") |
    ForEach-Object { [int]$_.Groups[1].Value }

if ($radii.Count -ne 3) {
    throw "Each tier should declare its own execution radius."
}

if (-not ($radii[0] -lt $radii[1] -and $radii[1] -lt $radii[2])) {
    throw "Execution radius should grow with each tier (finisher < hemorrhage < annihilation)."
}

# Owner, 2026-09-12: Hemorrhage 28 -> 32 tiles, Annihilation 40 -> 50 (Finisher stays at 20).
# Pinned in tiles so a future retune has to say so here too.
$tiles = $radii | ForEach-Object { $_ / 16 }
if ($tiles[0] -ne 20 -or $tiles[1] -ne 32 -or $tiles[2] -ne 50) {
    throw "Execution radii should be 20 / 32 / 50 tiles (320 / 512 / 800 px); found $($tiles -join ' / ')."
}

# Hemorrhage: the execution must draw its own blood instead of only finishing existing bleeds.
if ($skill -notmatch "tier >= TierHemorrhage" -or
    $skill -notmatch "bleed\.ApplyBleed\(npc\)") {
    throw "From the Hemorrhage tier the execution should apply bleed to the whole zone itself."
}

# --- The guardrail that keeps the mod playable ---------------------------------
# Annihilation instant-kills. If bosses were not exempt, one key press would delete every
# boss fight in the mod, Prototype-01 included.
if ($skill -notmatch "IsBossLike") {
    throw "Annihilation must recognise bosses so it can exempt them."
}

$bossLike = [regex]::Match(
    $skill,
    'static bool IsBossLike\([\s\S]+?\n\s*\}',
    [System.Text.RegularExpressions.RegexOptions]::Singleline).Value

if ($bossLike -notmatch "npc\.boss" -or
    $bossLike -notmatch "ShouldBeCountedAsBoss") {
    throw "IsBossLike should cover both npc.boss and NPCID.Sets.ShouldBeCountedAsBoss."
}

$wiped = [regex]::Match(
    $skill,
    'bool wiped =[\s\S]+?;',
    [System.Text.RegularExpressions.RegexOptions]::Singleline).Value

if ($wiped -notmatch "!IsBossLike\(npc\)") {
    throw "The instant kill MUST exempt bosses -- otherwise the skill deletes every boss fight."
}

if ($wiped -notmatch "tier >= TierAnnihilation") {
    throw "The instant kill should only exist at the endgame Annihilation tier."
}

# Soul Ascension is the payoff dial on the endgame tier.
if ($skill -notmatch "SoulAscensionPlayer" -or
    $skill -notmatch "AnnihilationThreshold") {
    throw "The annihilation threshold should scale with Soul Ascension."
}

# --- Dedicated on-screen gauge ----------------------------------------------
# Since 2026-12-19 it is A DROP OF BLOOD, not a bar (the owner: "que sea una gota y cada vez se vea
# mas sangrienta", then "la B pero agregarle gotas de diferentes tamanos alrededor"): the drop
# fills, and every 20 Trail another drop of its own size lands beside it. It sits beside the
# player, clear of the Warrior's Combo over the head, and is kept on screen.
if ($ui -notmatch "class CrimsonTrailUI\s*:\s*ModSystem" -or
    $ui -notmatch "IsActiveSwordsman\(\)" -or
    $ui -notmatch "EterniaUI\.ShouldDrawWorldOverlay\(player\)") {
    throw "CrimsonTrailUI should draw a Swordsman-only gauge, hidden behind open panels."
}
if ($ui -match "DrawFloatingResourceBar") { throw "The Crimson Trail is a drop of blood now (2026-12-19), not the bar." }
if ($ui -notmatch "private static void DrawDrop\(" -or $ui -notmatch "DrawDrop\(spriteBatch, pixel, x, y, DropWidth, DropHeight, shown,") { throw "The Trail fills a drop of blood (DrawDrop)." }
# Small since 2026-12-20 (the owner, on seeing it full: "hazla mas pequena"): a 9x13 drop, the drops
# round it 3x4 to 5x8 -- it was 15x21 with drops up to 9x13, nearly a player tall.
if ($ui -notmatch "private const int DropWidth = 9;" -or $ui -notmatch "private const int DropHeight = 13;") { throw "The drop is small: 9x13 art pixels (2026-12-20)." }
if ($ui -notmatch "\(20, 3, 5," -or $ui -notmatch "\(40, 5, 7," -or $ui -notmatch "\(60, 3, 4," -or $ui -notmatch "\(80, 5, 6," -or $ui -notmatch "\(100, 5, 8,") { throw "Every 20 Trail another small drop, each its own size, lands beside it (20, 40, 60, 80, 100)." }
if ($ui -notmatch "EterniaUI\.ClampWorldAnchored\(") { throw "The drop and the drops round it are kept on screen (ClampWorldAnchored)." }
# The owner's playtest (2026-12-19): the drop sat ON the player -- `world - Main.screenPosition` is
# only right at 100% zoom and interface scale. It places itself where the player really is
# (EterniaUI.WorldToUI), and where its left has no room it moves to the right, never onto the player.
if ($ui -notmatch "EterniaUI\.WorldToUI\(player\.Left\)" -or $ui -notmatch "EterniaUI\.WorldToUI\(player\.Right\)") { throw "The drop must sit beside where the player really is on the screen (EterniaUI.WorldToUI)." }
if ($ui -match "Main\.screenPosition") { throw "The drop must not place itself with world - Main.screenPosition (wrong at any zoom or interface scale but 100%)." }
if ($ui -notmatch "anchorX = rightEdge\.X \+ ClusterGap \+ ClusterLeft;") { throw "With no room on the left, the drop moves to the player's right, not onto the player." }
$toolkit = Get-Content -Raw (Join-Path $contentRoot "UI\EterniaUI.cs")
if ($toolkit -notmatch "Vector2\.Transform\(world - Main\.screenPosition, Main\.GameViewMatrix\.TransformationMatrix\) / Main\.UIScale") { throw "EterniaUI.WorldToUI must go through the game's zoom and the interface scale." }
if ($ui -notmatch "EterniaUI\.GuardedDraw\(") { throw "A fault in the drop must not take the interface layer down (GuardedDraw)." }
if ($ui -notmatch '"SET KEY"' -or $ui -match '"Press |\$"Press ') { throw "The gauge never prints the skill key; it says SET KEY only when the key is unbound." }

# --- The keystone must not be applied twice (audit finding) ---------------------
# KeystonePlayer is the single central place that applies the Hemorrhagic Frenzy melee bonus.
# SwordsmanPlayer applied it a SECOND time this session, stacking to +40%. It must not.
if ($swordsman -match "HasKeystone\(.Hemorrhagic Frenzy.\)[\s\S]{0,120}GetDamage\(DamageClass\.Melee\)") {
    throw "SwordsmanPlayer must not apply the Hemorrhagic Frenzy melee bonus; KeystonePlayer already does."
}

# The keystone's price is the +25 execution cost, NOT an attack-speed penalty (which would
# starve the Crimson Trail). The Bleed case in KeystonePlayer must not slow attacks.
$keystone = Get-Content -Raw (Join-Path $contentRoot "Players\KeystonePlayer.cs")
$bleedCase = [regex]::Match($keystone,
    'case "Bleed":[\s\S]+?break;',
    [System.Text.RegularExpressions.RegexOptions]::Singleline).Value

if ($bleedCase -match "GetAttackSpeed") {
    throw "The Bleed keystone must not cut attack speed; its cost is the +25 execution price."
}

# --- Hemorrhage OPENS the unbled; only what already bled takes the cut --------------------
#
# Owner, 2026-09-12: at Hemorrhage a foe that had never bled died to the press ("eso deberia
# hacerlo en aniquilacion, no en hemorragia"). The execution applied its own bleed and then
# struck everything it had just opened, so the burst (hundreds of damage with the Bleed
# branch, x2-x2.5 in the armour ladder) read as Annihilation leaking down a tier.
$loop = [regex]::Match($skillCode, "foreach \(NPC npc in Main\.npc\)\s*\{(?:(?!return annihilated).)*", 'Singleline').Value
$loop = [regex]::Match($skillCode, "int annihilated = 0;.*?return annihilated;", 'Singleline').Value
if ([string]::IsNullOrEmpty($loop)) { throw "Could not find PerformCrimsonExecution's loop." }

$readAt = $loop.IndexOf("bool wasBleeding = npc.HasBuff(bleedType);")
$openAt = $loop.IndexOf("bleed.ApplyBleed(npc);")
if ($readAt -lt 0 -or $openAt -lt 0 -or $readAt -gt $openAt) {
    throw "The execution must read whether the foe was ALREADY bleeding before Hemorrhage opens it."
}
if ($loop -notmatch "if \(wasBleeding\)\s*\{\s*npc\.SimpleStrikeNPC\(\s*executeDamage,") {
    throw "The burst must only strike a foe that was already bleeding; a fresh foe is opened for the next press, never cut by this one."
}
# Annihilation's wipe is deliberately NOT gated on wasBleeding: under the threshold, it dies.
$wipe = [regex]::Match($loop, "bool wiped =(.*?);", 'Singleline').Groups[1].Value
if ($wipe -match "wasBleeding" -or $wipe -notmatch "tier >= TierAnnihilation") {
    throw "Annihilation's threshold kill must not depend on whether the wound was old or new."
}
if ($loop -notmatch '"OPENED"') {
    throw "A foe the press only opened should say OPENED, so the tier's rule is readable on the target."
}

Write-Host "Crimson Trail source smoke test passed."

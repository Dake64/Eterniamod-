$ErrorActionPreference = "Stop"

# EXP is split by DAMAGE SHARE (owner, 2026-09-13: "la exp se reparte en base a quien hizo mas
# dano"). Vanilla only remembers who touched an NPC, never how much, so the mod tallies every
# strike where the authority applies it and divides the kill's EXP by each active player's share.

$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    return Get-Content -Raw $path
}

$global = Read-File (Join-Path $repoRoot "Content\Globals\EterniaGlobalNPC.cs")
$bleed  = Read-File (Join-Path $repoRoot "Content\NPCs\BleedGlobalNPC.cs")

# --- 1. The tally: every strike, on the authority only, overkill excluded --------------------

$hitEffect = [regex]::Match($global, "public override void HitEffect\(NPC npc, NPC\.HitInfo hit\)(.*?)\n        \}", 'Singleline').Groups[1].Value
if ([string]::IsNullOrEmpty($hitEffect)) { throw "EterniaGlobalNPC needs HitEffect to tally each strike (it runs inside StrikeNPC on the server and in singleplayer)." }
if ($hitEffect -notmatch 'Main\.netMode == NetmodeID\.MultiplayerClient') {
    throw "A multiplayer client must not tally (it runs HitEffect for its own prediction and for relayed strikes)."
}
if ($hitEffect -notmatch 'npc\.life < 0 \? hit\.Damage \+ npc\.life : hit\.Damage') {
    throw "The tally must exclude overkill: life is already reduced when HitEffect runs."
}
if ($hitEffect -notmatch 'RecordDamage\(npc, npc\.lastInteraction') {
    throw "The strike is credited to npc.lastInteraction (the DamageNPC handler marks the sender before StrikeNPC)."
}

$record = [regex]::Match($global, "public void RecordDamage\(NPC npc, int player, float amount\)(.*?)\n        \}", 'Singleline').Groups[1].Value
if ($record -notmatch 'Main\.netMode == NetmodeID\.MultiplayerClient' -or $record -notmatch 'damageByPlayer \?\?= new float\[Main\.maxPlayers\];') {
    throw "RecordDamage must be a no-op on multiplayer clients and allocate the tally lazily."
}

# The wound's damage-over-time is the owner's damage too.
if ($bleed -notmatch 'RecordDamage\(npc, owner\.whoAmI, bleedDamage / 60f\)') {
    throw "The bleed DoT must be credited to the wound's owner, a sixtieth per tick (lifeRegen is per second)."
}

# --- 2. The split: proportional, rounded, at least 1, active players only -----------------

$split = [regex]::Match($global, "private IEnumerable<\(int player, int share\)> SplitExperience\(NPC npc, int exp\)(.*?)\n        \}", 'Singleline').Groups[1].Value
if ([string]::IsNullOrEmpty($split)) { throw "EterniaGlobalNPC needs SplitExperience(npc, exp)." }
if ($split -notmatch 'System\.Math\.Round\(exp \* \(damageByPlayer\[i\] / total\)\)') {
    throw "Each share is exp x (player's damage / total damage), rounded."
}
if ($split -notmatch 'System\.Math\.Max\(1, share\)') {
    throw "A participant who did damage never gets 0 EXP."
}
if ($split -notmatch 'if \(!Main\.player\[i\]\.active \|\| damageByPlayer\[i\] <= 0f\)') {
    throw "Only ACTIVE players who did damage take a share (a disconnected player's slice goes back to the pot)."
}
# Nothing tallied -> the old behaviour: the last player to touch it.
if ($split -notmatch 'if \(total <= 0f\)' -or $split -notmatch 'yield return \(killer, exp\);') {
    throw "With nothing tallied the kill's EXP must fall back to npc.lastInteraction, as before."
}

# --- 3. Delivery: one packet per participant, or local award in singleplayer ----------------

$onKill = [regex]::Match($global, "public override void OnKill\(NPC npc\)(.*?)\n        \}", 'Singleline').Groups[1].Value
if ($onKill -notmatch 'foreach \(\(int player, int share\) in SplitExperience\(npc, exp\)\)') {
    throw "OnKill must award through SplitExperience."
}
if ($onKill -notmatch 'packet\.Write\(share\);\s*packet\.Send\(player\);') {
    throw "On the server each participant is sent their own slice."
}
if ($onKill -notmatch 'Main\.player\[player\]\.GetModPlayer<EterniaLevelPlayer>\(\)\.AddExperience\(share\)') {
    throw "In singleplayer the slice is applied directly through AddExperience."
}

Write-Host "Experience share source smoke test passed."

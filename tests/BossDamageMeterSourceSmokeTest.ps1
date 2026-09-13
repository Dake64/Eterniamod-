$ErrorActionPreference = "Stop"

# The boss damage meter (owner, 2026-09-13: "cuando hay un boss muestre un grafico de dano como
# en WoW para ver quien hace mas dano"). The authority (server / singleplayer) keeps the running
# per-player totals of the current fight and publishes them; every client draws the last
# snapshot as ranked bars. This pins the data path and the shape of the panel.

$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    return Get-Content -Raw $path
}

$meter  = Read-File (Join-Path $repoRoot "Content\Systems\BossDamageMeter.cs")
$ui     = Read-File (Join-Path $repoRoot "Content\UI\BossDamageMeterUI.cs")
$global = Read-File (Join-Path $repoRoot "Content\Globals\EterniaGlobalNPC.cs")
$mod    = Read-File (Join-Path $repoRoot "ETERNIA.cs")
$codex  = Read-File (Join-Path $repoRoot "Content\Progression\BossCodex.cs")

# --- 1. What counts as "the fight": a boss, or any piece of one -----------------------------

if ($codex -notmatch 'public static bool IsFightMember\(int npcType\)') {
    throw "BossCodex needs IsFightMember(type) so worm segments and the Twins' halves count as the fight."
}
if ($meter -notmatch 'npc\.boss \|\| BossCodex\.IsFightMember\(npc\.type\)') {
    throw "BossDamageMeter.IsFightNpc must accept a boss OR a BossCodex fight member."
}

# --- 2. The tally feeds the meter, on the authority only ------------------------------------

if ($global -notmatch 'Systems\.BossDamageMeter\.RecordFightDamage\(npc, player, amount\);') {
    throw "EterniaGlobalNPC.RecordDamage must also feed the fight meter (same numbers as the EXP split)."
}
$record = [regex]::Match($meter, "public static void RecordFightDamage\(NPC npc, int player, float amount\)(.*?)\n        \}", 'Singleline').Groups[1].Value
if ($record -notmatch 'Main\.netMode == NetmodeID\.MultiplayerClient \|\| !IsFightNpc\(npc\)') {
    throw "RecordFightDamage must be a no-op on multiplayer clients and for non-fight NPCs."
}
if ($record -notmatch 'if \(!fightActive\)\s*\{\s*Begin\(npc\);') {
    throw "A strike on the tick the fight begins must open the fight, or the first blow is lost."
}

# --- 3. Lifecycle: begins when a fight NPC lives, publishes 3x/s, ends with a final snapshot --

if ($meter -notmatch 'private const int BroadcastEvery = 20;') {
    throw "The meter should publish every 20 ticks (three times a second), not every tick."
}
$post = [regex]::Match($meter, "public override void PostUpdateNPCs\(\)(.*?)\n        \}", 'Singleline').Groups[1].Value
if ($post -notmatch 'if \(alive == null\)\s*\{\s*fightActive = false;\s*Publish\(final: true\);') {
    throw "When no fight NPC is alive the meter must close the fight with a FINAL snapshot."
}
if ($post -notmatch 'if \(\+\+sinceBroadcast >= BroadcastEvery\)') {
    throw "Live snapshots go out on the broadcast cadence."
}
$publish = [regex]::Match($meter, "private void Publish\(bool final\)(.*?)\n        \}", 'Singleline').Groups[1].Value
if ($publish -notmatch 'EterniaMessageType\.DamageMeter' -or $publish -notmatch 'packet\.Send\(\);') {
    throw "On the server Publish must broadcast a DamageMeter packet to every client."
}
if ($publish -notmatch 'Receive\(final, elapsed, fightName, fightTotals\);') {
    throw "In singleplayer Publish must write the snapshot directly (the authority is the viewer)."
}
if ($mod -notmatch 'case EterniaMessageType\.DamageMeter:' -or $mod -notmatch 'BossDamageMeter\.Read\(reader\);') {
    throw "Clients must read the DamageMeter packet into the snapshot."
}

# --- 4. The panel: ranked bars scaled to the leader, share and DPS, lingers after the kill --

if ($ui -notmatch '"Eternia: Boss Damage Meter"') {
    throw "The meter needs its own interface layer."
}
if ($ui -notmatch 'rows\.Sort\(\(a, b\) => b\.damage\.CompareTo\(a\.damage\)\);') {
    throw "Rows must be ranked by damage, highest first."
}
if ($ui -notmatch '\(damage / top\)') {
    throw "Each bar is scaled against the top damage dealer (the leader's bar is full)."
}
if ($ui -notmatch 'damage / total \* 100f:0\}%' -or $ui -notmatch 'Compact\(damage / seconds\)\}/s') {
    throw "Each row shows the share of the total and the DPS over the fight."
}
if ($ui -notmatch 'private const int LingerTicks = 600;') {
    throw "The final tally should linger ten seconds so it can be read."
}
if ($ui -notmatch 'if \(player == local\.whoAmI\)') {
    throw "The local player's own row should be highlighted."
}

Write-Host "Boss damage meter source smoke test passed."

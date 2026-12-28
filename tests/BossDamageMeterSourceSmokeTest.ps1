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
$report = Read-File (Join-Path $repoRoot "Content\Players\FightReportPlayer.cs")
$guardianSkill = Read-File (Join-Path $repoRoot "Content\Players\GuardianSkillPlayer.cs")
$fighterSkill  = Read-File (Join-Path $repoRoot "Content\Players\FighterSkillPlayer.cs")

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
if ([regex]::Matches($ui, 'Bar\(spriteBatch, .+, damage / top, color\);').Count -ne 2) {
    throw "Each bar is scaled against the top damage dealer (the leader's bar is full)."
}
if ($ui -notmatch 'damage / total \* 100f:0\}%' -or $ui -notmatch 'Compact\(damage / seconds\)\}/s') {
    throw "Each row shows the share of the total and the DPS over the fight."
}
if ($ui -notmatch 'private const int LingerTicks = 600;') {
    throw "The final tally should linger ten seconds so it can be read."
}
if ($ui -notmatch 'DrawRow\(.+, player == local\.whoAmI\);' -or $ui -notmatch 'if \(you\)\s*\{\s*EterniaUI\.DrawChamferedBorder\(spriteBatch, row,') {
    throw "The local player's own row should be highlighted."
}

# --- 5. YOUR FIGHT (0.4): the card under the final tally, from the local player's own count --
# Owner, 2026-09-18 ("solo necesito verificar bien el balanceado del escudero"): once the boss
# is dead the meter grows a card with the boss's rarity, the hits you took and what they cost,
# your deaths, the Escudero's Retaliations (absorbed -> returned) and the Peleador's gates and
# peak Combo. FightReportPlayer counts on the local client with the meter's own fight rule.

if ($report -notmatch 'BossDamageMeter\.IsFightNpc\(Main\.npc\[i\]\)') {
    throw "FightReportPlayer must use the meter's fight rule (IsFightNpc) so both begin and end on the same NPCs."
}
if ($report -notmatch 'if \(Player\.whoAmI != Main\.myPlayer\)\s*\{\s*return;') {
    throw "The report counts on the local client only."
}
if ($report -notmatch 'public override void PostUpdate\(\) => Track\(\);' -or $report -notmatch 'public override void UpdateDead\(\) => Track\(\);') {
    throw "The report must keep tracking while dead (PostUpdate does not run then): PostUpdate and UpdateDead both call Track()."
}
if ($report -notmatch 'if \(alive == null\)\s*\{\s*frozenElapsed = \(int\)\(Main\.GameUpdateCount - StartTick\);\s*Tracking = false;') {
    throw "When no fight NPC is alive the report freezes for the card to read."
}
if ($report -notmatch 'public override void OnHurt\(Player\.HurtInfo info\)' -or $report -notmatch 'HitsTaken\+\+;\s*DamageTaken \+= info\.Damage;') {
    throw "Every blow taken during the fight counts: hits and damage."
}
if ($report -notmatch 'public override void Kill\(' -or $report -notmatch 'Deaths\+\+;') {
    throw "Deaths during the fight count."
}
if ($report -notmatch 'if \(fighter\.Combo > PeakCombo\)') {
    throw "The Peleador's peak Combo is tracked every tick of the fight."
}
if ($report -notmatch 'public void RecordRetaliation\(int absorbed, int dealt\)' -or $report -notmatch 'public void RecordGate\(\)') {
    throw "The subclasses report through RecordRetaliation(absorbed, dealt) and RecordGate()."
}
if ($guardianSkill -notmatch 'GetModPlayer<FightReportPlayer>\(\)\.RecordRetaliation\(absorbed, dealt\);') {
    throw "GuardianSkillPlayer.Retaliate must report what was absorbed and what the burst dealt."
}
if ($guardianSkill -notmatch 'GetModPlayer<FightReportPlayer>\(\)\.RecordReturned\(dealt\);') {
    throw "The aftershock's damage counts as returned too."
}
if ($fighterSkill -notmatch 'GetModPlayer<FightReportPlayer>\(\)\.RecordGate\(\);') {
    throw "FighterSkillPlayer.OpenGate must report the gate."
}
if ($ui -notmatch 'private static void CollectReport\(Player local\)' -or $ui -notmatch 'if \(!BossDamageMeter\.SnapshotFinal\)\s*\{\s*return;') {
    throw "The card is collected only for the FINAL tally (the boss is dead)."
}
if ($ui -notmatch 'if \(fight\.Tracking \|\| string\.IsNullOrEmpty\(fight\.BossName\)\)') {
    throw "No card while the report is still counting or before any fight."
}
if ($ui -notmatch '"YOUR FIGHT"') {
    throw "The card is titled YOUR FIGHT."
}
if ($ui -notmatch 'EterniaGlobalNPC\.GetRarityText\(fight\.BossRarity\)' -or $ui -notmatch 'EterniaGlobalNPC\.GetRarityColor\(fight\.BossRarity\)') {
    throw "The card names the boss's rarity in its colour."
}
foreach ($line in @('"HITS TAKEN"', '"DAMAGE TAKEN"', '"DEATHS"', '"RETALIATIONS"', '"ABSORBED > RETURNED"', '"GATES OPENED"', '"PEAK COMBO"')) {
    if ($ui -notmatch [regex]::Escape($line)) {
        throw "The card is missing its $line line."
    }
}
if ($ui -notmatch 'fight\.Retaliations > 0 \|\| local\.GetModPlayer<GuardianPlayer>\(\)\.IsActiveGuardian\(\)') {
    throw "The Escudero's lines show for a Guardian, or for anyone who actually Retaliated."
}
if ($ui -notmatch 'fight\.GatesOpened > 0 \|\| local\.GetModPlayer<FighterPlayer>\(\)\.IsActiveFighter\(\)') {
    throw "The Peleador's lines show for a Fighter, or for anyone who actually opened a gate."
}
if ($ui -notmatch 'int height = HeaderHeight \+ 8 \+ rows\.Count \* RowHeight \+ 8 \+ reportHeight;') {
    throw "The panel grows by the card's height so the card stays inside it."
}

# --- 6. The look (D-102, 2026-12-28; owner: "me gustaria que mejoraras esto visualmente") ----------
# The boss's face and the players', a bar only when there is someone to compare with, the damage per
# second as it goes, and numbers written the game's way whatever the computer's language ("2,45k").

$pulse = Read-File (Join-Path $repoRoot "Content\UI\DamagePulse.cs")

$compact = [regex]::Match($ui, "public static string Compact\(float value\)(.*?)\n        \}", 'Singleline').Groups[1].Value
if ([regex]::Matches($compact, 'CultureInfo\.InvariantCulture').Count -ne 3) {
    throw "Compact writes its decimals with the invariant culture: a Spanish computer showed 2,45k among English text."
}
if ($ui -notmatch 'npc\.GetBossHeadTextureIndex\(\)' -or $ui -notmatch 'TextureAssets\.NpcHeadBoss\[bossHead\]') {
    throw "The head shows the boss's own map face (a Prototype's is its form's)."
}
if ($ui -notmatch 'DrawPlayerHead\(Main\.Camera, who, .+Main\.GetPlayerHeadBordersColor\(who\)\);') {
    throw "Each row shows its player's face, with vanilla's own border colour: the map shares that picture."
}
if ($ui -notmatch 'private static bool Alone => rows\.Count == 1;') {
    throw "Alone there is nobody to compare with: no share and no bar that is always full."
}
$update = [regex]::Match($ui, "public override void UpdateUI\(GameTime gameTime\)(.*?)\n        \}", 'Singleline').Groups[1].Value
if ($update -notmatch 'pulse\.Read\(Main\.myPlayer\)') {
    throw "The pulse is read in UpdateUI, not while drawing: nothing is drawn while you are dead and those seconds would be lost."
}
if ($pulse -notmatch 'if \(BossDamageMeter\.SnapshotReceivedAt == lastReading\)\s*\{\s*return false;') {
    throw "The pulse reads each snapshot once."
}
if ($pulse -notmatch 'bool fresh = elapsed < ticks\[Window\] \|\| total < totals\[Window\];' -or $pulse -notmatch 'if \(fresh\)\s*\{\s*Clear\(\);') {
    throw "A new fight starts a new pulse."
}

Write-Host "Boss damage meter source smoke test passed."

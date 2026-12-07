$ErrorActionPreference = "Stop"

# MULTIPLAYER (2026-09-13, owner: "hazlo ahora"). The Warrior's bleed lived in GlobalNPC fields
# written only on the client that struck; the server -- the side that applies damage-over-
# time -- never saw a timer, so online the wound showed its icon and did nothing, and with it
# the whole Swordsman (Trail income, vs-bleeding bonuses, Hemorrhage). This pins the netcode
# that makes the wound server-authoritative, and the two server-side OnKill credits (Boss
# Codex, Grimoire kills) that used to be silently dropped on a dedicated server.

$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    return Get-Content -Raw $path
}

$mod    = Read-File (Join-Path $repoRoot "ETERNIA.cs")
$global = Read-File (Join-Path $repoRoot "Content\NPCs\BleedGlobalNPC.cs")
$bleed  = Read-File (Join-Path $repoRoot "Content\Players\WarriorBleedPlayer.cs")
$log    = Read-File (Join-Path $repoRoot "Content\Globals\BossLogGlobalNPC.cs")
$necro  = Read-File (Join-Path $repoRoot "Content\Globals\NecromancerKillGlobalNPC.cs")

# --- 1. ONE way to open a wound, on every side --------------------------------------------

if ($global -notmatch 'public static void Apply\(NPC target, int owner, int durationTicks, int damagePerTick, bool beast = false\)') {
    throw "BleedGlobalNPC needs a single Apply(target, owner, duration, damage) entry point shared by the client and the packet handler."
}
$apply = [regex]::Match($global, "public static void Apply\(.*?\n        \}", 'Singleline').Value
if ($apply -notmatch 'target\.buffImmune\[bleedType\] = false;') {
    throw "Apply must lift the buff immunity -- on the SERVER too, or worm bosses shrug the wound off online."
}
if ($apply -notmatch 'quiet: Main\.netMode == NetmodeID\.MultiplayerClient') {
    throw "On a multiplayer client AddBuff must be quiet: the ApplyBleed packet asks the server, a vanilla AddNPCBuff request would hit the server's immunity table."
}
foreach ($field in @('bleed.BleedTimer = durationTicks;', 'bleed.BleedOwner = owner;', 'bleed.BleedDamage = damagePerTick;')) {
    if ($apply -notmatch [regex]::Escape($field)) { throw "Apply must set '$field'." }
}

# The striking client no longer writes the wound by hand; it goes through Apply and, online,
# through the packet.
if ($bleed -match 'BleedTimer\s*=' -or $bleed -match 'target\.AddBuff\(') {
    throw "WarriorBleedPlayer must not write the wound directly any more; everything goes through BleedGlobalNPC.Apply."
}
if ($bleed -notmatch 'BleedGlobalNPC\.Apply\(target, Player\.whoAmI, duration, damagePerTick\);') {
    throw "ApplyBleedTo should open the wound through BleedGlobalNPC.Apply."
}
if ($bleed -notmatch 'if \(Main\.netMode == NetmodeID\.MultiplayerClient\)\s*\{\s*BleedGlobalNPC\.SendApply\(Mod, target, Player\.whoAmI, duration, damagePerTick\);') {
    throw "On a multiplayer client ApplyBleedTo must send the wound to the server (SendApply)."
}

# --- 2. The damage travels with the wound; the server never needs the passive tree --------

if ($bleed -notmatch 'public int BleedDamagePerTick\(\)' -or $bleed -notmatch 'HasActivePassive\("Rupture"\)') {
    throw "The striking client computes the wound's damage per tick (affinity curve + Rupture) and sends it."
}
$regen = [regex]::Match($global, "public override void UpdateLifeRegen\(.*?\n        \}", 'Singleline').Value
if ($regen -match 'GetModPlayer<EterniaStatsPlayer>' -or $regen -match 'GetBleedDamage\(') {
    throw "UpdateLifeRegen must tick the STORED BleedDamage, not recompute it from the owner's stats (the server does not know a remote player's tree)."
}
if ($regen -notmatch 'System\.Math\.Max\(1, BleedDamage\)') {
    throw "UpdateLifeRegen should use the stored BleedDamage."
}

# The server trusts the gate that opened the wound instead of re-checking the Soul.
if ($global -notmatch 'if \(Main\.netMode == NetmodeID\.Server\)\s*\{\s*return true;\s*\}') {
    throw "On the server TryGetActiveWarriorOwner must not require IsActiveWarrior(); a false negative there is the 'bleed does nothing online' bug."
}

# --- 3. The packet: server is the authority and relays ------------------------------------

foreach ($type in @('ApplyBleed', 'BossLogRecord', 'GrimoireKill')) {
    if ($mod -notmatch "(?m)^\s*$type,?\s*$") { throw "EterniaMessageType needs '$type'." }
}
$handler = [regex]::Match($mod, "case EterniaMessageType\.ApplyBleed:(.*?)case EterniaMessageType\.", 'Singleline').Groups[1].Value
if ([string]::IsNullOrEmpty($handler)) { throw "HandlePacket needs an ApplyBleed case." }
if ($handler -notmatch 'if \(Main\.netMode == NetmodeID\.Server\)\s*\{\s*owner = whoAmI;') {
    throw "The server must take the SENDER as the wound's owner, never the owner a client claims."
}
if ($handler -notmatch 'BleedGlobalNPC\.Apply\(Main\.npc\[target\], owner, duration, damagePerTick, beast\);') {
    throw "The ApplyBleed handler must open the wound through BleedGlobalNPC.Apply."
}
if ($handler -notmatch 'ignoreClient: whoAmI') {
    throw "The server must relay the wound to every OTHER client (ignoreClient: the sender)."
}
if ($handler -notmatch 'System\.Math\.Clamp\(duration' -or $handler -notmatch 'System\.Math\.Clamp\(damagePerTick') {
    throw "The server should clamp what a client sends (duration, damage)."
}

# --- 3b. The BEAST wound (2026-12-06) -------------------------------------------------------
# The Beast Tamer's beasts and whips put vanilla's Bleeding on foes -- a PLAYER debuff, so nothing
# bled. They now open the mod's wound as a BEAST wound: it ticks whatever the owner's class, at a
# fixed damage the server sets itself, travels in the same packet, and never takes over a
# Warrior's open wound.

if ($global -notmatch 'public bool BeastWound;' -or $global -notmatch 'public static readonly int BeastBleedDamage = GetBleedDamage\(0\);') {
    throw "BleedGlobalNPC needs the BeastWound flag and a fixed BeastBleedDamage (a Warrior's wound with no affinity)."
}
if ($apply -notmatch 'if \(beast && bleed\.BleedTimer > 0 && !bleed\.BeastWound\)\s*\{\s*return;' -or $apply -notmatch 'bleed\.BeastWound = beast;') {
    throw "Apply must mark a beast wound, and a beast wound must never replace a Warrior's open one."
}
if ($global -notmatch 'if \(BeastWound\)\s*\{\s*return true;') {
    throw "A beast wound must bleed whatever its owner's class (TryGetActiveWarriorOwner)."
}
$send = [regex]::Match($global, "public static void SendApply\(.*?\n        \}", 'Singleline').Value
if ($send -notmatch 'bool beast = false' -or $send -notmatch 'packet\.Write\(beast\);') {
    throw "SendApply must carry the beast flag in the packet."
}
if ($handler -notmatch 'bool beast = reader\.ReadBoolean\(\);' -or $handler -notmatch 'if \(beast\)\s*\{\s*damagePerTick = BleedGlobalNPC\.BeastBleedDamage;' -or $handler -notmatch 'beast: beast\)') {
    throw "The ApplyBleed handler must read the beast flag, set a beast wound's damage itself, and relay the flag."
}
$beastEntry = [regex]::Match($global, "private static void OpenBeastWoundOn\(.*?\n        \}", 'Singleline').Value
if ($beastEntry -notmatch 'Apply\(target, owner, durationTicks, BeastBleedDamage, beast: true\);' -or $beastEntry -notmatch 'if \(Main\.netMode == NetmodeID\.MultiplayerClient\)\s*\{\s*SendApply\(') {
    throw "OpenBeastWound must open the wound locally and, online, send it to the server."
}
foreach ($beast in @('RaptorMinion', 'SabertoothMinion', 'WyvernMinion', 'BloodfangWhipProjectile', 'FeralWhipProjectile', 'SavageWhipProjectile')) {
    $src = Read-File (Join-Path $repoRoot "Content\Projectiles\Summoner\$beast.cs")
    if ($src -notmatch 'if \(Projectile\.owner == Main\.myPlayer\)\s*\{\s*BleedGlobalNPC\.OpenBeastWound\(Mod, target, Projectile\.owner, \d+\);') {
        throw "$beast must open a beast wound from its owner's client only (BleedGlobalNPC.OpenBeastWound)."
    }
}

# --- 4. Server-side OnKill credits reach the players ----------------------------------------

if ($log -match 'if \(Main\.dedServ\)\s*\{\s*return;') {
    throw "BossLogGlobalNPC.OnKill must not bail on a dedicated server any more."
}
if ($log -notmatch 'npc\.playerInteraction\[i\]' -or $log -notmatch 'EterniaMessageType\.BossLogRecord') {
    throw "On the server the Boss Codex entry must be sent to every player who fought (playerInteraction)."
}
if ($mod -notmatch 'GetModPlayer<BossLogPlayer>\(\)\s*\.Record\(bossId, rarity, durationTicks\)') {
    throw "Clients must write the BossLogRecord they receive into their own codex."
}

if ($necro -notmatch 'EterniaMessageType\.GrimoireKill' -or $necro -notmatch 'npc\.lastInteraction') {
    throw "On the server a Grimoire kill must be credited to the killer through a packet."
}
if ($mod -notmatch 'GetModPlayer<NecromancerCollectionPlayer>\(\)\s*\.AddKill\(npcType\)') {
    throw "Clients must apply the GrimoireKill they receive."
}

Write-Host "Multiplayer bleed source smoke test passed."

$ErrorActionPreference = "Stop"

# WHAT THE OTHER CLIENTS SEE (0.4, item 4 of the owner's list). The skill keys are read on the
# owner's client alone, so the Bastion and the gates lived there alone: every other client's
# copy of the player never planted, never opened a gate, and -- the root of it -- resolved a
# promoted Guardian or Fighter to a plain Warrior, because the locked promotion was saved per
# player and synced to no one. This pins the three packets (the locks, the gate, the Bastion),
# the rule that a remote copy never decides or strikes, and the aura ring's synced radius and
# flash.

$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    return Get-Content -Raw $path
}

$mod      = Read-File (Join-Path $repoRoot "ETERNIA.cs")
$subclass = Read-File (Join-Path $repoRoot "Content\Players\SubclassPlayer.cs")
$fighter  = Read-File (Join-Path $repoRoot "Content\Players\FighterSkillPlayer.cs")
$guardian = Read-File (Join-Path $repoRoot "Content\Players\GuardianSkillPlayer.cs")
$aura     = Read-File (Join-Path $repoRoot "Content\Projectiles\Guardian\DefensiveAuraProjectile.cs")

# --- 1. The three messages exist ---------------------------------------------------------------
foreach ($message in @('SubclassSync', 'GateOpened', 'Bastion')) {
    if ($mod -notmatch "(?m)^\s+$message,?\s*$") { throw "EterniaMessageType is missing $message." }
    if ($mod -notmatch "case EterniaMessageType\.$message\:") { throw "HandlePacket has no case for $message." }
}

# --- 2. The locked promotion travels (tML's SyncPlayer / CopyClientState / SendClientChanges) --
if ($subclass -notmatch 'public override void SyncPlayer\(int toWho, int fromWho, bool newPlayer\)') { throw "SubclassPlayer must sync on join through SyncPlayer." }
$sync = [regex]::Match($subclass, 'public override void SyncPlayer\(int toWho, int fromWho, bool newPlayer\)([\s\S]+?)\n        \}').Groups[1].Value
if ($sync -notmatch 'EterniaMessageType\.SubclassSync' -or $sync -notmatch 'packet\.Send\(toWho, fromWho\);') { throw "SyncPlayer sends a SubclassSync packet to toWho/fromWho as given." }
foreach ($lock in @('lockedWarriorPromotion', 'lockedMagePromotion', 'lockedRangerPromotion', 'lockedSummonerPromotion')) {
    if ($sync -notmatch "packet\.Write\($lock \?\? ClassPromotionRules\.None\);") { throw "SyncPlayer must write $lock (never a null string)." }
}
if ($subclass -notmatch 'public override void CopyClientState\(ModPlayer targetCopy\)') { throw "CopyClientState keeps last frame's locks for the comparison." }
$changes = [regex]::Match($subclass, 'public override void SendClientChanges\(ModPlayer clientPlayer\)([\s\S]+?)\n        \}').Groups[1].Value
if ($changes -notmatch 'clone\.lockedWarriorPromotion != lockedWarriorPromotion' -or $changes -notmatch 'SyncPlayer\(toWho: -1, fromWho: Main\.myPlayer, newPlayer: false\);') { throw "SendClientChanges resyncs when a lock changes (the promotion, mid-session)." }
$receive = [regex]::Match($subclass, 'public void ReceiveLocks\(string warrior, string mage, string ranger, string summoner\)([\s\S]+?)\n        \}').Groups[1].Value
if ($receive -notmatch 'ClassPromotionRules\.SanitizeLockedPromotion\(SoulId\.Warrior, warrior\)') { throw "A received lock runs through the save's sanitiser." }

$subclassCase = [regex]::Match($mod, 'case EterniaMessageType\.SubclassSync:([\s\S]+?)(?=\n\s+case EterniaMessageType\.)').Groups[1].Value
if ($subclassCase -notmatch 'if \(Main\.netMode == NetmodeID\.Server\)\s*\{\s*who = whoAmI;') { throw "The server never trusts the player index a client claims (SubclassSync)." }
if ($subclassCase -notmatch 'subclass\.ReceiveLocks\(warrior, mage, ranger, summoner\);' -or $subclassCase -notmatch 'subclass\.SyncPlayer\(toWho: -1, fromWho: whoAmI, newPlayer: false\);') { throw "The server applies the locks and relays them to everyone but the sender." }

# --- 3. The gate travels ---------------------------------------------------------------------
$openGate = [regex]::Match($fighter, 'private void OpenGate\(int gate, int spent\)([\s\S]+?)\n        \}').Groups[1].Value
if ($openGate -notmatch 'Ceremony\(gate\);') { throw "OpenGate runs the shared world-side ceremony (sounds, rings)." }
if ($openGate -notmatch 'if \(Player\.whoAmI == Main\.myPlayer\)\s*\{\s*GateOpeningUI\.Fire\(gate, spent, Player\.Center\);[\s\S]{0,400}if \(Main\.netMode == NetmodeID\.MultiplayerClient\)\s*\{\s*SendGate\(Mod, Player\.whoAmI, gate, GateSpent, GateTicksLeft, ignoreClient: -1\);') { throw "The owner alone fires the screen and sends the gate (tier, spent, the timer as it left it)." }
if ($fighter -notmatch 'public static void SendGate\(Mod mod, int who, int gate, int spent, int ticksLeft, int ignoreClient\)') { throw "SendGate is static so the server can relay with the same code." }
$receiveGate = [regex]::Match($fighter, 'public void ReceiveGate\(int gate, int spent, int ticksLeft\)([\s\S]+?)\n        \}').Groups[1].Value
if ($receiveGate -notmatch 'if \(Player\.whoAmI == Main\.myPlayer \|\| gate < 1 \|\| gate > FighterGates\.Count \|\| ticksLeft <= 0\)\s*\{\s*return;') { throw "A gate packet never touches your own copy, and a bad gate is dropped." }
if ($receiveGate -notmatch 'GateTier = gate;' -or $receiveGate -notmatch 'GateTicksLeft = ticksLeft;' -or $receiveGate -notmatch 'openingTicks = GateOpeningUI\.TicksFor\(gate\);' -or $receiveGate -notmatch 'Ceremony\(gate\);') { throw "A remote copy sets the same state and runs the same ceremony." }
$gateCase = [regex]::Match($mod, 'case EterniaMessageType\.GateOpened:([\s\S]+?)(?=\n\s+case EterniaMessageType\.)').Groups[1].Value
if ($gateCase -notmatch 'who = whoAmI;' -or $gateCase -notmatch 'ReceiveGate\(gate, spent, ticksLeft\);' -or $gateCase -notmatch 'FighterSkillPlayer\.SendGate\(this, who, gate, spent, ticksLeft, ignoreClient: whoAmI\);') { throw "The server applies the gate and relays it to everyone but the sender." }

# --- 4. The Bastion travels, and a remote copy never decides or strikes --------------------------
if ($guardian -notmatch 'public const byte BastionPlanted = 0;' -or $guardian -notmatch 'public const byte BastionReturned = 1;') { throw "The Bastion packet has two modes: planted, returned." }
$plant = [regex]::Match($guardian, 'private void Plant\(\)([\s\S]+?)\n        \}').Groups[1].Value
if ($plant -notmatch 'PlantState\(duration\);' -or $plant -notmatch 'PlantCeremony\(\);') { throw "Plant is state + the shared ceremony." }
if ($plant -notmatch 'if \(Main\.netMode == NetmodeID\.MultiplayerClient\)\s*\{\s*SendBastion\(Mod, Player\.whoAmI, BastionPlanted, duration, 0, ignoreClient: -1\);') { throw "The owner sends the planting with its timer." }
$retaliate = [regex]::Match($guardian, 'private void Retaliate\(string reason\)([\s\S]+?)\n        \}').Groups[1].Value
if ($retaliate -notmatch 'RetaliationCeremony\(damage, radius\);') { throw "Retaliate runs the shared ceremony." }
if ($retaliate -notmatch 'if \(Main\.netMode == NetmodeID\.MultiplayerClient\)\s*\{\s*SendBastion\(Mod, Player\.whoAmI, BastionReturned, damage, \(int\)radius, ignoreClient: -1\);') { throw "The owner sends every Retaliation with its damage and reach, whatever ended the stance." }
$receiveBastion = [regex]::Match($guardian, 'public void ReceiveBastion\(byte mode, int value, int radius\)([\s\S]+?)\n        \}').Groups[1].Value
if ($receiveBastion -notmatch 'if \(Player\.whoAmI == Main\.myPlayer\)\s*\{\s*return;') { throw "A Bastion packet never touches your own copy." }
if ($receiveBastion -notmatch 'PlantState\(value\);\s*PlantCeremony\(\);' -or $receiveBastion -notmatch 'RetaliationCeremony\(System\.Math\.Max\(0, value\), radius\);') { throw "A remote copy plants, and shows the burst, from the packet." }
if ($receiveBastion -match 'Burst\(') { throw "A remote copy never strikes from a packet." }
$post = [regex]::Match($guardian, 'public override void PostUpdate\(\)([\s\S]+?)\n        \}').Groups[1].Value
if ($post -notmatch 'if \(Player\.whoAmI != Main\.myPlayer\)\s*\{\s*RemoteTick\(\);\s*return;') { throw "A remote copy's PostUpdate only ticks the look; the owner decides when the stance ends." }
$remoteTick = [regex]::Match($guardian, 'private void RemoteTick\(\)([\s\S]+?)\n        \}').Groups[1].Value
if ($remoteTick -match 'Retaliate\(' -or $remoteTick -match 'Burst\(') { throw "RemoteTick never retaliates or strikes." }
if ($guardian -notmatch 'private const int RemoteGraceTicks = 120;' -or $remoteTick -notmatch 'if \(BastionTicksLeft > 1\)\s*\{\s*BastionTicksLeft--;\s*return;' -or $remoteTick -notmatch 'if \(\+\+remoteGrace >= RemoteGraceTicks\)') { throw "A remote copy holds at its last tick for a two-second grace, then ends quietly." }
$bastionCase = [regex]::Match($mod, 'case EterniaMessageType\.Bastion:([\s\S]+?)(?=\n\s+case EterniaMessageType\.)').Groups[1].Value
if ($bastionCase -notmatch 'who = whoAmI;' -or $bastionCase -notmatch 'ReceiveBastion\(mode, value, radius\);' -or $bastionCase -notmatch 'GuardianSkillPlayer\.SendBastion\(this, who, mode, value, radius, ignoreClient: whoAmI\);') { throw "The server applies the Bastion and relays it to everyone but the sender." }

# --- 5. The aura ring on every screen: the owner's radius share and the flash are synced ---------
if ($aura -notmatch 'float radius = SyncedRadius\(shield\.AuraRadius \* guardian\.AuraRadiusMultiplier\(\)\) \* shield\.AuraRadiusMult\(owner\);') { throw "The owner's share of the radius is synced; the shield's own (world clock) multiplies in locally." }
$synced = [regex]::Match($aura, 'private float SyncedRadius\(float computed\)([\s\S]+?)\n        \}').Groups[1].Value
if ($synced -notmatch 'if \(Projectile\.owner == Main\.myPlayer\)' -or $synced -notmatch 'Projectile\.ai\[1\] = computed;\s*Projectile\.netUpdate = true;' -or $synced -notmatch 'return Projectile\.ai\[1\] > 0f \? Projectile\.ai\[1\] : computed;') { throw "The owner publishes ai[1] when it moves past the slack; everyone else reads it." }
if ($aura -notmatch 'private const float RadiusSyncSlack = 8f;') { throw "A sync per pixel would flood the wire: eight pixels of slack." }
if ($aura -notmatch 'Projectile\.localAI\[1\] = FlashTicks;\s*Projectile\.ai\[2\]\+\+;\s*Projectile\.netUpdate = true;') { throw "A landed pulse moves the synced count so every other screen flashes." }
if ($aura -notmatch 'if \(Projectile\.owner != Main\.myPlayer && Projectile\.ai\[2\] != Projectile\.localAI\[2\]\)[\s\S]{0,120}Projectile\.localAI\[2\] = Projectile\.ai\[2\];\s*Projectile\.localAI\[1\] = FlashTicks;') { throw "A remote copy flashes (and ticks) when the owner's count moves." }

Write-Host "Multiplayer visual sync source smoke test passed."

$ErrorActionPreference = "Stop"

# THE CURSED MAGE'S CORRUPTION (2026-09-24, the Cursed Mage pass). What the audit found and this
# pins shut:
#   * The Cursed Burst had its own key (V), read in PostUpdate -- for every copy of every Cursed
#     Mage on the client -- with NO rest, and it read the worn Corruption too: in a curse outfit
#     every press was another explosion. It is the Class Skill now, read in ProcessTriggers, and
#     it rests the key (CursedCorruption.CooldownFor).
#   * The Collapse was a Player.Hurt every half second: twelve damage that defense cut to one,
#     and a hurt that hands out the mercy frames of a real hit -- held at the top, the Cursed Mage
#     was nearly untouchable. It is a drain now (UpdateBadLifeRegen), through any defense.
#   * What you WEAR added up to 210 of base Corruption, over the Collapse line, where the Burst
#     (which only clears what you cast) could never bring you down. Worn Corruption counts up to
#     half the scale.
#   * The Burst lived on the owner's screen alone; it travels in multiplayer now.
#   * The top panel printed "Press V"; the readout is a flask over the player and prints no key.

$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-File($relative) {
    $path = Join-Path $repoRoot $relative
    if (-not (Test-Path $path)) { throw "Missing expected file: $relative" }
    return Get-Content -Raw $path
}

function Get-Block($source, $signature) {
    return [regex]::Match(
        $source,
        [regex]::Escape($signature) + "[\s\S]+?\n {8}\}",
        [System.Text.RegularExpressions.RegexOptions]::Singleline).Value
}

$player  = Read-File "Content\Players\CursedMagePlayer.cs"
$numbers = Read-File "Content\Progression\CursedCorruption.cs"
$mod     = Read-File "ETERNIA.cs"
$ui      = Read-File "Content\UI\CursedCorruptionUI.cs"
$uiSys   = Read-File "Content\UI\SoulUISystem.cs"

# --- 1. The Burst is the Class Skill, read where only the owner reads keys ------------------
$triggers = Get-Block $player "public override void ProcessTriggers(TriggersSet triggersSet)"
if ($triggers -notmatch "if \(!IsActiveCursedMage\(\)\)" -or $triggers -notmatch "EterniaKeybinds\.SkillKey\.JustPressed" -or $triggers -notmatch "ActivateBurst\(\);") {
    throw "The Cursed Burst must fire from ProcessTriggers on the Class Skill key, for the promoted Cursed Mage."
}
$post = Get-Block $player "public override void PostUpdate()"
if ($post -match "JustPressed|ActivateBurst") {
    throw "PostUpdate runs for every copy of every player: the Burst's key must never be read there."
}

# A failed press says why (a silent key reads as "the key is broken").
if ($triggers -notmatch "CanUseSkill\(\)[\s\S]*Announce\(`"ON COOLDOWN`"" -or $triggers -notmatch "TotalCorruption < BurstMinCorruption[\s\S]*Announce\(\`$`"CORRUPTION ") {
    throw "A refused Burst must say why: ON COOLDOWN, or the Corruption it still lacks."
}

# --- 2. The Burst rests the key, and the rest shortens with the tier ------------------------
$burst = Get-Block $player "public void ActivateBurst()"
if ($burst -notmatch "SetCooldown\(CursedCorruption\.CooldownFor\(tier\)\)") {
    throw "The Burst must rest the skill key (SkillPlayer.SetCooldown(CursedCorruption.CooldownFor(tier)))."
}
$cooldown = [regex]::Match($numbers, "public static int CooldownFor\(int tier\)[\s\S]+?\n {8}\}").Value
if ($cooldown -notmatch "Perfected \? Cooldown / 2" -or $cooldown -notmatch "Deepened \? Cooldown \* 7 / 10" -or $numbers -notmatch "public const int Cooldown = 600;") {
    throw "The Burst's rest is 10 s awakened, 7 s after Plantera, 5 s after the Moon Lord."
}

# --- 3. What you wear counts up to half the scale; the Collapse line stays above it ----------
if ($player -notmatch "public int WornCorruption =>[\s\S]*?System\.Math\.Min\(CursedCorruption\.GearCap, BaseCorruption\)") {
    throw "Worn Corruption must be capped at CursedCorruption.GearCap."
}
$total = [regex]::Match($player, "public int TotalCorruption =>[\s\S]+?;").Value
if ($total -notmatch "WornCorruption \+ TemporaryCorruption" -or $total -match "BaseCorruption") {
    throw "TotalCorruption must add the CAPPED worn Corruption, never BaseCorruption itself."
}
$gearCap = [int][regex]::Match($numbers, "public const int GearCap = (\d+);").Groups[1].Value
$collapseAt = [int][regex]::Match($numbers, "public const int CollapseAt = (\d+);").Groups[1].Value
$burstMin = [int][regex]::Match($numbers, "public const int BurstMin = (\d+);").Groups[1].Value
if ($gearCap -le 0 -or $gearCap -ge $collapseAt -or $burstMin -ge $gearCap) {
    throw "No outfit may hold the Cursed Mage over the Collapse line: GearCap ($gearCap) must sit under CollapseAt ($collapseAt) and over BurstMin ($burstMin)."
}

# --- 4. The Collapse is a drain: through defense, no mercy frames, the owner's own ---------
$drain = Get-Block $player "public override void UpdateBadLifeRegen()"
if ($drain -notmatch "if \(!Collapsing \|\| Player\.whoAmI != Main\.myPlayer\)" -or
    $drain -notmatch "Player\.lifeRegenTime = 0;" -or
    $drain -notmatch "Player\.lifeRegen -= CursedCorruption\.CollapseLifeRegen;") {
    throw "The Collapse must drain life in UpdateBadLifeRegen (the owner's copy only), like a burning debuff."
}
if ($player -match "Player\.Hurt\(") {
    throw "The Collapse must never be a Player.Hurt: defense cuts it to one and every tick hands out invincibility frames."
}
if ($player -notmatch "public override bool PreKill\([\s\S]*?Collapsing[\s\S]*?was consumed by corruption") {
    throw "A death by the Collapse must read as the Collapse."
}

# Death empties what you cast: no Collapse waiting at the spawn point.
$kill = Get-Block $player "public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource)"
if ($kill -notmatch "TemporaryCorruption = 0;") {
    throw "Death must clear the Temporary Corruption."
}

# --- 5. Multiplayer: the owner strikes; every screen sees the detonation --------------------
if ($burst -notmatch "if \(Player\.whoAmI == Main\.myPlayer\)\s*\{\s*for \(int i = 0; i < Main\.maxNPCs; i\+\+\)") {
    throw "Only the owner's client strikes with the Burst (the strikes sync themselves)."
}
if ($burst -notmatch "SendBurst\(Mod, Player\.whoAmI, corruption, radius, ignoreClient: -1\)" -or
    $player -notmatch "packet\.Write\(\(byte\)EterniaMessageType\.CursedBurst\);") {
    throw "The owner must send the Burst (EterniaMessageType.CursedBurst) so the other clients see it."
}
$receive = Get-Block $player "public void ReceiveBurst(int corruption, float radius)"
if ($receive -notmatch "if \(Player\.whoAmI == Main\.myPlayer \|\| corruption <= 0\)" -or $receive -notmatch "BurstCeremony\(corruption, radius\);" -or $receive -match "SimpleStrikeNPC") {
    throw "A remote copy plays the Burst's ceremony and never strikes; the owner's own copy ignores the echo."
}
$case = [regex]::Match($mod, "case EterniaMessageType\.CursedBurst:[\s\S]+?CursedMagePlayer\.SendBurst\([^\n]+").Value
if ($case -notmatch "ReceiveBurst\(corruption, radius\)" -or $case -notmatch "SendBurst\(this, who, corruption, radius, ignoreClient: whoAmI\)" -or $case -notmatch "who = whoAmI;") {
    throw "ETERNIA.HandlePacket must apply a Burst to the sender's copy and relay it to every other client."
}

# The ring is thrown out to the blast's own edge: you see how far it reached.
$ceremony = Get-Block $player "private void BurstCeremony(int corruption, float radius)"
if ($ceremony -notmatch "ParticleBursts\.Ring\(Player\.Center, color, 16f, radius") {
    throw "The Burst's ring must reach the blast's radius."
}

# --- 6. The readout: a flask over the player, no printed key --------------------------------
if (Test-Path (Join-Path $repoRoot "Content\UI\CursedMageUI.cs")) {
    throw "CursedMageUI (the top panel that printed 'Press V') is retired: CursedCorruptionUI replaces it."
}
if ($uiSys -match "CursedMage(UI|Interface)") {
    throw "SoulUISystem must not register the retired Cursed Mage panel."
}
if ($ui -notmatch "EterniaUI\.ShouldDrawWorldOverlay\(player\)" -or $ui -notmatch "IsActiveCursedMage\(\)" -or $ui -notmatch "EterniaUI\.GuardedDraw\(") {
    throw "CursedCorruptionUI draws over the player: the world-overlay gate, the Cursed Mage gate, and a guarded layer."
}
if ($ui -match '"Press |\$"Press ') {
    throw "The readout must never print a key: players rebind, and a printed key goes stale."
}

Write-Host "Cursed Corruption source smoke test passed."

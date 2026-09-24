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
$rest = Get-Block $player "public int BurstRest(int tier)"
if ($burst -notmatch "SetCooldown\(BurstRest\(tier\)\)" -or $rest -notmatch "CursedCorruption\.CooldownFor\(tier\)" -or $rest -notmatch "System\.Math\.Max\(60, rest\)") {
    throw "The Burst must rest the skill key (SkillPlayer.SetCooldown(BurstRest(tier)), the tier's rest, never under a second)."
}
$cooldown = [regex]::Match($numbers, "public static int CooldownFor\(int tier\)[\s\S]+?\n {8}\}").Value
if ($cooldown -notmatch "Perfected \? Cooldown / 2" -or $cooldown -notmatch "Deepened \? Cooldown \* 7 / 10" -or $numbers -notmatch "public const int Cooldown = 600;") {
    throw "The Burst's rest is 10 s awakened, 7 s after Plantera, 5 s after the Moon Lord."
}
# The Burst grows at Plantera and the Moon Lord, so the Cursed Mage gets the banner that says so
# (it had no deepening line: the ceremony stayed silent while the mechanic grew).
$ceremonyText = Read-File "Content\Systems\AwakeningCeremony.cs"
if ($ceremonyText -notmatch '"Cursed Mage" => final\s*\?\s*"The CURSED BURST doubles over a far wider ring and the key rests only five seconds' -or
    $ceremonyText -notmatch ':\s*"The CURSED BURST detonates half again as hard over a wider ring, and the key rests seven seconds instead of ten\."') {
    throw "The Cursed Mage's deepening lines (Plantera, the Moon Lord) must say what the Burst gains."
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
    $drain -notmatch "Player\.lifeRegen -= \(int\)\(CursedCorruption\.CollapseLifeRegen \* AccCollapseDrainMult\);") {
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

# --- 7. The Curse branch is written to its keystone, and every card tells the truth ---------
# It was 8 authored nodes and 11 generated path nodes, and a keystone that was a flat trade any
# Mage could buy (+30% magic damage, -40 max life): nothing past Malediction touched the loop.
$registry = Read-File "Content\Passives\PassiveRegistry.cs"
$stats    = Read-File "Content\Players\EterniaStatsPlayer.cs"
$keystone = Read-File "Content\Players\KeystonePlayer.cs"

$curseNodes = [regex]::Matches($registry, 'new PassiveNode\(\s*"([^"]+)",\s*"([^"]*)",\s*(\d+),\s*"Curse"')
if ($curseNodes.Count -ne 19) { throw "The Curse branch carries $($curseNodes.Count) authored nodes; it is written to the keystone (19 + PACT OF RUIN)." }

# The order and the cost ladder: it only ever climbs, and it ends one under the keystone's 8.
$expected = @(
    @{ Name = "Dark Ritual"; Cost = 1 },      @{ Name = "Forbidden Hex"; Cost = 1 },
    @{ Name = "Cursed Blood"; Cost = 2 },     @{ Name = "Withering Curse"; Cost = 2 },
    @{ Name = "Doom Bringer"; Cost = 3 },     @{ Name = "Soul Rot"; Cost = 3 },
    @{ Name = "Blight"; Cost = 3 },           @{ Name = "Malediction"; Cost = 4 },
    @{ Name = "Hex Weaver"; Cost = 4 },       @{ Name = "Lingering Hex"; Cost = 4 },
    @{ Name = "Unholy Vigor"; Cost = 5 },     @{ Name = "Black Sacrament"; Cost = 5 },
    @{ Name = "Grave Tithe"; Cost = 5 },      @{ Name = "Cataclysmic Pact"; Cost = 6 },
    @{ Name = "Widening Doom"; Cost = 6 },    @{ Name = "Profane Ward"; Cost = 6 },
    @{ Name = "Dark Reprieve"; Cost = 7 },    @{ Name = "Residual Malice"; Cost = 7 },
    @{ Name = "Sovereign of Ruin"; Cost = 7 })
for ($i = 0; $i -lt $expected.Count; $i++) {
    $node = $curseNodes[$i]
    if ($node.Groups[1].Value -ne $expected[$i].Name) { throw "Curse node $i is '$($node.Groups[1].Value)'; expected '$($expected[$i].Name)' (the branch is a chain: the order is the path)." }
    if ([int]$node.Groups[3].Value -ne $expected[$i].Cost) { throw "'$($expected[$i].Name)' costs $($node.Groups[3].Value); expected $($expected[$i].Cost) -- the ladder only climbs." }
}

# Every node gives a plain Mage bonus, and every node past the first two turns the loop.
foreach ($entry in $expected) {
    if ($stats -notmatch "HasActivePassive\(soulPlayer\.ActiveSoul, `"$($entry.Name)`"\)") { throw "'$($entry.Name)' has no plain Mage effect in EterniaStatsPlayer." }
}
foreach ($entry in $expected) {
    if ($entry.Name -eq "Forbidden Hex") { continue }
    if ($player -notmatch "HasCurse\(`"$($entry.Name)`"\)") { throw "'$($entry.Name)' promises the Cursed Mage something its card describes, but the mechanic never reads it." }
}

# And what a card promises is what the code does.
$cards = @(
    @{ Node = "Dark Ritual";       Card = "+1 Cursed Energy a second";                        Code = 'HasCurse\("Dark Ritual"\)\)\s*\{\s*regen \+= 1;'; Src = $player },
    @{ Node = "Forbidden Hex";     Card = "`"+4 magic armor penetration`"";                    Code = 'HasActivePassive\(soulPlayer\.ActiveSoul, "Forbidden Hex"\)\)\s*\{\s*Player\.GetArmorPenetration\(DamageClass\.Magic\) \+= 4;'; Src = $stats },
    @{ Node = "Soul Rot";          Card = "a point of max life per 8, not per 5";              Code = 'HasCurse\("Soul Rot"\) \? c / 8 : c / CursedCorruption\.PointsPerLife'; Src = $player },
    @{ Node = "Blight";            Card = "the Cursed Burst hits 50% harder";                  Code = 'HasCurse\("Blight"\)\)\s*\{\s*burstMult \*= 1\.5f;'; Src = $player },
    @{ Node = "Malediction";       Card = "hands back 70 Energy (not 40), and the Collapse starts at 190"; Code = 'MaledictionRefund = 70;[\s\S]*MaledictionCollapseAt = 190;|MaledictionCollapseAt = 190;[\s\S]*MaledictionRefund = 70;'; Src = $numbers },
    @{ Node = "Hex Weaver";        Card = "every cast builds 15% more Corruption";             Code = 'HasCurse\("Hex Weaver"\) \? 0\.15f : 0f'; Src = $player },
    @{ Node = "Lingering Hex";     Card = "cast Corruption bleeds off half as fast";           Code = 'HasCurse\("Lingering Hex"\) \? CursedCorruption\.DecayTicks \* 2'; Src = $player },
    @{ Node = "Unholy Vigor";      Card = "+2 Cursed Energy a second";                         Code = 'HasCurse\("Unholy Vigor"\)\)\s*\{\s*regen \+= 2;'; Src = $player },
    @{ Node = "Black Sacrament";   Card = "from 100 Corruption, +10% magic damage";            Code = 'c >= CursedCorruption\.GearCap && HasCurse\("Black Sacrament"\)\)\s*\{\s*bonus \+= 0\.10f;'; Src = $player },
    @{ Node = "Grave Tithe";       Card = "a magic kill hands back 6 Cursed Energy";           Code = 'HasCurse\("Grave Tithe"\)\)\s*\{\s*GainEnergy\(CursedCorruption\.TitheEnergy\);'; Src = $player },
    @{ Node = "Cataclysmic Pact";  Card = "the Cursed Burst hits 20% harder";                  Code = 'HasCurse\("Cataclysmic Pact"\) \? 0\.20f : 0f'; Src = $player },
    @{ Node = "Widening Doom";     Card = "the Cursed Burst reaches 20% further";              Code = 'HasCurse\("Widening Doom"\) \? 0\.20f : 0f'; Src = $player },
    @{ Node = "Profane Ward";      Card = "Corruption's extra damage taken is halved";         Code = 'HasCurse\("Profane Ward"\) \? 0\.5f : 1f'; Src = $player },
    @{ Node = "Dark Reprieve";     Card = "the Cursed Burst rests 2 s less";                   Code = 'HasCurse\("Dark Reprieve"\) \? CursedCorruption\.ReprieveTicks : 0'; Src = $player },
    @{ Node = "Residual Malice";   Card = "a quarter of the cast Corruption survives the Burst"; Code = 'HasCurse\("Residual Malice"\) \? TemporaryCorruption / 4 : 0'; Src = $player },
    @{ Node = "Sovereign of Ruin"; Card = "the Burst also sets Cursed Inferno and hands back 20 more Energy"; Code = 'if \(sovereign\)\s*\{\s*npc\.AddBuff\(BuffID\.CursedInferno'; Src = $player })
foreach ($pair in $cards) {
    if ($registry -notmatch [regex]::Escape($pair.Card)) { throw "'$($pair.Node)' no longer promises '$($pair.Card)' on its card." }
    if ($pair.Src -notmatch $pair.Code) { throw "'$($pair.Node)' promises '$($pair.Card)' but the code does not do it." }
}
foreach ($pair in @(@{ K = "TitheEnergy"; V = "6" }, @{ K = "ReprieveTicks"; V = "120" }, @{ K = "SovereignRefund"; V = "20" }, @{ K = "BurstRefund"; V = "40" }, @{ K = "PointsPerLife"; V = "5" })) {
    if ($numbers -notmatch "public const int $($pair.K) = $($pair.V);") { throw "CursedCorruption.$($pair.K) must stay $($pair.V): a card promises it." }
}

# PACT OF RUIN: held by the mechanic, over the Collapse line; never the old flat trade again.
if ($registry -notmatch '"Curse" => "Pact of Ruin",') { throw "The Curse keystone keeps its name, Pact of Ruin." }
if ($registry -notmatch '"Curse" => "KEYSTONE - PACT OF RUIN: over the Collapse line your spells hit 30% harder, and a Cursed Burst detonated from over it hits twice as hard\."') { throw "The keystone's card must describe PACT OF RUIN as the mechanic does it." }
if ($keystone -match 'case "Curse":\s*Player\.') { throw "PACT OF RUIN is held by CursedMagePlayer, not a flat always-on stat in KeystonePlayer." }
$bonus = Get-Block $player "public float CorruptionDamageBonus()"
if ($bonus -notmatch "if \(Collapsing && HasPact\(\)\)\s*\{\s*bonus \+= CursedCorruption\.PactDamage;" -or
    $burst -notmatch "if \(fromOverTheLine && HasPact\(\)\)\s*\{\s*burstMult \*= CursedCorruption\.PactBurstMult;" -or
    $numbers -notmatch "public const float PactDamage = 0\.30f;" -or $numbers -notmatch "public const float PactBurstMult = 2f;") {
    throw "PACT OF RUIN: +30% magic damage over the Collapse line, and a Burst from over it hits twice as hard."
}

# The Pact kept its name and climbed from 5 to 8: a save that bought it in the old tree (behind
# generated path nodes, now refunded) holds it without Sovereign of Ruin, and a respec would hand
# back 8 for 5. It drops, and its 5 come back.
if ($registry -notmatch '\["Pact of Ruin"\] = \("Sovereign of Ruin", 5\),' -or
    $registry -notmatch 'RewrittenKeystones\.TryGetValue\(unlocked\[i\], out var rewritten\) &&\s*!unlocked\.Contains\(rewritten\.Predecessor\)\)\s*\{\s*refund \+= rewritten\.OldCost;') {
    throw "A save holding the old Pact of Ruin (5 points, without Sovereign of Ruin) must drop it and get its 5 points back."
}

# --- 8. The arsenal is readable ------------------------------------------------------------
# Curse spells spend Cursed Energy (Item.mana is 0), so their tooltips showed no cost at all: a
# player learned the price by running dry. Every curse weapon prints what a cast costs YOU (the
# Weak Curse's discount counted), what it builds once promoted, what a hit hands back.
$curseWeapon = Read-File "Content\Items\Weapons\Magic\CurseWeapon.cs"
$tome = Read-File "Content\Items\Weapons\Magic\CursedApprenticeTome.cs"
$tips = Get-Block $curseWeapon "public override void ModifyTooltips(List<TooltipLine> tooltips)"
if ($tips -notmatch 'Costs \{cursed\.EnergyCostOf\(EnergyCost\)\} Cursed Energy' -or $tips -notmatch 'if \(CorruptionPerCast > 0\)' -or $tips -notmatch 'builds \{CorruptionPerCast\} Corruption a cast' -or $tips -notmatch 'if \(RefundOnHit > 0\)') {
    throw "Every curse weapon's tooltip must print its Energy cost (discounted), its Corruption and its refund."
}
if ($tome -notmatch 'Costs \{cursed\.EnergyCostOf\(CursedMagePlayer\.MinimumCastEnergy\)\} Cursed Energy' -or $tome -notmatch 'cursed\.CursedEnergy >=\s*cursed\.EnergyCostOf\(CursedMagePlayer\.MinimumCastEnergy\)' -or $tome -notmatch 'ConsumeEnergy\(\s*cursed\.EnergyCostOf\(CursedMagePlayer\.MinimumCastEnergy\)\)') {
    throw "The Cursed Apprentice Tome prints and spends the same discounted cost as every curse weapon."
}
$hjsonText = Read-File "en-US.hjson"
if ($hjsonText -match 'CursedApprenticeTome: \{\s*DisplayName: Cursed Apprentice Tome\s*Tooltip: ""') { throw "The Cursed Apprentice Tome (the promotion reward) had an empty tooltip." }
if ($hjsonText -match 'drains Cursed Energy while you hold it') { throw "The Eclipse Staff does not drain while held: every bolt pays its own Energy." }

# Eight of the thirteen curse weapons are books, and they wore two covers between them (the
# Abyssal Codex and the Tome of the Abyss were twins): five wear covers of their own now, set
# before the generator's skull rule.
$itemsGen = Read-File "tools\gen_items.ps1"
$skullAt = $itemsGen.IndexOf("elseif (`$n -match 'Necro|Death|Dead|Lich|Grimoire|Codex')")
foreach ($cover in @("ForbiddenTome", "TomeOfTheAbyss", "BookOfCollapse", "GrimoireOfSin", "CursedApprenticeTome")) {
    $at = $itemsGen.IndexOf("elseif (`$n -match '$cover')")
    if ($at -lt 0 -or $skullAt -lt 0 -or $at -gt $skullAt) { throw "The $cover wears a cover of its own, decided before the generic skull rule." }
}

Write-Host "Cursed Corruption source smoke test passed."

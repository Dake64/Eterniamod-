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
#   * (Superseded on 2026-09-30, see 3: the Corruption is all worn and the Burst spends all of it.)
#   * What you WEAR added up to 210 of base Corruption, over the Collapse line, where the Burst
#     (which only clears what you cast) could never bring you down. Worn Corruption counts up to
#     half the scale.
#   * The Burst lived on the owner's screen alone; it travels in multiplayer now.
#   * The top panel printed "Press V"; the readout is a flask over the player and prints no key.
#   * (2026-10-01) The Burst was an explosion around you, a ring -- the owner: "lo del anillo suena
#     como lo del escudero, yo solo quiero que la habilidad cuando se gaste te de mucho daño pero
#     recibas una penalizacion por manejar ese poder". It spends the Corruption for POWER now, and
#     he chose the numbers: +0.5% magic damage a point spent for 8 s, a life a second for every
#     ten points while it runs (never below one), half again after Plantera and double after the
#     Moon Lord, the key resting 10/7/5 s once it fades. See 2b.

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
if ($triggers -notmatch "if \(Unleashed\)\s*\{\s*Announce\(`"ALREADY UNLEASHED`"" -or $triggers -notmatch "CanUseSkill\(\)[\s\S]*Announce\(`"ON COOLDOWN`"" -or $triggers -notmatch "TotalCorruption < BurstMinCorruption[\s\S]*Announce\(\`$`"CORRUPTION ") {
    throw "A refused Burst must say why: already unleashed, ON COOLDOWN, or the Corruption it still lacks."
}

# --- 2. The Burst rests the key once its power fades, and the rest shortens with the tier ---
$burst = Get-Block $player "public void ActivateBurst()"
$rest = Get-Block $player "public int BurstRest(int tier)"
if ($burst -notmatch "SetCooldown\(ticks \+ BurstRest\(tier\)\)" -or $rest -notmatch "CursedCorruption\.CooldownFor\(tier\)" -or $rest -notmatch "System\.Math\.Max\(60, rest\)") {
    throw "The Burst must rest the skill key while its power runs and the tier's rest after it fades (SetCooldown(ticks + BurstRest(tier)), never under a second)."
}

# --- 2b. THE BURST'S POWER AND ITS PRICE (2026-10-01, the owner's numbers) ------------------
# "Daño según lo gastado": +0.5% magic damage a point spent, eight seconds. "Te consume la vida": a
# life a second for every ten points while it runs, through defense, never below one. "Más poder":
# half again after Plantera, double after the Moon Lord. The tree and the gear ADD to the power.
if ($numbers -notmatch "public const float PowerPerPoint = 0\.005f;" -or $numbers -notmatch "public const int PowerTicks = 480;" -or $numbers -notmatch "public const int DrainPointsPerLife = 20;") {
    throw "The Burst's numbers: the owner's +0.5% magic damage a point spent for 8 s, and -- after the balance pass -- a life a second for every 20 points."
}
# THE BALANCE PASS (2026-10-01, the owner: "hazlo equilibrado en cuestion jugabilidad y checalo"). A
# fight simulated tick by tick showed every build from Plantera on left at one life, an outfit over
# the Collapse line drained to death while the key rested, and the power starved of Energy. So:
# Profane Ward halves the Burst's drain; the Collapse drains only while the key is ready; and while
# the power runs the Energy comes back as if you still carried what you spent.
if ($player -notmatch 'HasCurse\("Profane Ward"\) \? CursedCorruption\.DrainPerSecond\(BurstPoints\) / 2') {
    throw "Profane Ward halves what the Burst's power eats (the late node that makes the edge livable)."
}
if ($player -notmatch 'int c = System\.Math\.Max\(TotalCorruption, Unleashed \? BurstPoints : 0\);') {
    throw "While the Burst's power runs, the Energy comes back as if you still carried what you spent."
}
$powerMult = [regex]::Match($numbers, "public static float PowerMult\(int tier\)[\s\S]+?\n {8}\}").Value
if ($powerMult -notmatch "Perfected \? 2f : tier >= MechanicTier\.Deepened \? 1\.5f : 1f") {
    throw "The power grows half again after Plantera and doubles after the Moon Lord."
}
if ($numbers -notmatch "return points \* PowerPerPoint \* PowerMult\(tier\) \* \(1f \+ bonus\);" -or $numbers -notmatch "return points / DrainPointsPerLife;") {
    throw "The power is the points spent at the tier, with the bonuses summed on top; the drain is a life a second for every ten points."
}
if ($burst -notmatch "float bonus =" -or $burst -notmatch "float power = CursedCorruption\.Power\(corruption, tier, bonus\);" -or $burst -match "\*=" -or $burst -match "SimpleStrikeNPC") {
    throw "The Burst strikes nothing: it buys power, and what the tree and the gear give is summed into one bonus (none multiplies another)."
}
if ($player -notmatch "Player\.GetDamage\(DamageClass\.Magic\) \+= BurstPower;" -or $player -notmatch "public bool Unleashed => BurstTicks > 0;") {
    throw "While it runs, the Burst's power is magic damage."
}
$drainBlock = Get-Block $player "public override void UpdateBadLifeRegen()"
if ($drainBlock -notmatch "if \(Unleashed && Player\.statLife > 1\)\s*\{\s*drain \+= 2 \* BurstDrainPerSecond;") {
    throw "While the power runs the curse eats a life a second for every ten points spent, never below one life."
}
if ($player -notmatch "IsActiveCursedMage\(\) && !Unleashed && Player\.GetModPlayer<SkillPlayer>\(\)\.CanUseSkill\(\) && TotalCorruption >= CollapseLine") {
    throw "The Collapse drains only while you could unleash: never while the Burst's power runs, nor while the key rests after it."
}
$post = Get-Block $player "public override void PostUpdate()"
if ($post -notmatch "if \(!IsActiveCursedMage\(\) \|\| --BurstTicks <= 0\)\s*\{\s*EndBurst\(\);" -or (Get-Block $player "public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource)") -notmatch "BurstTicks = 0;") {
    throw "The power runs out on time, at death, or when the Cursed Mage stops being one."
}
$cooldown = [regex]::Match($numbers, "public static int CooldownFor\(int tier\)[\s\S]+?\n {8}\}").Value
if ($cooldown -notmatch "Perfected \? Cooldown / 2" -or $cooldown -notmatch "Deepened \? Cooldown \* 7 / 10" -or $numbers -notmatch "public const int Cooldown = 600;") {
    throw "The Burst's rest is 10 s awakened, 7 s after Plantera, 5 s after the Moon Lord."
}
# The Burst grows at Plantera and the Moon Lord, so the Cursed Mage gets the banner that says so
# (it had no deepening line: the ceremony stayed silent while the mechanic grew).
$ceremonyText = Read-File "Content\Systems\AwakeningCeremony.cs"
if ($ceremonyText -notmatch '"Cursed Mage" => final\s*\?\s*"The CURSED BURST unleashes double the power, and the key rests only five seconds once it fades' -or
    $ceremonyText -notmatch ':\s*"The CURSED BURST unleashes half again the power, and the key rests seven seconds instead of ten once it fades\."') {
    throw "The Cursed Mage's deepening lines (Plantera, the Moon Lord) must say what the Burst gains."
}

# --- 3. What you wear IS the Corruption (2026-09-30), and the Burst always brings you down ------
# Until 2026-09-30 every dark spell built Temporary Corruption over a worn floor capped at half the
# scale, and the Burst cleared only what was cast -- so no outfit could be let over the Collapse
# line. The owner: "las armas consumiran energia maldita y los accesorios te daran corrupcion".
# What you wear counts up to the whole scale now, the Burst spends ALL of it (the worn part too),
# and it climbs back to what you wear in RegrowSeconds.
if ($player -notmatch "public int WornCorruption =>[\s\S]*?System\.Math\.Min\(MaxCorruption, BaseCorruption\)") {
    throw "Worn Corruption counts up to the whole scale (MaxCorruption)."
}
$total = [regex]::Match($player, "public int TotalCorruption =>[\s\S]+?;").Value
if ($total -notmatch "WornCorruption - \(int\)System\.Math\.Ceiling\(spentCorruption\)" -or $total -match "BaseCorruption") {
    throw "TotalCorruption is what you wear (capped), less what the Burst spent and has not regrown -- never BaseCorruption itself."
}
if ($burst -notmatch [regex]::Escape('spentCorruption = WornCorruption - (HasCurse("Residual Malice") ? corruption / 4 : 0);')) {
    throw "The Burst spends all you carry, what you wear included: the valve down from the Collapse line, whatever the outfit."
}
$regrow = Get-Block $player "private void Regrow()"
if ($regrow -notmatch 'if \(spentCorruption > worn\)' -or $regrow -notmatch 'spentCorruption <= 0f \|\| Player\.dead' -or
    $regrow -notmatch 'worn \* speed / \(CursedCorruption\.RegrowSeconds \* 60f\)' -or $regrow -notmatch 'AccRegrowSpeed' -or
    $regrow -notmatch 'HasCurse\("Hex Weaver"\) \? CursedCorruption\.HexWeaverRegrow' -or $regrow -notmatch 'HasCurse\("Lingering Hex"\) \? CursedCorruption\.LingeringHexRegrow') {
    throw "What the Burst spent climbs back to what you wear in RegrowSeconds (a share of it a tick), faster with Hexbinder, Hex Weaver and Lingering Hex, and never while dead."
}
if ($numbers -notmatch "public const float RegrowSeconds = 10f;") {
    throw "The Corruption climbs back in ten seconds (the owner chose it: back to what you wear in about 10 s)."
}
if ($numbers -match "public const int (GearCap|DecayTicks)" -or $player -match "public int TemporaryCorruption|AddTemporaryCorruption\(") {
    throw "The cast Corruption is gone (its half-scale cap, its decay): what you wear carries it now."
}
$collapseAt = [int][regex]::Match($numbers, "public const int CollapseAt = (\d+);").Groups[1].Value
$burstMin = [int][regex]::Match($numbers, "public const int BurstMin = (\d+);").Groups[1].Value
if ($collapseAt -ge 200 -or $burstMin -ge $collapseAt) {
    throw "The Collapse line ($collapseAt) must be reachable by an outfit (under 200) and above the Burst's minimum ($burstMin)."
}

# --- 4. The Collapse is a drain: through defense, no mercy frames, the owner's own ---------
$drain = Get-Block $player "public override void UpdateBadLifeRegen()"
if ($drain -notmatch "if \(Player\.whoAmI != Main\.myPlayer\)\s*\{\s*return;" -or
    $drain -notmatch "int drain = Collapsing \? CursedCorruption\.CollapseLifeRegen : 0;" -or
    $drain -notmatch "Player\.lifeRegenTime = 0;" -or
    $drain -notmatch "Player\.lifeRegen -= drain;") {
    throw "The Collapse (and the Burst's price) must drain life in UpdateBadLifeRegen (the owner's copy only), like a burning debuff."
}
if ($player -match "Player\.Hurt\(") {
    throw "The Collapse must never be a Player.Hurt: defense cuts it to one and every tick hands out invincibility frames."
}
if ($player -notmatch "public override bool PreKill\([\s\S]*?Collapsing[\s\S]*?was consumed by corruption") {
    throw "A death by the Collapse must read as the Collapse."
}

# Death spends it all (and a world entered starts from nothing): it climbs back from zero, so an
# outfit over the Collapse line does not greet the spawn point with the drain.
$kill = Get-Block $player "public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource)"
$enter = Get-Block $player "public override void OnEnterWorld()"
if ($kill -notmatch "spentCorruption = MaxCorruption;" -or $enter -notmatch "spentCorruption = MaxCorruption;") {
    throw "Death and a world entered must spend all the Corruption, so it climbs back from zero."
}

# --- 5. Multiplayer: the owner unleashes; every screen sees the power -----------------------
if ($burst -notmatch "SendBurst\(Mod, Player\.whoAmI, corruption, power, ticks, ignoreClient: -1\)" -or
    $player -notmatch "packet\.Write\(\(byte\)EterniaMessageType\.CursedBurst\);") {
    throw "The owner must send the Burst (EterniaMessageType.CursedBurst) so the other clients see it."
}
$receive = Get-Block $player "public void ReceiveBurst(int corruption, float power, int ticks)"
if ($receive -notmatch "if \(Player\.whoAmI == Main\.myPlayer \|\| corruption <= 0 \|\| ticks <= 0\)" -or $receive -notmatch "Unleash\(corruption, power, ticks\);" -or $receive -match "SimpleStrikeNPC") {
    throw "A remote copy takes the Burst's power up (to draw it) and plays its ceremony; the owner's own copy ignores the echo."
}
$case = [regex]::Match($mod, "case EterniaMessageType\.CursedBurst:[\s\S]+?CursedMagePlayer\.SendBurst\([^\n]+").Value
if ($case -notmatch "ReceiveBurst\(corruption, power, ticks\)" -or $case -notmatch "SendBurst\(this, who, corruption, power, ticks, ignoreClient: whoAmI\)" -or $case -notmatch "who = whoAmI;") {
    throw "ETERNIA.HandlePacket must apply a Burst to the sender's copy and relay it to every other client."
}

# No ring any more (the owner: it read as the Guardian's): the curse rushes INTO you, and the
# word carries the power it bought; the body shows it while it runs.
$ceremony = Get-Block $player "private void BurstCeremony(int corruption, float power)"
if ($ceremony -match "ParticleBursts\.Ring" -or $ceremony -notmatch 'Announce\(\$"UNLEASHED \+\{power \* 100f:0\}%"') {
    throw "The Burst throws no ring: the curse rushes into you, and the word says the power."
}
if ($player -notmatch "Player\.armorEffectDrawShadow = true;\s*Player\.armorEffectDrawOutlines = true;") {
    throw "The Burst's power shows on the body while it runs (afterimages, the pulsing outline)."
}
if ($ui -notmatch 'UNLEASHED \{mage\.BurstTicks / 60f:0\.0\} s' -or $ui -notmatch '\+\{mage\.BurstPower \* 100f:0\}% MAGIC   -\{mage\.BurstDrainPerSecond\} LIFE A SECOND') {
    throw "The readout says the power, the seconds it has left and the life it eats."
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
    @{ Node = "Blight";            Card = "the Cursed Burst's power is a quarter stronger";    Code = 'HasCurse\("Blight"\) \? CursedCorruption\.BlightPower : 0f[\s\S]*BlightPower = 0\.25f;'; Src = $player + $numbers },
    @{ Node = "Malediction";       Card = "hands back 70 Energy (not 40), and the Collapse starts at 190"; Code = 'MaledictionRefund = 70;[\s\S]*MaledictionCollapseAt = 190;|MaledictionCollapseAt = 190;[\s\S]*MaledictionRefund = 70;'; Src = $numbers },
    @{ Node = "Hex Weaver";        Card = "after a Cursed Burst your Corruption comes back 25% faster"; Code = 'HasCurse\("Hex Weaver"\) \? CursedCorruption\.HexWeaverRegrow[\s\S]*HexWeaverRegrow = 0\.25f;'; Src = $player + $numbers },
    @{ Node = "Lingering Hex";     Card = "after a Cursed Burst your Corruption comes back 50% faster"; Code = 'HasCurse\("Lingering Hex"\) \? CursedCorruption\.LingeringHexRegrow[\s\S]*LingeringHexRegrow = 0\.50f;'; Src = $player + $numbers },
    @{ Node = "Unholy Vigor";      Card = "+2 Cursed Energy a second";                         Code = 'HasCurse\("Unholy Vigor"\)\)\s*\{\s*regen \+= 2;'; Src = $player },
    @{ Node = "Black Sacrament";   Card = "from 100 Corruption, +10% magic damage";            Code = 'c >= CursedCorruption\.Halfway && HasCurse\("Black Sacrament"\)\)\s*\{\s*bonus \+= 0\.10f;[\s\S]*public const int Halfway = 100;'; Src = $player + $numbers },
    @{ Node = "Grave Tithe";       Card = "a magic kill hands back 6 Cursed Energy";           Code = 'HasCurse\("Grave Tithe"\)\)\s*\{\s*GainEnergy\(CursedCorruption\.TitheEnergy\);'; Src = $player },
    @{ Node = "Cataclysmic Pact";  Card = "the Cursed Burst's power is a tenth stronger";      Code = 'HasCurse\("Cataclysmic Pact"\) \? CursedCorruption\.CataclysmicPower : 0f[\s\S]*CataclysmicPower = 0\.10f;'; Src = $player + $numbers },
    @{ Node = "Widening Doom";     Card = "the Cursed Burst's power lasts 2 s longer";         Code = 'HasCurse\("Widening Doom"\) \? CursedCorruption\.WideningDoomTicks : 0[\s\S]*WideningDoomTicks = 120;'; Src = $player + $numbers },
    @{ Node = "Profane Ward";      Card = "Corruption's extra damage taken is halved, and so is the life the Burst's power eats"; Code = '(?s)(?=.*HasCurse\("Profane Ward"\) \? 0\.5f : 1f)(?=.*HasCurse\("Profane Ward"\) \? CursedCorruption\.DrainPerSecond\(BurstPoints\) / 2)'; Src = $player },
    @{ Node = "Dark Reprieve";     Card = "the Cursed Burst rests 2 s less";                   Code = 'HasCurse\("Dark Reprieve"\) \? CursedCorruption\.ReprieveTicks : 0'; Src = $player },
    @{ Node = "Residual Malice";   Card = "a quarter of your Corruption survives the Burst";   Code = 'HasCurse\("Residual Malice"\) \? corruption / 4 : 0'; Src = $player },
    @{ Node = "Sovereign of Ruin"; Card = "while the Burst's power runs your magic sets Cursed Inferno, and it hands back 20 more Energy"; Code = '(?s)(?=.*Unleashed && hit\.DamageType\.CountsAsClass\(DamageClass\.Magic\)[^\n]*HasCurse\("Sovereign of Ruin"\)\)\s*\{\s*target\.AddBuff\(BuffID\.CursedInferno)(?=.*HasCurse\("Sovereign of Ruin"\) \? CursedCorruption\.SovereignRefund : 0)'; Src = $player })
foreach ($pair in $cards) {
    if ($registry -notmatch [regex]::Escape($pair.Card)) { throw "'$($pair.Node)' no longer promises '$($pair.Card)' on its card." }
    if ($pair.Src -notmatch $pair.Code) { throw "'$($pair.Node)' promises '$($pair.Card)' but the code does not do it." }
}
foreach ($pair in @(@{ K = "TitheEnergy"; V = "6" }, @{ K = "ReprieveTicks"; V = "120" }, @{ K = "SovereignRefund"; V = "20" }, @{ K = "BurstRefund"; V = "40" }, @{ K = "PointsPerLife"; V = "5" })) {
    if ($numbers -notmatch "public const int $($pair.K) = $($pair.V);") { throw "CursedCorruption.$($pair.K) must stay $($pair.V): a card promises it." }
}

# PACT OF RUIN: held by the mechanic, over the Collapse line; never the old flat trade again.
if ($registry -notmatch '"Curse" => "Pact of Ruin",') { throw "The Curse keystone keeps its name, Pact of Ruin." }
if ($registry -notmatch '"Curse" => "KEYSTONE - PACT OF RUIN: over the Collapse line your spells hit 30% harder, and a Cursed Burst unleashed from over it is 15% stronger\."') { throw "The keystone's card must describe PACT OF RUIN as the mechanic does it." }
if ($keystone -match 'case "Curse":\s*Player\.') { throw "PACT OF RUIN is held by CursedMagePlayer, not a flat always-on stat in KeystonePlayer." }
$bonus = Get-Block $player "public float CorruptionDamageBonus()"
if ($bonus -notmatch "if \(Collapsing && HasPact\(\)\)\s*\{\s*bonus \+= CursedCorruption\.PactDamage;" -or
    $burst -notmatch "\+ \(fromOverTheLine && HasPact\(\) \? CursedCorruption\.PactPower : 0f\)" -or
    $numbers -notmatch "public const float PactDamage = 0\.30f;" -or $numbers -notmatch "public const float PactPower = 0\.15f;") {
    throw "PACT OF RUIN: +30% magic damage over the Collapse line, and a Burst unleashed from over it 15% stronger."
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
# (They printed the Corruption a cast built too, until 2026-09-30: the weapons build none now.)
if ($tips -notmatch 'Costs \{cursed\.EnergyCostOf\(EnergyCost\)\} Cursed Energy' -or $tips -notmatch 'if \(RefundOnHit > 0\)' -or $tips -match 'Corruption a cast') {
    throw "Every curse weapon's tooltip must print its Energy cost and its refund (and no Corruption it no longer builds)."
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

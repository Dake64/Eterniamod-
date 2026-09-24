$ErrorActionPreference = "Stop"

# THE ELEMENTALIST'S ATTUNEMENT (2026-09-24, the Elementalist pass). What the audit found and this
# pins shut:
#   * Both keys -- the element switch (N) and the Ultimate (Z, a key of its own) -- were read in
#     PostUpdate, for every copy of every Elementalist on the client: your Z ran the others'
#     Ultimates on your screen, and an Earthquake struck from there. They are read in
#     ProcessTriggers now; the Ultimate is the Class Skill; the Z keybind is gone.
#   * The charge filled only from the mod's own elemental bolts (on hit): a vanilla staff never
#     reached an Ultimate. Every spell that costs mana charges it now, and raises the element's
#     mastery.
#   * The Ultimates did little: a burn, a Frostburn and a nudge, a THUNDER STORM that only put
#     "electrified" on NPCs, a fixed 120. They deal real damage now, grown by mastery and tier.
#   * Ice's slow and freeze and Lightning's "electrify" were vanilla's Chilled / Frozen /
#     Electrified: PLAYER debuffs, which an NPC does not have -- they did nothing. Ice chills and
#     freezes for real now (Eternia's own NPC debuffs), Lightning arcs.
#   * A 238-pixel panel at the top of the screen; a readout over the player now.
#   * The branch never touched the Ultimate (a generated path node, and a keystone of +25% magic
#     damage for +25% mana cost): each mastery sharpens its element's Ultimate now, Primordial Tide
#     charges it faster, and the keystone CATACLYSM unleashes all five at once.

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

$player   = Read-File "Content\Players\ElementalistPlayer.cs"
$numbers  = Read-File "Content\Progression\ElementalAttunement.cs"
$status   = Read-File "Content\Globals\ElementalStatusGlobalNPC.cs"
$buffs    = (Read-File "Content\Buffs\ElementalChill.cs") + (Read-File "Content\Buffs\ElementalDeepChill.cs") + (Read-File "Content\Buffs\ElementalFrozen.cs")
$affinity = Read-File "Content\Globals\ElementalAffinityGlobalProjectile.cs"
$bolt     = Read-File "Content\Projectiles\ElementalArsenalBolt.cs"
$mod      = Read-File "ETERNIA.cs"
$ui       = Read-File "Content\UI\ElementalAttunementUI.cs"
$uiSys    = Read-File "Content\UI\SoulUISystem.cs"
$keybinds = Read-File "Content\Systems\EterniaKeybinds.cs"

# --- 1. The keys: read where only the owner reads them; the Ultimate is the Class Skill ----------
$triggers = Get-Block $player "public override void ProcessTriggers(TriggersSet triggersSet)"
if ($triggers -notmatch "if \(!IsActiveElementalist\(\)\)" -or
    $triggers -notmatch "EterniaKeybinds\.ChangeNote\.JustPressed\)\s*\{\s*TrySwitch\(\);" -or
    $triggers -notmatch "EterniaKeybinds\.SkillKey\.JustPressed\)\s*\{\s*TryUltimate\(\);") {
    throw "The element switch (the note key) and the Ultimate (the Class Skill) must be read in ProcessTriggers."
}
$post = Get-Block $player "public override void PostUpdate()"
if ($post -match "JustPressed|TryUltimate|TrySwitch") {
    throw "PostUpdate runs for every copy of every player: the Elementalist's keys must never be read there."
}
if ($keybinds -match "UltimateKey") {
    throw "The Ultimate has no key of its own: it is the Class Skill."
}
$try = Get-Block $player "private void TryUltimate()"
if ($try -notmatch 'Announce\("ON COOLDOWN"' -or $try -notmatch 'Announce\(\$"CHARGE ') {
    throw "A refused Ultimate must say why: ON COOLDOWN, or the charge it still lacks."
}

# --- 2. The charge and the mastery: every paid spell, any magic weapon -------------------------
$consume = Get-Block $player "public override void OnConsumeMana(Item item, int manaConsumed)"
if ($consume -notmatch "item\.mana <= 0" -or $consume -notmatch "CountsAsClass\(DamageClass\.Magic\)" -or
    $consume -notmatch "GainAffinity\(CurrentElement\);" -or
    $consume -notmatch "GainCharge\(ElementalAttunement\.ChargeForCast\(item\.mana\) \* ChargeGain\(\)\);") {
    throw "Every spell that costs mana -- any magic weapon -- must charge the Ultimate and raise the element's mastery."
}
$gain = Get-Block $player "private float ChargeGain()"
if ($gain -notmatch "return 1f \+ AccChargeGain") { throw "The equipment's AccChargeGain must speed the charge." }
# The armour's charge hooks (Attuner, Quintessence): a charge that fills on its own, on the owner's
# client; a share of it left behind by an Ultimate, never more than half.
$reset = Get-Block $player "public override void ResetEffects()"
if ($reset -notmatch "AccChargeRegen = 0f;" -or $reset -notmatch "AccChargeKeep = 0f;") { throw "The charge hooks reset every tick: the equipment re-applies them." }
if ($post -notmatch "if \(Player\.whoAmI == Main\.myPlayer && AccChargeRegen > 0f\)\s*\{\s*GainCharge\(AccChargeRegen / 60f\);") { throw "AccChargeRegen fills the owner's charge, a sixtieth of it a tick." }
$spend = Get-Block $player "public void ConsumeCharge()"
if ($spend -notmatch "ElementCharge = System\.Math\.Clamp\(AccChargeKeep, 0f, MaxElementCharge / 2f\);") { throw "An Ultimate spends the charge down to AccChargeKeep, never more than half." }
foreach ($projectile in @("ElementalArsenalBolt", "FireBoltProjectile", "IceBoltProjectile", "LightningBoltProjectile")) {
    $src = Read-File "Content\Projectiles\$projectile.cs"
    if ($src -match "GainCharge\(|GainAffinity\(") { throw "$projectile still charges on hit: the charge and the mastery come from casting." }
}
if ($numbers -notmatch "public const int CastsPerLevel = 50;" -or $numbers -notmatch "public const int MaxLevel = 10;" -or
    $numbers -notmatch "return System\.Math\.Min\(MaxLevel, casts / CastsPerLevel \+ 1\);") {
    throw "Mastery: a level per fifty casts in the element, up to ten."
}

# --- 3. The Ultimate: real damage by mastery and tier, the owner strikes ------------------------
$ult = Get-Block $player "public void Ultimate()"
$damageOf = Get-Block $player "private int UltimateDamageOf(int element, int tier, float share)"
if ($damageOf -notmatch "ElementalAttunement\.UltimateDamage\(LevelOf\(element\), tier\) \* \(1f \+ AccUltimateDamage\) \* share" -or
    $ult -notmatch "SetCooldown\(ElementalAttunement\.UltimateRest\)" -or
    $ult -notmatch "ConsumeCharge\(\);") {
    throw "The Ultimate deals ElementalAttunement.UltimateDamage (the element's mastery and the tier), rests the key and spends the charge."
}
$owner = [regex]::Match($ult, "if \(Player\.whoAmI == Main\.myPlayer\)\s*\{[\s\S]*?\n {12}\}").Value
if ($owner -notmatch "Unleash\(e, UltimateDamageOf\(e, tier, share\), ReachOf\(e, reach\)\);" -or ([regex]::Matches($ult, "Unleash\(")).Count -ne 1) {
    throw "Only the owner's client strikes with the Ultimate (the strikes sync themselves)."
}
$unleash = Get-Block $player "private void Unleash(int element, int damage, float radius)"
foreach ($m in @("Inferno", "Blizzard", "Thunderstorm", "Cyclone", "Earthquake")) {
    if ($unleash -notmatch "$m\(damage, radius\);") { throw "Unleash must reach the $m." }
}
foreach ($pair in @(@{ M = "Inferno"; P = "BuffID\.OnFire3" }, @{ M = "Blizzard"; P = "ElementalStatusGlobalNPC\.Freeze\(" }, @{ M = "Thunderstorm"; P = "ElementalAttunement\.ThunderMult" },
                    @{ M = "Cyclone"; P = "BuffID\.Confused" }, @{ M = "Earthquake"; P = "BuffID\.Ichor" })) {
    $body = Get-Block $player "private void $($pair.M)(int damage, float radius)"
    if ($body -notmatch "Strike\(" -or $body -notmatch $pair.P) { throw "$($pair.M) must strike for real damage and carry its element's effect ($($pair.P))." }
}
$damage = [regex]::Match($numbers, "public static int UltimateDamage\(int level, int tier\)[\s\S]+?\n {8}\}").Value
if ($damage -notmatch "UltimateBaseDamage \* mastery \* DamageMult\(tier\)" -or $numbers -notmatch "public const int UltimateBaseDamage = 200;") {
    throw "The Ultimate's damage: 200, +10% per mastery level, times the tier."
}
$mult = [regex]::Match($numbers, "public static float DamageMult\(int tier\)[\s\S]+?\n {8}\}").Value
if ($mult -notmatch "Perfected \? 2f : tier >= MechanicTier\.Deepened \? 1\.5f : 1f") {
    throw "The Ultimate grows with the world: x1.5 after Plantera, x2 after the Moon Lord."
}
$kill = Get-Block $player "public override void Kill(double damage, int hitDirection, bool pvp, Terraria.DataStructures.PlayerDeathReason damageSource)"
if ($kill -notmatch "ElementCharge = 0f;") { throw "Death empties the charge." }

# --- 4. Multiplayer: the owner strikes; every screen sees the Ultimate --------------------------
if ($ult -notmatch "SendUltimate\(Mod, Player\.whoAmI, element, cataclysm, reach, windReach, ignoreClient: -1\)" -or
    $player -notmatch "packet\.Write\(\(byte\)EterniaMessageType\.ElementalUltimate\);") {
    throw "The owner must send the Ultimate (EterniaMessageType.ElementalUltimate) so the other clients see it."
}
$receive = Get-Block $player "public void ReceiveUltimate(int element, bool cataclysm, float reach, float windReach)"
if ($receive -notmatch "Player\.whoAmI == Main\.myPlayer" -or $receive -notmatch "UltimateCeremony\(element, cataclysm, reach, windReach\);" -or $receive -match "Strike\(|Unleash\(") {
    throw "A remote copy plays the Ultimate's ceremony and never strikes; the owner's own copy ignores the echo."
}
$case = [regex]::Match($mod, "case EterniaMessageType\.ElementalUltimate:[\s\S]+?ElementalistPlayer\.SendUltimate\([^\n]+").Value
if ($case -notmatch "ReceiveUltimate\(element, cataclysm, reach, windReach\)" -or $case -notmatch "SendUltimate\(this, who, element, cataclysm, reach, windReach, ignoreClient: whoAmI\)" -or $case -notmatch "who = whoAmI;") {
    throw "ETERNIA.HandlePacket must apply an Ultimate to the sender's copy and relay it to every other client."
}
# The packet is read in the order it is written: who, element, cataclysm, reach, the Cyclone's reach.
if ($player -notmatch "packet\.Write\(\(byte\)who\);\s*packet\.Write\(\(byte\)element\);\s*packet\.Write\(cataclysm\);\s*packet\.Write\(reach\);\s*packet\.Write\(windReach\);" -or
    $case -notmatch "int who = reader\.ReadByte\(\);\s*int element = reader\.ReadByte\(\);\s*bool cataclysm = reader\.ReadBoolean\(\);\s*float reach = reader\.ReadSingle\(\);\s*float windReach = reader\.ReadSingle\(\);") {
    throw "The Ultimate's packet must be read field for field as it is written."
}
$ceremony = Get-Block $player "private void UltimateCeremony(int element, bool cataclysm, float reach, float windReach)"
$burst = Get-Block $player "private void ElementBurst(int element, float radius, int ringLife, int amount)"
if ($burst -notmatch "ParticleBursts\.Ring\(Player\.Center, color, 16f, radius" -or
    $ceremony -notmatch "ElementBurst\(element, element == ElementalAttunement\.Wind \? windReach : reach") {
    throw "The Ultimate's ring must reach its radius: you see the reach."
}

# --- 5. The element on every hit is REAL ------------------------------------------------------------
foreach ($pair in @(@{ N = "ElementalAffinityGlobalProjectile"; S = $affinity }, @{ N = "ElementalArsenalBolt"; S = $bolt }, @{ N = "ElementalistPlayer"; S = $player })) {
    if ($pair.S -match "BuffID\.(Electrified|Chilled|Frozen)") { throw "$($pair.N) puts a PLAYER debuff on an NPC (Chilled / Frozen / Electrified do nothing there)." }
}
if ($status -notmatch "public override void PostAI\(NPC npc\)[\s\S]*?npc\.position -= npc\.velocity \* slow;") {
    throw "The chill takes away a share of each tick's movement (position, after the AI) -- never a velocity cut the AI resets."
}
$slow = Get-Block $status "public float SlowOf(NPC npc)"
if ($slow -notmatch "if \(Frozen && !npc\.boss\)") { throw "Bosses never freeze." }
$freeze = [regex]::Match($status, "public static void Freeze\(NPC target, int ticks\)[\s\S]+?\n {8}\}").Value
if ($freeze -notmatch "if \(target\.boss\)[\s\S]*ElementalDeepChill") { throw "A freeze on a boss is a deep chill instead." }
foreach ($buff in @("ElementalChill", "ElementalDeepChill", "ElementalFrozen")) {
    if ($buffs -notmatch "public class $buff : ModBuff") { throw "$buff must be a ModBuff: NPC.AddBuff syncs it to the server and every client." }
}
if ($buffs -notmatch "\.Chilled = true;" -or $buffs -notmatch "\.DeepChilled = true;" -or $buffs -notmatch "\.Frozen = true;") {
    throw "Each Elemental buff sets its flag on ElementalStatusGlobalNPC."
}
if ($affinity -notmatch 'ElementalStatusGlobalNPC\.Chill\(target, deep: ele\.HasElementNode\("Deep Freeze"\)') {
    throw "Deep Freeze's card promises a harder slow: the affinity's chill is deep with it."
}

# --- 6. The promotion staff fires every element --------------------------------------------------
$staff = Read-File "Content\Items\Weapons\Magic\ElementalApprenticeStaff.cs"
if ($staff -notmatch "if \(element == 3 \|\| element == 4\)[\s\S]*?ElementalArsenalBolt>\(\)[\s\S]*?element\);") {
    throw "The Elemental Apprentice Staff's Wind and Earth fire the arsenal's bolt with their element (they fell through to the fire bolt)."
}

# --- 7. The readout over the player, no printed key ----------------------------------------------
if (Test-Path (Join-Path $repoRoot "Content\UI\ElementalistUI.cs")) {
    throw "ElementalistUI (the 238-pixel top panel) is retired: ElementalAttunementUI replaces it."
}
if ($uiSys -match "Elementalist(UI|Interface)") {
    throw "SoulUISystem must not register the retired Elementalist panel."
}
if ($ui -notmatch "EterniaUI\.ShouldDrawWorldOverlay\(player\)" -or $ui -notmatch "IsActiveElementalist\(\)" -or $ui -notmatch "EterniaUI\.GuardedDraw\(") {
    throw "ElementalAttunementUI draws over the player: the world-overlay gate, the Elementalist gate, and a guarded layer."
}
if ($ui -match '"Press |\$"Press ') {
    throw "The readout must never print a key: players rebind, and a printed key goes stale."
}

# --- 8. The Awakening says what grows ------------------------------------------------------------
$ceremonyText = Read-File "Content\Systems\AwakeningCeremony.cs"
if ($ceremonyText -notmatch '"Elementalist" => final\s*\?\s*\$"Every ULTIMATE doubles over a far wider ring' -or
    $ceremonyText -notmatch ':\s*\$"Every ULTIMATE hits half again as hard over a wider ring') {
    throw "The Elementalist's deepening lines must say what the Ultimate gains."
}

# --- 9. The branch masters the Ultimate; CATACLYSM unleashes all five -------------------------------
# The branch never touched the Ultimate: its summit was a generated path node and a keystone of +25%
# magic damage for +25% mana cost. Each card below promises a number; the number is the code's.
$registry  = Read-File "Content\Passives\PassiveRegistry.cs"
$stats     = Read-File "Content\Players\EterniaStatsPlayer.cs"
$keystones = Read-File "Content\Players\KeystonePlayer.cs"

function Const($name) {
    $m = [regex]::Match($numbers, "public const (?:float|int) $name = ([0-9.]+)f?;")
    if (-not $m.Success) { throw "ElementalAttunement.$name is missing." }
    return [double]$m.Groups[1].Value
}
function Card($name) {
    $m = [regex]::Match($registry, 'new PassiveNode\(\s*"' + [regex]::Escape($name) + '",\s*"([^"]+)",\s*\d+,\s*"Elemental"')
    if (-not $m.Success) { throw "The Elemental branch has no '$name'." }
    return $m.Groups[1].Value
}

$pyro = [math]::Round(((Const "PyromancerInfernoMult") - 1) * 100)
if ((Card "Pyromancer") -notmatch "the Inferno hits $pyro% harder" -or
    (Get-Block $player "private void Inferno(int damage, float radius)") -notmatch 'if \(HasElementNode\("Pyromancer"\)\)\s*\{\s*damage = \(int\)\(damage \* ElementalAttunement\.PyromancerInfernoMult\);') {
    throw "Pyromancer's card promises an Inferno $pyro% harder: the Inferno must read it."
}
$hold = Const "AbsoluteZeroHoldMult"
$blizzard = Get-Block $player "private void Blizzard(int damage, float radius)"
if ($hold -ne 2 -or (Card "Absolute Zero") -notmatch "the Blizzard freezes twice as long" -or
    $blizzard -notmatch 'int hold = HasElementNode\("Absolute Zero"\) \? ElementalAttunement\.AbsoluteZeroHoldMult : 1;' -or
    $blizzard -notmatch "BlizzardFreezeTicks \* hold" -or $blizzard -notmatch "BlizzardChillTicks \* hold") {
    throw "Absolute Zero's card promises a Blizzard that holds twice as long: the freeze and the bosses' chill both."
}
$extra = Const "TempestExtraTargets"
$thunder = Get-Block $player "private void Thunderstorm(int damage, float radius)"
if ((Card "Tempest") -notmatch "the Thunderstorm strikes $extra more foes" -or
    $thunder -notmatch 'HasElementNode\("Tempest"\) \? ElementalAttunement\.TempestExtraTargets : 0' -or $thunder -notmatch "i < targets\.Count && i < count;") {
    throw "Tempest's card promises $extra more foes struck: the Thunderstorm must count them."
}
$winds = [math]::Round(((Const "TempestWindsReach") - 1) * 100)
$reachOf = Get-Block $player "private float ReachOf(int element, float reach)"
if ((Card "Tempest Winds") -notmatch "the Cyclone reaches $winds% further" -or
    $reachOf -notmatch 'element == ElementalAttunement\.Wind && HasElementNode\("Tempest Winds"\)' -or $reachOf -notmatch "reach \* ElementalAttunement\.TempestWindsReach" -or
    $ult -notmatch "float windReach = ReachOf\(ElementalAttunement\.Wind, reach\);") {
    throw "Tempest Winds' card promises a Cyclone $winds% further: the strike and the ring (and the packet) must reach it."
}
$tect = [math]::Round(((Const "TectonicQuakeMult") - 1) * 100)
if ((Card "Tectonic") -notmatch "the Earthquake hits $tect% harder" -or
    (Get-Block $player "private void Earthquake(int damage, float radius)") -notmatch 'HasElementNode\("Tectonic"\) \? ElementalAttunement\.TectonicQuakeMult : 1f') {
    throw "Tectonic's card promises an Earthquake $tect% harder: the Earthquake must read it."
}
$tide = [math]::Round((Const "PrimordialTideCharge") * 100)
if ((Card "Primordial Tide") -notmatch "\+8% magic damage - Elementalist: every cast charges the Ultimate $tide% faster" -or
    $gain -notmatch 'HasElementNode\("Primordial Tide"\) \? ElementalAttunement\.PrimordialTideCharge : 0f' -or
    $stats -notmatch 'HasActivePassive\(soulPlayer\.ActiveSoul, "Primordial Tide"\)\)\s*\{\s*Player\.GetDamage\(DamageClass\.Magic\) \+= 0\.08f;') {
    throw "Primordial Tide's card: +8% magic damage (EterniaStatsPlayer) and a charge $tide% faster (ChargeGain)."
}

# CATACLYSM: the keystone is the mechanic's, and the card says what it does.
$share = [math]::Round((Const "CataclysmShare") * 100)
if ($registry -notmatch '"Elemental" => "Cataclysm",' -or
    $registry -notmatch "`"Elemental`" => `"KEYSTONE - CATACLYSM: your Ultimate unleashes all five elements at once, each at $share%") {
    throw "The Elemental keystone is CATACLYSM, and its card must give the share each element comes out at ($share%)."
}
if ($ult -notmatch 'bool cataclysm = HasElementNode\(PassiveRegistry\.KeystoneName\("Elemental"\)\);' -or
    $ult -notmatch "float share = cataclysm \? ElementalAttunement\.CataclysmShare : 1f;" -or
    $ult -notmatch "if \(cataclysm \|\| e == element\)") {
    throw "CATACLYSM must unleash every element, each at CataclysmShare -- and without it only the active one, whole."
}
if ($ceremony -notmatch 'if \(cataclysm\)[\s\S]*?ElementBurst\(e, e == ElementalAttunement\.Wind \? windReach : reach' -or
    $ui -notmatch 'openedCataclysm\s*\?\s*PassiveRegistry\.KeystoneName\("Elemental"\)\.ToUpperInvariant\(\)') {
    throw "CATACLYSM throws all five rings and says its own name, in the world and on the screen."
}
$flat = [regex]::Match($keystones, 'case "Elemental":[\s\S]*?break;').Value
if ($flat -match "Player\.") { throw "CATACLYSM lives in ElementalistPlayer: KeystonePlayer's Elemental case must add no flat stat." }

# The migration: a save that bought Cataclysm behind the old path node gets its points back.
if ($registry -notmatch '\["Cataclysm"\] = \("Primordial Tide", 5\),') {
    throw "RewrittenKeystones must drop a Cataclysm bought without Primordial Tide and refund its old 5."
}

Write-Host "Elemental Attunement source smoke test passed."

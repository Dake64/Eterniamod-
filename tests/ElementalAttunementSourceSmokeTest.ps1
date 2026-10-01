$ErrorActionPreference = "Stop"

# THE ELEMENTALIST'S ATTUNEMENT. What the audits found and this pins shut:
#   2026-09-24 (the Elementalist pass)
#   * Both keys -- the element switch and the Ultimate (Z, a key of its own) -- were read in
#     PostUpdate, for every copy of every Elementalist on the client: your Z ran the others'
#     Ultimates on your screen. The Ultimate is the Class Skill, read in ProcessTriggers.
#   * The charge filled only from the mod's own elemental bolts (on hit): every spell that costs
#     mana charges it now, and raises the mastery.
#   * The Ultimates did little (a burn, a Frostburn and a nudge, a fixed 120): real damage now,
#     grown by mastery and tier.
#   * The chill and the freeze were vanilla's Chilled / Frozen: PLAYER debuffs, which an NPC does
#     not have. Eternia's own NPC debuffs now.
#   2026-10-01 (ONE element: "que el elementalista se especialice solo en un elemento")
#   * Four elements -- Fire, Water, Wind, Earth -- and YOUR element is the chain of the Elemental
#     branch fed most. No switch, no mode key: the skill key alone.
#   * The mastery filled in minutes (fifty casts a level): MasteryStep x L x (L - 1) casts now.
#   * The Thunderstorm went with Lightning; the INFERNO hits bosses half again as hard; Water's
#     TIDAL WAVE heals you and every ally it reaches (each on its own client).
#   * The surge is the Ultimate's (Elemental Surge), and the keystone is AVATAR: your element, worn,
#     for six seconds (it was CATACLYSM, all five Ultimates at once).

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

function Const($name) {
    $m = [regex]::Match($numbers, "public const (?:float|int) $name = ([0-9.]+)f?(?: / ([0-9.]+)f?)?;")
    if (-not $m.Success) { throw "ElementalAttunement.$name is missing." }
    $v = [double]$m.Groups[1].Value
    if ($m.Groups[2].Success) { $v = $v / [double]$m.Groups[2].Value }
    return $v
}

# --- 1. The key: the skill key alone, read where only the owner reads it -------------------------------
$triggers = Get-Block $player "public override void ProcessTriggers(TriggersSet triggersSet)"
if ($triggers -notmatch "if \(!IsActiveElementalist\(\)\)" -or
    $triggers -notmatch "EterniaKeybinds\.SkillKey\.JustPressed\)\s*\{\s*TryUltimate\(\);") {
    throw "The Ultimate (the Class Skill) must be read in ProcessTriggers."
}
if ($triggers -match "ChangeNote|TrySwitch") { throw "There is no element switch since 2026-10-01: the mode key does nothing for the Elementalist." }
$post = Get-Block $player "public override void PostUpdate()"
if ($post -match "JustPressed|TryUltimate") {
    throw "PostUpdate runs for every copy of every player: the Elementalist's key must never be read there."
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
    $consume -notmatch "GainMastery\(\);" -or
    $consume -notmatch "GainCharge\(ElementalAttunement\.ChargeForCast\(item\.mana\) \* ChargeGain\(\)\);") {
    throw "Every spell that costs mana -- any magic weapon -- must charge the Ultimate and raise your mastery."
}
$gain = Get-Block $player "private float ChargeGain()"
if ($gain -notmatch "return 1f \+ AccChargeGain") { throw "The equipment's AccChargeGain must speed the charge." }
$reset = Get-Block $player "public override void ResetEffects()"
if ($reset -notmatch "AccChargeRegen = 0f;" -or $reset -notmatch "AccChargeKeep = 0f;" -or $reset -notmatch "AccMasteryGain = 0f;") { throw "The equipment hooks reset every tick: the equipment re-applies them." }
if ($post -notmatch "if \(Player\.whoAmI == Main\.myPlayer && AccChargeRegen > 0f\)\s*\{\s*GainCharge\(AccChargeRegen / 60f\);") { throw "AccChargeRegen fills the owner's charge, a sixtieth of it a tick." }
$spend = Get-Block $player "public void ConsumeCharge()"
if ($spend -notmatch "ElementCharge = System\.Math\.Clamp\(AccChargeKeep, 0f, MaxElementCharge / 2f\);") { throw "An Ultimate spends the charge down to AccChargeKeep, never more than half." }
foreach ($projectile in @("ElementalArsenalBolt", "FireBoltProjectile", "IceBoltProjectile", "LightningBoltProjectile")) {
    $src = Read-File "Content\Projectiles\$projectile.cs"
    if ($src -match "GainCharge\(|GainMastery\(") { throw "$projectile still charges on hit: the charge and the mastery come from casting." }
}
# The mastery: MasteryStep x L x (L - 1) casts to level L, up to ten; a cast counts one, and more
# with Elemental Flux and the equipment, the fraction carried to the next.
if ((Const "MasteryStep") -ne 50 -or (Const "MaxLevel") -ne 10 -or
    $numbers -notmatch "return MasteryStep \* level \* \(level - 1\);" -or
    $numbers -notmatch "while \(level < MaxLevel && casts >= CastsForLevel\(level \+ 1\)\)") {
    throw "Mastery: level L takes MasteryStep x L x (L - 1) casts -- 100 for the second, 4,500 for the tenth."
}
$mastery = Get-Block $player "public bool GainMastery()"
if ($mastery -notmatch "if \(!IsActiveElementalist\(\)\)" -or
    $mastery -notmatch 'masteryRemainder \+= 1f \+ AccMasteryGain\s*\+ \(HasElementNode\("Elemental Flux"\) \? ElementalAttunement\.FluxMasteryGain : 0f\);' -or
    $mastery -notmatch "AddCasts\(Element, whole\);") {
    throw "GainMastery: one cast, and more with Elemental Flux and AccMasteryGain, into YOUR element's mastery."
}

# --- 3. The Ultimate: real damage by mastery and tier, the owner strikes ------------------------
$ult = Get-Block $player "public void Ultimate()"
$damageOf = Get-Block $player "private int UltimateDamageOf(int element, int tier)"
if ($damageOf -notmatch "ElementalAttunement\.UltimateDamage\(LevelOf\(element\), tier\) \* \(1f \+ AccUltimateDamage\)" -or
    $ult -notmatch "int element = Element;" -or
    $ult -notmatch "SetCooldown\(ElementalAttunement\.UltimateRest\)" -or
    $ult -notmatch "ConsumeCharge\(\);") {
    throw "The Ultimate is YOUR element's: ElementalAttunement.UltimateDamage (your mastery and the tier), the key rests, the charge is spent."
}
$owner = [regex]::Match($ult, "if \(Player\.whoAmI == Main\.myPlayer\)\s*\{[\s\S]*?\n {12}\}").Value
if ($owner -notmatch "Unleash\(element, UltimateDamageOf\(element, tier\), reach\);" -or ([regex]::Matches($ult, "Unleash\(")).Count -ne 1) {
    throw "Only the owner's client strikes with the Ultimate (the strikes sync themselves)."
}
$unleash = Get-Block $player "private void Unleash(int element, int damage, float radius)"
foreach ($m in @("Inferno", "TidalWave", "Cyclone", "Earthquake")) {
    if ($unleash -notmatch "$m\(damage, radius\);") { throw "Unleash must reach the $m." }
}
if ($player -match "private void (Thunderstorm|Blizzard)\(") { throw "The Thunderstorm went with Lightning, and the Blizzard is the Tidal Wave (2026-10-01)." }
foreach ($pair in @(@{ M = "Inferno"; P = "BuffID\.OnFire3" }, @{ M = "TidalWave"; P = "ElementalStatusGlobalNPC\.Freeze\(" },
                    @{ M = "Cyclone"; P = "BuffID\.Confused" }, @{ M = "Earthquake"; P = "BuffID\.Ichor" })) {
    $body = Get-Block $player "private void $($pair.M)(int damage, float radius)"
    if ($body -notmatch "Strike\(" -or $body -notmatch $pair.P) { throw "$($pair.M) must strike for real damage and carry its element's effect ($($pair.P))." }
}
$inferno = Get-Block $player "private void Inferno(int damage, float radius)"
if ($inferno -notmatch "npc\.boss \? \(int\)\(damage \* ElementalAttunement\.InfernoBossMult\) : damage" -or (Const "InfernoBossMult") -ne 1.5) {
    throw "The Inferno is the boss Ultimate now: a boss takes half again as much."
}
$tide = Get-Block $player "private void TidalWave(int damage, float radius)"
if ($tide -notmatch "BuffID\.Wet" -or $tide -notmatch "TideFreezeTicks \* hold" -or $tide -notmatch "TideChillTicks \* hold") {
    throw "The Tidal Wave soaks, freezes the lesser foes and chills the bosses."
}
# The heal: yours on the owner's client, every ally's on its own.
if ($ult -notmatch "float heal = element == ElementalAttunement\.Water \? TideHealShare\(\) : 0f;" -or
    $owner -notmatch "Player\.Heal\(System\.Math\.Max\(1, \(int\)\(Player\.statLifeMax2 \* heal\)\)\);") {
    throw "The Tidal Wave heals you, on your own client."
}
$damage = [regex]::Match($numbers, "public static int UltimateDamage\(int level, int tier\)[\s\S]+?\n {8}\}").Value
if ($damage -notmatch "UltimateBaseDamage \* mastery \* DamageMult\(tier\)" -or (Const "UltimateBaseDamage") -ne 200) {
    throw "The Ultimate's damage: 200, +10% per mastery level, times the tier."
}
$mult = [regex]::Match($numbers, "public static float DamageMult\(int tier\)[\s\S]+?\n {8}\}").Value
if ($mult -notmatch "Perfected \? 2f : tier >= MechanicTier\.Deepened \? 1\.5f : 1f") {
    throw "The Ultimate grows with the world: x1.5 after Plantera, x2 after the Moon Lord."
}
$kill = Get-Block $player "public override void Kill(double damage, int hitDirection, bool pvp, Terraria.DataStructures.PlayerDeathReason damageSource)"
if ($kill -notmatch "ElementCharge = 0f;" -or $kill -notmatch "AvatarTimer = 0;") { throw "Death empties the charge and ends the avatar." }

# --- 4. Multiplayer: the owner strikes; every screen sees the Ultimate; every ally the wave reaches heals
if ($ult -notmatch "SendUltimate\(Mod, Player\.whoAmI, element, avatar, reach, heal, ignoreClient: -1\)" -or
    $player -notmatch "packet\.Write\(\(byte\)EterniaMessageType\.ElementalUltimate\);") {
    throw "The owner must send the Ultimate (EterniaMessageType.ElementalUltimate) so the other clients see it."
}
$receive = Get-Block $player "public void ReceiveUltimate(int element, bool avatar, float reach, float heal)"
if ($receive -notmatch "Player\.whoAmI == Main\.myPlayer" -or $receive -notmatch "UltimateCeremony\(element, avatar, reach\);" -or $receive -match "Strike\(|Unleash\(") {
    throw "A remote copy plays the Ultimate's ceremony and never strikes; the owner's own copy ignores the echo."
}
if ($receive -notmatch "if \(heal > 0f && Main\.netMode == NetmodeID\.MultiplayerClient\)" -or
    $receive -notmatch "Vector2\.Distance\(me\.Center, Player\.Center\) <= reach" -or
    $receive -notmatch "me\.Heal\(") {
    throw "A Tidal Wave heals every ally it reaches: each client heals its own player."
}
$case = [regex]::Match($mod, "case EterniaMessageType\.ElementalUltimate:[\s\S]+?ElementalistPlayer\.SendUltimate\([^\n]+").Value
if ($case -notmatch "ReceiveUltimate\(element, avatar, reach, heal\)" -or $case -notmatch "SendUltimate\(this, who, element, avatar, reach, heal, ignoreClient: whoAmI\)" -or $case -notmatch "who = whoAmI;") {
    throw "ETERNIA.HandlePacket must apply an Ultimate to the sender's copy and relay it to every other client."
}
# The packet is read in the order it is written: who, element, avatar, reach, heal.
if ($player -notmatch "packet\.Write\(\(byte\)who\);\s*packet\.Write\(\(byte\)element\);\s*packet\.Write\(avatar\);\s*packet\.Write\(reach\);\s*packet\.Write\(heal\);" -or
    $case -notmatch "int who = reader\.ReadByte\(\);\s*int element = reader\.ReadByte\(\);\s*bool avatar = reader\.ReadBoolean\(\);\s*float reach = reader\.ReadSingle\(\);\s*float heal = reader\.ReadSingle\(\);") {
    throw "The Ultimate's packet must be read field for field as it is written."
}
$ceremony = Get-Block $player "private void UltimateCeremony(int element, bool avatar, float reach)"
$burst = Get-Block $player "private void ElementBurst(int element, float radius, int ringLife, int amount)"
if ($burst -notmatch "ParticleBursts\.Ring\(Player\.Center, color, 16f, radius" -or
    $ceremony -notmatch "ElementBurst\(element, reach, 30, 24\);") {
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
if ($affinity -notmatch 'ElementalStatusGlobalNPC\.Chill\(target, deep: ele\.HasElementNode\("Undertow"\)') {
    throw "Undertow's card promises a harder slow: the element's chill is deep with it."
}

# --- 6. The promotion staff fires your element --------------------------------------------------------
$staff = Read-File "Content\Items\Weapons\Magic\ElementalApprenticeStaff.cs"
if ($staff -notmatch "int element = elementalist\.Element;" -or
    $staff -notmatch "if \(element == ElementalAttunement\.Wind \|\| element == ElementalAttunement\.Earth\)[\s\S]*?ElementalArsenalBolt>\(\)[\s\S]*?element\);" -or
    $staff -notmatch "element == ElementalAttunement\.Water\s*\? ModContent\.ProjectileType<IceBoltProjectile>\(\)") {
    throw "The Elemental Apprentice Staff fires your element: Wind and Earth the arsenal's bolt, Water the ice bolt, Fire the fire bolt."
}

# --- 7. The readout over the player: your element's gem, no printed key ----------------------------------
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
if ($ui -match "for \(int i = 0; i < 5; i\+\+\)|CataclysmColor|openedCataclysm") { throw "The readout shows YOUR element's gem, not the five; CATACLYSM is gone." }
if ($ui -notmatch 'int element = ele\.Element;' -or $ui -notmatch '\$"AVATAR \{ele\.AvatarTimer / 60f:0\.0\} s"' -or $ui -notmatch '\$"SURGE \{ele\.SurgeTimer / 60f:0\.0\} s"') {
    throw "The readout carries your element, and the AVATAR's time or the SURGE's."
}

# --- 8. The Awakening says what grows ------------------------------------------------------------
$ceremonyText = Read-File "Content\Systems\AwakeningCeremony.cs"
if ($ceremonyText -notmatch '"Elementalist" => final\s*\?\s*\$"Every ULTIMATE doubles over a far wider ring, every spell charges it \{gain\}% faster' -or
    $ceremonyText -notmatch ':\s*\$"Every ULTIMATE hits half again as hard over a wider ring, every spell charges it \{gain\}% faster') {
    throw "The Elementalist's deepening lines must say what the Ultimate gains."
}
if ($ceremonyText -match 'Five elements answer|switching element|flow between the elements') { throw "The Awakening still speaks of five elements and a switch." }
$tier = Read-File "Content\Players\MechanicTierPlayer.cs"
if ($tier -notmatch "elementalist\.AccChargeGain \+= gain;" -or $tier -notmatch "elementalist\.AccSurgeBonusTicks \+= window;") { throw "The tiers speed the charge and lengthen the Surge, as the Awakening says." }

# --- 9. The branch sharpens your element; AVATAR wears it -------------------------------------------
# Each card below promises a number; the number is the code's.
$registry  = Read-File "Content\Passives\PassiveRegistry.cs"
$stats     = Read-File "Content\Players\EterniaStatsPlayer.cs"
$keystones = Read-File "Content\Players\KeystonePlayer.cs"

function Card($name) {
    $m = [regex]::Match($registry, 'new PassiveNode\(\s*"' + [regex]::Escape($name) + '",\s*"([^"]+)",\s*\d+,\s*"Elemental"')
    if (-not $m.Success) { throw "The Elemental branch has no '$name'." }
    return $m.Groups[1].Value
}
function Pct($value) { return [math]::Round($value * 100) }

$pyro = Pct ((Const "PyromancerInfernoMult") - 1)
if ((Card "Pyromancer") -notmatch "the Inferno hits $pyro% harder" -or (Card "Pyromancer") -notmatch "\+$(Pct ((Const 'PyromancerVsBurning') - 1))% against burning foes \(not $(Pct ((Const 'FireVsBurning') - 1))%\)" -or
    $inferno -notmatch 'if \(HasElementNode\("Pyromancer"\)\)\s*\{\s*damage = \(int\)\(damage \* ElementalAttunement\.PyromancerInfernoMult\);') {
    throw "Pyromancer's card promises an Inferno $pyro% harder and more against burning foes: the code must read both."
}
if ((Card "Ember Fury") -notmatch "your burn lasts $((Const 'EmberFuryBurnTicks') / 60) s, not $((Const 'FireBurnTicks') / 60)") { throw "Ember Fury's card: the burn's seconds are the code's." }
if ((Card "Wildfire") -notmatch "within $((Const 'WildfireRadius') / 16) tiles ablaze" -or $affinity -notmatch 'if \(owner && diedBurning && ele\.HasElementNode\("Wildfire"\)\)') { throw "Wildfire: a foe that dies burning sets the tiles around it ablaze, as far as the card says." }
$hold = Const "FrozenTideHoldMult"
if ($hold -ne 2 -or (Card "Frozen Tide") -notmatch "the Tidal Wave freezes twice as long" -or (Card "Frozen Tide") -notmatch "one hit in four freezes a lesser foe \(not one in eight\)" -or (Const "FrozenTideFreezeOneIn") -ne 4 -or (Const "FreezeOneIn") -ne 8 -or
    $tide -notmatch 'int hold = HasElementNode\("Frozen Tide"\) \? ElementalAttunement\.FrozenTideHoldMult : 1;') {
    throw "Frozen Tide's card promises a Tidal Wave that holds twice as long and a freeze one hit in four."
}
if ((Card "Tidecaller") -notmatch "two more life a second, and the Tidal Wave heals twice as much" -or (Const "TidecallerRegen") -ne 4 -or (Const "TidecallerHealMult") -ne 2) {
    throw "Tidecaller's card: two more life a second (four half-points of regen) and a heal twice as large."
}
if ((Card "Undertow") -notmatch "\($(Pct (Const 'DeepChillSlow'))%, bosses $(Pct (Const 'BossDeepChillSlow'))%\)") { throw "Undertow's card gives the deep chill's numbers." }
$winds = Pct ((Const "TempestWindsReach") - 1)
$reachOf = Get-Block $player "private float ReachOf(int element, float reach)"
if ((Card "Tempest Winds") -notmatch "the Cyclone reaches $winds% further" -or
    $reachOf -notmatch 'element == ElementalAttunement\.Wind && HasElementNode\("Tempest Winds"\)' -or $reachOf -notmatch "reach \* ElementalAttunement\.TempestWindsReach") {
    throw "Tempest Winds' card promises a Cyclone $winds% further: the strike and the ring must reach it."
}
if ((Card "Eye of the Storm") -notmatch "\+$(Pct (Const 'EyeCastSpeed'))% cast speed, and the Cyclone hits half again as hard" -or (Const "EyeCycloneMult") -ne 1.5) {
    throw "Eye of the Storm's card: its cast speed and the Cyclone half again as hard."
}
$tect = Pct ((Const "TectonicQuakeMult") - 1)
if ((Card "Tectonic") -notmatch "the Earthquake hits $tect% harder" -or (Card "Tectonic") -notmatch "the rock burst reaches $((Const 'TectonicBurstRadius') / 16 -replace ',', '.' ) tiles|the rock burst reaches 9 tiles" -or
    (Get-Block $player "private void Earthquake(int damage, float radius)") -notmatch 'HasElementNode\("Tectonic"\) \? ElementalAttunement\.TectonicQuakeMult : 1f') {
    throw "Tectonic's card promises an Earthquake $tect% harder: the Earthquake must read it."
}
if ((Card "Mountain Heart") -notmatch "you take $(Pct (Const 'MountainEndurance'))% less damage with magic in hand, and the rock burst reaches two more foes" -or (Const "MountainBurstTargets") -ne 2) {
    throw "Mountain Heart's card: the damage taken and the two more foes are the code's."
}
if ((Card "Elemental Flux") -notmatch "your element's mastery grows half again as fast" -or (Const "FluxMasteryGain") -ne 0.5) { throw "Elemental Flux: the mastery half again as fast." }
if ((Card "Elemental Surge") -notmatch "your Ultimate leaves a SURGE, \+$(Pct (Const 'SurgeDamage'))% magic damage for $((Const 'SurgeTicks') / 60) s" -or
    $ult -notmatch 'if \(HasElementNode\("Elemental Surge"\)\)\s*\{\s*SurgeTimer = SurgeDuration\(\);') {
    throw "Elemental Surge: the Ultimate leaves the surge the card promises."
}
$tideNode = Pct (Const "PrimordialTideCharge")
if ((Card "Primordial Tide") -notmatch "\+8% magic damage - Elementalist: every cast charges the Ultimate $tideNode% faster" -or
    $gain -notmatch 'HasElementNode\("Primordial Tide"\) \? ElementalAttunement\.PrimordialTideCharge : 0f' -or
    $stats -notmatch 'HasActivePassive\(soulPlayer\.ActiveSoul, "Primordial Tide"\)\)\s*\{\s*Player\.GetDamage\(DamageClass\.Magic\) \+= 0\.08f;') {
    throw "Primordial Tide's card: +8% magic damage (EterniaStatsPlayer) and a charge $tideNode% faster (ChargeGain)."
}

# AVATAR: the keystone is the mechanic's, and the card says what it does.
if ($registry -notmatch '"Elemental" => "Avatar",') { throw "The Elemental keystone is AVATAR." }
$avatarCard = [regex]::Match($registry, '"Elemental" => "(KEYSTONE - AVATAR:[^"]+)"').Groups[1].Value
if ([string]::IsNullOrEmpty($avatarCard)) { throw "The Elemental keystone's card must be AVATAR's." }
foreach ($pin in @(
    "makes you your element for $((Const 'AvatarTicks') / 60) s",
    "a third of it onto the foes around",
    "heals you \($(Pct (Const 'AvatarHeal'))% of your life, three times a second at most\)",
    "freezes a lesser foe one time in three",
    "a quarter faster casting and running, and two more foes pierced",
    "\+$((Const 'AvatarEarthDefense')) defense, and the rock burst reaches six foes")) {
    if ($avatarCard -notmatch $pin) { throw "AVATAR's card must say '$pin' (the numbers are the code's)." }
}
if ((Const "AvatarFlameShare") -ne (1 / 3) -or (Const "AvatarHealEvery") -ne 20 -or (Const "AvatarFreezeOneIn") -ne 3 -or (Const "AvatarWindHaste") -ne 0.25 -or (Const "AvatarWindPierce") -ne 2 -or (Const "AvatarBurstTargets") -ne 6) {
    throw "AVATAR's numbers changed: update its card."
}
if ($ult -notmatch 'bool avatar = HasElementNode\(PassiveRegistry\.KeystoneName\("Elemental"\)\);' -or
    $ult -notmatch "if \(avatar\)\s*\{\s*AvatarTimer = ElementalAttunement\.AvatarTicks;") {
    throw "AVATAR starts with the Ultimate, when the keystone is held."
}
foreach ($pin in @("if \(owner && ele\.Avatar\)", "ele\.Avatar \? ElementalAttunement\.AvatarFreezeOneIn", "ele\.TryAvatarHeal\(\);", "ele\.Avatar \? ElementalAttunement\.AvatarBurstTargets", "\(ele\.Avatar \? ElementalAttunement\.AvatarWindPierce : 0\)")) {
    if ($affinity -notmatch $pin) { throw "AVATAR's every hit is the affinity global's: '$pin' is missing." }
}
$flat = [regex]::Match($keystones, 'case "Elemental":[\s\S]*?break;').Value
if ($flat -match "Player\.") { throw "AVATAR lives in ElementalistPlayer and the affinity global: KeystonePlayer's Elemental case must add no flat stat." }

Write-Host "Elemental Attunement source smoke test passed."

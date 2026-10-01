$ErrorActionPreference = "Stop"

# THE ELEMENTALIST'S ATTUNEMENT. What the audits found and this pins shut:
#   2026-09-24 (the Elementalist pass)
#   * Both keys -- the element switch and the skill (Z, a key of its own) -- were read in
#     PostUpdate, for every copy of every Elementalist on the client: your Z ran the others'
#     skills on your screen. The skill is the Class Skill, read in ProcessTriggers.
#   * The charge filled only from the mod's own elemental bolts (on hit): every spell that costs
#     mana fills it now, and raises the mastery.
#   * The chill and the freeze were vanilla's Chilled / Frozen: PLAYER debuffs, which an NPC does
#     not have. Eternia's own NPC debuffs now.
#   2026-10-01 (ONE element: "que el elementalista se especialice solo en un elemento")
#   * Four elements -- Fire, Water, Wind, Earth -- and YOUR element is the chain of the Elemental
#     branch fed most. No switch, no mode key: the skill key alone.
#   * The mastery filled in minutes (fifty casts a level): MasteryStep x L x (L - 1) casts now.
#   2026-10-01 (THE INFUSION: "que mejore los proyectiles de cada arma ... que se sienta como una
#   mejora para el arma significativa", then "enlace elemental ... cuando llegue al 100 puedas
#   mejorar los misiles de manera visual y de daño")
#   * The skill is no blast any more (the ULTIMATE went): every spell fills the ELEMENTAL LINK,
#     and full, the skill key INFUSES every missile you cast for eight seconds (ten, twelve with
#     the tiers) -- bigger, harder, its element's own way. The Link does not fill while it runs.
#     The infused missiles carry the mark to every client; their blows are the owner's.
#   * The surge comes as the infusion fades (Elemental Surge); the keystone AVATAR makes the
#     infusion last longer and its element's effect double.
#   2026-10-01 (THE BALANCE PASS, tools\sim_elemental_infusion.ps1; the owner chose "Simular y
#   terminar"): late in the game the infusion ran four fifths of every fight -- the quick, costly
#   staves filled the Link in four seconds, the tiers filled it faster still, and the infusion
#   lasted twenty -- and a Wind AVATAR cast 70% faster. The Link fills by the time spent casting
#   (ten seconds, whatever the staff), the tiers lengthen and strengthen the infusion but fill no
#   faster, Wind's share is 10% and Earth's 30%, AVATAR lasts a quarter longer and never doubles
#   the haste, and the Apprentice's and the Sage's two bolts are 60% each.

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
    $triggers -notmatch "EterniaKeybinds\.SkillKey\.JustPressed\)\s*\{\s*TryInfuse\(\);") {
    throw "The infusion (the Class Skill) must be read in ProcessTriggers."
}
if ($triggers -match "ChangeNote|TrySwitch") { throw "There is no element switch since 2026-10-01: the mode key does nothing for the Elementalist." }
$post = Get-Block $player "public override void PostUpdate()"
if ($post -match "JustPressed|TryInfuse") {
    throw "PostUpdate runs for every copy of every player: the Elementalist's key must never be read there."
}
if ($keybinds -match "UltimateKey") { throw "The skill has no key of its own: it is the Class Skill." }
$try = Get-Block $player "private void TryInfuse()"
if ($try -notmatch 'if \(Infused\)' -or $try -notmatch 'Announce\("ON COOLDOWN"' -or $try -notmatch 'Announce\(\$"LINK ') {
    throw "A refused infusion must say why: one already runs, ON COOLDOWN, or the Link it still lacks."
}
if ($player -match "private void (Unleash|Inferno|TidalWave|Cyclone|Earthquake|Thunderstorm|Blizzard)\(" -or $player -match "public void Ultimate\(\)|TryUltimate") {
    throw "The Ultimate's blast is gone: the infusion took its place (2026-10-01)."
}

# --- 2. The Link and the mastery: every paid spell, any magic weapon -------------------------
$consume = Get-Block $player "public override void OnConsumeMana(Item item, int manaConsumed)"
if ($consume -notmatch "item\.mana <= 0" -or $consume -notmatch "CountsAsClass\(DamageClass\.Magic\)" -or
    $consume -notmatch "GainMastery\(\);" -or
    $consume -notmatch "if \(!Infused\)\s*\{\s*GainLink\(ElementalAttunement\.LinkForCast\(item\.useTime\) \* LinkGain\(\)\);") {
    throw "Every spell that costs mana -- any magic weapon -- must raise your mastery, and fill the Link unless an infusion runs."
}
if ((Const "LinkPerSecond") -ne 10 -or $numbers -notmatch "return LinkPerSecond \* System\.Math\.Max\(1, useTime\) / 60f;" -or $numbers -match "LinkPerMana|LinkBase") {
    throw "A cast fills the Link by the time it takes: ten seconds of casting fill it, whatever the staff."
}
$gain = Get-Block $player "private float LinkGain()"
if ($gain -notmatch "return 1f \+ AccLinkGain") { throw "The equipment's AccLinkGain must speed the Link." }
$reset = Get-Block $player "public override void ResetEffects()"
foreach ($hook in @("AccMasteryGain = 0f;", "AccLinkGain = 0f;", "AccLinkRegen = 0f;", "AccLinkKeep = 0f;", "AccInfusionPower = 0f;", "AccInfusionDuration = 0f;")) {
    if ($reset -notmatch [regex]::Escape($hook)) { throw "The equipment hooks reset every tick (the equipment re-applies them): '$hook' is missing." }
}
if ($post -notmatch "if \(Player\.whoAmI == Main\.myPlayer && AccLinkRegen > 0f && !Infused\)\s*\{\s*GainLink\(AccLinkRegen / 60f\);") {
    throw "AccLinkRegen fills the owner's Link, a sixtieth of it a tick -- never while infused."
}
$spend = Get-Block $player "public void ConsumeLink()"
if ($spend -notmatch "Link = System\.Math\.Clamp\(AccLinkKeep, 0f, MaxLink / 2f\);") { throw "An infusion spends the Link down to AccLinkKeep, never more than half." }
foreach ($projectile in @("ElementalArsenalBolt", "FireBoltProjectile", "IceBoltProjectile", "LightningBoltProjectile")) {
    $src = Read-File "Content\Projectiles\$projectile.cs"
    # The one exception is a staff's own signature: the Elemental Apprentice Staff's APPRENTICE
    # (2026-10-01) -- its strikes add a little Link on top of the casting, never while infused.
    if ($projectile -eq "ElementalArsenalBolt") {
        $src = [regex]::Replace($src, "case ElementalSignature\.Apprentice:\s*var ele = Main\.player\[Projectile\.owner\]\.GetModPlayer<ElementalistPlayer>\(\);\s*if \(!ele\.Infused\)\s*\{\s*ele\.GainLink\(ElementalSignature\.ApprenticeLink\);", "")
    }
    if ($src -match "GainLink\(|GainMastery\(") { throw "$projectile still fills on hit: the Link and the mastery come from casting (only the Apprentice's own strikes add Link, never while infused)." }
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

# --- 3. The infusion: how long, how hard; the owner decides, every client sees ------------------------
$infuse = Get-Block $player "public void Infuse()"
if ($infuse -notmatch "int element = Element;" -or
    $infuse -notmatch 'bool avatar = HasElementNode\(PassiveRegistry\.KeystoneName\("Elemental"\)\);' -or
    $infuse -notmatch "int ticks = \(int\)\(ElementalAttunement\.InfusionTicksFor\(tier\) \* \(1f \+ AccInfusionDuration\)\s*\* \(avatar \? ElementalAttunement\.AvatarDuration : 1f\)\);" -or
    $infuse -notmatch "float power = ElementalAttunement\.InfusionPower\(element, LevelOf\(element\), tier, AccInfusionPower\);" -or
    $infuse -notmatch "SetCooldown\(ElementalAttunement\.InfusionRest\)" -or $infuse -notmatch "ConsumeLink\(\);" -or
    $infuse -notmatch "BeginInfusion\(element, avatar, ticks, power\);") {
    throw "Infuse: YOUR element, for the tier's seconds (longer with the equipment and AVATAR), at its share grown by mastery and tier; the key rests and the Link is spent."
}
$ticksFor = [regex]::Match($numbers, "public static int InfusionTicksFor\(int tier\)[\s\S]+?\n {8}\}").Value
if ((Const "InfusionTicks") -ne 480 -or (Const "InfusionTierTicks") -ne 120 -or
    $ticksFor -notmatch "Perfected \? 2 : tier >= MechanicTier\.Deepened \? 1 : 0" -or $ticksFor -notmatch "return InfusionTicks \+ InfusionTierTicks \* steps;") {
    throw "The infusion lasts eight seconds, ten after Plantera, twelve after the Moon Lord."
}
if ($numbers -notmatch "public static readonly float\[\] InfusionDamage = \{ 0\.30f, 0\.20f, 0\.10f, 0\.30f \};") {
    throw "The infused missiles hit harder by Fire 30%, Water 20%, Wind 10% (and the Cyclone's haste), Earth 30%."
}
$power = [regex]::Match($numbers, "public static float InfusionPower\(int element, int level, int tier, float bonus\)[\s\S]+?\n {8}\}").Value
if ($power -notmatch "1f \+ MasteryPower \* \(System\.Math\.Clamp\(level, 1, MaxLevel\) - 1\)" -or
    $power -notmatch "InfusionDamage\[System\.Math\.Clamp\(element, 0, Count - 1\)\] \* mastery \* DamageMult\(tier\) \* \(1f \+ bonus\)" -or
    (Const "MasteryPower") -ne 0.05) {
    throw "The infusion's power: its element's share, +5% a mastery level past the first, the tier, the equipment."
}
$mult = [regex]::Match($numbers, "public static float DamageMult\(int tier\)[\s\S]+?\n {8}\}").Value
if ($mult -notmatch "Perfected \? 2f : tier >= MechanicTier\.Deepened \? 1\.5f : 1f") {
    throw "The infusion grows with the world: x1.5 after Plantera, x2 after the Moon Lord."
}
$end = Get-Block $player "private void EndInfusion()"
if ($end -notmatch 'if \(HasElementNode\("Elemental Surge"\)\)\s*\{\s*SurgeTimer = ElementalAttunement\.SurgeTicks \+ AccSurgeBonusTicks;') {
    throw "Elemental Surge: the infusion leaves its surge as it fades."
}
if ($post -notmatch "if \(--InfusionTimer <= 0\)\s*\{\s*EndInfusion\(\);") { throw "The infusion runs out, and ends there." }
$kill = Get-Block $player "public override void Kill(double damage, int hitDirection, bool pvp, Terraria.DataStructures.PlayerDeathReason damageSource)"
if ($kill -notmatch "Link = 0f;" -or $kill -notmatch "InfusionTimer = 0;") { throw "Death empties the Link and ends the infusion." }

# --- 4. The infused missiles: marked where cast, shaped, harder, their element's blow ---------------------
if ($affinity -notmatch "public override bool InstancePerEntity => true;") { throw "Each missile carries its own infusion: the global is per entity." }
$spawn = Get-Block $affinity "public override void OnSpawn(Projectile projectile, IEntitySource source)"
if ($spawn -notmatch "if \(ele\.Infused && projectile\.friendly && projectile\.damage > 0\)" -or
    $spawn -notmatch "Infusion = ele\.InfusedElement \+ 1;" -or $spawn -notmatch "InfusionPower = ele\.InfusionPowerNow;" -or $spawn -notmatch "Shape\(projectile, ele\);") {
    throw "Every missile that hurts, cast while the infusion runs, is marked with it and shaped."
}
$shape = Get-Block $affinity "private void Shape(Projectile projectile, ElementalistPlayer ele)"
foreach ($pin in @("projectile\.scale \*= ElementalAttunement\.InfernoScale;", "projectile\.penetrate \+= ElementalAttunement\.TidePierce \* Effect;",
                   "projectile\.velocity \*= ElementalAttunement\.CycloneVelocity;", "projectile\.penetrate \+= ElementalAttunement\.CyclonePierce \* Effect;",
                   "projectile\.scale \*= ElementalAttunement\.QuakeScale;")) {
    if ($shape -notmatch $pin) { throw "The infusion shapes its missiles: '$pin' is missing." }
}
$modify = Get-Block $affinity "public override void ModifyHitNPC("
if ($modify -notmatch "if \(Infused\)\s*\{\s*modifiers\.SourceDamage \*= 1f \+ InfusionPower;" -or $modify -notmatch "modifiers\.Knockback \*= ElementalAttunement\.QuakeKnockback;") {
    throw "An infused missile hits harder by its share; the Earthquake's hurls back."
}
$onHit = Get-Block $affinity "public override void OnHitNPC("
foreach ($pin in @("if \(!Infused \|\| !owner\)", "InfernoBlast\(target, damageDone, blast\);", "target\.AddBuff\(BuffID\.OnFire3, ElementalAttunement\.InfernoHellfireTicks\);",
                   "ElementalStatusGlobalNPC\.Freeze\(target, ElementalAttunement\.TideFreezeTicks\);", "ele\.TryTideHeal\(\);",
                   "target\.AddBuff\(BuffID\.Ichor, ElementalAttunement\.QuakeIchorTicks\);", "Shatter\(target, damageDone, shards\);")) {
    if ($onHit -notmatch $pin) { throw "The infusion's blow is the owner's: '$pin' is missing." }
}
$heal = Get-Block $player "public void TryTideHeal()"
if ($heal -notmatch "Player\.whoAmI != Main\.myPlayer" -or $heal -notmatch "tideHealCooldown = ElementalAttunement\.TideHealEvery;" -or
    $heal -notmatch "ElementalAttunement\.TideHeal \* EffectMult" -or $heal -notmatch "Player\.Heal\(") {
    throw "The Tidal Wave's heal: the owner's, three times a second at most, doubled by AVATAR."
}
$postAI = Get-Block $affinity "public override void PostAI(Projectile projectile)"
if ($postAI -notmatch "Lighting\.AddLight\(" -or $postAI -notmatch "Dust\.NewDustDirect\(" -or $postAI -notmatch "if \(InfusedElement == ElementalAttunement\.Wind && projectile\.owner == Main\.myPlayer\)\s*\{\s*Seek\(projectile\);") {
    throw "An infused missile trails its element on every client, and the Cyclone's seeks, steered by its owner."
}
# The mark travels: written and read field for field.
if ($affinity -notmatch "binaryWriter\.Write\(\(byte\)Infusion\);\s*if \(Infusion > 0\)\s*\{\s*bitWriter\.WriteBit\(InfusionAvatar\);\s*binaryWriter\.Write\(InfusionPower\);" -or
    $affinity -notmatch "Infusion = binaryReader\.ReadByte\(\);\s*if \(Infusion > 0\)\s*\{\s*InfusionAvatar = bitReader\.ReadBit\(\);\s*InfusionPower = binaryReader\.ReadSingle\(\);") {
    throw "The infusion's mark must be sent and read field for field (Send/ReceiveExtraAI)."
}

# --- 5. Multiplayer: the owner decides; every screen sees the infusion ------------------------------------
if ($infuse -notmatch "SendInfusion\(Mod, Player\.whoAmI, element, avatar, ticks, power, ignoreClient: -1\)" -or
    $player -notmatch "packet\.Write\(\(byte\)EterniaMessageType\.ElementalUltimate\);") {
    throw "The owner must send the infusion so the other clients see it."
}
$receive = Get-Block $player "public void ReceiveInfusion(int element, bool avatar, int ticks, float power)"
if ($receive -notmatch "Player\.whoAmI == Main\.myPlayer" -or $receive -notmatch "BeginInfusion\(element, avatar, ticks, power\);" -or $receive -match "SimpleStrikeNPC|Heal\(") {
    throw "A remote copy wears the infusion and never strikes or heals; the owner's own copy ignores the echo."
}
$case = [regex]::Match($mod, "case EterniaMessageType\.ElementalUltimate:[\s\S]+?ElementalistPlayer\.SendInfusion\([^\n]+").Value
if ($case -notmatch "ReceiveInfusion\(element, avatar, ticks, power\)" -or $case -notmatch "SendInfusion\(this, who, element, avatar, ticks, power, ignoreClient: whoAmI\)" -or $case -notmatch "who = whoAmI;") {
    throw "ETERNIA.HandlePacket must apply an infusion to the sender's copy and relay it to every other client."
}
# The packet is read in the order it is written: who, element, avatar, ticks, power.
if ($player -notmatch "packet\.Write\(\(byte\)who\);\s*packet\.Write\(\(byte\)element\);\s*packet\.Write\(avatar\);\s*packet\.Write\(ticks\);\s*packet\.Write\(power\);" -or
    $case -notmatch "int who = reader\.ReadByte\(\);\s*int element = reader\.ReadByte\(\);\s*bool avatar = reader\.ReadBoolean\(\);\s*int ticks = reader\.ReadInt32\(\);\s*float power = reader\.ReadSingle\(\);") {
    throw "The infusion's packet must be read field for field as it is written."
}

# --- 6. The element on every hit is REAL ------------------------------------------------------------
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

# --- 7. The promotion staff fires your element --------------------------------------------------------
$staff = Read-File "Content\Items\Weapons\Magic\ElementalApprenticeStaff.cs"
if ($staff -notmatch "int element = elementalist\.Element;" -or
    $staff -notmatch "ModContent\.ProjectileType<ElementalArsenalBolt>\(\),[\s\S]*?element,\s*ElementalSignature\.Apprentice," -or
    $staff -match "IceBoltProjectile|FireBoltProjectile>\(\);") {
    throw "The Elemental Apprentice Staff fires your element: the arsenal's bolt in your element's form, with its APPRENTICE signature (it fired the Eternal's fire and ice bolts until 2026-10-01)."
}

# --- 8. The readout over the player: your element's gem, the Link, no printed key -------------------------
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
if ($ui -match "for \(int i = 0; i < 5; i\+\+\)|CataclysmColor|openedCataclysm|ULTIMATE READY") { throw "The readout shows YOUR element's gem and the Link: no five gems, no CATACLYSM, no Ultimate." }
if ($ui -notmatch 'int element = ele\.Infused \? ele\.InfusedElement : ele\.Element;' -or $ui -notmatch '"LINK READY"' -or
    $ui -notmatch '\$"\{ElementalAttunement\.InfusionNames\[element\]\} \{ele\.InfusionTimer / 60f:0\.0\} s"' -or $ui -notmatch '\$"SURGE \{ele\.SurgeTimer / 60f:0\.0\} s"') {
    throw "The readout carries your element (the infusion's while it runs), LINK READY, the infusion's name and time, or the SURGE's."
}

# --- 9. The Awakening says what grows ------------------------------------------------------------
$ceremonyText = Read-File "Content\Systems\AwakeningCeremony.cs"
if ($ceremonyText -notmatch 'Every spell fills your ELEMENTAL LINK: full, press \{KEY\} and for eight seconds every missile you cast is your element' -or
    $ceremonyText -notmatch '"Elementalist" => final\s*\?\s*\$"Your INFUSION''s power doubles and it lasts twelve seconds, and every Surge lasts \{window\} longer\."' -or
    $ceremonyText -notmatch ':\s*\$"Your INFUSION''s power grows by half and it lasts ten seconds, and every Surge lasts \{window\} longer\."' -or
    $ceremonyText -match "fills the Link \{gain\}") {
    throw "The Elementalist's Awakening and deepening lines must say what the Link and the infusion are, and what they gain."
}
if ($ceremonyText -match 'Five elements answer|switching element|flow between the elements|Every ULTIMATE') { throw "The Awakening still speaks of five elements, a switch or the Ultimate." }
$tier = Read-File "Content\Players\MechanicTierPlayer.cs"
if ($tier -match "elementalist\.AccLinkGain" -or $tier -notmatch "elementalist\.AccSurgeBonusTicks \+= window;") { throw "The tiers lengthen the Surge, as the Awakening says -- and never fill the Link faster (the balance pass)." }

# --- 10. The branch sharpens your element and its infusion; AVATAR doubles it ------------------------------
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

$blast = Pct ((Const "InfernoBlastShare") + (Const "PyromancerBlastShare"))
if ((Card "Pyromancer") -notmatch "\+$(Pct ((Const 'PyromancerVsBurning') - 1))% against burning foes \(not $(Pct ((Const 'FireVsBurning') - 1))%\), and the Inferno's blast takes $blast% of the hit, not half" -or
    (Const "InfernoBlastShare") -ne 0.5 -or
    $onHit -notmatch 'ElementalAttunement\.InfernoBlastShare\s*\+ \(ele\.HasElementNode\("Pyromancer"\) \? ElementalAttunement\.PyromancerBlastShare : 0f\)') {
    throw "Pyromancer's card promises a stronger burn bonus and a $blast% Inferno blast: the code must read both."
}
if ((Card "Ember Fury") -notmatch "your burn lasts $((Const 'EmberFuryBurnTicks') / 60) s, not $((Const 'FireBurnTicks') / 60)") { throw "Ember Fury's card: the burn's seconds are the code's." }
if ((Card "Wildfire") -notmatch "within $((Const 'WildfireRadius') / 16) tiles ablaze" -or $affinity -notmatch 'if \(owner && diedBurning && ele\.HasElementNode\("Wildfire"\)\)') { throw "Wildfire: a foe that dies burning sets the tiles around it ablaze, as far as the card says." }
if ((Card "Frozen Tide") -notmatch "one hit in four freezes a lesser foe \(not one in eight\), and in the Tidal Wave one in two \(not one in three\)" -or
    (Const "FrozenTideHitFreezeOneIn") -ne 4 -or (Const "FreezeOneIn") -ne 8 -or (Const "FrozenTideFreezeOneIn") -ne 2 -or (Const "TideFreezeOneIn") -ne 3 -or
    $onHit -notmatch 'int tideOneIn = ele\.HasElementNode\("Frozen Tide"\) \? ElementalAttunement\.FrozenTideFreezeOneIn : ElementalAttunement\.TideFreezeOneIn;') {
    throw "Frozen Tide's card: one hit in four, one in two in the Tidal Wave -- the code's numbers."
}
if ((Card "Tidecaller") -notmatch "two more life a second, and the Tidal Wave heals twice as much" -or (Const "TidecallerRegen") -ne 4 -or (Const "TidecallerHealMult") -ne 2 -or
    $heal -notmatch 'HasElementNode\("Tidecaller"\) \? ElementalAttunement\.TidecallerHealMult : 1') {
    throw "Tidecaller's card: two more life a second (four half-points of regen) and the Tidal Wave's heal twice as large."
}
if ((Card "Undertow") -notmatch "\($(Pct (Const 'DeepChillSlow'))%, bosses $(Pct (Const 'BossDeepChillSlow'))%\)") { throw "Undertow's card gives the deep chill's numbers." }
if ((Card "Tempest Winds") -notmatch "the Cyclone's missiles seek from $((Const 'TempestWindsSeekRange') / 16) tiles, not $((Const 'CycloneSeekRange') / 16)" -or
    $affinity -notmatch 'HasElementNode\("Tempest Winds"\)\s*\? ElementalAttunement\.TempestWindsSeekRange\s*: ElementalAttunement\.CycloneSeekRange') {
    throw "Tempest Winds' card: the Cyclone's seeking reach is the code's."
}
if ((Card "Eye of the Storm") -notmatch "\+$(Pct (Const 'EyeCastSpeed'))% cast speed, and $(Pct (Const 'EyeCycloneCastSpeed'))% more while the Cyclone runs" -or
    $player -notmatch 'HasElementNode\("Eye of the Storm"\) \? ElementalAttunement\.EyeCycloneCastSpeed : 0f') {
    throw "Eye of the Storm's card: its cast speed, and more in the Cyclone."
}
if ((Card "Tectonic") -notmatch "the rock burst reaches $([math]::Round((Const 'TectonicBurstRadius') / 16)) tiles, and the Earthquake's stones shatter into five shards, not three" -or
    (Const "TectonicShards") -ne 5 -or (Const "QuakeShards") -ne 3 -or
    $onHit -notmatch 'HasElementNode\("Tectonic"\) \? ElementalAttunement\.TectonicShards : ElementalAttunement\.QuakeShards') {
    throw "Tectonic's card: the Earthquake's five shards are the code's."
}
if ((Card "Mountain Heart") -notmatch "you take $(Pct (Const 'MountainEndurance'))% less damage with magic in hand, the rock burst reaches two more foes, and the Earthquake gives $((Const 'MountainQuakeDefense')) more defense" -or
    (Const "MountainBurstTargets") -ne 2 -or
    $player -notmatch 'HasElementNode\("Mountain Heart"\) \? ElementalAttunement\.MountainQuakeDefense : 0') {
    throw "Mountain Heart's card: the damage taken, the two more foes and the Earthquake's defense are the code's."
}
if ((Card "Elemental Flux") -notmatch "your element's mastery grows half again as fast" -or (Const "FluxMasteryGain") -ne 0.5) { throw "Elemental Flux: the mastery half again as fast." }
if ((Card "Elemental Surge") -notmatch "your infusion leaves a SURGE as it fades, \+$(Pct (Const 'SurgeDamage'))% magic damage for $((Const 'SurgeTicks') / 60) s") {
    throw "Elemental Surge: the infusion leaves the surge the card promises."
}
$tideNode = Pct (Const "PrimordialTideCharge")
if ((Card "Primordial Tide") -notmatch "\+8% magic damage - Elementalist: every cast fills the Elemental Link $tideNode% faster" -or
    $gain -notmatch 'HasElementNode\("Primordial Tide"\) \? ElementalAttunement\.PrimordialTideCharge : 0f' -or
    $stats -notmatch 'HasActivePassive\(soulPlayer\.ActiveSoul, "Primordial Tide"\)\)\s*\{\s*Player\.GetDamage\(DamageClass\.Magic\) \+= 0\.08f;') {
    throw "Primordial Tide's card: +8% magic damage (EterniaStatsPlayer) and a Link $tideNode% faster (LinkGain)."
}

# AVATAR: the keystone is the mechanic's, and the card says what it does.
if ($registry -notmatch '"Elemental" => "Avatar",') { throw "The Elemental keystone is AVATAR." }
$avatarCard = [regex]::Match($registry, '"Elemental" => "(KEYSTONE - AVATAR:[^"]+)"').Groups[1].Value
if ($avatarCard -notmatch "your infusion lasts a quarter longer, and its element's effect is doubled" -or
    $avatarCard -notmatch "the Inferno's blast \(up to the whole hit\), the Tidal Wave's freezes and its heal, the Cyclone's pierce, the Earthquake's shards and its stance" -or
    $avatarCard -match "haste" -or (Const "AvatarDuration") -ne 1.25 -or (Const "AvatarEffect") -ne 2) {
    throw "AVATAR's card: the infusion a quarter longer, its element's effect doubled (never the haste) -- the code's numbers."
}
# Every doubled effect the card names reads AVATAR's Effect.
if ($affinity -notmatch "private int Effect => InfusionAvatar \? ElementalAttunement\.AvatarEffect : 1;" -or
    $player -notmatch "public int EffectMult => InfusedAvatar \? ElementalAttunement\.AvatarEffect : 1;" -or
    $onHit -notmatch "float blast = System\.Math\.Min\(1f, Effect \*" -or $onHit -notmatch "Main\.rand\.NextFloat\(\) < Effect / \(float\)tideOneIn" -or
    $onHit -notmatch "int shards = Effect \*" -or $shape -notmatch "CyclonePierce \* Effect" -or
    $player -notmatch "Player\.GetAttackSpeed\(DamageClass\.Magic\) \+= ElementalAttunement\.CycloneCastSpeed" -or $player -match "EffectMult \* \(ElementalAttunement\.CycloneCastSpeed" -or
    $player -notmatch "Player\.statDefense \+= EffectMult \* \(ElementalAttunement\.QuakeDefense") {
    throw "AVATAR doubles every effect its card names -- the blast, the freezes, the heal, the pierce, the shards, the stance -- and never the Cyclone's haste."
}
$flat = [regex]::Match($keystones, 'case "Elemental":[\s\S]*?break;').Value
if ($flat -match "Player\.") { throw "AVATAR lives in ElementalistPlayer and the affinity global: KeystonePlayer's Elemental case must add no flat stat." }

Write-Host "Elemental Attunement source smoke test passed."

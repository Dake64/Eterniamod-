$ErrorActionPreference = "Stop"

# THE INFINITY MAGE'S WELL (2026-09-19, the Infinity Mage pass). Owner: "que esta subclase sea una
# version mejorada del mago que ya existe" -- the plain Mage, perfected. Since 2026-09-26 the well is
# its ARSENAL's ("deberias hacer que las armas del mago infinito si llenen el pozo, que tengan esa
# caracteristica"): OVERFLOW fills with every cast of an Infinity weapon (by rhythm and by weight)
# and settles in silence; the fuller the well, the harder the arsenal hits. Full, the skill key
# opens the ARCANE OVERLOAD: the arsenal casts free and a quarter harder for five seconds, and --
# since 2026-09-26 ("siento que esta muy normal") -- the well bursts into DROPS that orbit you
# (one more with every spell up to 3/4/5 by tier), fire homing bolts with every spell (the echo,
# made visible), shield you with your mana (half of every blow) and dive at the foes when it
# closes. Plantera teaches the well to survive it in half, the Moon Lord in whole. What has to
# stay true:
#   - only the arsenal (InfinityOverflow.IsArsenal: the Infinity weapons, vanilla's and any magic
#     weapon that is not another subclass's) fills the well, carries its weight and the
#     Overload, and wakes the drops;
#   - the readout is a DROP of mana that fills (the owner: "una gota de mana y no ... un circulo");
#   - the numbers live in ONE place (InfinityOverflow) and the mechanic reads them from there;
#   - the well fills when mana is PAID (OnConsumeMana), never when the key is merely pressed,
#     and it is sealed while the Overload runs;
#   - the tree, the sets and the accessories reach the loop through Acc* hooks that are reset
#     every frame and read by the mechanic;
#   - stats are written in PostUpdateEquips, never in PostUpdate (a stat written there lands a
#     frame late and only reaches the tooltip);
#   - a failed press SAYS why; death closes the loop; the drops are spawned, fired and sent
#     diving by the owner's client alone, and never pay anything back;
#   - the Overload travels (packet, relay, server never trusts the claimed index) and a remote
#     copy never decides;
#   - the readout is a well that fills, prints no key, and the generic bar leaves the Infinity
#     Mage alone.

$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    return Get-Content -Raw $path
}

$numbers = Read-File (Join-Path $repoRoot "Content\Progression\InfinityOverflow.cs")
$mage    = Read-File (Join-Path $repoRoot "Content\Players\InfinityMagePlayer.cs")
$drop    = Read-File (Join-Path $repoRoot "Content\Projectiles\OverloadDrop.cs")
$dropBolt = Read-File (Join-Path $repoRoot "Content\Projectiles\OverloadDropBolt.cs")
$ui      = Read-File (Join-Path $repoRoot "Content\UI\InfinityOverflowUI.cs")
$mod     = Read-File (Join-Path $repoRoot "ETERNIA.cs")
$sheet   = Read-File (Join-Path $repoRoot "Content\UI\SoulUI.cs")
$keys    = Read-File (Join-Path $repoRoot "Content\Players\KeystonePlayer.cs")

# --- 1. One source of numbers --------------------------------------------------------------------
foreach ($constant in @(
    'public const float Max = 100f;',
    'public const float GainBase = 4f;',
    'public const float GainPerMana = 0.075f;',
    'public const int DecayGraceTicks = 90;',
    'public const float DecayPerTick = 0.12f;',
    'public const float BrimFraction = 0.9f;',
    'public const float BrimDamage = 0.15f;',
    'public const int OverloadTicks = 300;',
    'public const int Cooldown = 600;',
    'public const float OverloadDamage = 0.25f;',
    'public const int OverloadManaRegen = 20;',
    'public const float EchoDamage = 0.35f;',
    'public const float DeepenedKeep = 0.5f;',
    'public const float PerfectedDurationMult = 1.5f;',
    'public const int KeystoneExtendTicks = 9;',
    'public const int KeystoneExtendCap = 180;',
    'public const float KeystoneRefill = 0.5f;')) {
    if ($numbers -notmatch [regex]::Escape($constant)) { throw "InfinityOverflow.cs is missing '$constant'." }
}
foreach ($helper in @('GainForCast\(int mana\)', 'WeightBonus\(float overflow, float brimBonus\)', 'DurationFor\(int tier\)', 'KeepFor\(int tier\)', 'CooldownFor\(int tier\)', 'OverloadText\(int tier\)')) {
    if ($numbers -notmatch "public static [a-z]+ $helper") { throw "InfinityOverflow must carry the helper $helper." }
}
# The mechanic never spells the well's own numbers: they live in InfinityOverflow. (A node's
# own bonus -- Residual Charge's quarter, Overcharge's tenth -- is the node's, and stays here.)
$mageBody = ($mage -split "`n" | Where-Object { $_ -notmatch '^\s*//' }) -join "`n"
foreach ($literal in @('0\.12f', '= 300', '= 600', '\+= 7f', 'MaxOverflow')) {
    if ($mageBody -match $literal) { throw "InfinityMagePlayer spells '$literal' instead of reading InfinityOverflow." }
}
# And nothing anywhere still reads the retired constant or its hardcoded hundred.
foreach ($file in @("Content\UI\SoulUI.cs", "Content\UI\SubclassResourceUI.cs", "Content\Items\Armor\EverflowSet.cs")) {
    $text = Read-File (Join-Path $repoRoot $file)
    if ($text -match 'InfinityMagePlayer\.MaxOverflow' -or $text -match 'Overflow / 100f') { throw "$file still reads the retired MaxOverflow / a hardcoded 100: read InfinityOverflow.Max." }
}
if ($mage -notmatch 'InfinityOverflow\.GainForCast\(item\.mana\)' -or $mage -notmatch 'InfinityOverflow\.DecayPerTick \* AccOverflowDecayMult' -or $mage -notmatch 'InfinityOverflow\.WeightBonus\(Overflow, InfinityOverflow\.BrimDamage \+ AccBrimDamage\)') {
    throw "The mechanic reads its gain, decay and weight from InfinityOverflow."
}
if ($mage -notmatch 'InfinityOverflow\.CooldownFor\(tier\)' -or $mage -notmatch 'InfinityOverflow\.KeepFor\(tier\)' -or $mage -notmatch 'InfinityOverflow\.DurationFor\(tier\)') {
    throw "The Overload's cooldown, keep and duration come from InfinityOverflow, by tier."
}

# --- 2. The well fills when mana is PAID, sealed under the Overload ------------------------------
$consume = [regex]::Match($mage, 'public override void OnConsumeMana\(Item item, int manaConsumed\)([\s\S]+?)\n        \}').Groups[1].Value
if (-not $consume) { throw "InfinityMagePlayer fills the well in OnConsumeMana (when the mana is actually paid)." }
if ($consume -notmatch '\|\| !InfinityOverflow\.IsArsenal\(item\)\)') { throw "Only the ARSENAL feeds the well (2026-09-26): another subclass's spell is just a spell." }
if ($consume -match 'CountsAsClass\(DamageClass\.Magic\)') { throw "OnConsumeMana asks the arsenal (InfinityOverflow.IsArsenal), not the damage class alone." }
# The arsenal: every magic weapon that is not another subclass's -- the Infinity weapons, vanilla's
# ("haz que tambien las armas que ya existen del vanilla sean parte del mago infinito"), the plain ones.
if ($numbers -notmatch 'public static bool IsArsenal\(Item item\) =>\s*item != null && !item\.IsAir\s*&& item\.DamageType\.CountsAsClass\(DamageClass\.Magic\)\s*&& !IsOtherSubclassWeapon\(item\);') {
    throw "The arsenal is every magic weapon that is not another subclass's (InfinityOverflow.IsArsenal)."
}
$foreign = [regex]::Match($numbers, 'public static bool IsOtherSubclassWeapon\(Item item\) =>([\s\S]+?);').Groups[1].Value
foreach ($other in @('Magic\.ElementalStaff', 'Magic\.ElementalApprenticeStaff', 'Magic\.CurseWeapon', 'Magic\.CursedApprenticeTome', 'Summoner\.BeginnerNecromancyBook', 'Summoner\.SpecializedGrimoire', 'Promotion\.ArcaneFocus')) {
    if ($foreign -notmatch "item\.ModItem is Eternia\.Content\.Items\.Weapons\.$other\b") { throw "IsOtherSubclassWeapon must name $($other): another subclass's weapon never fills the well." }
}
if ($foreign -match 'InfinityWeapon|InfinityTome') { throw "The Infinity weapons are the arsenal's own, never another subclass's." }
# Every weapon of the arsenal says so on its tooltip: the Infinity weapons their own line, any other
# magic weapon -- to an Infinity Mage only -- whether it fills the well.
$base = Read-File (Join-Path $repoRoot "Content\Items\Weapons\Magic\InfinityWeapon.cs")
$tome = Read-File (Join-Path $repoRoot "Content\Items\Weapons\Promotion\InfinityTome.cs")
foreach ($pair in @(@('InfinityWeapon', $base), @('InfinityTome', $tome))) {
    if ($pair[1] -notmatch 'new TooltipLine\(Mod, "EterniaInfinityArsenal", InfinityOverflow\.ArsenalText\)') { throw "$($pair[0]) must print the arsenal's line (InfinityOverflow.ArsenalText)." }
}
if ($numbers -notmatch 'public const string ArsenalText =\s*"INFINITY - its casts fill the Infinity Mage''s well and carry its power";') { throw "The arsenal's line says what it means." }
$lines = Read-File (Join-Path $repoRoot "Content\Globals\InfinityArsenalGlobalItem.cs")
if ($lines -notmatch 'GetModPlayer<InfinityMagePlayer>\(\)\.IsActiveInfinityMage\(\)' -or $lines -notmatch 'if \(InfinityOverflow\.IsOtherSubclassWeapon\(item\)\)[\s\S]{0,200}ForeignText' -or $lines -notmatch 'else if \(item\.mana > 0\)[\s\S]{0,200}FillsText') {
    throw "InfinityArsenalGlobalItem tells an Infinity Mage whether a magic weapon fills the well (another subclass's: no)."
}
if ($consume -notmatch 'if \(Overloaded\)[\s\S]{0,1200}return;\s*\}\s*AddOverflow\(InfinityOverflow\.GainForCast\(item\.mana\)\);') { throw "Overloaded, a cast feeds nothing (the well is sealed); otherwise it adds GainForCast." }
if ($consume -notmatch 'PassiveRegistry\.KeystoneName\("Infinity"\)' -or $consume -notmatch 'OverloadExtended < InfinityOverflow\.KeystoneExtendCap' -or $consume -notmatch 'OverloadTicksLeft \+= InfinityOverflow\.KeystoneExtendTicks;') {
    throw "Perpetuum (the Infinity keystone) prolongs the Overload per cast, capped."
}
if ($mage -match 'public override bool CanUseItem') { throw "The well no longer fills on CanUseItem: a cast refused for want of mana fed it." }
# The well settles in SILENCE: a paid spell resets the grace, and the decay waits it out (a slow
# heavy staff used to lose most of what it poured in to a decay that ran while casting).
if ($consume -notmatch 'ticksSinceCast = 0;') { throw "A paid spell resets the silence counter." }
if ($mage -notmatch 'if \(ticksSinceCast < InfinityOverflow\.DecayGraceTicks\)\s*\{\s*ticksSinceCast\+\+;\s*\}\s*else if \(Overflow > 0f\)') { throw "The well only settles after InfinityOverflow.DecayGraceTicks of silence." }

# --- 3. The hooks: reset every frame, read by the mechanic ------------------------------------------
$reset = [regex]::Match($mage, 'public override void ResetEffects\(\)([\s\S]+?)\n        \}').Groups[1].Value
foreach ($hook in @('AccOverflowGainMult = 1f;', 'AccOverflowDecayMult = 1f;', 'AccBrimDamage = 0f;', 'AccOverloadDurationMult = 1f;', 'AccOverloadPower = 0f;', 'AccOverloadKeep = 0f;', 'AccEchoDamage = 0f;')) {
    if ($reset -notmatch [regex]::Escape($hook)) { throw "ResetEffects must reset the hook: $hook" }
}
foreach ($read in @('AccOverflowGainMult;', 'InfinityOverflow\.DecayPerTick \* AccOverflowDecayMult', 'AccBrimDamage\)', '\* AccOverloadDurationMult\)', 'AccOverloadPower', '\+ AccOverloadKeep', 'InfinityOverflow\.EchoDamage \+ AccEchoDamage')) {
    if ($mage -notmatch $read) { throw "A hook nothing reads is a lie: '$read' must reach the mechanic." }
}

# --- 4. Stats in PostUpdateEquips, never in PostUpdate ----------------------------------------------------
$postUpdate = [regex]::Match($mage, 'public override void PostUpdate\(\)([\s\S]+?)\n        \}').Groups[1].Value
if ($postUpdate -match 'GetDamage\(|manaCost|manaRegenBonus|statManaMax2') { throw "InfinityMagePlayer.PostUpdate writes a stat; stats belong in PostUpdateEquips." }
$equips = [regex]::Match($mage, 'public override void PostUpdateEquips\(\)([\s\S]+?)\n        \}').Groups[1].Value
if ($equips -notmatch 'Player\.manaCost = 0f;' -or $equips -notmatch 'Player\.manaRegenBonus \+= InfinityOverflow\.OverloadManaRegen;' -or $equips -notmatch 'Player\.GetDamage\(DamageClass\.Magic\) \+= WellWeightBonus\(\);') {
    throw "PostUpdateEquips carries the well's weight and the Overload's free casting, damage and regen."
}
# The well's weight and the Overload reach only the arsenal in hand; the mana pours back whatever you hold.
if ($mage -notmatch 'public bool WieldingArsenal => InfinityOverflow\.IsArsenal\(Player\.HeldItem\);') { throw "WieldingArsenal reads the arsenal in hand." }
$weight = [regex]::Match($mage, 'public float WellWeightBonus\(\)([\s\S]+?)\n        \}').Groups[1].Value
if ($weight -notmatch 'if \(!WieldingArsenal\)\s*\{\s*return 0f;\s*\}\s*return InfinityOverflow\.WeightBonus\(Overflow, InfinityOverflow\.BrimDamage \+ AccBrimDamage\);') { throw "The well weighs only on the arsenal." }
$overloadBonus = [regex]::Match($mage, 'public float OverloadDamageBonus\(\)([\s\S]+?)\n        \}').Groups[1].Value
if ($overloadBonus -notmatch 'if \(!Overloaded \|\| !WieldingArsenal\)\s*\{\s*return 0f;') { throw "The Overload's damage is the arsenal's." }
if ($equips -notmatch 'if \(WieldingArsenal\)\s*\{\s*Player\.manaCost = 0f;\s*Player\.GetDamage\(DamageClass\.Magic\) \+= OverloadDamageBonus\(\);\s*\}\s*Player\.manaRegenBonus \+= InfinityOverflow\.OverloadManaRegen;') {
    throw "Overloaded, the arsenal casts free and harder; the regen is for whatever you hold."
}
if ($equips -notmatch 'if \(WieldingArsenal && Overflow >= InfinityOverflow\.Max \* 0\.5f && HasInfinityPassive\("Surging Well"\)\)') { throw "Surging Well weighs on the arsenal, like the well." }
# The Overload shows on the body (a power state must show in numbers, on the body and on the attack).
if ($equips -notmatch 'Player\.armorEffectDrawShadow = true;\s*Player\.armorEffectDrawOutlines = true;' -or $equips -notmatch 'armorEffectDrawShadowEOCShield = true;') {
    throw "The Overload shows on the body: afterimages and the outline, the dash ghosts when Perfected."
}

# --- 5. A failed press says why; death closes the loop -----------------------------------------------------
$triggers = [regex]::Match($mage, 'public override void ProcessTriggers\(TriggersSet triggersSet\)([\s\S]+?)\n        \}').Groups[1].Value
if ($triggers -notmatch 'Announce\("ON COOLDOWN"' -or $triggers -notmatch 'Announce\(\$"OVERFLOW \{\(int\)Overflow\}/\{\(int\)InfinityOverflow\.Max\}"') { throw "A failed press must say why (cooldown, the well not full)." }
if ($triggers -notmatch 'EterniaKeybinds\.SkillKey\.JustPressed') { throw "The Overload is the class Skill key." }
$kill = [regex]::Match($mage, 'public override void Kill\(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource\)([\s\S]+?)\n        \}').Groups[1].Value
if ($kill -notmatch 'Overflow = 0f;' -or $kill -notmatch 'OverloadTicksLeft = 0;') { throw "Death empties the well and closes the Overload." }
if ($mage -notmatch 'public bool Brimming => Overflow >= InfinityOverflow\.Max \* InfinityOverflow\.BrimFraction;') { throw "Brimming is the one definition of 'nine tenths full', for the sets and the nodes." }

# --- 6. The Overload's DROPS (2026-09-26): the owner found the Overload "muy normal" ----------------------------
# The pale ghost copy of the spell is gone; the echo is the drops' bolts now.
if (Test-Path (Join-Path $repoRoot "Content\Projectiles\ArcaneEchoGlobalProjectile.cs")) { throw "The ghost echo retired: the drops answer the spells (OverloadDrop / OverloadDropBolt)." }
$bolt = Read-File (Join-Path $repoRoot "Content\Projectiles\ManaBolt.cs")
if ($bolt -match 'IsEcho') { throw "ManaBolt has no echo copies to tell apart any more." }
foreach ($pin in @('public const float DropShare = 0.4f;', 'public const int DropFireCooldown = 20;', 'public const float DropReach = 640f;', 'public const float FinaleShare = 0.6f;', 'public const float ManaShieldShare = 0.5f;')) {
    if ($numbers -notmatch [regex]::Escape($pin)) { throw "InfinityOverflow must declare: $pin" }
}
# The crescendo's cap: three, four from Plantera, five from the Moon Lord.
if ($numbers -notmatch 'return tier >= MechanicTier\.Perfected \? 5\s*: tier >= MechanicTier\.Deepened \? 4\s*: 3;') { throw "DropCapFor: three, four from Plantera, five from the Moon Lord." }
# The opening: the first drop, on the owner's client.
$overload = [regex]::Match($mage, 'private void Overload\(\)([\s\S]+?)\n        \}').Groups[1].Value
if ($overload -notmatch 'if \(Player\.whoAmI == Main\.myPlayer\)\s*\{[\s\S]{0,400}AddDrop\(\);') { throw "The Overload opens with the first drop, spawned by the owner's client." }
# Every spell of the arsenal in the Overload: the drops answer, then the crescendo adds one -- owner only.
$consume = [regex]::Match($mage, 'public override void OnConsumeMana\(Item item, int manaConsumed\)([\s\S]+?)\n        \}').Groups[1].Value
if ($consume -notmatch 'if \(Player\.whoAmI == Main\.myPlayer\)\s*\{\s*lastArsenalDamage = Player\.GetWeaponDamage\(item\);\s*FireDrops\(item\);\s*AddDrop\(\);') { throw "Overloaded, each spell makes the drops fire and adds one (the owner's client)." }
$add = [regex]::Match($mage, 'private void AddDrop\(\)([\s\S]+?)\n        \}').Groups[1].Value
if ($add -notmatch 'int cap = InfinityOverflow\.DropCapFor\(MechanicTier\.Current\(\)\);' -or $add -notmatch 'if \(drops\.Count >= cap\)') { throw "The crescendo stops at the tier's cap." }
$fire = [regex]::Match($mage, 'private void FireDrops\(Item item\)([\s\S]+?)\n        \}').Groups[1].Value
if ($fire -notmatch 'float fraction = EchoFraction\(\);' -or $fire -notmatch 'fraction = weapon\.EchoFractionFor\(Player, fraction\);') { throw "The drops carry the echo's share (the hooks, Twin Cast, the Codex's whole spell)." }
if ($fire -notmatch 'Player\.GetWeaponDamage\(item\) \* fraction \* InfinityOverflow\.DropShare' -or $fire -notmatch 'if \(drop\.localAI\[0\] > 0f\)\s*\{\s*continue;' -or $fire -notmatch 'drop\.localAI\[0\] = InfinityOverflow\.DropFireCooldown;') {
    throw "Each ready drop fires DropShare of the echo, then rests DropFireCooldown ticks."
}
# The finale: the drops dive when the Overload closes; the closing is the owner's.
$end = [regex]::Match($mage, 'private void EndOverload\(\)([\s\S]+?)\n        \}').Groups[1].Value
if ($end -notmatch '^\s*\{\s*// The finale first, while the drops still orbit\.\s*StartFinale\(\);') { throw "The finale opens the closing, while the drops still orbit." }
$finale = [regex]::Match($mage, 'private void StartFinale\(\)([\s\S]+?)\n        \}').Groups[1].Value
if ($finale -notmatch 'lastArsenalDamage \* InfinityOverflow\.FinaleShare' -or $finale -notmatch 'drop\.ai\[1\] = 1f;' -or $finale -notmatch 'drop\.netUpdate = true;') { throw "The finale sends every drop diving for FinaleShare of the last spell, synced." }
# The mana shield: half of every blow paid with mana, while overloaded.
if ($mage -notmatch 'public override void ModifyHurt\(ref Player\.HurtModifiers modifiers\)\s*\{\s*if \(Overloaded && IsActiveInfinityMage\(\)\)\s*\{\s*modifiers\.ModifyHurtInfo \+= PayWithMana;') { throw "Overloaded, the mana shield takes every blow." }
$shield = [regex]::Match($mage, 'private void PayWithMana\(ref Player\.HurtInfo info\)([\s\S]+?)\n        \}').Groups[1].Value
if ($shield -notmatch 'System\.Math\.Min\(\(int\)\(info\.Damage \* InfinityOverflow\.ManaShieldShare\), Player\.statMana\)' -or $shield -notmatch 'info\.Damage -= absorbed;\s*Player\.statMana -= absorbed;') { throw "The shield pays ManaShieldShare of the blow with mana, never more than there is." }
# The drop's life is the owner's; orbiting it strikes nothing, diving it strikes once.
if ($drop -notmatch 'Projectile\.friendly = Diving;' -or $drop -notmatch 'if \(Projectile\.owner == Main\.myPlayer && \(!owner\.active \|\| owner\.dead \|\| !mage\.Overloaded\)\)\s*\{\s*Projectile\.Kill\(\);') { throw "OverloadDrop: harmless while it orbits; only the owner kills it when the Overload is gone." }
if ($drop -notmatch 'float angle = Main\.GameUpdateCount \* InfinityOverflow\.DropOrbitSpeed \+ Projectile\.ai\[0\] \* MathHelper\.TwoPi / cap;') { throw "Every client places the orbit from the drop's slot." }
if ($dropBolt -notmatch 'InfinityMagePlayer\.NearestFoe\(Projectile\.Center, InfinityOverflow\.DropReach, null\)' -or $dropBolt -match 'GiveMana|FeedOverflow') { throw "OverloadDropBolt seeks the nearest foe and never pays anything back." }

# --- 7. Multiplayer: the Overload travels; a remote copy never decides ------------------------------------------
if ($mod -notmatch "(?m)^\s+Overload,?\s*$" -or $mod -notmatch 'case EterniaMessageType\.Overload:') { throw "EterniaMessageType.Overload and its HandlePacket case must exist." }
$case = [regex]::Match($mod, 'case EterniaMessageType\.Overload:([\s\S]+?)(?=\n\s+case EterniaMessageType\.)').Groups[1].Value
if ($case -notmatch 'if \(Main\.netMode == NetmodeID\.Server\)\s*\{\s*who = whoAmI;' -or $case -notmatch 'ReceiveOverload\(duration\);' -or $case -notmatch 'InfinityMagePlayer\.SendOverload\(this, who, duration, ignoreClient: whoAmI\);') {
    throw "The server never trusts the claimed index, applies the Overload and relays it to everyone but the sender."
}
if ($mage -notmatch 'public static void SendOverload\(Mod mod, int who, int duration, int ignoreClient\)') { throw "SendOverload is static so the server can relay." }
$overload = [regex]::Match($mage, 'private void Overload\(\)([\s\S]+?)\n        \}').Groups[1].Value
if ($overload -notmatch 'OverloadState\(duration\);\s*OverloadCeremony\(\);' -or $overload -notmatch 'if \(Main\.netMode == NetmodeID\.MultiplayerClient\)\s*\{\s*SendOverload\(Mod, Player\.whoAmI, duration, ignoreClient: -1\);') {
    throw "Overload is state + the shared ceremony + the owner's packet."
}
$receive = [regex]::Match($mage, 'public void ReceiveOverload\(int duration\)([\s\S]+?)\n        \}').Groups[1].Value
if ($receive -notmatch 'if \(Player\.whoAmI == Main\.myPlayer \|\| duration <= 0\)\s*\{\s*return;' -or $receive -notmatch 'OverloadState\(duration\);\s*OverloadCeremony\(\);') { throw "A received Overload never touches your own copy; it opens state + ceremony." }
if ($receive -match 'SetCooldown|Overflow \*=') { throw "A remote copy never decides: no cooldown, no well spent." }
if ($postUpdate -notmatch 'if \(Player\.whoAmI != Main\.myPlayer\)\s*\{\s*RemoteTick\(\);\s*return;') { throw "A remote copy's PostUpdate only ticks the look." }
$remote = [regex]::Match($mage, 'private void RemoteTick\(\)([\s\S]+?)\n        \}').Groups[1].Value
if ($remote -match 'EndOverload\(|Overflow =') { throw "RemoteTick never ends the loop on its own or touches the well." }
if ($mage -notmatch 'private const int RemoteGraceTicks = 120;' -or $remote -notmatch 'if \(OverloadTicksLeft > 1\)\s*\{\s*OverloadTicksLeft--;\s*return;') { throw "A remote copy holds at the last tick for a two-second grace." }

# --- 8. The readout: a well that fills, no key printed; the generic bar leaves the Infinity Mage alone ---------------
if ($ui -notmatch 'private const int DropWidth = 17;' -or $ui -notmatch 'private const int DropHeight = 25;' -or $ui -notmatch 'private static void DrawDrop\(SpriteBatch spriteBatch, int dropX, int dropY, float fraction, Color color\)') { throw "The readout is a DROP of mana that fills, drawn from art pixels (the owner: not a circle)." }
if ($ui -match 'DrawOrb|OrbSize') { throw "The orb is gone: the gauge is a drop." }
# The drop's silhouette: a round belly resting on the bottom, and the cone from the tip tangent to it.
$half = [regex]::Match($ui, 'private static int HalfWidth\(int row\)([\s\S]+?)\n        \}').Groups[1].Value
if ($half -notmatch 'float centre = DropHeight - radius;' -or $half -notmatch 'float tangentY = leg \* leg / centre;' -or $half -notmatch '\? y \* radius / leg') { throw "HalfWidth draws a drop: the tip's cone, tangent to the round belly." }
if ($ui -notmatch 'EterniaUI\.ShouldDrawWorldOverlay\(player\)') { throw "The readout steps aside for the mod's panels (the world-overlay gate)." }
if ($ui -notmatch '"OVERLOAD READY"' -or $ui -notmatch '"BRIMMING"' -or $ui -notmatch 'FREE CASTS') { throw "The readout tags the brim, the ready Overload, and what the Overload gives." }
$uiBody = ($ui -split "`n" | Where-Object { $_ -notmatch '^\s*//' }) -join "`n"
if ($uiBody -match '"[A-Z0-9]{1,2}:\s') { throw "InfinityOverflowUI hardcodes a keybind in UI text." }
if ($ui -notmatch 'public static void FireOverload\(int tier, Vector2 at\)' -or $ui -notmatch 'PunchCameraModifier') { throw "The opening is a screen ceremony (wash, camera crack, the word) that scales with the tier." }
$generic = Read-File (Join-Path $repoRoot "Content\UI\SubclassResourceUI.cs")
if ($generic -match 'IsActiveInfinityMage') { throw "SubclassResourceUI must not draw the Infinity Mage's bar over the well." }

# --- 9. The sheet mirrors the loop; the keystone is the mechanic's --------------------------------------------------------
foreach ($mirror in @('parts\.Add\("Overflow \(the well\)", infinity\.WellWeightBonus\(\) \* 100f\);', 'if \(isInfinity && infinity\.Overloaded && infinity\.WieldingArsenal\)','parts\.Add\("Overload \(open\)", infinity\.OverloadDamageBonus\(\) \* 100f\);', 'private static int SubclassMana\(string sub\) => sub switch \{ "Infinity Mage" => 20,', 'private static float SubclassManaCost\(string sub\) => sub == "Infinity Mage" \? -0\.15f : 0f;', 'private static int MilestoneMana\(string sub, int m\) => sub == "Infinity Mage" \? m \* 8 : 0;', 'private static float MilestoneManaCost\(string sub, int m\) => sub == "Infinity Mage" \? m \* -0\.02f : 0f;')) {
    if ($sheet -notmatch $mirror) { throw "The character sheet must mirror the Infinity Mage's loop: $mirror" }
}
$effects = Read-File (Join-Path $repoRoot "Content\Players\SubclassEffectsPlayer.cs")
if ($effects -notmatch 'IsActiveSubclass\(SoulId\.Mage, "Infinity Mage"\)[\s\S]{0,80}manaCost -= 0\.15f;[\s\S]{0,40}statManaMax2 \+= 20;') { throw "SubclassEffectsPlayer changed the Infinity Mage's flat bonuses; update the sheet's mirror." }
$milestones = Read-File (Join-Path $repoRoot "Content\Players\MilestonePlayer.cs")
if ($milestones -notmatch 'case "Infinity Mage":\s*Player\.statManaMax2 \+= m \* 8;\s*Player\.manaCost -= m \* 0\.02f;') { throw "MilestonePlayer changed the Infinity Mage's milestones; update the sheet's mirror." }
if ($keys -match 'case "Infinity":\s*Player\.manaCost -= 0\.30f;') { throw "The Infinity keystone is Perpetuum, handled by InfinityMagePlayer -- not a flat -30% cost / -14% damage." }
if ($keys -notmatch '\{ "Elemental", "Curse", "Infinity", "Shadow", "Arcane" \}') { throw "KeystonePlayer applies the Shadow keystone for the MAGE (the Necromancer's route since 2026-09-19)." }

# --- 10. The branch is written to the keystone, and every node it added turns the loop -----------------
$registry = Read-File (Join-Path $repoRoot "Content\Passives\PassiveRegistry.cs")
$stats    = Read-File (Join-Path $repoRoot "Content\Players\EterniaStatsPlayer.cs")

# The Infinity branch is authored to BranchTarget - 1 (the keystone is the padding's), like the
# three finished Warrior branches. It used to be 8 nodes and 11 generated path nodes: nothing in
# the back half touched the well the subclass is built on.
$infinityNodes = [regex]::Matches($registry, 'new PassiveNode\(\s*"([^"]+)",\s*"([^"]*)",\s*(\d+),\s*"Infinity"')
if ($infinityNodes.Count -ne 19) { throw "The Infinity branch carries $($infinityNodes.Count) authored nodes; it is written to the keystone (19 + PERPETUUM)." }

# The order and the cost ladder: it only ever climbs, and it ends one under the keystone's 8.
$expected = @(
    @{ Name = "Infinite Pages"; Cost = 1 }, @{ Name = "Endless Wisdom"; Cost = 1 },
    @{ Name = "Limit Break"; Cost = 2 },    @{ Name = "Boundless Mana"; Cost = 2 },
    @{ Name = "Eternal Flow"; Cost = 3 },   @{ Name = "Mana Font"; Cost = 3 },
    @{ Name = "Overflow"; Cost = 3 },       @{ Name = "Infinite Well"; Cost = 4 },
    @{ Name = "Spellweaver"; Cost = 4 },    @{ Name = "Deep Reservoir"; Cost = 4 },
    @{ Name = "Font of Power"; Cost = 5 },  @{ Name = "Surging Well"; Cost = 5 },
    @{ Name = "Arcane Momentum"; Cost = 5 },@{ Name = "Long Burn"; Cost = 6 },
    @{ Name = "Overcharge"; Cost = 6 },     @{ Name = "Twin Cast"; Cost = 6 },
    @{ Name = "Wellspring"; Cost = 7 },     @{ Name = "Residual Charge"; Cost = 7 },
    @{ Name = "Second Wind"; Cost = 7 })
for ($i = 0; $i -lt $expected.Count; $i++) {
    $node = $infinityNodes[$i]
    if ($node.Groups[1].Value -ne $expected[$i].Name) { throw "Infinity node $i is '$($node.Groups[1].Value)'; expected '$($expected[$i].Name)' (the branch is a chain: the order is the path)." }
    if ([int]$node.Groups[3].Value -ne $expected[$i].Cost) { throw "'$($expected[$i].Name)' costs $($node.Groups[3].Value); expected $($expected[$i].Cost) -- the ladder only climbs." }
}

# Every node the pass added gives a plain Mage bonus (EterniaStatsPlayer) AND a turn of the loop
# the mechanic reads by name. A node that promises one and does neither is a lie on a card.
foreach ($node in @("Spellweaver", "Deep Reservoir", "Font of Power", "Surging Well", "Arcane Momentum",
                    "Long Burn", "Overcharge", "Twin Cast", "Wellspring", "Residual Charge", "Second Wind")) {
    if ($stats -notmatch "HasActivePassive\(soulPlayer\.ActiveSoul, `"$node`"\)") { throw "'$node' has no plain Mage effect in EterniaStatsPlayer." }
}
foreach ($node in @("Spellweaver", "Deep Reservoir", "Surging Well", "Arcane Momentum",
                    "Long Burn", "Overcharge", "Twin Cast", "Wellspring", "Residual Charge", "Second Wind")) {
    if ($mage -notmatch "HasInfinityPassive\(`"$node`"\)") { throw "'$node' promises the Infinity Mage something its card describes, but the mechanic never reads it." }
}
# And what a card promises is what the mechanic does.
foreach ($pair in @(
    @{ Node = "Spellweaver";      Card = "the well fills 15% faster";                          Code = 'HasInfinityPassive\("Spellweaver"\)\) gain \*= 1\.15f;' },
    @{ Node = "Wellspring";       Card = "the well fills 15% faster";                          Code = 'HasInfinityPassive\("Wellspring"\)\) gain \*= 1\.15f;' },
    @{ Node = "Deep Reservoir";   Card = "the well settles 20% slower";                        Code = 'decay \*= 0\.8f;' },
    @{ Node = "Overcharge";       Card = "the Overload hits 10% harder";                       Code = 'HasInfinityPassive\("Overcharge"\) \? 0\.10f : 0f' },
    @{ Node = "Residual Charge";  Card = "a quarter more of the well survives the Overload";   Code = 'HasInfinityPassive\("Residual Charge"\) \? 0\.25f : 0f' },
    @{ Node = "Long Burn";        Card = "the Arcane Overload runs 25% longer";                Code = 'duration \+= InfinityOverflow\.OverloadTicks / 4;' },
    @{ Node = "Twin Cast";        Card = "the Overload's echo (its drops' bolts) carries 15% more"; Code ='HasInfinityPassive\("Twin Cast"\) \? 0\.15f : 0f' })) {
    if ($registry -notmatch [regex]::Escape($pair.Card)) { throw "'$($pair.Node)' no longer promises '$($pair.Card)' on its card." }
    if ($mage -notmatch $pair.Code) { throw "'$($pair.Node)' promises '$($pair.Card)' but the mechanic does not do it." }
}

# --- 11. The old keystone retires, and a save's orphaned path nodes are refunded -----------------------
if ($registry -notmatch '"Infinity" => "Perpetuum",') { throw "The Infinity keystone is PERPETUUM." }
if ($registry -match '"Infinity" => "Endless Well",') { throw "Endless Well is retired, not still the keystone's name." }
if ($registry -notmatch '\["Endless Well"\] = 5,') { throw "Endless Well must be in RetiredPassives at its old cost, or a save keeps it and its points." }
if ($registry -notmatch 'KEYSTONE - PERPETUUM: every spell of your arsenal cast during the Arcane Overload prolongs it') { throw "The keystone's card must describe PERPETUUM." }
# Writing a branch to the end deletes its generated padding; a save that spent points on one gets them back.
if ($registry -notmatch 'private static bool IsOrphanedPathNode\(string name\)' -or $registry -notmatch 'if \(IsOrphanedPathNode\(unlocked\[i\]\)\)\s*\{\s*refund \+= 1;') {
    throw "DropRetired must refund a generated path node the registry no longer holds (Bleed/Combo/Defense/Infinity were written to the end)."
}
if ($registry -notmatch 'KnownPassiveNames\.Contains\(name\)' -or $registry -notmatch 'IndexPassives\(\);') {
    throw "'No longer exists' is decided against the padded lists, indexed once after PadBranchesTo."
}

Write-Host "Infinity Overflow source smoke test passed."

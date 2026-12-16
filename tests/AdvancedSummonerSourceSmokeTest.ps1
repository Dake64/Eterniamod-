$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-File($rel) {
    $p = Join-Path $repoRoot $rel
    if (-not (Test-Path $p)) { throw "Missing expected file: $rel" }
    return Get-Content -Raw $p
}

# --- THE ASCENSION (D-052, 2026-12-06; docs/advanced-summoner-ascension.md) ---------------------
# The owner: the Advanced Summoner is "la version mejorada de la clase invocador", more slots and a
# skill "que mejore sus invocaciones". The numbers live in AscensionRules (AscensionRulesSmokeTest);
# here, that the player, the echo, the glow, the packet and the texts are wired to them.

$player = Read-File "Content\Players\AdvancedSummonerPlayer.cs"

foreach ($member in @("public float Command", "const float MaxCommand", "public int AscensionTicks", "IsActiveAdvancedSummoner",
                      "public float AccCommandRateMult", "public float AccEchoShare", "public int AccAscensionBonusTicks",
                      "public float AccMarkedBonus", "public int AccAscensionArmorPen",
                      "public int AccRestCutTicks", "public float AccAscensionDamage")) {
    if ($player -notmatch [regex]::Escape($member)) {
        throw "AdvancedSummonerPlayer should expose '$member'."
    }
}

# The armour hooks (step 3 of D-052): reset every frame, and read where their set bonus says --
# the Herald's adds to the marked foe's fill (on top of Herald's Mark), the Ascendant's armour
# penetration only while ascended.
foreach ($pin in @('AccMarkedBonus = 0f;', 'AccAscensionArmorPen = 0;',
                   '\+ \(on \? AccMarkedBonus : 0f\)',
                   'GetArmorPenetration\(DamageClass\.Summon\) \+= AccAscensionArmorPen')) {
    if ($player -notmatch $pin) { throw "AdvancedSummonerPlayer's armour hooks are not wired (missing: $pin)." }
}
# The accessory hooks (step 4): the Warlord's Banner shortens the rest, the Covenant of the Host
# adds to the Ascension's damage -- both reset every frame.
foreach ($pin in @('AccRestCutTicks = 0;', 'AccAscensionDamage = 0f;',
                   'AscensionRules\.AscensionBonusFor\(MechanicTier\.Current\(\), exaltation\) \+ AccAscensionDamage;')) {
    if ($player -notmatch $pin) { throw "AdvancedSummonerPlayer's accessory hooks are not wired (missing: $pin)." }
}
$ascendedBlock = [regex]::Match($player, 'if \(Ascended\)\s*\{\s*(//[^\n]*\n\s*)?Player\.GetDamage\(DamageClass\.Summon\) \*= 1f \+ AscensionRules\.AscensionBonusFor\(MechanicTier\.Current\(\), exaltation\)[^;]*;[^}]*\}').Value
if ($ascendedBlock -notmatch 'AccAscensionArmorPen') { throw "The Ascendant's armour penetration must apply only while ascended." }

# Gone: the Overclock and the LEGION bonus (damage for a full roster, D-019 -- the slots pay it).
foreach ($gone in @('OverclockTimer', 'slotsMinions\s*/\s*cap', 'Player\.maxMinions \+= 2', 'Living Swarm', 'HasFusion\("(Perfect|Ultimate|Transcendent) Fusion"\)', 'HasFusion\("Overdrive"\)')) {
    if ($player -match $gone) { throw "AdvancedSummonerPlayer still carries the old Overclock/Legion or its nodes ('$gone'): the Ascension and its branch replaced them." }
}
# Its only slots of its own: the branch's four Host nodes (FusionBranchSourceSmokeTest).
if (([regex]::Matches($player, 'Player\.maxMinions \+=')).Count -ne 1 -or $player -notmatch 'Player\.maxMinions \+= branchSlots;') {
    throw "AdvancedSummonerPlayer adds slots only through the branch's Host nodes (branchSlots)."
}

# Command fills from the army's HITS -- in proportion to the slots filled, x2 on the marked foe --
# never from a whip's hit (the whip marks), and not while the key rests.
foreach ($pin in @('AscensionRules\.FillPerTick\(Player\.slotsMinions, Player\.maxMinions, true, OnMarked, rate, markedMult\)',
                   'fightingTicks = AscensionRules\.FightingTicks;',
                   'target\.whoAmI == Player\.MinionAttackTargetNPC',
                   'ProjectileID\.Sets\.IsAWhip\[proj\.type\]',
                   'if \(!Player\.GetModPlayer<SkillPlayer>\(\)\.CanUseSkill\(\)\)',
                   'Command -= AscensionRules\.CalmDrainPerTick;')) {
    if ($player -notmatch $pin) { throw "AdvancedSummonerPlayer's Command must fill as D-052 says (missing: $pin)." }
}

# The key: a full bar opens the Ascension for the tier's length, then the key rests.
foreach ($pin in @('AscensionRules\.Ready\(Command\)',
                   'AscensionRules\.DurationFor\(MechanicTier\.Current\(\)\)',
                   'skill\.SetCooldown\(ticks \+ AscensionRules\.RestFor\(MechanicTier\.Current\(\), shortVigil, AccRestCutTicks\)\);',
                   # A MULTIPLIER (step 6): an additive +20% thinned to +17% beside the late gear.
                   'Player\.GetDamage\(DamageClass\.Summon\) \*= 1f \+ AscensionRules\.AscensionBonusFor\(MechanicTier\.Current\(\), exaltation\) \+ AccAscensionDamage;',
                   'AscensionRules\.EchoDamage\(hit\.SourceDamage, tier, extra\)',
                   'AscensionRules\.EchoesFor\(tier, others, choir\)',
                   'AscensionRules\.NovaAtEnd\(tier, firstLight\)',
                   'SendAscension\(Mod, Player\.whoAmI, ticks, ignoreClient: -1\)')) {
    if ($player -notmatch $pin) { throw "AdvancedSummonerPlayer's Ascension must follow AscensionRules (missing: $pin)." }
}

# The echo strikes by itself from the owner's client and never echoes again.
$echo = Read-File "Content\Projectiles\Summoner\AscensionEcho.cs"
foreach ($pin in @('Projectile\.friendly = false;', 'Projectile\.owner == Main\.myPlayer', 'SimpleStrikeNPC\(Projectile\.damage', 'ProjectileFx\.Draw')) {
    if ($echo -notmatch $pin) { throw "AscensionEcho must strike by itself, once, from the owner's client (missing: $pin)." }
}
if (-not (Test-Path (Join-Path $repoRoot "Content\Projectiles\Summoner\AscensionEcho.png"))) { throw "AscensionEcho needs its sprite (tools\gen_bolts.ps1)." }
$bolts = Read-File "tools\gen_bolts.ps1"
if ($bolts -notmatch "n='AscensionEcho'") { throw "AscensionEcho's sprite must come from tools\gen_bolts.ps1." }

# Every summon glows (vanilla's too); the mod's own also grow.
$glow = Read-File "Content\Globals\AscensionGlobalProjectile.cs"
foreach ($pin in @('lateInstantiation && entity\.minion', 'GetModPlayer<AdvancedSummonerPlayer>\(\)\.Ascended', 'AscensionRules\.GrownScale', 'ParticleSystem\.GlowTexture')) {
    if ($glow -notmatch $pin) { throw "AscensionGlobalProjectile must make every ascended summon glow (missing: $pin)." }
}

# The Ascension travels to every client.
$mod = Read-File "ETERNIA.cs"
if ($mod -notmatch 'case EterniaMessageType\.Ascension:' -or $mod -notmatch 'ReceiveAscension\(ticks\)') {
    throw "ETERNIA.HandlePacket must relay the Ascension so the summons glow on every screen."
}

# One slot of its own at promotion (the branch adds four in step 2); the tiers are the rules'.
$effects = Read-File "Content\Players\SubclassEffectsPlayer.cs"
if ($effects -notmatch 'Player\.maxMinions \+= AscensionRules\.PromotionSlots;') { throw "The Advanced Summoner's own extra slot must be AscensionRules.PromotionSlots." }
$tiers = Read-File "Content\Players\MechanicTierPlayer.cs"
if ($tiers -match 'AdvancedSummonerPlayer') { throw "MechanicTierPlayer no longer feeds the Advanced Summoner: its tiers are AscensionRules'." }

# The texts say it.
$ceremony = Read-File "Content\Systems\AwakeningCeremony.cs"
foreach ($pin in @('"Advanced Summoner" => \("THE ASCENSION"', 'THE ECHO SPLITS', 'THE LAST LIGHT')) {
    if ($ceremony -notmatch $pin) { throw "The Awakening must announce the Ascension and its tiers (missing: $pin)." }
}
$hud = Read-File "Content\UI\AdvancedSummonerUI.cs"
foreach ($pin in @('ASCENSION', 'REST', 'COMMAND - READY', 'ARMY')) {
    if ($hud -notmatch $pin) { throw "The Advanced Summoner's bar must show '$pin'." }
}

# --- Legion minions: half-slot swarm -----------------------------------------

$minionBase = Read-File "Content\Projectiles\Summoner\LegionMinion.cs"

if ($minionBase -notmatch "abstract class LegionMinion\s*:\s*ModProjectile") {
    throw "LegionMinion should be the base legion minion."
}

if ($minionBase -notmatch "minionSlots\s*=\s*0\.5f") {
    throw "Legion minions should cost half a minion slot."
}

if ($minionBase -notmatch "LegionCount" -or $minionBase -notmatch "SwarmBonusPer") {
    throw "Legion minions should get stronger the more of them are alive (swarm synergy)."
}

$legionPlayer = Read-File "Content\Players\LegionMinionPlayer.cs"
if ($legionPlayer -notmatch "ReportLegionMinion") {
    throw "LegionMinionPlayer should tally the live legion each frame."
}

$buff = Read-File "Content\Buffs\LegionMinionBuff.cs"
if ($buff -notmatch "class LegionMinionBuff\s*:\s*ModBuff") {
    throw "LegionMinionBuff should keep a mixed legion summoned."
}

# --- OBTENTION: the legion is FUSED from summons you already own --------------
# (Beast Tamer TAMES; Tech Summoner ASSEMBLES parts; Advanced Summoner FUSES summons.)

$staves = @{
    "WispLantern" = "WispMinion"; "SpiritBanner" = "SpiritSoldierMinion";
    "ConstructCore" = "ArcaneConstructMinion"; "FusionMatrix" = "FusionGolemMinion";
    "SentinelBeacon" = "ArcSentinelMinion"; "PhantomReliquary" = "PhantomLancerMinion";
    "SingularityCore" = "SingularityWraithMinion"
}

foreach ($staff in $staves.Keys) {
    $minion = $staves[$staff]

    $msrc = Read-File "Content\Projectiles\Summoner\$minion.cs"
    if ($msrc -notmatch "class $minion\s*:\s*LegionMinion") {
        throw "$minion should extend LegionMinion."
    }

    $ssrc = Read-File "Content\Items\Weapons\Summoner\$staff.cs"
    if ($ssrc -notmatch "class $staff\s*:\s*LegionStaff" -or $ssrc -notmatch $minion) {
        throw "$staff should be a LegionStaff summoning a $minion."
    }
}

# The Wisp Lantern is the SEED: the only one crafted from raw materials.
$wisp = Read-File "Content\Items\Weapons\Summoner\WispLantern.cs"
if ($wisp -match "AddIngredient<(SpiritBanner|ConstructCore|FusionMatrix|SentinelBeacon|PhantomReliquary|SingularityCore)>") {
    throw "WispLantern is the seed -- it must NOT be fused from other staves."
}
if ($wisp -notmatch "AddRecipes") {
    throw "WispLantern should be craftable from raw materials (the legion's seed)."
}

# Every stronger legionnaire is FUSED from staves you already own (which are consumed).
$fusions = @{
    "SpiritBanner"   = @("WispLantern")
    "ConstructCore"  = @("SpiritBanner", "WispLantern")
    "FusionMatrix"   = @("ConstructCore", "SpiritBanner")
    "SentinelBeacon" = @("FusionMatrix", "ConstructCore")
    "PhantomReliquary" = @("SentinelBeacon", "FusionMatrix")
    "SingularityCore" = @("PhantomReliquary", "SentinelBeacon")
}

foreach ($staff in $fusions.Keys) {
    $src = Read-File "Content\Items\Weapons\Summoner\$staff.cs"

    foreach ($input in $fusions[$staff]) {
        if ($src -notmatch "AddIngredient<$input>") {
            throw "$staff should be FUSED from a $input (the Advanced Summoner fuses its own summons)."
        }
    }
}

# --- The LUNGE and the seven signatures (D-052, step 5) -------------------------
# Every legionnaire circles its foe and strikes in a lunge on its own clock; it does no contact
# damage between lunges (that made them 2.4-2.7x vanilla per slot). Each one has ONE signature
# that sets it apart -- not a bigger number on one foe (SummonDpsSourceSmokeTest weighs that).

if ($minionBase -notmatch "abstract int AttackInterval" -or
    $minionBase -notmatch "CanDamage\(\)\s*=>\s*lungeLeft\s*>\s*0\s*\?\s*null\s*:\s*false" -or
    $minionBase -notmatch "localNPCHitCooldown\s*=\s*AttackInterval") {
    throw "LegionMinion should strike only in a lunge, once per AttackInterval per foe."
}

$signatures = [ordered]@{
    "WispMinion"              = @("BuffID\.OnFire", "SPARK: sets foes on fire")
    "SpiritSoldierMinion"     = @("VanguardMult", "VANGUARD: first strike on a new foe hits twice as hard")
    "ArcaneConstructMinion"   = @("ElementalStatusGlobalNPC\.Chill\(", "BALLAST: a real slow (the mod's chill)")
    "FusionGolemMinion"       = @("DefenseEffectiveness\s*\*=\s*DefenseKept", "ARMORBREAKER: ignores part of the defense")
    "ArcSentinelMinion"       = @("BuffType<Electrified>", "DISCHARGE: the mod's Electrified (-8 defense)")
    "PhantomLancerMinion"     = @("HoverDistance\s*=>", "LANCE: a long charge from farther out")
    "SingularityWraithMinion" = @("BuffID\.ShadowFlame", "VOID: Shadowflame on top of halving defense")
}

foreach ($minion in $signatures.Keys) {
    $src = Read-File "Content\Projectiles\Summoner\$minion.cs"
    if ($src -notmatch $signatures[$minion][0]) {
        throw "$minion lost its signature -- $($signatures[$minion][1])."
    }
}

$lancer = Read-File "Content\Projectiles\Summoner\PhantomLancerMinion.cs"
if ($lancer -notmatch "LungeTicks\s*=>\s*(\d+)" -or [int]$Matches[1] -le 12) {
    throw "PhantomLancerMinion's charge should last longer than a normal lunge (12 ticks)."
}

# P5: the Fusion Whip tells you when the Command bar is full.
$summoner = Read-File "Content\Players\AdvancedSummonerPlayer.cs"
if ($summoner -notmatch "CallAscend" -or $summoner -notmatch '"ASCEND"' -or $summoner -notmatch "FusionWhip") {
    throw "AdvancedSummonerPlayer should call ""ASCEND"" once when the bar fills with the Fusion Whip in hand."
}

# --- Hardmode Fusion whips ---------------------------------------------------

# Since 2026-12-13 (D-065) the Fusion Lash swings a whip of its own, not the Fusion Whip's.
$whips = @{ "FusionLash" = "FusionLashProjectile"; "LegionLash" = "LegionWhipProjectile" }

foreach ($whip in $whips.Keys) {
    $item = Read-File "Content\Items\Weapons\Summoner\$whip.cs"
    if ($item -notmatch "class $whip\s*:\s*SummonerWhip" -or $item -notmatch $whips[$whip]) {
        throw "$whip should be a SummonerWhip shooting $($whips[$whip])."
    }

    $proj = Read-File "Content\Projectiles\Summoner\$($whips[$whip]).cs"
    if ($proj -notmatch "RequiredSubclass" -or $proj -notmatch "Advanced Summoner") {
        throw "$($whips[$whip]) should be Advanced Summoner gear."
    }
}

Write-Host "Advanced Summoner source smoke test passed."

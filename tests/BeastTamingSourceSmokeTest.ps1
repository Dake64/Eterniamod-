$ErrorActionPreference = "Stop"

# Taming (D-053, docs/beast-tamer-taming.md, step 1, 2026-12-07). The Beast Tamer gets every summon
# by TAMING: weaken a creature, lash it with a whip -> SUBDUED (it falls, stops
# fighting, a taming bar appears); click it with its food -> the bar fills; full bar -> it joins
# your Stable and the Tamer's Whistle calls it, drawn with the game's own sprite. No luck.
# Until 2026-12-07 a whip strike had a 30-90% chance to tame one of six beasts drawn by the mod.

$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-File($rel) {
    $p = Join-Path $repoRoot $rel
    if (-not (Test-Path $p)) { throw "Missing expected file: $rel" }
    return Get-Content -Raw $p
}

# --- The species: fifteen from before the Wall, any Summoner ---------------------------------

$registry = Read-File "Content\Taming\TameSpeciesRegistry.cs"

foreach ($id in "Slime", "DemonEye", "CaveBat", "WallCreeper", "AntlionCharger", "Vulture", "SnowFlinx",
                "IceBat", "Hornet", "JungleBat", "Shark", "Crab", "EaterOfSouls", "Crimera", "Hellbat") {
    if ($registry -notmatch "Id = `"$id`"") {
        throw "TameSpeciesRegistry should list the '$id' (D-053 section 3)."
    }
}

# Before the Wall, any Summoner (rule 4); in hardmode (step 5), only the Beast Tamer: the count of
# TamerOnly entries is exactly the eight hardmode creatures.
if (([regex]::Matches($registry, "TamerOnly = true")).Count -ne 8) {
    throw "The eight hardmode creatures (and only they) are the Beast Tamer's alone (D-053 rule 4): TamerOnly."
}

if ($registry -notmatch "IndexOfType\(" -or $registry -notmatch "only ever append") {
    throw "The registry maps an NPC type to its species, and its order must only grow (the index rides ai[0])."
}

$species = Read-File "Content\Taming\TameSpecies.cs"
if ($species -notmatch "TamerOnly" -or $species -notmatch "Slots" -or $species -notmatch "LookFor\(NPC npc\)") {
    throw "TameSpecies should carry who may tame it, its slots and the look of the very NPC tamed."
}

# --- Food: four diets, a perfect meal --------------------------------------------------------

$food = Read-File "Content\Taming\TameFood.cs"
foreach ($diet in "Meat", "Plants", "Insects", "Fish") {
    if ($food -notmatch "case TameDiet\.$diet") { throw "TameFood should feed the $diet diet." }
}
if ($food -notmatch "GoldBunny" -or $food -notmatch "GoldWorm" -or $food -notmatch "GoldenCarp" -or $food -notmatch "perfect") {
    throw "A gold critter (or a Golden Carp) should be a perfect meal."
}
if ($food -notmatch "public static bool Carries\(Player player, TameDiet diet\)") {
    throw "TameFood should tell whether the player carries a creature's food (the intent to tame)."
}

# --- The rules, in one place (D-040) ------------------------------------------------------------

$rules = Read-File "Content\Taming\TamingRules.cs"
if ($rules -notmatch "SubdueLife = 0\.20f") { throw "A creature is subdued at 20% life or less (D-053 rule 3)." }
if ($rules -notmatch "SubdueTicks" -or $rules -notmatch "HitBarLoss" -or $rules -notmatch "HitCleanLoss") {
    throw "TamingRules should hold the time it stays down and what a hit costs."
}
if ($rules -notmatch "RarityQuality\(" -or $rules -notmatch "public static int Quality\(int clean, bool perfectMeal") {
    throw "Quality comes from a clean tame, the meal and the mod's rarity (D-053 rule 5)."
}

# --- The creature's side: subdued, fed, hit, tamed (server-written) -------------------------------

$npc = Read-File "Content\Globals\TamingGlobalNPC.cs"

if ($npc -notmatch "ProjectileID\.Sets\.IsAWhip") { throw "A whip strike subdues." }
$who = Read-File "Content\Players\BeastTamingPlayer.cs"
if ($who -notmatch 'IsSummoner\(\)\s*\{[^}]*HasClassSoulNow && soul\.EffectiveSoul == SoulId\.Summoner' -or $npc -notmatch 'if \(!player\.GetModPlayer<BeastTamingPlayer>\(\)\.IsSummoner\(\)\)' -or $npc -notmatch "species\.TamerOnly" -or $npc -notmatch "IsActiveBeastTamer") {
    throw "Any Summoner subdues; a TamerOnly creature needs the Beast Tamer."
}
# EVERY creature falls at the line, its food in the bag or not (D-089, 2026-12-26). The owner: "cuando quiero tamear un ojo
# [...] se sigue moviendo y no sale la barra [...] cuando llegue a esa barra todo mounstro ya no se mueva y caiga al piso".
# Until then, without its food nothing happened but a floating "bring meat". What the food decides now is whether it can die.
$strike = [regex]::Match($npc, "(?s)public override void OnHitByProjectile\(.*?\n        \}").Value
if ($strike -match "bring \{" -or $strike -notmatch "(?s)if \(!weak\)\s*\{.*?return;\s*\}\s*if \(taming\.StableFull\)") {
    throw "At the line it is subdued whether its food is carried or not (D-089): only being too strong, or a full Stable, stops it."
}
if ($npc -notmatch "(?s)private bool Kept\(NPC npc\).*?TamingRules\.MercyTicks.*?TameFood\.Carries" -or ([regex]::Matches($npc, "Kept\(npc\)")).Count -lt 2) {
    throw "Down, it cannot die in the first moment, while it is fed, or with its food in the tamer's bag (Kept); a farmer without it can still kill it."
}
if ($npc -notmatch "npc\.velocity = new Vector2\(0f, 1f\);" -or $npc -notmatch "(?s)public override void FindFrame\(NPC npc, int frameHeight\).*?npc\.frame\.Y = fallenFrame;") {
    throw "It stops where it is, drops, and lies still: its animation too."
}
if ($npc -notmatch "projectile\.ModProjectile is WhipSpell or HeldWhip") { throw "What a whip sends subdues too." }

# YOUR SUMMONS DO NOT KILL WHAT YOU COULD TAME (D-093, 2026-12-27). The owner: "si mis invocaciones atacan a una bestia que puedo
# domar la matan y no me da la opcion de tamearla". Until then they spared it only with the whip in hand, the creature marked
# and its food in the bag. Measured in the engine: tools\engine-bench.ps1 "HornetStaff|Beast Tamer|0|0|tamepack".
$spares = [regex]::Match($npc, "(?s)private bool Spares\(NPC npc, Player player, TameSpecies species\).*?\n        \}").Value
if ($spares -notmatch "StableFull" -or $spares -notmatch "TameFood\.Carries" -or $spares -notmatch "LetGo \|\| stable\.Has\(species\)" -or $spares -notmatch "down\.Tamer == player\.whoAmI") {
    throw "They spare it with its food in the bag; without it only a kind you do not have, one at a time and once: a Summoner must still be able to farm."
}
if ($npc -notmatch "IsSummonHit\(projectile\) && Spares\(npc, player, species\)" -or $npc -match "player\.HeldItem") {
    throw "A summon's strike subdues what it spares, whatever its owner holds and marked or not."
}
if ($npc -notmatch "Subdued && AdvancedSummonerPlayer\.IsSummonHit\(projectile\) \? false : null") { throw "Down, no summon touches it." }
if ($npc -notmatch "(?s)public override bool CheckDead.*?!bledOut \|\| !Claimed.*?StartSubdue\(npc, claimer, claimPatient\)") {
    throw "Bleeding to death from what your summons opened, it falls too."
}
if ($npc -notmatch "(?s)void StartSubdue.*?BleedGlobalNPC>\(\)\.Close\(\).*?lifeRegenCount = 0.*?DelBuff") { throw "Down, it stops bleeding and burning." }
if ($npc -notmatch "WriteBit\(LetGo\)" -or $npc -notmatch "LetGo = bitReader\.ReadBit") { throw "The tamer's client has to know that it was let go." }
if ($npc -notmatch "has \? ""feed"" : ""bring""") { throw "Under the bar: feed what you have, or bring what you do not." }
if ($npc -notmatch "SetMaxDamage\(Math\.Max\(1, npc\.life - 1\)\)") {
    throw "With its food in the bag, the subduing strike (and any hit once it is down) must never kill it."
}
if ($npc -notmatch "public override bool CheckDead" -or $npc -notmatch "public override bool CanHitPlayer\(NPC npc, Player target, ref int cooldownSlot\) => !Subdued") {
    throw "A subdued creature is kept from dying (Kept) and does not hurt anyone."
}
if ($npc -notmatch "npc\.chaseable = false") { throw "No minion should go for a subdued creature (yours would cost the bar)." }
if ($npc -notmatch "(?s)public override void HitEffect.*?MultiplayerClient.*?HitBarLoss.*?HitCleanLoss") {
    throw "Every hit on a subdued creature costs bar and quality, decided by the server."
}
if ($npc -notmatch "SendExtraAI" -or $npc -notmatch "ReceiveExtraAI") { throw "The subdued state must ride SendExtraAI." }
if ($npc -notmatch "EterniaMessageType\.TameSubdue") { throw "A client asks the server to subdue (TameSubdue)." }
if ($npc -notmatch "npc\.active = false" -or $npc -notmatch "MessageID\.SyncNPC" -or $npc -notmatch "toClient: tamer") {
    throw "A full bar removes the creature without loot (server) and tells only its tamer (TameResult)."
}
if ($npc -notmatch "Timer <= 0 \|\| tamerGone") { throw "It wakes when the time runs out or its tamer is gone." }

$mod = Read-File "ETERNIA.cs"
foreach ($m in "TameSubdue", "TameFeed", "TameResult") {
    if ($mod -notmatch "case EterniaMessageType\.$m") { throw "ETERNIA.HandlePacket should handle $m." }
}
if ($mod -match "TameDespawn") { throw "TameDespawn (the old instant tame) is gone." }
if ($mod -notmatch "(?s)case EterniaMessageType\.TameSubdue:.*?NetmodeID\.Server.*?StartSubdue\(npc, whoAmI, \(branch & 2\) != 0\)") {
    throw "Only the server subdues, and the tamer is the sender, whatever it claims."
}

# --- The tamer's side: feeding, the Stable, the whistle ---------------------------------------

$player = Read-File "Content\Players\BeastTamingPlayer.cs"

if ($player -notmatch 'tag\["Stable"\]' -or $player -notmatch "LoadData") { throw "The Stable is saved with the player." }
if ($player -match 'tag\["TamedBeasts"\]\s*=') { throw "The old list of six beasts is not saved any more." }
if ($player -notmatch "oldBeastsReleased") { throw "An old save is told once that its beasts went back to the wild." }
if ($player -notmatch "ProcessTriggers" -or $player -notmatch "FindFeedTarget" -or $player -notmatch "EterniaMessageType\.TameFeed") {
    throw "Feeding: with the food in hand, click your subdued creature; online it asks the server (TameFeed)."
}
if ($player -notmatch "Player\.whoAmI != Main\.myPlayer \|\| species == null") { throw "Only the tamer's own client adds a creature to its Stable." }
if ($player -notmatch "ItemType<TamerWhistle>") { throw "The first tame hands over the Tamer's Whistle." }
if ($player -notmatch "Player\.maxMinions - used" -or $player -notmatch "originalDamage = damage") {
    throw "The whistle calls as many creatures as the free minion slots hold, at their quality's damage."
}

$foodItem = Read-File "Content\Globals\TamingFoodGlobalItem.cs"
if ($foodItem -notmatch "CanUseItem" -or $foodItem -notmatch "FindFeedTarget") {
    throw "A meal given to a subdued creature must not be eaten or released."
}

$whistle = Read-File "Content\Items\Weapons\Summoner\TamerWhistle.cs"
if ($whistle -notmatch "IsSummoner\(\)" -or $whistle -notmatch "CallPack" -or $whistle -notmatch "RecipeGroupID\.Wood") {
    throw "The Tamer's Whistle is a Summoner's call, and a spare is carved from wood."
}
if (-not (Test-Path (Join-Path $repoRoot "Content\Items\Weapons\Summoner\TamerWhistle.png"))) {
    throw "The Tamer's Whistle needs its icon (tools/gen_items.ps1)."
}

# --- What you tame is what you get --------------------------------------------------------------

$minion = Read-File "Content\Projectiles\Summoner\TamedCreatureMinion.cs"
if ($minion -notmatch "TextureAssets\.Npc\[npcType\]" -or $minion -notmatch "Main\.instance\.LoadNPC" -or $minion -notmatch "Main\.npcFrameCount") {
    throw "A tamed creature is drawn with the game's own sheet of the NPC tamed."
}
if ($minion -notmatch 'override string Texture => "Terraria/Images/NPC_"') {
    throw "The minion has no art of its own (no Re-Logic texture enters the repo)."
}
if ($minion -notmatch "Projectile\.minionSlots = species\.Slots") { throw "A creature's slots come from its size." }
foreach ($ai in "WalkerAI", "FlyerAI", "ShooterAI") {
    if ($minion -notmatch "private void $ai\(") { throw "TamedCreatureMinion should move by family ($ai)." }
}

# --- A weakened tameable creature sparkles ----------------------------------------------------

$sparkle = Read-File "Content\Globals\TameableGlobalNPC.cs"
if ($sparkle -notmatch "TameSpeciesRegistry" -or $sparkle -notmatch "BeastTamerPlayer>\(\)\.SubdueLife" -or $sparkle -notmatch "Dust\.NewDustDirect") {
    throw "A tameable creature at low life should sparkle so the Summoner notices it."
}

# --- Texts ---------------------------------------------------------------------------------------

$hjson = Read-File "en-US.hjson"
if ($hjson -notmatch "Tamer's Whistle" -or $hjson -notmatch "TamedCreatureMinion") {
    throw "The whistle and the tamed creature need their texts in en-US.hjson."
}
if ($hjson -match "Earned by taming") { throw "The old staves are keepsakes now: no tooltip may still promise a beast." }

# --- The old staves are not crafted -------------------------------------------------------------

foreach ($staff in "WolfFangTotem", "BoarhideTotem", "RaptorTalon", "UrsineTotem", "SabertoothFang", "Wyrmcaller") {
    $src = Read-File "Content\Items\Weapons\Summoner\$staff.cs"
    if ($src -match "AddRecipes") { throw "$staff is a keepsake of the old pack: it is never crafted." }
}

# --- Step 2: the Stable -----------------------------------------------------------------------------
# A page of the Eternia menu (P) with every creature: its name (typed), its quality, its level and
# experience, its damage, IN PACK / RESTING, the LEADER and RELEASE. The whistle calls the pack,
# the leader first. A creature levels up from the damage it deals, at any Summoner's side (D-100, 2026-12-27, the
# owner: "veo que matan pero no veo que suban de nivel ni ganen experiencia"; until then only at a Beast Tamer's).

$creature = Read-File "Content\Taming\TamedCreature.cs"
if ($creature -notmatch '\["InPack"\] = InPack' -or $creature -notmatch '!tag\.ContainsKey\("InPack"\) \|\| tag\.GetBool\("InPack"\)') {
    throw "TamedCreature must save InPack, and a creature saved before step 2 is in the pack."
}
if ($creature -notmatch 'Math\.Clamp\(creature\.Level, 1, entry\.MaxLevel\)') {
    throw "A loaded creature's level must stay within its species' ceiling."
}

$speciesSrc = Read-File "Content\Taming\TameSpecies.cs"
if ($speciesSrc -notmatch 'public int MaxLevel = 10;') {
    throw "The creatures from before the Wall stop at level 10 (D-053 rule 5: a ceiling for each stage)."
}

$rules = Read-File "Content\Taming\TamingRules.cs"
foreach ($req in 'ExperienceToNext\(int level\) => 100 \* level \* level', 'LevelDamageCap = 0\.15f',
                 'CreatureDamage\(TameSpecies species, int quality, int level\)', 'MaxNameLength = 16') {
    if ($rules -notmatch $req) { throw "TamingRules is missing '$req' (the Stable's numbers live there, D-040)." }
}

$tamingPlayer = Read-File "Content\Players\BeastTamingPlayer.cs"
if ($tamingPlayer -notmatch 'tag\["StableLeader"\] = LeaderId') { throw "The leader must be saved with the Stable." }
if ($tamingPlayer -notmatch '(?s)if \(leader != null && leader\.InPack\).*?TryCall\(source, leader' -or
    $tamingPlayer -notmatch 'if \(!creature\.InPack \|\| creature == leader\)') {
    throw "The whistle must call the leader first, then the rest of the pack -- never a resting creature."
}
$gain = [regex]::Match($tamingPlayer, '(?s)public void GainExperience\(.*?\n        \}').Value
if ($gain -notmatch 'Player\.whoAmI != Main\.myPlayer' -or $gain -notmatch '\|\| !IsSummoner\(\)\)' -or $gain -match 'IsActiveBeastTamer' -or
    $gain -notmatch 'species\.MaxLevel' -or $gain -notmatch 'minion\.originalDamage = creature\.Damage') {
    throw "GainExperience: its owner's client only, at any Summoner's side (D-100), up to the ceiling, and the minion hits harder at once."
}
if ($tamingPlayer -notmatch 'public void Release\(TamedCreature creature\)' -or $tamingPlayer -notmatch 'SendHome\(creature\.Id\)') {
    throw "Releasing a creature sends its minion home."
}

$minionSrc = Read-File "Content\Projectiles\Summoner\TamedCreatureMinion.cs"
$struck = [regex]::Match($minionSrc, '(?s)public static void CreatureStruck\(.*?\n        \}').Value
foreach ($req in 'owner == Main\.myPlayer', 'NPCID\.TargetDummy', 'SpawnedFromStatue', 'GainExperience') {
    if ($struck -notmatch $req) { throw "CreatureStruck is missing '$req': no experience from dummies or statues, only on the owner's client." }
}

$shot = Read-File "Content\Globals\TamedShotGlobalProjectile.cs"
if ($shot -notmatch 'ProjectileID\.HornetStinger' -or $shot -notmatch 'EntitySource_Parent' -or $shot -notmatch 'TamedCreatureMinion\.CreatureStruck') {
    throw "The Hornet's stingers must remember their creature: they poison and teach it as its body's blows do."
}

$stableUi = Read-File "Content\UI\StableUI.cs"
foreach ($req in 'PlayerInput\.WritingText = true', 'Main\.GetInputText\(editText\)', 'Main\.CurrentInputTextTakerOverride = null',
                 'LockVanillaMouseScroll', 'SURE\? CLICK AGAIN', 'EterniaUI\.GuardedDraw\("Stable UI"') {
    if ($stableUi -notmatch $req) { throw "StableUI is missing '$req'." }
}
if ($stableUi -match 'Accent\s*=\s*new Color\(') { throw "The Stable's chrome wears EterniaUI.Brand." }

$ui = Read-File "Content\UI\EterniaUI.cs"
if ($ui -notmatch '(?s)enum MajorPanel.*?Stable' -or $ui -notmatch 'StableUI\.Visible;' -or $ui -notmatch 'panel != MajorPanel\.Stable') {
    throw "The Stable must be one of the menu's major panels (one open at a time)."
}
$hub = Read-File "Content\UI\EterniaHubUI.cs"
if ($hub -notmatch '"STABLE"' -or $hub -notmatch 'StableUI\.OpenPanel\(\)') { throw "The menu needs its STABLE tab." }

$whistle2 = Read-File "Content\Items\Weapons\Summoner\TamerWhistle.cs"
if ($whistle2 -notmatch 'AltFunctionUse\(Player player\) => true' -or $whistle2 -notmatch 'MajorPanel\.Stable') {
    throw "Right-clicking the whistle opens the Stable."
}

# --- Step 3: life, fainting and healing -------------------------------------------------------------
# Enemies' bodies and shots hurt a creature (its owner's client decides, D-038); at 0 it FAINTS,
# leaves and won't answer the whistle until it eats. Only two cures (the owner: "que solo aplique
# el 2 y el 3"): the TAMER whips (Beast Whip, Beastcaller, Wildmend) heal what the lash passes
# over, and FEED in the Stable spends one meal to make it whole and stand it up. Its life is a share
# of the owner's maximum life by size (40/70/120%), +3% a level. It never heals by itself.

if ($creature -notmatch '\["Health"\] = Health' -or $creature -notmatch '\["Fainted"\] = Fainted' -or
    $creature -notmatch 'tag\.ContainsKey\("Health"\) \? tag\.GetFloat\("Health"\) : 1f') {
    throw "TamedCreature must save its life and fainting, and a creature saved before step 3 is whole."
}
if ($creature -notmatch 'TamingRules\.MaxLife\(Entry, Level, owner\.statLifeMax2[,)]') {
    throw "A creature's maximum life follows its owner's (TamingRules.MaxLife)."
}

foreach ($req in 'SmallLifeShare = 0\.40f', 'NormalLifeShare = 0\.70f', 'LargeLifeShare = 1\.20f', 'LifePerLevel = 0\.03f',
                 'HurtImmuneTicks = 60', 'HostileShotMultiplier = 2', 'BlowDamage\(int damage, int defense\) => Math\.Max\(1, damage - defense / 2\)',
                 'BeastWhipHeal = 0\.06f', 'BeastcallerHeal = 0\.08f', 'WildmendHeal = 0\.10f',
                 'ModContent\.ItemType<BeastWhip>\(\)', 'ModContent\.ItemType<BeastcallerWhip>\(\)', 'ModContent\.ItemType<WildmendLash>\(\)') {
    if ($rules -notmatch $req) { throw "TamingRules is missing '$req' (the life and the tamer whips' numbers live there, D-040)." }
}

# The blows: owner only, the last thing in AI (a faint kills the minion), a moment of grace after each.
if ($minionSrc -notmatch '(?s)if \(Projectile\.owner == Main\.myPlayer\)\s*\{\s*TakeBlows\(player\);\s*\}\s*\}') {
    throw "TamedCreatureMinion must take its blows on its owner's client, last in AI."
}
$blow = [regex]::Match($minionSrc, '(?s)private int IncomingBlow\(\).*?\n        \}').Value
foreach ($req in 'npc\.friendly', 'npc\.damage <= 0', 'Subdued', 'shot\.hostile', 'shot\.Colliding\(shot\.Hitbox, box\)',
                 'TamingRules\.HostileShotMultiplier', 'sample\.defense') {
    if ($blow -notmatch $req) { throw "IncomingBlow is missing '$req': enemies' bodies and hostile shots, the creature's own defence, never a subdued creature." }
}
if ($minionSrc -notmatch 'hurtTimer = TamingRules\.HurtImmuneTicks') { throw "After a blow the creature can't be hurt again for a moment." }
$vitals = [regex]::Match($minionSrc, '(?s)private bool Vitals\(Player player\).*?\n        \}').Value
if ($vitals -notmatch 'creature == null \|\| creature\.Fainted' -or $vitals -notmatch 'Projectile\.Kill\(\)' -or $vitals -notmatch 'Projectile\.netUpdate = true') {
    throw "A released or fainted creature is not out; its life is copied to the minion (and sent) when it changes."
}
if ($minionSrc -notmatch 'override void SendExtraAI' -or $minionSrc -notmatch 'override void ReceiveExtraAI' -or
    $minionSrc -notmatch 'Main\.instance\.DrawHealthBar\(') {
    throw "Every client draws a hurt creature's bar (the game's own), from the life its owner sends."
}

$wound = [regex]::Match($tamingPlayer, '(?s)public void Wound\(.*?\n        \}').Value
if ($wound -notmatch 'Player\.whoAmI != Main\.myPlayer' -or $wound -notmatch 'Faint\(creature, minion\)') {
    throw "Wound: its owner's client only, and at 0 it faints."
}
$faint = [regex]::Match($tamingPlayer, '(?s)private void Faint\(.*?\n        \}').Value
if ($faint -notmatch 'creature\.Fainted = true' -or $faint -notmatch 'fainted!' -or $faint -notmatch 'minion\.Kill\(\)') {
    throw "Fainting: the creature is marked, the player is told ('Name fainted!') and it leaves."
}
$feed = [regex]::Match($tamingPlayer, '(?s)public bool Feed\(TamedCreature creature\).*?\n        \}').Value
if ($feed -notmatch 'FindMeal\(creature\.Entry\.Diet\)' -or $feed -notmatch 'meal\.stack--' -or
    $feed -notmatch 'creature\.Fainted = false' -or $feed -notmatch 'creature\.Health = 1f') {
    throw "FEED spends one meal of its diet and makes it whole, standing it up if it had fainted."
}
$meal = [regex]::Match($tamingPlayer, '(?s)public int FindMeal\(TameDiet diet\).*?\n        \}').Value
if ($meal -notmatch 'if \(!perfect\)') { throw "FEED spends plain food first: a gold critter is kept for taming." }
if ($tamingPlayer -notmatch '(?s)if \(leader\.Fainted\).*?fainted\+\+' -or $tamingPlayer -notmatch 'feed it in the Stable') {
    throw "The whistle leaves a fainted creature in the Stable and says so."
}

# The tamer whips: the item that swung the lash says how much it heals; the owner's client heals.
$whipBase = Read-File "Content\Projectiles\Summoner\BaseEterniaWhipProjectile.cs"
foreach ($req in 'EntitySource_ItemUse use', 'TamingRules\.WhipHeal\(use\.Item\.type\)', 'Projectile\.owner == Main\.myPlayer && OwnerCanUseProjectile\(\)',
                 'healedCreatures', 'creature\.Fainted \|\| !creature\.Wounded', 'taming\.Heal\(creature, tamerHeal, minion\)') {
    if ($whipBase -notmatch $req) { throw "BaseEterniaWhipProjectile is missing '$req': a tamer whip heals each creature once a swing, never a fainted one." }
}
foreach ($whip in @(@("Content\Items\Weapons\Promotion\BeastWhip.cs", "BeastWhip"),
                    @("Content\Items\Weapons\Summoner\BeastcallerWhip.cs", "BeastcallerWhip"),
                    @("Content\Items\Weapons\Summoner\WildmendLash.cs", "WildmendLash"))) {
    $src = Read-File $whip[0]
    if ($src -notmatch 'base\.Tooltip\.WithFormatArgs\(TamingRules\.WhipHealPercent\(Type\)\)') {
        throw "$($whip[1])'s tooltip must read its heal from TamingRules (D-040)."
    }
}
$wild = Read-File "Content\Items\Weapons\Summoner\WildmendLash.cs"
if ($wild -notmatch 'ItemID\.ChlorophyteBar, 14' -or $wild -notmatch 'ItemID\.LifeFruit, 2' -or $wild -notmatch 'ItemRarityID\.Lime') {
    throw "The Wildmend Lash comes after Plantera: chlorophyte and two Life Fruit."
}
$savageDamage = [int]([regex]::Match((Read-File "Content\Items\Weapons\Summoner\SavageLash.cs"), 'SetWhipDefaults\((\d+)').Groups[1].Value)
$wildDamage = [int]([regex]::Match($wild, 'SetWhipDefaults\((\d+)').Groups[1].Value)
if ($wildDamage -ge $savageDamage) { throw "A tamer whip hits softer than the combat whip of its stage (Wildmend $wildDamage, Savage $savageDamage)." }

$hjson = Read-File "en-US.hjson"
if (([regex]::Matches($hjson, 'heals your creatures it passes over, \{0\}% of their life')).Count -lt 3) {
    throw "The three tamer whips' tooltips must carry the {0}% their heal fills in."
}

# The Stable: the life bar or FAINTED, and FEED under it.
foreach ($req in 'private static void DrawLife\(', '"FAINTED"', 'taming\.Feed\(creature\)', 'taming\.FindMeal\(species\.Diet\)',
                 'GetCenteredPanel\(EterniaUI\.HubPageWidth') {
    if ($stableUi -notmatch $req) { throw "StableUI is missing '$req' (step 3: the creature's life and FEED)." }
}

# --- Step 4: Ferocity and the PRIMAL FORM ---------------------------------------------------------
# Ferocity is BLOOD: a Beast Tamer's creatures' bites (and the tamer whips) open a beast wound; the
# bar fills 4 a second per foe bleeding from YOUR wound (up to 3) and +10 per prey that dies
# bleeding, and drains after 5 seconds without blood. Full, the Class Skill key turns the leader (or
# the strongest out) PRIMAL -- two after Plantera, all after the Moon Lord -- bigger, stronger,
# faster, tougher, with its family's attack, and the owner asked that it CHANGE ITS LOOK.

$form = Read-File "Content\Taming\PrimalFormRules.cs"
foreach ($req in 'FillPerBleeding = 4f', 'BleedingCounted = 3', 'FillPerPrey = 10f', 'CalmTicks = 5 \* 60', 'DrainSeconds = 30f',
                 'Scale = 1\.5f', 'SpeedMult = 1\.4f', 'LifeMult = 1\.5f',
                 # Step 9 (tools\sim_beast_primal.ps1): the fewer turn, the stronger each (it was x1.6 at every tier).
                 'AwakenedDamageMult = 1\.8f', 'DeepenedDamageMult = 1\.4f', 'PerfectedDamageMult = 1\.1f',
                 'tier >= MechanicTier\.Perfected \? PerfectedDamageMult :\s*tier >= MechanicTier\.Deepened \? DeepenedDamageMult :\s*AwakenedDamageMult;',
                 '16 \* 60 :', '14 \* 60 :', '12 \* 60;', '10 \* 60 :', '12 \* 60 :', '15 \* 60;',
                 'MechanicTier\.Perfected \? int\.MaxValue', 'MechanicTier\.Deepened \? 2') {
    if ($form -notmatch $req) { throw "PrimalFormRules is missing '$req' (the approved step-4 numbers, the step-9 strength)." }
}
if ($form -match 'const float DamageMult =') { throw "The form's strength is by tier now (PrimalFormRules.DamageMult(tier)), not one number." }

# Step 9: a PRIMAL fan's every shot is a plain one -- the fan is the form's gift, the body hits with its
# strength (fans of form-strength shots made a primal Hydra worth four of itself).
$minionFan = Read-File "Content\Projectiles\Summoner\TamedCreatureMinion.cs"
if ($minionFan -notmatch 'int damage = Math\.Max\(1, \(int\)\(Projectile\.damage \* species\.ShotDamage\)\);' -or
    $minionFan -match 'ShotDamage \* \(Primal \?' -or
    $minionFan -notmatch 'if \(Primal\)\s*\{\s*int damage = Projectile\.damage;\s*for \(int i = 0; i < PrimalFormRules\.VolleyShots') {
    throw "A primal fan (a mythic creature's shots, the Hornet's VOLLEY) fires plain shots: the form's strength is the body's."
}
if ((Read-File "Content\Players\BeastTamerPlayer.cs") -notmatch 'PrimalFormRules\.DamageMult\(MechanicTier\.Current\(\)\) \* \(1f \+') {
    throw "The form's strength follows the world's tier (FormDamage)."
}

$tamer = Read-File "Content\Players\BeastTamerPlayer.cs"
foreach ($req in 'bleed\.BeastWound && bleed\.BleedOwner == Player\.whoAmI', 'Player\.whoAmI != Main\.myPlayer',
                 'if \(FormTimer > 0\)[\s\S]*?return;', 'EterniaMessageType\.BeastPrey', 'packet\.Send\(owner\)',
                 'chosen\.Count == 0', 'int rest = PrimalFormRules\.RestTicks\(tier\)', 'skill\.SetCooldown\(duration \+ rest\)',
                 'creature\.CreatureId == taming\.LeaderId', 'AnyPrimalOut\(\)') {
    if ($tamer -notmatch $req) { throw "BeastTamerPlayer is missing '$req' (step 4: blood fills Ferocity, the key turns a creature)." }
}
$bleedNpc = Read-File "Content\NPCs\BleedGlobalNPC.cs"
if ($bleedNpc -notmatch '(?s)public override void OnKill\(NPC npc\).*?BeastWound.*?BeastTamerPlayer\.PreyFell\(npc, BleedOwner\)') {
    throw "A prey dying with a beast wound open must feed its tamer (BleedGlobalNPC.OnKill)."
}
if ($mod -notmatch '(?s)case EterniaMessageType\.BeastPrey:.*?FeedOnPrey') { throw "The BeastPrey packet feeds the tamer's Ferocity." }

# Taming a new kind no longer stokes Ferocity (+25 until step 4).
if ($player -match 'firstOfKind' -or $player -match 'Ferocity \+ 25f') { throw "Ferocity is blood now: a new kind gives none." }

# The creature: the form rides ExtraAI, its bites open the wound, it grows, it is tougher, and each
# family has its verb.
$minion = Read-File "Content\Projectiles\Summoner\TamedCreatureMinion.cs"
foreach ($req in 'writer\.Write\(\(ushort\)', 'PrimalTicks = reader\.ReadUInt16\(\)', 'public void BeginPrimal\(int ticks\)',
                 'private static void Bite\(int owner, NPC target, bool frenzy\)', 'BleedGlobalNPC\.OpenBeastWound\(',
                 'GetModPlayer<BeastTamerPlayer>\(\)\.IsActiveBeastTamer\(\)', 'damage / tamer\.FormLifeMult',
                 'modifiers\.SourceDamage \*= tamer\.FormDamage', 'species\.Speed \* Pace',
                 'PrimalFormRules\.SwoopTicks', 'PrimalFormRules\.VolleyShots', 'PrimalFormRules\.PounceTicks',
                 'ModContent\.ProjectileType<PrimalPounceWave>\(\)', 'PrimalFormRules\.FrenzyHitCooldown',
                 'frenzy: Primal && Species\?\.Family == TameFamily\.Swimmer') {
    if ($minion -notmatch $req) { throw "TamedCreatureMinion is missing '$req' (step 4: the PRIMAL FORM)." }
}

# Its look (the owner: "que la primal form tambien cambie el aspecto"): afterimages, a glowing outline
# and a tint in its species' colour, a bigger body, an aura, and a burst when it turns.
foreach ($req in 'TrailCacheLength\[Type\] = 8', 'private void DrawPrimal\(', 'Projectile\.oldPos\[i\]',
                 'new Color\(aura\.R, aura\.G, aura\.B, 0\)', 'Color\.Lerp\(color, aura,', 'Projectile\.scale = scale',
                 '"PRIMAL FORM!"', 'ParticleBursts\.Flash', 'Lighting\.AddLight') {
    if ($minion -notmatch $req) { throw "TamedCreatureMinion is missing '$req' (step 4: the form must change its look)." }
}
if ($species -notmatch 'public Color AuraColor') { throw "Each species has its PRIMAL FORM colour (TameSpecies.AuraColor)." }
$registry = Read-File "Content\Taming\TameSpeciesRegistry.cs"
if (([regex]::Matches($registry, 'AuraColor = new Color\(')).Count -ne ([regex]::Matches($registry, 'new TameSpecies\b')).Count) {
    throw "Every species in the registry needs its own AuraColor."
}

$wave = Read-File "Content\Projectiles\Summoner\PrimalPounceWave.cs"
if ($wave -notmatch 'TamedCreatureMinion\.CreatureStruck\(' -or $wave -notmatch 'localNPCHitCooldown = -1' -or $wave -notmatch 'DamageClass\.Summon') {
    throw "The POUNCE's shockwave hits each foe once as the creature's own blow."
}

# --- Step 5: hardmode (2026-12-08) ----------------------------------------------------------------
# Only the Beast Tamer tames in hardmode: three vanilla creatures that already look mythic (Unicorn,
# Pigron, Basilisk) and the mod's five mythic ones, each a wild NPC with its own AI, spawn rules,
# drop, DELICACY (its only food), its art (tools/gen_beasts.js; the shots, drops and food,
# tools/gen_mythics.ps1), and a PRIMAL look and attack of its own. The Wyvern waits for phase 2. No boss is ever tamed.

foreach ($id in "Unicorn", "Pigron", "Basilisk", "Griffin", "Manticore", "Phoenix", "Hydra", "StarDragon") {
    if ($registry -notmatch "Id = `"$id`"") { throw "TameSpeciesRegistry should list the hardmode '$id' (step 5)." }
}
foreach ($req in 'NPCID\.Unicorn', 'NPCID\.PigronCorruption, NPCID\.PigronCrimson, NPCID\.PigronHallow', 'NPCID\.DesertBeast',
                 'MaxLevel = 15', 'MaxLevel = 20', 'MaxLevel = 25', 'MaxLevel = 30', 'Skyfall = true', 'Reborn = true',
                 'PrimalSpread = MathHelper\.TwoPi', 'public static TameSpecies\[\] All => all \?\?= Build\(\);') {
    if ($registry -notmatch $req) { throw "TameSpeciesRegistry is missing '$req' (step 5)." }
}
if ($registry -match 'Wyvern') { throw "The Wyvern is phase 2 (the owner, 2026-12-08)." }
# The list only grows: the 15 from before the Wall keep their places, the eight come after them.
if ($registry.IndexOf('Id = "Hellbat"') -gt $registry.IndexOf('Id = "Unicorn"')) { throw "Hardmode species are appended after the Hellbat (the index rides ai[0])." }

$mythics = @{ Griffin = 'GriffinFeather'; Manticore = 'ManticoreSpine'; Phoenix = 'PhoenixEmber'; Hydra = 'HydraScale'; StarDragon = 'StarDragonScale' }
foreach ($name in $mythics.Keys) {
    $npc = Read-File "Content\NPCs\Mythic\$name.cs"
    if ($npc -notmatch "class $name : MythicCreature" -or $npc -notmatch 'public override float SpawnChance\(NPCSpawnInfo spawnInfo\)' -or
        $npc -notmatch "ModContent\.ItemType<$($mythics[$name])>\(\)") {
        throw "$name is a wild mythic creature with spawn rules and its own drop."
    }
    if ($npc -match 'NPC\.boss = true') { throw "$name is never a boss: bosses are never tamed." }
    foreach ($png in "Content\NPCs\Mythic\$name.png", "Content\NPCs\Mythic\$($name)_Tamed.png", "Content\Items\Taming\$($mythics[$name]).png", "Content\Items\Taming\$($name)Delicacy.png") {
        if (-not (Test-Path (Join-Path $repoRoot $png))) { throw "Missing $png (tools/gen_beasts.js, tools/gen_mythics.ps1)." }
    }
    $delicacy = Read-File "Content\Items\Taming\$($name)Delicacy.cs"
    if ($delicacy -notmatch "class $($name)Delicacy : MythicDelicacy" -or $delicacy -notmatch 'AddTile\(TileID\.CookingPots\)') { throw "$name's delicacy is cooked at a Cooking Pot." }
    if ($food -notmatch "case TameDiet\.$($name)Delicacy:" -or $food -notmatch "ModContent\.ItemType<$($name)Delicacy>\(\)") { throw "TameFood should feed the $name its delicacy." }
}
foreach ($req in 'SpawnChance', 'downedMechBossAny', 'downedPlantBoss', 'downedMoonlord') {
    $all = (Get-ChildItem (Join-Path $repoRoot "Content\NPCs\Mythic") -Filter *.cs | % { Get-Content -Raw $_.FullName }) -join "`n"
    if ($all -notmatch $req) { throw "The mythic creatures appear by stage: '$req' is missing." }
}
$base = Read-File "Content\NPCs\Mythic\MythicCreature.cs"
if ($base -notmatch 'Main\.npcFrameCount\[Type\] = BeastSheet\.Frames' -or $base -notmatch 'GetAttackDamage_ForProjectiles' -or $base -notmatch 'if \(!Server\)') {
    throw "A great beast has the frames of its sheet (BeastSheet), and only the server fires the wild shots."
}

# --- D-090 (2026-12-26): the great beasts ----------------------------------------------------------
# Each has TWO sheets of the same ten frames: the wild one, which its PRIMAL FORM also wears (until
# then the PRIMAL look was four frames more under the same small drawing), and a small one that
# follows you. A wild one gives a SIGNAL before every attack, tires when it is weak, and is alone.
if ($base -notmatch 'enum Act\s*\{\s*Roam,\s*Gather,\s*Strike,\s*Rest') { throw "A wild great beast roams, gathers itself (the signal), strikes and rests." }
$sheets = Read-File "Content\NPCs\Mythic\BeastSheets.cs"
Add-Type -AssemblyName System.Drawing
$frames = [int][regex]::Match((Read-File "Content\NPCs\Mythic\BeastSheet.cs"), ' Frames = (\d+);').Groups[1].Value
if ($frames -ne 10) { throw "A great beast's sheet has ten frames: six to move, the signal, two to strike, fallen." }
foreach ($name in $mythics.Keys) {
    $npc = Read-File "Content\NPCs\Mythic\$name.cs"
    foreach ($req in "Sheet => BeastSheets\.$name;", 'Begin\(Act\.Gather', 'Begin\(Act\.Strike', 'Begin\(Act\.Rest', 'NPC\.AnyNPCs\(Type\)', 'TakeBody\(\);') {
        if ($npc -notmatch $req) { throw "$name is missing '$req' (D-090: a signal before each attack, a rest after it, one at a time)." }
    }
    if ($registry -notmatch "Small = BeastSheets\.$($name)Tamed, Wild = BeastSheets\.$name\b") { throw "The tamed $name wears its small sheet, and the wild one in its PRIMAL FORM." }
    $tall = @{}
    foreach ($file in $name, "$($name)_Tamed") {
        $height = [int][regex]::Match($sheets, "new BeastSheet\(`"$file`", (\d+),").Groups[1].Value
        $picture = [System.Drawing.Image]::FromFile((Join-Path $repoRoot "Content\NPCs\Mythic\$file.png"))
        $tall[$file] = $picture.Height; $picture.Dispose()
        if ($height -le 0 -or $tall[$file] -ne $height * $frames) { throw "$file.png is not $frames frames of the height BeastSheets.cs says: run tools/gen_beasts.js." }
    }
    if ($tall["$($name)_Tamed"] -ge $tall[$name]) { throw "The tamed $name is smaller than the wild one." }
}
$phoenix = Read-File "Content\NPCs\Mythic\Phoenix.cs"
if ($phoenix -notmatch 'public override bool CheckDead\(\)' -or $phoenix -notmatch 'TamingRules\.RebornLife') { throw "The wild Phoenix is reborn once." }

$shot = Read-File "Content\Projectiles\Mythic\MythicShot.cs"
foreach ($req in 'public bool Wild => Projectile\.ai\[0\] == 1f', 'Projectile\.hostile = true', 'ProjectileID\.Sets\.MinionShot\[Type\] = true',
                 'TamedCreatureMinion\.CreatureStruck\(', 'parent\.Entity is Projectile shooter') {
    if ($shot -notmatch $req) { throw "MythicShot is missing '$req' (one shot for the wild and the tamed creature)." }
}
foreach ($req in 'private void CreatureShots\(', 'species\.PrimalShots', 'MythicShot\.Fire\(', 'wild: false',
                 'species\.Skyfall', 'PrimalFormRules\.SkyfallRadius', 'Species is \{ Reborn: true \}', 'TamingRules\.RebornLife',
                 'Sheet => Primal \? Species\?\.Wild : Species\?\.Small;', 'if \(npcType < NPCID\.Count\)') {
    if ($minion -notmatch $req) { throw "TamedCreatureMinion is missing '$req' (step 5: the mythic creatures fight their own way)." }
}

$gen = Read-File "tools\gen_mythics.ps1"
if ($gen -match 'foreach \(\$def in \$creatures\)') { throw "tools/gen_mythics.ps1 would write its first drawings over the great beasts (tools/gen_beasts.js paints them)." }
foreach ($n in "ManticoreSpike", "PhoenixFlame", "HydraVenom", "StarBreath") {
    if ($gen -notmatch "n='$n'") { throw "tools/gen_mythics.ps1 should draw $n." }
}

Write-Host "Beast taming source smoke test passed."

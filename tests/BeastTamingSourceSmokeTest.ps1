$ErrorActionPreference = "Stop"

# Taming (D-053, docs/beast-tamer-taming.md, step 1, 2026-12-07). The Beast Tamer gets every summon
# by TAMING: weaken a creature, carry its food, lash it with a whip -> SUBDUED (it falls, stops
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

if ($registry -match "TamerOnly = true") {
    throw "The creatures from before the Wall are tamed by any Summoner (D-053 rule 4): none is TamerOnly."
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

if ($npc -notmatch "ProjectileID\.Sets\.IsAWhip") { throw "Only a whip strike subdues." }
if ($npc -notmatch "SoulId\.Summoner" -or $npc -notmatch "species\.TamerOnly" -or $npc -notmatch "IsActiveBeastTamer") {
    throw "Any Summoner subdues; a TamerOnly creature needs the Beast Tamer."
}
if ($npc -notmatch "TameFood\.Carries") { throw "Subduing needs the creature's food in the bag (a farmer is left alone)." }
if ($npc -notmatch "SetMaxDamage\(Math\.Max\(1, npc\.life - 1\)\)") {
    throw "The subduing strike (and any hit on a subdued creature) must never kill it."
}
if ($npc -notmatch "public override bool CheckDead" -or $npc -notmatch "public override bool CanHitPlayer\(NPC npc, Player target, ref int cooldownSlot\) => !Subdued") {
    throw "A subdued creature cannot die and does not hurt anyone."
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
if ($mod -notmatch "(?s)case EterniaMessageType\.TameSubdue:.*?NetmodeID\.Server.*?StartSubdue\(npc, whoAmI\)") {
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
if ($whistle -notmatch "SoulId\.Summoner" -or $whistle -notmatch "CallPack" -or $whistle -notmatch "RecipeGroupID\.Wood") {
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
if ($sparkle -notmatch "TameSpeciesRegistry" -or $sparkle -notmatch "TamingRules\.SubdueLife" -or $sparkle -notmatch "Dust\.NewDustDirect") {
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

Write-Host "Beast taming source smoke test passed."

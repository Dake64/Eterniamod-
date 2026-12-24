$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-File($rel) {
    $p = Join-Path $repoRoot $rel
    if (-not (Test-Path $p)) { throw "Missing expected file: $rel" }
    return Get-Content -Raw $p
}

$npc = Read-File "Content\NPCs\EternalNPC.cs"
$sub = Read-File "Content\Players\SubclassPlayer.cs"

# --- Still the entry point to the whole mod ----------------------------------

if ($npc -notmatch "GiveEmptySoul") {
    throw "The Eternal must still hand out the Empty Soul -- it is the entry point to everything."
}

# --- Its head on the map ------------------------------------------------------
# A town NPC's map, minimap and housing icon is only loaded with [AutoloadHead]; without it the
# Eternal never showed on the minimap (the owner, 2026-12-20), though EternalNPC_Head.png existed.

if ($npc -notmatch "\[AutoloadHead\]\s*(//[^\n]*\s*)*public class EternalNPC : ModNPC") {
    throw "EternalNPC must carry [AutoloadHead] so its head shows on the map and in the housing menu."
}
if (-not (Test-Path (Join-Path $repoRoot "Content\NPCs\EternalNPC_Head.png"))) {
    throw "The Eternal's head icon (Content\NPCs\EternalNPC_Head.png) is missing."
}

# The same for ANY town NPC of the mod. A headless one does not only lose its own icon: the game
# reads head -1, Main.DrawNPCHousesInWorld throws on it, and the house banners of the other town
# NPCs vanish (a player's report on the 0.11, 2026-12-21).
foreach ($file in Get-ChildItem (Join-Path $repoRoot "Content") -Recurse -Filter *.cs) {
    $code = Get-Content -Raw $file.FullName
    if ($code -notmatch "\btownNPC\s*=\s*true") { continue }

    if ($code -notmatch "(?m)^\s*\[AutoloadHead\]") {
        throw "$($file.Name) is a town NPC without [AutoloadHead]: its banner stays empty and the other NPCs' banners vanish."
    }
    if (-not (Test-Path ($file.FullName -replace "\.cs$", "_Head.png"))) {
        throw "$($file.Name) is a town NPC without its $($file.BaseName)_Head.png."
    }
}

# --- A SHOP, stocked for the soul you actually carry -------------------------

if ($npc -notmatch "public override void AddShops\(\)" -or $npc -notmatch "NPCShop") {
    throw "The Eternal should have a shop."
}

if ($npc -notmatch "public override void ModifyActiveShop\(string shopName, Item\[\] items\)") {
    throw "The Eternal's shop should be rebuilt per visit, so it can depend on your Soul."
}

# tModLoader passes the FULL shop name ("ETERNIA/EternalNPC/Shop"). Comparing it against the
# short "Shop" returned early every time, so the Eternal sold nothing before hardmode (owner,
# 2026-09-12: "no me sale que venda el Corrupted Soul Core"). The guard must use the database's
# name for this shop.
if ($npc -notmatch 'shopName != NPCShopDatabase\.GetShopName\(Type, ShopName\)') {
    throw "ModifyActiveShop must compare shopName with NPCShopDatabase.GetShopName(Type, ShopName), the full name tModLoader passes."
}
if ($npc -match 'shopName != ShopName\b') {
    throw "ModifyActiveShop compares against the short shop name; tModLoader passes the full one and the shop stays empty."
}

# Each class gets its own stock -- that is the point of a soul-keeper's shop.
foreach ($pair in @(
    @("SoulId.Warrior", "SoulOfSteel"),
    @("SoulId.Mage", "SoulOfEmber"),
    @("SoulId.Ranger", "SoulOfTheHunt"),
    @("SoulId.Summoner", "SoulOfThePack"))) {

    if ($npc -notmatch [regex]::Escape($pair[0])) {
        throw "The shop should stock something for $($pair[0])."
    }
    if ($npc -notmatch $pair[1]) {
        throw "The $($pair[0]) shop should offer the $($pair[1]) accessory."
    }
}

# The way out of a build, once the world turns -- and it costs a fortune.
if ($npc -notmatch "Main\.hardMode" -or $npc -notmatch "SoulReforge") {
    throw "The Eternal should sell the Soul Reforge in Hardmode."
}

# --- "Read my soul": the only place the game reveals where you are heading ----
# Promotion is decided by your highest affinity, and nothing else tells you which
# subclass that will be. Losing this would make it hidden information again.

if ($npc -notmatch "ReadSoul") {
    throw "The Eternal should be able to read where your soul is leaning."
}

foreach ($call in @("DominantAffinityName\(\)", "DominantAffinityValue\(\)", "PredictedSubclass\(\)")) {
    if ($npc -notmatch $call) {
        throw "ReadSoul should report your affinity AND the subclass it is steering you toward ($call)."
    }
}

# Those three must exist on SubclassPlayer, which owns the promotion logic --
# the NPC must not re-derive it and drift out of sync.
foreach ($member in @("public string PredictedSubclass\(\)", "public string DominantAffinityName\(\)", "public int DominantAffinityValue\(\)")) {
    if ($sub -notmatch $member) {
        throw "SubclassPlayer should expose '$member' so the Eternal reads the REAL promotion rules."
    }
}

# The prediction must pretend Hardmode has arrived, or it would always answer
# "you are just a Ranger" before the Wall of Flesh and be useless.
$predict = [regex]::Match(
    $sub,
    "public string PredictedSubclass\(\)[\s\S]*?\n        \}",
    [System.Text.RegularExpressions.RegexOptions]::Singleline).Value

if ($predict -notmatch "ResolveSubclass" -or $predict -notmatch "true") {
    throw "PredictedSubclass must resolve as if Hardmode had arrived, or it cannot foretell anything."
}

# --- Reading a PROMOTED soul must not be a dead end ---------------------------
# It used to say what sealed your subclass and then only that a Reforge would undo it,
# which reads as "this is finished". Nothing else in the game tells you the subclass
# mechanic keeps growing.
$eternal = Read-File "Content\NPCs\EternalNPC.cs"

if ($eternal -notmatch "AwakeningCeremony\.MechanicOf") {
    throw "The Eternal should name your mechanic via AwakeningCeremony, not a second copy of that table."
}

# The reading must show which rung you are on AND how many exist -- otherwise the player has
# no way to know the mechanic still grows. It is a panel with pips now, not chat text.
if ($eternal -notmatch "SoulReadingUI\.Show") {
    throw "Reading a promoted soul should open the soul-reading panel, not dump lines into chat."
}

if ($eternal -notmatch "MechanicTier\.Current\(\)" -or
    $eternal -notmatch "MechanicTier\.Perfected") {
    throw "The reading should pass both your current rung and the top of the ladder."
}

$reading = Read-File "Content\UI\SoulReadingUI.cs"

if ($reading -notmatch "DrawTierPips") {
    throw "The panel should draw the rung as pips -- that is what reads at a glance."
}

# Pips only communicate progression if the unearned ones are still drawn.
if ($reading -notmatch "bool earned" -or $reading -notmatch "maxTier") {
    throw "The pips should show unearned rungs too, or they cannot imply what is still ahead."
}

if ($eternal -notmatch "MechanicGrowthLine") {
    throw "The Eternal should hint at the milestones that upgrade the mechanic."
}

$hints = [regex]::Match(
    $eternal,
    'private static string MechanicGrowthLine\([\s\S]+?\n\s{8}\}',
    [System.Text.RegularExpressions.RegexOptions]::Singleline).Value

if ($hints -notmatch "MechanicTier\.") {
    throw "Growth hints should read the shared ladder rather than re-deriving milestones."
}

# Exactly ONE growth line is printed. Printing the generic promise alongside a subclass's
# specific one made the Eternal announce the same milestone twice in a row.
if ($eternal -match "foreach \(string line in MechanicGrowthLine") {
    throw "The Eternal should print a single growth line, not a list that can repeat a milestone."
}

# The Eternal now promises growth to EVERY subclass, so that promise has to be backed by a
# real implementation -- otherwise it is the invented growth this test exists to prevent.
$tierPlayer = Read-File "Content\Players\MechanicTierPlayer.cs"

if ($tierPlayer -notmatch "public override void PostUpdateEquips") {
    throw "MechanicTierPlayer must apply in PostUpdateEquips, before subclasses read their hooks."
}

if ($tierPlayer -notmatch "MechanicTier\.Steps\(\)" -or
    $tierPlayer -notmatch "steps <= 0") {
    throw "Tier growth must be driven by the shared ladder and be a no-op at tier 1."
}

# Feeding only one or two subclasses would make the Eternal's promise a lie for the rest.
$fed = [regex]::Matches($tierPlayer, "\.Acc[A-Za-z]+")

if ($fed.Count -lt 20) {
    throw ("MechanicTierPlayer should grow the mechanics of every subclass that exposes hooks " +
        "(found only $($fed.Count) Acc* boosts).")
}

# The ceremony is the single source of truth for mechanic names.
$ceremony = Read-File "Content\Systems\AwakeningCeremony.cs"

if ($ceremony -notmatch "public static string MechanicOf") {
    throw "AwakeningCeremony should expose MechanicOf so the Eternal need not duplicate the table."
}

Write-Host "Eternal NPC source smoke test passed."

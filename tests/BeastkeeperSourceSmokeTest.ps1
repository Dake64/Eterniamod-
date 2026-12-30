# THE BEASTKEEPER AND THE FIELD GUIDE (D-103, 2026-12-30).
#
# The owner: "estaria bueno meter un npc que te ayude a descubrir con que puedes tamear a los animales". What they decided:
#   - where a creature lives and what it eats is ALWAYS told; the creature is a black shadow until the player has met it, and
#     the hardmode ones wait for the Wall of Flesh;
#   - the Beastkeeper sells a net and ONE simple food of each kind: never a golden food (a perfect meal) nor a delicacy.
# And what would break in silence: a creature with no home in the guide (a text key on the page), a town NPC with no head (the
# banners of every house, D-076), a page of the size of a menu page that leaves another one open under it.
$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot
function Read-Source([string]$path) { Get-Content -Raw (Join-Path $repoRoot $path) }

$npc = Read-Source "Content\NPCs\BeastkeeperNPC.cs"
$guide = Read-Source "Content\UI\BeastGuideUI.cs"
$food = Read-Source "Content\Taming\TameFood.cs"
$homes = Read-Source "Content\Taming\BeastHabitats.cs"
$registry = Read-Source "Content\Taming\TameSpeciesRegistry.cs"
$player = Read-Source "Content\Players\BeastTamingPlayer.cs"
$ui = Read-Source "Content\UI\EterniaUI.cs"
$hub = Read-Source "Content\UI\EterniaHubUI.cs"
$texts = Read-Source "en-US.hjson"

# --- The NPC ---
if ($npc -notmatch "\[AutoloadHead\]\s*public class BeastkeeperNPC : ModNPC") { throw "The Beastkeeper needs [AutoloadHead]: without a head every house banner breaks (D-076)." }
if ($npc -notmatch "npcFrameCount\[Type\] = 25;" -or $npc -notmatch "AnimationType = NPCID\.Merchant;") { throw "The Beastkeeper's sheet is 25 frames in the Merchant's order." }
if ($npc -notmatch "EffectiveSoul == SoulId\.Summoner") { throw "The Beastkeeper comes when somebody carries a Summoner's Soul." }

Add-Type -AssemblyName System.Drawing
foreach ($sheet in @(@("BeastkeeperNPC.png", 60, 1400), @("BeastkeeperNPC_Head.png", 32, 28))) {
    $path = Join-Path $repoRoot "Content\NPCs\$($sheet[0])"
    if (-not (Test-Path $path)) { throw "$($sheet[0]) is missing: node tools/gen_beastkeeper.js" }
    $image = [System.Drawing.Image]::FromFile($path)
    $size = "$($image.Width)x$($image.Height)"
    $image.Dispose()
    if ($size -ne "$($sheet[1])x$($sheet[2])") { throw "$($sheet[0]) is $size; the code expects $($sheet[1])x$($sheet[2])." }
}

# --- The pantry: a net and one simple food of each kind ---
$sold = [regex]::Match($food, "int\[\] Sold = \{([^}]*)\}").Groups[1].Value
$kinds = @([regex]::Matches($sold, "ItemID\.(\w+)") | ForEach-Object { $_.Groups[1].Value })
if ($kinds.Count -ne 4) { throw "The Beastkeeper sells four foods: a fruit, a worm, a fish and a rabbit." }
if ($npc -notmatch "Add\(ItemID\.BugNet\)" -or $npc -notmatch "in TameFood\.Sold") { throw "The shop is the net and TameFood.Sold." }
foreach ($list in "Critters", "Plants", "Insects", "Fish") {
    $items = @([regex]::Matches([regex]::Match($food, "int\[\] $list =\s*\{([^}]*)\}").Groups[1].Value, "ItemID\.(\w+)") | ForEach-Object { $_.Groups[1].Value })
    if (@($kinds | Where-Object { $items -contains $_ }).Count -ne 1) { throw "The Beastkeeper sells exactly one of ${list}." }
}

# --- The guide: every creature has a home, in the table and in words ---
$ids = @([regex]::Matches($registry, 'Id = "(\w+)", DisplayName') | ForEach-Object { $_.Groups[1].Value })
if ($ids.Count -lt 23) { throw "Only $($ids.Count) species were read from the registry." }
$words = [regex]::Match($texts, "(?s)BeastGuide:\s*\{.*?Habitat:\s*\{(.*?)\}").Groups[1].Value
foreach ($id in $ids) {
    if ($homes -notmatch "\[`"$id`"\] = new BeastHabitat") { throw "$id has no landscape in BeastHabitats." }
    if ($words -notmatch "(?m)^\s*${id}: \S") { throw "$id has no home in words (en-US.hjson, BeastGuide.Habitat)." }
}

# every word the page asks for exists
$block = [regex]::Match($texts, "(?s)\n\t\tBeastGuide: \{(.*?)\n\t\t\}").Groups[1].Value
$asked = @($guide -split "\n" | Where-Object { $_ -match "Say\(" } | ForEach-Object { [regex]::Matches($_, '"([A-Z]\w+)"(?! \+)') } | ForEach-Object { $_.Groups[1].Value })
foreach ($key in ($asked + "Step1", "Step2", "Step3", "Meat", "Plants", "Insects", "Fish", "Delicacy" | Select-Object -Unique)) {
    if ($block -notmatch "(?m)^\t{3,4}${key}: ") { throw "The guide says '$key', which en-US.hjson does not have." }
}

# --- The shadow, and what is always told ---
if ($guide -notmatch "HasMet\(species\)" -or $guide -notmatch "shadow \? Shadow : color") { throw "A creature the player has not met is a shadow." }
if ($guide -notmatch "species\.TamerOnly && !Main\.hardMode") { throw "The hardmode creatures wait for the Wall of Flesh." }
$right = [regex]::Match($guide, "(?s)private static void DrawCreature\(.*?\n        \}").Value
if ($right -match "if \(!?met\)") { throw "Where it lives and what it eats is told whether you have met it or not." }
if ($player -notmatch 'tag\["MetBeasts"\]' -or $player -notmatch 'GetList<string>\("MetBeasts"\)') { throw "The creatures met are saved with the player." }
if ($guide -notmatch "Main\.recipe\[i\]\.requiredItem") { throw "A delicacy's ingredients are read off its real recipe." }

# --- One page at a time ---
if ($ui -notmatch "BeastGuideUI\.Visible \|\|" -or @([regex]::Matches($ui, "BeastGuideUI\.Visible = false;")).Count -ne 2) { throw "The guide is one of the major pages: it opens alone and closes with the rest." }
if ($hub -notmatch "BeastGuideUI\.Visible") { throw "The menu's tabs do not lie over the guide." }

Write-Host "Beastkeeper source smoke test passed."

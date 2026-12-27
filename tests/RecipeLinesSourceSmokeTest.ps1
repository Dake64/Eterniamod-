$ErrorActionPreference = "Stop"

# Recipes that build on what you already have (D-083, 2026-12-25).
#
# The owner: "despues mete crafteos, que no todo sea puro item nuevo si no que dependan de otro".
# Until then nearly every weapon and every armour was made of bars alone, so the sword you had carried
# since the first night was worth nothing the moment the next ore turned up. Now a family is a few LINES:
# the weapon you have goes into the next one, and takes the place of some of its bars.
#
# What is checked, for every craftable weapon and armour piece:
#   1. it is made from an earlier one of the mod, or it is on the list of those that START a line;
#   2. what it eats can be made again -- never a promotion's gift, a drop or a keepsake, which would
#      lock the recipe for whoever sold it;
#   3. no line comes back on itself, and none asks for something of a later stage than its own;
#   4. an armour piece is made from the same piece (helm from helm) of the set before.

$repoRoot = Split-Path -Parent $PSScriptRoot

# Where a line starts: the first weapon of each, and what opens a stage with something of its own.
$starts = @(
    # Swordsman, Fighter, Guardian
    "TrainingBlade", "Thornrender", "ReveniteCleaver",
    "PaddedFists", "ThornfistGauntlets",
    "WoodenShield", "GlacialShield",
    # Mages
    "ApprenticeWand", "EmberSpark", "GaleScepter", "GlacialScepter", "InitiatesGrimoire", "VoidRod", "EclipseStaff",
    "ManaSpark", "WellspringTome", "ReveniteScepter",
    # Bows, guns, the lab, energy
    "TrainingBow", "HuntersBranch", "JungleStinger", "ReveniteLongbow",
    "ScrapPistol", "RattlerSMG", "Chatterbox", "HellfireRepeater",
    "CoilPistol", "SparkCarbine", "TeslaRepeater", "ElectromagneticRifle", "RailgunPrototype",
    "ExperimentalPlasmaShotgun", "ExperimentalPhotonRifle", "UnstablePlasmaCannon", "PulseLauncher",
    "LaserRifle", "PulseSMG",
    # Summoners
    "TrainingWhip", "ThornLash", "CircuitLash", "ReveniteLash", "TamerWhistle", "WispLantern", "ScoutDroneKit",
    "GrimoireOfDeath",
    # Boss weapon
    "SoulforgedSabre"
)
$startSets = @("Soulstone", "Wraithite", "Steelbound", "Emberweave", "Ritualist", "HuntersGarb", "Packmaster", "LichRegalia")

# How far into the game each material is.
$stage = @{
    Wood = 0; Torch = 0; Cobweb = 0; Gel = 0; FallenStar = 0; Cloud = 0; IronBar = 1; EterniaSilver = 1; EterniaGold = 1
    Leather = 1; IceBlock = 1; Sapphire = 1; IllegalGunParts = 2; EnergeticFragment = 2; DamagedCircuit = 2; EnergyCrystal = 2
    EterniaEvilBar = 2; EterniaEvilScale = 2; DemoniteBar = 2; CrimtaneBar = 2; ShadowScale = 2; TissueSample = 2
    Stinger = 2; JungleSpores = 2; Vine = 2; BeeWax = 2; Bone = 3; Book = 3; ReveniteBar = 3; PlasmaCore = 3
    HellstoneBar = 3; Obsidian = 3
    SoulofLight = 4; SoulofNight = 4; EterniaMythril = 4; CrystalShard = 4; CursedFlame = 4; Ichor = 4; WraithiteBar = 4
    EterniaAdamantite = 5; AetheriumBar = 5
    HallowedBar = 6; SoulofMight = 6; SoulofSight = 6; SoulofFright = 6; ChlorophyteBar = 7; NullsteelBar = 7; LifeFruit = 7
    Ectoplasm = 8; SpectreBar = 8; ShroomiteBar = 8; BrokenHeroSword = 8; BeetleHusk = 9
    FragmentSolar = 10; FragmentVortex = 10; FragmentNebula = 10; FragmentStardust = 10; LunarBar = 11
}
# and each weapon of Terraria a recipe asks for (D-094)
. (Join-Path $PSScriptRoot "data\VanillaWeapons.ps1")
foreach ($v in $vanillaWeapons.Keys) { $stage[$v] = $vanillaWeapons[$v].Stage }

# Dropped, not made, and still what a recipe asks for: the wind and the earth of the Grimoire of Five Elements. It is the five
# elements joined, both fall again and again from what is named here, and it asked for them before there were lines.
$dropped = @{ HurricaneStaff = "PirateCaptain"; SeismicScepter = "Golem" }
$drops = Get-Content -Raw (Join-Path $repoRoot "Content\Globals\ElementalDropsGlobalNPC.cs")
foreach ($d in $dropped.Keys) {
    if ($drops -notmatch "(?s)case NPCID\.$($dropped[$d]):.{0,160}ItemType<$d>\(\)") { throw "$d should drop from the $($dropped[$d]): a recipe asks for it and it has none of its own." }
}

$groups = @{ "EterniaHunterBow" = @("CorruptHunter", "CrimsonHunter") }
$groupSource = Get-Content -Raw (Join-Path $repoRoot "Content\Systems\EterniaRecipeGroups.cs")
if ($groupSource -notmatch '"EterniaHunterBow"' -or $groupSource -notmatch 'ItemType<CorruptHunter>' -or $groupSource -notmatch 'ItemType<CrimsonHunter>') {
    throw "EterniaRecipeGroups should register EterniaHunterBow: either evil bow goes into the Molten Longbow."
}

# --- read every weapon and armour piece ----------------------------------------------------------
$items = @{}
foreach ($folder in @("Weapons", "Armor")) {
    foreach ($file in (Get-ChildItem (Join-Path $repoRoot "Content\Items\$folder") -Recurse -Filter *.cs)) {
        $text = [IO.File]::ReadAllText($file.FullName)
        if ($text -notmatch 'CreateRecipe\(') { continue }
        $classes = [regex]::Matches($text, '(?m)^    public (?:sealed )?class (\w+)')
        for ($i = 0; $i -lt $classes.Count; $i++) {
            $from = $classes[$i].Index
            $to = if ($i + 1 -lt $classes.Count) { $classes[$i + 1].Index } else { $text.Length }
            $body = $text.Substring($from, $to - $from)
            $recipes = [regex]::Matches($body, '(?s)CreateRecipe\(.*?\.Register\(\)')
            if ($recipes.Count -eq 0) { continue }
            $slot = $null
            $before = [regex]::Matches($text.Substring(0, $from), 'AutoloadEquip\(EquipType\.(\w+)')
            if ($folder -eq "Armor" -and $before.Count) { $slot = $before[$before.Count - 1].Groups[1].Value }
            $items[$classes[$i].Groups[1].Value] = @{ Folder = $folder; File = $file.BaseName; Slot = $slot; Recipes = @($recipes | ForEach-Object { $_.Value }) }
        }
    }
}
if ($items.Count -lt 280) { throw "Only $($items.Count) craftable weapons and armour pieces were read; the parser is missing some." }

$known = @{}
foreach ($file in (Get-ChildItem (Join-Path $repoRoot "Content\Items") -Recurse -Filter *.cs)) { $known[$file.BaseName] = $true }

# For each: what it is made from that is itself a weapon or armour, and its stage.
$eats = @{}; $at = @{}
foreach ($name in $items.Keys) {
    $eats[$name] = @(); $at[$name] = 99
    foreach ($recipe in $items[$name].Recipes) {
        $mine = @(); $top = 0
        foreach ($m in [regex]::Matches($recipe, 'AddIngredient<(?:[\w.]+\.)?(\w+)>|AddIngredient\(ItemID\.(\w+)|AddRecipeGroup\((?:RecipeGroupID\.)?"?(\w+)')) {
            $what = $m.Groups[1].Value + $m.Groups[2].Value + $m.Groups[3].Value
            if ($stage.ContainsKey($what)) { $top = [Math]::Max($top, $stage[$what]) }
            if ($groups.ContainsKey($what)) { $mine += $groups[$what] }
            elseif ($items.ContainsKey($what)) { $mine += $what }
            elseif ($dropped.ContainsKey($what) -and $name -eq "GrimoireOfFiveElements") { continue }
            elseif ($m.Groups[1].Success -and (Test-Path (Join-Path $repoRoot "Content\Items\Weapons\*\$what.cs"))) {
                throw "$name is made from $what, which has no recipe: whoever sold theirs could never make it."
            }
        }
        $at[$name] = [Math]::Min($at[$name], $top)
        if ($mine.Count -eq 0) {
            $isStart = if ($items[$name].Folder -eq "Armor") { $startSets -contains ($items[$name].File -replace 'Set$', '') } else { $starts -contains $name }
            if (-not $isStart) { throw "$name is made of raw materials alone. Give it something earlier to grow from, or add it to the list of those that start a line." }
        }
        $eats[$name] += $mine
    }
}

foreach ($s in $starts) {
    if (-not $items.ContainsKey($s)) { throw "$s is listed as the start of a line but has no recipe." }
    if ($eats[$s].Count) { throw "$s is listed as the start of a line but is made from $($eats[$s] -join ', ')." }
}

# Made of weapons alone (the Grimoire of Five Elements): its stage is its latest part's. So is that of the two capstones of
# fragments: stronger than the Luminite weapon of their family, they could be made before it, without the Moon Lord.
# And that of the Necromancer's four grimoires that are its first one and a handful of trifles (feathers, stars).
$asItsPart = @("EternalFury", "EternalAegis", "CommanderGrimoire", "WarGrimoire", "SacrificeGrimoire", "ArcaneGrimoire")
foreach ($name in $items.Keys) {
    if (($at[$name] -eq 0 -and $eats[$name].Count -gt 1) -or $asItsPart -contains $name) { foreach ($e in $eats[$name]) { $at[$name] = [Math]::Max($at[$name], $at[$e]) } }
}

# --- lines go forward ----------------------------------------------------------------------------
function Get-Depth([string]$name, [string[]]$path) {
    if ($path -contains $name) { throw "A line comes back on itself: $(($path + $name) -join ' <- ')." }
    $deep = 0
    foreach ($e in $eats[$name]) { $deep = [Math]::Max($deep, 1 + (Get-Depth $e ($path + $name))) }
    return $deep
}
$grown = 0; $deepest = 0
foreach ($name in $items.Keys) {
    $deepest = [Math]::Max($deepest, (Get-Depth $name @()))
    foreach ($e in $eats[$name]) {
        if ($at[$e] -gt $at[$name]) { throw "$name (stage $($at[$name])) asks for $e, which comes later (stage $($at[$e]))." }
        if ($items[$name].Slot -ne $items[$e].Slot) { throw "$name should be made from the same piece of the set before, not from $e." }
    }
    if ($eats[$name].Count) { $grown++ }
}

# The last weapon of a family joins its two lines, so neither ends in nothing.
$joins = @{ EternalFury = @("LuminiteKnuckles", "PlaguebringerFists"); EternalAegis = @("LuminiteBarrier", "PlaguebringerWall")
    NecronomiconOfEternia = @("ScepterOfTheEnd", "BookOfCollapse"); CodexOfTheInfinite = @("BoundlessOrb", "Loopstaff") }
foreach ($name in $joins.Keys) {
    foreach ($part in $joins[$name]) { if ($eats[$name] -notcontains $part) { throw "$name should be made from the ends of both its lines: $part is missing." } }
}

$tonic = Get-Content -Raw (Join-Path $repoRoot "Content\Items\Consumables\BattleTonic.cs")
foreach ($brew in @("WarriorsBrew", "ArcanistsBrew", "HuntersBrew", "PackleadersBrew")) {
    if ($tonic -notmatch "AddIngredient<$brew>") { throw "The Battle Tonic is the four class brews in one bottle: $brew is missing." }
}

Write-Host "Recipe lines source smoke test passed ($grown of $($items.Count) weapons and armour pieces grow from an earlier one; longest line: $deepest steps)."

$ErrorActionPreference = "Stop"

# Weapons of Terraria in the recipes of the subclass weapons (D-094, 2026-12-27).
#
# The owner: "mete tambien ... de las armas vanilla que sean receta para armas de subclases de prehardmode y hardmode".
# The sword you made in Terraria goes into the sword of your subclass. What must stay true:
#   1. every family of a finished subclass has some, before the Wall of Flesh and after it;
#   2. a recipe asks for ONE of them at most, and only for those of tests\data\VanillaWeapons.ps1: each can be had
#      again and again (made, bought, in chests every world has many of, or a boss's safe drop), never a rare drop;
#   3. it is of the same trade: a bow into a bow, a book into a book, a spear into the shield that stood behind it.
# That it never comes later in the game than the weapon it makes is watched by RecipeLinesSourceSmokeTest.

$repoRoot = Split-Path -Parent $PSScriptRoot
. (Join-Path $PSScriptRoot "data\VanillaWeapons.ps1")

$families = @{
    # weapon of the mod -> what it asks for, by who uses it; before the Wall / after it
    Swordsman    = @{ Before = @("CorruptorsRipper", "MoltenGutripper", "Thornrender"); After = @("HallowedBloodletter", "ChlorophyteHemoblade", "CrimsonRequiem", "Exsanguinator") }
    Fighter      = @{ Before = @("ThornfistGauntlets"); After = @("HallowedKnuckles", "PlaguebringerFists", "LuminiteKnuckles") }
    Guardian     = @{ Before = @("GlacialShield", "HolyShield"); After = @("MythrilBulwark", "HallowedBulwark", "PlaguebringerWall", "LuminiteBarrier") }
    Elementalist = @{ Before = @("MagmaTome"); After = @("PhoenixStaff", "GlacialScepter", "StormOrb", "HeartOfGaia") }
    Infinity     = @{ Before = @("StarlitWand", "WellspringTome"); After = @("ArcaneSiphon", "RecursionScepter", "CodexOfTheInfinite") }
    Cursed       = @{ Before = @("ForbiddenTome", "AbyssalCodex"); After = @("TomeOfTheAbyss", "NecronomiconOfEternia") }
    Archer       = @{ Before = @("CorruptHunter", "CrimsonHunter", "MoltenLongbow", "FalconBow"); After = @("MythrilPrecisionBow", "ChlorophyteSniperBow", "CelestialHorizon", "EternalHorizon") }
    Gunslinger   = @{ Before = @("TwinDerringer", "Chatterbox", "HellfireRepeater"); After = @("MythrilRipper", "Autoloader", "TwinVortexSMG", "VortexRipper") }
    Energy       = @{ Before = @("CoilPistol", "ExperimentalPhotonRifle"); After = @("PlasmaShotgun", "NovaCannon", "SingularityRifle") }
    Whips        = @{ Before = @("ThornLash"); After = @("BeastcallerWhip", "FeralLash") }
    Legion       = @{ Before = @("ConstructCore"); After = @("FusionMatrix", "SentinelBeacon", "SingularityCore") }
    Drones       = @{ Before = @("RepeaterDroneKit"); After = @() }
}
$trade = @{
    Fighter = "ThornChakram|Pwnhammer|ChlorophyteWarhammer|SolarEruption"; Guardian = "IceBlade|Spear|Halberd|Gungnir|Partisan|DayBreak"
    Archer = "Bow|Repeater|MoltenFury|Shotbow|Stormbow|Phantasm"; Whips = "Whip"; Legion = "Staff"
}

$groups = Get-Content -Raw (Join-Path $repoRoot "Content\Systems\EterniaRecipeGroups.cs")
$asks = @{}
foreach ($file in (Get-ChildItem (Join-Path $repoRoot "Content\Items\Weapons") -Recurse -Filter *.cs)) {
    $text = [IO.File]::ReadAllText($file.FullName)
    foreach ($recipe in [regex]::Matches($text, '(?s)CreateRecipe\(.*?\.Register\(\)')) {
        $of = @([regex]::Matches($recipe.Value, 'AddIngredient\(ItemID\.(\w+)|AddRecipeGroup\("(\w+)"') | ForEach-Object { $_.Groups[1].Value + $_.Groups[2].Value } | Where-Object { $vanillaWeapons.ContainsKey($_) })
        if ($of.Count -gt 1) { throw "$($file.BaseName) asks for $($of.Count) weapons of Terraria ($($of -join ', ')): one is enough." }
        if ($of.Count) { $asks[$file.BaseName] = $of[0] }
    }
}

$listed = @()
foreach ($family in $families.Keys) {
    foreach ($when in @("Before", "After")) {
        if ($family -ne "Drones" -and -not $families[$family][$when].Count) { throw "The $family has no weapon made from one of Terraria's ($when the Wall of Flesh)." }
        foreach ($weapon in $families[$family][$when]) {
            $listed += $weapon
            if (-not $asks.ContainsKey($weapon)) { throw "$weapon ($family) should be made from a weapon of Terraria." }
            $hard = $vanillaWeapons[$asks[$weapon]].Stage -ge 4
            if ($when -eq "Before" -and $hard) { throw "$weapon is made before the Wall of Flesh and asks for $($asks[$weapon]), which comes after it." }
            if ($trade.ContainsKey($family) -and $asks[$weapon] -notmatch $trade[$family]) { throw "$weapon ($family) asks for $($asks[$weapon]), which is not of its trade." }
        }
    }
}
foreach ($weapon in $asks.Keys) { if ($listed -notcontains $weapon) { throw "$weapon asks for $($asks[$weapon]) and is in no family of this test." } }

foreach ($name in $vanillaWeapons.Keys) {
    if ($asks.Values -notcontains $name) { throw "$name is in tests\data\VanillaWeapons.ps1 and no recipe asks for it." }
    if ($name -like "Eternia*" -and $groups -notmatch "Either\(`"$name`"") { throw "The recipe group $name is not registered in EterniaRecipeGroups." }
}

Write-Host "Vanilla weapon recipes source smoke test passed ($($asks.Count) weapons, $($vanillaWeapons.Count) of Terraria)."

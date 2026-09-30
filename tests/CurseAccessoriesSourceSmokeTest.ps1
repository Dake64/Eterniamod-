$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$curseRoot = Join-Path $repoRoot "Content\Items\Accessories\Curses"

$weak = Get-Content -Raw (Join-Path $curseRoot "WeakCurse.cs")
$blood = Get-Content -Raw (Join-Path $curseRoot "BloodCurse.cs")

if ($weak -notmatch "class WeakCurse : (ModItem|MageAccessory)") {
    throw "WeakCurse should remain a real ModItem accessory."
}

if ($blood -notmatch "class BloodCurse : (ModItem|MageAccessory)") {
    throw "BloodCurse should be a real ModItem accessory, not an empty placeholder class."
}

# A curse accessory is Corruption and a curse, nothing else (2026-09-30; the owner: "los
# accesorios te daran corrupcion, solo que aparte de corrupcion te daran efectos negativos").
foreach ($pair in @(
    @{Name="WeakCurse"; Content=$weak; Corruption="20"},
    @{Name="BloodCurse"; Content=$blood; Corruption="45"})) {
    # (Mage accessories since 2026-09-24: SetAccessoryDefaults sets Item.accessory.)
    if ($pair.Content -notmatch "Item\.accessory\s*=\s*true" -and $pair.Content -notmatch "SetAccessoryDefaults\(") {
        throw "$($pair.Name) should be an accessory."
    }

    if ($pair.Content -notmatch "UpdateAccessory") {
        throw "$($pair.Name) should apply its curse in UpdateAccessory."
    }

    if ($pair.Content -notmatch "BaseCorruption\s*\+=\s*$($pair.Corruption)") {
        throw "$($pair.Name) should add $($pair.Corruption) base corruption."
    }

    if ($pair.Content -notmatch "AddRecipes\(") {
        throw "$($pair.Name) should be craftable."
    }
}

# Their curses go through the CursedMagePlayer hooks, which bind a Cursed Mage alone.
if ($blood -notmatch "CurseLife\s*\+=\s*20") {
    throw "BloodCurse should have a clear life tradeoff for its stronger corruption (CurseLife)."
}

if ($weak -notmatch "CurseDefense\s*\+=\s*2") {
    throw "WeakCurse's curse is two points of defense (CurseDefense)."
}

foreach ($pair in @(@{Name="WeakCurse"; Content=$weak}, @{Name="BloodCurse"; Content=$blood})) {
    if ($pair.Content -match "player\.(statLifeMax2|statDefense|GetDamage|moveSpeed)|AccEnergyDiscount|AccCurseDamage") {
        throw "$($pair.Name) gives Corruption and a curse through the Cursed Mage's hooks, nothing else and nothing ungated."
    }
}

if ($blood -notmatch "ItemID\.Vertebrae" -or
    $blood -notmatch "ItemID\.FallenStar") {
    throw "BloodCurse recipe should use crimson/cursed materials and Fallen Stars."
}

Write-Host "Curse accessories source smoke test passed."

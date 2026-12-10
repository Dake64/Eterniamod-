$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$armorDir = Join-Path $repoRoot "Content\Items\Armor"

function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    return Get-Content -Raw $path
}

# --- Base --------------------------------------------------------------------

$base = Read-File (Join-Path $armorDir "EterniaArmor.cs")

if ($base -notmatch "abstract class EterniaArmor\s*:\s*ModItem" -or
    $base -notmatch "Item\.defense") {
    throw "EterniaArmor should be the armour base."
}

foreach ($classBase in @("WarriorArmor", "MageArmor", "RangerArmor", "SummonerArmor")) {
    if ($base -notmatch "abstract class $classBase\s*:\s*EterniaArmor") {
        throw "$classBase should extend EterniaArmor."
    }
}

# --- Every set: 3 pieces, real equip slots, a set bonus ----------------------
# Each set lives in ONE file so the bonus sits next to the pieces it belongs to.

$sets = @{
    # set file            = @(head, body, legs)
    "SteelboundSet"     = @("SteelboundHelm", "SteelboundChest", "SteelboundGreaves")
    "EmberweaveSet"     = @("EmberweaveHood", "EmberweaveRobe", "EmberweaveLeggings")
    "RitualistSet"      = @("RitualistHood", "RitualistRobe", "RitualistLeggings")
    "HuntersGarbSet"    = @("HuntersGarbHood", "HuntersGarbChest", "HuntersGarbLeggings")
    "PackmasterSet"     = @("PackmasterHood", "PackmasterChest", "PackmasterLeggings")
    "IronchainSet"      = @("IronchainHelm", "IronchainChest", "IronchainGreaves")
    "TitanfistSet"      = @("TitanfistHelm", "TitanfistChest", "TitanfistGreaves")
    "HemocarnageSet"    = @("HemocarnageHelm", "HemocarnageChest", "HemocarnageGreaves")
    "GorewroughtSet"    = @("GorewroughtHelm", "GorewroughtChest", "GorewroughtGreaves")
    "CarnifexSet"       = @("CarnifexHood", "CarnifexPlate", "CarnifexGreaves")
    "AegisBulwarkSet"   = @("AegisBulwarkHelm", "AegisBulwarkChest", "AegisBulwarkGreaves")
    "AttunerSet"        = @("AttunerWrap", "AttunerMantle", "AttunerLeggings")
    "PrismaticSet"      = @("PrismaticHood", "PrismaticRobe", "PrismaticLeggings")
    "QuintessenceSet"   = @("QuintessenceCrown", "QuintessenceRobe", "QuintessenceLeggings")
    "HexbinderSet"      = @("HexbinderHat", "HexbinderRobe", "HexbinderLeggings")
    "BlightweaveSet"    = @("BlightweaveHood", "BlightweaveRobe", "BlightweaveLeggings")
    "RuinswornSet"      = @("RuinswornHood", "RuinswornRobe", "RuinswornLeggings")
    "LichRegaliaSet"    = @("LichRegaliaHood", "LichRegaliaRobe", "LichRegaliaLeggings")
    "ReactorSuitSet"    = @("ReactorSuitHelm", "ReactorSuitChest", "ReactorSuitGreaves")
    "CoilwrightSet"     = @("CoilwrightGoggles", "CoilwrightHarness", "CoilwrightBoots")
    "FusionExoSet"      = @("FusionExoHelm", "FusionExoPlate", "FusionExoGreaves")
    "StalkerSet"        = @("StalkerCap", "StalkerJerkin", "StalkerLeggings")
    "HawkeyeGarbSet"    = @("HawkeyeGarbHood", "HawkeyeGarbChest", "HawkeyeGarbLeggings")
    "SunhawkSet"        = @("SunhawkHelm", "SunhawkCuirass", "SunhawkGreaves")
    "DuelistSet"        = @("DuelistTricorne", "DuelistCoat", "DuelistBoots")
    "GunslingerRigSet"  = @("GunslingerRigHelm", "GunslingerRigChest", "GunslingerRigGreaves")
    "MarshalSet"        = @("MarshalHat", "MarshalDuster", "MarshalSpurs")
    "WildstalkerSet"    = @("WildstalkerHood", "WildstalkerCoat", "WildstalkerBoots")
    "AlphahideSet"      = @("AlphahideHood", "AlphahideChest", "AlphahideGreaves")
    "PrimevalSet"       = @("PrimevalSkull", "PrimevalPlate", "PrimevalGreaves")
    "SalvagerSet"       = @("SalvagerMask", "SalvagerRig", "SalvagerBoots")
    "ExoframeSet"       = @("ExoframeHelm", "ExoframeChest", "ExoframeGreaves")
    "DreadnoughtSet"    = @("DreadnoughtHelm", "DreadnoughtChassis", "DreadnoughtGreaves")
    "HeraldSet"         = @("HeraldCap", "HeraldMantle", "HeraldBoots")
    "LegionRegaliaSet"  = @("LegionRegaliaHood", "LegionRegaliaChest", "LegionRegaliaLeggings")
    "AscendantSet"      = @("AscendantCrown", "AscendantRobe", "AscendantLeggings")
}

foreach ($setName in $sets.Keys) {
    $src = Read-File (Join-Path $armorDir "$setName.cs")
    $pieces = $sets[$setName]

    foreach ($piece in $pieces) {
        if ($src -notmatch "class $piece\s*:\s*(Warrior|Mage|Ranger|Summoner)Armor") {
            throw "$setName should contain the piece '$piece'."
        }
    }

    # Every piece needs a real equip slot or the mod will not even load. What changed: the
    # HELMETS now have Eternia's own art, so they take their own equip slot through
    # EquipLoader instead of borrowing a vanilla one. Body and legs still have no art, so
    # they keep borrowing a vanilla look.
    #
    # (ArmorEquipTextureSourceSmokeTest is what guarantees the helms' declared textures
    # actually exist -- a declared path with no file is what would break loading.)
    if ($src -notmatch "Item\.headSlot\s*=\s*(ArmorIDs\.|EquipLoader\.GetEquipSlot)") {
        throw "$setName must set headSlot, either to its own equip slot or a vanilla ArmorIDs one."
    }

    foreach ($slot in @("bodySlot", "legSlot")) {
        if ($src -notmatch "Item\.$slot\s*=\s*(ArmorIDs\.|EquipLoader\.GetEquipSlot)") {
            throw "$setName must set $slot to an equip slot."
        }
    }

    # The head piece carries the set bonus.
    if ($src -notmatch "IsArmorSet" -or $src -notmatch "UpdateArmorSet" -or
        $src -notmatch "player\.setBonus\s*=") {
        throw "$setName needs a set bonus (IsArmorSet + UpdateArmorSet + setBonus text)."
    }

    if ($src -notmatch "AddRecipes") {
        throw "$setName should be craftable."
    }
}

# --- The point of the SET BONUS: it bends the subclass's signature mechanic ---
# (Armour reuses the very same Acc* hooks the accessories drive, so the two compose.)

$setMechanics = @{
    "SteelboundSet"    = "AccBonusMaxCombo"        # Warrior  -- Combo
    "HuntersGarbSet"   = "AccFocusRegenMult"       # Ranger   -- Concentration (works pre-promotion)
    "IronchainSet"     = "AccHurtComboKeep"        # Fighter  -- the chain holds
    "TitanfistSet"     = "AccRemateDamageMult"     # Fighter  -- the finisher
    "HemocarnageSet"   = "AccTrailGainMult"        # Swordsman -- Crimson Trail (economy)
    "GorewroughtSet"   = "AccBleedingTargetDamage" # Swordsman -- the wound
    "CarnifexSet"      = "AccExecutionKillRefund"  # Swordsman -- the execution itself
    "AegisBulwarkSet"  = "AccAuraDamage"           # Escudero -- the aura
    "AttunerSet"       = "AccLinkGain"           # Elementalist -- the charge
    "PrismaticSet"     = "AccMasteryGain"          # Elementalist -- the mastery
    "QuintessenceSet"  = "AccInfusionPower"       # Elementalist -- the infusion
    "RitualistSet"     = "AccEnergyRegen"          # the Cursed path before the Wall -- the Energy
    "HexbinderSet"     = "AccRegrowSpeed"          # Cursed Mage -- the climb back after a Burst
    "BlightweaveSet"   = "BaseCorruption"          # Cursed Mage -- Corruption
    "RuinswornSet"     = "AccBurstPower"           # Cursed Mage -- the Burst's power
    "LichRegaliaSet"   = "AccReserveMult"          # Necromancer -- Reserved Life
    "CoilwrightSet"    = "AccStoreKeep"            # Energy Gunner -- the cycle (2026-12-05)
    "ReactorSuitSet"   = "AccDischargePower"       # Energy Gunner -- the Discharge (it was the old Temperature's AccHeatPerShotMult)
    "FusionExoSet"     = "AccRedLineDrop"          # Energy Gunner -- the red line
    "StalkerSet"       = "AccPreyFocusMult"        # Archer   -- the prey
    "HawkeyeGarbSet"   = "AccEyeRestCut"           # Archer   -- the rhythm (it was the bar and the Perfect Shot, ungated, until 2026-10-02)
    "SunhawkSet"       = "AccEyeKeep"              # Archer   -- the Hawk's Eye
    "DuelistSet"       = "AccRadiusMult"           # Gunslinger -- the sight
    "GunslingerRigSet" = "AccScarMult"             # Gunslinger -- the rhythm
    "MarshalSet"       = "AccCalledDamage"         # Gunslinger -- the called shot
    "WildstalkerSet"   = "AccPreyFill"             # Beast Tamer -- the blood (D-053, step 7)
    "AlphahideSet"     = "AccCreatureLife"         # Beast Tamer -- the pack standing (it was Ferocity and the form, any Summoner's, until 2026-12-08)
    "PrimevalSet"      = "AccFormBonusTicks"       # Beast Tamer -- the PRIMAL FORM
    "SalvagerSet"      = "AccMagnetMult"           # Tech Summoner -- the scrap (D-054, step 6)
    "ExoframeSet"      = "AccSuitBonusTicks"       # Tech Summoner -- the suit (it was scrap and plates, any Summoner's, until 2026-12-10)
    "DreadnoughtSet"   = "AccSuitDamage"           # Tech Summoner -- the arsenal
    "HeraldSet"        = "AccMarkedBonus"          # Advanced Summoner -- the bar (D-052, step 3)
    "LegionRegaliaSet" = "AccAscensionBonusTicks"  # Advanced Summoner -- the Ascension
    "AscendantSet"     = "AccAscensionArmorPen"    # Advanced Summoner -- the army
}

foreach ($setName in $setMechanics.Keys) {
    $src = Read-File (Join-Path $armorDir "$setName.cs")

    if ($src -notmatch [regex]::Escape($setMechanics[$setName])) {
        throw "$setName's set bonus should bend its mechanic via '$($setMechanics[$setName])'."
    }
}

Write-Host "Armor source smoke test passed."

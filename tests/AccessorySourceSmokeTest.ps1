$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$accDir = Join-Path $repoRoot "Content\Items\Accessories"
$playerDir = Join-Path $repoRoot "Content\Players"

function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    return Get-Content -Raw $path
}

# --- Base --------------------------------------------------------------------

$base = Read-File (Join-Path $accDir "EterniaAccessory.cs")

if ($base -notmatch "abstract class EterniaAccessory\s*:\s*ModItem" -or
    $base -notmatch "Item\.accessory\s*=\s*true") {
    throw "EterniaAccessory should be the accessory base."
}

foreach ($classBase in @("WarriorAccessory", "MageAccessory", "RangerAccessory", "SummonerAccessory")) {
    if ($base -notmatch "abstract class $classBase\s*:\s*EterniaAccessory") {
        throw "$classBase should extend EterniaAccessory."
    }
}

# --- Every accessory is a real accessory and is CRAFTED ----------------------
# ...except a boss's own piece (D-070, 2026-12-18): Prototype-01's forms each drop one, and that is
# the only way to get it. It must then really drop from that boss.

$bossDrops = @{
    "ChainboundPauldron" = "Content\NPCs\Bosses\Prototype01.cs"
    "CrownShard"         = "Content\NPCs\Bosses\Prototype01.cs"
    "Chainstring"        = "Content\NPCs\Bosses\Prototype01.cs"
    "Whipclaw"           = "Content\NPCs\Bosses\Prototype01.cs"
}

$accessories = Get-ChildItem -Path $accDir -Filter *.cs |
    Where-Object { $_.Name -ne "EterniaAccessory.cs" }

if ($accessories.Count -lt 40) {
    throw "Expected a broad accessory roster (40+); found $($accessories.Count)."
}

foreach ($acc in $accessories) {
    $src = Get-Content -Raw $acc.FullName
    $name = [System.IO.Path]::GetFileNameWithoutExtension($acc.Name)

    if ($src -notmatch "class $name\s*:\s*(Warrior|Mage|Ranger|Summoner)Accessory") {
        throw "$name should extend one of the class accessory bases."
    }

    if ($src -notmatch "UpdateAccessory") {
        throw "$name should do something when equipped (UpdateAccessory)."
    }

    if ($bossDrops.ContainsKey($name)) {
        $boss = Read-File (Join-Path $repoRoot $bossDrops[$name])
        if ($boss -notmatch "ItemType<$name>") { throw "$name is a boss's piece, but $($bossDrops[$name]) never drops it." }
        continue
    }

    if ($src -notmatch "AddRecipes") {
        throw "$name should be craftable."
    }
}

# --- The point of these: they bend each subclass's SIGNATURE MECHANIC ---------
# Each pairing below is (accessory, the mechanic hook it must drive).

$mechanicHooks = @{
    # Ranger
    "CoolantRig"         = "AccHeatPerShotMult"
    "HeatSinkArray"      = "AccStoreKeep"
    "RefractoryPlating"  = "AccBurnMult"
    "ArcCondenser"       = "AccDischargePower"
    "ReactorCovenant"    = "AccDischargePower"
    "HuntersLens"        = "AccFocusRegenMult"
    "FalconEye"          = "AccPerfectDamage"
    "SteadyNerve"        = "AccFocusLossMult"
    "HuntmastersScope"   = "AccEyeRestCut"
    "HuntCovenant"       = "AccPreyBonus"
    "RecoilDamper"       = "AccRadiusMult"
    "HotStreakRig"       = "AccScarMult"
    "DeadEyeRegulator"   = "AccRestCut"
    # Summoner
    "AlphasFang"         = "AccFerocityGainMult"
    "BeastlordsCollar"   = "AccCreatureLife"
    "PrimalTotem"        = "AccFrenzyDamage"
    "WildheartMantle"    = "AccRestCutTicks"
    "WildCovenant"       = "AccFormBonusTicks"
    "CapacitorBank"      = "AccScrapGainMult"
    "FusionCapacitor"    = "AccSuitBonusTicks"
    "ReactivePlating"    = "AccPlateBonus"
    "AssemblyCore"       = "AccRestCutTicks"
    "MachineCovenant"    = "AccSuitDamage"
    "CommandersSigil"    = "AccCommandRateMult"
    "LegionStandard"     = "AccEchoShare"
    "OverclockGovernor"  = "AccAscensionBonusTicks"
    "WarlordsBanner"     = "AccRestCutTicks"
    "HostCovenant"       = "AccAscensionDamage"
    # Warrior
    "BrawlersWraps"      = "AccBonusMaxCombo"
    "ChainBreaker"       = "AccBonusMaxCombo"
    "EndlessRhythm"      = "AccBonusComboDuration"
    "BloodletterBand"    = "AccTrailGainMult"
    "HemophageSigil"     = "AccTrailGainMult"
    "CrimsonChalice"     = "AccTrailGainMult"
    "BulwarkCharm"       = "AccAuraRadius"
    "AegisCore"          = "AccAuraDamage"
    "ResonatingWard"     = "AccAuraPulseMult"
    "Wardstone"          = "AccGuardGainMult"
    "AdamantCovenant"    = "AccRetaliationMult"
    # Mage
    "AttunementCharm"    = "AccLinkGain"
    "ElementalPrism"     = "AccMasteryGain"
    "PrimalConvergence"  = "AccSurgeBonusTicks"
    "ElementalNexus"     = "AccInfusionDuration"
    "PrimordialCovenant" = "AccInfusionPower"
    "CursedTalisman"     = "BaseCorruption"
    # the curse family is Corruption and a curse, nothing else (2026-09-30)
    "PactSeal"           = "CurseHealing"
    "BlightedHeart"      = "CurseLife"
    "Ruinstone"          = "BaseCorruption"
    "RuinCovenant"       = "BaseCorruption"
    "BonePhylactery"     = "AccReserveMult"
    "SoulConduit"        = "AccManaDrainMult"
    "LichsSigil"         = "AccManaDrainMult"
}

foreach ($acc in $mechanicHooks.Keys) {
    $src = Read-File (Join-Path $accDir "$acc.cs")

    if ($src -notmatch [regex]::Escape($mechanicHooks[$acc])) {
        throw "$acc should bend its subclass mechanic via '$($mechanicHooks[$acc])'."
    }
}

# --- The hooks must exist on the players, and RESET every frame ---------------
# (If they were not reset, an accessory's effect would stack up forever.)

$playerHooks = @{
    "EnergyShooterPlayer"    = @("AccHeatPerShotMult", "AccCoolRateMult", "AccBurnMult", "AccDischargePower", "AccReadyDrop", "AccStoreKeep", "AccRedLineDrop", "AccOverloadBonus")
    "ArcherPlayer"           = @("AccFocusRegenMult", "AccPerfectDamage", "AccFocusLossMult", "AccEyeBonusTicks", "AccPreyBonus", "AccPreyFocusMult", "AccEyeRestCut", "AccEyeKeep")
    "GunslingerPlayer"       = @("AccEffectMult", "AccEffectBonusTicks", "AccScarMult", "AccRestCut", "AccRadiusMult", "AccShatterBonus", "AccCrippleBonus", "AccExposeBonus", "AccCalledDamage", "AccCalledMult")
    "BeastTamerPlayer"       = @("AccFerocityGainMult", "AccFerocityDecayMult", "AccFrenzyDamage")
    "TechSummonerPlayer"     = @("AccScrapGainMult", "AccPlateBonus", "AccSuitBonusTicks", "AccRestCutTicks", "AccSuitDamage")
    "AdvancedSummonerPlayer" = @("AccCommandRateMult", "AccEchoShare", "AccAscensionBonusTicks", "AccMarkedBonus", "AccAscensionArmorPen", "AccRestCutTicks", "AccAscensionDamage")
    "FighterPlayer"          = @("AccBonusMaxCombo", "AccBonusComboDuration", "AccHurtComboKeep")
    "FighterSkillPlayer"     = @("AccRemateDamageMult", "AccRemateRefundFraction", "AccRemateRadiusBonus")
    "CrimsonTrailPlayer"     = @("AccTrailGainMult")
    "WarriorBleedPlayer"     = @("AccBleedingTargetDamage", "AccBleedDurationBonus")
    "SwordsmanSkillPlayer"   = @("AccExecutionDamageMult", "AccExecutionKillRefund")
    "GuardianPlayer"         = @("AccAuraDamage", "AccAuraRadius", "AccAuraPulseMult", "AccGuardGainMult", "AccBastionDurationMult", "AccRetaliationMult", "AccRetaliationRadiusMult")
    "ElementalistPlayer"     = @("AccMasteryGain", "AccSurgeBonusTicks", "AccLinkGain", "AccLinkRegen", "AccInfusionPower", "AccInfusionDuration", "AccLinkKeep")
    "NecromancerPlayer"      = @("AccReserveMult", "AccManaDrainMult")
    "CursedMagePlayer"       = @("AccRegrowSpeed", "AccEnergyRegen", "AccBurstPower", "AccBurstDuration", "AccBurstRefund", "AccCollapseHeadroom", "CurseSpeed", "CurseHealing", "CurseLife", "CurseDefense")
}

foreach ($p in $playerHooks.Keys) {
    $src = Read-File (Join-Path $playerDir "$p.cs")

    $reset = [regex]::Match(
        $src,
        "public override void ResetEffects\(\)[\s\S]*?\n        \}",
        [System.Text.RegularExpressions.RegexOptions]::Singleline).Value

    if ([string]::IsNullOrEmpty($reset)) {
        throw "$p needs a ResetEffects to clear its accessory hooks each frame."
    }

    foreach ($hook in $playerHooks[$p]) {
        if ($src -notmatch "public (float|int|bool) $hook") {
            throw "$p should expose the accessory hook '$hook'."
        }

        if ($reset -notmatch [regex]::Escape($hook)) {
            throw "$p.ResetEffects must reset '$hook' -- otherwise the accessory stacks forever."
        }
    }
}

# The Cursed Mage's corruption hook already existed; it must still be cleared.
$cursed = Read-File (Join-Path $playerDir "CursedMagePlayer.cs")
if ($cursed -notmatch "BaseCorruption\s*=\s*0") {
    throw "CursedMagePlayer must reset BaseCorruption each frame (curse accessories re-add it)."
}

# Hemophage Sigil nerf (owner, 2026-09-12: "NERFéalo"). Trail multipliers stack by
# multiplication -- Hemocarnage x1.6, Chalice x1.35, Bulwark x1.3 -- and at x1.6 the Sigil
# pushed the set past x4.5, refilling the gauge in seconds. x1.35 and +5% melee now.
$sigil = Get-Content -Raw (Join-Path $accDir "HemophageSigil.cs")
if ($sigil -notmatch 'AccTrailGainMult \*= 1\.35f;' -or $sigil -notmatch 'GetDamage\(DamageClass\.Melee\) \+= 0\.05f;') {
    throw "HemophageSigil should multiply Trail gain by 1.35 and add 5% melee (nerfed from 1.60 / 8% on 2026-09-12)."
}

Write-Host "Accessory source smoke test passed."

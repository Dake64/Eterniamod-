$ErrorActionPreference = "Stop"

# THE ENERGY GUNNER'S HEAT, wired (2026-12-05, D-051; docs/energy-gunner-discharge.md). Until then
# this test pinned the old Temperature -- +10%/+20% damage and +10 crit for sitting at 40-70% and
# 70-99% heat, a thermostat with no decision in it. The owner's redesign: the heat is SPENT. Every
# shot stores its damage in the heat; the class skill (the DISCHARGE) lets all of it out as a ray;
# holding the heat gives fire rate only; at 100% the weapon still overheats, burns and locks. The
# numbers are pinned by EnergyDischargeRulesSmokeTest; this pins that the game uses them.

$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-Src($rel) {
    $p = Join-Path $repoRoot $rel
    if (-not (Test-Path $p)) { throw "Missing expected file: $rel" }
    return Get-Content -Raw $p
}

function Body($src, $name) {
    return [regex]::Match($src, "(override|public|private) [^\n]*\b$name\([\s\S]+?\n        \}", 'Singleline').Value
}

$player = Read-Src "Content\Players\EnergyShooterPlayer.cs"
$global = Read-Src "Content\Globals\EnergyGunnerGlobalProjectile.cs"
$ray = Read-Src "Content\Projectiles\Ranger\EnergyDischarge.cs"
$hud = Read-Src "Content\UI\EnergyHeatUI.cs"
$tierPlayer = Read-Src "Content\Players\MechanicTierPlayer.cs"

# --- The heat and what it holds -----------------------------------------------------------------

foreach ($member in @("public float Heat", "public bool Overheated", "float MaxHeat", "float HeatPercent", "int Zone",
    "public float StoredDamage", "public int DischargeTicks", "bool DischargeReady", "bool AtRedLine", "int NextDischarge")) {
    if ($player -notmatch [regex]::Escape($member)) { throw "EnergyShooterPlayer should expose '$member'." }
}

# The zones come from the rules (40% hot, 70% critical): they only set the fire rate now.
if ($player -notmatch "HeatPercent >= EnergyDischargeRules\.CriticalPercent \? 2" -or
    $player -notmatch "HeatPercent >= EnergyDischargeRules\.HotPercent \? 1") {
    throw "Zone should read its thresholds from EnergyDischargeRules."
}

$canUse = Body $player "CanUseItem"
if ($canUse -notmatch "HeatPerShot" -or $canUse -notmatch "Heat \+=") { throw "Firing an energy weapon should add its own HeatPerShot." }
if ($canUse -notmatch "StoredDamage \+= Player\.GetWeaponDamage\(item\) \* System\.Math\.Max\(1, energy\.BoltsPerShot\)") {
    throw "Every shot should store its damage in the heat, every bolt of it (BoltsPerShot)."
}
if ($canUse -notmatch "Player\.whoAmI != Main\.myPlayer") { throw "Only the owner builds heat (a remote copy never decides)." }
# Step 6 (tools\sim_energy_discharge.ps1): the guns fire through the ray -- the Discharge's cost is
# the heat (the owner's rule 3); the wait made a fast gun pay twice.
if ($canUse -match "DischargeTicks > 0") { throw "The gunner's weapons fire through the ray since step 6; CanUseItem must not wait for it." }
if ($canUse -notmatch "if \(Overheated\)\s*\{\s*return false;") { throw "CanUseItem should block firing while Overheated." }
if ($canUse -notmatch "Heat >= MaxHeat" -or $canUse -notmatch "Overheat\(\)") { throw "Reaching MaxHeat should trigger Overheat()." }

# What the heat stored cools with it.
if ((Body $player "PostUpdate") -notmatch "StoredAfterCooling") { throw "As the heat cools, what it stored should cool with it (EnergyDischargeRules.StoredAfterCooling)." }

# --- The overheat: lock, burn, then learn to vent ------------------------------------------------

$overheat = Body $player "Overheat"
foreach ($need in @("Overheated = true", "Player\.Hurt\(", "BuffID\.OnFire")) {
    if ($overheat -notmatch $need) { throw "Overheat() should still lock, hurt and burn ($need missing)." }
}
if ($player -notmatch "EnergyDischargeRules\.ReleaseFor\(tier, emergencyVent\)" -or $player -notmatch "EnergyDischargeRules\.Seizes\(tier\)") {
    throw "An overheated weapon should free itself where the rules say (30% / 60%; from the Moon Lord it vents to 40% and never locks; Emergency Vent sooner)."
}
if ($overheat -notmatch "EnergyDischargeRules\.BurnFor\(refractoryLining, AccBurnMult\)") { throw "The overheat's burn should come from the rules (30; Refractory Lining 20; the gear's AccBurnMult halves it)." }

# --- HOLDING the heat gives little: no damage, no crit, fire rate only (D-018) ------------------

if ((Body $player "ModifyWeaponDamage") -match "Zone\s*==\s*[12]") { throw "The zones must not give damage any more: the damage is in the Discharge." }
if ($player -match "crit\s*\+=\s*10f") { throw "The critical zone must not give +10 crit any more." }
if ((Body $player "UseSpeedMultiplier") -notmatch "EnergyDischargeRules\.FireRateBonus\(HeatPercent") { throw "The zones should give fire rate only, from EnergyDischargeRules.FireRateBonus." }

# --- THE KEY: the Discharge ---------------------------------------------------------------------

if ($player -notmatch "EterniaKeybinds\.SkillKey\.JustPressed\)\s*\{\s*TryDischarge\(\);") { throw "The class skill key should Discharge." }
$try = Body $player "TryDischarge"
if ($try -notmatch "if \(!DischargeReady\)" -or $try -notmatch "FireDischarge\(forcedOverload: false\)") { throw "TryDischarge should check DischargeReady, then fire." }
# The ray itself is fired by FireDischarge (the key, or MELTDOWN at 100% heat).
$fire = Body $player "FireDischarge"
foreach ($need in @("EnergyDischargeRules\.Total\(StoredDamage", "EnergyDischargeRules\.IsOverload\(", "EnergyDischargeRules\.RayTicksFor\(",
    "ModContent\.ProjectileType<EnergyDischarge>\(\)", "EnergyDischargeRules\.PerStrike\(total\);", "Heat = afterglow \?", "StoredDamage = 0f;", "DischargeTicks = rayTicks;")) {
    if ($fire -notmatch $need) { throw "FireDischarge should spend all the heat on the ray ($need missing)." }
}
if ($fire -notmatch "AccDischargePower") { throw "The Discharge should read the gear's AccDischargePower." }
if ($player -notmatch "AccDischargePower = 0f;") { throw "AccDischargePower should reset every frame like the other hooks." }
if ($tierPlayer -notmatch "GetModPlayer<EnergyShooterPlayer>\(\)\.AccDischargePower \+= power;") { throw "Plantera and the Moon Lord should make the Discharge pay more (MechanicTierPlayer)." }

# --- The ray --------------------------------------------------------------------------------------

if (-not (Test-Path (Join-Path $repoRoot "Content\Projectiles\Ranger\EnergyDischarge.png"))) { throw "The ray has no sprite (tools/gen_bolts.ps1 draws it)." }
foreach ($need in @("Collision\.CheckAABBvLineCollision", "usesLocalNPCImmunity = true", "localNPCHitCooldown = EnergyDischargeRules\.HitTicks",
    "ShouldUpdatePosition\(\) => false", "Collision\.LaserScan", "Main\.projFrames\[Type\]", "DrawScreenCheckFluff",
    "EnergyDischargeRules\.ScorchTicks", "EnergyDischargeRules\.ScorchShare", "PunchCameraModifier")) {
    if ($ray -notmatch $need) { throw "EnergyDischarge is missing '$need'." }
}
# Only the owner reads the cursor; everyone else is told by netUpdate.
if ($ray -notmatch "Sweeps && Projectile\.owner == Main\.myPlayer" -or $ray -notmatch "Projectile\.netUpdate = true") {
    throw "The Moon Lord's sweep should be turned by the owner and synced."
}
if ($ray -notmatch "if \(Main\.dedServ\)\s*\{\s*return;") { throw "The ray's effects are visual: never on a dedicated server." }

# --- The bar ------------------------------------------------------------------------------------

# The marks sit where THIS player's Discharge is ready and where THIS player's red line is (the
# Capacitor and Red Zone nodes move them), and the label says what the next Discharge would pay.
foreach ($need in @("energyPlayer\.ReadyPercent", "energyPlayer\.RedLine", "NextDischarge", "AtRedLine", "DischargeReady", "DrawMark\(")) {
    if ($hud -notmatch $need) { throw "The heat bar should show the Discharge ($need missing)." }
}
if ($player -notmatch "private float readyBase = EnergyDischargeRules\.ReadyPercent;" -or
    $player -notmatch "private float redLineBase = EnergyDischargeRules\.RedLinePercent;") {
    throw "Without the nodes, the marks should sit at the rules' 30% and 90%."
}
# ...less what the armour takes off, never past the rules' floors (step 3).
if ($player -notmatch "public float ReadyPercent => EnergyDischargeRules\.ReadyFor\(readyBase, AccReadyDrop\);" -or
    $player -notmatch "public float RedLine => EnergyDischargeRules\.RedLineFor\(redLineBase, AccRedLineDrop\);") {
    throw "The marks should move with the armour (Coilwright, the Fusion Exo), through the rules' floors."
}

# --- The armour ladder (step 3): the cycle, the Discharge, the red line ------------------------
# Each set's bonus is the Energy Gunner's only (it gates), rides the player's Acc* hooks, and says
# on its card what the hooks do.
$armorDir = "Content\Items\Armor"
$ladder = @(
    @{ Set = "CoilwrightSet"; Card = 'The Discharge is ready with 10% less heat, and as your heat cools, what it stored cools half as fast'
       Code = @('energy\.AccReadyDrop \+= 10f;', 'energy\.AccStoreKeep \+= 0\.5f;') },
    @{ Set = "ReactorSuitSet"; Card = 'Your energy shots heat 15% less, so more of them fit in the heat, and the Discharge pays 20% more'
       Code = @('energy\.AccHeatPerShotMult \*= 0\.85f;', 'energy\.AccDischargePower \+= 0\.20f;') },
    @{ Set = "FusionExoSet"; Card = 'The red line starts 10% lower, and an OVERLOAD multiplies by 0.25 more'
       Code = @('energy\.AccRedLineDrop \+= 10f;', 'energy\.AccOverloadBonus \+= 0\.25f;') })
foreach ($rung in $ladder) {
    $src = Read-Src "$armorDir\$($rung.Set).cs"
    if ($src -notmatch [regex]::Escape("`"$($rung.Card)`"")) { throw "$($rung.Set)'s card no longer says '$($rung.Card)'." }
    if ($src -notmatch 'if \(!energy\.IsActiveEnergyGunner\(\)\)\s*\{\s*return;') { throw "$($rung.Set)'s bonus is the Energy Gunner's only: it must gate." }
    foreach ($c in $rung.Code) { if ($src -notmatch $c) { throw "$($rung.Set) promises '$($rung.Card)' but does not set it ($c)." } }
}
# The player reads every hook the ladder writes, and resets it every frame.
foreach ($hook in @("AccReadyDrop", "AccStoreKeep", "AccRedLineDrop", "AccOverloadBonus")) {
    if ($player -notmatch "$hook = 0f;") { throw "EnergyShooterPlayer should reset $hook every frame." }
}
if (([regex]::Matches($player, 'StoredAfterCooling\(StoredDamage, before, Heat, AccStoreKeep\)')).Count -ne 2) { throw "Both coolings (the vent and the Moon Lord's overheat) should keep what Coilwright holds." }
if ($player -notmatch 'private float overloadMult => coilMult \+ AccOverloadBonus;') { throw "The Fusion Exo's Overload bonus should add to what an Overload multiplies by." }

# --- The old tree is gone (step 2 rebuilt the branch: tests/EnergyBranchSourceSmokeTest.ps1) ------

foreach ($node in @("Reactor Core", "Energy Core", "Ion Surge", "Fusion Cannon", "Overload", "Particle Beam", "Plasma Reactor", "Overcharge")) {
    if ($player -match "HasEnergy\(`"$node`"\)") { throw "Retired Energy node '$node' should do nothing any more." }
}
if ($player -match "ConductorsOfPlasma" -or $global -match "ConductorsOfPlasma") { throw "The old tree's Plasma Conductors are retired." }

# --- Only real energy weapons heat ---------------------------------------------------------------

$rangerDir = Join-Path $repoRoot "Content\Items\Weapons\Ranger"
$marker = Read-Src "Content\Items\Weapons\Ranger\IEnergyWeapon.cs"
$energyBase = Read-Src "Content\Items\Weapons\Ranger\EnergyWeapon.cs"

if ($player -notmatch "item\.ModItem\s+is\s*[\r\n]?\s*Content\.Items\.Weapons\.Ranger\.IEnergyWeapon") { throw "IsEnergyWeapon should test for the IEnergyWeapon marker." }
if ($energyBase -notmatch "EnergyWeapon\s*:\s*ModItem\s*,\s*IEnergyWeapon") { throw "EnergyWeapon base should implement IEnergyWeapon." }
if ($marker -notmatch "float\s+HeatPerShot" -or $marker -notmatch "int\s+BoltsPerShot") { throw "IEnergyWeapon should declare HeatPerShot and BoltsPerShot." }
if ($energyBase -notmatch "public int BoltsPerShot => ShotCount;") { throw "EnergyWeapon should report its ShotCount as BoltsPerShot (a shotgun stores every pellet)." }

$heatOverrides = ([regex]::Matches(
    (Get-ChildItem -Path $rangerDir -Filter *.cs | Get-Content -Raw | Out-String),
    "override\s+float\s+HeatPerShot")).Count
if ($heatOverrides -lt 20) { throw "Expected the full energy arsenal to each define HeatPerShot (found $heatOverrides)." }

foreach ($proto in @(
    "CoilPistol", "SparkCarbine", "ElectromagneticRifle", "ExperimentalPlasmaShotgun",
    "TeslaRepeater", "PulseLauncher", "UnstablePlasmaCannon", "ExperimentalPhotonRifle",
    "RailgunPrototype")) {
    $protoSrc = Read-Src "Content\Items\Weapons\Ranger\$proto.cs"
    # Check the class declaration, not comments -- prototypes explain they are NOT energy weapons.
    if ($protoSrc -match "class\s+$proto\s*:[^\{]*IEnergyWeapon") { throw "Prototype '$proto' must NOT implement IEnergyWeapon (no heat pre-Hardmode)." }
}

# --- Global projectile: Lingering Charge's shots look charged -----------------------------------

if ($global -notmatch "EntitySource_ItemUse" -or $global -notmatch "EnergyShooterPlayer\.IsEnergyWeapon\(use\.Item\)") { throw "Only shots from an energy weapon should look charged." }
if ($global -notmatch "\.ChargedShots\)" -or $global -notmatch "scale \*= 1\.25f") { throw "In Lingering Charge's window, energy shots should leave the gun bigger." }
if ($global -match "penetrate\s*\+=" -or $global -match "BuffID\.OnFire") { throw "The old Plasma Conductors (pierce, burn) are retired." }

Write-Host "Energy Gunner heat source smoke test passed."

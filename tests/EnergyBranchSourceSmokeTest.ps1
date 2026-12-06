$ErrorActionPreference = "Stop"

# THE ENERGY BRANCH, written to the keystone (2026-12-05, the Energy Gunner pass, step 2 of D-051;
# docs/energy-gunner-discharge.md, section 4). It was eight nodes about the old Temperature, eleven
# generated path nodes and OVERCHARGED CORE (a flat +22% ranged damage / -12% ranged crit). Now:
# nineteen nodes, each a plain Ranger bonus AND one turn of the Discharge for the Energy Gunner,
# and MELTDOWN at the top. This test checks that every card does what it says, that the numbers it
# quotes are the rules', and that a save holding the old nodes gets its points back.

$repoRoot = Split-Path -Parent $PSScriptRoot
$c = Join-Path $repoRoot "Content"
function Read-Src($rel) {
    $path = Join-Path $c $rel
    if (!(Test-Path $path)) { throw "Missing Content\$rel." }
    Get-Content -Raw $path
}
function Need($text, $pattern, $why) { if ($text -notmatch $pattern) { throw $why } }

$registry = Read-Src "Passives\PassiveRegistry.cs"
$stats = Read-Src "Players\EterniaStatsPlayer.cs"
$player = Read-Src "Players\EnergyShooterPlayer.cs"
$ray = Read-Src "Projectiles\Ranger\EnergyDischarge.cs"
$global = Read-Src "Globals\EnergyGunnerGlobalProjectile.cs"
$keystones = Read-Src "Players\KeystonePlayer.cs"
$rules = Read-Src "Progression\EnergyDischargeRules.cs"

# --- Nineteen nodes, one chain, the costs of the other written branches -------------------------
$energy = [regex]::Matches($registry, 'new PassiveNode\(\s*"([^"]+)",\s*"((?:[^"\\]|\\.)*)",\s*(\d+),\s*"Energy",\s*\d+,\s*"([^"]*)"')
$names = @($energy | ForEach-Object { $_.Groups[1].Value })
$costs = @($energy | ForEach-Object { [int]$_.Groups[3].Value })
$expected = @("Heat Sink", "Capacitor", "Focused Lens", "Thermal Feedback", "Overclock", "Refractory Lining", "Expanded Core",
    "Scorch", "Afterglow", "Long Exposure", "Chain Reaction", "Red Zone", "Plasma Conduits", "Emergency Vent", "Overload Coil",
    "Lingering Charge", "Burning Ground", "Pressure Valve", "Twin Coils")
if (($names -join ",") -ne ($expected -join ",")) { throw "The Energy branch should be the Discharge's nineteen nodes, in order (found: $($names -join ', '))." }
if (($costs -join ",") -ne "1,1,2,2,3,3,3,4,4,4,5,5,5,6,6,6,7,7,7") { throw "The Energy branch's costs climb like the Bow's and the Gun's." }
for ($i = 0; $i -lt $energy.Count; $i++) {
    $want = if ($i -eq 0) { "" } else { $names[$i - 1] }
    if ($energy[$i].Groups[4].Value -ne $want) { throw "'$($names[$i])' should need '$want' (one chain to the keystone)." }
    if ($energy[$i].Groups[2].Value -notmatch ' - Energy Gunner: ') { throw "'$($names[$i])' must say its plain bonus AND what it does for the Energy Gunner." }
}

# --- The plain Ranger bonus: what the card says before the dash, EterniaStatsPlayer gives --------
$plain = @{
    '^\+(\d+)% ranged damage'            = 'Player\.GetDamage\(DamageClass\.Ranged\) \+= 0\.0{0}f;'
    '^\+(\d+)% ranged attack speed'      = 'Player\.GetAttackSpeed\(DamageClass\.Ranged\) \+= 0\.0{0}f;'
    '^\+(\d+)% ranged crit'              = 'Player\.GetCritChance\(DamageClass\.Ranged\) \+= {0}f;'
    '^\+(\d+) defense'                   = 'Player\.statDefense \+= {0};'
    '^\+(\d+) max life'                  = 'Player\.statLifeMax2 \+= {0};'
    '^\+(\d+) ranged armor penetration'  = 'Player\.GetArmorPenetration\(DamageClass\.Ranged\) \+= {0};'
}
foreach ($m in $energy) {
    $node = $m.Groups[1].Value
    $card = $m.Groups[2].Value
    $block = [regex]::Match($stats, 'HasActivePassive\(soulPlayer\.ActiveSoul, "' + [regex]::Escape($node) + '"\)\)\s*\{([^}]*)\}').Groups[1].Value
    if ($block -eq "") { throw "EterniaStatsPlayer should give '$node' its plain Ranger bonus." }
    $found = $false
    foreach ($k in $plain.Keys) {
        $pm = [regex]::Match($card, $k)
        if (!$pm.Success) { continue }
        $n = $pm.Groups[1].Value
        # 10% crit is "10f"; 4% damage is "0.04f" (a two-digit percent would be "0.1Xf": none here).
        $pattern = $plain[$k] -f $n
        if ($k -match 'damage|attack speed' -and $n.Length -gt 1) { $pattern = $plain[$k].Replace('0\.0{0}', '0\.' + $n) }
        if ($block -notmatch $pattern) { throw "'$node' promises '$($pm.Value)' but EterniaStatsPlayer gives: $($block.Trim())" }
        $found = $true
    }
    if (!$found) { throw "'$node''s card opens with a plain bonus this test does not know: '$card'." }
}

# --- Each card's Energy Gunner turn, and the code that does it -----------------------------------
Need $player 'private void ApplyBranch\(\)\s*\{\s*bool on = IsActiveEnergyGunner\(\);' "The nodes turn the Discharge only for the Energy Gunner."
Need $player 'public override void PostUpdateEquips\(\)\s*\{\s*ApplyBranch\(\);' "The branch is read every frame (PostUpdateEquips -> ApplyBranch)."

$cards = @(
    @{ Node = "Heat Sink"; Card = 'your heat waits 1 second more before it starts to cool'
       Code = @(@($player, 'HasEnergy\("Heat Sink"\) \? EnergyDischargeRules\.HeatSinkDelayTicks'), @($player, 'ticksSinceFire > ventDelay')) },
    @{ Node = "Capacitor"; Card = 'the Discharge is ready from 25% heat, not 30%'
       Code = @(@($player, 'HasEnergy\("Capacitor"\) \? EnergyDischargeRules\.CapacitorReadyPercent'), @($player, 'EnergyDischargeRules\.Ready\(HeatPercent, ReadyPercent\)')) },
    @{ Node = "Focused Lens"; Card = 'the Discharge''s ray is a third wider'
       Code = @(@($player, 'HasEnergy\("Focused Lens"\) \? EnergyDischarge\.WideFlag'), @($ray, '\(Flags & WideFlag\) != 0 \? EnergyDischargeRules\.FocusedLensWidth'), @($ray, 'RayWidth \* WidthMult')) },
    @{ Node = "Thermal Feedback"; Card = 'your shots heat 15% more'
       Code = @(@($player, 'HasEnergy\("Thermal Feedback"\) \? EnergyDischargeRules\.ThermalFeedbackHeat'), @($player, 'energy\.HeatThisShot\(Player\) \* heatMult')) },
    @{ Node = "Overclock"; Card = 'the heat quickens your fire from 30%, not 40%'
       Code = @(@($player, 'HasEnergy\("Overclock"\) \? EnergyDischargeRules\.OverclockHotPercent'), @($player, 'FireRateBonus\(HeatPercent, hotFrom\)')) },
    @{ Node = "Refractory Lining"; Card = 'an overheat burns you a third less'
       Code = @(@($player, 'refractoryLining = on && HasEnergy\("Refractory Lining"\)'), @($player, 'EnergyDischargeRules\.BurnFor\(refractoryLining, AccBurnMult\)')) },
    @{ Node = "Expanded Core"; Card = '+20 max heat'
       Code = @(@($player, 'HasEnergy\("Expanded Core"\) \? EnergyDischargeRules\.ExpandedCoreHeat'), @($player, 'MaxHeat => EnergyDischargeRules\.BaseMaxHeat \+ maxHeatBonus')) },
    @{ Node = "Scorch"; Card = 'the Discharge sets what it hits on fire for 4 seconds'
       Code = @(@($player, 'HasEnergy\("Scorch"\) \? EnergyDischarge\.FireFlag'), @($ray, 'if \(Fire\)\s*\{\s*target\.AddBuff\(BuffID\.OnFire, EnergyDischargeRules\.ScorchBurnTicks\);')) },
    @{ Node = "Afterglow"; Card = 'a Discharge leaves your heat at 15%, not 0'
       Code = @(@($player, 'afterglow = on && HasEnergy\("Afterglow"\)'), @($player, 'Heat = afterglow \? MaxHeat \* EnergyDischargeRules\.AfterglowPercent / 100f : 0f;')) },
    @{ Node = "Long Exposure"; Card = 'the Discharge''s ray lasts a third longer, and strikes a third more'
       Code = @(@($player, 'HasEnergy\("Long Exposure"\) \? EnergyDischargeRules\.LongExposureLength'), @($player, 'float lengthMult = rayLengthMult \* \(held\?\.DischargeLengthMult \?\? 1f\);'), @($player, 'EnergyDischargeRules\.RayTicksFor\(tier, lengthMult\)')) },
    @{ Node = "Chain Reaction"; Card = 'every foe the Discharge kills gives you back 10% heat'
       Code = @(@($player, 'chainReaction = on && HasEnergy\("Chain Reaction"\)'), @($player, 'Heat \+ MaxHeat \* EnergyDischargeRules\.ChainReactionHeat'), @($ray, 'if \(target\.life <= 0\)\s*\{[^}]*OnDischargeKill\(\);')) },
    @{ Node = "Red Zone"; Card = 'the red line starts at 85%, not 90% (from Plantera)'
       Code = @(@($player, 'HasEnergy\("Red Zone"\) \? EnergyDischargeRules\.RedZonePercent'), @($player, 'IsOverload\(HeatPercent, MechanicTier\.Current\(\), RedLine\)'), @($player, 'IsOverload\(heatPercent, tier, RedLine\)')) },
    @{ Node = "Plasma Conduits"; Card = 'the Discharge''s ray goes through walls'
       Code = @(@($player, 'HasEnergy\("Plasma Conduits"\) \? EnergyDischarge\.ConduitsFlag'), @($ray, 'if \(Conduits\)\s*\{\s*Length = EnergyDischargeRules\.RayLength;')) },
    @{ Node = "Emergency Vent"; Card = 'an overheat frees your weapon 25% sooner'
       Code = @(@($player, 'emergencyVent = on && HasEnergy\("Emergency Vent"\)'), @($player, 'EnergyDischargeRules\.ReleaseFor\(tier, emergencyVent\)')) },
    @{ Node = "Overload Coil"; Card = 'an OVERLOAD pays x1.75, not x1.5'
       Code = @(@($player, 'HasEnergy\("Overload Coil"\) \? EnergyDischargeRules\.OverloadCoilMult'), @($player, 'EnergyDischargeRules\.Total\(StoredDamage, AccDischargePower, overload, overloadMult\)')) },
    @{ Node = "Lingering Charge"; Card = 'for 3 seconds after the ray, your energy shots hit 15% harder'
       Code = @(@($player, 'lingeringCharge = on && HasEnergy\("Lingering Charge"\)'), @($player, 'ChargedTicks = lingeringCharge \? rayTicks \+ EnergyDischargeRules\.LingeringChargeTicks : 0;'),
                @($player, 'if \(ChargedTicks > 0\)\s*\{\s*damage \+= EnergyDischargeRules\.LingeringChargeDamage;'), @($global, '\.ChargedShots\)')) },
    @{ Node = "Burning Ground"; Card = 'an OVERLOAD''s burning line lasts twice as long and burns twice as hard'
       Code = @(@($player, 'HasEnergy\("Burning Ground"\) \? EnergyDischarge\.BurningGroundFlag'), @($ray, 'ScorchTicks \* \(BurningGround \? EnergyDischargeRules\.BurningGroundMult'),
                @($ray, 'ScorchShare \* \(BurningGround \? EnergyDischargeRules\.BurningGroundMult')) },
    @{ Node = "Pressure Valve"; Card = 'an overheat blasts the foes near you for a tenth of what your heat held'
       Code = @(@($player, 'pressureValve = on && HasEnergy\("Pressure Valve"\)'), @($player, 'if \(pressureValve\)\s*\{\s*PressureBlast\(\);'),
                @($player, 'StoredDamage \* EnergyDischargeRules\.PressureValveShare'), @($player, 'float radius = EnergyDischargeRules\.PressureValveRadius;')) },
    @{ Node = "Twin Coils"; Card = 'the Discharge also fires a thin second ray at another foe near you'
       Code = @(@($player, 'twinCoils = on && HasEnergy\("Twin Coils"\)'), @($player, 'twinCoils && FindTwinTarget\(aim, out Vector2 twinAim\)'),
                @($player, 'perStrike \* EnergyDischargeRules\.TwinCoilsShare'), @($player, '\| EnergyDischarge\.ThinFlag'), @($player, 'EnergyDischargeRules\.TwinCoilsMinAngle')) })
foreach ($pair in $cards) {
    if ($registry -notmatch [regex]::Escape(" - Energy Gunner: " + $pair.Card + '"')) { throw "'$($pair.Node)' no longer promises '$($pair.Card)' on its card." }
    foreach ($code in $pair.Code) {
        if ($code[0] -notmatch $code[1]) { throw "'$($pair.Node)' promises '$($pair.Card)' but the code does not do it ($($code[1]) missing)." }
    }
}
if ($cards.Count -ne $expected.Count) { throw "Every Energy node needs its card checked here." }

# The second ray is a helper, not a second Discharge: thin, it does not sweep, it does not shake.
Need $ray 'private float WidthMult =>\s*\(\(Flags & WideFlag\) != 0 \? EnergyDischargeRules\.FocusedLensWidth : 1f\) \* \(Thin \? 0\.5f : 1f\);' "Twin Coils' ray is half as wide."
Need $player '\(flags & ~EnergyDischarge\.SweepFlag\) \| EnergyDischarge\.ThinFlag' "Twin Coils' ray does not follow the cursor."

# --- The numbers the cards quote ------------------------------------------------------------------
$promised = @{
    HeatSinkDelayTicks = 60; CapacitorReadyPercent = 25; ReadyPercent = 30; ThermalFeedbackHeat = 1.15; OverclockHotPercent = 30; HotPercent = 40
    ExpandedCoreHeat = 20; ScorchBurnTicks = 240; AfterglowPercent = 15; ChainReactionHeat = 0.10; RedZonePercent = 85; RedLinePercent = 90
    EmergencyVentShare = 0.75; OverloadCoilMult = 1.75; OverloadMult = 1.5; LingeringChargeTicks = 180; LingeringChargeDamage = 0.15
    BurningGroundMult = 2; PressureValveShare = 0.10; TwinCoilsShare = 0.40; OverheatBurn = 30 }
foreach ($k in $promised.Keys) {
    $m = [regex]::Match($rules, "public const (?:float|int) $k = ([0-9.]+)f?;")
    if (!$m.Success -or [math]::Abs([double]$m.Groups[1].Value - $promised[$k]) -gt 0.0001) { throw "EnergyDischargeRules.$k must stay $($promised[$k]): a card promises it." }
}
foreach ($third in @("FocusedLensWidth = 4f / 3f", "LongExposureLength = 4f / 3f", "RefractoryLiningBurn = 2f / 3f")) {
    if ($rules -notmatch [regex]::Escape("public const float $third;")) { throw "EnergyDischargeRules: '$third' (a card says 'a third')." }
}

# --- MELTDOWN: the summit is the Discharge's, not a flat trade ----------------------------------
Need $registry '"Energy" => "Meltdown",' "The Energy keystone is MELTDOWN (OVERCHARGED CORE was a flat trade that touched nothing of the class)."
if ($registry -notmatch [regex]::Escape('"Energy" => "KEYSTONE - MELTDOWN: at 100% heat your weapon no longer locks: the heat leaves by itself as a free OVERLOAD (from the Awakening on), its line burning. The overheat still burns you.",')) {
    throw "The keystone's card must say what MELTDOWN does."
}
if ($keystones -match 'case "Energy":\s*Player\.') { throw "MELTDOWN is held by EnergyShooterPlayer, not a flat always-on stat in KeystonePlayer." }
Need $player 'MeltdownNode = PassiveRegistry\.KeystoneName\("Energy"\);' "MELTDOWN is read by the registry's own name (the tree and the effect never disagree)."
Need $player 'meltdown = on && HasEnergy\(MeltdownNode\);' "MELTDOWN is the Energy Gunner's."
Need $player 'if \(meltdown\)\s*\{[^}]*FireDischarge\(forcedOverload: true\);\s*return;\s*\}\s*Overheated = true;' "MELTDOWN: at 100% the heat leaves as a free Overload, and the weapon does not lock."
Need $player 'bool overload = forcedOverload \|\| EnergyDischargeRules\.IsOverload\(' "MELTDOWN's Discharge is always an Overload, even before Plantera."
# ...and the overheat still burns: the burn comes before the keystone's branch.
Need $player 'private void Overheat\(\)\s*\{[\s\S]*?Player\.Hurt\([\s\S]*?if \(meltdown\)' "MELTDOWN does not spare the burn."

# --- A save holding the old branch gets its points back -------------------------------------------
$retired = @{ "Energy Core" = 1; "Plasma Reactor" = 2; "Ion Surge" = 2; "Fusion Cannon" = 3; "Overload" = 3; "Particle Beam" = 3; "Reactor Core" = 4; "Overcharged Core" = 5 }
foreach ($k in $retired.Keys) {
    if ($registry -notmatch [regex]::Escape("[`"$k`"] = $($retired[$k]),")) { throw "A save holding '$k' (bought at $($retired[$k])) must drop it and get its points back (RetiredPassives)." }
    if ($registry -match 'new PassiveNode\(\s*"' + [regex]::Escape($k) + '"') { throw "'$k' is retired: no node may carry its name any more." }
    if ($stats -match 'HasActivePassive\(soulPlayer\.ActiveSoul, "' + [regex]::Escape($k) + '"\)') { throw "'$k' is retired: EterniaStatsPlayer must not read it." }
}
# Overcharge: two branches carried the name; held without Long Burn it was the Energy one.
Need $registry '\["Overcharge"\] = \("Long Burn", 1\),' "A save holding the Energy branch's Overcharge (without Long Burn) must drop it and get its point back."
Need $registry 'new PassiveNode\(\s*"Overcharge",\s*"[^"]*",\s*6,\s*"Infinity"' "Overcharge is the Infinity branch's only now."
Need $stats 'HasActivePassive\(soulPlayer\.ActiveSoul, "Overcharge"\)\)\s*\{\s*Player\.GetDamage\(DamageClass\.Magic\)' "Overcharge's plain bonus is the Infinity one (magic)."

Write-Host "Energy branch source smoke test passed."

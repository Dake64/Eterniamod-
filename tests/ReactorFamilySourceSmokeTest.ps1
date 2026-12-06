$ErrorActionPreference = "Stop"

# THE REACTOR FAMILY (D-051, Energy Gunner step 4, 2026-12-05; the owner: "haz todo el energy
# gunner"): the Energy Gunner's accessories are ONE family with two combined tiers, the mirror of
# the Hunt and the Duel:
#
#   Coolant Rig -+- Heat Sink Array -----+
#                +- Refractory Plating --+- Arc Condenser -+
#   Eternal Sight -----------------------------------------+- Covenant of the Reactor
#
# The Rig is the HEAT (shots heat less, so more stored damage fits), the Array the STORE (what the
# heat stored cools slower), the Plating the RISK (an overheat burns half -- never nothing: a free
# overheat would make filling to 100% the only play). A combined piece gives what its parts gave in
# ONE slot -- the Rig counted once -- plus its own gift (the condenser: the Discharge +15%; the
# covenant: +20% more), and refuses to be equipped next to anything it absorbs. The three covenants
# carry the Eternal Sight, so they refuse each other.
#
# What it replaced: three loose pieces that fed the OLD heat (cooling, the hot zone), the Plating
# shrugging the overheat off entirely, and no combined tier at all.

$repoRoot = Split-Path -Parent $PSScriptRoot
$accDir = Join-Path $repoRoot "Content\Items\Accessories"
function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    Get-Content -Raw $path
}

$family  = Read-File (Join-Path $repoRoot "Content\Items\ReactorFamily.cs")
$rig     = Read-File (Join-Path $accDir "CoolantRig.cs")
$sink    = Read-File (Join-Path $accDir "HeatSinkArray.cs")
$plating = Read-File (Join-Path $accDir "RefractoryPlating.cs")
$cond    = Read-File (Join-Path $accDir "ArcCondenser.cs")
$sight   = Read-File (Join-Path $accDir "EternalSight.cs")
$coven   = Read-File (Join-Path $accDir "ReactorCovenant.cs")
$hunt    = Read-File (Join-Path $accDir "HuntCovenant.cs")
$duel    = Read-File (Join-Path $accDir "DuelCovenant.cs")
$player  = Read-File (Join-Path $repoRoot "Content\Players\EnergyShooterPlayer.cs")
$tonic   = Read-File (Join-Path $repoRoot "Content\Players\MechanicTonicPlayer.cs")

# --- The parts, so the sums below stay sums ---------------------------------------------------------
$rigShare = "energy\.AccHeatPerShotMult \*= 0\.90f;\s*player\.GetCritChance\(DamageClass\.Ranged\) \+= 4f;"
if ($rig -notmatch ("// The rig's own\s*" + $rigShare)) { throw "Coolant Rig: shots heat 10% less, +4% ranged crit." }
foreach ($half in @(@{ N = "HeatSinkArray"; S = $sink }, @{ N = "RefractoryPlating"; S = $plating })) {
    if ($half.S -notmatch ("// The rig's share\s*" + $rigShare)) { throw "$($half.N) gives what the Coolant Rig gave (it absorbs it)." }
}
$sinkOwn    = "energy\.AccStoreKeep \+= 0\.25f;\s*player\.GetCritChance\(DamageClass\.Ranged\) \+= 6f;"
$platingOwn = "energy\.AccBurnMult \*= 0\.5f;\s*player\.statDefense \+= 6;"
if ($sink -notmatch ("// The array's own\s*" + $sinkOwn)) { throw "Heat Sink Array: what the heat stored cools a quarter slower, +6% ranged crit." }
if ($plating -notmatch ("// The plating's own\s*" + $platingOwn)) { throw "Refractory Plating: an overheat burns half, +6 defense." }
if ($plating -match "AccOverheatShield|AccCoolRateMult") { throw "Refractory Plating no longer shrugs the overheat off, nor traps heat (D-051, section 6)." }

# --- The combined pieces give what their parts gave, in one slot, plus their own -------------------
if ($cond -notmatch ("// The rig's share, once\s*" + $rigShare) -or
    $cond -notmatch ("// The array's share\s*" + $sinkOwn) -or
    $cond -notmatch ("// The plating's share\s*" + $platingOwn) -or
    $cond -notmatch "// The condenser's own\s*energy\.AccDischargePower \+= 0\.15f;") {
    throw "The Arc Condenser carries the Rig once, the Array and the Plating, and adds its own: the Discharge +15%."
}
# The Sight's energy share is now the Discharge (it fed the old cooling).
if ($sight -notmatch '// Energy Gunner\s*var energy = player\.GetModPlayer<Players\.EnergyShooterPlayer>\(\);\s*energy\.AccHeatPerShotMult \*= 0\.85f;\s*energy\.AccDischargePower \+= 0\.10f;') {
    throw "The Eternal Sight gives the Energy Gunner shots 15% cooler and the Discharge +10%."
}
foreach ($c in @(@{ N = "HuntCovenant"; S = $hunt }, @{ N = "DuelCovenant"; S = $duel })) {
    if ($c.S -notmatch "// Energy Gunner \(the Sight's share\)\s*var energy = player\.GetModPlayer<EnergyShooterPlayer>\(\);\s*energy\.AccHeatPerShotMult \*= 0\.85f;\s*energy\.AccDischargePower \+= 0\.10f;") {
        throw "$($c.N) copies the Sight's energy share; update both."
    }
}
foreach ($src in @($sight, $hunt, $duel, $coven)) {
    if ($src -match "AccCoolRateMult") { throw "The Sight and the covenants no longer feed the old cooling." }
}
# The covenant: the Condenser's and the Sight's, summed -- x0.90 * x0.85, 0.15 + 0.10, 10 + 8 crit.
if ($sight -notmatch 'archer\.AccFocusRegenMult \*= 1\.30f;' -or $sight -notmatch 'archer\.AccPerfectDamage \+= 0\.15f;' -or
    $sight -notmatch 'gunslinger\.AccRadiusMult \+= 0\.15f;' -or $sight -notmatch 'gunslinger\.AccEffectMult \+= 0\.10f;' -or
    $sight -notmatch 'player\.GetDamage\(DamageClass\.Ranged\) \+= 0\.14f;' -or $sight -notmatch 'player\.GetCritChance\(DamageClass\.Ranged\) \+= 8f;') {
    throw "The Eternal Sight changed; the Covenant of the Reactor copies its share -- update both."
}
foreach ($pin in @(
    'energy\.AccHeatPerShotMult \*= 0\.765f;', 'energy\.AccStoreKeep \+= 0\.25f;', 'energy\.AccBurnMult \*= 0\.5f;', 'energy\.AccDischargePower \+= 0\.25f;',
    'player\.GetDamage\(DamageClass\.Ranged\) \+= 0\.14f;', 'player\.GetCritChance\(DamageClass\.Ranged\) \+= 18f;', 'player\.statDefense \+= 6;',
    'archer\.AccFocusRegenMult \*= 1\.30f;', 'archer\.AccPerfectDamage \+= 0\.15f;', 'gunslinger\.AccRadiusMult \+= 0\.15f;', 'gunslinger\.AccEffectMult \+= 0\.10f;',
    "// The covenant's own\s*energy\.AccDischargePower \+= 0\.20f;")) {
    if ($coven -notmatch $pin) { throw "The Covenant of the Reactor must carry '$pin' (the sum of its parts and the Sight's gifts, plus its own)." }
}

# --- Forged FROM their parts, at their tier -----------------------------------------------------------
if ($rig -notmatch 'ItemID\.Shackle' -or $rig -notmatch 'TileID\.Anvils') { throw "The Coolant Rig is pre-hardmode (a Shackle at an anvil)." }
if ($sink -notmatch 'AddIngredient<CoolantRig>\(1\)' -or $sink -notmatch 'ItemID\.RangerEmblem' -or $sink -notmatch 'TileID\.MythrilAnvil') { throw "The Heat Sink Array is the Rig with a Ranger Emblem, in hardmode." }
if ($plating -notmatch 'AddIngredient<CoolantRig>\(1\)' -or $plating -notmatch 'ItemID\.ObsidianShield' -or $plating -notmatch 'ItemID\.HallowedBar') { throw "The Refractory Plating is the Rig with an Obsidian Shield and Hallowed bars." }
if ($plating -match 'PlasmaCore') { throw "Plasma Cores come from the Martians, long after the Plating's rung." }
if ($cond -notmatch 'AddIngredient<HeatSinkArray>\(1\)' -or $cond -notmatch 'AddIngredient<RefractoryPlating>\(1\)' -or $cond -notmatch 'ItemID\.ShroomiteBar') { throw "The Arc Condenser is forged from the Array and the Plating, after Plantera (Shroomite)." }
if ($coven -notmatch 'AddIngredient<ArcCondenser>\(1\)' -or $coven -notmatch 'AddIngredient<EternalSight>\(1\)' -or $coven -notmatch 'TileID\.LunarCraftingStation') { throw "The Covenant of the Reactor is forged from the Condenser and the Eternal Sight at the Ancient Manipulator." }

# --- Absorption, both directions; the three covenants refuse each other -------------------------------
if ($family -notmatch '!Absorbs\(equipped\.type, incoming\.type\) && !Absorbs\(incoming\.type, equipped\.type\)') { throw "ReactorFamily checks absorption in both directions." }
$absorbs = [regex]::Match($family, "private static bool Absorbs\(int whole, int part\)(.*?)\n        \}", 'Singleline').Groups[1].Value
if ($absorbs -notmatch 'ItemType<HeatSinkArray>\(\) \|\| whole == ModContent\.ItemType<RefractoryPlating>\(\)\)\s*\{\s*return part == ModContent\.ItemType<CoolantRig>\(\);') { throw "The Array and the Plating must absorb the Rig." }
foreach ($part in @("CoolantRig", "HeatSinkArray", "RefractoryPlating")) {
    if ($absorbs -notmatch "whole == ModContent\.ItemType<ArcCondenser>\(\)\)\s*\{[^}]*?ItemType<$part>\(\)") { throw "The Arc Condenser must absorb $part." }
}
foreach ($part in @("CoolantRig", "HeatSinkArray", "RefractoryPlating", "ArcCondenser", "EternalSight", "HuntCovenant", "DuelCovenant")) {
    if ($absorbs -notmatch "whole == ModContent\.ItemType<ReactorCovenant>\(\)\)\s*\{[^}]*?ItemType<$part>\(\)") { throw "The Covenant of the Reactor must refuse $part." }
}
foreach ($member in @(@{ N = "CoolantRig"; S = $rig }, @{ N = "HeatSinkArray"; S = $sink }, @{ N = "RefractoryPlating"; S = $plating }, @{ N = "ArcCondenser"; S = $cond }, @{ N = "ReactorCovenant"; S = $coven }, @{ N = "EternalSight"; S = $sight })) {
    if ($member.S -notmatch 'ReactorFamily\.CanEquipTogether\(equippedItem, incomingItem\)') { throw "$($member.N) must route CanAccessoryBeEquippedWith through ReactorFamily." }
}

# --- The Discharge reads every hook the family pulls -----------------------------------------------
foreach ($pin in @('Heat \+= energy\.HeatThisShot\(Player\) \* heatMult \* AccHeatPerShotMult;', 'StoredAfterCooling\(StoredDamage, before, Heat, AccStoreKeep\)',
                   'EnergyDischargeRules\.BurnFor\(refractoryLining, AccBurnMult\)', 'EnergyDischargeRules\.Total\(StoredDamage, AccDischargePower,',
                   'public float AccBurnMult = 1f;', 'AccBurnMult = 1f;')) {
    if ($player -notmatch $pin) { throw "EnergyShooterPlayer must read every hook the family pulls ('$pin')." }
}
if ($player -match 'AccOverheatShield') { throw "The overheat shield is gone: nothing makes an overheat free (D-051)." }

# --- The Coolant Draught halves the burn too; it no longer shrugs it off -------------------------------
$draught = [regex]::Match($tonic, "CoolantDraughtBuff(.*?)\}", 'Singleline').Groups[1].Value
if ($draught -notmatch 'e\.AccBurnMult \*= 0\.5f;' -or $draught -match 'AccOverheatShield') { throw "The Coolant Draught halves the overheat's burn; it no longer makes it free." }

# --- Their own sprites, from the generator -------------------------------------------------------------
foreach ($name in @("CoolantRig", "HeatSinkArray", "RefractoryPlating", "ArcCondenser", "ReactorCovenant")) {
    if (-not (Test-Path (Join-Path $accDir "$name.png"))) { throw "$name.png is missing; run tools\gen_items.ps1." }
}
$gen = Read-File (Join-Path $repoRoot "tools\gen_items.ps1")
foreach ($rule in @(@{ N = "ArcCondenser"; K = "condenser" }, @{ N = "ReactorCovenant"; K = "reactorseal" })) {
    $line = "elseif (`$n -match '$($rule.N)') { `$k='$($rule.K)' }"
    if ($gen -notmatch [regex]::Escape($line)) { throw "tools\gen_items.ps1 must draw $($rule.N) as its own shape ($($rule.K))." }
    if ($gen.IndexOf($line) -gt $gen.IndexOf("elseif (`$n -match 'Covenant')")) { throw "$($rule.N)'s rule must come before the generic Covenant rule." }
    if ($gen -notmatch "    '$($rule.K)' \{") { throw "tools\gen_items.ps1 has no '$($rule.K)' shape." }
}

# --- The texts say what the code does, and nothing of the old heat -------------------------------------
$hjson = Read-File (Join-Path $repoRoot "en-US.hjson")
foreach ($name in @("CoolantRig", "HeatSinkArray", "RefractoryPlating", "ArcCondenser", "ReactorCovenant")) {
    if ($hjson -notmatch "$name\s*:\s*\{" -and $hjson -notmatch "$name\.DisplayName") { throw "en-US.hjson has no entry for $name." }
}
foreach ($old in @("no longer hurts you at all", "Live in the critical zone", "Ride the hot zone", "a cooler gun for the Energy Gunner", "shrug off one overheat", "overheat shielded")) {
    if ($hjson -match [regex]::Escape($old)) { throw "A reactor text still promises the old heat: '$old'." }
}
if ($hjson -notmatch "Covenant of the Reactor") { throw "The covenant's name is the Covenant of the Reactor." }

Write-Host "Reactor family source smoke test passed."

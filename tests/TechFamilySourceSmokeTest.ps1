$ErrorActionPreference = "Stop"

# THE TECH FAMILY (D-054, Tech Summoner step 7, 2026-12-10; the owner: "si a todo"): the Tech
# Summoner's accessories are ONE family with two combined tiers, the mirror of the Host and the Pack:
#
#   Capacitor Bank -+- Fusion Capacitor -+
#                   +- Reactive Plating -+- Assembly Core -+
#   Eternal Crown ---------------------------------------+- Covenant of the Machine
#
# The Bank is the SCRAP (it fills the bar faster), the Capacitor the SUIT (it lasts longer), the
# Plating the PLATES (they are thicker). A combined piece gives what its parts gave in ONE slot -- the
# Bank counted once -- plus its own gift (the core: the key rests 2 s less after the suit; the
# covenant: the suit's weapon and turrets 10% harder), and refuses to be equipped next to anything it
# absorbs. The three Summoner covenants share the Eternal Crown, so they refuse each other.
#
# What it replaced: three loose pieces -- the Bank (scrap 30%, +3 defense), the Fusion Capacitor (scrap
# 60%, the suit 4 s longer) and the Reactive Plating (+10 defense, 4% reduction, plates 20%) -- the
# last two both forged from the Bank, yet worn beside it, and nothing combined them.

$repoRoot = Split-Path -Parent $PSScriptRoot
$accDir = Join-Path $repoRoot "Content\Items\Accessories"
function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    Get-Content -Raw $path
}

$family = Read-File (Join-Path $repoRoot "Content\Items\TechFamily.cs")
$bank   = Read-File (Join-Path $accDir "CapacitorBank.cs")
$fusion = Read-File (Join-Path $accDir "FusionCapacitor.cs")
$plate  = Read-File (Join-Path $accDir "ReactivePlating.cs")
$core   = Read-File (Join-Path $accDir "AssemblyCore.cs")
$coven  = Read-File (Join-Path $accDir "MachineCovenant.cs")
$crown  = Read-File (Join-Path $accDir "EternalCrown.cs")
$host_  = Read-File (Join-Path $accDir "HostCovenant.cs")
$wild   = Read-File (Join-Path $accDir "WildCovenant.cs")
$player = Read-File (Join-Path $repoRoot "Content\Players\TechSummonerPlayer.cs")
$rules  = Read-File (Join-Path $repoRoot "Content\Tech\AssembleRules.cs")

# --- The parts, so the sums below stay sums ---------------------------------------------------------
$bankShare = "tech\.AccScrapGainMult \*= 1\.30f;\s*player\.GetDamage\(DamageClass\.Summon\) \+= 0\.05f;"
if ($bank -notmatch ("// The bank's own\s*" + $bankShare)) { throw "The Capacitor Bank: scrap 30% faster, +5% summon damage." }
if ($bank -match "statDefense") { throw "The Capacitor Bank's defense went: the family is the scrap, the suit and the plates." }
$fusionOwn = "player\.maxMinions \+= 1;\s*tech\.AccSuitBonusTicks \+= 120;"
$plateOwn  = "player\.maxMinions \+= 1;\s*tech\.AccPlateBonus \+= 0\.10f;"
foreach ($half in @(@{ N = "Fusion Capacitor"; S = $fusion; Own = $fusionOwn; K = "capacitor" }, @{ N = "Reactive Plating"; S = $plate; Own = $plateOwn; K = "plating" })) {
    if ($half.S -notmatch ("// The bank's share\s*" + $bankShare)) { throw "$($half.N) gives what the Capacitor Bank gave (it absorbs it)." }
    if ($half.S -notmatch ("// The $($half.K)'s own\s*" + $half.Own)) { throw "$($half.N) adds a slot and its own turn of the suit (longer, or thicker plates)." }
}
if ($plate -match "statDefense|endurance") { throw "The Reactive Plating is the plates now, not loose defense and damage reduction." }

# --- The combined pieces give what their parts gave, in one slot, plus their own -------------------
if ($core -notmatch ("// The bank's share, once\s*" + $bankShare) -or
    $core -notmatch ("// The capacitor's share\s*" + $fusionOwn) -or
    $core -notmatch ("// The plating's share\s*" + $plateOwn) -or
    $core -notmatch "// The core's own\s*tech\.AccRestCutTicks \+= AssembleRules\.CoreRestCutTicks;") {
    throw "The Assembly Core carries the Bank once, the Capacitor and the Plating, and adds its own: the key rests 2 s less."
}
if ($rules -notmatch 'public const int CoreRestCutTicks = 2 \* 60;') { throw "The core cuts the rest by 2 seconds." }
# The Crown's share (every Summoner's capstone), copied by the covenant.
$crownPins = @('tamer\.AccFerocityGainMult \*= 1\.30f;', 'tamer\.AccFrenzyDamage \+= 0\.12f;', 'tech\.AccScrapGainMult \*= 1\.30f;',
               'tech\.AccPlateBonus \+= 0\.10f;', '\.AccCommandRateMult \*= 1\.30f;', '\.AccEchoShare \+= 0\.05f;',
               'player\.GetDamage\(DamageClass\.Summon\) \+= 0\.14f;', 'player\.maxMinions \+= 2;')
foreach ($pin in $crownPins) {
    if ($crown -notmatch $pin) { throw "The Eternal Crown changed ('$pin'); the Covenant of the Machine copies its share -- update both." }
    if ($coven -notmatch $pin) { throw "The Covenant of the Machine must carry the Crown's '$pin'." }
}
$coreShare = "// The core's share[^\n]*\s*tech\.AccScrapGainMult \*= 1\.30f;\s*player\.GetDamage\(DamageClass\.Summon\) \+= 0\.05f;\s*player\.maxMinions \+= 2;\s*tech\.AccSuitBonusTicks \+= 120;\s*tech\.AccPlateBonus \+= 0\.10f;\s*tech\.AccRestCutTicks \+= AssembleRules\.CoreRestCutTicks;"
if ($coven -notmatch $coreShare) { throw "The Covenant of the Machine carries the Core's whole share." }
if ($coven -notmatch "// The covenant's own\s*tech\.AccSuitDamage \+= 0\.10f;") { throw "The Covenant of the Machine adds its own: the suit's weapon and turrets 10% harder." }

# --- Forged FROM their parts, at their tier -----------------------------------------------------------
if ($bank -notmatch 'AddIngredient<EnergyCrystal>' -or $bank -notmatch 'AddIngredient<DamagedCircuit>' -or $bank -notmatch 'TileID\.Anvils') { throw "The Capacitor Bank is pre-hardmode (energy crystals and damaged circuits at an anvil)." }
if ($fusion -notmatch 'AddIngredient<CapacitorBank>\(1\)' -or $fusion -notmatch 'ItemID\.SummonerEmblem' -or $fusion -notmatch 'TileID\.MythrilAnvil') { throw "The Fusion Capacitor is the Bank with the Summoner Emblem, in hardmode." }
if ($plate -notmatch 'AddIngredient<CapacitorBank>\(1\)' -or $plate -notmatch 'AddIngredient<PlasmaCore>\(\d+\)' -or $plate -notmatch 'TileID\.MythrilAnvil') { throw "The Reactive Plating is the Bank with plasma cores, in hardmode." }
if ($plate -match 'ObsidianShield') { throw "The Reactive Plating no longer eats an Obsidian Shield it does not carry." }
if ($core -notmatch 'AddIngredient<FusionCapacitor>\(1\)' -or $core -notmatch 'AddIngredient<ReactivePlating>\(1\)' -or $core -notmatch 'ItemID\.Ectoplasm') { throw "The Assembly Core is forged from the Capacitor and the Plating, after Plantera (Ectoplasm)." }
if ($coven -notmatch 'AddIngredient<AssemblyCore>\(1\)' -or $coven -notmatch 'AddIngredient<EternalCrown>\(1\)' -or $coven -notmatch 'TileID\.LunarCraftingStation') { throw "The Covenant of the Machine is forged from the Core and the Eternal Crown at the Ancient Manipulator." }

# --- Absorption, both directions; the three covenants refuse each other ------------------------------
if ($family -notmatch '!Absorbs\(equipped\.type, incoming\.type\) && !Absorbs\(incoming\.type, equipped\.type\)') { throw "TechFamily checks absorption in both directions." }
$absorbs = [regex]::Match($family, "private static bool Absorbs\(int whole, int part\)(.*?)\n        \}", 'Singleline').Groups[1].Value
if ($absorbs -notmatch 'ItemType<FusionCapacitor>\(\) \|\| whole == ModContent\.ItemType<ReactivePlating>\(\)\)\s*\{\s*return part == ModContent\.ItemType<CapacitorBank>\(\);') { throw "The Capacitor and the Plating must absorb the Bank." }
foreach ($part in @("CapacitorBank", "FusionCapacitor", "ReactivePlating")) {
    if ($absorbs -notmatch "whole == ModContent\.ItemType<AssemblyCore>\(\)\)\s*\{[^}]*?ItemType<$part>\(\)") { throw "The Assembly Core must absorb $part." }
}
foreach ($part in @("CapacitorBank", "FusionCapacitor", "ReactivePlating", "AssemblyCore", "EternalCrown", "HostCovenant", "WildCovenant")) {
    if ($absorbs -notmatch "whole == ModContent\.ItemType<MachineCovenant>\(\)\)\s*\{[^}]*?ItemType<$part>\(\)") { throw "The Covenant of the Machine must refuse $part." }
}
foreach ($member in @(@{ N = "CapacitorBank"; S = $bank }, @{ N = "FusionCapacitor"; S = $fusion }, @{ N = "ReactivePlating"; S = $plate }, @{ N = "AssemblyCore"; S = $core },
                      @{ N = "MachineCovenant"; S = $coven }, @{ N = "EternalCrown"; S = $crown }, @{ N = "HostCovenant"; S = $host_ }, @{ N = "WildCovenant"; S = $wild })) {
    if ($member.S -notmatch 'TechFamily\.CanEquipTogether\(equippedItem, incomingItem\)') { throw "$($member.N) must route CanAccessoryBeEquippedWith through TechFamily." }
}
foreach ($fam in @("HostFamily", "PackFamily")) {
    if ($coven -notmatch "$fam\.CanEquipTogether\(equippedItem, incomingItem\)") { throw "The Covenant of the Machine must also consult $fam (the three covenants share the Crown)." }
}

# --- The player reads every hook the family pulls ---------------------------------------------------
foreach ($pin in @('AccScrapGainMult \*', 'AccSuitBonusTicks', 'AccPlateBonus', 'AccRestCutTicks', 'AccSuitDamage')) {
    if ($player -notmatch $pin) { throw "TechSummonerPlayer must read every hook the family pulls ('$pin')." }
}
if ($player -notmatch 'restTicks = Math\.Max\(AssembleRules\.MinRestTicks, ') { throw "However much gear cuts it, the key rests at least MinRestTicks after the suit." }

# --- Their own sprites, from the generator -------------------------------------------------------------
foreach ($name in @("CapacitorBank", "FusionCapacitor", "ReactivePlating", "AssemblyCore", "MachineCovenant")) {
    if (-not (Test-Path (Join-Path $accDir "$name.png"))) { throw "$name.png is missing; run tools\gen_items.ps1." }
}
$gen = Read-File (Join-Path $repoRoot "tools\gen_items.ps1")
foreach ($rule in @(@{ N = "AssemblyCore"; K = "dronecore" }, @{ N = "MachineCovenant"; K = "machineseal" })) {
    $line = "elseif (`$n -match '$($rule.N)') { `$k='$($rule.K)' }"
    if ($gen -notmatch [regex]::Escape($line)) { throw "tools\gen_items.ps1 must draw $($rule.N) as its own shape ($($rule.K))." }
    if ($gen -notmatch "    '$($rule.K)' \{") { throw "tools\gen_items.ps1 has no '$($rule.K)' shape." }
}
if ($gen.IndexOf("elseif (`$n -match 'AssemblyCore')") -gt $gen.IndexOf("elseif (`$n -match 'Core|Soul')")) { throw "The Assembly Core's rule must come before the generic Core rule." }
if ($gen.IndexOf("elseif (`$n -match 'MachineCovenant')") -gt $gen.IndexOf("elseif (`$n -match 'Covenant')")) { throw "The Covenant of the Machine's rule must come before the generic Covenant rule." }

# --- The texts say what the code does ---------------------------------------------------------------------
$hjson = Read-File (Join-Path $repoRoot "en-US.hjson")
foreach ($name in @("CapacitorBank", "FusionCapacitor", "ReactivePlating", "AssemblyCore", "MachineCovenant")) {
    if ($hjson -notmatch "$name\s*:\s*\{" -and $hjson -notmatch "$name\.DisplayName") { throw "en-US.hjson has no entry for $name." }
}
foreach ($old in @("+3 defense.", "Scrap fills the bar 60% faster and the suit holds 4 seconds longer", "+10 defense, and the suit's plates are 20% thicker", "or the Covenant of the Wild`n", "or the Covenant of the Host`n")) {
    if ($hjson.Contains($old)) { throw "A tech text still promises the old family: '$($old.Trim())'." }
}
foreach ($new in @("Will not be worn beside the Covenants of the Host, the Wild or the Machine", "or the Covenants of the Wild and the Machine", "or the Covenants of the Host and the Machine",
                   "Tech Summoner: scrap fills the bar 69% faster; the suit lasts 2 seconds longer, its plates are 20% thicker and its weapon and turrets hit 10% harder; after it, the key rests 2 seconds less")) {
    if (-not $hjson.Contains($new)) { throw "en-US.hjson should say: '$new'." }
}

Write-Host "Tech family source smoke test passed."

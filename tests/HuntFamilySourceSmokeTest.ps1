$ErrorActionPreference = "Stop"

# THE HUNT FAMILY (2026-10-02, the Archer pass): the Archer's accessories are ONE family with two
# combined tiers, the mirror of the Well, the Hex and the Element:
#
#   Hunter's Lens -+- Falcon Eye ----+
#                  +- Steady Nerve --+- Huntmaster's Scope -+
#   Eternal Sight ------------------------------------------+- Covenant of the Hunt
#
# The Lens works before any subclass exists (Concentration 25% faster for any Ranger, who learns it
# before the Wall). The Falcon Eye is the HAWK'S EYE's half (a second longer, its Perfect Shots
# harder), the Steady Nerve the PREY's (a blow rattles less, the prey fills more). A combined piece
# gives what its parts gave in ONE slot -- the Lens counted once -- plus its own gift (the scope:
# the key rests a second less; the covenant: the prey takes more), and refuses to be equipped next
# to anything it absorbs.
#
# What it replaced: four loose pieces, all drawn as the same magnifier. The Lens could be worn
# beside the Falcon Eye and the Steady Nerve it was forged into, counted twice, and nothing in the
# family touched the Hawk's Eye's length, the prey or the key's rest.

$repoRoot = Split-Path -Parent $PSScriptRoot
$accDir = Join-Path $repoRoot "Content\Items\Accessories"
function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    Get-Content -Raw $path
}

$family = Read-File (Join-Path $repoRoot "Content\Items\HuntFamily.cs")
$lens   = Read-File (Join-Path $accDir "HuntersLens.cs")
$falcon = Read-File (Join-Path $accDir "FalconEye.cs")
$nerve  = Read-File (Join-Path $accDir "SteadyNerve.cs")
$scope  = Read-File (Join-Path $accDir "HuntmastersScope.cs")
$sight  = Read-File (Join-Path $accDir "EternalSight.cs")
$coven  = Read-File (Join-Path $accDir "HuntCovenant.cs")
$player = Read-File (Join-Path $repoRoot "Content\Players\ArcherPlayer.cs")
$arrows = Read-File (Join-Path $repoRoot "Content\Globals\ArcherGlobalProjectile.cs")

# --- The parts, so the sums below stay sums ------------------------------------------------------------
if ($lens -notmatch "player\.GetModPlayer<ArcherPlayer>\(\)\.AccFocusRegenMult \*= 1\.25f;\s*player\.GetCritChance\(DamageClass\.Ranged\) \+= 4f;") {
    throw "Hunter's Lens: Concentration 25% faster and +4% ranged crit, for any Ranger."
}
$lensShare = "archer\.AccFocusRegenMult \*= 1\.25f;\s*player\.GetCritChance\(DamageClass\.Ranged\) \+= 4f;"
foreach ($half in @(@{ N = "FalconEye"; S = $falcon }, @{ N = "SteadyNerve"; S = $nerve })) {
    if ($half.S -notmatch ("// The Lens's share\s*" + $lensShare)) { throw "$($half.N) gives what the Lens gave (it absorbs it)." }
}
$falconOwn = "player\.GetDamage\(DamageClass\.Ranged\) \+= 0\.06f;\s*archer\.AccEyeBonusTicks \+= 60;\s*archer\.AccPerfectDamage \+= 0\.15f;"
$nerveOwn = "player\.GetDamage\(DamageClass\.Ranged\) \+= 0\.04f;\s*player\.statDefense \+= 5;\s*archer\.AccFocusLossMult \*= 0\.35f;\s*archer\.AccPreyFocusMult \+= 0\.25f;"
if ($falcon -notmatch ("// The Falcon Eye's own\s*" + $falconOwn)) { throw "Falcon Eye (the Hawk's Eye): +6% ranged damage, the eye a second longer, its Perfect Shots 15% harder." }
if ($nerve -notmatch ("// The Nerve's own\s*" + $nerveOwn)) { throw "Steady Nerve (the prey): +4% ranged damage and 5 defense, a blow rattling 65% less, the prey filling a quarter more." }

# --- The combined pieces give what their parts gave, in one slot, plus their own -----------------------
if ($scope -notmatch ("// The Lens's share, once\s*" + $lensShare) -or
    $scope -notmatch ("// The Falcon Eye's share\s*" + $falconOwn) -or
    $scope -notmatch ("// The Nerve's share\s*" + $nerveOwn) -or
    $scope -notmatch "// The scope's own\s*archer\.AccEyeRestCut \+= 60;") {
    throw "The Huntmaster's Scope carries the Lens once, the Falcon Eye and the Nerve, and adds its own: the key rests a second less."
}
# The covenant: the Scope's and the Sight's, summed -- x1.25 * x1.30, 0.15 + 0.15, 10% + 14%, 4 + 8.
foreach ($pin in @(
    'archer\.AccFocusRegenMult \*= 1\.625f;',
    'archer\.AccPerfectDamage \+= 0\.30f;',
    'archer\.AccEyeBonusTicks \+= 60;',
    'archer\.AccFocusLossMult \*= 0\.35f;',
    'archer\.AccPreyFocusMult \+= 0\.25f;',
    'archer\.AccEyeRestCut \+= 60;',
    'player\.GetDamage\(DamageClass\.Ranged\) \+= 0\.24f;',
    'player\.GetCritChance\(DamageClass\.Ranged\) \+= 12f;',
    'player\.statDefense \+= 5;',
    '// Energy Gunner \(the Sight''s share\)\s*var energy = player\.GetModPlayer<EnergyShooterPlayer>\(\);\s*energy\.AccHeatPerShotMult \*= 0\.85f;\s*energy\.AccDischargePower \+= 0\.10f;',
    '// Gunslinger \(the Sight''s share\)\s*var gunslinger = player\.GetModPlayer<GunslingerPlayer>\(\);\s*gunslinger\.AccRadiusMult \+= 0\.15f;\s*gunslinger\.AccEffectMult \+= 0\.10f;',
    "// The covenant's own\s*archer\.AccPreyBonus \+= 0\.10f;")) {
    if ($coven -notmatch $pin) { throw "The Covenant of the Hunt must carry '$pin' (the sum of its parts, plus its own)." }
}
# The Sight's own numbers, so the Covenant's copy of them stays a copy.
if ($sight -notmatch 'archer\.AccFocusRegenMult \*= 1\.30f;' -or $sight -notmatch 'archer\.AccPerfectDamage \+= 0\.15f;' -or
    $sight -notmatch 'energy\.AccHeatPerShotMult \*= 0\.85f;' -or $sight -notmatch 'energy\.AccDischargePower \+= 0\.10f;' -or
    $sight -notmatch 'gunslinger\.AccRadiusMult \+= 0\.15f;' -or $sight -notmatch 'gunslinger\.AccEffectMult \+= 0\.10f;' -or
    $sight -notmatch 'player\.GetDamage\(DamageClass\.Ranged\) \+= 0\.14f;' -or $sight -notmatch 'player\.GetCritChance\(DamageClass\.Ranged\) \+= 8f;') {
    throw "The Eternal Sight changed; the Covenant of the Hunt copies its share -- update both."
}

# --- Forged FROM their parts, at their tier ---------------------------------------------------------------
if ($lens -notmatch 'ItemID\.Aglet' -or $lens -notmatch 'TileID\.Anvils') { throw "The Hunter's Lens is pre-hardmode (an Aglet, leather and feathers at an anvil)." }
if ($falcon -notmatch 'AddIngredient<HuntersLens>\(1\)' -or $falcon -notmatch 'ItemID\.RangerEmblem') { throw "The Falcon Eye is the Lens set with a Ranger Emblem." }
if ($nerve -notmatch 'AddIngredient<HuntersLens>\(1\)' -or $nerve -notmatch 'ItemID\.CrossNecklace') { throw "The Steady Nerve is the Lens strapped with a Cross Necklace." }
if ($scope -notmatch 'AddIngredient<FalconEye>\(1\)' -or $scope -notmatch 'AddIngredient<SteadyNerve>\(1\)' -or $scope -notmatch 'ItemID\.ShroomiteBar') { throw "The Huntmaster's Scope is forged from the Falcon Eye and the Steady Nerve, after Plantera (Shroomite)." }
if ($coven -notmatch 'AddIngredient<HuntmastersScope>\(1\)' -or $coven -notmatch 'AddIngredient<EternalSight>\(1\)' -or $coven -notmatch 'TileID\.LunarCraftingStation') { throw "The Covenant of the Hunt is forged from the Scope and the Eternal Sight at the Ancient Manipulator." }

# --- Absorption, both directions --------------------------------------------------------------------------
if ($family -notmatch '!Absorbs\(equipped\.type, incoming\.type\) && !Absorbs\(incoming\.type, equipped\.type\)') { throw "HuntFamily checks absorption in both directions." }
$absorbs = [regex]::Match($family, "private static bool Absorbs\(int whole, int part\)(.*?)\n        \}", 'Singleline').Groups[1].Value
if ($absorbs -notmatch 'ItemType<FalconEye>\(\) \|\| whole == ModContent\.ItemType<SteadyNerve>\(\)\)\s*\{\s*return part == ModContent\.ItemType<HuntersLens>\(\);') { throw "The Falcon Eye and the Steady Nerve must absorb the Lens." }
foreach ($part in @("HuntersLens", "FalconEye", "SteadyNerve")) {
    if ($absorbs -notmatch "whole == ModContent\.ItemType<HuntmastersScope>\(\)\)\s*\{[^}]*?ItemType<$part>\(\)") { throw "The Huntmaster's Scope must absorb $part." }
}
foreach ($part in @("HuntersLens", "FalconEye", "SteadyNerve", "HuntmastersScope", "EternalSight")) {
    if ($absorbs -notmatch "whole == ModContent\.ItemType<HuntCovenant>\(\)\)\s*\{[^}]*?ItemType<$part>\(\)") { throw "The Covenant of the Hunt must refuse $part (it carries it)." }
}
foreach ($member in @(@{ N = "HuntersLens"; S = $lens }, @{ N = "FalconEye"; S = $falcon }, @{ N = "SteadyNerve"; S = $nerve }, @{ N = "HuntmastersScope"; S = $scope }, @{ N = "HuntCovenant"; S = $coven }, @{ N = "EternalSight"; S = $sight })) {
    if ($member.S -notmatch 'HuntFamily\.CanEquipTogether\(equippedItem, incomingItem\)') { throw "$($member.N) must route CanAccessoryBeEquippedWith through HuntFamily." }
}

# --- The hunt reads every hook the family pulls ------------------------------------------------------------
foreach ($pin in @('\* AccFocusRegenMult', 'ArcherHunt\.HurtLoss \* AccFocusLossMult', 'ArcherHunt\.EyeTicksFor\(AccEyeBonusTicks\)', '\+ AccPerfectDamage',
                   '\* AccPreyFocusMult', 'rest - AccEyeRestCut', 'AddFocus\(AccEyeKeep\)')) {
    if ($player -notmatch $pin) { throw "ArcherPlayer must read every hook the family pulls ('$pin')." }
}
if ($arrows -notmatch 'ArcherHunt\.PreyBonus \+ archer\.AccPreyBonus') { throw "The arrows must read AccPreyBonus (the covenant's own)." }

# --- Their own sprites, from the generator: they were four copies of the Lens's magnifier ------------------
foreach ($name in @("HuntersLens", "FalconEye", "SteadyNerve", "HuntmastersScope", "HuntCovenant")) {
    if (-not (Test-Path (Join-Path $accDir "$name.png"))) { throw "$name.png is missing; run tools\gen_items.ps1." }
}
$gen = Read-File (Join-Path $repoRoot "tools\gen_items.ps1")
foreach ($rule in @(@{ N = "FalconEye"; K = "falconeye" }, @{ N = "SteadyNerve"; K = "bracer" }, @{ N = "HuntmastersScope"; K = "scope" }, @{ N = "HuntCovenant"; K = "hawkseal" })) {
    $line = "elseif (`$n -match '$($rule.N)') { `$k='$($rule.K)' }"
    if ($gen -notmatch [regex]::Escape($line)) { throw "tools\gen_items.ps1 must draw $($rule.N) as its own shape ($($rule.K))." }
    if ($gen.IndexOf($line) -gt $gen.IndexOf("elseif (`$n -match 'Lens|Eye|Sight|Nerve')") -or $gen.IndexOf($line) -gt $gen.IndexOf("elseif (`$n -match 'Covenant')")) {
        throw "$($rule.N)'s shape rule must come before the generic Lens and Covenant rules, or it is drawn as the Lens's magnifier or a pendant."
    }
    if ($gen -notmatch "    '$($rule.K)' \{") { throw "tools\gen_items.ps1 has no '$($rule.K)' shape." }
}

$hjson = Read-File (Join-Path $repoRoot "en-US.hjson")
foreach ($name in @("HuntersLens", "FalconEye", "SteadyNerve", "HuntmastersScope", "HuntCovenant")) {
    if ($hjson -notmatch "$name\s*:\s*\{" -and $hjson -notmatch "$name\.DisplayName") { throw "en-US.hjson has no entry for $name." }
}
if ($hjson -match "Perfect Shots hit 25% harder, and the bar fills 40% faster|The survivalist's Archer") { throw "A hunt tooltip still promises the old family." }

Write-Host "Hunt family source smoke test passed."

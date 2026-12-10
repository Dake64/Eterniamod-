$ErrorActionPreference = "Stop"

# THE PACK FAMILY (D-053, Beast Tamer step 7, 2026-12-08; the owner: "haz todo el beast tamer"): the
# Beast Tamer's accessories are ONE family with two combined tiers, the mirror of the Host:
#
#   Alpha's Fang -+- Beastlord's Collar -+
#                 +- Primal Totem -------+- Wildheart Mantle -+
#   Eternal Crown -------------------------------------------+- Covenant of the Wild
#
# The Fang is the BLOOD (Ferocity fills faster), the Collar the PACK (the creatures' life), the Totem
# the FORM (it hits harder). A combined piece gives what its parts gave in ONE slot -- the Fang counted
# once -- plus its own gift (the mantle: the key rests 2 s less after the form; the covenant: the form
# lasts 2 s longer), and refuses to be equipped next to anything it absorbs. The two covenants share
# the Eternal Crown, so they refuse each other.
#
# What it replaced: three loose pieces -- the Fang (Ferocity 30%), the Collar (Ferocity 55% and half
# the drain) and the Totem (the form 25% harder), all three on the same bar, and nothing combined them.

$repoRoot = Split-Path -Parent $PSScriptRoot
$accDir = Join-Path $repoRoot "Content\Items\Accessories"
function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    Get-Content -Raw $path
}

$family = Read-File (Join-Path $repoRoot "Content\Items\PackFamily.cs")
$fang   = Read-File (Join-Path $accDir "AlphasFang.cs")
$collar = Read-File (Join-Path $accDir "BeastlordsCollar.cs")
$totem  = Read-File (Join-Path $accDir "PrimalTotem.cs")
$mantle = Read-File (Join-Path $accDir "WildheartMantle.cs")
$coven  = Read-File (Join-Path $accDir "WildCovenant.cs")
$crown  = Read-File (Join-Path $accDir "EternalCrown.cs")
$host_  = Read-File (Join-Path $accDir "HostCovenant.cs")
$player = Read-File (Join-Path $repoRoot "Content\Players\BeastTamerPlayer.cs")
$rules  = Read-File (Join-Path $repoRoot "Content\Taming\PrimalFormRules.cs")

# --- The parts, so the sums below stay sums ---------------------------------------------------------
$fangShare = "tamer\.AccFerocityGainMult \*= 1\.30f;\s*player\.GetDamage\(DamageClass\.Summon\) \+= 0\.05f;"
if ($fang -notmatch ("// The fang's own\s*" + $fangShare)) { throw "Alpha's Fang: Ferocity 30% faster, +5% summon damage." }
$collarOwn = "player\.maxMinions \+= 1;\s*tamer\.AccCreatureLife \+= 0\.10f;"
$totemOwn  = "player\.maxMinions \+= 1;\s*tamer\.AccFrenzyDamage \+= 0\.10f;"
foreach ($half in @(@{ N = "Beastlord's Collar"; S = $collar; Own = $collarOwn; K = "collar" }, @{ N = "Primal Totem"; S = $totem; Own = $totemOwn; K = "totem" })) {
    if ($half.S -notmatch ("// The fang's share\s*" + $fangShare)) { throw "$($half.N) gives what the Alpha's Fang gave (it absorbs it)." }
    if ($half.S -notmatch ("// The $($half.K)'s own\s*" + $half.Own)) { throw "$($half.N) adds a slot and its own turn of the hunt (the pack's life, or the form's bite)." }
}
if ($collar -match "AccFerocityDecayMult") { throw "The Collar no longer slows the drain: that is Lingering Rage's, in the branch (D-019)." }

# --- The combined pieces give what their parts gave, in one slot, plus their own -------------------
if ($mantle -notmatch ("// The fang's share, once\s*" + $fangShare) -or
    $mantle -notmatch ("// The collar's share\s*" + $collarOwn) -or
    $mantle -notmatch ("// The totem's share\s*" + $totemOwn) -or
    $mantle -notmatch "// The mantle's own\s*tamer\.AccRestCutTicks \+= PrimalFormRules\.MantleRestCutTicks;") {
    throw "The Wildheart Mantle carries the Fang once, the Collar and the Totem, and adds its own: the key rests 2 s less."
}
if ($rules -notmatch 'public const int MantleRestCutTicks = 120;') { throw "The mantle cuts the rest by 2 seconds (120 ticks)." }
# The Crown's share (every Summoner's capstone), copied by the covenant.
$crownPins = @('tamer\.AccFerocityGainMult \*= 1\.30f;', 'tamer\.AccFrenzyDamage \+= 0\.12f;', 'tech\.AccScrapGainMult \*= 1\.30f;',
               'tech\.AccPlateBonus \+= 0\.10f;', '\.AccCommandRateMult \*= 1\.30f;', '\.AccEchoShare \+= 0\.05f;',
               'player\.GetDamage\(DamageClass\.Summon\) \+= 0\.14f;', 'player\.maxMinions \+= 2;')
foreach ($pin in $crownPins) {
    if ($crown -notmatch $pin) { throw "The Eternal Crown changed ('$pin'); the Covenant of the Wild copies its share -- update both." }
    if ($coven -notmatch $pin) { throw "The Covenant of the Wild must carry the Crown's '$pin'." }
}
$mantleShare = "// The mantle's share[^\n]*\s*tamer\.AccFerocityGainMult \*= 1\.30f;\s*player\.GetDamage\(DamageClass\.Summon\) \+= 0\.05f;\s*player\.maxMinions \+= 2;\s*tamer\.AccCreatureLife \+= 0\.10f;\s*tamer\.AccFrenzyDamage \+= 0\.10f;\s*tamer\.AccRestCutTicks \+= PrimalFormRules\.MantleRestCutTicks;"
if ($coven -notmatch $mantleShare) { throw "The Covenant of the Wild carries the Mantle's whole share." }
if ($coven -notmatch "// The covenant's own\s*tamer\.AccFormBonusTicks \+= 120;") { throw "The Covenant of the Wild adds its own: the PRIMAL FORM lasts 2 seconds longer." }

# --- Forged FROM their parts, at their tier -----------------------------------------------------------
if ($fang -notmatch 'ItemID\.Leather' -or $fang -notmatch 'ItemID\.Stinger' -or $fang -notmatch 'TileID\.Anvils') { throw "The Alpha's Fang is pre-hardmode (leather and stingers at an anvil)." }
if ($collar -notmatch 'AddIngredient<AlphasFang>\(1\)' -or $collar -notmatch 'ItemID\.SummonerEmblem' -or $collar -notmatch 'TileID\.MythrilAnvil') { throw "The Beastlord's Collar is the Fang with the Summoner Emblem, in hardmode." }
if ($totem -notmatch 'AddIngredient<AlphasFang>\(1\)' -or $totem -notmatch 'AddIngredient<GriffinFeather>\(\d+\)' -or $totem -notmatch 'TileID\.MythrilAnvil') { throw "The Primal Totem is the Fang with griffin feathers, in hardmode." }
if ($mantle -notmatch 'AddIngredient<BeastlordsCollar>\(1\)' -or $mantle -notmatch 'AddIngredient<PrimalTotem>\(1\)' -or $mantle -notmatch 'ItemID\.Ectoplasm') { throw "The Wildheart Mantle is forged from the Collar and the Totem, after Plantera (Ectoplasm)." }
if ($coven -notmatch 'AddIngredient<WildheartMantle>\(1\)' -or $coven -notmatch 'AddIngredient<EternalCrown>\(1\)' -or $coven -notmatch 'TileID\.LunarCraftingStation') { throw "The Covenant of the Wild is forged from the Mantle and the Eternal Crown at the Ancient Manipulator." }

# --- Absorption, both directions; the two covenants refuse each other --------------------------------
if ($family -notmatch '!Absorbs\(equipped\.type, incoming\.type\) && !Absorbs\(incoming\.type, equipped\.type\)') { throw "PackFamily checks absorption in both directions." }
$absorbs = [regex]::Match($family, "private static bool Absorbs\(int whole, int part\)(.*?)\n        \}", 'Singleline').Groups[1].Value
if ($absorbs -notmatch 'ItemType<BeastlordsCollar>\(\) \|\| whole == ModContent\.ItemType<PrimalTotem>\(\)\)\s*\{\s*return part == ModContent\.ItemType<AlphasFang>\(\);') { throw "The Collar and the Totem must absorb the Fang." }
foreach ($part in @("AlphasFang", "BeastlordsCollar", "PrimalTotem")) {
    if ($absorbs -notmatch "whole == ModContent\.ItemType<WildheartMantle>\(\)\)\s*\{[^}]*?ItemType<$part>\(\)") { throw "The Wildheart Mantle must absorb $part." }
}
foreach ($part in @("AlphasFang", "BeastlordsCollar", "PrimalTotem", "WildheartMantle", "EternalCrown", "HostCovenant")) {
    if ($absorbs -notmatch "whole == ModContent\.ItemType<WildCovenant>\(\)\)\s*\{[^}]*?ItemType<$part>\(\)") { throw "The Covenant of the Wild must refuse $part." }
}
foreach ($member in @(@{ N = "AlphasFang"; S = $fang }, @{ N = "BeastlordsCollar"; S = $collar }, @{ N = "PrimalTotem"; S = $totem }, @{ N = "WildheartMantle"; S = $mantle },
                      @{ N = "WildCovenant"; S = $coven }, @{ N = "EternalCrown"; S = $crown }, @{ N = "HostCovenant"; S = $host_ })) {
    if ($member.S -notmatch 'PackFamily\.CanEquipTogether\(equippedItem, incomingItem\)') { throw "$($member.N) must route CanAccessoryBeEquippedWith through PackFamily." }
}
foreach ($member in @(@{ N = "WildCovenant"; S = $coven }, @{ N = "EternalCrown"; S = $crown }, @{ N = "HostCovenant"; S = $host_ })) {
    if ($member.S -notmatch 'HostFamily\.CanEquipTogether\(equippedItem, incomingItem\)') { throw "$($member.N) must also consult HostFamily (the two covenants share the Crown)." }
}

# --- The player reads every hook the family pulls ---------------------------------------------------
foreach ($pin in @('\+ \(active \? AccCreatureLife : 0f\)', '\+ AccFormBonusTicks;', '- AccRestCutTicks;', 'rest = System\.Math\.Max\(PrimalFormRules\.MinRestTicks, rest\);',
                   'AccFerocityGainMult \*', 'AccFrenzyDamage \+')) {
    if ($player -notmatch $pin) { throw "BeastTamerPlayer must read every hook the family pulls ('$pin')." }
}
if ($rules -notmatch 'public const int MinRestTicks = 5 \* 60;') { throw "However much gear cuts it, the key rests at least 5 seconds after the form." }

# --- Their own sprites, from the generator -------------------------------------------------------------
foreach ($name in @("AlphasFang", "BeastlordsCollar", "PrimalTotem", "WildheartMantle", "WildCovenant")) {
    if (-not (Test-Path (Join-Path $accDir "$name.png"))) { throw "$name.png is missing; run tools\gen_items.ps1." }
}
$gen = Read-File (Join-Path $repoRoot "tools\gen_items.ps1")
foreach ($rule in @(@{ N = "WildheartMantle"; K = "pelt" }, @{ N = "WildCovenant"; K = "wildseal" })) {
    $line = "elseif (`$n -match '$($rule.N)') { `$k='$($rule.K)' }"
    if ($gen -notmatch [regex]::Escape($line)) { throw "tools\gen_items.ps1 must draw $($rule.N) as its own shape ($($rule.K))." }
    if ($gen -notmatch "    '$($rule.K)' \{") { throw "tools\gen_items.ps1 has no '$($rule.K)' shape." }
}
if ($gen.IndexOf("elseif (`$n -match 'WildheartMantle')") -gt $gen.IndexOf("elseif (`$n -match 'Heart')")) { throw "The Wildheart Mantle's rule must come before the generic Heart rule." }
if ($gen.IndexOf("elseif (`$n -match 'WildCovenant')") -gt $gen.IndexOf("elseif (`$n -match 'Covenant')")) { throw "The Covenant of the Wild's rule must come before the generic Covenant rule." }

# --- The texts say what the code does ---------------------------------------------------------------------
$hjson = Read-File (Join-Path $repoRoot "en-US.hjson")
foreach ($name in @("AlphasFang", "BeastlordsCollar", "PrimalTotem", "WildheartMantle", "WildCovenant")) {
    if ($hjson -notmatch "$name\s*:\s*\{" -and $hjson -notmatch "$name\.DisplayName") { throw "en-US.hjson has no entry for $name." }
}
foreach ($old in @("drains half as fast", "The burst build", "The pack whips itself into a fury")) {
    if ($hjson -match [regex]::Escape($old)) { throw "A pack text still promises the old family: '$old'." }
}
foreach ($new in @("DisplayName: Wildheart Mantle", "DisplayName: Covenant of the Wild", "Ferocity fills 69% faster", "Will not be worn beside the Covenants of the Host, the Wild or the Machine",
                   "Will not be worn beside the pieces it was forged from, or the Covenants of the Wild and the Machine")) {
    if ($hjson -notmatch [regex]::Escape($new)) { throw "The family's texts: '$new' is missing." }
}

Write-Host "Pack family source smoke test passed."

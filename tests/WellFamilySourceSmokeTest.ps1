$ErrorActionPreference = "Stop"

# THE WELL FAMILY (2026-09-23, the Infinity Mage pass): the Infinity Mage's accessories are ONE
# family with two combined tiers, the mirror of the Shield, Crimson Trail and Combo families:
#
#   Starwell Charm ─┬─ Siphon Ring ────┐
#                   └─ Overload Core ──┴─ Infinity Loop ─┐
#   Eternal Grimoire ─────────────────────────────────────┴─ Boundless Covenant
#
# The Charm works before any subclass exists (plain Mage mana). The Ring is the WELL's half (it
# fills faster), the Core the OVERLOAD's (longer, a stronger echo). A combined piece gives what
# its parts gave in ONE slot -- the Charm counted once -- plus its own gift (the Loop: more of the
# well survives the Overload; the Covenant: the Overload hits harder), and refuses to be equipped
# next to anything it absorbs. Every hook a piece pulls is one the mechanic reads
# (InfinityOverflowSourceSmokeTest pins the reading side).

$repoRoot = Split-Path -Parent $PSScriptRoot
$accDir = Join-Path $repoRoot "Content\Items\Accessories"
function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    Get-Content -Raw $path
}

$family = Read-File (Join-Path $repoRoot "Content\Items\WellFamily.cs")
$charm  = Read-File (Join-Path $accDir "StarwellCharm.cs")
$ring   = Read-File (Join-Path $accDir "SiphonRing.cs")
$core   = Read-File (Join-Path $accDir "OverloadCore.cs")
$loop   = Read-File (Join-Path $accDir "InfinityLoop.cs")
$grim   = Read-File (Join-Path $accDir "EternalGrimoire.cs")
$coven  = Read-File (Join-Path $accDir "BoundlessCovenant.cs")

# --- The parts, so the sums below stay sums ----------------------------------------------------------
if ($charm -notmatch 'player\.statManaMax2 \+= 10;' -or $charm -notmatch 'player\.manaCost -= 0\.05f;' -or $charm -notmatch 'AccOverflowDecayMult \*= 0\.85f;') { throw "Starwell Charm: +10 mana, 5% off the cost, the well settling 15% slower." }
if ($ring -notmatch 'mage\.AccOverflowGainMult \*= 1\.25f;') { throw "Siphon Ring: the well fills a quarter faster." }
if ($core -notmatch 'GetDamage\(DamageClass\.Magic\) \+= 0\.06f;' -or $core -notmatch 'mage\.AccOverloadDurationMult \*= 1\.20f;' -or $core -notmatch 'mage\.AccEchoDamage \+= 0\.10f;') { throw "Overload Core: +6% magic, the Overload a fifth longer, its echo a tenth stronger." }
if ($grim -notmatch 'InfinityMagePlayer>\(\)\.AccBrimDamage \+= 0\.05f;') { throw "The Eternal Grimoire serves the Infinity Mage too: the well weighs a twentieth more." }
# Both halves carry the Charm they were made from.
foreach ($half in @(@{ N = "SiphonRing"; S = $ring }, @{ N = "OverloadCore"; S = $core })) {
    if ($half.S -notmatch "// The Charm's share\s*player\.statManaMax2 \+= 10;\s*player\.manaCost -= 0\.05f;\s*mage\.AccOverflowDecayMult \*= 0\.85f;") { throw "$($half.N) gives what the Charm gave (it absorbs it)." }
}

# --- The combined pieces give what their parts gave, in one slot, plus their own -----------------------
foreach ($pin in @(
    @{ S = $loop;  N = "InfinityLoop";      P = "// The Charm's share, once\s*player\.statManaMax2 \+= 10;\s*player\.manaCost -= 0\.05f;\s*mage\.AccOverflowDecayMult \*= 0\.85f;" },
    @{ S = $loop;  N = "InfinityLoop";      P = "// The Ring's share\s*player\.statManaMax2 \+= 10;\s*mage\.AccOverflowGainMult \*= 1\.25f;" },
    @{ S = $loop;  N = "InfinityLoop";      P = "// The Core's share\s*player\.GetDamage\(DamageClass\.Magic\) \+= 0\.06f;\s*mage\.AccOverloadDurationMult \*= 1\.20f;\s*mage\.AccEchoDamage \+= 0\.10f;" },
    @{ S = $loop;  N = "InfinityLoop";      P = "// The loop's own\s*mage\.AccOverloadKeep \+= 0\.15f;" },
    @{ S = $coven; N = "BoundlessCovenant"; P = 'player\.statManaMax2 \+= 20;' },
    @{ S = $coven; N = "BoundlessCovenant"; P = 'mage\.AccOverflowDecayMult \*= 0\.85f;' },
    @{ S = $coven; N = "BoundlessCovenant"; P = 'mage\.AccOverflowGainMult \*= 1\.25f;' },
    @{ S = $coven; N = "BoundlessCovenant"; P = 'mage\.AccOverloadDurationMult \*= 1\.20f;' },
    @{ S = $coven; N = "BoundlessCovenant"; P = 'mage\.AccEchoDamage \+= 0\.10f;' },
    @{ S = $coven; N = "BoundlessCovenant"; P = 'mage\.AccOverloadKeep \+= 0\.15f;' },
    @{ S = $coven; N = "BoundlessCovenant"; P = 'mage\.AccBrimDamage \+= 0\.05f;' },
    @{ S = $coven; N = "BoundlessCovenant"; P = 'player\.GetDamage\(DamageClass\.Magic\) \+= 0\.20f;' },
    @{ S = $coven; N = "BoundlessCovenant"; P = 'player\.statManaMax2 \+= 60;' },
    @{ S = $coven; N = "BoundlessCovenant"; P = 'elem\.AccSwitchCooldownCut \+= 15;' },
    @{ S = $coven; N = "BoundlessCovenant"; P = 'BaseCorruption \+= 35;' },
    @{ S = $coven; N = "BoundlessCovenant"; P = 'necro\.AccReserveMult \*= 0\.80f;' },
    @{ S = $coven; N = "BoundlessCovenant"; P = "// The covenant's own\s*mage\.AccOverloadPower \+= 0\.10f;" })) {
    if ($pin.S -notmatch $pin.P) { throw "$($pin.N) must carry '$($pin.P)' (the sum of its parts, plus its own)." }
}
# The Grimoire's own numbers, so the Covenant's copy of them stays a copy.
if ($grim -notmatch 'player\.GetDamage\(DamageClass\.Magic\) \+= 0\.14f;' -or $grim -notmatch 'player\.statManaMax2 \+= 60;' -or $grim -notmatch 'elem\.AccSwitchCooldownCut \+= 15;' -or $grim -notmatch 'BaseCorruption \+= 35;') {
    throw "The Eternal Grimoire changed; the Boundless Covenant copies its share -- update both."
}

# --- Forged FROM their parts, at their tier ---------------------------------------------------------------
if ($charm -notmatch 'AddIngredient\(ItemID\.ManaCrystal, 1\)' -or $charm -notmatch 'TileID\.Anvils') { throw "The Starwell Charm is pre-hardmode: a Mana Crystal and Fallen Stars at an anvil." }
if ($ring -notmatch 'AddIngredient<StarwellCharm>\(1\)' -or $ring -notmatch 'TileID\.MythrilAnvil') { throw "The Siphon Ring is made from the Starwell Charm, in hardmode." }
if ($core -notmatch 'AddIngredient<StarwellCharm>\(1\)' -or $core -notmatch 'ItemID\.SorcererEmblem') { throw "The Overload Core is the Charm fused to a Sorcerer Emblem." }
if ($loop -notmatch 'AddIngredient<SiphonRing>\(1\)' -or $loop -notmatch 'AddIngredient<OverloadCore>\(1\)' -or $loop -notmatch 'ItemID\.Ectoplasm') { throw "The Infinity Loop is forged from the Ring and the Core, after Plantera (Ectoplasm)." }
if ($coven -notmatch 'AddIngredient<InfinityLoop>\(1\)' -or $coven -notmatch 'AddIngredient<EternalGrimoire>\(1\)' -or $coven -notmatch 'TileID\.LunarCraftingStation') { throw "The Boundless Covenant is forged from the Loop and the Grimoire at the Ancient Manipulator." }

# --- Absorption, both directions --------------------------------------------------------------------------
if ($family -notmatch '!Absorbs\(equipped\.type, incoming\.type\) && !Absorbs\(incoming\.type, equipped\.type\)') { throw "WellFamily checks absorption in both directions." }
$absorbs = [regex]::Match($family, "private static bool Absorbs\(int whole, int part\)(.*?)\n        \}", 'Singleline').Groups[1].Value
if ($absorbs -notmatch 'ItemType<SiphonRing>\(\) \|\| whole == ModContent\.ItemType<OverloadCore>\(\)[\s\S]*?ItemType<StarwellCharm>\(\)') { throw "The Ring and the Core must absorb the Charm." }
foreach ($part in @("StarwellCharm", "SiphonRing", "OverloadCore")) {
    if ($absorbs -notmatch "ItemType<InfinityLoop>\(\)[\s\S]*?ItemType<$part>\(\)") { throw "The Infinity Loop must absorb $part." }
}
foreach ($part in @("StarwellCharm", "SiphonRing", "OverloadCore", "InfinityLoop", "EternalGrimoire")) {
    if ($absorbs -notmatch "ItemType<BoundlessCovenant>\(\)[\s\S]*?ItemType<$part>\(\)") { throw "The Boundless Covenant must absorb $part." }
}
foreach ($member in @(@{ N = "StarwellCharm"; S = $charm }, @{ N = "SiphonRing"; S = $ring }, @{ N = "OverloadCore"; S = $core }, @{ N = "InfinityLoop"; S = $loop }, @{ N = "EternalGrimoire"; S = $grim }, @{ N = "BoundlessCovenant"; S = $coven })) {
    if ($member.S -notmatch 'WellFamily\.CanEquipTogether\(equippedItem, incomingItem\)') { throw "$($member.N) must route CanAccessoryBeEquippedWith through WellFamily." }
}

# --- Their own sprites, from the generator, and their names ---------------------------------------------------
foreach ($name in @("StarwellCharm", "SiphonRing", "OverloadCore", "InfinityLoop", "BoundlessCovenant")) {
    if (-not (Test-Path (Join-Path $accDir "$name.png"))) { throw "$name.png is missing; run tools\gen_items.ps1." }
}
$gen = Read-File (Join-Path $repoRoot "tools\gen_items.ps1")
foreach ($key in @("'Starwell'=@\(", "'Siphon'=@\(", "'Overload'=@\(", "'InfinityLoop'=@\(", "'BoundlessCovenant'=@\(")) {
    if ($gen -notmatch $key) { throw "tools\gen_items.ps1 must give the family its palette: $key" }
}
if ($gen -notmatch [regex]::Escape("elseif (`$n -match 'InfinityLoop') { `$k='prism' }") -or $gen -notmatch [regex]::Escape("elseif (`$n -match 'BoundlessCovenant') { `$k='jar' }")) {
    throw "The Loop is a cut stone and the Covenant the well sealed in a vessel (their own shape rules)."
}
$hjson = Read-File (Join-Path $repoRoot "en-US.hjson")
foreach ($name in @("StarwellCharm", "SiphonRing", "OverloadCore", "InfinityLoop", "BoundlessCovenant")) {
    if ($hjson -notmatch "$name\s*:\s*\{" -and $hjson -notmatch "$name\.DisplayName") { throw "en-US.hjson has no entry for $name." }
}

Write-Host "Well family source smoke test passed."

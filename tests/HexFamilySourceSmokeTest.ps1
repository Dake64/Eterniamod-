$ErrorActionPreference = "Stop"

# THE CURSE FAMILY (2026-09-24, the Cursed Mage pass): the Cursed Mage's accessories are ONE
# family with two combined tiers, the mirror of the Well, Shield, Crimson Trail and Combo families:
#
#   Cursed Talisman ─┬─ Pact Seal ───────┐
#                    └─ Blighted Heart ──┴─ Ruinstone ─┐
#   Eternal Grimoire ──────────────────────────────────┴─ Covenant of Ruin
#
# The Talisman works before any subclass exists (Cursed Energy for any Mage). The Seal is the
# LOAD's half (worn Corruption, more per cast), the Heart the BURST's (harder, more energy back,
# paid in life). A combined piece gives what its parts gave in ONE slot -- the Talisman counted
# once -- plus its own gift (the stone: the Collapse line higher; the covenant: the Collapse
# drains at half the rate), and refuses to be equipped next to anything it absorbs. The two
# covenants both carry the Grimoire, so they refuse each other.
#
# What it replaced: five loose pieces. Before the promotion -- when Corruption does not exist --
# the Talisman did nothing, the Weak Curse was two points of defense for nothing and the Blood
# Curse twenty life for nothing; the Weak Curse took only Rotten Chunks and the Blood Curse only
# Vertebrae, so each world could make only one of them. The Blighted Heart's +70 worn Corruption
# alone sat most of the way to the Collapse line.

$repoRoot = Split-Path -Parent $PSScriptRoot
$accDir = Join-Path $repoRoot "Content\Items\Accessories"
function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    Get-Content -Raw $path
}

$family = Read-File (Join-Path $repoRoot "Content\Items\HexFamily.cs")
$charm  = Read-File (Join-Path $accDir "CursedTalisman.cs")
$seal   = Read-File (Join-Path $accDir "PactSeal.cs")
$heart  = Read-File (Join-Path $accDir "BlightedHeart.cs")
$stone  = Read-File (Join-Path $accDir "Ruinstone.cs")
$grim   = Read-File (Join-Path $accDir "EternalGrimoire.cs")
$coven  = Read-File (Join-Path $accDir "RuinCovenant.cs")
$weak   = Read-File (Join-Path $accDir "Curses\WeakCurse.cs")
$blood  = Read-File (Join-Path $accDir "Curses\BloodCurse.cs")
$player = Read-File (Join-Path $repoRoot "Content\Players\CursedMagePlayer.cs")
$weapon = Read-File (Join-Path $repoRoot "Content\Items\Weapons\Magic\CurseWeapon.cs")

# --- The parts, so the sums below stay sums ----------------------------------------------------------
if ($charm -notmatch 'cursed\.AccEnergyRegen \+= 1;' -or $charm -notmatch 'cursed\.BaseCorruption \+= 15;') { throw "Cursed Talisman: a Cursed Energy more a second, 15 worn Corruption." }
foreach ($half in @(@{ N = "PactSeal"; S = $seal }, @{ N = "BlightedHeart"; S = $heart })) {
    if ($half.S -notmatch "// The Talisman's share\s*cursed\.AccEnergyRegen \+= 1;\s*cursed\.BaseCorruption \+= 15;") { throw "$($half.N) gives what the Talisman gave (it absorbs it)." }
}
if ($seal -notmatch "// The Seal's own\s*player\.GetDamage\(DamageClass\.Magic\) \+= 0\.06f;\s*cursed\.BaseCorruption \+= 25;\s*cursed\.AccCorruptionGain \+= 0\.10f;") { throw "Pact Seal (the load): +6% magic, 40 worn Corruption in all, a tenth more per cast." }
if ($heart -notmatch "// The Heart's own\s*player\.GetDamage\(DamageClass\.Magic\) \+= 0\.08f;\s*player\.statLifeMax2 -= 30;\s*cursed\.AccBurstDamage \+= 0\.25f;\s*cursed\.AccBurstRefund \+= 20;") { throw "Blighted Heart (the Burst, paid in life): +8% magic for 30 life, the Burst a quarter harder and 20 more energy back." }

# --- The combined pieces give what their parts gave, in one slot, plus their own -----------------------
foreach ($pin in @(
    @{ S = $stone; N = "Ruinstone";    P = "// The Talisman's share, once\s*cursed\.AccEnergyRegen \+= 1;\s*cursed\.BaseCorruption \+= 15;" },
    @{ S = $stone; N = "Ruinstone";    P = "// The Seal's share\s*player\.GetDamage\(DamageClass\.Magic\) \+= 0\.06f;\s*cursed\.BaseCorruption \+= 25;\s*cursed\.AccCorruptionGain \+= 0\.10f;" },
    @{ S = $stone; N = "Ruinstone";    P = "// The Heart's share\s*player\.GetDamage\(DamageClass\.Magic\) \+= 0\.08f;\s*player\.statLifeMax2 -= 30;\s*cursed\.AccBurstDamage \+= 0\.25f;\s*cursed\.AccBurstRefund \+= 20;" },
    @{ S = $stone; N = "Ruinstone";    P = "// The stone's own\s*cursed\.AccCollapseHeadroom \+= 10;" },
    @{ S = $coven; N = "RuinCovenant"; P = 'cursed\.AccEnergyRegen \+= 1;' },
    @{ S = $coven; N = "RuinCovenant"; P = 'cursed\.BaseCorruption \+= 40;' },
    @{ S = $coven; N = "RuinCovenant"; P = 'cursed\.AccCorruptionGain \+= 0\.10f;' },
    @{ S = $coven; N = "RuinCovenant"; P = 'player\.statLifeMax2 -= 30;' },
    @{ S = $coven; N = "RuinCovenant"; P = 'cursed\.AccBurstDamage \+= 0\.25f;' },
    @{ S = $coven; N = "RuinCovenant"; P = 'cursed\.AccBurstRefund \+= 20;' },
    @{ S = $coven; N = "RuinCovenant"; P = 'cursed\.AccCollapseHeadroom \+= 10;' },
    @{ S = $coven; N = "RuinCovenant"; P = 'player\.GetDamage\(DamageClass\.Magic\) \+= 0\.28f;' },
    @{ S = $coven; N = "RuinCovenant"; P = 'player\.statManaMax2 \+= 60;' },
    @{ S = $coven; N = "RuinCovenant"; P = '// Cursed Mage \(the Grimoire''s share\)\s*cursed\.BaseCorruption \+= 35;' },
    @{ S = $coven; N = "RuinCovenant"; P = 'elem\.AccSwitchCooldownCut \+= 15;' },
    @{ S = $coven; N = "RuinCovenant"; P = 'elem\.AccSurgeBonusTicks \+= 120;' },
    @{ S = $coven; N = "RuinCovenant"; P = 'necro\.AccReserveMult \*= 0\.80f;' },
    @{ S = $coven; N = "RuinCovenant"; P = 'necro\.AccManaDrainMult \*= 0\.70f;' },
    @{ S = $coven; N = "RuinCovenant"; P = 'InfinityMagePlayer>\(\)\.AccBrimDamage \+= 0\.05f;' },
    @{ S = $coven; N = "RuinCovenant"; P = "// The covenant's own\s*cursed\.AccCollapseDrainMult \*= 0\.5f;" })) {
    if ($pin.S -notmatch $pin.P) { throw "$($pin.N) must carry '$($pin.P)' (the sum of its parts, plus its own)." }
}
# The Grimoire's own numbers, so the Covenant's copy of them stays a copy.
if ($grim -notmatch 'player\.GetDamage\(DamageClass\.Magic\) \+= 0\.14f;' -or $grim -notmatch 'player\.statManaMax2 \+= 60;' -or $grim -notmatch 'elem\.AccSwitchCooldownCut \+= 15;' -or $grim -notmatch 'elem\.AccSurgeBonusTicks \+= 120;' -or $grim -notmatch 'BaseCorruption \+= 35;' -or $grim -notmatch 'necro\.AccReserveMult \*= 0\.80f;' -or $grim -notmatch 'necro\.AccManaDrainMult \*= 0\.70f;' -or $grim -notmatch 'AccBrimDamage \+= 0\.05f;') {
    throw "The Eternal Grimoire changed; the Covenant of Ruin copies its share -- update both."
}

# --- Forged FROM their parts, at their tier ---------------------------------------------------------------
if ($charm -notmatch 'ItemID\.RottenChunk' -or $charm -notmatch 'ItemID\.Vertebrae' -or $charm -notmatch 'TileID\.Anvils') { throw "The Cursed Talisman is pre-hardmode, and either evil's chunks make it." }
if ($seal -notmatch 'AddIngredient<CursedTalisman>\(1\)' -or $seal -notmatch 'ItemID\.SorcererEmblem') { throw "The Pact Seal is the Talisman sealed to a Sorcerer Emblem." }
if ($heart -notmatch 'AddIngredient<CursedTalisman>\(1\)' -or $heart -notmatch 'ItemID\.PhilosophersStone') { throw "The Blighted Heart is the Talisman fused to a Philosopher's Stone." }
if ($stone -notmatch 'AddIngredient<PactSeal>\(1\)' -or $stone -notmatch 'AddIngredient<BlightedHeart>\(1\)' -or $stone -notmatch 'ItemID\.Ectoplasm') { throw "The Ruinstone is forged from the Seal and the Heart, after Plantera (Ectoplasm)." }
if ($coven -notmatch 'AddIngredient<Ruinstone>\(1\)' -or $coven -notmatch 'AddIngredient<EternalGrimoire>\(1\)' -or $coven -notmatch 'TileID\.LunarCraftingStation') { throw "The Covenant of Ruin is forged from the Ruinstone and the Grimoire at the Ancient Manipulator." }

# --- Absorption, both directions --------------------------------------------------------------------------
if ($family -notmatch '!Absorbs\(equipped\.type, incoming\.type\) && !Absorbs\(incoming\.type, equipped\.type\)') { throw "HexFamily checks absorption in both directions." }
$absorbs = [regex]::Match($family, "private static bool Absorbs\(int whole, int part\)(.*?)\n        \}", 'Singleline').Groups[1].Value
if ($absorbs -notmatch 'ItemType<PactSeal>\(\) \|\| whole == ModContent\.ItemType<BlightedHeart>\(\)[\s\S]*?ItemType<CursedTalisman>\(\)') { throw "The Seal and the Heart must absorb the Talisman." }
foreach ($part in @("CursedTalisman", "PactSeal", "BlightedHeart")) {
    if ($absorbs -notmatch "whole == ModContent\.ItemType<Ruinstone>\(\)\)\s*\{[^}]*?ItemType<$part>\(\)") { throw "The Ruinstone must absorb $part." }
}
foreach ($part in @("CursedTalisman", "PactSeal", "BlightedHeart", "Ruinstone", "EternalGrimoire", "BoundlessCovenant")) {
    if ($absorbs -notmatch "whole == ModContent\.ItemType<RuinCovenant>\(\)\)\s*\{[^}]*?ItemType<$part>\(\)") { throw "The Covenant of Ruin must refuse $part (it carries it, or the Grimoire both carry)." }
}
foreach ($member in @(@{ N = "CursedTalisman"; S = $charm }, @{ N = "PactSeal"; S = $seal }, @{ N = "BlightedHeart"; S = $heart }, @{ N = "Ruinstone"; S = $stone }, @{ N = "RuinCovenant"; S = $coven }, @{ N = "EternalGrimoire"; S = $grim })) {
    if ($member.S -notmatch 'HexFamily\.CanEquipTogether\(equippedItem, incomingItem\)') { throw "$($member.N) must route CanAccessoryBeEquippedWith through HexFamily." }
}

# --- The mechanic reads every hook the family pulls ------------------------------------------------------------
# The energy reaches ANY Mage: the Talisman is pre-hardmode, when no one is a Cursed Mage yet.
$regen = [regex]::Match($player, "private void HandleEnergyRegen\(bool cursedMage\)[\s\S]+?\n {8}\}").Value
if ($regen -notmatch "\}\s*// The equipment's energy \(the Cursed Talisman and its family\) reaches any Mage\.\s*regen \+= AccEnergyRegen;") { throw "AccEnergyRegen must reach any Mage (outside the hardmode branch): the Talisman is a pre-hardmode piece." }
if ($player -notmatch 'AccCorruptionGain \+ \(HasCurse\("Hex Weaver"\)' -or $player -notmatch '1f \+ AccBurstDamage \+' -or $player -notmatch 'AccBurstRefund\);' -or $player -notmatch 'CursedCorruption\.CollapseLine\(HasCurse\("Malediction"\), AccCollapseHeadroom\)' -or $player -notmatch 'CollapseLifeRegen \* AccCollapseDrainMult') {
    throw "CursedMagePlayer must read every hook the family pulls: the gain, the Burst's damage and refund, the Collapse's line and drain."
}
if ($weapon -notmatch 'cursed\.CursedEnergy >= cursed\.EnergyCostOf\(EnergyCost\)' -or $weapon -notmatch 'cursed\.ConsumeEnergy\(cursed\.EnergyCostOf\(EnergyCost\)\)' -or $weapon -notmatch 'damage \+= cursed\.AccCurseDamage;' -or $player -notmatch 'return System\.Math\.Max\(1, cost - AccEnergyDiscount\);') {
    throw "The curse weapons must spend the discounted cost (never under one) and take the curse damage."
}

# --- The two pre-hardmode curses: a use before the promotion, and either world makes them ---------------------
if ($weak -notmatch 'cursedPlayer\.AccEnergyDiscount \+= 1;' -or $weak -notmatch 'ItemID\.RottenChunk' -or $weak -notmatch 'ItemID\.Vertebrae') { throw "The Weak Curse: curse spells a Cursed Energy cheaper for any Mage, from either evil's chunks." }
if ($blood -notmatch 'cursedPlayer\.AccCurseDamage \+= 0\.10f;' -or $blood -notmatch 'ItemID\.RottenChunk' -or $blood -notmatch 'ItemID\.Vertebrae') { throw "The Blood Curse: curse spells a tenth harder for any Mage, from either evil's chunks." }

# --- Their own sprites, from the generator, and their names ---------------------------------------------------
foreach ($name in @("CursedTalisman", "PactSeal", "BlightedHeart", "Ruinstone", "RuinCovenant")) {
    if (-not (Test-Path (Join-Path $accDir "$name.png"))) { throw "$name.png is missing; run tools\gen_items.ps1." }
}
$gen = Read-File (Join-Path $repoRoot "tools\gen_items.ps1")
foreach ($key in @("'Ruinstone'=@\(", "'RuinCovenant'=@\(")) {
    if ($gen -notmatch $key) { throw "tools\gen_items.ps1 must give the family its palette: $key" }
}
if ($gen -notmatch [regex]::Escape("elseif (`$n -match 'Ruinstone') { `$k='prism' }") -or $gen -notmatch [regex]::Escape("elseif (`$n -match 'RuinCovenant') { `$k='core' }")) {
    throw "The Ruinstone is a cut stone and the Covenant of Ruin a black sun (their own shape rules)."
}
if ($gen.IndexOf("elseif (`$n -match 'RuinCovenant')") -gt $gen.IndexOf("elseif (`$n -match 'Covenant')")) {
    throw "The Covenant of Ruin's shape rule must come before the generic Covenant rule, or it is drawn as a pendant."
}
$hjson = Read-File (Join-Path $repoRoot "en-US.hjson")
foreach ($name in @("CursedTalisman", "PactSeal", "BlightedHeart", "Ruinstone", "RuinCovenant", "WeakCurse", "BloodCurse")) {
    if ($hjson -notmatch "$name\s*:\s*\{" -and $hjson -notmatch "$name\.DisplayName") { throw "en-US.hjson has no entry for $name." }
}
if ($hjson -match "Adds 10 base corruption|Adds 35 base corruption|\+70 base Corruption") { throw "A curse tooltip still promises the old numbers." }

Write-Host "Hex family source smoke test passed."

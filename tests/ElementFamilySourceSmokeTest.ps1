$ErrorActionPreference = "Stop"

# THE ELEMENT FAMILY (2026-09-24, the Elementalist pass): the Elementalist's accessories are ONE
# family with two combined tiers, the mirror of the Well and the Hex:
#
#   Attunement Charm ─┬─ Elemental Prism ──────┐
#                     └─ Primal Convergence ───┴─ Elemental Nexus ─┐
#   Eternal Grimoire ──────────────────────────────────────────────┴─ Primordial Covenant
#
# The Charm works before any subclass exists (+5% magic damage for any Mage). The Prism is the
# MASTERY's half (it grows half again as fast), the Convergence the SURGE's (4 seconds longer; the
# Prism was the FLOW's -- the swap almost instant -- until the Elementalist kept one element,
# 2026-10-01: AccSwitchCooldownCut is gone, AccMasteryGain took its place). A combined
# piece gives what its parts gave in ONE slot -- the Charm counted once -- plus its own gift (the
# crystal: the infusion longer; the covenant: its missiles harder -- the Ultimate's reach and damage
# until the infusion took the Ultimate's place, 2026-10-01), and refuses to be equipped next to
# anything it absorbs. The three covenants all carry the Grimoire, so they refuse each other.
#
# What it replaced: three loose pieces that only knew the swap -- the Charm's did nothing before
# the Wall (no one switches element yet), and nothing in the family touched the subclass's skill.

$repoRoot = Split-Path -Parent $PSScriptRoot
$accDir = Join-Path $repoRoot "Content\Items\Accessories"
function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    Get-Content -Raw $path
}

$family = Read-File (Join-Path $repoRoot "Content\Items\ElementFamily.cs")
$charm  = Read-File (Join-Path $accDir "AttunementCharm.cs")
$prism  = Read-File (Join-Path $accDir "ElementalPrism.cs")
$conv   = Read-File (Join-Path $accDir "PrimalConvergence.cs")
$nexus  = Read-File (Join-Path $accDir "ElementalNexus.cs")
$grim   = Read-File (Join-Path $accDir "EternalGrimoire.cs")
$coven  = Read-File (Join-Path $accDir "PrimordialCovenant.cs")
$player = Read-File (Join-Path $repoRoot "Content\Players\ElementalistPlayer.cs")

# --- The parts, so the sums below stay sums ----------------------------------------------------------
$charmShare = "player\.GetDamage\(DamageClass\.Magic\) \+= 0\.05f;\s*elem\.AccLinkGain \+= 0\.10f;"
if ($charm -notmatch $charmShare) { throw "Attunement Charm: +5% magic damage and a tenth more charge per cast." }
foreach ($half in @(@{ N = "ElementalPrism"; S = $prism }, @{ N = "PrimalConvergence"; S = $conv })) {
    if ($half.S -notmatch ("// The Charm's share\s*" + $charmShare)) { throw "$($half.N) gives what the Charm gave (it absorbs it)." }
}
if ($prism -notmatch "// The Prism's own\s*player\.GetDamage\(DamageClass\.Magic\) \+= 0\.04f;\s*elem\.AccMasteryGain \+= 0\.5f;") { throw "Elemental Prism (the mastery): +9% magic in all, the mastery half again as fast." }
if ($conv -notmatch "// The Convergence's own\s*player\.GetDamage\(DamageClass\.Magic\) \+= 0\.07f;\s*player\.statManaMax2 \+= 40;\s*elem\.AccSurgeBonusTicks \+= 240;") { throw "Primal Convergence (the Surge): +12% magic in all, +40 mana, every Surge 4 seconds longer." }

# --- The combined pieces give what their parts gave, in one slot, plus their own -----------------------
foreach ($pin in @(
    @{ S = $nexus; N = "ElementalNexus";     P = "// The Charm's share, once\s*" + $charmShare },
    @{ S = $nexus; N = "ElementalNexus";     P = "// The Prism's share\s*player\.GetDamage\(DamageClass\.Magic\) \+= 0\.04f;\s*elem\.AccMasteryGain \+= 0\.5f;" },
    @{ S = $nexus; N = "ElementalNexus";     P = "// The Convergence's share\s*player\.GetDamage\(DamageClass\.Magic\) \+= 0\.07f;\s*player\.statManaMax2 \+= 40;\s*elem\.AccSurgeBonusTicks \+= 240;" },
    @{ S = $nexus; N = "ElementalNexus";     P = "// The crystal's own\s*elem\.AccInfusionDuration \+= 0\.20f;" },
    # the covenant: the Nexus's 0.5 + the Grimoire's 0.25; 240 + 120; 16% + 14%; 40 + 60
    @{ S = $coven; N = "PrimordialCovenant"; P = 'elem\.AccMasteryGain \+= 0\.75f;' },
    @{ S = $coven; N = "PrimordialCovenant"; P = 'elem\.AccSurgeBonusTicks \+= 360;' },
    @{ S = $coven; N = "PrimordialCovenant"; P = 'elem\.AccLinkGain \+= 0\.10f;' },
    @{ S = $coven; N = "PrimordialCovenant"; P = 'elem\.AccInfusionDuration \+= 0\.20f;' },
    @{ S = $coven; N = "PrimordialCovenant"; P = 'player\.GetDamage\(DamageClass\.Magic\) \+= 0\.30f;' },
    @{ S = $coven; N = "PrimordialCovenant"; P = 'player\.statManaMax2 \+= 100;' },
    @{ S = $coven; N = "PrimordialCovenant"; P = '// Cursed Mage \(the Grimoire''s share\)\s*player\.GetModPlayer<CursedMagePlayer>\(\)\.BaseCorruption \+= 35;' },
    @{ S = $coven; N = "PrimordialCovenant"; P = 'necro\.AccReserveMult \*= 0\.80f;' },
    @{ S = $coven; N = "PrimordialCovenant"; P = 'necro\.AccManaDrainMult \*= 0\.70f;' },
    @{ S = $coven; N = "PrimordialCovenant"; P = 'InfinityMagePlayer>\(\)\.AccBrimDamage \+= 0\.05f;' },
    @{ S = $coven; N = "PrimordialCovenant"; P = "// The covenant's own\s*elem\.AccInfusionPower \+= 0\.25f;" })) {
    if ($pin.S -notmatch $pin.P) { throw "$($pin.N) must carry '$($pin.P)' (the sum of its parts, plus its own)." }
}
# The Grimoire's own numbers, so the Covenant's copy of them stays a copy.
if ($grim -notmatch 'player\.GetDamage\(DamageClass\.Magic\) \+= 0\.14f;' -or $grim -notmatch 'player\.statManaMax2 \+= 60;' -or $grim -notmatch 'elem\.AccMasteryGain \+= 0\.25f;' -or $grim -notmatch 'elem\.AccSurgeBonusTicks \+= 120;' -or $grim -notmatch 'BaseCorruption \+= 35;' -or $grim -notmatch 'necro\.AccReserveMult \*= 0\.80f;' -or $grim -notmatch 'necro\.AccManaDrainMult \*= 0\.70f;' -or $grim -notmatch 'AccBrimDamage \+= 0\.05f;') {
    throw "The Eternal Grimoire changed; the Primordial Covenant copies its share -- update both."
}

# --- Forged FROM their parts, at their tier ---------------------------------------------------------------
if ($charm -notmatch 'ItemID\.BandofStarpower' -or $charm -notmatch 'TileID\.Anvils') { throw "The Attunement Charm is pre-hardmode (a Band of Starpower at an anvil)." }
# Either evil makes it: the Band of Starpower is a Shadow Orb's, so a Crimson world takes the Panic
# Necklace (the Crimson Heart's) -- a Crimson world could not make the family's first piece at all.
if ($charm -notmatch 'ItemID\.PanicNecklace') { throw "A Crimson world has no Band of Starpower: the Attunement Charm needs a Panic Necklace recipe too." }
if ($prism -notmatch 'AddIngredient<AttunementCharm>\(1\)' -or $prism -notmatch 'ItemID\.SorcererEmblem') { throw "The Elemental Prism is the Charm cut with a Sorcerer Emblem." }
if ($conv -notmatch 'AddIngredient<AttunementCharm>\(1\)' -or $conv -notmatch 'ItemID\.ManaFlower') { throw "The Primal Convergence is the Charm bound to a Mana Flower." }
if ($nexus -notmatch 'AddIngredient<ElementalPrism>\(1\)' -or $nexus -notmatch 'AddIngredient<PrimalConvergence>\(1\)' -or $nexus -notmatch 'ItemID\.Ectoplasm') { throw "The Elemental Nexus is forged from the Prism and the Convergence, after Plantera (Ectoplasm)." }
if ($coven -notmatch 'AddIngredient<ElementalNexus>\(1\)' -or $coven -notmatch 'AddIngredient<EternalGrimoire>\(1\)' -or $coven -notmatch 'TileID\.LunarCraftingStation') { throw "The Primordial Covenant is forged from the Nexus and the Grimoire at the Ancient Manipulator." }

# --- Absorption, both directions --------------------------------------------------------------------------
if ($family -notmatch '!Absorbs\(equipped\.type, incoming\.type\) && !Absorbs\(incoming\.type, equipped\.type\)') { throw "ElementFamily checks absorption in both directions." }
$absorbs = [regex]::Match($family, "private static bool Absorbs\(int whole, int part\)(.*?)\n        \}", 'Singleline').Groups[1].Value
if ($absorbs -notmatch 'ItemType<ElementalPrism>\(\) \|\| whole == ModContent\.ItemType<PrimalConvergence>\(\)\)\s*\{\s*return part == ModContent\.ItemType<AttunementCharm>\(\);') { throw "The Prism and the Convergence must absorb the Charm." }
foreach ($part in @("AttunementCharm", "ElementalPrism", "PrimalConvergence")) {
    if ($absorbs -notmatch "whole == ModContent\.ItemType<ElementalNexus>\(\)\)\s*\{[^}]*?ItemType<$part>\(\)") { throw "The Elemental Nexus must absorb $part." }
}
foreach ($part in @("AttunementCharm", "ElementalPrism", "PrimalConvergence", "ElementalNexus", "EternalGrimoire", "BoundlessCovenant", "RuinCovenant")) {
    if ($absorbs -notmatch "whole == ModContent\.ItemType<PrimordialCovenant>\(\)\)\s*\{[^}]*?ItemType<$part>\(\)") { throw "The Primordial Covenant must refuse $part (it carries it, or the Grimoire all three covenants carry)." }
}
foreach ($member in @(@{ N = "AttunementCharm"; S = $charm }, @{ N = "ElementalPrism"; S = $prism }, @{ N = "PrimalConvergence"; S = $conv }, @{ N = "ElementalNexus"; S = $nexus }, @{ N = "PrimordialCovenant"; S = $coven }, @{ N = "EternalGrimoire"; S = $grim })) {
    if ($member.S -notmatch 'ElementFamily\.CanEquipTogether\(equippedItem, incomingItem\)') { throw "$($member.N) must route CanAccessoryBeEquippedWith through ElementFamily." }
}

# --- The mechanic reads every hook the family pulls ------------------------------------------------------------
if ($player -notmatch 'masteryRemainder \+= 1f \+ AccMasteryGain' -or $player -notmatch '\+ AccSurgeBonusTicks;' -or $player -notmatch 'return 1f \+ AccLinkGain' -or
    $player -notmatch '\(1f \+ AccInfusionDuration\)' -or $player -notmatch 'InfusionPower\(element, LevelOf\(element\), tier, AccInfusionPower\)') {
    throw "ElementalistPlayer must read every hook the family pulls: the mastery, the Surge, the Link, the infusion's length and power."
}
if ($player -match 'AccSwitchCooldownCut') { throw "The switch is gone (2026-10-01): nothing may still pull AccSwitchCooldownCut." }

# --- Their own sprites, from the generator, in the four elements' colours (five until 2026-10-01) -----------------
foreach ($name in @("AttunementCharm", "ElementalPrism", "PrimalConvergence", "ElementalNexus", "PrimordialCovenant")) {
    if (-not (Test-Path (Join-Path $accDir "$name.png"))) { throw "$name.png is missing; run tools\gen_items.ps1." }
}
$gen = Read-File (Join-Path $repoRoot "tools\gen_items.ps1")
foreach ($rule in @(@{ N = "PrimordialCovenant"; K = "pentacle" }, @{ N = "ElementalNexus"; K = "nexus" }, @{ N = "ElementalPrism"; K = "fiveprism" })) {
    $line = "elseif (`$n -match '$($rule.N)') { `$k='$($rule.K)' }"
    if ($gen -notmatch [regex]::Escape($line)) { throw "tools\gen_items.ps1 must draw $($rule.N) as its own shape ($($rule.K))." }
    if ($gen.IndexOf($line) -gt $gen.IndexOf("elseif (`$n -match 'Covenant')") -or $gen.IndexOf($line) -gt $gen.IndexOf("elseif (`$n -match 'Prism')")) {
        throw "$($rule.N)'s shape rule must come before the generic Covenant and Prism rules, or it is drawn as a pendant or a grey prism."
    }
    $shape = [regex]::Match($gen, "    '$($rule.K)' \{[\s\S]+?\n    \}").Value
    foreach ($tone in @("e0", "e1", "e2", "e3")) {
        if ($shape -notmatch "'$tone'") { throw "$($rule.N)'s icon must carry every element ($tone)." }
    }
}
$numbers = Read-File (Join-Path $repoRoot "Content\Progression\ElementalAttunement.cs")
$tones = [regex]::Match($gen, "e0='([0-9A-F]{6})'; e1='([0-9A-F]{6})'; e2='([0-9A-F]{6})'; e3='([0-9A-F]{6})' \}")
if (-not $tones.Success) { throw "tools\gen_items.ps1's palette must carry the four element tones e0-e3 (and no fifth)." }
$elements = @("Fire", "Water", "Wind", "Earth")
for ($i = 0; $i -lt 4; $i++) {
    $hex = $tones.Groups[$i + 1].Value
    $rgb = "{0}, {1}, {2}" -f [Convert]::ToInt32($hex.Substring(0, 2), 16), [Convert]::ToInt32($hex.Substring(2, 2), 16), [Convert]::ToInt32($hex.Substring(4, 2), 16)
    if ($numbers -notmatch ([regex]::Escape($elements[$i]) + " => new Color\(" + [regex]::Escape($rgb) + "\)")) { throw "The icons' $($elements[$i]) ($hex) is not the colour ElementalAttunement.ColorOf gives $($elements[$i])." }
}
if ($gen -notmatch "\`$noRim = @\('white','string','a','e0','e1','e2','e3'\)") { throw "The element tones are flat and never rimmed (a one-pixel gem would be drawn as outline)." }
# The Covenant's pentacle is the classical one: the spirit at the top point, then water, fire,
# earth and wind.
if ($gen -notmatch "\`$gems = @\('white','e1','e0','e3','e2'\)") { throw "The Primordial Covenant's pentacle: the spirit (white) at the top, then water, fire, earth and wind." }

$hjson = Read-File (Join-Path $repoRoot "en-US.hjson")
foreach ($name in @("AttunementCharm", "ElementalPrism", "PrimalConvergence", "ElementalNexus", "PrimordialCovenant")) {
    if ($hjson -notmatch "$name\s*:\s*\{" -and $hjson -notmatch "$name\.DisplayName") { throw "en-US.hjson has no entry for $name." }
}
if ($hjson -match "Switching stays slow|You flow between elements faster\. \+5%|or the Boundless Covenant|switch element|element switch") { throw "An element tooltip still promises the old family (or the switch, gone since 2026-10-01)." }

Write-Host "Element family source smoke test passed."

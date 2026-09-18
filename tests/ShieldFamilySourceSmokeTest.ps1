$ErrorActionPreference = "Stop"

# THE SHIELD FAMILY (2026-09-18, the Guardian pass): the shield accessories are ONE family with
# two combined tiers, the Escudero's mirror of the Crimson Trail and Combo families:
#
#   Bulwark Charm ─┬─ Aegis Core ───────┐
#                  └─ Resonating Ward ──┴─ Wardstone ─┐
#   Eternal Bulwark ─────────────────────────────────┴─ Adamant Covenant
#
# A combined piece gives what its parts gave in ONE slot, plus its own gift (Wardstone: Guard
# builds 15% faster; the Covenant: the Retaliation hits 25% harder), and refuses to be equipped
# next to anything it absorbs. The three covenants each hold the Bulwark, so each refuses the
# other two -- in all three family classes.

$repoRoot = Split-Path -Parent $PSScriptRoot
$accDir = Join-Path $repoRoot "Content\Items\Accessories"
function Read-File($path) { Get-Content -Raw $path }

$family = Read-File (Join-Path $repoRoot "Content\Items\ShieldFamily.cs")
$combo = Read-File (Join-Path $repoRoot "Content\Items\ComboFamily.cs")
$crimson = Read-File (Join-Path $repoRoot "Content\Items\CrimsonTrailFamily.cs")
$charm = Read-File (Join-Path $accDir "BulwarkCharm.cs")
$core = Read-File (Join-Path $accDir "AegisCore.cs")
$ward = Read-File (Join-Path $accDir "ResonatingWard.cs")
$stone = Read-File (Join-Path $accDir "Wardstone.cs")
$bulw = Read-File (Join-Path $accDir "EternalBulwark.cs")
$coven = Read-File (Join-Path $accDir "AdamantCovenant.cs")

# --- The combined pieces give what their parts gave, in one slot, plus their own ---------------
foreach ($pin in @(
    @{ S = $stone; N = "Wardstone"; P = 'guardian\.AccAuraDamage \+= 0\.30f;' },
    @{ S = $stone; N = "Wardstone"; P = 'guardian\.AccAuraPulseMult \*= 0\.70f;' },
    @{ S = $stone; N = "Wardstone"; P = 'guardian\.AccAuraRadius \+= 0\.25f;' },
    @{ S = $stone; N = "Wardstone"; P = 'player\.statDefense \+= 13;' },
    @{ S = $stone; N = "Wardstone"; P = 'guardian\.AccGuardGainMult \*= 1\.15f;' },
    @{ S = $coven; N = "AdamantCovenant"; P = 'guardian\.AccAuraDamage \+= 0\.50f;' },
    @{ S = $coven; N = "AdamantCovenant"; P = 'guardian\.AccAuraPulseMult \*= 0\.70f;' },
    @{ S = $coven; N = "AdamantCovenant"; P = 'guardian\.AccAuraRadius \+= 0\.40f;' },
    @{ S = $coven; N = "AdamantCovenant"; P = 'guardian\.AccGuardGainMult \*= 1\.15f;' },
    @{ S = $coven; N = "AdamantCovenant"; P = 'guardian\.AccRetaliationMult \*= 1\.25f;' },
    @{ S = $coven; N = "AdamantCovenant"; P = 'GetDamage\(DamageClass\.Melee\) \+= 0\.12f;' },
    @{ S = $coven; N = "AdamantCovenant"; P = 'player\.statDefense \+= 25;' },
    @{ S = $coven; N = "AdamantCovenant"; P = 'fighter\.AccBonusMaxCombo \+= 5;' },
    @{ S = $coven; N = "AdamantCovenant"; P = 'AccTrailGainMult \*= 1\.30f;' })) {
    if ($pin.S -notmatch $pin.P) { throw "$($pin.N) must carry '$($pin.P)' (the sum of its parts, plus its own)." }
}
# The parts themselves, so the sums above stay sums.
if ($core -notmatch 'AccAuraDamage \+= 0\.30f;' -or $core -notmatch 'statDefense \+= 8;') { throw "Aegis Core: +30% aura damage, +8 defense." }
if ($ward -notmatch 'AccAuraPulseMult \*= 0\.70f;' -or $ward -notmatch 'AccAuraRadius \+= 0\.25f;' -or $ward -notmatch 'statDefense \+= 5;') { throw "Resonating Ward: pulses 30% faster, +25% radius, +5 defense." }
if ($bulw -notmatch 'AccAuraDamage \+= 0\.20f;' -or $bulw -notmatch 'AccAuraRadius \+= 0\.15f;' -or $bulw -notmatch 'statDefense \+= 12;') { throw "Eternal Bulwark: +20% aura damage, +15% radius, +12 defense." }

# --- Forged FROM their parts -------------------------------------------------------------------
if ($stone -notmatch 'AddIngredient<AegisCore>\(1\)' -or $stone -notmatch 'AddIngredient<ResonatingWard>\(1\)' -or $stone -notmatch 'ChlorophyteBar' -or $stone -notmatch 'TileID\.MythrilAnvil') { throw "The Wardstone is set from the Core and the Ward after Plantera (Chlorophyte, Mythril Anvil)." }
if ($coven -notmatch 'AddIngredient<Wardstone>\(1\)' -or $coven -notmatch 'AddIngredient<EternalBulwark>\(1\)' -or $coven -notmatch 'TileID\.LunarCraftingStation') { throw "The Adamant Covenant is forged from the Wardstone and the Bulwark at the Ancient Manipulator." }

# --- Absorption, both directions, in every family the pieces touch ------------------------------
$absorbs = [regex]::Match($family, "private static bool Absorbs\(int whole, int part\)(.*?)\n        \}", 'Singleline').Groups[1].Value
if ($absorbs -notmatch 'ItemType<AegisCore>\(\) \|\| whole == ModContent\.ItemType<ResonatingWard>\(\)[\s\S]*?ItemType<BulwarkCharm>\(\)') { throw "The Core and the Ward must absorb the Charm." }
foreach ($part in @("BulwarkCharm", "AegisCore", "ResonatingWard")) {
    if ($absorbs -notmatch "ItemType<Wardstone>\(\)[\s\S]*?ItemType<$part>\(\)") { throw "The Wardstone must absorb $part." }
}
foreach ($part in @("BulwarkCharm", "AegisCore", "ResonatingWard", "Wardstone", "EternalBulwark", "IronCovenant", "SanguineCovenant")) {
    if ($absorbs -notmatch "ItemType<AdamantCovenant>\(\)[\s\S]*?ItemType<$part>\(\)") { throw "The Adamant Covenant must absorb $part (the three covenants share the Bulwark)." }
}
if ($combo -notmatch 'ItemType<AdamantCovenant>\(\)' -or $crimson -notmatch 'ItemType<AdamantCovenant>\(\)') { throw "The Iron and Sanguine Covenants must refuse the Adamant Covenant too (all three contain the Bulwark)." }
foreach ($member in @(@{ N = "BulwarkCharm"; S = $charm }, @{ N = "AegisCore"; S = $core }, @{ N = "ResonatingWard"; S = $ward }, @{ N = "Wardstone"; S = $stone }, @{ N = "AdamantCovenant"; S = $coven })) {
    if ($member.S -notmatch 'ShieldFamily\.CanEquipTogether\(equippedItem, incomingItem\)') { throw "$($member.N) must route CanAccessoryBeEquippedWith through ShieldFamily." }
}
if ($bulw -notmatch 'CrimsonTrailFamily\.CanEquipTogether\(equippedItem, incomingItem\)\s*&&\s*ComboFamily\.CanEquipTogether\(equippedItem, incomingItem\)\s*&&\s*ShieldFamily\.CanEquipTogether\(equippedItem, incomingItem\)') { throw "The Eternal Bulwark belongs to all three families and must AND the three checks." }

# --- Their own sprites, from the generator ------------------------------------------------------
foreach ($png in @("Wardstone.png", "AdamantCovenant.png")) {
    if (-not (Test-Path (Join-Path $accDir $png))) { throw "$png is missing; run tools\gen_items.ps1." }
}
$gen = Get-Content -Raw (Join-Path $repoRoot "tools\gen_items.ps1")
if ($gen -notmatch "'Wardstone'=@\(" -or $gen -notmatch "'Adamant'=@\(" -or $gen -notmatch [regex]::Escape("elseif (`$n -match 'Wardstone') { `$k='prism' }") -or $gen -notmatch [regex]::Escape("elseif (`$n -match 'AdamantCovenant') { `$k='medal' }")) { throw "The generator paints the Wardstone as a cut stone (prism) and the Adamant Covenant as a medal, with their own palettes -- the family is all plates otherwise." }

Write-Host "Shield family source smoke test passed."

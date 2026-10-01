$ErrorActionPreference = "Stop"

# THE CURSE FAMILY (2026-09-24, the Cursed Mage pass): the Cursed Mage's accessories are ONE
# family with two combined tiers, the mirror of the Well, Shield, Crimson Trail and Combo families:
#
#   Cursed Talisman ─┬─ Pact Seal ───────┐
#                    └─ Blighted Heart ──┴─ Ruinstone ─┐
#   Eternal Grimoire ──────────────────────────────────┴─ Covenant of Ruin
#
# A combined piece gives what its parts gave in ONE slot -- the Talisman counted once -- and
# refuses to be equipped next to anything it absorbs. The two covenants both carry the Grimoire,
# so they refuse each other.
#
# CORRUPTION AND A CURSE, NOTHING ELSE (2026-09-30). The owner: "los accesorios te daran
# corrupcion, solo que aparte de corrupcion te daran efectos negativos". Every curse accessory is
# worn Corruption (what you wear carries it all now; the weapons build none) and a curse of its own
# -- the Talisman's shackle takes a tenth of your speed, the Seal's pact a quarter of your potions'
# healing, the Heart 30 of your life, the Weak Curse two defense, the Blood Curse 20 life -- and
# both bind a Cursed Mage alone. They carried Cursed Energy, magic damage, the Burst's and the
# Collapse's gifts until then; the Covenant keeps only the Grimoire's share besides.
#
# What the family replaced (2026-09-24): five loose pieces; the Weak Curse took only Rotten Chunks
# and the Blood Curse only Vertebrae, so each world could make only one of them.

$repoRoot = Split-Path -Parent $PSScriptRoot
$accDir = Join-Path $repoRoot "Content\Items\Accessories"
function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    Get-Content -Raw $path
}
function Get-Block($source, $signature) {
    return [regex]::Match($source, [regex]::Escape($signature) + "[\s\S]+?\n {8}\}").Value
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
if ($charm -notmatch 'cursed\.BaseCorruption \+= 25;\s*cursed\.CurseSpeed \+= 0\.10f;') { throw "Cursed Talisman: 25 worn Corruption, and a tenth of your speed." }
foreach ($half in @(@{ N = "PactSeal"; S = $seal }, @{ N = "BlightedHeart"; S = $heart })) {
    if ($half.S -notmatch "// The Talisman's share\s*cursed\.BaseCorruption \+= 25;\s*cursed\.CurseSpeed \+= 0\.10f;") { throw "$($half.N) gives what the Talisman gave (it absorbs it)." }
}
if ($seal -notmatch "// The Seal's own\s*cursed\.BaseCorruption \+= 35;\s*cursed\.CurseHealing \+= 0\.25f;") { throw "Pact Seal: 35 more Corruption (60 in all), and healing potions heal a quarter less." }
if ($heart -notmatch "// The Heart's own\s*cursed\.BaseCorruption \+= 35;\s*cursed\.CurseLife \+= 30;") { throw "Blighted Heart: 35 more Corruption (60 in all), paid with 30 of your life." }

# --- The combined pieces carry what their parts carried, in one slot -----------------------------------
foreach ($pin in @(
    @{ S = $stone; N = "Ruinstone";    P = "// The Talisman's share, once\s*cursed\.BaseCorruption \+= 25;\s*cursed\.CurseSpeed \+= 0\.10f;" },
    @{ S = $stone; N = "Ruinstone";    P = "// The Seal's share\s*cursed\.BaseCorruption \+= 35;\s*cursed\.CurseHealing \+= 0\.25f;" },
    @{ S = $stone; N = "Ruinstone";    P = "// The Heart's share\s*cursed\.BaseCorruption \+= 35;\s*cursed\.CurseLife \+= 30;" },
    @{ S = $coven; N = "RuinCovenant"; P = "// Cursed Mage \(the Ruinstone's share\)\s*cursed\.BaseCorruption \+= 95;\s*cursed\.CurseSpeed \+= 0\.10f;\s*cursed\.CurseHealing \+= 0\.25f;\s*cursed\.CurseLife \+= 30;" },
    @{ S = $coven; N = "RuinCovenant"; P = 'player\.GetDamage\(DamageClass\.Magic\) \+= 0\.14f;' },
    @{ S = $coven; N = "RuinCovenant"; P = 'player\.statManaMax2 \+= 60;' },
    @{ S = $coven; N = "RuinCovenant"; P = '// Cursed Mage \(the Grimoire''s share\)\s*cursed\.BaseCorruption \+= 35;' },
    @{ S = $coven; N = "RuinCovenant"; P = 'elem\.AccSwitchCooldownCut \+= 15;' },
    @{ S = $coven; N = "RuinCovenant"; P = 'elem\.AccSurgeBonusTicks \+= 120;' },
    @{ S = $coven; N = "RuinCovenant"; P = 'necro\.AccReserveMult \*= 0\.80f;' },
    @{ S = $coven; N = "RuinCovenant"; P = 'necro\.AccManaDrainMult \*= 0\.70f;' },
    @{ S = $coven; N = "RuinCovenant"; P = 'InfinityMagePlayer>\(\)\.AccBrimDamage \+= 0\.05f;' })) {
    if ($pin.S -notmatch $pin.P) { throw "$($pin.N) must carry '$($pin.P)' (the sum of its parts)." }
}
# The Grimoire's own numbers, so the Covenant's copy of them stays a copy.
if ($grim -notmatch 'player\.GetDamage\(DamageClass\.Magic\) \+= 0\.14f;' -or $grim -notmatch 'player\.statManaMax2 \+= 60;' -or $grim -notmatch 'elem\.AccSwitchCooldownCut \+= 15;' -or $grim -notmatch 'elem\.AccSurgeBonusTicks \+= 120;' -or $grim -notmatch 'BaseCorruption \+= 35;' -or $grim -notmatch 'necro\.AccReserveMult \*= 0\.80f;' -or $grim -notmatch 'necro\.AccManaDrainMult \*= 0\.70f;' -or $grim -notmatch 'AccBrimDamage \+= 0\.05f;') {
    throw "The Eternal Grimoire changed; the Covenant of Ruin copies its share -- update both."
}

# --- Nothing but Corruption and curses: no old gift survives, and every curse goes through the hooks ------
$curseMembers = @(@{ N = "CursedTalisman"; S = $charm }, @{ N = "PactSeal"; S = $seal }, @{ N = "BlightedHeart"; S = $heart }, @{ N = "Ruinstone"; S = $stone }, @{ N = "RuinCovenant"; S = $coven }, @{ N = "WeakCurse"; S = $weak }, @{ N = "BloodCurse"; S = $blood })
foreach ($member in $curseMembers) {
    if ($member.S -match 'AccEnergyRegen|AccCorruptionGain|AccBurst|AccCollapse|AccEnergyDiscount|AccCurseDamage|player\.statLifeMax2|player\.statDefense|player\.moveSpeed') {
        throw "$($member.N) must give Corruption and a curse only, and take its curse through the Cursed Mage's hooks (they bind a Cursed Mage alone)."
    }
}
foreach ($member in @(@{ N = "CursedTalisman"; S = $charm }, @{ N = "PactSeal"; S = $seal }, @{ N = "BlightedHeart"; S = $heart }, @{ N = "Ruinstone"; S = $stone }, @{ N = "WeakCurse"; S = $weak }, @{ N = "BloodCurse"; S = $blood })) {
    if ($member.S -match 'GetDamage|statManaMax2') { throw "$($member.N) gives no plain power any more: its Corruption is the reward." }
}

# --- The curses bind a Cursed Mage alone, and the mechanic takes each ---------------------------------------
$equips = Get-Block $player "public override void PostUpdateEquips()"
$apply = Get-Block $player "private void ApplyCurses()"
$heal = Get-Block $player "public override void GetHealLife(Item item, bool quickHeal, ref int healValue)"
if ($equips -notmatch 'if \(!IsActiveCursedMage\(\)\)\s*\{\s*return;\s*\}\s*ApplyCurses\(\);') { throw "The curses apply in PostUpdateEquips, for a Cursed Mage alone." }
if ($apply -notmatch 'Player\.moveSpeed -= CurseSpeed;' -or $apply -notmatch 'Player\.statLifeMax2 -= CurseLife;' -or $apply -notmatch 'Player\.statDefense -= CurseDefense;') { throw "ApplyCurses takes the speed, the life and the defense the curses ask." }
if ($heal -notmatch 'CurseHealing > 0f && IsActiveCursedMage\(\)' -or $heal -notmatch 'healValue = \(int\)\(healValue \* \(1f - CurseHealing\)\);') { throw "The Pact Seal's curse cuts a potion's healing, for a Cursed Mage alone." }
$reset = Get-Block $player "public override void ResetEffects()"
foreach ($hook in @("CurseSpeed = 0f;", "CurseHealing = 0f;", "CurseLife = 0;", "CurseDefense = 0;")) {
    if ($reset -notmatch [regex]::Escape($hook)) { throw "ResetEffects must clear '$hook' -- a curse would stack forever." }
}
if ($player -notmatch 'public int WornCorruption =>\s*IsActiveCursedMage\(\)') { throw "The worn Corruption binds a Cursed Mage alone, like the curses: on anyone else a curse piece is inert." }
# The hooks the family pulled are the sets' now (Ruinsworn's Burst, Blightweave's Collapse line).
if ($player -notmatch '\+ AccBurstPower\s' -or $player -notmatch '\(1f \+ AccBurstDuration\)' -or $player -notmatch 'AccBurstRefund\);' -or $player -notmatch 'CursedCorruption\.CollapseLine\(HasCurse\("Malediction"\), AccCollapseHeadroom\)') {
    throw "CursedMagePlayer must still read the Burst's power, its duration and its refund, and the Collapse's headroom (the sets pull them)."
}
if ($weapon -notmatch 'cursed\.CursedEnergy >= cursed\.EnergyCostOf\(EnergyCost\)' -or $weapon -notmatch 'cursed\.ConsumeEnergy\(cursed\.EnergyCostOf\(EnergyCost\)\)' -or $player -notmatch 'return System\.Math\.Max\(1, cost\);') {
    throw "The curse weapons spend their cost, never under one."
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

# --- The two loose curses: Corruption and a curse, from either world's chunks -------------------------------
if ($weak -notmatch 'cursedPlayer\.BaseCorruption \+= 20;\s*cursedPlayer\.CurseDefense \+= 2;' -or $weak -notmatch 'ItemID\.RottenChunk' -or $weak -notmatch 'ItemID\.Vertebrae') { throw "The Weak Curse: 20 worn Corruption for two points of defense, from either evil's chunks." }
if ($blood -notmatch 'cursedPlayer\.BaseCorruption \+= 45;\s*cursedPlayer\.CurseLife \+= 20;' -or $blood -notmatch 'ItemID\.RottenChunk' -or $blood -notmatch 'ItemID\.Vertebrae') { throw "The Blood Curse: 45 worn Corruption for 20 of your life, from either evil's chunks." }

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
if ($hjson -match "Adds 10 base corruption|Adds 35 base corruption|\+70 base Corruption|every cast builds|\+1 Cursed Energy a second|Curse spells cost 1 less|Curse spells deal 10% more") { throw "A curse tooltip still promises the old gifts or numbers." }
foreach ($line in @("+25 worn Corruption", "+60 worn Corruption", "+95 worn Corruption", "+130 worn Corruption", "+20 worn Corruption", "+45 worn Corruption",
                    "Curse: -10% movement speed", "healing potions heal 25% less", "Curse: -2 defense", "Curse: -20 maximum life")) {
    if ($hjson -notmatch [regex]::Escape($line)) { throw "The curse tooltips must say what they carry and cost: '$line' is missing." }
}

Write-Host "Hex family source smoke test passed."

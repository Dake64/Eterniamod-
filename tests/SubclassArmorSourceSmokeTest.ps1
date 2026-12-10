$ErrorActionPreference = "Stop"

# Every PLAYABLE subclass should have a hardmode armour set whose bonus deepens its own
# signature mechanic. "Playable" is the v1 allowlist: only three subclasses per base class are
# unlocked (the rest are hidden until a later version -- see PassiveTreeV1Visibility). Building
# armour for a hidden subclass is a trap: it is craftable, but its subclass-gated bonus can
# never trigger, because no one can become that subclass yet.
#
# Pre-hardmode is per BASE CLASS (subclasses do not exist before the Wall of Flesh), so it is
# out of scope here -- with one exception: the Ritualist (2026-09-30), the Cursed path's rung
# before the Wall, which gates on the Cursed Energy (Dark Ritual) instead of on a subclass.

$repoRoot = Split-Path -Parent $PSScriptRoot
$armorDir = Join-Path $repoRoot "Content\Items\Armor"

$allArmor =
    (Get-ChildItem -File $armorDir -Filter "*Set.cs" |
        ForEach-Object { Get-Content -Raw $_.FullName }) -join "`n"

# The twelve v1-playable subclasses -> a proof that a set reaches that subclass's mechanic,
# either an Acc* hook the mechanic reads, or a live read of its state gated by IsActive<Sub>.
$playable = @(
    @{ Sub = "Swordsman";         Proof = "CrimsonTrailPlayer" },
    @{ Sub = "Fighter";           Proof = "FighterPlayer" },
    @{ Sub = "Guardian";          Proof = "GuardianPlayer" },
    @{ Sub = "Elementalist";      Proof = "ElementalistPlayer" },
    @{ Sub = "Cursed Mage";       Proof = "CursedMagePlayer" },
    @{ Sub = "Infinity Mage";     Proof = "InfinityMagePlayer" },
    @{ Sub = "Energy Gunner";     Proof = "EnergyShooterPlayer" },
    @{ Sub = "Archer";            Proof = "ArcherPlayer" },
    @{ Sub = "Gunslinger";        Proof = "GunslingerPlayer" },
    @{ Sub = "Beast Tamer";       Proof = "BeastTamerPlayer" },
    @{ Sub = "Advanced Summoner"; Proof = "AdvancedSummonerPlayer" },
    @{ Sub = "Tech Summoner";     Proof = "TechSummonerPlayer" }
)

foreach ($e in $playable) {
    if ($allArmor -notmatch [regex]::Escape($e.Proof)) {
        throw ("No hardmode armour set reaches the playable subclass $($e.Sub) " +
            "(expected a reference to '$($e.Proof)').")
    }
}

# The three sets added this session, each as helm/chest/greaves (or the mage equivalent).
foreach ($set in @(
    @{ Name = "Ironknuckle"; Pieces = @("Helm", "Chest", "Greaves") },
    @{ Name = "Wardplate";   Pieces = @("Helm", "Chest", "Greaves") },
    @{ Name = "Everflow";    Pieces = @("Crown", "Robe", "Leggings") })) {

    foreach ($piece in $set.Pieces) {
        if ($allArmor -notmatch "class $($set.Name)$piece") {
            throw "The $($set.Name) set is missing its $piece piece."
        }
    }
}

# A set that reads live state must GATE on being that subclass, or its bonus leaks to anyone
# wearing it -- which would make it a generic stat block again.
foreach ($gate in @("IsActiveInfinityMage", "IsActiveCursedMage", "IsActiveElementalist", "IsActiveEnergyGunner", "IsActiveAdvancedSummoner", "IsActiveBeastTamer", "IsActiveTechSummoner")) {
    if ($allArmor -notmatch "$gate\(\)") {
        throw "A state-reading subclass set must gate its bonus behind $gate()."
    }
}

# --- A ladder LOOKS like a ladder (2026-09-17) ----------------------------------------------
# Owner: "las armaduras del hardmode del peleador no podrias hacerlas diferente el sprite? por
# ejemplo la del espadachin se ven todas diferentes... que no se parecieran a las de pre-
# hardmode". The three Fighter hardmode sets were three grey suits, two of them in the
# pre-hardmode set's silhouette. Rule, read from the generator's set table (tools/gen_armor.ps1,
# the single source of every set's families and palette): within a subclass's ladder -- the
# pre-hardmode set it wears included -- any two sets differ in at least two of their three
# piece families AND are painted apart: a different hue (when both have one), a different
# saturation or lightness, or accents of a different hue. Three greys with different shapes
# read as one set; one shape in three colours reads as one set.
$gen = Get-Content -Raw (Join-Path $repoRoot "tools\gen_armor.ps1")
function SetRow($name) {
    $m = [regex]::Match($gen, "@\{n='$name';[^\n]*helm='([^']*)';\s*hopt='([^']*)';\s*chest='([^']*)';(?:\s*ctorso='[^']*';)?\s*legs='([^']*)';\s*m='([0-9A-Fa-f]{6})';[^\n]*a='([0-9A-Fa-f]{6})'")
    if (-not $m.Success) { throw "tools/gen_armor.ps1 has no set row for $name." }
    @{ Name = $name; Helm = $m.Groups[1].Value + "/" + $m.Groups[2].Value; Chest = $m.Groups[3].Value; Legs = $m.Groups[4].Value; Main = $m.Groups[5].Value; Accent = $m.Groups[6].Value }
}
function Hsl($hex) {
    $r = [Convert]::ToInt32($hex.Substring(0, 2), 16) / 255.0; $g = [Convert]::ToInt32($hex.Substring(2, 2), 16) / 255.0; $b = [Convert]::ToInt32($hex.Substring(4, 2), 16) / 255.0
    $max = [Math]::Max($r, [Math]::Max($g, $b)); $min = [Math]::Min($r, [Math]::Min($g, $b)); $l = ($max + $min) / 2.0
    if ($max -eq $min) { return @{ H = 0.0; S = 0.0; L = $l } }
    $d = $max - $min
    $s = if ($l -gt 0.5) { $d / (2.0 - $max - $min) } else { $d / ($max + $min) }
    $h = if ($max -eq $r) { (($g - $b) / $d) % 6 } elseif ($max -eq $g) { (($b - $r) / $d) + 2 } else { (($r - $g) / $d) + 4 }
    $h = $h * 60.0; if ($h -lt 0) { $h += 360.0 }
    @{ H = $h; S = $s; L = $l }
}
function HueGap($a, $b) { $d = [Math]::Abs($a - $b); [Math]::Min($d, 360.0 - $d) }
function PaintedApart($a, $b) {
    $ma = Hsl $a.Main; $mb = Hsl $b.Main; $aa = Hsl $a.Accent; $ab = Hsl $b.Accent
    if ($ma.S -ge 0.10 -and $mb.S -ge 0.10 -and (HueGap $ma.H $mb.H) -ge 30) { return $true }
    if ([Math]::Abs($ma.S - $mb.S) -ge 0.18) { return $true }
    if ([Math]::Abs($ma.L - $mb.L) -ge 0.20) { return $true }
    if ((HueGap $aa.H $ab.H) -ge 40) { return $true }
    $false
}
foreach ($ladder in @(
    @{ Sub = "Fighter";   Sets = @("Steelbound", "Ironknuckle", "Ironchain", "Titanfist") },
    @{ Sub = "Swordsman"; Sets = @("Hemocarnage", "Gorewrought", "Carnifex") },
    # The Guardian's (2026-09-18): Wardplate, Aegis Bulwark, and Rampart -- the third rung, a
    # bucket helm with a lit cross-visor (greathelm/cross), dark iron, over Steelbound's plate.
    @{ Sub = "Guardian";  Sets = @("Steelbound", "Wardplate", "AegisBulwark", "Rampart") },
    # The Infinity Mage's (2026-09-23): Manaweave -- the plain Mage's own wizard hat, purple with
    # a gold rune, because the subclass IS the Mage perfected -- then Everflow (the teal
    # diadem), then Boundless (the diadem under a halo, luminous blue-white over a cape).
    @{ Sub = "Infinity Mage"; Sets = @("Manaweave", "Everflow", "Boundless") },
    # The Cursed Mage's (2026-09-24): Hexbinder -- a crooked witch's hat (a family of its own),
    # deep violet with a lit buckle -- then Blightweave (the tattered green hood), then Ruinsworn
    # (a black-crimson cowl the horns have grown through, over a cape). Violet, blight, ruin.
    # Since 2026-09-30 the ladder has a pre-hardmode rung for the Dark Ritual path: Ritualist, a
    # charcoal hood whose veil hangs past the chin (deephood/veil) over a bone-trimmed mantle.
    @{ Sub = "Cursed Mage"; Sets = @("Ritualist", "Hexbinder", "Blightweave", "Ruinsworn") },
    # The Elementalist's (2026-09-24): Attuner -- a wrapped headcloth with a sky stone and a
    # feather (a family of its own), ochre under an ivory mantle -- then Prismatic (the wide pale
    # hood), then Quintessence (a gold circlet set with five crystals, one per element, over a
    # sapphire robe and a gold cape). The wanderer, the prism, the five crowned.
    @{ Sub = "Elementalist"; Sets = @("Attuner", "Prismatic", "Quintessence") },
    # The Archer's (2026-10-02), over the Ranger's pre-hardmode Hunter's Garb (a feathered hood):
    # Stalker -- a hunter's cap cocked forward with a long red feather (a family of its own), in
    # charcoal leather and tall boots -- then the Hawkeye Garb (the monocle'd hood, now under a
    # short cloak: it shared the Hunter's Garb's whole cut, chest and legs), then Sunhawk (a
    # bronze raptor's helm with a golden beak, a cream cloak over plate). The mark, the eye, the hawk.
    @{ Sub = "Archer"; Sets = @("HuntersGarb", "Stalker", "HawkeyeGarb", "Sunhawk") },
    # The Gunslinger's (2026-10-07): the Duelist (a tricorne, a crimson coat with tails), the
    # Gunslinger Rig (the brim hat and the duster), the Marshal (a tall pale hat with the star, a
    # bone-white duster over a gold harness). The sight, the rhythm, the called shot.
    @{ Sub = "Gunslinger"; Sets = @("Duelist", "GunslingerRig", "Marshal") },
    # The Energy Gunner's (2026-12-05, step 3 of D-051): Coilwright (a leather cap with copper
    # goggles, copper coils on the shoulders), the Reactor Suit (the round optic with its antenna),
    # the Fusion Exo (a closed white helm with one wide orange visor, plates). The cycle, the
    # Discharge, the red line.
    @{ Sub = "Energy Gunner"; Sets = @("Coilwright", "ReactorSuit", "FusionExo") },
    # The Advanced Summoner's (2026-12-06, step 3 of D-052): the Herald (a soft royal-blue cap with a
    # parchment roll and a cloth tail, a mantle), the Legion Regalia (the gold ritual mask under a
    # halo, a violet cape), the Ascendant (an ivory cap crowned with rays of light, an ivory robe).
    # The bar, the Ascension, the army.
    @{ Sub = "Advanced Summoner"; Sets = @("Herald", "LegionRegalia", "Ascendant") },
    # The Beast Tamer's (2026-12-08, step 7 of D-053): the Wildstalker (a wolf-pelt hood with its ears
    # still on, a ragged coat, olive), the Alphahide (the tusked beast skull, hide, brown), the Primeval
    # (the skull crowned with antlers, its socket lit green, jade plate). The blood, the pack, the form.
    @{ Sub = "Beast Tamer"; Sets = @("Wildstalker", "Alphahide", "Primeval") },
    # The Tech Summoner's (2026-12-10, step 6 of D-054): the Salvager (a welder's mask flipped down,
    # hazard yellow, over a leather cap; a soot-leather rig), the Exoframe (the round optic with its
    # visor, teal chitin), the Dreadnought (a war machine's box head with one red eye, gunmetal
    # pauldrons). The scrap, the suit, the arsenal.
    @{ Sub = "Tech Summoner"; Sets = @("Salvager", "Exoframe", "Dreadnought") })) {
    $rows = @($ladder.Sets | ForEach-Object { SetRow $_ })
    for ($i = 0; $i -lt $rows.Count; $i++) {
        for ($j = $i + 1; $j -lt $rows.Count; $j++) {
            $a = $rows[$i]; $b = $rows[$j]
            $differ = 0
            if ($a.Helm -ne $b.Helm) { $differ++ }
            if ($a.Chest -ne $b.Chest) { $differ++ }
            if ($a.Legs -ne $b.Legs) { $differ++ }
            if ($differ -lt 2) { throw "$($ladder.Sub) ladder: $($a.Name) and $($b.Name) share $((3 - $differ)) of 3 piece families ($($a.Helm) / $($a.Chest) / $($a.Legs) vs $($b.Helm) / $($b.Chest) / $($b.Legs)); a ladder's sets must differ in at least two." }
            if (-not (PaintedApart $a $b)) { throw "$($ladder.Sub) ladder: $($a.Name) ($($a.Main), accent $($a.Accent)) and $($b.Name) ($($b.Main), accent $($b.Accent)) are painted alike (same hue, saturation, lightness and accent hue); a ladder's sets must be painted apart." }
        }
    }
}

# And across the whole Warrior wardrobe the HEAD is what you see first: no two Warrior sets
# share a helm (family + option). Owner, on Titanfist with the demonhorn helm: "la de titanfist
# se parece a la de hemocarnage" -- same horns, different colour, read as the same set.
$warriorSets = @("Steelbound", "Ironknuckle", "Wardplate", "Ironchain", "Titanfist", "Hemocarnage", "Gorewrought", "Carnifex", "AegisBulwark", "Rampart")
$helms = @{}
foreach ($name in $warriorSets) {
    $row = SetRow $name
    if ($helms.ContainsKey($row.Helm)) { throw "Warrior sets $($helms[$row.Helm]) and $name share the helm '$($row.Helm)'; the head is what you see first, so every Warrior set gets its own." }
    $helms[$row.Helm] = $name
}

# Rampart (2026-09-18): the Guardian's definitive set, the same rung as Titanfist and Carnifex
# (Beetle Husks + Nullsteel + Souls of Might). Its set bonus pulls the Bastion hooks -- the
# first equipment to -- and every piece adds defense, which the aura and the Retaliation turn
# into damage.
$rampart = Get-Content -Raw (Join-Path $repoRoot "Content\Items\Armor\RampartSet.cs")
foreach ($piece in @("RampartHelm", "RampartChest", "RampartGreaves")) {
    if ($rampart -notmatch "class $piece\s*:\s*WarriorArmor") { throw "The Rampart set is missing $piece." }
    if (-not (Test-Path (Join-Path $repoRoot "Content\Items\Armor\$piece.png"))) { throw "$piece has no icon; run tools\gen_armor.ps1." }
}
if ($rampart -notmatch 'guardian\.AccBastionDurationMult \*= 1\.25f;' -or $rampart -notmatch 'guardian\.AccRetaliationRadiusMult \*= 1\.25f;' -or $rampart -notmatch 'guardian\.AccGuardGainMult \*= 1\.2f;') { throw "Rampart's set bonus: the Bastion holds 25% longer, the Retaliation reaches 25% further, Guard builds 20% faster." }
if ($rampart -notmatch 'AddIngredient\(ItemID\.BeetleHusk, 6\)' -or $rampart -notmatch 'AddIngredient<NullsteelBar>\(8\)') { throw "Rampart is forged after Golem, from Beetle Husks and Nullsteel, like Titanfist and Carnifex." }
if ($gen -notmatch "@\{n='Rampart';[^\n]*helm='greathelm';\s*hopt='cross';") { throw "Rampart wears the bucket helm (greathelm/cross) in the generator's table." }
if ($gen -notmatch [regex]::Escape("'cross'  { Fill `$g 6 (4+`$dy) 14 (4+`$dy) 'B';")) { throw "The greathelm's cross option draws the wider rim that gives Rampart its own silhouette." }

# The Mage's wardrobe, like the Warrior's: no two sets share a helm (family + option).
$mageSets = @("Emberweave", "Everflow", "Prismatic", "Blightweave", "LichRegalia", "Manaweave", "Boundless", "Ritualist", "Hexbinder", "Ruinsworn", "Attuner", "Quintessence")
$mageHelms = @{}
foreach ($name in $mageSets) {
    $row = SetRow $name
    if ($mageHelms.ContainsKey($row.Helm)) { throw "Mage sets $($mageHelms[$row.Helm]) and $name share the helm '$($row.Helm)'; every Mage set gets its own head." }
    $mageHelms[$row.Helm] = $name
}

# The Infinity Mage's ladder (2026-09-23): each rung reaches a DIFFERENT half of the loop through
# the mechanic's own hooks, gated on being the subclass. Manaweave feeds the WELL (it fills
# faster and holds longer), Everflow pays off the BRIM, Boundless is the OVERLOAD (longer,
# harder, and a quarter more of the well survives it).
$manaweave = Get-Content -Raw (Join-Path $repoRoot "Content\Items\Armor\ManaweaveSet.cs")
$boundless = Get-Content -Raw (Join-Path $repoRoot "Content\Items\Armor\BoundlessSet.cs")
foreach ($piece in @(@{ Src = $manaweave; Name = "ManaweaveHat" }, @{ Src = $manaweave; Name = "ManaweaveRobe" }, @{ Src = $manaweave; Name = "ManaweaveLeggings" },
                     @{ Src = $boundless; Name = "BoundlessCrown" }, @{ Src = $boundless; Name = "BoundlessRobe" }, @{ Src = $boundless; Name = "BoundlessLeggings" })) {
    if ($piece.Src -notmatch "class $($piece.Name)\s*:\s*MageArmor") { throw "The Infinity Mage's ladder is missing $($piece.Name)." }
    if (-not (Test-Path (Join-Path $repoRoot "Content\Items\Armor\$($piece.Name).png"))) { throw "$($piece.Name) has no icon; run tools\gen_armor.ps1." }
}
foreach ($set in @(@{ Name = "Manaweave"; Src = $manaweave }, @{ Name = "Boundless"; Src = $boundless })) {
    if ($set.Src -notmatch 'if \(!mage\.IsActiveInfinityMage\(\)\)\s*\{\s*return;') { throw "The $($set.Name) set bonus must gate on being an Infinity Mage before it touches the loop." }
}
if ($manaweave -notmatch 'mage\.AccOverflowGainMult \*= 1\.20f;' -or $manaweave -notmatch 'mage\.AccOverflowDecayMult \*= 0\.80f;') { throw "Manaweave feeds the well: Overflow builds 20% faster and settles 20% slower." }
if ($boundless -notmatch 'mage\.AccOverloadDurationMult \*= 1\.25f;' -or $boundless -notmatch 'mage\.AccOverloadPower \+= 0\.10f;' -or $boundless -notmatch 'mage\.AccOverloadKeep \+= 0\.25f;') { throw "Boundless is the Overload: 25% longer, 10% harder, a quarter more of the well kept." }
if ($manaweave -notmatch 'ArmorIDs\.Head\.Sets\.DrawHatHair\[Item\.headSlot\] = true;') { throw "Manaweave's head is a HAT: vanilla draws the hair under a hat's brim (DrawHatHair)." }
if ($boundless -notmatch 'AddIngredient\(ItemID\.SpectreBar, 8\)' -or $boundless -notmatch 'AddIngredient<NullsteelBar>\(8\)') { throw "Boundless is forged after Golem, from Spectre and Nullsteel, the rung of Rampart and Carnifex." }
if ($gen -notmatch "@\{n='Manaweave';[^\n]*helm='wizardhat';" -or $gen -notmatch "    'wizardhat' \{") { throw "Manaweave wears the wizard hat (a family of its own in the generator)." }
if ($gen -notmatch "@\{n='Boundless';[^\n]*helm='diadem';\s*hopt='halo';" -or $gen -notmatch 'if \(\$opt -eq ''halo''\)') { throw "Boundless wears the diadem under a halo (diadem/halo in the generator)." }

# The Cursed Mage's ladder (2026-09-24): each rung reaches a DIFFERENT part of the loop through
# the mechanic's own hooks, gated on being the subclass. Hexbinder is the CLIMB (the Corruption
# comes back faster after a Burst, energy comes back faster), Blightweave the EDGE (worn Corruption, the Collapse
# line higher), Ruinsworn the BURST (harder, wider, more energy back). Blightweave was +55 worn
# Corruption for anyone, ungated, and nothing else.
$hexbinder = Get-Content -Raw (Join-Path $repoRoot "Content\Items\Armor\HexbinderSet.cs")
$blightweave = Get-Content -Raw (Join-Path $repoRoot "Content\Items\Armor\BlightweaveSet.cs")
$ruinsworn = Get-Content -Raw (Join-Path $repoRoot "Content\Items\Armor\RuinswornSet.cs")
foreach ($piece in @(@{ Src = $hexbinder; Name = "HexbinderHat" }, @{ Src = $hexbinder; Name = "HexbinderRobe" }, @{ Src = $hexbinder; Name = "HexbinderLeggings" },
                     @{ Src = $ruinsworn; Name = "RuinswornHood" }, @{ Src = $ruinsworn; Name = "RuinswornRobe" }, @{ Src = $ruinsworn; Name = "RuinswornLeggings" })) {
    if ($piece.Src -notmatch "class $($piece.Name)\s*:\s*MageArmor") { throw "The Cursed Mage's ladder is missing $($piece.Name)." }
    if (-not (Test-Path (Join-Path $repoRoot "Content\Items\Armor\$($piece.Name).png"))) { throw "$($piece.Name) has no icon; run tools\gen_armor.ps1." }
}
foreach ($set in @(@{ Name = "Hexbinder"; Src = $hexbinder }, @{ Name = "Blightweave"; Src = $blightweave }, @{ Name = "Ruinsworn"; Src = $ruinsworn })) {
    if ($set.Src -notmatch 'if \(!cursed\.IsActiveCursedMage\(\)\)\s*\{\s*return;') { throw "The $($set.Name) set bonus must gate on being a Cursed Mage before it touches the loop." }
}
if ($hexbinder -notmatch 'cursed\.AccRegrowSpeed \+= 0\.20f;' -or $hexbinder -notmatch 'cursed\.AccEnergyRegen \+= 1;') { throw "Hexbinder is the climb: after a Burst the Corruption comes back 20% faster (the weapons build none since 2026-09-30), and a Cursed Energy more a second." }
# Ritualist (2026-09-30), the rung before the Wall, owner-approved: "+2 Cursed Energy a second" and
# Shadowflame on every curse spell, no price. No one is a Cursed Mage yet, so it gates on the
# Cursed Energy (Dark Ritual), not on the promotion; the pieces are Emberweave's budget.
$ritualist = Get-Content -Raw (Join-Path $repoRoot "Content\Items\Armor\RitualistSet.cs")
foreach ($piece in @("RitualistHood", "RitualistRobe", "RitualistLeggings")) {
    if ($ritualist -notmatch "class $piece\s*:\s*MageArmor") { throw "The Ritualist set is missing $piece." }
    if (-not (Test-Path (Join-Path $repoRoot "Content\Items\Armor\$piece.png"))) { throw "$piece has no icon; run tools\gen_armor.ps1." }
}
if ($ritualist -notmatch 'if \(!cursed\.EnergyUnlocked\)\s*\{\s*return;\s*\}\s*cursed\.AccEnergyRegen \+= 2;\s*cursed\.RitualShadowflame = true;') { throw "Ritualist: with the Cursed Energy, +2 of it a second and Shadowflame on every curse spell." }
foreach ($forge in @('AddRecipeGroup\("EterniaEvilBar", \d+\)', 'AddRecipeGroup\("EterniaEvilScale", \d+\)', 'AddTile\(TileID\.Anvils\)')) {
    if ([regex]::Matches($ritualist, $forge).Count -ne 3) { throw "Each Ritualist piece is forged before the Wall from either evil's bars and scales at an anvil, like the curse weapons of the same stretch." }
}
if ($ritualist -match 'CurseSpeed|CurseHealing|CurseLife|CurseDefense|statLifeMax2 -=') { throw "Ritualist has no price: the curses are the accessories' (the owner's choice)." }
if ($gen -notmatch "@\{n='Ritualist';[^\n]*helm='deephood';\s*hopt='veil';" -or $gen -notmatch "'veil'\s+\{ Rows \`$m") { throw "Ritualist wears the veiled hood (deephood/veil), an option that changes the silhouette." }
if ($blightweave -notmatch 'cursed\.BaseCorruption \+= 40;' -or $blightweave -notmatch 'cursed\.AccCollapseHeadroom \+= 10;') { throw "Blightweave is the edge: +40 worn Corruption, and the Collapse line 10 higher." }
if ($ruinsworn -notmatch 'cursed\.AccBurstPower \+= 0\.15f;' -or $ruinsworn -notmatch 'cursed\.AccBurstDuration \+= 0\.15f;' -or $ruinsworn -notmatch 'cursed\.AccBurstRefund \+= 20;') { throw "Ruinsworn is the Burst: its power 15% stronger and 15% longer, 20 more energy back." }
if ($hexbinder -notmatch 'ArmorIDs\.Head\.Sets\.DrawHatHair\[Item\.headSlot\] = true;') { throw "Hexbinder's head is a HAT: vanilla draws the hair under a hat's brim (DrawHatHair)." }
if ($hexbinder -notmatch 'AddRecipeGroup\("EterniaAdamantite", 10\)') { throw "Hexbinder is forged from the first bars the Wall opens (Adamantite/Titanium), Manaweave's rung." }
if ($ruinsworn -notmatch 'AddIngredient\(ItemID\.SpectreBar, 8\)' -or $ruinsworn -notmatch 'AddIngredient<NullsteelBar>\(8\)') { throw "Ruinsworn is forged after Golem, from Spectre and Nullsteel, the rung of Boundless and Rampart." }
if ($gen -notmatch "@\{n='Hexbinder';[^\n]*helm='witchhat';" -or $gen -notmatch "    'witchhat' \{") { throw "Hexbinder wears the witch's hat (a family of its own in the generator)." }
if ($gen -notmatch "@\{n='Ruinsworn';[^\n]*helm='deephood';\s*hopt='horns';" -or $gen -notmatch "        'horns'     \{") { throw "Ruinsworn wears the horned cowl (deephood/horns in the generator)." }

# The Elementalist's ladder (2026-09-24): each rung reaches a DIFFERENT part of the loop through
# the mechanic's own hooks, gated on being the subclass. Attuner is the ELEMENTAL LINK (every cast
# fills it more, and it fills on its own), Prismatic the MASTERY (it grows faster, a longer Surge),
# Quintessence the INFUSION (its missiles harder, the infusion longer, a fifth of the Link left
# behind). Prismatic was the only rung, and it did not gate. (Until 2026-10-01 they were the
# charge, the flow between five elements, and the Ultimate.)
$attuner = Get-Content -Raw (Join-Path $repoRoot "Content\Items\Armor\AttunerSet.cs")
$prismatic = Get-Content -Raw (Join-Path $repoRoot "Content\Items\Armor\PrismaticSet.cs")
$quintessence = Get-Content -Raw (Join-Path $repoRoot "Content\Items\Armor\QuintessenceSet.cs")
foreach ($piece in @(@{ Src = $attuner; Name = "AttunerWrap" }, @{ Src = $attuner; Name = "AttunerMantle" }, @{ Src = $attuner; Name = "AttunerLeggings" },
                     @{ Src = $quintessence; Name = "QuintessenceCrown" }, @{ Src = $quintessence; Name = "QuintessenceRobe" }, @{ Src = $quintessence; Name = "QuintessenceLeggings" })) {
    if ($piece.Src -notmatch "class $($piece.Name)\s*:\s*MageArmor") { throw "The Elementalist's ladder is missing $($piece.Name)." }
    if (-not (Test-Path (Join-Path $repoRoot "Content\Items\Armor\$($piece.Name).png"))) { throw "$($piece.Name) has no icon; run tools\gen_armor.ps1." }
}
foreach ($set in @(@{ Name = "Attuner"; Src = $attuner }, @{ Name = "Prismatic"; Src = $prismatic }, @{ Name = "Quintessence"; Src = $quintessence })) {
    if ($set.Src -notmatch 'if \(!elem\.IsActiveElementalist\(\)\)\s*\{\s*return;') { throw "The $($set.Name) set bonus must gate on being an Elementalist before it touches the loop." }
}
if ($attuner -notmatch 'elem\.AccLinkGain \+= 0\.25f;' -or $attuner -notmatch 'elem\.AccLinkRegen \+= 1f;') { throw "Attuner is the Link: every cast fills it 25% more, and it fills by 1 a second on its own." }
if ($prismatic -notmatch 'elem\.AccMasteryGain \+= 1f;' -or $prismatic -notmatch 'elem\.AccSurgeBonusTicks \+= 180;') { throw "Prismatic is the mastery: it grows twice as fast, and the Surge the infusion leaves lasts 3 seconds longer (it was the flow -- swaps far faster -- until the switch went, 2026-10-01)." }
if ($quintessence -notmatch 'elem\.AccInfusionPower \+= 0\.25f;' -or $quintessence -notmatch 'elem\.AccInfusionDuration \+= 0\.15f;' -or $quintessence -notmatch 'elem\.AccLinkKeep \+= 20f;') { throw "Quintessence is the infusion: its missiles 25% harder, the infusion 15% longer, 20 Link left behind." }
if ($attuner -notmatch 'ArmorIDs\.Head\.Sets\.DrawHatHair\[Item\.headSlot\] = true;') { throw "Attuner's head is a WRAP: vanilla draws the hair below it (DrawHatHair)." }
if ($quintessence -notmatch 'ArmorIDs\.Head\.Sets\.DrawFullHair\[Item\.headSlot\] = true;') { throw "Quintessence's head is a CROWN: the whole hair shows under it (DrawFullHair)." }
if ($attuner -notmatch 'AddRecipeGroup\("EterniaAdamantite", 10\)') { throw "Attuner is forged from the first bars the Wall opens (Adamantite/Titanium), Manaweave's and Hexbinder's rung." }
if ($quintessence -notmatch 'AddIngredient\(ItemID\.SpectreBar, 8\)' -or $quintessence -notmatch 'AddIngredient<NullsteelBar>\(8\)') { throw "Quintessence is forged after Golem, from Spectre and Nullsteel, the rung of Boundless and Ruinsworn." }
if ($gen -notmatch "@\{n='Attuner';[^\n]*helm='turban';" -or $gen -notmatch "    'turban' \{") { throw "Attuner wears the wrapped headcloth (a family of its own in the generator)." }
if ($gen -notmatch "@\{n='Quintessence';[^\n]*helm='elementcrown';" -or $gen -notmatch "    'elementcrown' \{") { throw "Quintessence wears the crown of the four (a family of its own in the generator)." }
$crown = [regex]::Match($gen, "    'elementcrown' \{[\s\S]+?\n    \}").Value
foreach ($tone in @("E0", "E1", "E2", "E3")) {
    if ($crown -notmatch "'$tone'") { throw "The crown of the four must carry every element's crystal (tone $tone)." }
}
if ($crown -match "'E4'") { throw "The crown carries four elements since 2026-10-01: no fifth crystal." }
# The crystals are the elements' own colours: the palette's tones and ElementalAttunement.ColorOf agree.
$numbers = Get-Content -Raw (Join-Path $repoRoot "Content\Progression\ElementalAttunement.cs")
$tones = [regex]::Match($gen, "E0=\(C '([0-9A-F]{6})'\); E1=\(C '([0-9A-F]{6})'\); E2=\(C '([0-9A-F]{6})'\); E3=\(C '([0-9A-F]{6})'\)")
if (-not $tones.Success) { throw "gen_armor's palette must carry the four element tones E0-E3." }
$elements = @("Fire", "Water", "Wind", "Earth")
for ($i = 0; $i -lt 4; $i++) {
    $hex = $tones.Groups[$i + 1].Value
    $rgb = "{0}, {1}, {2}" -f [Convert]::ToInt32($hex.Substring(0, 2), 16), [Convert]::ToInt32($hex.Substring(2, 2), 16), [Convert]::ToInt32($hex.Substring(4, 2), 16)
    if ($numbers -notmatch ([regex]::Escape($elements[$i]) + " => new Color\(" + [regex]::Escape($rgb) + "\)")) { throw "The crown's $($elements[$i]) crystal ($hex) is not the colour ElementalAttunement.ColorOf gives $($elements[$i])." }
}

# The Ranger's wardrobe, like the Warrior's and the Mage's: no two sets share a helm (family + option).
$rangerSets = @("HuntersGarb", "Stalker", "HawkeyeGarb", "Sunhawk", "Duelist", "GunslingerRig", "Marshal", "ReactorSuit")
$rangerHelms = @{}
foreach ($name in $rangerSets) {
    $row = SetRow $name
    if ($rangerHelms.ContainsKey($row.Helm)) { throw "Ranger sets $($rangerHelms[$row.Helm]) and $name share the helm '$($row.Helm)'; every Ranger set gets its own head." }
    $rangerHelms[$row.Helm] = $name
}

# The Archer's ladder (2026-10-02): each rung reaches a DIFFERENT part of the hunt through the
# mechanic's own hooks, gated on being the subclass. Stalker is the PREY (your arrows hit it harder,
# and every arrow that strikes it fills more Concentration), the Hawkeye Garb the RHYTHM
# (Concentration faster, the key resting less after the eye), Sunhawk the HAWK'S EYE (longer,
# harder, and some Concentration left behind). The Hawkeye Garb was the only rung, ungated: the
# bar and the Perfect Shot at once.
$stalker = Get-Content -Raw (Join-Path $repoRoot "Content\Items\Armor\StalkerSet.cs")
$hawkeye = Get-Content -Raw (Join-Path $repoRoot "Content\Items\Armor\HawkeyeGarbSet.cs")
$sunhawk = Get-Content -Raw (Join-Path $repoRoot "Content\Items\Armor\SunhawkSet.cs")
foreach ($piece in @(@{ Src = $stalker; Name = "StalkerCap" }, @{ Src = $stalker; Name = "StalkerJerkin" }, @{ Src = $stalker; Name = "StalkerLeggings" },
                     @{ Src = $sunhawk; Name = "SunhawkHelm" }, @{ Src = $sunhawk; Name = "SunhawkCuirass" }, @{ Src = $sunhawk; Name = "SunhawkGreaves" })) {
    if ($piece.Src -notmatch "class $($piece.Name)\s*:\s*RangerArmor") { throw "The Archer's ladder is missing $($piece.Name)." }
    if (-not (Test-Path (Join-Path $repoRoot "Content\Items\Armor\$($piece.Name).png"))) { throw "$($piece.Name) has no icon; run tools\gen_armor.ps1." }
}
foreach ($set in @(@{ Name = "Stalker"; Src = $stalker }, @{ Name = "Hawkeye Garb"; Src = $hawkeye }, @{ Name = "Sunhawk"; Src = $sunhawk })) {
    if ($set.Src -notmatch 'if \(!archer\.IsActiveArcher\(\)\)\s*\{\s*return;') { throw "The $($set.Name) set bonus must gate on being an Archer before it touches the hunt." }
}
if ($stalker -notmatch 'archer\.AccPreyBonus \+= 0\.10f;' -or $stalker -notmatch 'archer\.AccPreyFocusMult \+= 0\.50f;' -or
    $stalker -notmatch 'player\.setBonus = "Your arrows hit your prey 10% harder, and every arrow that strikes it fills 50% more Concentration";') {
    throw "Stalker is the prey: your arrows hit it 10% harder, and every arrow that strikes it fills 50% more Concentration."
}
if ($hawkeye -notmatch 'archer\.AccFocusRegenMult \*= 1\.40f;' -or $hawkeye -notmatch 'archer\.AccEyeRestCut \+= 120;' -or $hawkeye -match 'AccPerfectDamage' -or
    $hawkeye -notmatch '"Concentration fills 40% faster, and after your Hawk''s Eye closes the key rests 2 seconds less"') {
    throw "The Hawkeye Garb is the rhythm: Concentration 40% faster, and the key rests 2 seconds less after the Hawk's Eye (the Perfect Shot is Sunhawk's)."
}
if ($sunhawk -notmatch 'archer\.AccEyeBonusTicks \+= 60;' -or $sunhawk -notmatch 'archer\.AccPerfectDamage \+= 0\.15f;' -or $sunhawk -notmatch 'archer\.AccEyeKeep \+= 30f;' -or
    $sunhawk -notmatch 'player\.setBonus = "Your Hawk''s Eye lasts 1 second longer and its Perfect Shots hit 15% harder; when it closes, 30 Concentration stays";') {
    throw "Sunhawk is the Hawk's Eye: a second longer, its Perfect Shots 15% harder, and 30 Concentration left when it closes (1.5 s and 20% until the hunt's balance pass)."
}
if ($stalker -notmatch 'ArmorIDs\.Head\.Sets\.DrawHatHair\[Item\.headSlot\] = true;') { throw "Stalker's head is a CAP: vanilla draws the hair under it (DrawHatHair)." }
if ([regex]::Matches($stalker, 'AddRecipeGroup\("EterniaAdamantite", \d+\)').Count -ne 3) { throw "Stalker is forged from the first bars the Wall opens (Adamantite/Titanium), Attuner's and Hexbinder's rung." }
if ([regex]::Matches($sunhawk, 'AddIngredient\(ItemID\.ShroomiteBar, \d+\)').Count -ne 3 -or [regex]::Matches($sunhawk, 'AddIngredient<NullsteelBar>\(\d+\)').Count -ne 3) {
    throw "Sunhawk is forged after Golem, from Shroomite (the Ranger's bar) and Nullsteel, the rung of Quintessence and Ruinsworn."
}
if ($gen -notmatch "@\{n='Stalker';[^\n]*helm='huntercap';" -or $gen -notmatch "    'huntercap' \{") { throw "Stalker wears the hunter's cap (a family of its own in the generator)." }
if ($gen -notmatch "@\{n='Sunhawk';[^\n]*helm='hawkhelm';" -or $gen -notmatch "    'hawkhelm' \{") { throw "Sunhawk wears the raptor's helm (a family of its own in the generator)." }
foreach ($cape in @("HawkeyeGarbChest", "SunhawkCuirass")) {
    if (-not (Test-Path (Join-Path $repoRoot "Content\Items\Armor\$($cape)_Back.png"))) { throw "$cape wears a cloak: its _Back sheet is missing; run tools\gen_armor.ps1." }
}

# The Beast Tamer's ladder (2026-12-08, step 7 of D-053): each rung reaches a DIFFERENT part of
# the loop, gated on being the subclass. The Wildstalker is the BLOOD (Ferocity faster, and more
# for every prey that dies bleeding), the Alphahide the PACK (the creatures' life, the tamer whips'
# heal), the Primeval the FORM (two more creatures out, the form harder and longer). The Alphahide
# was the only rung until then: Ferocity and the form, any Summoner's, from Spooky Wood.
$wild = Get-Content -Raw (Join-Path $repoRoot "Content\Items\Armor\WildstalkerSet.cs")
$alpha = Get-Content -Raw (Join-Path $repoRoot "Content\Items\Armor\AlphahideSet.cs")
$prime = Get-Content -Raw (Join-Path $repoRoot "Content\Items\Armor\PrimevalSet.cs")
foreach ($piece in @(@{ Src = $wild; Name = "WildstalkerHood" }, @{ Src = $wild; Name = "WildstalkerCoat" }, @{ Src = $wild; Name = "WildstalkerBoots" },
                     @{ Src = $alpha; Name = "AlphahideHood" }, @{ Src = $alpha; Name = "AlphahideChest" }, @{ Src = $alpha; Name = "AlphahideGreaves" },
                     @{ Src = $prime; Name = "PrimevalSkull" }, @{ Src = $prime; Name = "PrimevalPlate" }, @{ Src = $prime; Name = "PrimevalGreaves" })) {
    if ($piece.Src -notmatch "class $($piece.Name)\s*:\s*SummonerArmor") { throw "The Beast Tamer's ladder is missing $($piece.Name)." }
    if (-not (Test-Path (Join-Path $repoRoot "Content\Items\Armor\$($piece.Name).png"))) { throw "$($piece.Name) has no icon; run tools\gen_armor.ps1." }
}
foreach ($set in @(@{ Name = "Wildstalker"; Src = $wild }, @{ Name = "Alphahide"; Src = $alpha }, @{ Name = "Primeval"; Src = $prime })) {
    if ($set.Src -notmatch 'if \(!tamer\.IsActiveBeastTamer\(\)\)\s*\{\s*return;') { throw "The $($set.Name) set bonus must gate on being a Beast Tamer before it touches the hunt." }
}
if ($wild -notmatch 'tamer\.AccFerocityGainMult \*= 1\.25f;' -or $wild -notmatch 'tamer\.AccPreyFill \+= 5f;' -or
    $wild -notmatch 'player\.setBonus = "Ferocity fills 25% faster, and every prey that dies bleeding gives 5 more";') {
    throw "The Wildstalker is the blood: Ferocity 25% faster, and 5 more for every prey that dies bleeding."
}
if ($alpha -notmatch 'tamer\.AccCreatureLife \+= 0\.20f;' -or $alpha -notmatch 'tamer\.AccWhipHeal \+= 0\.30f;' -or $alpha -match 'AccFerocityGainMult|AccFrenzyDamage' -or
    $alpha -notmatch 'player\.setBonus = "Your creatures have 20% more life, and your tamer whips heal 30% more";') {
    throw "The Alphahide is the pack: the creatures' life +20% and the tamer whips' heal +30% (Ferocity is the Wildstalker's, the form the Primeval's)."
}
if ($prime -notmatch 'player\.maxMinions \+= 2;' -or $prime -notmatch 'tamer\.AccFrenzyDamage \+= 0\.20f;' -or $prime -notmatch 'tamer\.AccFormBonusTicks \+= 120;' -or
    $prime -notmatch 'player\.setBonus = "\+2 minion slots, and the Primal Form hits 20% harder and lasts 2 seconds longer";') {
    throw "The Primeval is the form: two more slots, the PRIMAL FORM 20% harder and 2 seconds longer."
}
if ([regex]::Matches($wild, 'AddIngredient<GriffinFeather>\(\d+\)').Count -ne 3 -or [regex]::Matches($wild, 'AddIngredient\(ItemID\.SoulofNight, \d+\)').Count -ne 3) { throw "The Wildstalker is sewn early in hardmode: leather, Souls of Night and griffin feathers." }
if ([regex]::Matches($alpha, 'AddIngredient\(ItemID\.ChlorophyteBar, \d+\)').Count -ne 3 -or [regex]::Matches($alpha, 'AddIngredient<ManticoreSpine>\(\d+\)').Count -ne 3) { throw "The Alphahide comes after the mechanical bosses: chlorophyte and manticore spines (no more Spooky Wood)." }
if ([regex]::Matches($prime, 'AddIngredient\(ItemID\.BeetleHusk, \d+\)').Count -ne 3 -or [regex]::Matches($prime, 'AddIngredient<HydraScale>\(\d+\)').Count -ne 3) { throw "The Primeval comes after Golem: Beetle Husks and hydra scales." }
if ($gen -notmatch "@\{n='Wildstalker';[^\n]*helm='deephood';\s*hopt='ears';" -or $gen -notmatch "'ears'\s+\{ Rows \`$m") { throw "The Wildstalker wears a hood with the wolf's ears still on (a deephood option that changes the silhouette)." }
if ($gen -notmatch "@\{n='Primeval';[^\n]*helm='beastskull';\s*hopt='antlers';" -or $gen -notmatch "opt -eq 'antlers'") { throw "The Primeval wears the beast skull crowned with antlers." }

# The Tech Summoner's ladder (2026-12-10, step 6 of D-054): each rung reaches a DIFFERENT part of
# ASSEMBLE, gated on being the subclass. The Salvager is the SCRAP (the bar fills faster, the
# pieces fly in from farther), the Exoframe the SUIT (thicker plates, a longer suit), the
# Dreadnought the ARSENAL (two more drones out, the suit's weapon and turrets harder). The Exoframe
# was the only rung until then: scrap and plates, any Summoner's.
$salv = Get-Content -Raw (Join-Path $repoRoot "Content\Items\Armor\SalvagerSet.cs")
$exo = Get-Content -Raw (Join-Path $repoRoot "Content\Items\Armor\ExoframeSet.cs")
$dread = Get-Content -Raw (Join-Path $repoRoot "Content\Items\Armor\DreadnoughtSet.cs")
foreach ($piece in @(@{ Src = $salv; Name = "SalvagerMask" }, @{ Src = $salv; Name = "SalvagerRig" }, @{ Src = $salv; Name = "SalvagerBoots" },
                     @{ Src = $exo; Name = "ExoframeHelm" }, @{ Src = $exo; Name = "ExoframeChest" }, @{ Src = $exo; Name = "ExoframeGreaves" },
                     @{ Src = $dread; Name = "DreadnoughtHelm" }, @{ Src = $dread; Name = "DreadnoughtChassis" }, @{ Src = $dread; Name = "DreadnoughtGreaves" })) {
    if ($piece.Src -notmatch "class $($piece.Name)\s*:\s*SummonerArmor") { throw "The Tech Summoner's ladder is missing $($piece.Name)." }
    if (-not (Test-Path (Join-Path $repoRoot "Content\Items\Armor\$($piece.Name).png"))) { throw "$($piece.Name) has no icon; run tools\gen_armor.ps1." }
}
foreach ($set in @(@{ Name = "Salvager"; Src = $salv }, @{ Name = "Exoframe"; Src = $exo }, @{ Name = "Dreadnought"; Src = $dread })) {
    if ($set.Src -notmatch 'if \(!tech\.IsActiveTechSummoner\(\)\)\s*\{\s*return;') { throw "The $($set.Name) set bonus must gate on being a Tech Summoner before it touches ASSEMBLE." }
}
if ($salv -notmatch 'tech\.AccScrapGainMult \*= 1\.25f;' -or $salv -notmatch 'tech\.AccMagnetMult \*= 1\.5f;' -or
    $salv -notmatch 'player\.setBonus = "Scrap fills the bar 25% faster, and it flies to you from 50% farther";') {
    throw "The Salvager is the scrap: the bar 25% faster, and the pieces fly in from 50% farther."
}
$techPlayer = Get-Content -Raw (Join-Path $repoRoot "Content\Players\TechSummonerPlayer.cs")
if ($techPlayer -notmatch 'public float MagnetMult => \(targetingUplink \? AssembleRules\.UplinkMagnetMult : 1f\) \* AccMagnetMult;' -or $techPlayer -notmatch 'AccMagnetMult = 1f;') {
    throw "The Salvager's magnet is read where the scrap flies (TechSummonerPlayer.MagnetMult), and reset every frame."
}
if ($exo -notmatch 'tech\.AccPlateBonus \+= 0\.20f;' -or $exo -notmatch 'tech\.AccSuitBonusTicks \+= 120;' -or $exo -match 'AccScrapGainMult' -or
    $exo -notmatch 'player\.setBonus = "The suit''s plates are 20% thicker, and it lasts 2 seconds longer";') {
    throw "The Exoframe is the suit: plates 20% thicker and 2 seconds longer (the scrap is the Salvager's)."
}
if ($dread -notmatch 'player\.maxMinions \+= 2;' -or $dread -notmatch 'tech\.AccSuitDamage \+= 0\.10f;' -or
    $dread -notmatch 'player\.setBonus = "\+2 minion slots, and the suit''s weapon and its turrets hit 10% harder";') {
    throw "The Dreadnought is the arsenal: two more slots, the suit's weapon and turrets 10% harder (15% until the step 9 simulation)."
}
if ([regex]::Matches($salv, 'AddRecipeGroup\("EterniaAdamantite", \d+\)').Count -ne 3 -or [regex]::Matches($salv, 'AddIngredient<DamagedCircuit>\(\d+\)').Count -ne 3) { throw "The Salvager is forged early in hardmode: the first bars the Wall opens and damaged circuits." }
if ([regex]::Matches($exo, 'AddIngredient\(ItemID\.ChlorophyteBar, \d+\)').Count -ne 3) { throw "The Exoframe comes after the mechanical bosses: chlorophyte." }
if ([regex]::Matches($dread, 'AddIngredient\(ItemID\.BeetleHusk, \d+\)').Count -ne 3 -or [regex]::Matches($dread, 'AddIngredient<NullsteelBar>\(\d+\)').Count -ne 3) { throw "The Dreadnought comes after Golem: Beetle Husks and Nullsteel." }
if ($gen -notmatch "@\{n='Salvager';[^\n]*helm='weldmask';" -or $gen -notmatch "    'weldmask' \{") { throw "The Salvager wears the welder's mask (a family of its own in the generator)." }
if ($gen -notmatch "@\{n='Dreadnought';[^\n]*helm='mechhead';" -or $gen -notmatch "    'mechhead' \{") { throw "The Dreadnought wears the machine's head (a family of its own in the generator)." }

Write-Host "Subclass armor source smoke test passed."


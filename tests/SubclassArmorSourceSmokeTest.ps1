$ErrorActionPreference = "Stop"

# Every PLAYABLE subclass should have a hardmode armour set whose bonus deepens its own
# signature mechanic. "Playable" is the v1 allowlist: only three subclasses per base class are
# unlocked (the rest are hidden until a later version -- see PassiveTreeV1Visibility). Building
# armour for a hidden subclass is a trap: it is craftable, but its subclass-gated bonus can
# never trigger, because no one can become that subclass yet.
#
# Pre-hardmode is per BASE CLASS (subclasses do not exist before the Wall of Flesh), so it is
# out of scope here.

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
    @{ Sub = "Gunner";            Proof = "GunnerPlayer" },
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
foreach ($gate in @("IsActiveInfinityMage", "IsActiveCursedMage")) {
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
    @{ Sub = "Cursed Mage"; Sets = @("Hexbinder", "Blightweave", "Ruinsworn") })) {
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
$mageSets = @("Emberweave", "Everflow", "Prismatic", "Blightweave", "LichRegalia", "Manaweave", "Boundless", "Hexbinder", "Ruinsworn")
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
# the mechanic's own hooks, gated on being the subclass. Hexbinder is the CLIMB (Corruption
# builds faster, energy comes back faster), Blightweave the EDGE (worn Corruption, the Collapse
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
if ($hexbinder -notmatch 'cursed\.AccCorruptionGain \+= 0\.20f;' -or $hexbinder -notmatch 'cursed\.AccEnergyRegen \+= 1;') { throw "Hexbinder is the climb: every cast builds 20% more Corruption, and a Cursed Energy more a second." }
if ($blightweave -notmatch 'cursed\.BaseCorruption \+= 40;' -or $blightweave -notmatch 'cursed\.AccCollapseHeadroom \+= 10;') { throw "Blightweave is the edge: +40 worn Corruption, and the Collapse line 10 higher." }
if ($ruinsworn -notmatch 'cursed\.AccBurstDamage \+= 0\.25f;' -or $ruinsworn -notmatch 'cursed\.AccBurstRadius \+= 0\.15f;' -or $ruinsworn -notmatch 'cursed\.AccBurstRefund \+= 20;') { throw "Ruinsworn is the Burst: 25% harder, 15% further, 20 more energy back." }
if ($hexbinder -notmatch 'ArmorIDs\.Head\.Sets\.DrawHatHair\[Item\.headSlot\] = true;') { throw "Hexbinder's head is a HAT: vanilla draws the hair under a hat's brim (DrawHatHair)." }
if ($hexbinder -notmatch 'AddRecipeGroup\("EterniaAdamantite", 10\)') { throw "Hexbinder is forged from the first bars the Wall opens (Adamantite/Titanium), Manaweave's rung." }
if ($ruinsworn -notmatch 'AddIngredient\(ItemID\.SpectreBar, 8\)' -or $ruinsworn -notmatch 'AddIngredient<NullsteelBar>\(8\)') { throw "Ruinsworn is forged after Golem, from Spectre and Nullsteel, the rung of Boundless and Rampart." }
if ($gen -notmatch "@\{n='Hexbinder';[^\n]*helm='witchhat';" -or $gen -notmatch "    'witchhat' \{") { throw "Hexbinder wears the witch's hat (a family of its own in the generator)." }
if ($gen -notmatch "@\{n='Ruinsworn';[^\n]*helm='deephood';\s*hopt='horns';" -or $gen -notmatch "        'horns'     \{") { throw "Ruinsworn wears the horned cowl (deephood/horns in the generator)." }

Write-Host "Subclass armor source smoke test passed."


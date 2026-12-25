$ErrorActionPreference = "Stop"

# The Elemental Mage arsenal: 7 pre-hardmode + 8 hardmode staves, each an ElementalStaff with its
# element and its SIGNATURE, plus the promotion's Elemental Apprentice Staff. Damage rises stage to stage; the staves of many
# elements use Element = -1. Some staves are drop/chest rewards instead of craftable.
#
# 2026-10-01 (the owner: "las armas hazlas unicas tambien para cada elemento ... y balancealas
# teniendo en cuenta el daño del vanilla"; he chose "Cada bastón único"): the sixteen fired one
# round dot in four colours and seven had no signature. EVERY staff has its own signature and its
# own missile now (the staves of many elements, one per element), and every one sits near the
# vanilla weapon of its stage (MagicDps: 0.85x to 1x).
#
# 2026-12-24 (D-077, the owner: "quiero que cada arma no se sienta otra arma de la subclase si no que se
# sienta una identidad por arma"): a missile of its own was still a missile. Each staff has its own way of
# CASTING now (ElementalStaff.Gesture; StaffMovesSourceSmokeTest measures them), and the shared bolt is
# left for what still flies as one: the Gale's blade, the Glacial's crystal and a lance's shards. Every
# look of the bolt stays, and its rules with it.

$repoRoot = Split-Path -Parent $PSScriptRoot
$m = Join-Path $repoRoot "Content\Items\Weapons\Magic"

# In progression order. Element: 0 Fire, 1 Water, 2 Wind, 3 Earth, -1 many. (Five until 2026-10-01,
# when the Elementalist kept one element of four: Ice became Water, Lightning went -- the Spark Rod
# is Fire's now, the Storm Orb Wind's.)
# Damage climbs STAGE to stage, not staff to staff: a stage's staves come in any order (the ice
# chests, King Slime, the clouds and the granite are the same early reach) at different speeds,
# so every staff of a stage out-damages every staff of the stage before. What a staff is worth per
# second -- near the vanilla weapon of its stage, never above it -- is MagicDps' rule.
$line = @(
    @{ Name = "EmberSpark";             Dmg = 12;  Stage = 0; Element = 0;  Sig = "Cinders";    DropOnly = $false },
    @{ Name = "BorealStaff";            Dmg = 21;  Stage = 1; Element = 1;  Sig = "Shards";     DropOnly = $true  },  # ice chests
    @{ Name = "SparkRod";               Dmg = 14;  Stage = 1; Element = 0;  Sig = "Flashpoint"; DropOnly = $true  },  # King Slime
    @{ Name = "GaleScepter";            Dmg = 19;  Stage = 1; Element = 2;  Sig = "Carom";      DropOnly = $false },
    @{ Name = "GraniteCore";            Dmg = 26;  Stage = 1; Element = 3;  Sig = "Boulder";    DropOnly = $true  },  # granite
    @{ Name = "MagmaTome";              Dmg = 46;  Stage = 2; Element = 0;  Sig = "Hellfire";   DropOnly = $false },
    @{ Name = "ElementalSageScepter";   Dmg = 31;  Stage = 2; Element = -1; Sig = "Lore";       DropOnly = $true  },  # Skeletron
    @{ Name = "PhoenixStaff";           Dmg = 75;  Stage = 3; Element = 0;  Sig = "Phoenix";    DropOnly = $false },
    @{ Name = "GlacialScepter";         Dmg = 82;  Stage = 3; Element = 1;  Sig = "Glacier";    DropOnly = $false },
    @{ Name = "StormOrb";               Dmg = 58;  Stage = 3; Element = 2;  Sig = "Ricochet";   DropOnly = $false },
    @{ Name = "HurricaneStaff";         Dmg = 73;  Stage = 3; Element = 2;  Sig = "Squall";     DropOnly = $true  },  # Pirates
    @{ Name = "SeismicScepter";         Dmg = 136; Stage = 4; Element = 3;  Sig = "Aftershock"; DropOnly = $true  },  # Golem
    @{ Name = "GrimoireOfFiveElements"; Dmg = 95;  Stage = 4; Element = -1; Sig = "Fourfold";   DropOnly = $false },
    @{ Name = "CataclysmStaff";         Dmg = 190; Stage = 5; Element = -1; Sig = "Attuned";    DropOnly = $true  },  # Nebula Pillar
    @{ Name = "HeartOfGaia";            Dmg = 156; Stage = 5; Element = -1; Sig = "Worldheart"; DropOnly = $false }
)

$stageMin = @{}
$stageMax = @{}
$signatures = @{}

foreach ($entry in $line) {
    $path = Join-Path $m "$($entry.Name).cs"
    if (!(Test-Path $path)) {
        throw "Missing elemental staff '$($entry.Name)'."
    }

    $c = Get-Content -Raw $path

    if ($c -notmatch ":\s*ElementalStaff") {
        throw "$($entry.Name) should extend ElementalStaff."
    }
    if ($c -notmatch ("public override int Element => " + [regex]::Escape("$($entry.Element)") + ";")) {
        throw "$($entry.Name) should be element $($entry.Element)."
    }
    if ($c -notmatch "public override int Signature => ElementalSignature\.$($entry.Sig);") {
        throw "$($entry.Name) carries the $($entry.Sig) signature -- its own."
    }
    if ($signatures.ContainsKey($entry.Sig)) { throw "$($entry.Name) and $($signatures[$entry.Sig]) share the $($entry.Sig) signature: every staff is its own." }
    $signatures[$entry.Sig] = $entry.Name
    if ($c -match "AwakenedSignature|override bool (Attuned|Fourfold)|override string Signature(Name|Text)") {
        throw "$($entry.Name): the awakened self, the fourfold cast and the signature's words come from its signature now."
    }

    # Craftable, unless it is a drop/chest reward.
    if ($entry.DropOnly) {
        if ($c -match "CreateRecipe\(\)") {
            throw "$($entry.Name) is a drop/chest reward and must NOT be craftable."
        }
    }
    elseif ($c -notmatch "CreateRecipe\(\)") {
        throw "$($entry.Name) should be craftable."
    }

    $dmg = [int][regex]::Match($c, "SetElementalDefaults\((\d+)").Groups[1].Value
    if ($dmg -ne $entry.Dmg) {
        throw "$($entry.Name) should do $($entry.Dmg) damage but does $dmg."
    }
    $s = $entry.Stage
    if (!$stageMin.ContainsKey($s) -or $dmg -lt $stageMin[$s]) { $stageMin[$s] = $dmg }
    if (!$stageMax.ContainsKey($s) -or $dmg -gt $stageMax[$s]) { $stageMax[$s] = $dmg }
}
$stages = @($stageMin.Keys | Sort-Object)
for ($k = 1; $k -lt $stages.Count; $k++) {
    $now = $stages[$k]; $before = $stages[$k - 1]
    if ($stageMin[$now] -le $stageMax[$before]) {
        throw "Stage $now's weakest staff ($($stageMin[$now])) should out-damage stage $before's strongest ($($stageMax[$before]))."
    }
}

# The promotion staff: its own signature, your element's ball, 66 damage (0.9x the Cursed Flames).
$apprentice = Get-Content -Raw (Join-Path $m "ElementalApprenticeStaff.cs")
if ($apprentice -notmatch "Item\.damage = 66;" -or $apprentice -notmatch "Item\.useTime = 20;" -or
    $apprentice -notmatch "new StaffCast\(player, source, position, velocity, damage, knockback, elementalist\.Element, awakened\);" -or
    $apprentice -notmatch "ElementalStaff\.AddArsenalLines\(Mod, tooltips, -1, ElementalSignature\.Apprentice,") {
    throw "The Elemental Apprentice Staff throws your element's ball (RALLY), at 66 every 20 ticks, and prints the arsenal's lines."
}
if ($apprentice -notmatch "bool awakened = elementalist\.Infused;" -or $apprentice -notmatch "i < \(awakened \? 2 : 1\)") { throw "The Elemental Apprentice Staff, awakened, throws two balls." }

# --- Shared mechanic: a cast is the staff's own (Gesture), else the bolt, by element, signature and awakening ---
$staff = Get-Content -Raw (Join-Path $m "ElementalStaff.cs")
if ($staff -notmatch "ElementalArsenalBolt" -or $staff -notmatch "ResolveElement" -or $staff -notmatch "public abstract int Signature \{ get; \}") {
    throw "ElementalStaff fires the ElementalArsenalBolt with the resolved element, and every staff must name its own signature."
}
if ($staff -notmatch "IsActiveElementalist\(\)" -or $staff -notmatch "return ele\.Element;") {
    throw "The staves of many elements should fire the Elementalist's element when promoted."
}
if ($staff -notmatch "if \(Gesture\(new StaffCast\(player, source, position, velocity, damage, knockback, element, awakened\)\)\)\s*\{\s*return false;" -or
    $staff -notmatch "player\.whoAmI, element, Signature, wake\);") {
    throw "ElementalStaff hands the cast to the staff's own Gesture, with its element and whether it is awakened; one that has none fires the bolt."
}
if ($staff -notmatch "bool awakened = ele\.IsActiveElementalist\(\) && ele\.Infused;" -or
    $staff -notmatch "int shots = awakened \? System\.Math\.Max\(1, AwakenedShots\) : 1;" -or
    $staff -notmatch '"EterniaElementalAwakened"') {
    throw "ElementalStaff: awakened, every staff casts its own way and says so."
}
foreach ($pair in @(@{ N = "EmberSpark"; P = "public override int AwakenedShots => ElementalSignature\.AwakenedEmberShots;" },
                    @{ N = "GaleScepter"; P = "public override int AwakenedShots => ElementalSignature\.AwakenedGaleShots;" })) {
    $c = Get-Content -Raw (Join-Path $m "$($pair.N).cs")
    if ($c -notmatch $pair.P) { throw "$($pair.N) awakens as a fan." }
}
$resolve = [regex]::Match($staff, "protected virtual int ResolveElement\(Player player\)[\s\S]+?\n        \}").Value
if ($resolve -match "Main\.rand" -or $resolve -notmatch "cycle = \(cycle \+ 1\) % ElementalAttunement\.Count;") { throw "The staves of many elements cycle through the four for anyone who is not an Elementalist." }
if ($staff -notmatch '"EterniaElement"' -or $staff -notmatch '"EterniaElementalSignature"' -or $staff -notmatch "elementLine \?\? ElementalSignature\.BaseTextOf\(element\)" -or
    $staff -notmatch 'SIGNATURE - \{ElementalSignature\.NameOf\(signature\)\}: \{ElementalSignature\.TextOf\(signature\)\}') {
    throw "Every staff prints its element's effect and its signature on its tooltip."
}

# --- The bolt ---------------------------------------------------------------------------------
$bolt = Get-Content -Raw (Join-Path $repoRoot "Content\Projectiles\ElementalArsenalBolt.cs")
if ($bolt -notmatch "DamageClass\.Magic" -or $bolt -notmatch "ai\[0\]" -or $bolt -notmatch "private bool Awakened => Projectile\.ai\[2\] == 1f;" -or
    $bolt -notmatch "private int Behaves => ElementalSignature\.Behaviour\(Signature, Element\);") {
    throw "ElementalArsenalBolt is a Magic projectile keyed by element (ai[0]), signature (ai[1]) and awakening (ai[2]), doing what its signature does."
}
# Base element effect applies to any caster (works pre-hardmode), and every one is REAL: the
# chill is Eternia's own NPC debuff (vanilla's Chilled and Electrified are player debuffs; on an
# NPC they did nothing until 2026-09-24), and Water soaks. Lightning's arc went with Lightning.
if ($bolt -notmatch "BuffID\.OnFire" -or $bolt -notmatch "BuffID\.Frostburn" -or $bolt -notmatch "BuffID\.Wet" -or
    $bolt -notmatch "ElementalStatusGlobalNPC\.Chill\(") {
    throw "ElementalArsenalBolt should apply the base element effect regardless of subclass."
}
if ($bolt -match "Arc\(|ElementalAttunement\.Lightning") { throw "Lightning went on 2026-10-01: the bolt arcs no more." }
if ($bolt -match "BuffID\.(Electrified|Chilled|Frozen)") {
    throw "Chilled, Frozen and Electrified are player debuffs: on an NPC they do nothing."
}
# Its shape is set on every client's first tick (OnSpawn runs only where it was cast); pierce is
# ADDED (the Wind affinity's own, given at spawn, must stay); a size MULTIPLIES (the infusion's stays).
if ($bolt -match "public override void OnSpawn" -or $bolt -notmatch "if \(Projectile\.localAI\[0\] == 0f\)\s*\{\s*Projectile\.localAI\[0\] = 1f;\s*Shape\(\);") {
    throw "ElementalArsenalBolt sets its shape on its first tick, on every client -- not in OnSpawn."
}
if ($bolt -notmatch "if \(Projectile\.penetrate > 0\)\s*\{\s*Projectile\.penetrate \+= more;" -or $bolt -notmatch "Projectile\.scale \*= scale;") {
    throw "The bolt ADDS pierce and MULTIPLIES its size: what the Wind affinity and the infusion gave at spawn stays."
}

# What every signature does: the Sage's, the Cataclysm's and the Heart's what their element's staff does.
$sig = Get-Content -Raw (Join-Path $m "ElementalSignature.cs")
if ($sig -notmatch "Lore => EarlyOf\(element\),\s*Attuned or Worldheart => OfElement\(element\)," -or
    $sig -notmatch "0 => Cinders,\s*1 => Shards,\s*2 => Carom,\s*_ => Boulder," -or
    $sig -notmatch "0 => Phoenix,\s*1 => Glacier,\s*2 => Squall,\s*_ => Aftershock,") {
    throw "LORE carries the element's first staff's signature (Cinders, Shards, Carom, Boulder); the attuned staves its hardmode staff's (Phoenix, Glacier, Squall, Aftershock)."
}
foreach ($pin in @(
    @{ P = "if \(behaves == ElementalSignature\.Hellfire\)\s*\{\s*target\.AddBuff\(BuffID\.OnFire3, ElementalSignature\.HellfireTicks\);"; N = "HELLFIRE burns with Hellfire" },
    @{ P = "if \(Awakened && owner\)\s*\{\s*SpreadHellfire\(target\);"; N = "HELLFIRE spreads, awakened" },
    @{ P = "behaves == ElementalSignature\.Cinders && Projectile\.owner == Main\.myPlayer\s*&& \+\+Projectile\.localAI\[1\] >= ElementalSignature\.CinderEvery"; N = "CINDERS: a cinder every few ticks of flight, the owner's" },
    @{ P = "Projectile\.damage \* ElementalSignature\.CinderShare"; N = "CINDERS: a fifth of the hit" },
    @{ P = "ElementalAttunement\.Fire, ElementalSignature\.Cinder, 0f\);"; N = "a cinder is a Fire bolt of its own" },
    @{ P = "if \(\+\+caster\.FlashpointHits >= ElementalSignature\.FlashpointEvery\)\s*\{\s*caster\.FlashpointHits = 0;\s*modifiers\.SourceDamage \*= 1f \+ ElementalSignature\.FlashpointBonus;"; N = "FLASHPOINT: every third spark that strikes flares" },
    @{ P = "case ElementalSignature\.Flashpoint when Awakened:\s*AddPierce\(ElementalSignature\.LeapLeaps\);\s*OncePerFoe\(\);"; N = "FLASHPOINT, awakened, leaps once" },
    @{ P = "case ElementalSignature\.Phoenix:\s*FlameBurst\(target, damageDone, Awakened\);"; N = "PHOENIX bursts into flame" },
    @{ P = "damageDone \* \(awakened \? ElementalSignature\.AwakenedPhoenixShare : ElementalSignature\.PhoenixShare\)"; N = "PHOENIX's burst is its share of the hit (two thirds, awakened)" },
    @{ P = "int count = awakened \? ElementalSignature\.AwakenedPhoenixTargets : ElementalSignature\.PhoenixTargets;\s*foreach \(NPC npc in Nearest\(source, radius, count\)\)"; N = "PHOENIX's burst reaches the nearest five (eight, awakened), never every foe around" },
    @{ P = "case ElementalSignature\.Shards:\s*Shatter\(Projectile, target, damageDone, Awakened\);"; N = "SHARDS: the crystal breaks" },
    @{ P = "int count = awakened \? ElementalSignature\.IcicleCount : ElementalSignature\.ShardCount;"; N = "SHARDS: two shards (four icicles, awakened)" },
    @{ P = "ElementalAttunement\.Water, ElementalSignature\.Icicle, 0f\);"; N = "a shard is a Water bolt of its own" },
    @{ P = "Main\.projectile\[shard\]\.localNPCImmunity\[from\.whoAmI\] = -1;"; N = "a shard never strikes the foe it broke on" },
    @{ P = "if \(Awakened \|\| Main\.rand\.NextBool\(ElementalSignature\.GlacierFreezeOneIn\)\)\s*\{\s*ElementalStatusGlobalNPC\.Freeze\(target, ElementalSignature\.GlacierFreezeTicks\);"; N = "GLACIER freezes one hit in five (every hit, awakened)" },
    @{ P = "Grow\(Awakened \? ElementalSignature\.AwakenedGlacierScale : ElementalSignature\.GlacierScale, 14\);"; N = "GLACIER is a great crystal (twice as great, awakened)" },
    @{ P = "case ElementalSignature\.Carom:\s*bounces = ElementalSignature\.CaromBounces;"; N = "CAROM: two bounces" },
    @{ P = "case ElementalSignature\.Carom when bounces > 0:\s*bounces--;"; N = "CAROM bounces off walls and floors" },
    @{ P = "AddPierce\(Awakened \? ElementalSignature\.AwakenedRicochetLeaps : ElementalSignature\.RicochetLeaps\);\s*OncePerFoe\(\);"; N = "RICOCHET strikes each foe once (five leaps, awakened)" },
    @{ P = "case ElementalSignature\.Ricochet:\s*Leap\(target\);"; N = "RICOCHET leaps" },
    @{ P = "Projectile\.netUpdate = true;"; N = "a leap is synced" },
    @{ P = "AddPierce\(\(Awakened \? ElementalSignature\.AwakenedSquallPierce : ElementalSignature\.SquallPierce\) - 1\);"; N = "SQUALL pierces five (ten, awakened)" },
    @{ P = "modifiers\.Knockback \*= Awakened \? ElementalSignature\.AwakenedSquallKnockback : ElementalSignature\.SquallKnockback;"; N = "SQUALL hurls them back (twice as far, awakened)" },
    @{ P = "Projectile\.velocity\.Y = System\.Math\.Min\(Projectile\.velocity\.Y \+ ElementalSignature\.BoulderGravity, 16f\);"; N = "BOULDER falls" },
    @{ P = "AddPierce\(\(Awakened \? ElementalSignature\.AwakenedBoulderFoes : ElementalSignature\.BoulderFoes\) - 1\);"; N = "BOULDER rolls through three foes (six, awakened)" },
    @{ P = "case ElementalSignature\.Boulder:\s*return Roll\(oldVelocity\);"; N = "BOULDER rolls along the ground" },
    @{ P = "RockBurst\(target, damageDone, behaves == ElementalSignature\.Aftershock, Awakened\);"; N = "AFTERSHOCK is the Earth burst, bigger" },
    @{ P = ": awakened \? ElementalSignature\.AwakenedAftershockTargets : ElementalSignature\.AftershockTargets;\s*foreach \(NPC npc in Nearest\(source, radius, count\)\)"; N = "the Earth burst and AFTERSHOCK reach the nearest few (three, five, eight), never every foe around" },
    @{ P = "if \(!ele\.Infused\)\s*\{\s*ele\.GainLink\(ElementalSignature\.ApprenticeLink\);"; N = "APPRENTICE: a strike fills the Link, never while infused" })) {
    if ($bolt -notmatch $pin.P) { throw "ElementalArsenalBolt: $($pin.N)." }
}

# --- THE LOOK: every staff its own missile ---------------------------------------------------------
# Each signature has a sprite beside the class; the staves of many elements one per element.
if ($bolt -notmatch 'ModContent\.Request<Texture2D>\(Texture \+ "_" \+ name\)' -or $bolt -notmatch "public override bool PreDraw\(ref Color lightColor\)") {
    throw "ElementalArsenalBolt draws each signature's own sprite (ElementalArsenalBolt_<look>.png)."
}
$looks = [regex]::Match($bolt, "private static string LookName\(int signature, int element\)[\s\S]+?\n        \}").Value
$fixed = @([regex]::Matches($looks, 'ElementalSignature\.(\w+) => "(\w+)",') | ForEach-Object { @{ Sig = $_.Groups[1].Value; Look = $_.Groups[2].Value } })
$byElement = @([regex]::Matches($looks, 'ElementalSignature\.(\w+) => "(\w+)" \+ e,') | ForEach-Object { @{ Sig = $_.Groups[1].Value; Look = $_.Groups[2].Value } })
$names = @("Fire", "Water", "Wind", "Earth")
$files = @()
foreach ($f in $fixed) { $files += "ElementalArsenalBolt_$($f.Look)" }
foreach ($f in $byElement) { foreach ($n in $names) { $files += "ElementalArsenalBolt_$($f.Look)$n" } }
foreach ($file in $files) {
    if (-not (Test-Path (Join-Path $repoRoot "Content\Projectiles\$file.png"))) { throw "$file.png is missing: tools\gen_bolts.ps1 draws every look." }
}
$allSigs = @($fixed | ForEach-Object { $_.Sig }) + @($byElement | ForEach-Object { $_.Sig })
foreach ($entry in $line) { if ($allSigs -notcontains $entry.Sig) { throw "$($entry.Name)'s $($entry.Sig) has no look of its own." } }
foreach ($s in @("Apprentice", "Cinder", "Icicle")) { if ($allSigs -notcontains $s) { throw "The $s bolt has no look of its own." } }
if (@($fixed | ForEach-Object { $_.Look } | Sort-Object -Unique).Count -ne $fixed.Count -or @($byElement | ForEach-Object { $_.Look } | Sort-Object -Unique).Count -ne $byElement.Count) {
    throw "Two signatures share a look: every staff draws its own."
}
foreach ($s in @("Lore", "Apprentice", "Fourfold", "Attuned", "Worldheart")) {
    if (@($byElement | Where-Object { $_.Sig -eq $s }).Count -ne 1) { throw "The $s staff's missile takes your element's form: one look per element." }
}
$gen = Get-Content -Raw (Join-Path $repoRoot "tools\gen_bolts.ps1")
foreach ($f in $fixed) { if ($gen -notmatch "n='ElementalArsenalBolt_$($f.Look)'") { throw "tools\gen_bolts.ps1 must draw ElementalArsenalBolt_$($f.Look)." } }
foreach ($f in $byElement) { if ($gen -notmatch "n='$($f.Look)'") { throw "tools\gen_bolts.ps1 must draw the $($f.Look) motif for the four elements." } }

# --- Obtention: drops + ice chest --------------------------------------------
$drops = Get-Content -Raw (Join-Path $repoRoot "Content\Globals\ElementalDropsGlobalNPC.cs")
$chest = Get-Content -Raw (Join-Path $repoRoot "Content\Systems\ElementalChestLoot.cs")

$expectedDrops = @{
    "NPCID.KingSlime"        = "SparkRod"
    "NPCID.SkeletronHead"    = "ElementalSageScepter"
    "NPCID.PirateCaptain"    = "HurricaneStaff"
    "NPCID.Golem"            = "SeismicScepter"
    "NPCID.LunarTowerNebula" = "CataclysmStaff"
    "NPCID.GraniteGolem"     = "GraniteCore"
}
foreach ($pair in $expectedDrops.GetEnumerator()) {
    if ($drops -notmatch [regex]::Escape($pair.Key) -or $drops -notmatch [regex]::Escape($pair.Value)) {
        throw "ElementalDropsGlobalNPC should drop $($pair.Value) from $($pair.Key)."
    }
}

if ($chest -notmatch "PostWorldGen" -or $chest -notmatch "BorealStaff" -or
    $chest -notmatch "IsIceBiomeChest") {
    throw "ElementalChestLoot should seed BorealStaff into Ice-biome chests."
}

# --- The signatures say what the numbers are ------------------------------------------------------
# Every number a staff's words carry is read from the staff itself (Of(share), or the constant): a digit
# written by hand would go stale. The few written as words are pinned here.
function SigConst($name) {
    $c = [regex]::Match($sig, "public const (?:float|int) $name = ([0-9.]+)f?(?: / ([0-9.]+)f?)?;")
    if (-not $c.Success) { throw "ElementalSignature.$name is missing." }
    $v = [double]$c.Groups[1].Value
    if ($c.Groups[2].Success) { $v = $v / [double]$c.Groups[2].Value }
    return $v
}
function StaffConst($staffName, $name) { return [double][regex]::Match((Get-Content -Raw (Join-Path $m "$staffName.cs")), "const (?:float|int) $name = ([0-9.]+)f?;").Groups[1].Value }
$textOf = [regex]::Match($sig, "public static string TextOf\(int signature\)[\s\S]+?\n        \};").Value
$wakeOf = [regex]::Match($sig, "public static string AwakenedTextOf\(int signature\)[\s\S]+?\n        \};").Value
foreach ($entry in $line + @(@{ Name = "ElementalApprenticeStaff"; Sig = "Apprentice" })) {
    foreach ($words in @($textOf, $wakeOf)) {
        $said = [regex]::Match($words, "\n            $($entry.Sig) => \`$?`"([^\r\n]+)`",").Groups[1].Value
        if ($said.Length -lt 15) { throw "$($entry.Name) does not say how it is played, or what it becomes awakened." }
        if (($said -replace '\{[^}]*\}', '') -match '\d' -and $entry.Sig -ne "Apprentice") { throw "$($entry.Name)'s words carry a number written by hand: '$said'." }
    }
}
foreach ($t in @(
    @{ Ok = ((StaffConst "MagmaTome" "FlowEvery") -eq 30); Text = 'of the hit twice a second'; N = "MAGMA burns twice a second" },
    @{ Ok = ((StaffConst "PhoenixStaff" "MostRebirths") -eq 2); Text = 'stronger, twice at most'; N = "PHOENIX is reborn twice" },
    @{ Ok = ((SigConst "GlacierFreezeOneIn") -eq 5); Text = 'One hit in five freezes a lesser foe'; N = "GLACIER: one hit in five" },
    @{ Ok = ((SigConst "ShardCount") -eq 2); Text = 'A lance breaks into two shards'; N = "LANCES: two shards" },
    @{ Ok = ((SigConst "IcicleCount") -eq 4); Text = 'each lance breaks into four icicles'; N = "LANCES, awakened: four icicles" },
    @{ Ok = ((SigConst "CaromBounces") -eq 2); Text = 'the blade bounces twice off walls and floors'; N = "TAILWIND: two bounces" },
    @{ Ok = ((StaffConst "ElementalApprenticeStaff" "MostBats") -eq 3); Text = 'the third time it bursts'; N = "RALLY: the third time" },
    @{ Ok = ((SigConst "ApprenticeLink") -eq 1); Text = 'Every strike fills your Elemental Link by 1'; N = "RALLY: one Link a strike" })) {
    if (-not $t.Ok -or $sig -notmatch $t.Text) { throw "$($t.N), and the signature says so." }
}
if ($sig -notmatch '"a quarter of the hit bursts onto the three foes nearest"' -or (SigConst "RockTargets") -ne 3) { throw "The Earth burst: a quarter of the hit onto the three foes nearest, and it says so." }

# The texts: no promise the bolt does not keep, and the promotion staff says what it is.
$hjson = Get-Content -Raw (Join-Path $repoRoot "en-US.hjson")
if ($hjson -match "Fiery explosions|Giant crystals|bounce between foes|Rock pillars|whole playstyle changes|or a random element") { throw "An elemental staff's tooltip still promises what its bolt never did." }
$apprenticeText = [regex]::Match($hjson, "ElementalApprenticeStaff: \{[\s\S]+?\n\t\t\t\}").Value
if ($apprenticeText -match 'Tooltip: ""' -or $apprenticeText -notmatch "fires your element" -or $apprenticeText -match "fire and water grow") {
    throw "The Elemental Apprentice Staff's tooltip says what the staff does (its fire and water bolts went on 2026-10-01)."
}
if ($hjson -match "Grimoire of the Five Elements") { throw "It is the Grimoire of the Four Elements since 2026-10-01." }

# The art: the Grimoire wears the four (the skull rule caught every "Grimoire" first), and the staves
# of many elements wear the four in their heads.
$genItems = Get-Content -Raw (Join-Path $repoRoot "tools\gen_items.ps1")
$five = $genItems.IndexOf("elseif (`$n -match 'FiveElements')")
if ($five -lt 0 -or $five -gt $genItems.IndexOf("elseif (`$n -match 'Necro|Death|Dead|Lich|Grimoire|Codex')")) { throw "The Grimoire of the Four Elements' cover rule must come before the skull rule." }
if ($genItems -notmatch 'if \(\$n -match ''ElementalSage\|Cataclysm\|HeartOfGaia''\)') { throw "The staves of many elements must wear the four in their heads (gen_items)." }
if ($genItems -notmatch "\`$gems = @\('e0','e1','e2','e3'\); for \(\`$i=0;\`$i -lt 4;\`$i\+\+\)" -or $genItems -notmatch "\`$tones = @\('e0','e1','e2','e3'\)") { throw "The Grimoire and the staves' heads carry the four elements." }

Write-Host "Elemental arsenal source smoke test passed."

$ErrorActionPreference = "Stop"

# The Elemental Mage arsenal: 7 pre-hardmode + 8 hardmode staves, each an ElementalStaff
# that fires the shared ElementalArsenalBolt tagged with its element. Damage rises tier
# to tier; the affinity/cycle staves use Element = -1. Some staves are drop/chest
# rewards (obtention 2nd pass) instead of craftable.

$repoRoot = Split-Path -Parent $PSScriptRoot
$m = Join-Path $repoRoot "Content\Items\Weapons\Magic"

# In progression order. Element: 0 Fire, 1 Water, 2 Wind, 3 Earth, -1 cycle. (Five until 2026-10-01,
# when the Elementalist kept one element of four: Ice became Water, Lightning went -- the Spark Rod
# is Fire's now, the Storm Orb Wind's.)
# Damage climbs STAGE to stage, not staff to staff: a stage's staves come in any order (the ice
# chests, King Slime, the clouds and the granite are the same early reach) at different speeds,
# so every staff of a stage out-damages every staff of the stage before. What a staff is worth per
# second -- never more than the vanilla weapon of its stage -- is MagicDps' rule (2026-09-25).
$line = @(
    @{ Name = "EmberSpark";             Dmg = 12;  Stage = 0; Element = 0;  DropOnly = $false },
    @{ Name = "BorealStaff";            Dmg = 21;  Stage = 1; Element = 1;  DropOnly = $true  },  # ice chests
    @{ Name = "SparkRod";               Dmg = 15;  Stage = 1; Element = 0;  DropOnly = $true  },  # King Slime
    @{ Name = "GaleScepter";            Dmg = 19;  Stage = 1; Element = 2;  DropOnly = $false },
    @{ Name = "GraniteCore";            Dmg = 26;  Stage = 1; Element = 3;  DropOnly = $true  },  # granite
    @{ Name = "MagmaTome";              Dmg = 39;  Stage = 2; Element = 0;  DropOnly = $false },
    @{ Name = "ElementalSageScepter";   Dmg = 38;  Stage = 2; Element = -1; DropOnly = $true  },  # Skeletron
    @{ Name = "PhoenixStaff";           Dmg = 61;  Stage = 3; Element = 0;  DropOnly = $false },
    @{ Name = "GlacialScepter";         Dmg = 68;  Stage = 3; Element = 1;  DropOnly = $false },
    @{ Name = "StormOrb";               Dmg = 58;  Stage = 3; Element = 2;  DropOnly = $false },
    @{ Name = "HurricaneStaff";         Dmg = 73;  Stage = 3; Element = 2;  DropOnly = $true  },  # Pirates
    @{ Name = "SeismicScepter";         Dmg = 88;  Stage = 4; Element = 3;  DropOnly = $true  },  # Golem
    @{ Name = "GrimoireOfFiveElements"; Dmg = 95;  Stage = 4; Element = -1; DropOnly = $false },
    @{ Name = "CataclysmStaff";         Dmg = 114; Stage = 5; Element = -1; DropOnly = $true  },  # Nebula Pillar
    @{ Name = "HeartOfGaia";            Dmg = 131; Stage = 5; Element = -1; DropOnly = $false }
)

$stageMin = @{}
$stageMax = @{}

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

# --- Shared mechanic: one bolt parameterized by element ----------------------
$staff = Get-Content -Raw (Join-Path $m "ElementalStaff.cs")
if ($staff -notmatch "ElementalArsenalBolt" -or $staff -notmatch "ResolveElement") {
    throw "ElementalStaff should fire the ElementalArsenalBolt with the resolved element."
}
if ($staff -notmatch "IsActiveElementalist\(\)" -or $staff -notmatch "return ele\.Element;") {
    throw "The staves of many elements should fire the Elementalist's element when promoted."
}

$bolt = Get-Content -Raw (Join-Path $repoRoot "Content\Projectiles\ElementalArsenalBolt.cs")
if ($bolt -notmatch "DamageClass\.Magic" -or $bolt -notmatch "ai\[0\]") {
    throw "ElementalArsenalBolt should be a Magic projectile keyed by element (ai[0])."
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

# --- The signatures (2026-09-24, the Elementalist pass) ------------------------------------------
# Fifteen staves fired one bolt and differed only in their numbers, and five tooltips promised what
# the bolt never did ("fiery explosions", "giant crystals with a chance to freeze", "bounce between
# foes", "rock pillars", "its whole playstyle changes"). Each promise is a signature now, carried by
# the bolt's ai[1]; the Sage cycles (it drew at random); the promotion staff's tooltip was "".
$sig = Get-Content -Raw (Join-Path $m "ElementalSignature.cs")
$signed = @(
    @{ Name = "MagmaTome";      Sig = "Hellfire" },
    @{ Name = "PhoenixStaff";   Sig = "Phoenix" },
    @{ Name = "GlacialScepter"; Sig = "Glacier" },
    @{ Name = "StormOrb";       Sig = "Ricochet" },
    @{ Name = "HurricaneStaff"; Sig = "Squall" },
    @{ Name = "SeismicScepter"; Sig = "Aftershock" }
)
foreach ($s in $signed) {
    $c = Get-Content -Raw (Join-Path $m "$($s.Name).cs")
    if ($c -notmatch "public override int Signature => ElementalSignature\.$($s.Sig);") { throw "$($s.Name) carries the $($s.Sig) signature." }
}
$grimoire = Get-Content -Raw (Join-Path $m "GrimoireOfFiveElements.cs")
$cataclysm = Get-Content -Raw (Join-Path $m "CataclysmStaff.cs")
$gaia = Get-Content -Raw (Join-Path $m "HeartOfGaia.cs")
if ($grimoire -notmatch "public override bool Fourfold => true;" -or $grimoire -match "Attuned => true") { throw "The Grimoire of the Four Elements is FOURFOLD." }
if ($cataclysm -notmatch "public override bool Attuned => true;" -or $cataclysm -match "Fourfold => true") { throw "The Cataclysm Staff is ATTUNED (its attack changes with the element, as it always said)." }
if ($gaia -notmatch "public override bool Attuned => true;" -or $gaia -notmatch "public override bool Fourfold => true;") { throw "The Heart of Gaia is both lines it is forged from: attuned and fourfold." }

# The staff sends the element, its signature and whether it was cast AWAKENED (ai[2]); the staves of
# many elements cycle, never draw at random.
if ($staff -notmatch "player\.whoAmI, element, SignatureFor\(element, awakened\), wake\);" -or
    $staff -notmatch "return Attuned \? ElementalSignature\.OfElement\(element\) : awakened \? AwakenedSignature : Signature;") {
    throw "ElementalStaff fires the bolt with its element and its signature (the element's own when attuned, the awakened one while the infusion runs)."
}
if ($staff -notmatch "int every = awakened \? ElementalSignature\.AwakenedFourfoldEvery : ElementalSignature\.FourfoldEvery;" -or
    $staff -notmatch "if \(Fourfold && \+\+casts % every == 0\)" -or
    $staff -notmatch "damage \* ElementalSignature\.FourfoldShare" -or $staff -notmatch "for \(int e = 0; e < ElementalAttunement\.Count; e\+\+\)" -or
    $staff -notmatch "player\.whoAmI, e, SignatureFor\(e, awakened\), wake\);") {
    throw "FOURFOLD: every fourth cast (every second, awakened) looses all four elements, each at the fourfold share, each with its signature."
}

# AWAKENED (2026-10-01, the owner: "esta habilidad afecta de diferente maneras a todas las armas
# elementales"): while an Elementalist's infusion runs, every staff fires its own way.
if ($staff -notmatch "bool awakened = ele\.IsActiveElementalist\(\) && ele\.Infused;" -or
    $staff -notmatch "if \(awakened && Element < 0 && !Attuned && !Fourfold\)" -or
    $staff -notmatch "int shots = awakened \? System\.Math\.Max\(1, AwakenedShots\) : 1;" -or
    $staff -notmatch '"EterniaElementalAwakened"') {
    throw "ElementalStaff: awakened, the Sage looses two elements, a staff of many bolts its fan, and every staff says what it does awakened."
}
foreach ($pair in @(@{ N = "EmberSpark"; P = "public override int AwakenedShots => ElementalSignature\.AwakenedEmberShots;" },
                    @{ N = "GaleScepter"; P = "public override int AwakenedShots => ElementalSignature\.AwakenedGaleShots;" },
                    @{ N = "SparkRod"; P = "public override int AwakenedSignature => ElementalSignature\.Leap;" },
                    @{ N = "BorealStaff"; P = "public override int AwakenedSignature => ElementalSignature\.Icicles;" },
                    @{ N = "GraniteCore"; P = "public override int AwakenedSignature => ElementalSignature\.Aftershock;" })) {
    $c = Get-Content -Raw (Join-Path $m "$($pair.N).cs")
    if ($c -notmatch $pair.P) { throw "$($pair.N) has no awakened self of its own." }
}
$apprentice = Get-Content -Raw (Join-Path $m "ElementalApprenticeStaff.cs")
if ($apprentice -notmatch "bool awakened = elementalist\.Infused;" -or $apprentice -notmatch "int shots = awakened \? 2 : 1;") { throw "The Elemental Apprentice Staff, awakened, fires two bolts." }
$resolve = [regex]::Match($staff, "protected virtual int ResolveElement\(Player player\)[\s\S]+?\n        \}").Value
if ($resolve -match "Main\.rand" -or $resolve -notmatch "cycle = \(cycle \+ 1\) % ElementalAttunement\.Count;") { throw "The staves of many elements cycle through the four for anyone who is not an Elementalist." }
if ($staff -notmatch '"EterniaElement"' -or $staff -notmatch '"EterniaElementalSignature"' -or $staff -notmatch "ElementalSignature\.BaseTextOf\(Element\)") {
    throw "Every staff prints its element's effect and its signature on its tooltip."
}

# The bolt does every signature, and its shape is set on every client (OnSpawn runs only where it was cast).
if ($bolt -match "public override void OnSpawn" -or $bolt -notmatch "if \(Projectile\.localAI\[0\] == 0f\)\s*\{\s*Projectile\.localAI\[0\] = 1f;\s*Shape\(\);") {
    throw "ElementalArsenalBolt sets its shape on its first tick, on every client -- not in OnSpawn."
}
if ($bolt -notmatch "if \(Projectile\.penetrate > 0\)\s*\{\s*Projectile\.penetrate \+= more;") { throw "The bolt ADDS pierce (the Wind affinity's own pierce, given at spawn, must stay)." }
foreach ($pin in @(
    @{ P = "if \(Signature == ElementalSignature\.Hellfire\)\s*\{\s*target\.AddBuff\(BuffID\.OnFire3, ElementalSignature\.HellfireTicks\);"; N = "HELLFIRE burns with Hellfire" },
    @{ P = "case ElementalSignature\.Phoenix:\s*FlameBurst\(target, damageDone, Awakened\);"; N = "PHOENIX bursts into flame" },
    @{ P = "damageDone \* \(awakened \? ElementalSignature\.AwakenedPhoenixShare : ElementalSignature\.PhoenixShare\)"; N = "PHOENIX's burst is its share of the hit (two thirds, awakened)" },
    @{ P = "float radius = awakened \? ElementalSignature\.AwakenedPhoenixRadius : ElementalSignature\.PhoenixRadius;"; N = "PHOENIX's burst twice as wide, awakened" },
    @{ P = "if \(Awakened \|\| Main\.rand\.NextBool\(ElementalSignature\.GlacierFreezeOneIn\)\)\s*\{\s*ElementalStatusGlobalNPC\.Freeze\(target, ElementalSignature\.GlacierFreezeTicks\);"; N = "GLACIER freezes one hit in five (every hit, awakened)" },
    @{ P = "float scale = Awakened \? ElementalSignature\.AwakenedGlacierScale : ElementalSignature\.GlacierScale;"; N = "GLACIER is a great crystal (twice as great, awakened)" },
    @{ P = "case ElementalSignature\.Ricochet:\s*case ElementalSignature\.Leap:\s*Leap\(target\);"; N = "RICOCHET and the awakened LEAP leap" },
    @{ P = "AddPierce\(Signature == ElementalSignature\.Leap \? ElementalSignature\.LeapLeaps\s*: Awakened \? ElementalSignature\.AwakenedRicochetLeaps : ElementalSignature\.RicochetLeaps\);\s*Projectile\.usesLocalNPCImmunity = true;\s*Projectile\.localNPCHitCooldown = -1;"; N = "RICOCHET strikes each foe once (five leaps, awakened)" },
    @{ P = "Projectile\.netUpdate = true;"; N = "a leap is synced" },
    @{ P = "AddPierce\(\(Awakened \? ElementalSignature\.AwakenedSquallPierce : ElementalSignature\.SquallPierce\) - 1\);"; N = "SQUALL pierces five (ten, awakened)" },
    @{ P = "modifiers\.Knockback \*= Awakened \? ElementalSignature\.AwakenedSquallKnockback : ElementalSignature\.SquallKnockback;"; N = "SQUALL hurls them back (twice as far, awakened)" },
    @{ P = "RockBurst\(target, damageDone, Signature == ElementalSignature\.Aftershock, Awakened\);"; N = "AFTERSHOCK is the Earth burst, bigger" },
    @{ P = ": awakened \? ElementalSignature\.AwakenedAftershockRadius : ElementalSignature\.AftershockRadius;"; N = "AFTERSHOCK is wider (nine tiles, awakened)" },
    @{ P = "if \(Awakened && owner\)\s*\{\s*SpreadHellfire\(target\);"; N = "HELLFIRE spreads, awakened" },
    @{ P = "case ElementalSignature\.Icicles:\s*Icicles\(target, damageDone\);"; N = "the awakened Boreal Staff's ICICLES burst" },
    @{ P = "private bool Awakened => Projectile\.ai\[2\] == 1f;"; N = "the bolt knows it was cast awakened (ai[2])" })) {
    if ($bolt -notmatch $pin.P) { throw "ElementalArsenalBolt: $($pin.N)." }
}

# The signatures say what the numbers are.
function SigConst($name) { [double]([regex]::Match($sig, "public const (?:float|int) $name = ([0-9.]+)f?(?: / ([0-9.]+)f?)?;").Groups[1].Value) }
if ($sig -notmatch "public const float PhoenixShare = 1f / 3f;" -or $sig -notmatch '"bursts into flame where it lands, a third of the hit') { throw "PHOENIX: a third of the hit, and it says so." }
if ((SigConst "GlacierFreezeOneIn") -ne 5 -or $sig -notmatch '"a great crystal; one hit in five freezes a lesser foe"') { throw "GLACIER: one hit in five, and it says so." }
if ((SigConst "RicochetLeaps") -ne 2 -or $sig -notmatch '"leaps to the next foe, twice"') { throw "RICOCHET: two leaps, and it says so." }
if ((SigConst "SquallPierce") -ne 5 -or $sig -notmatch '"pierces five foes and hurls them back"') { throw "SQUALL: five foes, and it says so." }
if ((SigConst "AftershockRadius") -ne 2 * (SigConst "RockRadius") -or (SigConst "AftershockShare") -ne 2 * (SigConst "RockShare") -or $sig -notmatch '"the ground bursts twice as wide, for half the hit"') { throw "AFTERSHOCK: the Earth burst twice as wide and twice the share (half the hit), and it says so." }
if ((SigConst "FourfoldEvery") -ne 4 -or $grimoire -notmatch '"every fourth cast looses all four elements') { throw "FOURFOLD: every fourth cast, and it says so." }
# The attuned signature of each of the four: Fire's Phoenix, Water's Glacier, Wind's Squall, Earth's Aftershock.
if ($sig -notmatch "0 => Phoenix,\s*1 => Glacier,\s*2 => Squall,\s*_ => Aftershock,") { throw "OfElement: Fire's Phoenix, Water's Glacier, Wind's Squall, Earth's Aftershock." }

# The texts: no promise the bolt does not keep, and the promotion staff says what it is.
$hjson = Get-Content -Raw (Join-Path $repoRoot "en-US.hjson")
if ($hjson -match "Fiery explosions|Giant crystals|bounce between foes|Rock pillars|whole playstyle changes|or a random element") { throw "An elemental staff's tooltip still promises what its bolt never did." }
$apprentice = [regex]::Match($hjson, "ElementalApprenticeStaff: \{[\s\S]+?\n\t\t\t\}").Value
if ($apprentice -match 'Tooltip: ""' -or $apprentice -notmatch "fires your element") { throw "The Elemental Apprentice Staff's tooltip was empty: it must say what the staff does." }
if ($hjson -match "Grimoire of the Five Elements") { throw "It is the Grimoire of the Four Elements since 2026-10-01." }

# The art: the Grimoire wears the four (the skull rule caught every "Grimoire" first), and the staves
# of many elements wear the four in their heads.
$gen = Get-Content -Raw (Join-Path $repoRoot "tools\gen_items.ps1")
$five = $gen.IndexOf("elseif (`$n -match 'FiveElements')")
if ($five -lt 0 -or $five -gt $gen.IndexOf("elseif (`$n -match 'Necro|Death|Dead|Lich|Grimoire|Codex')")) { throw "The Grimoire of the Four Elements' cover rule must come before the skull rule." }
if ($gen -notmatch 'if \(\$n -match ''ElementalSage\|Cataclysm\|HeartOfGaia''\)') { throw "The staves of many elements must wear the four in their heads (gen_items)." }
if ($gen -notmatch "\`$gems = @\('e0','e1','e2','e3'\); for \(\`$i=0;\`$i -lt 4;\`$i\+\+\)" -or $gen -notmatch "\`$tones = @\('e0','e1','e2','e3'\)") { throw "The Grimoire and the staves' heads carry the four elements." }

Write-Host "Elemental arsenal source smoke test passed."

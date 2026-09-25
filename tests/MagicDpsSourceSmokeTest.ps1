$ErrorActionPreference = "Stop"

# MAGIC DPS (2026-09-25). The owner, after King Slime handed him a Spark Rod: "todas las armas que
# creaste de mago reduceles el dano y mas la spark rod hace mucho dano como para que lo dropie el
# primer boss". It was true: the Spark Rod did 97 damage a second, 1.8x the Diamond Staff (the best
# gem staff), and the early staves sat 1.3x to 1.8x the vanilla weapon of their stage (Gale Scepter,
# Granite Core, Ember Spark, the Starlit Wand, the Elemental Sage Scepter), the Storm Orb 1.5x.
#
# The rule now: a mage weapon's damage per second -- its damage x the hits a cast throws x casts a
# second -- is at most the vanilla magic weapon of its stage (1.0x). The class (the well and the
# Overload, the Ultimate, the Corruption), the tree, the stats and the signatures go on top, so
# the weapon alone must not carry it. (That pass also took at least 15% off every one of them.)
# Reference DPS = the vanilla weapon's damage x 60 / its use time, read from Terraria 1.4.4.9's own
# Item.SetDefaults -- the game tModLoader runs (the wiki shows 1.4.5's numbers).
# Hits: the Codex throws three bolts; the Loopstaff's bolt comes back (two hits); the Boundless
# Orb's singularity bursts for three times the spell every sixth cast (+50%); a Fivefold staff
# looses all five at 40% every fifth cast (+20%). The Necromancer's grimoires raise an army (their
# damage is the creatures'), so they are not measured here.

$repoRoot = Split-Path -Parent $PSScriptRoot
$weapons = Join-Path $repoRoot "Content\Items\Weapons"
$limit = 1.0

# Vanilla 1.4.4.9: damage, use time.
$vanilla = @{
    'Wand of Sparking' = @(14, 26);  'Ruby Staff'   = @(21, 28);  'Diamond Staff'    = @(23, 26)
    'Space Gun'        = @(17, 17);  'Magic Missile' = @(35, 22); 'Demon Scythe'     = @(35, 20)
    'Cursed Flames'    = @(55, 15);  'Magical Harp' = @(42, 12);  'Shadowbeam Staff' = @(80, 15)
    'Staff of Earth'   = @(125, 24); 'Nebula Blaze' = @(130, 12); 'Lunar Flare'      = @(100, 10)
}

$line = @(
    # The start: wood, torches, fallen stars, cobwebs.
    @{ File = 'Magic\ApprenticeWand';           Vs = 'Wand of Sparking'; Hits = 1 },
    @{ File = 'Magic\EmberSpark';               Vs = 'Wand of Sparking'; Hits = 1 },
    @{ File = 'Magic\InitiatesGrimoire';        Vs = 'Wand of Sparking'; Hits = 1 },
    @{ File = 'Magic\ManaSpark';                Vs = 'Wand of Sparking'; Hits = 1 },
    # Gems at an anvil; the first boss, the ice chests, the clouds, the granite.
    @{ File = 'Magic\StarlitWand';              Vs = 'Ruby Staff';       Hits = 1 },
    @{ File = 'Magic\SparkRod';                 Vs = 'Diamond Staff';    Hits = 1 },
    @{ File = 'Magic\BorealStaff';              Vs = 'Diamond Staff';    Hits = 1 },
    @{ File = 'Magic\GaleScepter';              Vs = 'Diamond Staff';    Hits = 1 },
    @{ File = 'Magic\GraniteCore';              Vs = 'Diamond Staff';    Hits = 1 },
    # The evil bars.
    @{ File = 'Magic\VoidRod';                  Vs = 'Space Gun';        Hits = 1 },
    @{ File = 'Magic\ForbiddenTome';            Vs = 'Space Gun';        Hits = 1 },
    @{ File = 'Magic\EclipseStaff';             Vs = 'Space Gun';        Hits = 1 },
    # Skeletron and the dungeon; the deep ore and the underworld.
    @{ File = 'Magic\ElementalSageScepter';     Vs = 'Magic Missile';    Hits = 1 },
    @{ File = 'Magic\ReveniteScepter';          Vs = 'Demon Scythe';     Hits = 1 },
    @{ File = 'Magic\MagmaTome';                Vs = 'Demon Scythe';     Hits = 1 },
    @{ File = 'Magic\WellspringTome';           Vs = 'Demon Scythe';     Hits = 1 },
    @{ File = 'Magic\AbyssalCodex';             Vs = 'Demon Scythe';     Hits = 1 },
    # Hardmode before the mechanical bosses: the promotion, the first bars and souls, the pirates.
    @{ File = 'Magic\ElementalApprenticeStaff'; Vs = 'Cursed Flames';    Hits = 1 },
    @{ File = 'Magic\CursedApprenticeTome';     Vs = 'Cursed Flames';    Hits = 1 },
    @{ File = 'Promotion\InfinityTome';         Vs = 'Cursed Flames';    Hits = 1 },
    @{ File = 'Promotion\ArcaneFocus';          Vs = 'Cursed Flames';    Hits = 1 },
    @{ File = 'Magic\PhoenixStaff';             Vs = 'Cursed Flames';    Hits = 1 },
    @{ File = 'Magic\CursedStaff';              Vs = 'Cursed Flames';    Hits = 1 },
    @{ File = 'Magic\GrimoireOfSin';            Vs = 'Cursed Flames';    Hits = 1 },
    @{ File = 'Magic\ArcaneSiphon';             Vs = 'Cursed Flames';    Hits = 1 },
    @{ File = 'Magic\GlacialScepter';           Vs = 'Cursed Flames';    Hits = 1 },
    @{ File = 'Magic\StormOrb';                 Vs = 'Cursed Flames';    Hits = 1 },
    @{ File = 'Magic\TomeOfTheAbyss';           Vs = 'Cursed Flames';    Hits = 1 },
    @{ File = 'Magic\HurricaneStaff';           Vs = 'Cursed Flames';    Hits = 1 },
    # After the mechanical bosses.
    @{ File = 'Magic\RecursionScepter';         Vs = 'Magical Harp';     Hits = 1 },
    @{ File = 'Magic\NullsteelScepter';         Vs = 'Magical Harp';     Hits = 1 },
    # After Plantera.
    @{ File = 'Magic\Loopstaff';                Vs = 'Shadowbeam Staff'; Hits = 2 },
    @{ File = 'Magic\BoundlessOrb';             Vs = 'Shadowbeam Staff'; Hits = 1.5 },
    @{ File = 'Magic\DoomOrb';                  Vs = 'Shadowbeam Staff'; Hits = 1 },
    @{ File = 'Magic\BookOfCollapse';           Vs = 'Shadowbeam Staff'; Hits = 1 },
    # Golem.
    @{ File = 'Magic\SeismicScepter';           Vs = 'Staff of Earth';   Hits = 1 },
    @{ File = 'Magic\GrimoireOfFiveElements';   Vs = 'Staff of Earth';   Hits = 1.2 },
    # The Nebula Pillar; the Moon Lord.
    @{ File = 'Magic\CataclysmStaff';           Vs = 'Nebula Blaze';     Hits = 1 },
    @{ File = 'Magic\ScepterOfTheEnd';          Vs = 'Lunar Flare';      Hits = 1 },
    @{ File = 'Magic\CodexOfTheInfinite';       Vs = 'Lunar Flare';      Hits = 3 },
    @{ File = 'Magic\HeartOfGaia';              Vs = 'Lunar Flare';      Hits = 1.2 },
    @{ File = 'Magic\NecronomiconOfEternia';    Vs = 'Lunar Flare';      Hits = 1 }
)

# The hits a cast throws, where the code says so.
$codex = Get-Content -Raw (Join-Path $weapons "Magic\CodexOfTheInfinite.cs")
if ($codex -notmatch 'public const int Bolts = 3;') { throw "The Codex throws the three bolts this rule counts." }
$orb = Get-Content -Raw (Join-Path $weapons "Magic\BoundlessOrb.cs")
$singularity = Get-Content -Raw (Join-Path $repoRoot "Content\Projectiles\ManaSingularity.cs")
if ($orb -notmatch 'public const int SingularityEvery = 6;' -or $singularity -notmatch 'public const float BurstMult = 3f;') { throw "The Boundless Orb's singularity (three times the spell, every sixth cast) is the +50% this rule counts." }
$signature = Get-Content -Raw (Join-Path $weapons "Magic\ElementalSignature.cs")
if ($signature -notmatch 'public const int FivefoldEvery = 5;' -or $signature -notmatch 'public const float FivefoldShare = 0\.4f;') { throw "A Fivefold staff's fifth cast (all five at 40%) is the +20% this rule counts." }

# Every mage weapon is measured: a new one joins the list with its stage.
$listed = @($line | ForEach-Object { Split-Path -Leaf $_.File })
$bases = @('ElementalStaff', 'CurseWeapon', 'InfinityWeapon', 'ElementalSignature')
foreach ($file in Get-ChildItem -Path (Join-Path $weapons "Magic"), (Join-Path $weapons "Promotion") -Filter *.cs) {
    $name = $file.BaseName
    if ($bases -contains $name) { continue }
    $c = Get-Content -Raw $file.FullName
    $isMagic = $file.DirectoryName -like '*Magic' -or $c -match 'DamageClass\.Magic;'
    if ($isMagic -and $listed -notcontains $name) { throw "$name is a mage weapon with no stage here: add it to MagicDps with the vanilla weapon it stands beside." }
}

foreach ($w in $line) {
    $c = Get-Content -Raw (Join-Path $weapons "$($w.File).cs")
    $m = [regex]::Match($c, 'Set(?:Elemental|Curse)Defaults\((\d+),\s*(\d+)')
    if ($m.Success) {
        $damage = [int]$m.Groups[1].Value
        $useTime = [int]$m.Groups[2].Value
    }
    else {
        $damage = [int][regex]::Match($c, 'Item\.damage = (\d+);').Groups[1].Value
        $u = [regex]::Match($c, 'useTime: (\d+)|Item\.useTime = (\d+);')
        $useTime = [int]("$($u.Groups[1].Value)$($u.Groups[2].Value)")
    }
    if ($damage -le 0 -or $useTime -le 0) { throw "$($w.File): no damage or use time found." }
    $v = $vanilla[$w.Vs]
    $ref = $v[0] * 60.0 / $v[1]
    $dps = $damage * $w.Hits * 60.0 / $useTime
    $ratio = $dps / $ref
    if ($ratio -gt $limit + 1e-9) {
        throw ("{0}: {1:0} damage per second ({2} x {3} hits every {4} ticks) is {5:0.00}x the {6} ({7} / {8}: {9:0}); the cap is {10}x." -f $w.File, $dps, $damage, $w.Hits, $useTime, $ratio, $w.Vs, $v[0], $v[1], $ref, $limit)
    }
}

Write-Host "Magic DPS source smoke test passed ($($line.Count) mage weapons within ${limit}x the vanilla weapon of their stage)."

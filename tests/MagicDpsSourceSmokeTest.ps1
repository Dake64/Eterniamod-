$ErrorActionPreference = "Stop"

# MAGIC DPS (2026-09-25). The owner, after King Slime handed him a Spark Rod: "todas las armas que
# creaste de mago reduceles el dano y mas la spark rod hace mucho dano como para que lo dropie el
# primer boss". It was true: the Spark Rod did 97 damage a second, 1.8x the Diamond Staff (the best
# gem staff), and the early staves sat 1.3x to 1.8x the vanilla weapon of their stage (Gale Scepter,
# Granite Core, Ember Spark, the Starlit Wand, the Elemental Sage Scepter), the Storm Orb 1.5x.
#
# The rule now: a mage weapon's damage per second -- its damage x the hits a cast throws x casts a
# second -- is at most the vanilla magic weapon of its stage (1.0x). The class (the well and the
# Overload, the infusion, the Corruption), the tree, the stats and the signatures go on top, so
# the weapon alone must not carry it. (That pass also took at least 15% off every one of them.)
# Reference DPS = the vanilla weapon's damage x 60 / its use time, read from Terraria 1.4.4.9's own
# Item.SetDefaults -- the game tModLoader runs (the wiki shows 1.4.5's numbers).
# Hits: the Loopstaff's ring comes back (two hits). The Necromancer's
# grimoires raise an army (their
# damage is the creatures'), so they are not measured here.
#
# THE CURSE ARSENAL (2026-09-30, the owner: "checa todo en cuestion de numero y que no este muy roto
# comparado a las demas armas"). What a signature adds on ONE foe counts: the hexes, the growth of the
# skull, the squeeze of the arms, the guillotine. What it adds on the others -- Sin's leaps, the Collapse's
# pull, the Necromancy's wraiths -- is a group's. The Doom Orb struck every half second for five seconds and
# this rule counted ONE hit: ten on a boss, over twice a Magical Harp. And the Doom Orb and the Book of
# Collapse are Chlorophyte, which the mechanical bosses open -- the Harp's stage, not the Shadowbeam Staff's.
#
# THE ELEMENTAL ARSENAL (2026-10-01, the owner: "balancealas teniendo en cuenta el daño del
# vanilla"): every staff sits between 0.85x and 1x its stage -- they ran from 0.38x (the promotion
# staff) to 1x.
#
# EVERY STAFF ITS OWN WAY OF CASTING (2026-12-24, D-077): a staff is measured twice, on ONE foe, and its
# rates are read from the code. Hits: the button held and nothing else done -- 0.85x to 1x, as before. Fed:
# played the way it asks for (the dust hung and snapped, the lances loosed together, the storm's charge
# spent, the seals in their best order) -- more than held, or the gesture would be for show, and never past
# the 1.7x of D-025. The Nullsteel Scepter's ball is the exception that shows the rule: held still it does
# half, so what is measured at the cap is the ball swung as fast as it pays.
#
# THE INFINITY ARSENAL, THE SAME (2026-12-24, D-077): held, and played -- the four lights thrown as a star, the
# figure closed round the foe, the cup left to fill at full mana, the six pages burned, two crystals split three
# times, three rings caught in a row, the hole fed to the end, the nine gates loosed together. The right
# button's own time counts as uses.
#
# THE CURSES, THE SAME (2026-12-24, D-077): held, and played -- the nails sunk by the hammer, the circle of flames
# shut (every flame thrown through the foe: the best a hand can do), the bolt sent through both mouths, the sun
# let fall when it is full, the maw held as wide as it goes, the skull told to bite, the beast hauled home after
# each three bites, the domain. The words and the sins are played for what they do, not for damage; the arms and
# the hourglass are at their best held. What the Corruption adds is its own price's (the domain asks for 100).

$repoRoot = Split-Path -Parent $PSScriptRoot
$weapons = Join-Path $repoRoot "Content\Items\Weapons"
$limit = 1.0
$fedLimit = 1.7
$elementalFloor = 0.85
$elemental = @('EmberSpark', 'SparkRod', 'BorealStaff', 'GaleScepter', 'GraniteCore', 'ElementalSageScepter', 'MagmaTome',
               'ElementalApprenticeStaff', 'PhoenixStaff', 'GlacialScepter', 'StormOrb', 'HurricaneStaff', 'SeismicScepter',
               'GrimoireOfFiveElements', 'CataclysmStaff', 'HeartOfGaia')

# Vanilla 1.4.4.9: damage, use time.
$vanilla = @{
    'Wand of Sparking' = @(14, 26);  'Ruby Staff'   = @(21, 28);  'Diamond Staff'    = @(23, 26)
    'Space Gun'        = @(17, 17);  'Magic Missile' = @(35, 22); 'Demon Scythe'     = @(35, 20)
    'Cursed Flames'    = @(55, 15);  'Magical Harp' = @(42, 12);  'Shadowbeam Staff' = @(80, 15)
    'Staff of Earth'   = @(125, 24); 'Nebula Blaze' = @(130, 12); 'Lunar Flare'      = @(100, 10)
}

# What a staff's own class says of its gesture.
function N($staff, $name) {
    $c = Get-Content -Raw (Join-Path $weapons $(if ($staff -like '*\*') { "$staff.cs" } else { "Magic\$staff.cs" }))
    $m = [regex]::Match($c, "const (?:float|int) $name = ([0-9.]+)f?;")
    if (-not $m.Success) { throw "$staff names no constant $name." }
    return [double]$m.Groups[1].Value
}
function UseOf($staff) { return [double][regex]::Match((Get-Content -Raw (Join-Path $weapons "Magic\$staff.cs")), 'SetElementalDefaults\(\d+, (\d+)').Groups[1].Value }

# In casts' worth of the staff's own hit, a cast:
$dust = N 'EmberSpark' 'MostDust'                                                       # hung, then one cast to snap
$ember = @(((N 'EmberSpark' 'FirstShare') / 2), (((N 'EmberSpark' 'FirstShare') + ($dust - 1) * (N 'EmberSpark' 'NextShare')) / ($dust + 1)))
$cracker = 1 + (N 'SparkRod' 'LinkBonus') * (N 'SparkRod' 'MostLinks')                   # every one of them late in a chain
$lances = 1 + (N 'BorealStaff' 'LanceBonus') * ((N 'BorealStaff' 'MostLances') - 1)
$rocks = N 'GraniteCore' 'ThrowShare'                                                   # five about you: a cast throws one...
$grind = (N 'GraniteCore' 'MostRocks') * (N 'GraniteCore' 'GrindShare') * (UseOf 'GraniteCore') / (N 'GraniteCore' 'GrindEvery') / 2   # ...and half of them grind who hugs you
$react = N 'ElementalSageScepter' 'ReactionShare'                                       # your own element every second cast, as anyone's four in turn
$sage = @((1 + $react / 2), ((4 * (N 'ElementalSageScepter' 'ConvergenceShare') + 3 * $react) / (N 'ElementalSageScepter' 'ConvergenceTime')))
$pour = (N 'MagmaTome' 'GoutShare') + (N 'MagmaTome' 'FlowShare') * (UseOf 'MagmaTome') / (N 'MagmaTome' 'FlowEvery')
$bat = 1 + (N 'ElementalApprenticeStaff' 'BatBonus') * (1 + 2 + 3) / 4                   # one throw and its three returns
$born = 1 + (N 'PhoenixStaff' 'RebirthBonus') * (N 'PhoenixStaff' 'MostRebirths')
$wall = (1 + (N 'GlacialScepter' 'WallShards') * (N 'GlacialScepter' 'ShardShare')) / 2     # one cast stands it, the next breaks it
$most = N 'StormOrb' 'MostCharge'
$storm = ($most + 1 + (N 'StormOrb' 'ChargeShare') * $most) / ($most + 1)
$grown = N 'HurricaneStaff' 'GrownAt'
$gale = ($grown + 1.5) / ($grown + 1)                                                   # grown, let go, and a cast to raise the next
$heave = 1 + 0.05 * ((N 'SeismicScepter' 'MostCharge') - 1)
$seals = @(((4 + (N 'GrimoireOfFiveElements' 'ColossusShare')) / 5), ((4 + (N 'GrimoireOfFiveElements' 'HelixShare')) / 5))
$full = N 'CataclysmStaff' 'FullUses'
$comet = $full * 1.4 / ($full * (1 + (N 'CataclysmStaff' 'RestShare')))
$tree = 1 + 3 * (N 'HeartOfGaia' 'LeafShare') * (UseOf 'HeartOfGaia') / (N 'HeartOfGaia' 'LeafEvery')
$nails = 1 + 3 * (N 'ReveniteScepter' 'ArcShare')                                       # four in one foe: three arcs through it, a cast

# The Infinity arsenal's.
$lights = N 'ManaSpark' 'MostLights'
$kindle = ($lights + (N 'ManaSpark' 'StarShare')) / ($lights + 1)                          # four casts, and one to throw their lights
$stars = N 'StarlitWand' 'MostStars'
$sky = ($stars + (N 'StarlitWand' 'FlareShare')) / $stars                                 # every star through the foe, and it inside the figure
$cup = (N 'WellspringTome' 'Brimful') / ((N 'WellspringTome' 'FullUses') / 2 + 1)            # at full mana it fills twice as fast; and a use to pour it
$pages = N 'Promotion\InfinityTome' 'MostPages'
$seal = ($pages * (1 + (N 'Promotion\InfinityTome' 'BurnShare')) + (N 'Promotion\InfinityTome' 'SealShare')) / ($pages + 1)
$drink = 1 + (N 'ArcaneSiphon' 'DrinkGrowth') * (N 'ArcaneSiphon' 'DeepAt')                   # one thread, as deep as it goes
$deep = N 'RecursionScepter' 'MostDepth'
$split = 2 * [Math]::Pow(2 * (N 'RecursionScepter' 'ChildShare'), $deep) / (2 + 0.35 * $deep)   # two crystals, every piece home, and three quick splits
$ring = 2 * (1 + (N 'Loopstaff' 'HeatShare') * (N 'Loopstaff' 'MostHeat'))
$fed = N 'BoundlessOrb' 'FullUses'; $grindsAt = N 'BoundlessOrb' 'HoldShare'
$hole = @(($grindsAt + 0.9), ($grindsAt + 0.8 + 0.1 * $fed))                                # tapped; and held to the end
$gates = (N 'CodexOfTheInfinite' 'GateShare') * (N 'CodexOfTheInfinite' 'AllShare') / (N 'CodexOfTheInfinite' 'GateUses')

# The Cursed Mage's.
$hexed = 1 + 3 * 0.01 * 5                                                               # five hexes, 3% each
$nails5 = N 'InitiatesGrimoire' 'MostNails'
$hammer = $hexed * $nails5 * (1 + (N 'InitiatesGrimoire' 'SinkShare')) / ($nails5 + 0.7)
$words = ((N 'CursedApprenticeTome' 'StopShare') + (N 'CursedApprenticeTome' 'FallShare') + (N 'CursedApprenticeTome' 'ShatterShare')) / 3
$flames = N 'CursedStaff' 'MostFlames'
$circle = $flames * (1 + (N 'CursedStaff' 'CloseShare')) / ($flames + 0.6) + (N 'CursedStaff' 'BurnShare') * 22 / (N 'CursedStaff' 'BurnEvery')
$rays = N 'EclipseStaff' 'FullSun'
$sun = ($rays + $rays * (N 'EclipseStaff' 'SunShare')) / ($rays + 2.5)
$chew = 2 * (N 'ForbiddenTome' 'ChewShare'); $wide = N 'ForbiddenTome' 'FullUses'
$maw = @((0.65 * [Math]::Pow(1 + 9 / 28, 2) + $chew), ((0.65 * $wide * $wide + $chew) / ($wide - 1 + 0.8)))    # tapped (nine ticks at least); and held to the end
$skull = @((1 + (N 'AbyssalCodex' 'GrowBonus')), ((1 + (N 'AbyssalCodex' 'GrowBonus') + (N 'AbyssalCodex' 'ToldBonus')) / 1.3))
$arms = 3 * (N 'TomeOfTheAbyss' 'ArmShare') * 1.6                                        # all three round one foe, squeezing their hardest
$bites = 3
$hauled = ($bites + (N 'DoomOrb' 'HaulShare')) / 1.4
$glass = 1 + (N 'ScepterOfTheEnd' 'FullShare')                                          # a glass that runs out falls for all its blows

$line = @(
    # The start: wood, torches, fallen stars, cobwebs.
    @{ File = 'Magic\ApprenticeWand';           Vs = 'Wand of Sparking'; Hits = 1 },
    @{ File = 'Magic\EmberSpark';               Vs = 'Wand of Sparking'; Hits = $ember[0]; Fed = $ember[1] },
    @{ File = 'Magic\InitiatesGrimoire';        Vs = 'Wand of Sparking'; Hits = $hexed; Fed = $hammer },
    @{ File = 'Magic\ManaSpark';                Vs = 'Wand of Sparking'; Hits = 1; Fed = $kindle },
    # Gems at an anvil; the first boss, the ice chests, the clouds, the granite.
    @{ File = 'Magic\StarlitWand';              Vs = 'Ruby Staff';       Hits = 1; Fed = $sky },
    @{ File = 'Magic\SparkRod';                 Vs = 'Diamond Staff';    Hits = 1; Fed = $cracker },
    @{ File = 'Magic\BorealStaff';              Vs = 'Diamond Staff';    Hits = 1; Fed = $lances },
    @{ File = 'Magic\GaleScepter';              Vs = 'Diamond Staff';    Hits = 1; Fed = (1 + (N 'GaleScepter' 'AirBonus')) },
    @{ File = 'Magic\GraniteCore';              Vs = 'Diamond Staff';    Hits = $rocks; Fed = ($rocks + $grind) },
    # The evil bars.
    @{ File = 'Magic\VoidRod';                  Vs = 'Space Gun';        Hits = 1; Fed = (1 + (N 'VoidRod' 'ThroughShare')) },
    @{ File = 'Magic\ForbiddenTome';            Vs = 'Space Gun';        Hits = $maw[0]; Fed = $maw[1] },
    @{ File = 'Magic\EclipseStaff';             Vs = 'Space Gun';        Hits = 1; Fed = $sun },
    # Skeletron and the dungeon; the deep ore and the underworld.
    @{ File = 'Magic\ElementalSageScepter';     Vs = 'Magic Missile';    Hits = $sage[0]; Fed = $sage[1] },
    @{ File = 'Magic\ReveniteScepter';          Vs = 'Demon Scythe';     Hits = $nails },
    @{ File = 'Magic\MagmaTome';                Vs = 'Demon Scythe';     Hits = $pour },
    @{ File = 'Magic\WellspringTome';           Vs = 'Demon Scythe';     Hits = 1; Fed = $cup },
    @{ File = 'Magic\AbyssalCodex';             Vs = 'Demon Scythe';     Hits = $skull[0]; Fed = $skull[1] },
    # Hardmode before the mechanical bosses: the promotion, the first bars and souls, the pirates.
    @{ File = 'Magic\ElementalApprenticeStaff'; Vs = 'Cursed Flames';    Hits = 1; Fed = $bat },
    @{ File = 'Magic\CursedApprenticeTome';     Vs = 'Cursed Flames';    Hits = $words },
    @{ File = 'Promotion\InfinityTome';         Vs = 'Cursed Flames';    Hits = 1; Fed = $seal },
    @{ File = 'Promotion\ArcaneFocus';          Vs = 'Cursed Flames';    Hits = 1 },
    @{ File = 'Magic\PhoenixStaff';             Vs = 'Cursed Flames';    Hits = 1; Fed = $born },
    @{ File = 'Magic\CursedStaff';              Vs = 'Cursed Flames';    Hits = 1; Fed = $circle },
    @{ File = 'Magic\GrimoireOfSin';            Vs = 'Cursed Flames';    Hits = 1 },
    @{ File = 'Magic\ArcaneSiphon';             Vs = 'Cursed Flames';    Hits = $drink },
    @{ File = 'Magic\GlacialScepter';           Vs = 'Cursed Flames';    Hits = 1; Fed = $wall },
    @{ File = 'Magic\StormOrb';                 Vs = 'Cursed Flames';    Hits = 1; Fed = $storm },
    @{ File = 'Magic\TomeOfTheAbyss';           Vs = 'Cursed Flames';    Hits = $arms },
    @{ File = 'Magic\HurricaneStaff';           Vs = 'Cursed Flames';    Hits = 1; Fed = $gale },
    # After the mechanical bosses.
    @{ File = 'Magic\RecursionScepter';         Vs = 'Magical Harp';     Hits = 1; Fed = $split },
    @{ File = 'Magic\NullsteelScepter';         Vs = 'Magical Harp';     Hits = (N 'NullsteelScepter' 'FastShare') },
    @{ File = 'Magic\DoomOrb';                  Vs = 'Magical Harp';     Hits = $bites; Fed = $hauled },
    @{ File = 'Magic\BookOfCollapse';           Vs = 'Magical Harp';     Hits = 1 },
    # After Plantera.
    @{ File = 'Magic\Loopstaff';                Vs = 'Shadowbeam Staff'; Hits = 2; Fed = $ring },
    @{ File = 'Magic\BoundlessOrb';             Vs = 'Shadowbeam Staff'; Hits = $hole[0]; Fed = $hole[1] },
    # Golem.
    @{ File = 'Magic\SeismicScepter';           Vs = 'Staff of Earth';   Hits = 1; Fed = $heave },
    @{ File = 'Magic\GrimoireOfFiveElements';   Vs = 'Staff of Earth';   Hits = $seals[0]; Fed = $seals[1] },
    # The Nebula Pillar; the Moon Lord.
    @{ File = 'Magic\CataclysmStaff';           Vs = 'Nebula Blaze';     Hits = 1; Fed = $comet },
    @{ File = 'Magic\ScepterOfTheEnd';          Vs = 'Lunar Flare';      Hits = $glass },
    @{ File = 'Magic\CodexOfTheInfinite';       Vs = 'Lunar Flare';      Hits = (N 'CodexOfTheInfinite' 'HeldThrows'); Fed = $gates },
    @{ File = 'Magic\HeartOfGaia';              Vs = 'Lunar Flare';      Hits = 1; Fed = $tree },
    @{ File = 'Magic\NecronomiconOfEternia';    Vs = 'Lunar Flare';      Hits = 1; Fed = (N 'NecronomiconOfEternia' 'SureShare') }
)

# The hits a cast throws, where the code says so.
$scepter = Get-Content -Raw (Join-Path $weapons "Magic\RecursionScepter.cs")
if ($scepter -notmatch 'override float SecondUsePace => 0\.35f;') { throw "The Recursion Scepter's right click takes the third of a use this rule counts." }
# (the shares above that are a formula, not a number)
foreach ($pin in @(
    @('BorealStaff', 'VolleyShare\(int lances\) => 1f \+ LanceBonus \* \(Math\.Clamp\(lances, 1, MostLances\) - 1\);', "the lances' volley"),
    @('SeismicScepter', 'ChargeBonus\(float charge\) => 1f \+ 0\.05f \* \(charge - 1f\);', "the upheaval's charge"),
    @('HurricaneStaff', 'BurstShare\(float grown\) => 0\.5f \+ grown;', "the tornado's burst"),
    @('CataclysmStaff', 'ShareOf\(float uses\) => System\.Math\.Max\(1f, uses \* \(1\.3f \+ 0\.1f \* uses / FullUses\)\);', "the comet's worth"),
    @('WellspringTome', 'Pour\(float cup\) => cup < 0\.25f \? 1f : 1f \+ \(Brimful - 1\) \* cup;', "the cup's worth"),
    @('ArcaneSiphon', 'DrinkShare\(int drinks\) => 1f \+ DrinkGrowth \* drinks;', "the thread's drink"),
    @('BoundlessOrb', 'FallShare\(float uses\) => uses \* \(0\.8f \+ 0\.1f \* uses\);', "the hole's fall"),
    @('CodexOfTheInfinite', 'RainShare\(int gates\) => GateShare \* \(gates >= MostGates \? AllShare : 1f\);', "the gates' rain"),
    @('HeartOfGaia', 'LeavesAt = \{ 0, 1, 2, 3 \};', "the tree's leaves"),
    @('ForbiddenTome', 'BiteShare\(float uses\) => 0\.65f \* uses \* uses;', "the maw's bite"),
    @('TomeOfTheAbyss', 'Squeeze\(float uses\) => 1f \+ 0\.12f \* System\.Math\.Min\(5f, ', "the arms' squeeze"),
    @('DoomOrb', 'const int Bites = CurseSignatures\.DoomStrikes;', "the beast's three bites"),
    @('InitiatesGrimoire', 'override float SecondUsePace => 0\.7f;', "the hammer's time"),
    @('CursedStaff', 'override float SecondUsePace => 0\.6f;', "the circle's time"),
    @('EclipseStaff', 'override float SecondUsePace => 2\.5f;', "the sun's fall"),
    @('AbyssalCodex', 'override float SecondUsePace => 0\.3f;', "the skull's word"),
    @('DoomOrb', 'override float SecondUsePace => 0\.4f;', "the beast's haul"))) {
    if ((Get-Content -Raw (Join-Path $weapons "Magic\$($pin[0]).cs")) -notmatch $pin[1]) { throw "MagicDps counts $($pin[2]); $($pin[0]) changed it." }
}
$curse = Get-Content -Raw (Join-Path $repoRoot "Content\Progression\CurseSignatures.cs")
foreach ($pin in @(
    @('public const float HexShare = 0\.03f;', 'public const int HexMax = 5;', "the Initiate's five hexes at 3% (+15%)"),
    @('public const int DoomStrikes = 3;', 'public const int DoomStrikes = 3;', "the Doom Orb's three bites"))) {
    if ($curse -notmatch $pin[0] -or $curse -notmatch $pin[1]) { throw "MagicDps counts $($pin[2]); CurseSignatures changed it." }
}
if ((Get-Content -Raw (Join-Path $repoRoot "Content\Projectiles\Curses\GluttonMaw.cs")) -notmatch 'override int AtLeast => 9;') { throw "The maw, tapped, is open nine ticks: the bite this rule counts." }

# Every mage weapon is measured: a new one joins the list with its stage.
$listed = @($line | ForEach-Object { Split-Path -Leaf $_.File })
$bases = @('ElementalStaff', 'CurseWeapon', 'InfinityWeapon', 'ElementalSignature', 'StaffCast')
foreach ($file in Get-ChildItem -Path (Join-Path $weapons "Magic"), (Join-Path $weapons "Promotion") -Filter *.cs) {
    $name = $file.BaseName
    if ($bases -contains $name) { continue }
    $c = Get-Content -Raw $file.FullName
    $isMagic = $file.DirectoryName -like '*Magic' -or $c -match 'DamageClass\.Magic;'
    if ($isMagic -and $listed -notcontains $name) { throw "$name is a mage weapon with no stage here: add it to MagicDps with the vanilla weapon it stands beside." }
}

$played = @()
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
    if ($elemental -contains (Split-Path -Leaf $w.File) -and $ratio -lt $elementalFloor - 1e-9) {
        throw ("{0}: {1:0} damage per second is {2:0.00}x the {3}; an elemental staff sits at {4}x to {5}x its stage." -f $w.File, $dps, $ratio, $w.Vs, $elementalFloor, $limit)
    }
    # Played as it asks: worth the trouble, and never past D-025.
    if ($w.Fed) {
        $fed = $ratio * $w.Fed / $w.Hits
        if ($fed -gt $fedLimit + 1e-9 -or $w.Fed -lt $w.Hits * 1.05) {
            throw ("{0}: played the way it asks it does {1:0.00}x the {2} (held, {3:0.00}x): more than held, and at most {4}x (D-025)." -f $w.File, $fed, $w.Vs, $ratio, $fedLimit)
        }
        $played += "{0} {1:0.00}-{2:0.00}" -f (Split-Path -Leaf $w.File), $ratio, $fed
    }
}

foreach ($name in $elemental) { if (@($line | Where-Object { (Split-Path -Leaf $_.File) -eq $name }).Count -ne 1) { throw "$name is an elemental staff: it must be measured here." } }

Write-Host "Magic DPS source smoke test passed ($($line.Count) mage weapons within ${limit}x the vanilla weapon of their stage; the elemental arsenal at ${elementalFloor}x or more; held and played: $($played -join ', '))."

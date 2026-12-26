$ErrorActionPreference = "Stop"

# EVERY ENERGY GUN FIGHTS IN ITS OWN WAY (D-077 and D-078, 2026-12-25): GunMovesSourceSmokeTest's rules, for the Energy
# Gunner's sidearm and the 21 guns after it.
#
#   Energy Sidearm         a clip that flies up, and a shot on its beat
#   Laser Rifle            a line burnt along the floor
#   Beam Pistol            a sabre when a foe is close
#   Pulse SMG              steam
#   Plasma Carbine         drops that wait on the foe
#   Railgun Mk II          rods left behind, and a magnet
#   Plasma Shotgun         a flash that eats shots
#   Tesla Cannon           a slow ball of thunder
#   Ion Rifle              a ray from the sky
#   Photon Blaster         a charge in three steps
#   Hyper Beam             everything gathered between two hands
#   Pulse Accelerator      gears, changed in the green
#   Quantum Rifle          doors to step through
#   Arc Cannon             a stream that does not let go
#   Fusion Rifle           seven cells together
#   Neutron Launcher       a star too heavy to move
#   Nova Cannon            a small sun, shot to set it off
#   Antimatter Cannon      matter
#   Celestial Beam         a prism
#   Eternia Reactor Cannon two more cannons over the shoulders
#   Singularity Rifle      a hole that eats shots and gives them back
#   Stellar Railgun        silence, and one blow
#
# What each is worth is EnergyDpsSourceSmokeTest's job, and what its bolts carry with the heat, EnergySignatures'. Here:
# that no gesture is shared, that what is left in the world is bounded, who decides in multiplayer, that a right click
# pays its heat, that what each does is said with its numbers, and that no two look alike.

$repoRoot = Split-Path -Parent $PSScriptRoot
function Src($rel) { $p = Join-Path $repoRoot $rel; if (-not (Test-Path $p)) { throw "Missing $rel" }; return Get-Content -Raw $p }
$items = "Content\Items\Weapons\Ranger"; $spells = "Content\Projectiles\Ranger\EnergyMoves"
function PathOf($n, $ext) { if ($n -eq 'EnergySidearm') { "Content\Items\Weapons\Promotion\$n$ext" } else { "$items\$n$ext" } }

# --- 1. A gesture each ----------------------------------------------------------------------------------------
$guns = [ordered]@{
    EnergySidearm = 'SpentClip'; LaserRifle = 'ScorchLine'; BeamPistol = 'BeamSabre'; PulseSMG = 'SteamJet'; PlasmaCarbine = 'PlasmaDrops'; RailgunMkII = 'StuckRod'
    PlasmaShotgun = 'PlasmaFlash'; TeslaCannon = 'ThunderBall'; IonRifle = 'OrbitalRay'; PhotonBlaster = 'BusterCharge'; HyperBeam = 'KiCharge'; PulseAccelerator = 'GearDial'
    QuantumRifle = 'QuantumMark'; ArcCannon = 'ProtonStream'; FusionRifle = 'FusionCharge'; NeutronLauncher = 'HeavyStar'; NovaCannon = 'SmallSun'
    AntimatterCannon = 'MatterOrb'; CelestialBeam = 'CelestialPrism'; EterniaReactorCannon = 'ReactorWings'; SingularityRifle = 'HungryHole'; StellarRailgun = 'StellarSilence'
}
$shared = @('EnergyMove', 'HeldEnergy', 'EnergyBlast') # the two bases, and the one blast several end in
$spell = @{}; foreach ($f in Get-ChildItem (Join-Path $repoRoot $spells) -Filter *.cs) { $spell[$f.BaseName] = Get-Content -Raw $f.FullName }
$weapon = @{}; foreach ($n in $guns.Keys) { $weapon[$n] = Src (PathOf $n '.cs') }
foreach ($f in Get-ChildItem (Join-Path $repoRoot $items) -Filter *.cs) {
    if ((Get-Content -Raw $f.FullName) -match 'class \w+ : EnergyWeapon\b' -and -not $guns.Contains($f.BaseName)) { throw "$($f.BaseName) is an energy gun with no way of its own (D-077): add it here with its gesture." }
}
$ownerOf = @{}
foreach ($n in $guns.Keys) {
    $todo = [System.Collections.Generic.Queue[string]]::new(); $seen = @{}
    foreach ($m in [regex]::Matches($weapon[$n], '(?:Cast|Send|ProjectileType)<(?:[\w.]+\.)?(\w+)>')) { if ($spell.ContainsKey($m.Groups[1].Value)) { $todo.Enqueue($m.Groups[1].Value) } }
    while ($todo.Count -gt 0) {
        $k = $todo.Dequeue(); if ($seen[$k] -or $shared -contains $k) { continue }; $seen[$k] = $true
        if ($ownerOf.ContainsKey($k) -and $ownerOf[$k] -ne $n) { throw "$n and $($ownerOf[$k]) share ${k}: every gun has its own." }
        $ownerOf[$k] = $n
        foreach ($m in [regex]::Matches($spell[$k], '(?:Spawn|Cast|Send|ProjectileType)<(\w+)>')) { if ($m.Groups[1].Value -ne $k -and $spell.ContainsKey($m.Groups[1].Value)) { $todo.Enqueue($m.Groups[1].Value) } }
    }
    if (-not $seen[$guns[$n]]) { throw "$n no longer has its $($guns[$n]) (D-077)." }
}
foreach ($k in $spell.Keys) {
    if ($shared -contains $k) { continue }
    if (-not $ownerOf.ContainsKey($k)) { throw "$k belongs to no energy gun." }
    if ($spell[$k] -notmatch "class $k : (EnergyMove|HeldEnergy|LabMoves\.LabRay)\b") { throw "$k must be an EnergyMove, a HeldEnergy or a LabRay." }
    if ($spell[$k] -notmatch 'int Lasts =>') { throw "$k must end by itself (Lasts)." }
}

# --- 2. What is left in the world is bounded ------------------------------------------------------------------
foreach ($pin in @(@('EnergySidearm', 'Clip', 8), @('PlasmaCarbine', 'Drops', 10), @('RailgunMkII', 'Rods', 6), @('PlasmaShotgun', 'EatMost', 3), @('TeslaCannon', 'ZapFoes', 4), @('TeslaCannon', 'LastFoes', 6),
                   @('QuantumRifle', 'Marks', 3), @('ArcCannon', 'StreamLeaps', 3), @('FusionRifle', 'Slugs', 7), @('PulseAccelerator', 'Gears', 5), @('NeutronLauncher', 'MostStars', 6), @('SingularityRifle', 'HoleMost', 8))) {
    $v = [int][regex]::Match($weapon[$pin[0]], "const int $($pin[1]) = (\d+);").Groups[1].Value
    if ($v -ne $pin[2]) { throw "$($pin[0]): $($pin[1]) is $($pin[2]) ($v found): its words, its drawing or its worth count on it." }
}
# (one ball, one star, one sun, one hole, one silence at a time)
foreach ($one in @(@('TeslaCannon', 'StaffSpell\.Find<ThunderBall>\(player\) == null'), @('NeutronLauncher', 'Star\(player\) == null'), @('NovaCannon', 'Sun\(player\) == null'), @('SingularityRifle', 'Hole\(player\) == null'), @('StellarRailgun', 'Blow\(player\) == null'))) {
    if ($weapon[$one[0]] -notmatch ('bool SecondUse\(Player player\) => ' + $one[1] + ';')) { throw "$($one[0]) has one of its own out at a time." }
}

# --- 3. Multiplayer: who decides ------------------------------------------------------------------------------
foreach ($k in $spell.Keys) {
    $c = $spell[$k]
    if ($c -match 'Main\.MouseWorld' -and $c -notmatch '\bMine\b') { throw "$k reads the cursor without asking whose it is (D-038)." }
    if ($c -match '(npc|foe|prey)\.velocity(\.X|\.Y)? (=|\*=|\+=)' -and $c -notmatch 'Light\((npc|foe|prey|target)\)') { throw "$k moves a foe without asking who may (Light, D-037)." }
    if ($c -match 'override void DrawBehind' -and $c -notmatch 'Projectile\.hide = true;') { throw "$k overrides DrawBehind and is not hidden: it would never be called." }
    if ($c -match 'numHits') { throw "${k}: numHits is not counted the same on every client; StruckFoes is." }
    if ($c -match '\.Hurt\(') { throw "$k hurts a player (D-042)." }
}
# the foes' shots are the server's: only it erases one, and never a boss's ray (Loose)
foreach ($k in 'HollowSphere', 'HungryHole', 'PlasmaFlash') {
    if ($spell[$k] -notmatch 'Loose\(p\)' -or $spell[$k] -notmatch '(?s)Main\.netMode != NetmodeID\.MultiplayerClient.{0,120}?p\.Kill\(\);') { throw "$k erases a foe's shot: Loose says which, and the server does it (D-037)." }
}
if ($spell.EnergyMove -notmatch 'p\.hostile && p\.damage > 0 && p\.width <= 60 && p\.height <= 60') { throw "Only a small shot that flies can be erased." }

# --- 4. A right click pays its heat, and one that fires nothing pays none ------------------------------------------
$player = Src "Content\Players\EnergyShooterPlayer.cs"; $base = Src "$items\EnergyWeapon.cs"
if ($player -notmatch 'int shots = energy\.HeatShots\(Player\);' -or $player -notmatch 'for \(int i = 0; i < shots; i\+\+\)') { throw "A heavy right click pays the heat of every shot it is worth." }
foreach ($heavy in @(@('TeslaCannon', 'BallShots'), @('NeutronLauncher', 'StarShots'), @('NovaCannon', 'SunShots'), @('SingularityRifle', 'HoleShots'), @('StellarRailgun', 'QuietShots'))) {
    if ($weapon[$heavy[0]] -notmatch "SecondUsePace => $($heavy[1]);" -or $weapon[$heavy[0]] -notmatch "int SecondShots => $($heavy[1]);") { throw "$($heavy[0])'s right button costs the time AND the heat of $($heavy[1])." }
}
if ($spell.HeldEnergy -notmatch 'PayUse\(') { throw "What is held with the button down pays as it goes (PayUse)." }

# --- 5. Said, with its numbers (D-040) --------------------------------------------------------------------------
if ($base -notmatch 'EnergyGestures\.LeftOf\(Name\), EnergyGestures\.RightOf\(Name\)' -or $weapon.EnergySidearm -notmatch 'EnergyGestures\.LeftOf\(Name\)') { throw "The energy guns show their lines." }
$signs = Src "Content\Progression\EnergyGestures.cs"; $cut = $signs.IndexOf('string RightOf('); $left = $signs.Substring(0, $cut); $right = $signs.Substring($cut)
$hjson = Src "en-US.hjson"
foreach ($n in $guns.Keys) {
    if ($left -notmatch "nameof\($n\) => " -and $right -notmatch "nameof\($n\) => ") { throw "EnergyGestures does not say what $n does." }
    if ($weapon[$n] -match 'bool SecondUse\(Player' -and $right -notmatch "nameof\($n\) => ") { throw "EnergyGestures does not say what $n's right button does." }
    if ($n -ne 'EnergySidearm' -and $hjson -notmatch "(?s)\t\t\t${n}: \{.{0,200}?(Start of Hardmode|Post-mechs|Post-Plantera|Post-Moon Lord)\. ") { throw "$n's own words say when it comes." }
}

# --- 6. The drawing (D-078) ---------------------------------------------------------------------------------------
Add-Type -AssemblyName System.Drawing
$table = Src "Content\Systems\WeaponAnimationSystem.cs"
$shape = @{}
foreach ($n in $guns.Keys) {
    $frames = [int][regex]::Match($table, '\("' + $n + '", (\d+), \d+\)').Groups[1].Value
    if ($frames -ne 4) { throw "$n is drawn in four frames." }
    $bmp = New-Object System.Drawing.Bitmap (Join-Path $repoRoot (PathOf $n ".png"))
    try {
        if ($weapon[$n] -notmatch "Item\.width = $($bmp.Width);" -or $weapon[$n] -notmatch "Item\.height = $($bmp.Height / $frames);") { throw "$n must be as big as its frame ($($bmp.Width)x$($bmp.Height / $frames)): its grip and its muzzle are placed by it." }
        $cw = $bmp.Width / 2; $ch = $bmp.Height / 2 / $frames; $pix = New-Object 'int[][]' $frames
        for ($f = 0; $f -lt $frames; $f++) {
            $one = New-Object 'int[]' ($cw * $ch)
            for ($y = 0; $y -lt $ch; $y++) { for ($x = 0; $x -lt $cw; $x++) { $one[$y * $cw + $x] = $bmp.GetPixel($x * 2, ($f * $ch + $y) * 2).ToArgb() } }
            $pix[$f] = $one
        }
    } finally { $bmp.Dispose() }

    # its frames are what it holds, each told from the next at a glance
    if ($weapon[$n] -notmatch 'int HeldFrame\(Player') { throw "${n}'s frames are what it holds (HeldFrame)." }
    for ($f = 1; $f -lt $frames; $f++) {
        $d = 0; for ($i = 0; $i -lt $pix[0].Length; $i++) { if ($pix[$f][$i] -ne $pix[$f - 1][$i]) { $d++ } }
        if ($d -lt 5) { throw "$n's frames $($f - 1) and $f differ in $d pixels: a state nobody would see." }
    }

    # its outline, on a 24x24 grid whatever its size: no two share one
    $side = [Math]::Max($cw, $ch); $mask = New-Object 'bool[]' 576; $first = $pix[0]
    for ($y = 0; $y -lt 24; $y++) { for ($x = 0; $x -lt 24; $x++) {
        $px = [int][Math]::Floor($x * $side / 24); $py = [int][Math]::Floor($y * $side / 24)
        $mask[$y * 24 + $x] = $px -lt $cw -and $py -lt $ch -and $first[$py * $cw + $px] -ne 0
    } }
    foreach ($o in $shape.Keys) {
        $both = 0; $any = 0
        for ($i = 0; $i -lt 576; $i++) { if ($mask[$i] -or $shape[$o][$i]) { $any++; if ($mask[$i] -and $shape[$o][$i]) { $both++ } } }
        if ($both / $any -gt 0.8) { throw ("{0} and {1} share an outline ({2:0.00} alike)." -f $n, $o, ($both / $any)) }
    }
    $shape[$n] = $mask
}

# What the Singularity Rifle spits turns without losing its speed: leaning, it struck nothing (2026-12-26).
$spat = Get-Content -Raw (Join-Path $repoRoot "Content\Projectiles\Ranger\EnergyMoves\SpatMatter.cs")
if ($spat -notmatch "AngleTowards" -or $spat -match "Vector2\.Lerp\(Projectile\.velocity") {
    throw "SpatMatter must turn to its foe and keep its speed."
}

Write-Host "Energy moves source smoke test passed ($($guns.Count) guns, $($ownerOf.Count) moves, none shared)."

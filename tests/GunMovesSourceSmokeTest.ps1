$ErrorActionPreference = "Stop"

# EVERY GUN FIGHTS IN ITS OWN WAY (D-077 and D-078, 2026-12-24). The owner: "quiero que cada arma no se sienta otra
# arma de la subclase si no que se sienta una identidad por arma". Until then a gun was a rate, a damage and one
# line on its bullet. Now:
#
#   Training Pistol      a duel: DRAW when the watch snaps shut
#   Scrap Pistol         empty, it is thrown; its bits fly home and are a pistol again
#   Twin Derringer       a button for each hand, and a rhythm between them
#   Rattler SMG          the viper in its basket strikes, and the fangs slither to it
#   Chatterbox           it bites, and what it chewed is a shell
#   Hellfire Repeater    the lever, thrown round the hand
#   Autoloader           its blasts are jumps
#   Mythril Ripper       six rounds, a fan of them, and a cylinder shut on time
#   Suppressor           the shot out of the shadow
#   Twin Vortex SMG      gun kata
#   Frost Sweeper        a wall of ice to stand behind, or to shoot through
#   Chlorophyte Autogun  its bulb, planted, is a flower that shoots with you
#   Spectral Shredder    your ghost, and a trade of places
#   Storm Minigun        its barrels gather a storm
#   Vortex Ripper        rounds that hang in the air until they are let go
#   Singularity Barrage  five cannons behind you, called into one
#   Nullsteel Repeater   a cable
#
# What each is worth, plain and played well, is GunDpsSourceSmokeTest's job. Here: that no gesture is shared, that
# what is left in the world is bounded, who decides in multiplayer, that what a gun does besides its bullets is
# not a shot, that what it does is said, and that no two look alike.

$repoRoot = Split-Path -Parent $PSScriptRoot
function Src($rel) { $p = Join-Path $repoRoot $rel; if (-not (Test-Path $p)) { throw "Missing $rel" }; return Get-Content -Raw $p }
$items = "Content\Items\Weapons\Ranger"; $spells = "Content\Projectiles\Ranger\GunMoves"

# --- 1. A gesture each ----------------------------------------------------------------------------------------
$arsenal = [ordered]@{
    TrainingPistol = 'Duel'; ScrapPistol = 'ThrownScrap'; TwinDerringer = ''; RattlerSMG = 'ViperStrike'; Chatterbox = 'JawBite'; HellfireRepeater = 'RifleTwirl'
    Autoloader = ''; MythrilRipper = 'GunCylinder'; Suppressor = ''; TwinVortexSMG = 'GunKata'; FrostSweeper = 'IceWall'; ChlorophyteAutogun = 'AutogunFlower'
    SpectralShredder = 'GhostGunner'; StormMinigun = 'EyeOfTheStorm'; VortexRipper = ''; SingularityBarrage = 'PhantomCannon'; NullsteelRepeater = 'CableBolt'
}
function Rel($n) { if ($n -eq 'TrainingPistol') { return "Content\Items\Weapons\Promotion\$n" }; return "$items\$n" }
$spell = @{}; foreach ($f in Get-ChildItem (Join-Path $repoRoot $spells) -Filter *.cs) { $spell[$f.BaseName] = Get-Content -Raw $f.FullName }
$weapon = @{}; foreach ($n in $arsenal.Keys) { $weapon[$n] = Src "$(Rel $n).cs" }
foreach ($f in Get-ChildItem (Join-Path $repoRoot $items) -Filter *.cs) {
    if ((Get-Content -Raw $f.FullName) -match '(?<!abstract )class \w+ : GunnerGun\b' -and -not $arsenal.Contains($f.BaseName)) { throw "$($f.BaseName) is a gun with no way of its own (D-077): add it here with its gesture." }
}
$ownerOf = @{}
foreach ($n in $arsenal.Keys) {
    $todo = [System.Collections.Generic.Queue[string]]::new(); $seen = @{}
    foreach ($m in [regex]::Matches($weapon[$n], '(?:Cast|ProjectileType)<(?:[\w.]+\.)?(\w+)>')) { if ($spell.ContainsKey($m.Groups[1].Value)) { $todo.Enqueue($m.Groups[1].Value) } }
    while ($todo.Count -gt 0) {
        $k = $todo.Dequeue(); if ($seen[$k]) { continue }; $seen[$k] = $true
        if ($ownerOf.ContainsKey($k) -and $ownerOf[$k] -ne $n) { throw "$n and $($ownerOf[$k]) share ${k}: every gun has its own." }
        $ownerOf[$k] = $n
        foreach ($m in [regex]::Matches($spell[$k], '(?:Spawn|Cast|ProjectileType)<(\w+)>')) { if ($m.Groups[1].Value -ne $k -and $spell.ContainsKey($m.Groups[1].Value)) { $todo.Enqueue($m.Groups[1].Value) } }
    }
    if ($arsenal[$n] -and -not $seen[$arsenal[$n]]) { throw "$n no longer has its $($arsenal[$n]) (D-077)." }
}
foreach ($k in $spell.Keys) {
    if ($k -eq 'GunSpell') { continue }
    if (-not $ownerOf.ContainsKey($k)) { throw "$k belongs to no gun." }
    if ($spell[$k] -notmatch "class $k : GunSpell\b") { throw "$k must be a GunSpell." }
}
# those whose way is in the shooter's own hands and legs
$moves = Src "Content\Players\GunMovePlayer.cs"
if ($weapon.TwinDerringer -notmatch 'bool HeldPair => true;' -or $weapon.TwinDerringer -notmatch 'bool SecondShoots => true;') { throw "The Twin Derringer is two guns, a button each." }
if ($weapon.Autoloader -notmatch 'JumpSpeed' -or $weapon.Autoloader -notmatch 'aloft \|\| shot % ExtraEvery == 0 \? ExtraPellets : 0') { throw "The Autoloader's blasts are jumps, and off the ground they carry the extra pellets." }
if ($weapon.Suppressor -notmatch 'ShadowShare') { throw "The Suppressor shoots out of the shadow." }
if ($weapon.VortexRipper -notmatch 'VortexLance\.Hang\(bullet') { throw "The Vortex Ripper's rounds hang." }

# --- 2. What is left in the world is bounded ------------------------------------------------------------------
foreach ($pin in @(@('ScrapPistol', 'Rounds', 8), @('MythrilRipper', 'Rounds', 6), @('TwinDerringer', 'RhythmMost', 5), @('Autoloader', 'Jumps', 2), @('FrostSweeper', 'Splinters', 8), @('VortexRipper', 'MostHanging', 9), @('SingularityBarrage', 'Cannons', 5))) {
    $v = [int][regex]::Match($weapon[$pin[0]], "const int $($pin[1]) = (\d+);").Groups[1].Value
    if ($v -ne $pin[2]) { throw "$($pin[0]): $($pin[1]) is $($pin[2]) ($v found): its words, its drawing or its worth count on it." }
}
if ($weapon.SingularityBarrage -notmatch 'open < Cannons') { throw "Five cannons at most." }
if ($weapon.RattlerSMG -notmatch 'SecondUse\(Player player\) => StaffSpell\.Find<ViperStrike>\(player\) == null;') { throw "There is one viper in the basket." }
if ($weapon.SpectralShredder -notmatch '!ghost\.Spent') { throw "You change places with your ghost once." }
foreach ($k in 'IceWall', 'AutogunFlower', 'GhostGunner', 'Duel', 'EyeOfTheStorm') {
    if ($spell[$k] -notmatch 'int Lasts') { throw "$k must end by itself (Lasts)." }
}
foreach ($k in 'IceWall', 'AutogunFlower') { if ($spell[$k] -notmatch 'other\.type == Type && other\.whoAmI != Projectile\.whoAmI\)\s*\{\s*other\.timeLeft = Math\.Min') { throw "A new $k takes the old one's place." } }

# --- 3. Multiplayer: who decides ------------------------------------------------------------------------------
foreach ($k in $spell.Keys) {
    $c = $spell[$k]
    if ($c -match 'Main\.MouseWorld' -and $c -notmatch '\bMine\b') { throw "$k reads the cursor without asking whose it is (D-038)." }
    if ($c -match '(npc|foe|prey)\.velocity(\.X|\.Y)? (=|\*=|\+=)' -and $c -notmatch 'Light\((npc|foe|prey|target)\)') { throw "$k moves a foe without asking who may (Light, D-037)." }
    if ($c -match 'override void DrawBehind' -and $c -notmatch 'Projectile\.hide = true;') { throw "$k overrides DrawBehind and is not hidden: it would never be called." }
    if ($c -match 'numHits') { throw "${k}: numHits is not counted the same on every client; StruckFoes is." }
    if ($c -match '\.Hurt\(') { throw "$k hurts a player (D-042)." }
}
if ($spell.IceWall -notmatch 'if \(Main\.netMode != NetmodeID\.MultiplayerClient\)') { throw "What the wall of ice stops, the server stops (D-037)." }
if ($spell.GhostGunner -notmatch 'NetMessage\.SendData\(MessageID\.TeleportEntity') { throw "Everybody sees the ghost's trade of places." }
if ($moves -notmatch 'override bool FreeDodge\(Player\.HurtInfo info\)') { throw "Nothing touches you in the kata's first moment (FreeDodge)." }

# --- 4. What a gun does besides its bullets is not a shot -------------------------------------------------------
if ($spell.GunSpell -notmatch 'Projectile\.DamageType = DamageClass\.Ranged;' -or $spell.GunSpell -notmatch 'HasElement => false;') { throw "What a gun does besides its bullets strikes as Ranged, with no element." }
if ((Src "Content\Globals\WeakPointGlobalProjectile.cs") -notmatch 'StaffSpell') { throw "The weak points do not read what is no shot, and Dead Eye's call is not spent on it." }
$base = Src "$items\GunnerGun.cs"
if ($base -notmatch 'CanConsumeAmmo\(Item ammo, Player player\) => !Quiet\(player\);' -or $base -notmatch 'Quiet\(Player player\) => player\.altFunctionUse == 2 && !SecondShoots;') { throw "A right button that fires no bullet spends none." }
if ($base -notmatch 'sealed override bool AltFunctionUse\(Player player\) => SecondUse\(player\);') { throw "The right button works when it has something to do (SecondUse)." }
if ($base -notmatch 'sealed override bool CanUseItem\(Player player\)[\s\S]{0,120}if \(!Ready\(player\)\)') { throw "A gun that is not loaded, or not in the hand, does not fire (Ready)." }

# --- 5. Said, with its numbers (D-040) --------------------------------------------------------------------------
$signs = Src "Content\Progression\GunSignatures.cs"
foreach ($n in $arsenal.Keys) {
    if ($n -eq 'VortexRipper') { continue }          # (its own tooltip says its stasis, with MostHanging)
    if ($signs -notmatch "nameof\($n\) => ") { throw "GunSignatures does not say what $n does." }
    $right = $signs.Substring($signs.IndexOf('string RightOf('))
    if ($weapon[$n] -match 'bool (SecondUse|AltFunctionUse)\(Player' -and $right -notmatch "nameof\($n\) => ") { throw "GunSignatures does not say what $n's right button does." }
    if ($weapon[$n] -notmatch ': GunnerGun' -and $weapon[$n] -notmatch 'GunSignatures\.AddLines\(Mod, tooltips, Name\)') { throw "$n does not show its lines." }
}
if ($base -notmatch 'GunSignatures\.AddLines\(Mod, tooltips, Name\)') { throw "The guns do not show their lines." }

# --- 6. The drawing (D-078) ---------------------------------------------------------------------------------------
Add-Type -AssemblyName System.Drawing
$table = Src "Content\Systems\WeaponAnimationSystem.cs"
$shape = @{}
foreach ($n in $arsenal.Keys) {
    $frames = [int][regex]::Match($table, '\("' + $n + '", (\d+), \d+\)').Groups[1].Value
    if ($frames -lt 2) { throw "$n is not in WeaponAnimationSystem's table." }
    $bmp = New-Object System.Drawing.Bitmap (Join-Path $repoRoot "$(Rel $n).png")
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
    if ($frames -ne $(if ($n -eq 'ScrapPistol') { 5 } else { 4 })) { throw "$n is drawn in four frames (the Scrap Pistol in five: four pairs of rounds and none)." }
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

# A fast round strikes along the line it has just flown: the Vortex Ripper went past a foe at some distances (2026-12-26).
$round = Get-Content -Raw (Join-Path $repoRoot "Content\Projectiles\Ranger\Guns\GunRound.cs")
if ($round -notmatch "override bool\? Colliding" -or $round -notmatch "Projectile\.Center - Projectile\.velocity, Projectile\.Center") {
    throw "GunRound must strike along the line it has just flown, or a fast round goes past a small foe."
}

Write-Host "Gun moves source smoke test passed ($($arsenal.Count) guns, $($ownerOf.Count) spells, none shared)."

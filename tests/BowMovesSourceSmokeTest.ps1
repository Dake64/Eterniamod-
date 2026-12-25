$ErrorActionPreference = "Stop"

# EVERY BOW FIGHTS IN ITS OWN WAY (D-077 and D-078, 2026-12-24). The owner: "quiero que cada arma no se sienta otra
# arma de la subclase si no que se sienta una identidad por arma". Until then a bow was a rate, a damage and one
# line on its arrow. Now:
#
#   Training Bow           let go when the string clicks
#   Hunter's Branch        faster on the run, steadier standing; a spring back
#   Woodland Longbow       the farther the harder; a shot at the sky that falls on the cursor
#   Revenite Longbow       a stake that carries a foe off and nails it to the wall
#   Falcon Bow             every third arrow is a falcon; whistle, and they all stoop
#   Wind Whisper           arrows that follow the cursor
#   Jungle Stinger         a hive in the foe, and its wasps
#   Corrupt Hunter         what goes into the ground comes out as a devourer
#   Crimson Hunter         threads of blood, torn out together
#   Molten Longbow         a curtain of fire to shoot through
#   Longbow                three breaths, standing still
#   Mythril Precision Bow  the same spot, until it goes out the other side
#   Frostpiercer           ice that closes round a foe, and is broken on the rest
#   Chlorophyte Sniper Bow roots that share the blow, and are pulled tight
#   Eclipse Recurve        suns with one button, moons with the other
#   Temple Judgement       pillars, and beams between them
#   Dragonbone Bow         two dragons coiled round the shot
#   Celestial Horizon      a ring of stars that rains
#   Eternal Horizon        one shot that cuts the sky
#
# What each is worth, plain and played well, is BowDpsSourceSmokeTest's job. Here: that no gesture is shared, that
# what is left in the world is bounded, who decides in multiplayer, that it still is an arrow of the Archer's,
# that what it does is said, and that no two look alike.

$repoRoot = Split-Path -Parent $PSScriptRoot
function Src($rel) { $p = Join-Path $repoRoot $rel; if (-not (Test-Path $p)) { throw "Missing $rel" }; return Get-Content -Raw $p }
$items = "Content\Items\Weapons\Ranger"; $spells = "Content\Projectiles\Ranger\BowMoves"

# --- 1. A gesture each ----------------------------------------------------------------------------------------
$arsenal = [ordered]@{
    TrainingBow = 'TrainingDraw'; HuntersBranch = ''; WoodlandLongbow = 'SkyArrow'; ReveniteLongbow = 'CarryingStake'; FalconBow = 'Falcon'; WindWhisper = ''
    JungleStinger = 'StingerHive'; CorruptHunter = 'BurrowingDevourer'; CrimsonHunter = 'BloodThread'; MoltenLongbow = 'FireCurtain'; Longbow = 'LongbowDraw'
    MythrilPrecisionBow = 'DrivenArrow'; Frostpiercer = 'IceBlock'; ChlorophyteSniperBow = 'RootMark'; EclipseRecurve = 'SkyMark'; TempleJudgement = 'SunPillar'
    DragonboneBow = 'CoiledDragon'; CelestialHorizon = 'HorizonMark'; EternalHorizon = 'HorizonCut'
}
function Rel($n) { if ($n -eq 'Longbow') { return "Content\Items\Weapons\Promotion\$n" }; return "$items\$n" }
$helpers = 'BowSpell', 'StuckSpell', 'BowDraw', 'SkyShot'
$spell = @{}; foreach ($f in Get-ChildItem (Join-Path $repoRoot $spells) -Filter *.cs) { $spell[$f.BaseName] = Get-Content -Raw $f.FullName }
$weapon = @{}; foreach ($n in $arsenal.Keys) { $weapon[$n] = Src "$(Rel $n).cs" }
foreach ($f in Get-ChildItem (Join-Path $repoRoot $items) -Filter *.cs) {
    if ((Get-Content -Raw $f.FullName) -match 'class \w+ : ArcherBow\b' -and -not $arsenal.Contains($f.BaseName)) { throw "$($f.BaseName) is a bow with no way of its own (D-077): add it here with its gesture." }
}
$ownerOf = @{}
foreach ($n in $arsenal.Keys) {
    $todo = [System.Collections.Generic.Queue[string]]::new(); $seen = @{}
    foreach ($m in [regex]::Matches($weapon[$n], '(?:Cast|Stick|Begin|ProjectileType)<(?:[\w.]+\.)?(\w+)>')) { if ($spell.ContainsKey($m.Groups[1].Value)) { $todo.Enqueue($m.Groups[1].Value) } }
    while ($todo.Count -gt 0) {
        $k = $todo.Dequeue(); if ($seen[$k]) { continue }; $seen[$k] = $true
        if ($ownerOf.ContainsKey($k) -and $ownerOf[$k] -ne $n) { throw "$n and $($ownerOf[$k]) share ${k}: every bow has its own." }
        $ownerOf[$k] = $n
        foreach ($m in [regex]::Matches($spell[$k], '(?:Send|Spawn|Cast|ProjectileType)<(\w+)>')) { if ($m.Groups[1].Value -ne $k -and $spell.ContainsKey($m.Groups[1].Value)) { $todo.Enqueue($m.Groups[1].Value) } }
    }
    if ($arsenal[$n] -and -not $seen[$arsenal[$n]]) { throw "$n no longer has its $($arsenal[$n]) (D-077)." }
}
foreach ($k in $spell.Keys) {
    if ($helpers -contains $k) { continue }
    if (-not $ownerOf.ContainsKey($k)) { throw "$k belongs to no bow." }
    if ($spell[$k] -notmatch "class $k : (BowSpell|StuckSpell|BowDraw|SkyShot)\b") { throw "$k must be a BowSpell, one that stays in a foe (StuckSpell), one from the sky (SkyShot) or a string held drawn (BowDraw)." }
}
# the two whose way is in the archer's own legs and hand
if ($weapon.HuntersBranch -notmatch 'player\.velocity = new Vector2\(away \* SpringBack, -SpringUp\);' -or $weapon.HuntersBranch -notmatch 'Moving\(player\) \? MovingPace : 1f') { throw "The Hunter's Branch runs, stands and springs back." }
if ($weapon.WindWhisper -notmatch 'arrow\.velocity\.RotatedBy\(MathHelper\.Clamp\(MathHelper\.WrapAngle\(wanted - now\), -Turn, Turn\)\)') { throw "The Wind Whisper's arrows turn after the cursor, a little a tick." }

# --- 2. What is left in the world is bounded ------------------------------------------------------------------
foreach ($pin in @(@('FalconBow', 'Flock', 3), @('MoltenLongbow', 'Curtains', 2), @('CrimsonHunter', 'Barbs', 5), @('CrimsonHunter', 'DrinkMost', 12), @('MythrilPrecisionBow', 'Deepest', 5), @('ChlorophyteSniperBow', 'RootDepth', 6), @('EclipseRecurve', 'Most', 5), @('TempleJudgement', 'Pillars', 3))) {
    $v = [int][regex]::Match($weapon[$pin[0]], "const int $($pin[1]) = (\d+);").Groups[1].Value
    if ($v -ne $pin[2]) { throw "$($pin[0]): $($pin[1]) is $($pin[2]) ($v found): its words or its worth count on it." }
}
if ($spell.StuckSpell -notmatch 'State = Math\.Min\(State \+ 1f, most\);') { throw "What an arrow leaves in a foe is fed up to a most." }
if ($spell.BowDraw -notmatch 'if \(Find<T>\(cast\.Player\) != null') { throw "One string is drawn at a time." }
if ($weapon.CrimsonHunter -notmatch 'Math\.Min\(drink, DrinkMost\)') { throw "Tearing the threads out gives back DrinkMost at most, however many foes are on them." }
if ($weapon.FalconBow -notmatch 'if \(place >= Flock') { throw "A falcon too many lets the oldest go." }

# --- 3. Multiplayer: who decides ------------------------------------------------------------------------------
foreach ($k in $spell.Keys) {
    $c = $spell[$k]
    if ($c -match 'Main\.MouseWorld' -and $c -notmatch '\bMine\b') { throw "$k reads the cursor without asking whose it is (D-038)." }
    if ($c -match '(npc|foe|prey)\.velocity (=|\*=|\+=)' -and $c -notmatch 'Light\((npc|foe|prey|target)\)') { throw "$k moves a foe without asking who may (Light, D-037)." }
    if ($c -match 'override void DrawBehind' -and $c -notmatch 'Projectile\.hide = true;') { throw "$k overrides DrawBehind and is not hidden: it would never be called." }
    if ($c -match 'numHits') { throw "${k}: numHits is not counted the same on every client; StruckFoes is." }
    if ($c -match '\.Hurt\(') { throw "$k hurts a player (D-042)." }
}
foreach ($n in $arsenal.Keys) {
    if ($weapon[$n] -match 'override void OnArrowHit' -and $weapon[$n] -match 'Stick<' -and $weapon[$n] -notmatch 'player\.whoAmI != Main\.myPlayer\)\s*\{\s*return;') { throw "$n leaves something in a foe on a client that is not its archer's (D-038)." }
}
if ($weapon.WindWhisper -notmatch 'player\.whoAmI != Main\.myPlayer \|\| !player\.controlUseItem') { throw "Only the archer's client reads the cursor for the Wind Whisper's arrows." }

# --- 4. It is still an arrow of the Archer's --------------------------------------------------------------------
if ($spell.BowSpell -notmatch 'Projectile\.DamageType = DamageClass\.Ranged;\s*Projectile\.arrow = true;' -or $spell.BowSpell -notmatch 'HasElement => false;') { throw "What a bow sends strikes as an arrow: the prey, the distance and the Concentration read it." }
$bowGlobal = Src "Content\Globals\ArcherBowGlobalProjectile.cs"
if ($bowGlobal -notmatch 'is StaffSpell' -or $bowGlobal -notmatch 'OnArrowGround\(') { throw "The bow's arrow hooks leave what it sends alone, and tell it when its arrow meets the ground." }
$base = Src "$items\ArcherBow.cs"
if ($base -notmatch 'CanConsumeAmmo\(Item ammo, Player player\) => player\.altFunctionUse != 2 \|\| SecondShoots;') { throw "A right button that looses no arrow spends none." }
if ($base -notmatch 'sealed override bool AltFunctionUse\(Player player\) => SecondUse\(player\);') { throw "The right button works when it has something to do (SecondUse)." }
if ($spell.BowDraw -notmatch 'draw\.perfect = archer\.ShotIsPerfect;' -or $spell.BowDraw -notmatch 'GunRoundLook\.MarkHeavy\(arrow\);') { throw "A string held drawn remembers the Perfect Shot it was nocked with." }

# --- 5. Said, with its numbers (D-040) --------------------------------------------------------------------------
$signs = Src "Content\Progression\BowSignatures.cs"
foreach ($n in $arsenal.Keys) {
    if ($signs -notmatch "nameof\($n\) => ") { throw "BowSignatures does not say what $n does." }
    if ($weapon[$n] -match 'bool SecondUse\(Player' -and ([regex]::Matches($signs, "nameof\($n\) => ")).Count -lt 2) { throw "BowSignatures does not say what $n's right button does." }
    if ($weapon[$n] -match ': ModItem' -and $weapon[$n] -notmatch 'BowSignatures\.AddLines\(Mod, tooltips, Name\)') { throw "$n does not show its lines." }
}

# --- 6. The drawing (D-078) ---------------------------------------------------------------------------------------
Add-Type -AssemblyName System.Drawing
$table = Src "Content\Systems\WeaponAnimationSystem.cs"
$shape = @{}
foreach ($n in $arsenal.Keys) {
    $frames = [int][regex]::Match($table, '\("' + $n + '", (\d+), \d+\)').Groups[1].Value
    if ($frames -lt 2) { throw "$n is not in WeaponAnimationSystem's table." }
    $bmp = New-Object System.Drawing.Bitmap (Join-Path $repoRoot "$(Rel $n).png")
    try {
        if ($weapon[$n] -notmatch "Item\.width = $($bmp.Width);" -or $weapon[$n] -notmatch "Item\.height = $($bmp.Height / $frames);") { throw "$n must be as big as its frame ($($bmp.Width)x$($bmp.Height / $frames)): its grip and its arrow are placed by it." }
        $cw = $bmp.Width / 2; $ch = $bmp.Height / 2 / $frames; $pix = New-Object 'int[][]' $frames
        for ($f = 0; $f -lt $frames; $f++) {
            $one = New-Object 'int[]' ($cw * $ch)
            for ($y = 0; $y -lt $ch; $y++) { for ($x = 0; $x -lt $cw; $x++) { $one[$y * $cw + $x] = $bmp.GetPixel($x * 2, ($f * $ch + $y) * 2).ToArgb() } }
            $pix[$f] = $one
        }
    } finally { $bmp.Dispose() }

    # its frames are its string, each told from the next at a glance
    if ($weapon[$n] -match ': ModItem' -and $weapon[$n] -notmatch 'int HeldFrame\(Player') { throw "${n}'s frames are how far its string is pulled (HeldFrame)." }
    if ($frames -ne 5) { throw "$n is drawn in five frames: at rest, nocked, and three of the pull." }
    for ($f = 1; $f -lt $frames; $f++) {
        $d = 0; for ($i = 0; $i -lt $pix[0].Length; $i++) { if ($pix[$f][$i] -ne $pix[$f - 1][$i]) { $d++ } }
        if ($d -lt $(if ($f -lt 4) { 5 } else { 9 })) { throw "$n's frames $($f - 1) and $f differ in $d pixels: a state nobody would see." }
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

Write-Host "Bow moves source smoke test passed ($($arsenal.Count) bows, $($ownerOf.Count) spells, none shared)."

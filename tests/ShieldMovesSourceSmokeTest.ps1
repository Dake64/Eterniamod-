$ErrorActionPreference = "Stop"

# EVERY SHIELD FIGHTS ITS OWN WAY AND LOOKS IT (D-077 and D-078, 2026-12-24). The owner: "quiero que cada
# arma no se sienta otra arma de la subclase si no que se sienta una identidad por arma", and then "te
# falta mejorar los sprites tmb". The aura stays the shields' common ground (hold the left button); over
# it each one has a GESTURE (the right button, or what its tooltip says):
#
#   Wooden Shield       SHOVE        steps in behind the boss and pushes
#   Training Shield     PARRY        turns the blow in the instant it lands
#   Iron Shield         THROW        a discus that bounces between foes and comes back
#   Corrupt Shield      JAWS         bites by itself whoever struck its bearer, and chews
#   Glacial Shield      SLED         ridden, on ice it leaves behind
#   Ember Shield        SLAM         driven into the ground: a ring of fire, wider with each blow taken
#   Holy Shield         PLANT        stands by itself under a dome while its bearer fights
#   Mythril Bulwark     CHORD        lets out ahead the blows it has been ringing with
#   Hallowed Bulwark    MIRROR       small shots leave as light toward the cursor
#   Nightfall Barrier   SINK         into its night, and out behind the foe
#   Plaguebringer Wall  ROOTS        a living wall where the cursor is
#   Luminite Barrier    HIGH TIDE    let go at the crest, it throws a full moon
#   Eternal Aegis       FOUR PETALS  four blows light it; it stands before you, and bursts
#
# Here: that no shield shares its gesture, what each gesture is worth over the aura alone, what makes it
# work in multiplayer, and that the drawing is one no other shield has and its frames tell its state.

Add-Type -AssemblyName System.Drawing
$repoRoot = Split-Path -Parent $PSScriptRoot
$shieldDir = Join-Path $repoRoot "Content\Items\Weapons\Guardian"
$G = "Content\Projectiles\Guardian"
function Src($rel) { $p = Join-Path $repoRoot $rel; if (-not (Test-Path $p)) { throw "Missing $rel" }; return Get-Content -Raw $p }
function Num($src, $name) {
    $m = [regex]::Match($src, "const (?:float|int|uint) $name = ([0-9.]+)f?;")
    if (-not $m.Success) { throw "No constant $name." }
    return [double]$m.Groups[1].Value
}
function Prop($src, $name) {
    $m = [regex]::Match($src, "override int $name => ([0-9]+);")
    if (-not $m.Success) { throw "No $name." }
    return [double]$m.Groups[1].Value
}
function Pins($src, $file, $pins) { foreach ($k in $pins.Keys) { if (-not $src.Contains($k)) { throw "$file lost '$k': $($pins[$k])" } } }

$shields = [ordered]@{
    WoodenShield = 'SHOVE'; TrainingShield = 'PARRY'; IronShield = 'THROW'; CorruptShield = 'JAWS'; GlacialShield = 'SLED'; EmberShield = 'SLAM'; HolyShield = 'PLANT'
    MythrilBulwark = 'CHORD'; HallowedBulwark = 'MIRROR'; NightfallBarrier = 'SINK'; PlaguebringerWall = 'ROOTS'; LuminiteBarrier = 'HIGH TIDE'; EternalAegis = 'FOUR PETALS'
}
$code = @{}; foreach ($n in $shields.Keys) { $code[$n] = Src "Content\Items\Weapons\Guardian\$n.cs" }

# --- 1. A gesture is one shield's --------------------------------------------------------------------
$bearer = @{}
foreach ($n in $shields.Keys) {
    if (-not $code[$n].Contains('GestureName => "' + $shields[$n] + '";')) { throw "$n's gesture is $($shields[$n])." }
    if ($code[$n] -notmatch 'override string GestureText =>') { throw "$n does not say on its tooltip what its gesture does." }
    foreach ($m in [regex]::Matches($code[$n], '(?:ShieldMove\.Spawn<(\w+)>|ProjectileType<(\w+)>\(\)|\b(MirrorRay)\.Send\()')) {
        $made = ($m.Groups[1].Value + $m.Groups[2].Value + $m.Groups[3].Value)
        if (Test-Path (Join-Path $repoRoot "$G\$made.cs")) { } elseif (-not (Test-Path (Join-Path $repoRoot "$G\Moves\$made.cs"))) { continue }
        if ($bearer.ContainsKey($made) -and $bearer[$made] -ne $n) { throw "$n and $($bearer[$made]) share ${made}: every shield has its own." }
        $bearer[$made] = $n
    }
}
foreach ($f in Get-ChildItem (Join-Path $repoRoot "$G\Moves") -Filter *.cs) {
    $c = Get-Content -Raw $f.FullName
    if (-not $bearer.ContainsKey($f.BaseName)) { throw "The move $($f.BaseName) belongs to no shield." }
    if ($c -notmatch "class $($f.BaseName) : ShieldMove\b") { throw "$($f.BaseName) must be a ShieldMove: it draws the shield, builds Guard and carries its bite." }
    # A cursor is only ever its owner's (D-038).
    if ($c -match 'Main\.MouseWorld' -and $c -notmatch 'Projectile\.owner == Main\.myPlayer') { throw "$($f.BaseName) reads the cursor without asking whose move it is (D-038)." }
}

# --- 2. What each gesture is worth over the aura alone, on ONE foe ---------------------------------------
# The aura is one blow every AuraPulseInterval. What it gives is counted for a round (the gesture and its
# rest), with the aura missing while the shield is off the arm. A bearer is not struck again for 40 ticks
# (vanilla's immunity), so a gesture fed by blows cannot be fed faster than that.
$struck = 40.0; $warm = Num (Src "$G\DefensiveAuraProjectile.cs") 'WarmupTicks'
$worth = [ordered]@{}
function Worth($n, $blows, $round, $away) { $every = Prop $code[$n] 'AuraPulseInterval'; return ($blows + ($round - $away) / $every) / ($round / $every) }

# (a) for whoever presses it
$s = $code.WoodenShield; $worth.WoodenShield = Worth 'WoodenShield' (Num $s 'ShoveDamage') (Prop $s 'GestureRest') 0
$s = $code.IronShield                                                                       # out and back, some 40 ticks, then it arms again
$worth.IronShield = Worth 'IronShield' (2 * (Num $s 'ThrowDamage')) (52 + (Prop $s 'GestureRest')) 52
$s = $code.CorruptShield; $worth.CorruptShield = Worth 'CorruptShield' ([Math]::Floor((Num $s 'ChewTicks') / (Num $s 'BiteEvery')) * (Num $s 'BiteDamage')) (Num $s 'JawRest') 0
$s = $code.GlacialShield; $ride = Num $s 'SledTicks'
$worth.GlacialShield = Worth 'GlacialShield' ((Num $s 'RamDamage') + [Math]::Floor(($ride + (Num $s 'IceTicks')) / 40) * (Num $s 'IceDamage')) ($ride + (Prop $s 'GestureRest')) $ride
$s = $code.HolyShield; $worth.HolyShield = Worth 'HolyShield' ((Num $s 'DomeTicks') / (Num $s 'DomeEvery') * (Num $s 'DomeDamage')) (Prop $s 'GestureRest') (Num $s 'DomeTicks')
$s = $code.NightfallBarrier; $worth.NightfallBarrier = Worth 'NightfallBarrier' (Num $s 'BackDamage') (Prop $s 'GestureRest') 0
$s = $code.PlaguebringerWall; $worth.PlaguebringerWall = Worth 'PlaguebringerWall' ((Num $s 'WallTicks') / (Num $s 'WallEvery') * (Num $s 'WallDamage')) (Prop $s 'GestureRest') 0
$s = $code.LuminiteBarrier                                                                  # let go once a tide, and raised again
$worth.LuminiteBarrier = Worth 'LuminiteBarrier' (Num $s 'MoonDamage') (Num $s 'TideTicks') ((Num $s 'MoonTicks') + $warm)
foreach ($n in $worth.Keys) { if ($worth[$n] -gt 1.35 -or ($worth[$n] -lt 0.95 -and $n -ne 'HolyShield')) { throw ("{0}'s gesture and the aura deal {1:0.00}x the aura alone (0.95 to 1.35)." -f $n, $worth[$n]) } }
if ($worth.HolyShield -lt 0.55) { throw ("The Holy Shield, planted, deals {0:0.00}x its aura: too little even with the hands free." -f $worth.HolyShield) }

# (b) for whoever stands in front of the blows, or meets them in their instant: the Guardian's trade
$fed = [ordered]@{}
$s = $code.EmberShield; $most = Num $s 'MostBlows'
$fed.EmberShield = Worth 'EmberShield' ((Num $s 'SlamDamage') + $most * (Num $s 'PerBlow')) ([Math]::Max($most * $struck, (Prop $s 'GestureRest'))) 0
$s = $code.MythrilBulwark; $most = Num $s 'MostRings'
$fed.MythrilBulwark = Worth 'MythrilBulwark' ($most * (Num $s 'RingDamage')) ($most * $struck) 0
$s = $code.HallowedBulwark; $fed.HallowedBulwark = Worth 'HallowedBulwark' (Num $s 'RayDamage') (Num $s 'MirrorRest') 0
$s = $code.EternalAegis; $fed.EternalAegis = Worth 'EternalAegis' (Num $s 'BurstDamage') ((Num $s 'Quarters') * $struck + (Num $s 'WallTicks')) 0
$s = $code.TrainingShield; $fed.TrainingShield = Worth 'TrainingShield' (Num $s 'ParryDamage') ([Math]::Max($struck, (Prop $s 'GestureRest'))) 0
foreach ($n in $fed.Keys) { if ($fed[$n] -gt 2.0 -or $fed[$n] -lt 1.3) { throw ("{0}, fed by every blow there can be, deals {1:0.00}x its aura (1.30 to 2.00)." -f $n, $fed[$n]) } }
if ((Num $code.TrainingShield 'ParryTicks') -gt 14) { throw "The parry is an instant, not a stance." }

# --- 3. Off the arm there is no aura -----------------------------------------------------------------------
$move = Src "Content\Projectiles\Held\ShieldMove.cs"
foreach ($n in 'ShieldThrow', 'ShieldSled') { if ((Src "$G\Moves\$n.cs") -notmatch 'override bool LeavesArm =>') { throw "While the shield is off the arm ($n) it guards nobody." } }
if ((Src "$G\DefensiveAuraProjectile.cs") -notmatch 'static bool Stands\(Player player\)[\s\S]{0,220}!Held\.ShieldMove\.Away\(player\)') { throw "The aura stands on a shield that is on the arm (Stands)." }

# --- 4. Multiplayer: who decides ------------------------------------------------------------------------------
Pins $move 'ShieldMove' @{ 'Main.GameUpdateCount - tick <= 1' = 'what draws the shield ends by itself, also when the count starts again in another world.' }
$state = Src "Content\Players\ShieldMovePlayer.cs"
if ($state -notmatch 'override void OnHurt\(Player\.HurtInfo info\)\s*\{\s*if \(Player\.whoAmI == Main\.myPlayer') { throw "A blow taken is counted once, by the client of who took it (D-038)." }
if ((Src "Content\Items\Weapons\Guardian\ShieldWeapon.cs") -notmatch 'override void HoldItem\(Player player\)\s*\{\s*if \(player\.whoAmI == Main\.myPlayer\)') { throw "Only the bearer's client reads the right button." }
Pins (Src "$G\ShotWard.cs") 'ShotWard' @{
    'ReturnedShot.CanTurn(shot)' = 'only small shots in flight are stopped, never a beam or a blast.'
    'if (shot.owner == Main.myPlayer)' = 'whoever keeps the shot ends it for everyone.'
}
foreach ($n in 'RootWall', 'AegisWall') {
    if ((Src "$G\$n.cs") -notmatch 'NetmodeID\.MultiplayerClient') { throw "$n turns foes back on the server only (D-037)." }
}
if ((Src "$G\JawTrap.cs") -notmatch 'GrippedNPC\.Hold\(') { throw "The jaws hold a foe the way every grip does (GrippedNPC), which the server respects." }
if ($code.CorruptShield -notmatch 'GrippedNPC\.Fits\(striker\)') { throw "No boss is held by the jaws: it is only bitten." }
Pins (Src "$G\Moves\NightSink.cs") 'NightSink' @{
    'MessageID.PlayerControls' = 'the others must see where it came out.'
    'Owner.fallStart' = 'coming out lower down is not a fall.'
}
foreach ($f in Get-ChildItem (Join-Path $repoRoot $G) -Recurse -Filter *.cs) {
    $c = Get-Content -Raw $f.FullName
    if ($c -match 'override void DrawBehind' -and $c -notmatch 'Projectile\.hide = true;') { throw "$($f.BaseName) overrides DrawBehind and is not hidden: it would never be called." }
    if ($c -match 'Main\.player\[Projectile\.owner\]\.Hurt\(') { throw "$($f.BaseName) hurts its own bearer (D-042)." }
}

# --- 5. The drawing (D-078) --------------------------------------------------------------------------------------
$table = Src "Content\Systems\WeaponAnimationSystem.cs"
$shape = @{}
foreach ($n in $shields.Keys) {
    $row = [regex]::Match($table, '\("' + $n + '", (\d+), (\d+)\)'); $frames = [int]$row.Groups[1].Value
    $size = [int][regex]::Match($code[$n], 'SetShieldDefaults\(size: (\d+)').Groups[1].Value
    $png = Join-Path $shieldDir "$n.png"
    if (-not (Test-Path (Join-Path $shieldDir "${n}_Glow.png"))) { throw "$n has no glow sheet." }
    $bmp = New-Object System.Drawing.Bitmap $png
    try {
        if ($bmp.Width -ne $size -or $bmp.Height -ne $size * $frames) { throw "$n.png is $($bmp.Width)x$($bmp.Height); a shield's frame is a square as big as the item ($size), $frames of them." }
        $cells = $size / 2; $pix = New-Object 'int[][]' $frames
        for ($f = 0; $f -lt $frames; $f++) {
            $row1 = New-Object 'int[]' ($cells * $cells)
            for ($y = 0; $y -lt $cells; $y++) { for ($x = 0; $x -lt $cells; $x++) { $row1[$y * $cells + $x] = $bmp.GetPixel($x * 2, $f * $size + $y * 2).ToArgb() } }
            $pix[$f] = $row1
        }
    } finally { $bmp.Dispose() }

    # where a frame is a STATE, each must be told from the next at a glance
    if ($code[$n] -match 'override int HeldFrame\(') {
        for ($f = 1; $f -lt $frames; $f++) {
            if ($n -eq 'HallowedBulwark' -and $f -ne 2 -or $n -eq 'CorruptShield' -and $f -ne 2) { continue }      # (two of a kind: a glint, a jaw that chews)
            $d = 0; for ($i = 0; $i -lt $pix[0].Length; $i++) { if ($pix[$f][$i] -ne $pix[$f - 1][$i]) { $d++ } }
            if ($d -lt 10) { throw "$n's frames $($f - 1) and $f differ in $d pixels: a state nobody would see." }
        }
        if ($n -eq 'EternalAegis' -and $frames -ne (Num $code[$n] 'Quarters') + 1) { throw "The Aegis has a frame for each number of lit quarters, none included." }
    }

    # its outline, on a 24x24 grid whatever its size: no two shields share one
    $mask = New-Object 'bool[]' 576; $first = $pix[0]
    for ($y = 0; $y -lt 24; $y++) { for ($x = 0; $x -lt 24; $x++) { $mask[$y * 24 + $x] = $first[[int][Math]::Floor($y * $cells / 24) * $cells + [int][Math]::Floor($x * $cells / 24)] -ne 0 } }
    foreach ($o in $shape.Keys) {
        $both = 0; $any = 0
        for ($i = 0; $i -lt 576; $i++) { if ($mask[$i] -or $shape[$o][$i]) { $any++; if ($mask[$i] -and $shape[$o][$i]) { $both++ } } }
        # (the two round ones are told apart by what is in them: a wooden boss, a steel discus)
        if ($both / $any -gt 0.93 -and -not (@($n, $o) -contains 'WoodenShield' -and @($n, $o) -contains 'IronShield')) { throw ("{0} and {1} share an outline ({2:0.00} alike)." -f $n, $o, ($both / $any)) }
    }
    $shape[$n] = $mask
}

$all = @(); foreach ($n in $worth.Keys) { $all += "{0} {1:0.00}" -f $n, $worth[$n] }; foreach ($n in $fed.Keys) { $all += "{0} {1:0.00} fed" -f $n, $fed[$n] }
Write-Host ("Shield moves source smoke test passed ({0}; over the aura alone)." -f ($all -join ', '))

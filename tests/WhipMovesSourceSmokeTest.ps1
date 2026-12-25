$ErrorActionPreference = "Stop"

# EVERY WHIP FIGHTS IN ITS OWN WAY (D-077 and D-078, 2026-12-25): GunMovesSourceSmokeTest's rules, for the Summoner's 16
# whips and the 3 of the promotions.
#
#   Training Whip     only the tip cracks
#   Leather Lash      a lasso
#   Thorn Lash        barbs that take root
#   Bloodfang Whip    bites going, tears coming back
#   Molten Lash       a ring of fire over the head (WeaponMovesSourceSmokeTest weighs it)
#   Revenite Lash     a soul cord a creature flies along
#   Nullsteel Lash    in through one rift and out of another
#   Beastcaller Whip  three orders: dive, charge, guard
#   Feral Lash        two whips that cross
#   Savage Lash       stays wound round the foe
#   Wildmend Lash     flowers that heal, and burst
#   Alpha's Lash      a ghost wolf that howls to the pack
#   Circuit Lash      a cable that stays plugged in
#   Fusion Lash       a ball of souls
#   Legion Lash       ghost riders
#   Omega Lash        a route drawn in the air
#   Beast Whip        lashed across them, your creatures leap
#   Fusion Whip       two summons that become one
#   Tech Whip         a claw that picks up scrap
#
# Here: that no gesture is shared, that what is left in the world is bounded, who decides in multiplayer, that what each
# does is said with its numbers, that played well none passes 1.7x the vanilla whip of its stage, and that no two look alike.

$repoRoot = Split-Path -Parent $PSScriptRoot
function Src($rel) { $p = Join-Path $repoRoot $rel; if (-not (Test-Path $p)) { throw "Missing $rel" }; return Get-Content -Raw $p }
$items = "Content\Items\Weapons\Summoner"; $lashes = "Content\Projectiles\Summoner"; $spells = "$lashes\WhipMoves"
$gifts = @('BeastWhip', 'FusionWhip', 'TechWhip')
function PathOf($n, $ext) { if ($gifts -contains $n) { "Content\Items\Weapons\Promotion\$n$ext" } else { "$items\$n$ext" } }

# --- 1. A gesture each ----------------------------------------------------------------------------------------
# its lash, and the spell its gesture is made of ('' : the lash itself bends or bites in its own way)
$whips = [ordered]@{
    TrainingWhip = @('TrainingWhipProjectile', ''); LeatherLash = @('LeatherWhipProjectile', 'LeatherLasso'); ThornLash = @('ThornWhipProjectile', 'ThornCaltrop')
    BloodfangWhip = @('BloodfangWhipProjectile', 'FangTear'); MoltenLash = @('MoltenWhipProjectile', ''); ReveniteLash = @('ReveniteLashProjectile', 'CreatureLeap')
    NullsteelLash = @('NullsteelLashProjectile', ''); BeastcallerWhip = @('BeastcallerWhipProjectile', 'PackGuard'); FeralLash = @('FeralWhipProjectile', 'FeralCross')
    SavageLash = @('SavageWhipProjectile', 'SavageCoil'); WildmendLash = @('WildmendWhipProjectile', 'WildmendFlower'); AlphasLash = @('AlphaWhipProjectile', 'CreatureLeap')
    CircuitLash = @('CircuitLashProjectile', 'PluggedCable'); FusionLash = @('FusionLashProjectile', 'SoulFlail'); LegionLash = @('LegionWhipProjectile', 'LegionRider')
    OmegaLash = @('OmegaWhipProjectile', 'OmegaRoute'); BeastWhip = @('BeastWhipProjectile', 'CreatureLeap'); FusionWhip = @('FusionWhipProjectile', 'FusionTwins'); TechWhip = @('TechWhipProjectile', 'HurledScrap')
}
$shared = @('WhipSpell', 'HeldWhip', 'WhipPack', 'CreatureLeap') # the two bases, the list of the pack, and the leap (an order each: below)
$spell = @{}; foreach ($f in Get-ChildItem (Join-Path $repoRoot $spells) -Filter *.cs) { $spell[$f.BaseName] = Get-Content -Raw $f.FullName }
$weapon = @{}; $lash = @{}; foreach ($n in $whips.Keys) { $weapon[$n] = Src (PathOf $n '.cs'); $lash[$n] = Src "$lashes\$($whips[$n][0]).cs" }
$memory = Src "Content\Players\WhipMovePlayer.cs"; $barb = Src "$lashes\ThornLashBarb.cs"
foreach ($f in Get-ChildItem (Join-Path $repoRoot $items) -Filter *.cs) {
    if ((Get-Content -Raw $f.FullName) -match 'class \w+ : SummonerWhip\b' -and -not $whips.Contains($f.BaseName)) { throw "$($f.BaseName) is a whip with no way of its own (D-077): add it here with its gesture." }
}
$ownerOf = @{}
foreach ($n in $whips.Keys) {
    $from = $weapon[$n] + $lash[$n]
    if ($n -eq 'ThornLash') { $from += $barb }        # a barb that falls is the caltrop
    if ($n -eq 'FusionWhip') { $from += $memory }     # the dance is watched by the player
    $todo = [System.Collections.Generic.Queue[string]]::new(); $seen = @{}
    foreach ($m in [regex]::Matches($from, '(?:Cast|Send|ProjectileType)<(?:[\w.]+\.)?(\w+)>')) { if ($spell.ContainsKey($m.Groups[1].Value)) { $todo.Enqueue($m.Groups[1].Value) } }
    while ($todo.Count -gt 0) {
        $k = $todo.Dequeue(); if ($seen[$k]) { continue }; $seen[$k] = $true; if ($shared -contains $k) { continue }
        if ($ownerOf.ContainsKey($k) -and $ownerOf[$k] -ne $n) { throw "$n and $($ownerOf[$k]) share ${k}: every whip has its own." }
        $ownerOf[$k] = $n
        foreach ($m in [regex]::Matches($spell[$k], '(?:Send|ProjectileType)<(\w+)>')) { if ($m.Groups[1].Value -ne $k -and $spell.ContainsKey($m.Groups[1].Value)) { $todo.Enqueue($m.Groups[1].Value) } }
    }
    if ($whips[$n][1] -and -not $seen[$whips[$n][1]]) { throw "$n no longer has its $($whips[$n][1]) (D-077)." }
}
foreach ($k in $spell.Keys) {
    if ($shared -contains $k) { continue }
    if (-not $ownerOf.ContainsKey($k)) { throw "$k belongs to no whip." }
    if ($spell[$k] -notmatch "class $k : (WhipSpell|HeldWhip)\b") { throw "$k must be a WhipSpell or a HeldWhip." }
    if ($spell[$k] -notmatch 'int Lasts =>') { throw "$k must end by itself (Lasts)." }
}
# a leap is one order, and each order is one whip's
foreach ($order in @(@('ReveniteLash', 'Cord'), @('BeastWhip', 'Pounce'), @('BeastcallerWhip', 'Dive'), @('BeastcallerWhip', 'Charge'), @('AlphasLash', 'Howl'))) {
    foreach ($n in $whips.Keys) {
        $has = $lash[$n] -match "CreatureLeap\.$($order[1])\b"
        if ($has -ne ($n -eq $order[0])) { throw "The leap $($order[1]) is the $($order[0])'s alone ($n)." }
    }
}
# (the three that send nothing)
if ($lash.TrainingWhip -notmatch 'TipTouches\(' -or $lash.TrainingWhip -notmatch 'TrainingWhip\.SnapShare') { throw "Only the Training Whip's tip cracks." }
if ($lash.NullsteelLash -notmatch 'override void Bend\(' -or $lash.NullsteelLash -notmatch 'override int BrokenAt') { throw "The Nullsteel Lash goes in through one rift and out of another." }
if ($weapon.MoltenLash -notmatch 'MoltenRing') { throw "The Molten Lash goes round overhead." }

# --- 2. What is left in the world, or gathered, is bounded ----------------------------------------------------
function C($n, $name) {
    $m = [regex]::Match($weapon[$n], "public const (?:float|int) $name = ([0-9.]+)f?;")
    if (-not $m.Success) { throw "$n has no constant $name (WhipMoves reads it)." }
    [double]$m.Groups[1].Value
}
foreach ($pin in @(@('ThornLash', 'Caltrops', 12), @('BloodfangWhip', 'MostBitten', 4), @('BeastcallerWhip', 'MostCreatures', 4), @('BeastWhip', 'MostLeaps', 2), @('WildmendLash', 'MostFlowers', 4), @('AlphasLash', 'MostPack', 4),
                   @('CircuitLash', 'MostDrones', 3), @('FusionLash', 'MostSouls', 5), @('LegionLash', 'Row', 5), @('OmegaLash', 'MostDrones', 5), @('TechWhip', 'MostScrap', 3))) {
    if ((C $pin[0] $pin[1]) -ne $pin[2]) { throw "$($pin[0]): $($pin[1]) is $($pin[2]): its words, its drawing or its worth count on it." }
}
foreach ($one in @(@('LeatherLash', 'LeatherLasso'), @('FusionLash', 'SoulFlail'), @('OmegaLash', 'OmegaRoute'))) {
    if ($weapon[$one[0]] -notmatch "Find<$($one[1])>\(player\) == null") { throw "$($one[0]) has one of its own out at a time." }
}

# --- 3. Multiplayer, and who counts as a summon ---------------------------------------------------------------
foreach ($k in $spell.Keys) {
    $c = $spell[$k]
    if ($c -match 'Main\.MouseWorld' -and $c -notmatch '\bMine\b') { throw "$k reads the cursor without asking whose it is (D-038)." }
    if ($c -match '(npc|foe|prey)\.velocity(\.X|\.Y)? (=|\*=|\+=)' -and $c -notmatch 'Light\((npc|foe|prey|target)\)') { throw "$k moves a foe without asking who may (Light, D-037)." }
    if ($c -match 'override void DrawBehind' -and $c -notmatch 'Projectile\.hide = true;') { throw "$k overrides DrawBehind and is not hidden: it would never be called." }
    if ($c -match 'numHits') { throw "${k}: numHits is not counted the same on every client." }
    if ($c -match '\.Hurt\(') { throw "$k hurts a player (D-042)." }
}
foreach ($n in $whips.Keys) { if ($lash[$n] -match 'Main\.MouseWorld' -and $lash[$n] -notmatch '\bMine\b|Main\.myPlayer') { throw "$n's lash reads the cursor without asking whose it is (D-038)." } }
$base = Src "$lashes\BaseEterniaWhipProjectile.cs"
if ($base -notmatch '(?s)cracked = true;.{0,60}?if \(Mine && OwnerCanUseProjectile\(\)\)') { throw "A gesture is its owner's to make (D-038), and only of who can use the whip." }
if ($spell.WhipSpell -notmatch 'CanUse\(Projectile\.owner, Subclass\)' -or $spell.HeldWhip -notmatch 'CanUse\(Projectile\.owner, Subclass\)') { throw "What a whip sends asks for its subclass, as the lash does." }
$summoner = Src "Content\Players\AdvancedSummonerPlayer.cs"
if ($summoner -notmatch 'IsAWhip\[proj\.type\] \|\| proj\.ModProjectile is WhipSpell or HeldWhip') { throw "What a whip sends marks: it is no summon, and fills no Command." }

# --- 4. Said, with its numbers (D-040) --------------------------------------------------------------------------
if ((Src "$items\SummonerWhip.cs") -notmatch 'WhipGestures\.LeftOf\(Name\), WhipGestures\.RightOf\(Name\)') { throw "The whips show their lines." }
foreach ($g in $gifts) { if ($weapon[$g] -notmatch 'WhipGestures\.LeftOf\(Name\), WhipGestures\.RightOf\(Name\)') { throw "$g shows its lines." } }
$signs = Src "Content\Progression\WhipGestures.cs"; $cut = $signs.IndexOf('string RightOf('); $left = $signs.Substring(0, $cut); $right = $signs.Substring($cut)
$hjson = Src "en-US.hjson"
foreach ($n in $whips.Keys) {
    if ($left -notmatch "nameof\($n\) => " -and $right -notmatch "nameof\($n\) => ") { throw "WhipGestures does not say what $n does." }
    if ($weapon[$n] -match 'bool AltFunctionUse\(Player' -and $right -notmatch "nameof\($n\) => ") { throw "WhipGestures does not say what $n's right button does." }
    # its own words come before those: they do not say the gesture again
    $said = [regex]::Match($hjson, "(?s)\t\t\t${n}: \{.*?\n\t\t\t\}").Value
    if ($said -notmatch 'Tooltip: *("[^"]+"|[^"\s]|\r?\n)') { throw "$n has no words of its own." }
    if ($said -match '(?i)hold it and it goes round|right click') { throw "$n's own words repeat what WhipGestures says." }
}

# --- 5. What each is worth played well, on one foe ---------------------------------------------------------------
# The lash alone is 1; its flat tag damage goes on top, as everywhere. Vanilla's whips (damage, use), 1.4.4.9's
# tModLoader.dll. More than 1.7x is D-025's; less than the lash alone, nobody would do it (D-018).
$vanilla = @{ BlandWhip = 14 * 60 / 30; ThornWhip = 18 * 60 / 30; BoneWhip = 27 * 60 / 30; CoolWhip = 45 * 60 / 30; SwordWhip = 55 * 60 / 28; ScytheWhip = 100 * 60 / 27; RainbowWhip = 180 * 60 / 30 }
$peer = @{
    TrainingWhip = 'BlandWhip'; LeatherLash = 'ThornWhip'; ThornLash = 'BoneWhip'; BloodfangWhip = 'BoneWhip'; ReveniteLash = 'BoneWhip'
    BeastWhip = 'CoolWhip'; FusionWhip = 'CoolWhip'; TechWhip = 'CoolWhip'; BeastcallerWhip = 'CoolWhip'; FusionLash = 'CoolWhip'; CircuitLash = 'CoolWhip'
    NullsteelLash = 'SwordWhip'; FeralLash = 'SwordWhip'; SavageLash = 'ScytheWhip'; WildmendLash = 'ScytheWhip'; AlphasLash = 'RainbowWhip'; LegionLash = 'RainbowWhip'; OmegaLash = 'RainbowWhip'
}
$report = @(); $use = @{}; $raw = @{}
foreach ($n in $peer.Keys) {
    $m = [regex]::Match($weapon[$n], 'SetWhipDefaults\((\d+), (\d+)')
    if ($m.Success) { $d = [double]$m.Groups[1].Value; $u = [double]$m.Groups[2].Value }
    else { $d = [double][regex]::Match($weapon[$n], 'Item\.damage = (\d+);').Groups[1].Value; $u = [double][regex]::Match($weapon[$n], 'Item\.useTime = (\d+);').Groups[1].Value }
    if ($d -le 0 -or $u -le 0) { throw "${n}: no damage or use time found." }
    $use[$n] = $u; $raw[$n] = $d * 60 / $u / $vanilla[$peer[$n]]
}
function Played($n, $worth, $uses, $how) {
    $r = $raw[$n] * $worth / $uses
    $script:report += "{0}, {1}, {2:0.00}x" -f $n, $how, $r
    if ($r -gt 1.7001) { throw ("{0}: {1}, it is {2:0.00}x the {3} -- 1.7x is the most (D-025)." -f $n, $how, $r, $peer[$n]) }
    if ($worth / $uses -lt 0.9999) { throw ("{0}: {1}, it is worth {2:0.00} of lashing without a thought -- its own way must pay (D-018)." -f $n, $how, ($worth / $uses)) }
}
Played TrainingWhip (C TrainingWhip SnapShare) 1 'every foe at the tip'
Played LeatherLash (1 + (C LeatherLash RopedShare)) ((C LeatherLash LassoTime) + 1) 'roped and lashed'
$thorn = $lash.ThornLash
function T($name) { $m = [regex]::Match($thorn, "const (?:float|int) $name = ([0-9.]+)f?;"); if (-not $m.Success) { throw "ThornWhipProjectile has no $name." }; [double]$m.Groups[1].Value }
Played ThornLash (1 + (T Barbs) * (T BarbShare)) (T VolleyTime) 'every barb home, now or under its feet'
Played BloodfangWhip ((C BloodfangWhip BiteShare) + (C BloodfangWhip TearShare)) 1 'bitten and torn'
Played ReveniteLash (1 + (C ReveniteLash CordShare)) 1 'a creature on the cord'
Played NullsteelLash (C NullsteelLash BehindShare) 1 'from behind'
Played BeastcallerWhip (1 + (C BeastcallerWhip MostCreatures) * (C BeastcallerWhip DiveShare)) 1 'four creatures falling'
Played BeastcallerWhip (1 + (C BeastcallerWhip MostCreatures) * (C BeastcallerWhip ChargeShare)) 1 'four creatures charging'
Played FeralLash (2 * (C FeralLash EachShare) + (C FeralLash CrossShare)) 1 'both, and where they cross'
Played SavageLash ((C SavageLash SqueezesPerUse) * (C SavageLash LastSqueeze)) 1 'wound at its tightest'
Played WildmendLash (1 + (C WildmendLash PetalShare)) 1 'a flower a lash'
$n = C AlphasLash HowlEvery; Played AlphasLash ($n - 1 + (C AlphasLash BiteShare) + (C AlphasLash MostPack) * (C AlphasLash PackShare)) $n 'the pack of four'
$n = $use.CircuitLash / (C CircuitLash PulseEvery); Played CircuitLash (1 + $n * ((C CircuitLash PulseShare) + (C CircuitLash MostDrones) * (C CircuitLash DroneShare))) 1 'plugged, three drones'
$n = C FusionLash MostSouls; Played FusionLash ($n + (C FusionLash BallShare) + $n * (C FusionLash SoulShare)) ($n + (C FusionLash BallTime)) 'its ball whole'
$n = C LegionLash RowEvery; Played LegionLash ($n + ($n - 1 + (C LegionLash Row)) * (C LegionLash RiderShare)) $n 'every rider through it'
# drawn in one stroke round the foe, and lashing while they fly it (and the last of the fleet, the gap between them)
$flies = ((C OmegaLash RouteLength) + 44 * (C OmegaLash MostDrones)) / (C OmegaLash RoutePace)
if ($spell.OmegaRoute -notmatch 'const float Gap = 44f;') { throw "The gap between the drones on the route changed: this test counts on it." }
Played OmegaLash ($flies / $use.OmegaLash + [Math]::Ceiling($flies / (C OmegaLash VolleyEvery)) * (C OmegaLash VolleyShare)) (1 + $flies / $use.OmegaLash) 'its route round the foe'
Played BeastWhip (1 + (C BeastWhip MostLeaps) * (C BeastWhip LeapShare)) 1 'two creatures leaping'
Played FusionWhip (1 + $use.FusionWhip / (C FusionWhip DanceEvery) * (C FusionWhip DanceShare)) 1 'the dance without a rest'
Played TechWhip (1 + (C TechWhip MostScrap) * (C TechWhip HurlShare)) 1 'three pieces every lash'

# --- 6. The drawing (D-078) ---------------------------------------------------------------------------------------
Add-Type -AssemblyName System.Drawing
$table = Src "Content\Systems\WeaponAnimationSystem.cs"
$shape = @{}
foreach ($n in $whips.Keys) {
    $frames = [int][regex]::Match($table, '\("' + $n + '", (\d+), \d+\)').Groups[1].Value
    if ($frames -ne 4) { throw "$n is drawn in four frames." }
    $bmp = New-Object System.Drawing.Bitmap (Join-Path $repoRoot (PathOf $n ".png"))
    try {
        if ($weapon[$n] -notmatch "Item\.width = $($bmp.Width);" -or $weapon[$n] -notmatch "Item\.height = $($bmp.Height / $frames);") { throw "$n must be as big as its frame ($($bmp.Width)x$($bmp.Height / $frames))." }
        $cw = $bmp.Width / 2; $ch = $bmp.Height / 2 / $frames; $pix = New-Object 'int[][]' $frames
        for ($f = 0; $f -lt $frames; $f++) {
            $one = New-Object 'int[]' ($cw * $ch)
            for ($y = 0; $y -lt $ch; $y++) { for ($x = 0; $x -lt $cw; $x++) { $one[$y * $cw + $x] = $bmp.GetPixel($x * 2, ($f * $ch + $y) * 2).ToArgb() } }
            $pix[$f] = $one
        }
    } finally { $bmp.Dispose() }
    for ($f = 0; $f -lt $frames; $f++) {
        $o = ($f + 1) % $frames; $d = 0; for ($i = 0; $i -lt $pix[0].Length; $i++) { if ($pix[$f][$i] -ne $pix[$o][$i]) { $d++ } }
        if ($d -lt 5) { throw "$n's frames $f and $o differ in $d pixels: nobody would see it move." }
    }

    # its outline, on a 24x24 grid: no two share one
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

Write-Host ("Whip moves source smoke test passed ($($whips.Count) whips, $($ownerOf.Count) moves, none shared; played well: " + ($report -join "; ") + ").")

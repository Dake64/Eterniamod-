$ErrorActionPreference = "Stop"

# EVERY LEGIONNAIRE AND EVERY DRONE FIGHTS IN ITS OWN WAY (D-077 and D-078, 2026-12-25): WhipMovesSourceSmokeTest's rules, for
# what the Advanced Summoner's 7 standards, the Tech Summoner's 7 kits and the Tamer's Whistle call.
#
#   Wisp Lantern      a swarm; right, one great flame of them all
#   Spirit Banner     a phalanx whose shields stop shots
#   Construct Core    a block that falls and shakes the ground
#   Fusion Matrix     a golem that holds the foe
#   Sentinel Beacon   a ring joined by threads
#   Phantom Reliquary cavalry from both sides; right, a charge called
#   Singularity Core  comes out of the foe's shadow
#   Scout             a lamp the others' shots bend to
#   Repeater          strafing runs
#   Tesla             a fence of lightning, steered with the kit in hand
#   Plasma            bombers in file
#   Rail              a sniper with a sight
#   Missile           salvos
#   Omega             a wedge; right, a warship
#   Tamer's Whistle   short calls the pack, long brings it to heel
#
# Their damage and pace are weighed by SummonDpsSourceSmokeTest and TechDpsSourceSmokeTest; here, what the gestures add.

$repoRoot = Split-Path -Parent $PSScriptRoot
function Src($rel) { $p = Join-Path $repoRoot $rel; if (-not (Test-Path $p)) { throw "Missing $rel" }; return Get-Content -Raw $p }
$items = "Content\Items\Weapons\Summoner"; $bodies = "Content\Projectiles\Summoner"; $spells = "$bodies\SummonMoves"

# --- 1. A gesture each ----------------------------------------------------------------------------------------
# who it calls, and the words of its code that make its way of fighting its own
$ways = [ordered]@{
    WispLantern = @('WispMinion', '\.Ball\b'); SpiritBanner = @('SpiritSoldierMinion', 'PhalanxAt'); ConstructCore = @('ArcaneConstructMinion', 'QuakeReach')
    FusionMatrix = @('FusionGolemMinion', 'HoldKeeps'); SentinelBeacon = @('ArcSentinelMinion', 'ArcSentinelMinion Next\b'); PhantomReliquary = @('PhantomLancerMinion', '\bCharging\b|CallShare')
    SingularityCore = @('SingularityWraithMinion', '\bpool\b'); ScoutDroneKit = @('ScoutDrone', 'Fleet\.Light\('); RepeaterDroneKit = @('RepeaterDrone', 'RepeaterDroneKit\.Magazine')
    TeslaDroneKit = @('TeslaDrone', 'SteerReach'); PlasmaDroneKit = @('PlasmaDrone', 'PlasmaDroneKit\.Bombs'); RailDroneKit = @('RailDrone', 'RailRound')
    MissileDroneKit = @('MissileDrone', 'MissileDroneKit\.Salvo'); OmegaDroneKit = @('OmegaDrone', 'Berth\(')
}
$item = @{}; $body = @{}; $spell = @{}
foreach ($n in $ways.Keys) { $item[$n] = Src "$items\$n.cs"; $body[$n] = Src "$bodies\$($ways[$n][0]).cs" }
foreach ($f in Get-ChildItem (Join-Path $repoRoot $spells) -Filter *.cs) { $spell[$f.BaseName] = Get-Content -Raw $f.FullName }
foreach ($f in Get-ChildItem (Join-Path $repoRoot $items) -Filter *.cs) {
    if ((Get-Content -Raw $f.FullName) -match 'class \w+ : (LegionStaff|DroneKit)\b' -and -not $ways.Contains($f.BaseName)) { throw "$($f.BaseName) calls something with no way of its own (D-077): add it here with its gesture." }
}
foreach ($n in $ways.Keys) {
    if ($item[$n] -notmatch "ProjectileType<$($ways[$n][0])>") { throw "$n calls its own $($ways[$n][0])." }
    foreach ($o in $ways.Keys) {
        $has = $body[$o] -match $ways[$n][1]
        if ($has -ne ($o -eq $n)) { throw "$($ways[$n][1]) is the $($ways[$n][0])'s way of fighting, and nobody else's ($o)." }
    }
}
$whistle = Src "$items\TamerWhistle.cs"; $tamed = Src "$bodies\TamedCreatureMinion.cs"; $legion = Src "Content\Players\LegionMinionPlayer.cs"; $fleet = Src "Content\Players\DroneMinionPlayer.cs"
$sender = @{ WispBall = $legion; OmegaWarship = $fleet; WarshipBeam = $spell.OmegaWarship; FencePulse = $body.TeslaDroneKit; PlasmaBomb = $body.PlasmaDroneKit; RailRound = $body.RailDroneKit; WhistleBreath = $whistle; WhistleHeel = $whistle }
foreach ($k in $spell.Keys) {
    if (-not $sender.ContainsKey($k)) { throw "$k belongs to nobody." }
    if ($sender[$k] -notmatch "ProjectileType<$k>") { throw "Nothing sends the $k any more." }
}

# --- 2. Bounds --------------------------------------------------------------------------------------------------
function C($n, $name) {
    $from = if ($n -eq 'TamerWhistle') { $whistle } else { $item[$n] }
    $m = [regex]::Match($from, "public const (?:float|int) $name = ([0-9.]+)f?;")
    if (-not $m.Success) { throw "$n has no constant $name (SummonMoves reads it)." }
    [double]$m.Groups[1].Value
}
foreach ($pin in @(@('RepeaterDroneKit', 'Magazine', 5), @('PlasmaDroneKit', 'Bombs', 2), @('MissileDroneKit', 'Salvo', 3), @('RailDroneKit', 'Through', 3), @('OmegaDroneKit', 'ShipLeast', 3))) {
    if ((C $pin[0] $pin[1]) -ne $pin[2]) { throw "$($pin[0]): $($pin[1]) is $($pin[2]): its words, its drawing or its worth count on it." }
}
# a machine that saves its shots saves few: no storing up for a boss
if ($body.RepeaterDroneKit -notmatch 'Store\(Magazine \* 2\)' -or $body.PlasmaDroneKit -notmatch 'Store\(Magazine \* 2\)' -or $body.MissileDroneKit -notmatch 'Store\(Magazine \* 2\)') { throw "A drone keeps at most two runs' worth of shots." }
if ($fleet -notmatch 'Ship != null' -or $fleet -notmatch 'GameUpdateCount < shipRest') { throw "One warship at a time, and a rest after it." }
if ($legion -notmatch 'Ball == null') { throw "One flame of wisps at a time." }
if ((C TamerWhistle HeelTicks) * 3 -gt (C TamerWhistle HeelRest)) { throw "At heel the pack is safe a quarter of the time at most: the long whistle needs its rest." }
if ($tamed -notmatch '(?s)\.Heeling\)\s*\{\s*return;\s*\}\s*int damage = IncomingBlow\(\);') { throw "At heel nothing hurts the pack (TamerWhistle)." }

# --- 3. Multiplayer ---------------------------------------------------------------------------------------------
$all = @{}; foreach ($n in $ways.Keys) { $all[$ways[$n][0]] = $body[$n] }; foreach ($k in $spell.Keys) { $all[$k] = $spell[$k] }
foreach ($k in $all.Keys) {
    $c = $all[$k]
    if ($c -match 'Main\.MouseWorld' -and $c -notmatch '\bMine\b') { throw "$k reads the cursor without asking whose it is (D-038)." }
    if ($c -match '(npc|foe|prey|target)\.velocity(\.X|\.Y)? (=|\*=|\+=)' -and $c -notmatch 'Main\.netMode != NetmodeID\.MultiplayerClient') { throw "$k moves a foe without asking who may (D-037)." }
    if ($c -match 'override void DrawBehind' -and $c -notmatch 'Projectile\.hide = true;') { throw "$k overrides DrawBehind and is not hidden: it would never be called." }
    if ($c -match '\.Hurt\(') { throw "$k hurts a player (D-042)." }
}
foreach ($p in @($legion, $fleet)) { if ($p -notmatch '(?s)void PostItemCheck\(\)\s*\{\s*if \(Player\.whoAmI != Main\.myPlayer\)') { throw "A right click is its own player's (D-038)." } }
foreach ($drone in @('FencePulse', 'PlasmaBomb', 'RailRound')) {
    if ($spell[$drone] -notmatch "class $drone : DroneLaser\b") { throw "$drone is a drone's shot: it knocks scrap off as DroneLaser does." }
    if ((Src "Content\Players\TechSummonerPlayer.cs") -notmatch "ProjectileType<$drone>") { throw "TechSummonerPlayer counts ${drone}: the machine it comes from fills the suit." }
}

# --- 4. Said, with its numbers (D-040) --------------------------------------------------------------------------
foreach ($f in @('LegionStaff', 'DroneKit', 'TamerWhistle')) { if ((Src "$items\$f.cs") -notmatch 'SummonGestures\.LeftOf\(Name\), SummonGestures\.RightOf\(Name\)') { throw "$f shows how what it calls fights." } }
$signs = Src "Content\Progression\SummonGestures.cs"; $cut = $signs.IndexOf('string RightOf('); $left = $signs.Substring(0, $cut); $right = $signs.Substring($cut)
$hjson = Src "en-US.hjson"
foreach ($n in @($ways.Keys) + 'TamerWhistle') {
    if ($left -notmatch "nameof\($n\) => ") { throw "SummonGestures does not say how what $n calls fights." }
    $said = [regex]::Match($hjson, "(?s)\t\t\t${n}: \{.*?\n\t\t\t\}").Value
    if ($said -notmatch 'Tooltip: *("[^"]+"|[^"\s]|\r?\n)') { throw "$n has no words of its own." }
    if ($said -match '(?i)strike in lunges|chattering|hold formation|waits farther') { throw "$n's own words tell of how it fought before D-077." }
}
foreach ($n in @('WispLantern', 'PhantomReliquary', 'OmegaDroneKit')) { if ($right -notmatch "nameof\($n\) => ") { throw "SummonGestures does not say what $n's right button does." } }

# --- 5. What the right button is worth, on one foe ----------------------------------------------------------------
# Beside leaving them to it (1), over the vanilla summon of the stage. The most either DPS test lets one of them do is 1x its
# vanilla peer: so 1.7x is D-025's, and less than 1 nobody would do it (D-018).
$report = @()
function Played($n, $worth, $how) {
    $script:report += "{0}, {1}, {2:0.00}x" -f $n, $how, $worth
    if ($worth -gt 1.7001) { throw ("{0}: {1}, it is {2:0.00}x -- 1.7x is the most (D-025)." -f $n, $how, $worth) }
    if ($worth -lt 1.05) { throw ("{0}: {1}, it is worth {2:0.00} of leaving them to it -- it must pay (D-018)." -f $n, $how, $worth) }
}
function Ticks($n) { [double][regex]::Match($body[$n], 'const int AttackTicks = (\d+);').Groups[1].Value }
# held to the full and thrown a dozen ticks away: the bites they did not give meanwhile
Played WispLantern ((C WispLantern BallShare) / (((C WispLantern BallTicks) + 12) / (Ticks WispLantern))) 'the great flame, one after another'
$rides = (C PhantomReliquary CallRest) / (Ticks PhantomReliquary)
Played PhantomReliquary (($rides + (C PhantomReliquary CallShare)) / $rides) 'a charge called every time it can be'
Played OmegaDroneKit (C OmegaDroneKit ShipShare) 'while the warship lasts'
if ($spell.OmegaWarship -notmatch 'OmegaDroneKit\.BeamEvery / \(float\)ModContent\.GetInstance<OmegaDrone>\(\)\.ShotCooldown \* OmegaDroneKit\.ShipShare;') { throw "The warship's beam is worth ShipShare of what its drones would have fired in the same time." }

# --- 6. The drawing (D-078) ---------------------------------------------------------------------------------------
Add-Type -AssemblyName System.Drawing
$table = Src "Content\Systems\WeaponAnimationSystem.cs"
function Frames($rel, $frames) {
    $bmp = New-Object System.Drawing.Bitmap (Join-Path $repoRoot $rel)
    try {
        $cw = [int]($bmp.Width / 2); $ch = [int]($bmp.Height / 2 / $frames); $pix = New-Object 'int[][]' $frames
        for ($f = 0; $f -lt $frames; $f++) {
            $one = New-Object 'int[]' ($cw * $ch)
            for ($y = 0; $y -lt $ch; $y++) { for ($x = 0; $x -lt $cw; $x++) { $one[$y * $cw + $x] = $bmp.GetPixel($x * 2, ($f * $ch + $y) * 2).ToArgb() } }
            $pix[$f] = $one
        }
    } finally { $bmp.Dispose() }
    return @{ W = $cw; H = $ch; Pix = $pix }
}
function Moves($name, $s) {
    $n = $s.Pix.Length
    for ($f = 0; $f -lt $n; $f++) {
        $a = $s.Pix[$f]; $b = $s.Pix[($f + 1) % $n]; $d = 0; for ($i = 0; $i -lt $a.Length; $i++) { if ($a[$i] -ne $b[$i]) { $d++ } }
        if ($d -lt 5) { throw "$name's frames $f and $(($f + 1) % $n) differ in $d pixels: nobody would see it move." }
    }
}
$kinds = @{ item = @{}; body = @{} }
function Alone($kind, $name, $s) {
    $side = [Math]::Max($s.W, $s.H); $mask = New-Object 'bool[]' 576; $first = $s.Pix[0]
    for ($y = 0; $y -lt 24; $y++) { for ($x = 0; $x -lt 24; $x++) {
        $px = [int][Math]::Floor($x * $side / 24); $py = [int][Math]::Floor($y * $side / 24)
        $mask[$y * 24 + $x] = $px -lt $s.W -and $py -lt $s.H -and $first[$py * $s.W + $px] -ne 0
    } }
    foreach ($o in $kinds[$kind].Keys) {
        $both = 0; $any = 0; $m = $kinds[$kind][$o]
        for ($i = 0; $i -lt 576; $i++) { if ($mask[$i] -or $m[$i]) { $any++; if ($mask[$i] -and $m[$i]) { $both++ } } }
        if ($both / $any -gt 0.8) { throw ("{0} and {1} share an outline ({2:0.00} alike)." -f $name, $o, ($both / $any)) }
    }
    $kinds[$kind][$name] = $mask
}
$item['TamerWhistle'] = $whistle
foreach ($n in @($ways.Keys) + 'TamerWhistle') {
    if ([int][regex]::Match($table, '\("' + $n + '", (\d+), \d+\)').Groups[1].Value -ne 4) { throw "$n is drawn in four frames." }
    $s = Frames "$items\$n.png" 4
    if ($item[$n] -notmatch "Item\.width = $($s.W * 2);" -or $item[$n] -notmatch "Item\.height = $($s.H * 2);") { throw "$n must be as big as its frame ($($s.W * 2)x$($s.H * 2))." }
    Moves $n $s; Alone item $n $s
}
foreach ($n in $ways.Keys) { $k = $ways[$n][0]; $s = Frames "$bodies\$k.png" 4; Moves $k $s; Alone body $k $s }
Moves OmegaWarship (Frames "$spells\OmegaWarship.png" 2)

Write-Host ("Summon moves source smoke test passed ($($ways.Count) ways to fight and a whistle, none shared; " + ($report -join "; ") + ").")

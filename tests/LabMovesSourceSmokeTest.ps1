$ErrorActionPreference = "Stop"

# EVERY PROTOTYPE OF THE LAB FIGHTS IN ITS OWN WAY (D-077 and D-078, 2026-12-24): GunMovesSourceSmokeTest's rules,
# for the nine tech prototypes any Ranger builds before the Wall.
#
#   Coil Pistol                  coins in the air, and a rail from one to the next
#   Spark Carbine                running charges it; the whole charge is thunder
#   Electromagnetic Rifle        two poles, and two foes dragged together
#   Tesla Repeater               nodes that throw a bead round a corner
#   Pulse Launcher               charges that stay, and a button
#   Experimental Plasma Shotgun  a pump
#   Experimental Photon Rifle    light that bounces, and its way lit
#   Railgun Prototype            a bipod, and two lines that close
#   Unstable Plasma Cannon       held too long, it melts in your hands
#
# What each is worth is LabDpsSourceSmokeTest's job. Here: that no gesture is shared, that what is left in the world is
# bounded, who decides in multiplayer, that what each does is said with its numbers, and that no two look alike.

$repoRoot = Split-Path -Parent $PSScriptRoot
function Src($rel) { $p = Join-Path $repoRoot $rel; if (-not (Test-Path $p)) { throw "Missing $rel" }; return Get-Content -Raw $p }
$items = "Content\Items\Weapons\Ranger"; $spells = "Content\Projectiles\Ranger\LabMoves"

# --- 1. A gesture each ----------------------------------------------------------------------------------------
$lab = [ordered]@{
    CoilPistol = 'FlippedCoin'; SparkCarbine = 'StaticBolt'; ElectromagneticRifle = 'PoleMark'; TeslaRepeater = 'TeslaNode'; PulseLauncher = 'PulseMine'
    ExperimentalPlasmaShotgun = ''; ExperimentalPhotonRifle = 'PhotonThread'; RailgunPrototype = 'Bipod'; UnstablePlasmaCannon = 'MeltCore'
}
$spell = @{}; foreach ($f in Get-ChildItem (Join-Path $repoRoot $spells) -Filter *.cs) { $spell[$f.BaseName] = Get-Content -Raw $f.FullName }
$weapon = @{}; foreach ($n in $lab.Keys) { $weapon[$n] = Src "$items\$n.cs" }
foreach ($f in Get-ChildItem (Join-Path $repoRoot $items) -Filter *.cs) {
    if ((Get-Content -Raw $f.FullName) -match 'class \w+ : PrototypeGun\b' -and -not $lab.Contains($f.BaseName)) { throw "$($f.BaseName) is a prototype with no way of its own (D-077): add it here with its gesture." }
}
$ownerOf = @{}
foreach ($n in $lab.Keys) {
    if ($weapon[$n] -notmatch "class $n : PrototypeGun\b") { throw "$n is a PrototypeGun." }
    $todo = [System.Collections.Generic.Queue[string]]::new(); $seen = @{}
    # (its round may be what leaves the thing behind: the round's own code is read with the gun's)
    $round = [regex]::Match($weapon[$n], 'Round => ModContent\.ProjectileType<(\w+)>').Groups[1].Value
    $code = $weapon[$n] + (Src "Content\Projectiles\Ranger\Guns\$round.cs")
    foreach ($m in [regex]::Matches($code, '(?:Cast|Send|ProjectileType)<(?:[\w.]+\.)?(\w+)>')) { if ($spell.ContainsKey($m.Groups[1].Value)) { $todo.Enqueue($m.Groups[1].Value) } }
    while ($todo.Count -gt 0) {
        $k = $todo.Dequeue(); if ($seen[$k]) { continue }; $seen[$k] = $true
        if ($ownerOf.ContainsKey($k) -and $ownerOf[$k] -ne $n) { throw "$n and $($ownerOf[$k]) share ${k}: every prototype has its own." }
        $ownerOf[$k] = $n
        foreach ($m in [regex]::Matches($spell[$k], '(?:Spawn|Cast|Send|ProjectileType)<(\w+)>')) { if ($m.Groups[1].Value -ne $k -and $spell.ContainsKey($m.Groups[1].Value)) { $todo.Enqueue($m.Groups[1].Value) } }
    }
    if ($lab[$n] -and -not $seen[$lab[$n]]) { throw "$n no longer has its $($lab[$n]) (D-077)." }
}
foreach ($k in $spell.Keys) {
    if ($k -eq 'LabRay') { continue }
    if (-not $ownerOf.ContainsKey($k)) { throw "$k belongs to no prototype." }
    if ($spell[$k] -notmatch "class $k : (GunSpell|LabRay|HeldSpell)\b") { throw "$k must be a GunSpell, a LabRay or a HeldSpell." }
}
# (the pump is in the shooter's own hands)
if ($weapon.ExperimentalPlasmaShotgun -notmatch 'SecondUse\(Player player\) => pumped < Pumps;' -or $weapon.ExperimentalPlasmaShotgun -notmatch 'PumpPellets \* ') { throw "The Plasma Shotgun is pumped, and each pump is more blobs." }

# --- 2. What is left in the world is bounded ------------------------------------------------------------------
foreach ($pin in @(@('CoilPistol', 'Coins', 3), @('SparkCarbine', 'ThunderFoes', 4), @('ElectromagneticRifle', 'PoleMost', 4), @('TeslaRepeater', 'Nodes', 3), @('PulseLauncher', 'Mines', 10),
                   @('ExperimentalPlasmaShotgun', 'Pumps', 3), @('ExperimentalPhotonRifle', 'Bounces', 3), @('ExperimentalPhotonRifle', 'Threads', 8))) {
    $v = [int][regex]::Match($weapon[$pin[0]], "const int $($pin[1]) = (\d+);").Groups[1].Value
    if ($v -ne $pin[2]) { throw "$($pin[0]): $($pin[1]) is $($pin[2]) ($v found): its words, its drawing or its worth count on it." }
}
if ($weapon.CoilPistol -notmatch 'Count<FlippedCoin>\(player\) < Coins;') { throw "Three coins in the air at most." }
if ($weapon.RailgunPrototype -notmatch 'Find<Bipod>\(player\) == null;') { throw "It is planted once." }
foreach ($k in $spell.Keys) { if ($spell[$k] -notmatch 'int Lasts =>' -and $spell[$k] -notmatch ": LabRay\b") { throw "$k must end by itself (Lasts)." } }

# --- 3. Multiplayer: who decides ------------------------------------------------------------------------------
foreach ($k in $spell.Keys) {
    $c = $spell[$k]
    if ($c -match 'Main\.MouseWorld' -and $c -notmatch '\bMine\b') { throw "$k reads the cursor without asking whose it is (D-038)." }
    if ($c -match '(npc|foe|prey)\.velocity(\.X|\.Y)? (=|\*=|\+=)' -and $c -notmatch 'Light\((npc|foe|prey|target)\)') { throw "$k moves a foe without asking who may (Light, D-037)." }
    if ($c -match 'override void DrawBehind' -and $c -notmatch 'Projectile\.hide = true;') { throw "$k overrides DrawBehind and is not hidden: it would never be called." }
    if ($c -match 'numHits') { throw "${k}: numHits is not counted the same on every client; StruckFoes is." }
    if ($c -match '\.Hurt\(') { throw "$k hurts a player: only the cannon itself may, once (D-042)." }
}
# the melt is one blow the cannon's own player takes, once a melt (never every so many ticks, D-042), and only its own copy says so
if (@([regex]::Matches(($weapon.Values -join ''), '\.Hurt\(')).Count -ne 1 -or $weapon.UnstablePlasmaCannon -notmatch 'player\.Hurt\(PlayerDeathReason\.ByCustomReason') { throw "One blow, and only the Unstable Plasma Cannon's melt." }
if ($spell.MeltCore -notmatch 'if \(Mine && Over\)') { throw "The melt is its own player's to say (D-038)." }

# --- 4. No heat, no element: they are bullet guns ----------------------------------------------------------------
$base = Src "$items\PrototypeGun.cs"
if ($base -notmatch 'LabSignatures\.LeftOf\(Name\), LabSignatures\.RightOf\(Name\)') { throw "The prototypes show their lines." }

# --- 5. Said, with its numbers (D-040) --------------------------------------------------------------------------
$signs = Src "Content\Progression\LabSignatures.cs"; $cut = $signs.IndexOf('string RightOf('); $left = $signs.Substring(0, $cut); $right = $signs.Substring($cut)
$hjson = Src "en-US.hjson"
foreach ($n in $lab.Keys) {
    if ($left -notmatch "nameof\($n\) => " -and $right -notmatch "nameof\($n\) => ") { throw "LabSignatures does not say what $n does." }
    if ($weapon[$n] -match 'bool SecondUse\(Player' -and $right -notmatch "nameof\($n\) => ") { throw "LabSignatures does not say what $n's right button does." }
    if ($hjson -notmatch "(?s)\t\t\t${n}: \{.{0,200}?(Early|Mid|Late) prototype: ") { throw "$n's own words say which prototype it is." }
}

# --- 6. The drawing (D-078) ---------------------------------------------------------------------------------------
Add-Type -AssemblyName System.Drawing
$table = Src "Content\Systems\WeaponAnimationSystem.cs"
$shape = @{}
foreach ($n in $lab.Keys) {
    $frames = [int][regex]::Match($table, '\("' + $n + '", (\d+), \d+\)').Groups[1].Value
    if ($frames -ne 4) { throw "$n is drawn in four frames." }
    $bmp = New-Object System.Drawing.Bitmap (Join-Path $repoRoot "$items\$n.png")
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

Write-Host "Lab moves source smoke test passed ($($lab.Count) prototypes, $($ownerOf.Count) spells, none shared)."

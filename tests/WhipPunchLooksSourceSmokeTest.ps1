$ErrorActionPreference = "Stop"

# EVERY WHIP AND EVERY FIST LOOKS ITS OWN (D-065, 2026-12-13). The owner: "quiero q cada
# proyectil se sienta unico como en calamity ... y que las armas no ocupen el mismo proyectil".
#
# Whips. Five whips swung another's lash: the Revenite and Nullsteel Lashes the Training Whip's,
# the Beastcaller Whip the Beast Whip's, the Fusion Lash the Fusion Whip's, the Circuit Lash the
# Tech Whip's. Each has its own now -- its own sheet from tools/gen_whips.ps1 -- and keeps the
# tag and the subclass of the lash it swung EXACTLY: the look changed, the strength did not. (Its
# length too, until D-088, 2026-12-26: the owner asked for more reach on some;
# WhipReachSourceSmokeTest weighs it.) And every whip's tip leaves its own trail and CRACKS its own way where it
# reaches farthest (BaseEterniaWhipProjectile.TipTrail / Crack), visual only.
#
# Fists. The thirteen fists threw their own hand already, but every one LANDED the same spray of
# torch dust. PunchLook gives each its swoosh colour and its own impact, visual only.
#
# This test checks:
#   1. each new whip exists, derives from the base, carries the shared whip's tag and subclass, has its
#      sheet (drawn by gen_whips, the vanilla whip layout) and its name, and its item swings it;
#   2. no whip projectile is swung by two items;
#   3. the base draws the tip only off a server, and every whip cracks its own way (19 different
#      cracks), without touching a number;
#   4. PunchLook knows every fist in its swoosh and its impact, thirteen different colours and
#      impacts, touches no number, and the punch uses it in place of the torch dust.

Add-Type -AssemblyName System.Drawing

$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-File($relative) {
    $path = Join-Path $repoRoot $relative
    if (-not (Test-Path $path)) { throw "Missing $relative" }
    return (Get-Content -Raw $path) -replace "`r`n", "`n"
}

function Body($text, $signature) {
    $m = [regex]::Match($text, [regex]::Escape($signature) + '\s*\{(.*?)\n        \}', 'Singleline')
    if (-not $m.Success) { return $null }
    return $m.Groups[1].Value
}

$summoner = "Content\Projectiles\Summoner"
$hjson = Read-File "en-US.hjson"
$genWhips = Read-File "tools\gen_whips.ps1"

# --- 1. The five new whips ---------------------------------------------------------------

$newWhips = @(
    @{ Proj = "ReveniteLashProjectile";    Item = "Content\Items\Weapons\Summoner\ReveniteLash.cs";    Was = "TrainingWhipProjectile" },
    @{ Proj = "NullsteelLashProjectile";   Item = "Content\Items\Weapons\Summoner\NullsteelLash.cs";   Was = "TrainingWhipProjectile" },
    @{ Proj = "BeastcallerWhipProjectile"; Item = "Content\Items\Weapons\Summoner\BeastcallerWhip.cs"; Was = "BeastWhipProjectile" },
    @{ Proj = "FusionLashProjectile";      Item = "Content\Items\Weapons\Summoner\FusionLash.cs";      Was = "FusionWhipProjectile" },
    @{ Proj = "CircuitLashProjectile";     Item = "Content\Items\Weapons\Summoner\CircuitLash.cs";     Was = "TechWhipProjectile" }
)

function Numbers($source) {
    return @{
        Segments = [regex]::Match($source, 'override int SegmentCount => (\d+);').Groups[1].Value
        Range    = [regex]::Match($source, 'override float RangeMultiplier => ([\d.]+f);').Groups[1].Value
        Tag      = [regex]::Match($source, 'override int TagDamage => (\d+);').Groups[1].Value
        Subclass = [regex]::Match($source, 'override string RequiredSubclass => "([^"]+)";').Groups[1].Value
    }
}

$training = [System.Drawing.Image]::FromFile((Join-Path $repoRoot "$summoner\TrainingWhipProjectile.png"))
$sheetW = $training.Width; $sheetH = $training.Height
$training.Dispose()

foreach ($w in $newWhips) {
    $src = Read-File "$summoner\$($w.Proj).cs"
    if ($src -notmatch "class $($w.Proj) : BaseEterniaWhipProjectile") {
        throw "$($w.Proj) should be a BaseEterniaWhipProjectile."
    }

    $mine = Numbers $src
    $was = Numbers (Read-File "$summoner\$($w.Was).cs")
    foreach ($k in "Tag", "Subclass") {
        if ($mine[$k] -ne $was[$k]) {
            throw "$($w.Proj) changed the $k of the whip it shared ($($w.Was): '$($was[$k])', now '$($mine[$k])'); D-065 changes the look only."
        }
    }
    if (-not $mine.Segments -or -not $mine.Range -or -not $mine.Tag) {
        throw "$($w.Proj) should spell out its segments, reach and tag."
    }

    $png = Join-Path $repoRoot "$summoner\$($w.Proj).png"
    if (-not (Test-Path $png)) { throw "Missing $summoner\$($w.Proj).png" }
    $img = [System.Drawing.Image]::FromFile($png)
    $size = "$($img.Width)x$($img.Height)"
    $img.Dispose()
    if ($size -ne "${sheetW}x${sheetH}") {
        throw "$($w.Proj).png is $size; a whip sheet is ${sheetW}x${sheetH} (five frames, the vanilla layout)."
    }
    if ($genWhips -notmatch "n='$($w.Proj)'") {
        throw "tools/gen_whips.ps1 should draw $($w.Proj) (art comes from tools/, never by hand)."
    }

    if ($hjson -notmatch "(?m)^\s*$($w.Proj)\.DisplayName:\s*\S" -and $hjson -notmatch "(?ms)^\s*$($w.Proj):\s*\{\s*DisplayName:\s*\S") {
        throw "en-US.hjson has no DisplayName for $($w.Proj)."
    }

    $item = Read-File $w.Item
    if ($item -notmatch "ProjectileType<$($w.Proj)>\(\)") {
        throw "$($w.Item) should swing its own whip, $($w.Proj)."
    }
    if ($item -match "ProjectileType<$($w.Was)>\(\)") {
        throw "$($w.Item) still swings $($w.Was), the whip it used to share."
    }
}

# --- 2. No whip swung by two items -------------------------------------------------------

$whipClasses = Get-ChildItem (Join-Path $repoRoot $summoner) -Filter *.cs |
    Where-Object { (Get-Content -Raw $_.FullName) -match "class \w+ : BaseEterniaWhipProjectile" } |
    ForEach-Object { $_.BaseName }
if ($whipClasses.Count -lt 19) {
    throw "Expected at least 19 whip projectiles, found $($whipClasses.Count)."
}

$swungBy = @{}
Get-ChildItem (Join-Path $repoRoot "Content\Items") -Recurse -Filter *.cs | ForEach-Object {
    $raw = Get-Content -Raw $_.FullName
    foreach ($m in [regex]::Matches($raw, 'ProjectileType<(\w+)>\(\)')) {
        $p = $m.Groups[1].Value
        if ($whipClasses -notcontains $p) { continue }
        if (-not $swungBy[$p]) { $swungBy[$p] = @() }
        if ($swungBy[$p] -notcontains $_.BaseName) { $swungBy[$p] += $_.BaseName }
    }
}
foreach ($p in $swungBy.Keys) {
    if ($swungBy[$p].Count -gt 1) {
        throw "$p is swung by $($swungBy[$p] -join ' and '); every whip swings its own (D-065)."
    }
}

# --- 3. Every whip cracks its own way ----------------------------------------------------

$base = Read-File "$summoner\BaseEterniaWhipProjectile.cs"
if ($base -notmatch 'protected virtual void TipTrail\(Vector2 tip, Vector2 motion\)' -or
    $base -notmatch 'protected virtual void Crack\(Vector2 tip\)') {
    throw "BaseEterniaWhipProjectile should offer TipTrail and Crack for each whip to override."
}
if ($base -notmatch 'if \(!Main\.dedServ\)\s*\{\s*TipFx\(\);') {
    throw "The whip's tip effects should run only off a server (if (!Main.dedServ) TipFx())."
}
# (until 2026-12-25 it came halfway, with vanilla's sound: the lash is still curled over the hand there, and it burst
# at the player's ear; it lies straight at two thirds of the swing)
if ($base -notmatch 'GetWhipSettings' -or $base -notmatch 'const float CracksAt = 0\.64f;' -or $base -notmatch '!snapped && Swing >= CracksAt') {
    throw "The crack should land where the lash reaches farthest, just before two thirds of the swing (CracksAt)."
}

$cracks = @{}
foreach ($c in $whipClasses) {
    if ($c -eq "BaseEterniaWhipProjectile") { continue }
    $src = Read-File "$summoner\$c.cs"
    $crack = Body $src "protected override void Crack(Vector2 tip)"
    if ($null -eq $crack) { throw "$c should crack its own way (override Crack)." }
    $trail = Body $src "protected override void TipTrail(Vector2 tip, Vector2 motion)"
    foreach ($part in @($crack, $trail)) {
        if ($part -and $part -match 'damage|knockBack|\.life\b|AddBuff|StrikeNPC|NewProjectile') {
            throw "$c's crack or tip trail touches the game; they are only looks."
        }
    }
    $key = ($crack -replace '\s+', ' ').Trim()
    if ($cracks.ContainsKey($key)) {
        throw "$c cracks exactly like $($cracks[$key]); every whip cracks its own way."
    }
    $cracks[$key] = $c
}

# --- 4. Every fist lands its own way -----------------------------------------------------

$look = Read-File "Content\Projectiles\PunchLook.cs"
$fists = Get-ChildItem (Join-Path $repoRoot "Content\Items") -Recurse -Filter *.cs | ForEach-Object {
    $m = [regex]::Match((Get-Content -Raw $_.FullName), 'class (\w+)\s*:[^{]*\bIFistWeapon\b')
    if ($m.Success) { $m.Groups[1].Value }
}
if ($fists.Count -lt 13) { throw "Expected the 13 fists, found $($fists.Count)." }

$swoosh = [regex]::Match($look, 'public static Color Swoosh\(IFistWeapon fist\) => fist switch\s*\{(.*?)\};', 'Singleline').Groups[1].Value
$impact = Body $look "public static void Impact(IFistWeapon fist, Vector2 at, Vector2 direction)"
if (-not $swoosh -or -not $impact) { throw "PunchLook should have Swoosh (a switch) and Impact." }

$colours = @{}
$impacts = @{}
foreach ($f in $fists) {
    $arm = [regex]::Match($swoosh, "(?m)^\s*$f => (new Color\([^)]*\))")
    if (-not $arm.Success) { throw "PunchLook.Swoosh gives $f no colour of its own." }
    $col = $arm.Groups[1].Value
    if ($colours.ContainsKey($col)) { throw "$f swooshes the same colour as $($colours[$col])." }
    $colours[$col] = $f

    $case = [regex]::Match($impact, "case ${f}:(.*?)break;", 'Singleline')
    if (-not $case.Success) { throw "PunchLook.Impact gives $f no impact of its own." }
    $key = (($case.Groups[1].Value -replace '(?m)^\s*//.*$', '') -replace '\s+', ' ').Trim()
    if ($impacts.ContainsKey($key)) { throw "$f lands exactly like $($impacts[$key])." }
    $impacts[$key] = $f
}
if ($look -match 'damage|knockBack|\.life\b|AddBuff|StrikeNPC|NewProjectile') {
    throw "PunchLook touches the game; it is only looks."
}

$punch = Read-File "Content\Projectiles\FighterPunchProjectile.cs"
$onHit = [regex]::Match($punch, 'public override void OnHitNPC\((.*?)\n        \}', 'Singleline').Groups[1].Value
if ($onHit -notmatch 'PunchLook\.Impact\(lookFist') { throw "The punch should land with its fist's own impact (PunchLook.Impact)." }
if ($onHit -match 'DustID\.Torch') { throw "The punch still sprays the shared torch dust on a hit." }
if ($punch -notmatch 'lookFist = fist;') { throw "The punch should read its fist's look once, when it reads the fist." }
if ($punch -notmatch 'ShotFx\.Ribbon\(Projectile, swoosh' -or $punch -notmatch 'PunchLook\.Swoosh\(lookFist\)') {
    throw "The punch should trail its fist's swoosh (ShotFx.Ribbon in PunchLook.Swoosh's colour)."
}

Write-Host "Whip and punch looks source smoke test passed ($($newWhips.Count) new whips with their shared numbers, $($cracks.Count) cracks, $($fists.Count) fists with their own swoosh and impact)."

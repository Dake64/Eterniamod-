$ErrorActionPreference = "Stop"

# EVERY INFINITY WEAPON CASTS IN ITS OWN WAY (D-077 and D-078, 2026-12-24). The owner: "quiero que cada arma
# no se sienta otra arma de la subclase si no que se sienta una identidad por arma". Until then the nine
# threw one bolt of mana in nine dresses. Now:
#
#   Mana Spark            lights kept over your head, and all of them thrown as one star
#   Starlit Wand          a constellation drawn in the sky, star by star
#   Wellspring Tome       a cup that fills while you wait, poured as a wave
#   Infinity Tome         charms that stick, burned all at once
#   Arcane Siphon         threads that hook and drink
#   Recursion Scepter     crystals split in the air, when you say
#   Loopstaff             a ring to be caught where it lands
#   Boundless Orb         a hole held open, fed, and let fall
#   Codex of the Infinite nine gates behind you, and out of them all the others
#
# What each is worth is MagicDpsSourceSmokeTest's job, and what each says of itself
# InfinityArsenalSourceSmokeTest's. Here: that no gesture is shared, that what is left in the world is
# bounded, who decides in multiplayer, and that no two look alike.

$repoRoot = Split-Path -Parent $PSScriptRoot
function Src($rel) { $p = Join-Path $repoRoot $rel; if (-not (Test-Path $p)) { throw "Missing $rel" }; return Get-Content -Raw $p }
$items = "Content\Items\Weapons\Magic"; $spells = "Content\Projectiles\Infinity"

# --- 1. A gesture each ----------------------------------------------------------------------------------------
$arsenal = [ordered]@{
    ManaSpark = 'KindledStar'; StarlitWand = 'HungStar'; WellspringTome = 'WellWave'; InfinityTome = 'Talisman'; ArcaneSiphon = 'SiphonThreads'
    RecursionScepter = 'RecursionCrystal'; Loopstaff = 'LoopRing'; BoundlessOrb = 'OpenHollow'; CodexOfTheInfinite = 'InfiniteGates'
}
function Rel($n) { if ($n -eq 'InfinityTome') { return "Content\Items\Weapons\Promotion\$n" } else { return "$items\$n" } }
$spell = @{}; foreach ($f in Get-ChildItem (Join-Path $repoRoot $spells) -Filter *.cs) { $spell[$f.BaseName] = Get-Content -Raw $f.FullName }
$weapon = @{}; foreach ($n in $arsenal.Keys) { $weapon[$n] = Src "$(Rel $n).cs" }
$ownerOf = @{}
foreach ($n in $arsenal.Keys) {
    $todo = [System.Collections.Generic.Queue[string]]::new(); $seen = @{}
    foreach ($m in [regex]::Matches($weapon[$n], '\.Cast<(\w+)>')) { $todo.Enqueue($m.Groups[1].Value) }
    while ($todo.Count -gt 0) {
        $k = $todo.Dequeue(); if ($seen[$k]) { continue }; $seen[$k] = $true
        if (-not $spell.ContainsKey($k)) { throw "$n casts $k, which is no spell of $spells." }
        if ($ownerOf.ContainsKey($k) -and $ownerOf[$k] -ne $n) { throw "$n and $($ownerOf[$k]) share ${k}: every weapon casts its own." }
        $ownerOf[$k] = $n
        foreach ($m in [regex]::Matches($spell[$k], '(?:Spawn|ProjectileType)<(\w+)>')) { if ($m.Groups[1].Value -ne $k -and $spell.ContainsKey($m.Groups[1].Value)) { $todo.Enqueue($m.Groups[1].Value) } }
    }
    if (-not $seen[$arsenal[$n]]) { throw "$n no longer casts its $($arsenal[$n]) (D-077)." }
}
foreach ($k in $spell.Keys) {
    if ('InfinitySpell', 'PureMana' -contains $k) { continue }
    if (-not $ownerOf.ContainsKey($k)) { throw "The spell $k belongs to no weapon." }
    if ($spell[$k] -notmatch "class $k : (InfinitySpell|HeldSpell)\b") { throw "$k must be an InfinitySpell, or a spell that is held." }
    if ($spell[$k] -match 'class \w+ : HeldSpell' -and $spell[$k] -notmatch 'HasElement => false;') { throw "$k is pure mana: it leaves no element." }
}

# --- 2. What is left in the world is bounded ------------------------------------------------------------------
foreach ($pin in @(@('ManaSpark', 'MostLights', 4), @('StarlitWand', 'MostStars', 5), @('InfinityTome', 'MostPages', 6), @('ArcaneSiphon', 'MostThreads', 3), @('RecursionScepter', 'MostDepth', 3), @('Loopstaff', 'MostHeat', 3), @('CodexOfTheInfinite', 'MostGates', 9))) {
    $v = [int][regex]::Match($weapon[$pin[0]], "const int $($pin[1]) = (\d+);").Groups[1].Value
    if ($v -ne $pin[2]) { throw "$($pin[0]) keeps $($pin[2]) at most ($($pin[1]) says $v): its sprite and its words show that many." }
}
if ($spell.Talisman -notmatch 'all\.Count >= InfinityTome\.MostPages\)') { throw "One charm too many takes the place of the oldest." }
if ($spell.RecursionCrystal -notmatch 'p\.ai\[0\] < RecursionScepter\.MostDepth') { throw "A crystal split as far as it goes splits no more." }
$gates = $spell.InfiniteGates
if ([regex]::Matches([regex]::Match($gates, 'Places =\s*\{([\s\S]*?)\};').Groups[1].Value, 'new\(').Count -ne 9) { throw "The nine gates have nine places." }
if ($spell.GateArm -notmatch 'override int MostFoes => 2;' -or $spell.WellWave -notmatch 'override int MostFoes => 6;') { throw "What pierces strikes a few foes, or a worm takes it on every segment." }

# --- 3. Multiplayer: who decides ------------------------------------------------------------------------------
foreach ($k in $spell.Keys) {
    $c = $spell[$k]
    if ($c -match 'Main\.MouseWorld' -and $c -notmatch '\bMine\b') { throw "$k reads the cursor without asking whose spell it is (D-038)." }
    if ($c -match '(npc|foe)\.velocity (=|\*=)' -and $c -notmatch 'Light\((npc|foe)\)') { throw "$k moves a foe without asking who may (Light, D-037)." }
    if ($c -match 'override void DrawBehind' -and $c -notmatch 'Projectile\.hide = true;') { throw "$k overrides DrawBehind and is not hidden: it would never be called." }
    if ($c -match 'numHits') { throw "${k}: numHits is not counted the same on every client; StruckFoes is." }
    if ($c -match '\.Hurt\(') { throw "$k hurts a player (D-042)." }
}
if ($spell.SiphonThreads -notmatch 'override void SendExtraAI' -or $spell.SiphonThreads -notmatch 'override void ReceiveExtraAI') { throw "Whom the threads have hooked is the caster's word, and it travels." }
$base = Src "$items\InfinityWeapon.cs"
if ($base -notmatch 'player\.altFunctionUse == 2\)\s*\{\s*mult = 0f;' -or $base -notmatch 'sealed override bool AltFunctionUse\(Player player\) => SecondUse\(player\);') { throw "The right button spends what is already in the world: it costs no mana, and it needs something there to spend." }

# --- 4. The drawing (D-078) ---------------------------------------------------------------------------------------
Add-Type -AssemblyName System.Drawing
$table = Src "Content\Systems\WeaponAnimationSystem.cs"
$shape = @{}
foreach ($n in $arsenal.Keys) {
    $frames = [int][regex]::Match($table, '\("' + $n + '", (\d+), \d+\)').Groups[1].Value
    if ($frames -lt 2) { throw "$n is not in WeaponAnimationSystem's table." }
    $bmp = New-Object System.Drawing.Bitmap (Join-Path $repoRoot "$(Rel $n).png")
    try {
        if ($weapon[$n] -notmatch "Item\.width = $($bmp.Width);" -or $weapon[$n] -notmatch "Item\.height = $($bmp.Height / $frames);") { throw "$n must be as big as its frame ($($bmp.Width)x$($bmp.Height / $frames)): HeldStaff places the hand and the head by it." }
        $cw = $bmp.Width / 2; $ch = $bmp.Height / 2 / $frames; $pix = New-Object 'int[][]' $frames
        for ($f = 0; $f -lt $frames; $f++) {
            $one = New-Object 'int[]' ($cw * $ch)
            for ($y = 0; $y -lt $ch; $y++) { for ($x = 0; $x -lt $cw; $x++) { $one[$y * $cw + $x] = $bmp.GetPixel($x * 2, ($f * $ch + $y) * 2).ToArgb() } }
            $pix[$f] = $one
        }
    } finally { $bmp.Dispose() }

    # every one of them says how its gesture goes, by its frames: each told from the next at a glance
    if ($weapon[$n] -notmatch 'int HeldFrame\(Player') { throw "${n}'s frames are the state of its gesture (HeldFrame)." }
    for ($f = 1; $f -lt $frames; $f++) {
        $d = 0; for ($i = 0; $i -lt $pix[0].Length; $i++) { if ($pix[$f][$i] -ne $pix[$f - 1][$i]) { $d++ } }
        if ($d -lt 9) { throw "$n's frames $($f - 1) and $f differ in $d pixels: a state nobody would see." }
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

Write-Host "Infinity moves source smoke test passed ($($arsenal.Count) weapons, $($ownerOf.Count) spells, none shared)."

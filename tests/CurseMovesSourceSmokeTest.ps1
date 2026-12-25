$ErrorActionPreference = "Stop"

# EVERY CURSE WEAPON FIGHTS IN ITS OWN WAY (D-077 and D-078, 2026-12-24). The owner: "quiero que cada arma no se
# sienta otra arma de la subclase si no que se sienta una identidad por arma". Until then eleven of the twelve
# fired one bolt in eleven dresses. Now:
#
#   Initiate's Grimoire   nails that stay in the foe, and a hammer that sinks them
#   Cursed Apprentice Tome words that happen: STOP, FALL, BREAK
#   Void Rod              two mouths: in by one, out by the other
#   Forbidden Tome        a maw in the ground, held open and shut
#   Eclipse Staff         a black sun that grows over your head, and is let fall
#   Abyssal Codex         a skull that bites when you say
#   Cursed Staff          flames that stand where you point; the circle they draw shuts
#   Grimoire of Sin       the leaping bolt, and a wheel of seven sins
#   Tome of the Abyss     three arms that hold and squeeze
#   Doom Orb              a beast on a chain, hauled home with its prey
#   Book of Collapse      two pages that clap shut
#   Scepter of the End    an hourglass over the foe, and a blade at the last grain
#   Necronomicon          a domain in which nothing can miss
#
# What each is worth is MagicDpsSourceSmokeTest's job, and what each says of itself
# CurseSignaturesSourceSmokeTest's. Here: that no gesture is shared, that what is left in the world is
# bounded, who decides in multiplayer, and that no two look alike.

$repoRoot = Split-Path -Parent $PSScriptRoot
function Src($rel) { $p = Join-Path $repoRoot $rel; if (-not (Test-Path $p)) { throw "Missing $rel" }; return Get-Content -Raw $p }
$items = "Content\Items\Weapons\Magic"; $spells = "Content\Projectiles\Curses"

# --- 1. A gesture each ----------------------------------------------------------------------------------------
$arsenal = [ordered]@{
    InitiatesGrimoire = 'HexNail'; CursedApprenticeTome = 'SpokenWord'; VoidRod = 'VoidMouth'; ForbiddenTome = 'GluttonMaw'; EclipseStaff = 'EclipseSun'
    AbyssalCodex = 'AbyssSkull'; CursedStaff = 'StandingFlame'; GrimoireOfSin = 'SinWheel'; TomeOfTheAbyss = 'AbyssGrasp'; DoomOrb = 'ChainedBeast'
    BookOfCollapse = ''; ScepterOfTheEnd = 'EndGlass'; NecronomiconOfEternia = 'CurseDomain'
}
function Rel($n) { return "$items\$n" }
$helpers = 'CurseSpell', 'HeldCurse', 'CurseArt'
$spell = @{}; foreach ($f in Get-ChildItem (Join-Path $repoRoot $spells) -Filter *.cs) { $spell[$f.BaseName] = Get-Content -Raw $f.FullName }
$weapon = @{}; foreach ($n in $arsenal.Keys) { $weapon[$n] = Src "$(Rel $n).cs" }
$ownerOf = @{}
foreach ($n in $arsenal.Keys) {
    if ($n -eq 'BookOfCollapse') { continue }      # its pages are older than the folder (Projectiles.CollapsePages)
    $todo = [System.Collections.Generic.Queue[string]]::new(); $seen = @{}
    foreach ($m in [regex]::Matches($weapon[$n], '(?:Curse|\.Cast|ProjectileType)<(?:[\w.]+\.)?(\w+)>')) { if ($spell.ContainsKey($m.Groups[1].Value)) { $todo.Enqueue($m.Groups[1].Value) } }
    while ($todo.Count -gt 0) {
        $k = $todo.Dequeue(); if ($seen[$k]) { continue }; $seen[$k] = $true
        if ($ownerOf.ContainsKey($k) -and $ownerOf[$k] -ne $n) { throw "$n and $($ownerOf[$k]) share ${k}: every weapon casts its own." }
        $ownerOf[$k] = $n
        foreach ($m in [regex]::Matches($spell[$k], '(?:Spawn|Raise|ProjectileType)<(\w+)>')) { if ($m.Groups[1].Value -ne $k -and $spell.ContainsKey($m.Groups[1].Value)) { $todo.Enqueue($m.Groups[1].Value) } }
        if ($spell[$k] -match 'EndGlass\.Turn\(') { $todo.Enqueue('EndGlass') }
    }
    if (-not $seen[$arsenal[$n]]) { throw "$n no longer casts its $($arsenal[$n]) (D-077)." }
}
if ((Src "Content\Projectiles\CurseBolt.cs") -notmatch 'CollapsePages' -and (Src "$items\BookOfCollapse.cs") -notmatch 'CollapsePages') { throw "The Book of Collapse claps its pages shut (CollapsePages)." }
foreach ($k in $spell.Keys) {
    if ($helpers -contains $k) { continue }
    if (-not $ownerOf.ContainsKey($k)) { throw "The curse $k belongs to no weapon." }
    if ($spell[$k] -notmatch "class $k : (CurseSpell|HeldCurse)\b") { throw "$k must be a CurseSpell, or a curse that is held (HeldCurse)." }
}

# --- 2. What is left in the world is bounded ------------------------------------------------------------------
foreach ($pin in @(@('InitiatesGrimoire', 'MostNails', 5), @('CursedStaff', 'MostFlames', 8), @('CursedStaff', 'FewestToClose', 3), @('ScepterOfTheEnd', 'FullGlass', 10), @('NecronomiconOfEternia', 'DomainCorruption', 100), @('NecronomiconOfEternia', 'DomainEnergy', 40))) {
    $v = [int][regex]::Match($weapon[$pin[0]], "const int $($pin[1]) = (\d+);").Groups[1].Value
    if ($v -ne $pin[2]) { throw "$($pin[0]): $($pin[1]) is $($pin[2]) ($v found): its sprite, its words or its worth count on it." }
}
if ((Src "Content\Progression\CurseSignatures.cs") -notmatch 'const int HexMax = 5;') { throw "Five nails, five hexes." }
if ($spell.HexNail -notmatch 'CountIn\(Owner, target\) >= InitiatesGrimoire\.MostNails') { throw "A nail too many takes the place of the oldest." }
if ($weapon.CursedStaff -notmatch 'while \(flames\.Count > MostFlames\)' -or $weapon.CursedStaff -notmatch 'int apart = Apart\(\);\s*if \(apart < FewestToClose\)') { throw "Eight flames at most, and only those that stand apart make a circle: a heap is not one." }
if ($weapon.VoidRod -notmatch 'if \(open >= 2\)\s*\{\s*old\.Kill\(\);') { throw "Two mouths at most: the older one shuts." }
if ($weapon.NecronomiconOfEternia -notmatch 'rests = Main\.GameUpdateCount \+ DomainTicks \+ DomainRest;' -or $weapon.NecronomiconOfEternia -notmatch 'cursed\.TotalCorruption >= DomainCorruption') { throw "The domain asks for Corruption, Energy and a rest." }

# --- 3. Multiplayer: who decides ------------------------------------------------------------------------------
foreach ($k in $spell.Keys) {
    $c = $spell[$k]
    if ($c -match 'Main\.MouseWorld' -and $c -notmatch '\bMine\b') { throw "$k reads the cursor without asking whose spell it is (D-038)." }
    if ($c -match '(npc|foe|prey)\.velocity (=|\*=|\+=)' -and $c -notmatch 'Light\((npc|foe|prey|target)\)') { throw "$k moves a foe without asking who may (Light, D-037)." }
    if ($c -match 'override void DrawBehind' -and $c -notmatch 'Projectile\.hide = true;') { throw "$k overrides DrawBehind and is not hidden: it would never be called." }
    if ($c -match 'numHits') { throw "${k}: numHits is not counted the same on every client; StruckFoes is." }
    if ($c -match '\.Hurt\(') { throw "$k hurts a player (D-042)." }
    if ($c -match '\.Heal\(|HandBack\(' -and $c -notmatch '\bMine\b' -and $k -ne 'CurseSpell') { throw "$k gives life or Energy on a client that is not its caster's." }
}
$base = Src "$items\CurseWeapon.cs"
if ($base -notmatch 'player\.altFunctionUse != 2 && !cursed\.ConsumeEnergy' -or $base -notmatch 'sealed override bool AltFunctionUse\(Player player\) => SecondUse\(player\);' -or $base -notmatch 'return cursed\.EnergyUnlocked;') { throw "The right button spends what is already in the world: it costs no Energy, and it needs the Dark Ritual like the left." }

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

    # its frames say how its gesture goes (the Collapse's just run: it leaves nothing in the world), each told from
    # the next at a glance
    if ($n -ne 'BookOfCollapse' -and $weapon[$n] -notmatch 'int HeldFrame\(Player') { throw "${n}'s frames are the state of its gesture (HeldFrame)." }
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

Write-Host "Curse moves source smoke test passed ($($arsenal.Count) weapons, $($ownerOf.Count) spells, none shared)."

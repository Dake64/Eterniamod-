$ErrorActionPreference = "Stop"

# EVERY STAFF CASTS IN ITS OWN WAY (D-077 and D-078, 2026-12-24). The owner: "quiero que cada arma no se
# sienta otra arma de la subclase si no que se sienta una identidad por arma". Until then sixteen staves
# threw one missile in sixteen dresses. Now each has a gesture, a decision and an image no other has:
#
#   Apprentice Wand        draw a line in the air, and the spell runs along it
#   Ember Spark            hang ember dust, snap the fingers
#   Spark Rod              firecrackers that set each other off
#   Boreal Staff           a fan of ice lances behind you, loosed by letting go
#   Granite Core           stones that circle you, until you throw them
#   Gale Scepter           the blade goes one way, and you the other
#   Magma Tome             lava tipped out, that runs along the ground
#   Elemental Sage Scepter one element on another: the six reactions
#   Revenite Scepter       nails, and lightning from nail to nail
#   Elemental Apprentice   a ball to be batted back
#   Phoenix Staff          one bird on the cursor, its egg and its rebirths
#   Glacial Scepter        a wall of ice, broken onto them
#   Storm Orb              a cloud over the cursor, and the one great bolt
#   Hurricane Staff        a tornado that walks
#   Nullsteel Scepter      a ball of soul metal on a spring
#   Seismic Scepter        something burrows, and comes up
#   Grimoire of the Four   the order of four seals
#   Cataclysm Staff        the circle in the sky, and the comet through it
#   Heart of Gaia          a tree that grows with every cast
#
# What each is worth is MagicDpsSourceSmokeTest's job (held 0.85x to 1x its stage, played at most 1.7x), and
# what each says of itself ElementalArsenalSourceSmokeTest's. Here: that no gesture is shared, that what
# is left in the world is bounded, who decides in multiplayer, and that no two look alike.

$repoRoot = Split-Path -Parent $PSScriptRoot
function Src($rel) { $p = Join-Path $repoRoot $rel; if (-not (Test-Path $p)) { throw "Missing $rel" }; return Get-Content -Raw $p }
$items = "Content\Items\Weapons\Magic"; $spells = "Content\Projectiles\Mage"

# --- 1. A gesture each: the spells a staff casts, and what those let out -------------------------------------
$staves = [ordered]@{
    ApprenticeWand = 'InkStroke'; EmberSpark = 'EmberDust'; SparkRod = 'Firecracker'; BorealStaff = 'FrostLance'; GraniteCore = 'GraniteRock'
    GaleScepter = ''; MagmaTome = 'MagmaPour'; ElementalSageScepter = 'SageOrb'; ReveniteScepter = 'ReveniteNail'; ElementalApprenticeStaff = 'RallyOrb'
    PhoenixStaff = 'PhoenixBird'; GlacialScepter = 'GlacierWall'; StormOrb = 'StormCloud'; HurricaneStaff = 'Tornado'; NullsteelScepter = 'NullSphere'
    SeismicScepter = 'SeismicBulge'; GrimoireOfFiveElements = 'GrimoireGlyph'; CataclysmStaff = 'CataclysmCircle'; HeartOfGaia = 'WorldTree'
}
$bases = 'StaffSpell', 'HeldSpell', 'WaitingBlast', 'SpellArt'
$spell = @{}; foreach ($f in Get-ChildItem (Join-Path $repoRoot $spells) -Filter *.cs) { $spell[$f.BaseName] = Get-Content -Raw $f.FullName }
$staff = @{}; foreach ($n in $staves.Keys) { $staff[$n] = Src "$items\$n.cs" }
$ownerOf = @{}
foreach ($n in $staves.Keys) {
    $todo = [System.Collections.Generic.Queue[string]]::new()
    foreach ($m in [regex]::Matches($staff[$n], '\.Send<(\w+)>')) { $todo.Enqueue($m.Groups[1].Value) }
    $seen = @{}
    while ($todo.Count -gt 0) {
        $k = $todo.Dequeue(); if ($seen[$k]) { continue }; $seen[$k] = $true
        if (-not $spell.ContainsKey($k)) { throw "$n casts $k, which is no spell of $spells." }
        if ($ownerOf.ContainsKey($k) -and $ownerOf[$k] -ne $n) { throw "$n and $($ownerOf[$k]) share ${k}: every staff casts its own." }
        $ownerOf[$k] = $n
        foreach ($m in [regex]::Matches($spell[$k], '\bSpawn<(\w+)>')) { $todo.Enqueue($m.Groups[1].Value) }
    }
    if ($staves[$n] -and -not $seen[$staves[$n]]) { throw "$n no longer casts its $($staves[$n]) (D-077)." }
}
foreach ($k in $spell.Keys) {
    if ($bases -contains $k) { continue }
    if (-not $ownerOf.ContainsKey($k)) { throw "The spell $k belongs to no staff." }
    if ($spell[$k] -notmatch "class $k : (StaffSpell|HeldSpell|WaitingBlast)\b") { throw "$k must be a StaffSpell: a Magic hit that carries its element, its state and its awakening to every client." }
}
# (the Gale's blade is the arsenal's bolt: its gesture is the caster's own flight, weaker at every hop)
$gale = $staff.GaleScepter
if ($gale -notmatch 'ElementalArsenalBolt' -or $gale -notmatch 'hops \*= HopFade;' -or [double][regex]::Match($gale, 'const float HopFade = ([0-9.]+)f;').Groups[1].Value -ge 0.9) { throw "The Gale Scepter throws its caster the other way, and each hop is weaker until they touch the ground: it is no wings." }

# --- 2. What is left in the world is bounded ------------------------------------------------------------------
foreach ($pin in @(@('EmberSpark', 'MostDust', 4), @('BorealStaff', 'MostLances', 6), @('GraniteCore', 'MostRocks', 5), @('MagmaTome', 'MostPools', 5), @('ReveniteScepter', 'MostNails', 4))) {
    $v = [int][regex]::Match($staff[$pin[0]], "const int $($pin[1]) = (\d+);").Groups[1].Value
    if ($v -ne $pin[2]) { throw "$($pin[0]) keeps $($pin[2]) in the world at most ($($pin[1]) says $v): its sprite and its words show that many." }
}
foreach ($k in 'StormCloud', 'WorldTree', 'GrimoireSeals') {      # (the held ones are one by nature: HeldSpell)
    if ($staff[$ownerOf[$k]] + $spell[$k] -notmatch "Find<$k>|OwnedBy|ownedProjectileCounts|\bOf\(") { throw "There is one $k a caster: the staff must look for the one already out." }
}
$base = $spell.StaffSpell
if ($base -notmatch 'protected virtual int MostFoes => 0;' -or $spell.WaitingBlast -notmatch 'override int MostFoes => 5;') { throw "A blast strikes the few foes it finds first, or a worm takes it on every segment." }

# --- 3. Multiplayer: who decides ------------------------------------------------------------------------------
if ($base -notmatch 'protected bool Mine => Projectile\.owner == Main\.myPlayer;') { throw "StaffSpell must say whose spell it is." }
if ($base -notmatch 'static bool Light\(NPC npc\) => Main\.netMode != NetmodeID\.MultiplayerClient && [^;]*!npc\.boss[^;]*npc\.knockBackResist > 0f') { throw "Only the server moves a foe, never a boss (Light)." }
foreach ($k in $spell.Keys) {
    $c = $spell[$k]
    if ($c -match 'Main\.MouseWorld' -and $c -notmatch '\bMine\b' -and $c -notmatch "the caster's|its caster|only the owner") { throw "$k reads the cursor without asking whose spell it is (D-038)." }
    if ($c -match 'npc\.velocity (=|\*=)' -and $c -notmatch 'Light\(npc\)') { throw "$k moves a foe without asking who may (Light, D-037)." }
    if ($c -match 'override void DrawBehind' -and $c -notmatch 'Projectile\.hide = true;') { throw "$k overrides DrawBehind and is not hidden: it would never be called." }
    if ($c -match 'numHits') { throw "${k}: numHits is not counted the same on every client; StruckFoes is." }
    if ($c -match '\.Hurt\(') { throw "$k hurts a player (D-042)." }
}
$held = $spell.HeldSpell
foreach ($pin in @(@('!owner\.active \|\| owner\.dead \|\| !Holds\(owner\.HeldItem\)', 'what is held ends with its caster, or when the staff is put away'),
                   @('CheckMana\(owner\.HeldItem, pay: true\)', 'holding on costs what casting would'),
                   @('if \(gone && !letGo\)\s*\{\s*letGo = true;\s*LetGo\(\);', 'letting go happens on every client'))) {
    if ($held -notmatch $pin[0]) { throw "HeldSpell: $($pin[1])." }
}
$reaction = Src "Content\Globals\ElementalReactionNPC.cs"
if ($reaction -notmatch 'InstancePerEntity => true') { throw "An element's mark is the foe's own." }

# --- 4. The drawing (D-078) ---------------------------------------------------------------------------------------
Add-Type -AssemblyName System.Drawing
$table = Src "Content\Systems\WeaponAnimationSystem.cs"
$shape = @{}
foreach ($n in $staves.Keys) {
    $frames = [int][regex]::Match($table, '\("' + $n + '", (\d+), \d+\)').Groups[1].Value
    if ($frames -lt 2) { throw "$n is not in WeaponAnimationSystem's table." }
    $bmp = New-Object System.Drawing.Bitmap (Join-Path $repoRoot "$items\$n.png")
    try {
        $cw = $bmp.Width / 2; $ch = $bmp.Height / 2 / $frames; $pix = New-Object 'int[][]' $frames
        for ($f = 0; $f -lt $frames; $f++) {
            $one = New-Object 'int[]' ($cw * $ch)
            for ($y = 0; $y -lt $ch; $y++) { for ($x = 0; $x -lt $cw; $x++) { $one[$y * $cw + $x] = $bmp.GetPixel($x * 2, ($f * $ch + $y) * 2).ToArgb() } }
            $pix[$f] = $one
        }
    } finally { $bmp.Dispose() }

    # where a frame is a STATE -- the stones left, the open page, the weather in the glass -- each must be told
    # from the next at a glance (the least: one of the Revenite's nails, nine cells of red that go out)
    if ($staff[$n] -match 'int HeldFrame\(Player') {
        for ($f = 1; $f -lt $frames; $f++) {
            $d = 0; for ($i = 0; $i -lt $pix[0].Length; $i++) { if ($pix[$f][$i] -ne $pix[$f - 1][$i]) { $d++ } }
            if ($d -lt 9) { throw "$n's frames $($f - 1) and $f differ in $d pixels: a state nobody would see." }
        }
    }

    # its outline, on a 24x24 grid whatever its size: no two staves share one
    $side = [Math]::Max($cw, $ch); $mask = New-Object 'bool[]' 576; $first = $pix[0]
    for ($y = 0; $y -lt 24; $y++) { for ($x = 0; $x -lt 24; $x++) {
        $px = [int][Math]::Floor($x * $side / 24); $py = [int][Math]::Floor($y * $side / 24)
        $mask[$y * 24 + $x] = $px -lt $cw -and $py -lt $ch -and $first[$py * $cw + $px] -ne 0
    } }
    foreach ($o in $shape.Keys) {
        $both = 0; $any = 0
        for ($i = 0; $i -lt 576; $i++) { if ($mask[$i] -or $shape[$o][$i]) { $any++; if ($mask[$i] -and $shape[$o][$i]) { $both++ } } }
        # (the two open books are told apart by what is on their pages: lava, or a drawing in ink)
        if ($both / $any -gt 0.8 -and -not (@($n, $o) -contains 'MagmaTome' -and @($n, $o) -contains 'GrimoireOfFiveElements')) { throw ("{0} and {1} share an outline ({2:0.00} alike)." -f $n, $o, ($both / $any)) }
    }
    $shape[$n] = $mask
}
if ([int][regex]::Match($table, '\("GraniteCore", (\d+), \d+\)').Groups[1].Value -ne 6) { throw "The Granite Core has a frame for each number of stones gone, none included." }
if ([int][regex]::Match($table, '\("ReveniteScepter", (\d+), \d+\)').Groups[1].Value -ne 5) { throw "The Revenite Scepter has a frame for each number of nails gone, none included." }

# The World Tree is drawn by its own script, its four ages in its four seasons.
$tree = [System.Drawing.Image]::FromFile((Join-Path $repoRoot "$spells\WorldTree.png"))
try { if ($tree.Width -ne $tree.Height -or $tree.Width % 4 -ne 0) { throw "WorldTree.png must be a sheet of 4 seasons by 4 ages." } } finally { $tree.Dispose() }
if (-not (Test-Path (Join-Path $repoRoot "tools\gen_world_tree.js"))) { throw "tools\gen_world_tree.js draws the World Tree." }

Write-Host "Staff moves source smoke test passed ($($staves.Count) staves, $($ownerOf.Count) spells, none shared)."

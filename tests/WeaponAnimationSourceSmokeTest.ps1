$ErrorActionPreference = "Stop"

# D-060 (2026-12-11): every weapon has its own design and moves. Its art is a vertical strip of
# frames (tools/gen_swords.ps1 and the other weapon scripts, drawn with tools/weapon-kit.ps1), and
# Content/Systems/WeaponAnimationSystem.cs registers each strip with the game. If the two drift,
# the game shows the whole strip squashed into one slot, or freezes on a sheet it thinks is one
# picture. What has to stay true:
#   - the system registers the animation the way ExampleMod's soul does (RegisterItemAnimation
#     with DrawAnimationVertical, AnimatesAsSoul so it moves on the ground too), in PostSetupContent;
#   - every listed weapon has exactly one class and one PNG, the PNG splits into that many frames
#     of even height (2x2 art), and the frames really differ (it animates);
#   - every weapon PNG at least three times as tall as it is wide (a strip) is listed (since the
#     Summoner's turn, 2026-12-12, the totems move too: no weapon is a still picture any more);
#   - the ticks per frame stay in a sane range (4-16: faster flickers, slower reads as stuck);
#   - the weapon-kit generators (gen_swords.ps1, gen_guns.ps1, gen_bows.ps1, gen_magic.ps1,
#     gen_summon_items.ps1, gen_fists.ps1, gen_shields.ps1...) and the table list the same
#     weapons, and gen_items.ps1 leaves those to them. A gun strip is wider than it is tall, so
#     only this keeps a gun from being drawn as frames but never registered.
# D-063 (2026-12-13): the accessories joined them (tools/gen_accessories.ps1, the same table), so
# everything above holds for Content\Items\Accessories too.
# D-095, D-096 (2026-12-27): the class lines and the wings are tools/gen_trinkets.js's, each from
# its design in tools/trinkets. A pair of wings has a second sheet, <Name>_Wings.png: how it looks
# worn, four poses the game itself picks (Player.wingFrame), so it is never listed.

$repoRoot = Split-Path -Parent $PSScriptRoot
$sysPath = Join-Path $repoRoot "Content\Systems\WeaponAnimationSystem.cs"
if (-not (Test-Path $sysPath)) { throw "Content\Systems\WeaponAnimationSystem.cs is missing." }
$src = Get-Content -Raw $sysPath
foreach ($needle in @('class WeaponAnimationSystem : ModSystem', 'override void PostSetupContent', 'Main.RegisterItemAnimation(item.Type, new DrawAnimationVertical(ticks, frames))', 'ItemID.Sets.AnimatesAsSoul[item.Type] = true', 'Mod.TryFind(name, out ModItem item)')) {
    if (-not $src.Contains($needle)) { throw "WeaponAnimationSystem.cs lost: $needle" }
}

$entries = [regex]::Matches($src, '\("(\w+)",\s*(\d+),\s*(\d+)\)')
if ($entries.Count -lt 295) { throw "WeaponAnimationSystem lists $($entries.Count) items; the 21 swords, the 47 firearms, the 21 bows, the 40 magic weapons, the 49 summoner weapons, the 13 fists, the 13 shields the 82 accessories (20 Warrior, 20 Ranger, 22 Mage, 20 Summoner) and the 9 pairs of wings alone are animated." }

Add-Type -AssemblyName System.Drawing
$weapons = Join-Path $repoRoot "Content\Items\Weapons"
$accessories = Join-Path $repoRoot "Content\Items\Accessories"
$artDirs = @($weapons, $accessories)
$listed = @{}
foreach ($m in $entries) {
    $name = $m.Groups[1].Value; $frames = [int]$m.Groups[2].Value; $ticks = [int]$m.Groups[3].Value
    if ($listed.ContainsKey($name)) { throw "$name is listed twice in WeaponAnimationSystem." }
    $listed[$name] = $true
    if ($frames -lt 2) { throw "$name lists $frames frame(s); an animation needs at least 2." }
    if ($ticks -lt 4 -or $ticks -gt 16) { throw "$name shows each frame for $ticks ticks; keep it within 4-16." }
    $pngs = @(Get-ChildItem $artDirs -Recurse -Filter "$name.png")
    $classes = @(Get-ChildItem $artDirs -Recurse -Filter "$name.cs")
    if ($pngs.Count -ne 1) { throw "$name should have exactly one PNG under Content\Items\Weapons or Accessories (found $($pngs.Count))." }
    if ($classes.Count -ne 1) { throw "$name should have exactly one class under Content\Items\Weapons or Accessories (found $($classes.Count))." }
    $img = [System.Drawing.Image]::FromFile($pngs[0].FullName); $bmp = New-Object System.Drawing.Bitmap $img; $img.Dispose()
    try {
        if ($bmp.Height % $frames -ne 0) { throw "$name.png is $($bmp.Width)x$($bmp.Height): does not split into $frames frames." }
        $fh = $bmp.Height / $frames
        if ($fh % 2 -ne 0) { throw "$name.png frames are $fh px tall: odd, so they cannot be 2x2 art." }
        # The frames must differ: compare each frame with frame 0, a pixel every 2.
        $differs = $false
        for ($k = 1; $k -lt $frames -and -not $differs; $k++) {
            for ($y = 0; $y -lt $fh -and -not $differs; $y += 2) { for ($x = 0; $x -lt $bmp.Width; $x += 2) {
                if ($bmp.GetPixel($x, $y) -ne $bmp.GetPixel($x, $y + $k * $fh)) { $differs = $true; break }
            } }
        }
        if (-not $differs) { throw "$name.png has $frames identical frames: listed as animated, but nothing moves." }
    } finally { $bmp.Dispose() }
}

# Every strip is listed. (A _Glow sheet, D-069, is a weapon's light alone, drawn over the frame the
# weapon's animation shows: it is laid out like the weapon and never listed itself. Nor is a fist's
# _Worn sheet, D-078: it is no icon, WornFist cuts the frame the listed fist shows.)
foreach ($png in Get-ChildItem $artDirs -Recurse -Filter *.png | Where-Object { $_.Name -notmatch '_Glow\.png$' }) {
    $img = [System.Drawing.Image]::FromFile($png.FullName)
    try { $tall = $img.Height -ge 3 * $img.Width } finally { $img.Dispose() }
    if ($tall -and $png.BaseName -match '^(\w+)_(Worn|Wings)$' -and $listed.ContainsKey($Matches[1])) { continue }
    if ($tall -and -not $listed.ContainsKey($png.BaseName)) { throw "$($png.BaseName).png is a strip of frames but WeaponAnimationSystem does not list it: the game would draw the whole strip as one picture." }
}

if (-not (Test-Path (Join-Path $repoRoot "tools\weapon-kit.ps1"))) { throw "tools\weapon-kit.ps1 is missing; the weapons could not be regenerated." }
foreach ($g in 'gen_swords.ps1', 'gen_guns.ps1', 'gen_bows.ps1', 'gen_magic.ps1', 'gen_summon_items.ps1', 'gen_fists.ps1', 'gen_shields.ps1', 'gen_accessories.ps1') {
    $gp = Join-Path $repoRoot "tools\$g"
    if (-not (Test-Path $gp)) { throw "tools\$g is missing; its weapons could not be regenerated." }
    if ((Get-Content -Raw $gp) -notmatch '(?m)^\s*\.\s+.*weapon-kit\.ps1') { throw "$g no longer draws with weapon-kit.ps1." }
}

# The weapon-kit generators and the table name the same weapons: every @{ n='Name' ... } a generator
# draws is animated (it draws 4 frames), every listed weapon comes from a generator, and where the
# generator gives the ticks (t=) the table agrees. gen_items.ps1 skips those names, so two scripts
# never fight over one PNG.
$drawn = @{}
foreach ($gp in Get-ChildItem (Join-Path $repoRoot "tools") -Filter 'gen_*.ps1') {
    $gs = Get-Content -Raw $gp.FullName
    if ($gs -notmatch '(?m)^\s*\.\s+.*weapon-kit\.ps1') { continue }
    foreach ($m in [regex]::Matches($gs, "@\{\s*n='(\w+)'([^\r\n]*)")) {
        $name = $m.Groups[1].Value
        if ($drawn.ContainsKey($name)) { throw "$name is drawn by both $($drawn[$name]) and $($gp.Name)." }
        $drawn[$name] = $gp.Name
        if (-not $listed.ContainsKey($name)) { throw "$($gp.Name) draws $name as a strip of frames, but WeaponAnimationSystem does not list it." }
        $t = [regex]::Match($m.Groups[2].Value, '\bt=(\d+)')
        if ($t.Success) {
            $row = [regex]::Match($src, '\("' + $name + '",\s*\d+,\s*(\d+)\)')
            if ($row.Groups[1].Value -ne $t.Groups[1].Value) { throw "$name shows each frame for $($row.Groups[1].Value) ticks in WeaponAnimationSystem but t=$($t.Groups[1].Value) in $($gp.Name)." }
        }
    }
}
# D-069 (2026-12-16): the weapons redrawn one by one with codixel are drawn by tools/gen_weapons.js,
# each from its design in tools/weapons/<Name>.js. The table's frames and ticks agree with the
# design's, and an old generator that still lists the name skips it ($byJs), so the two never fight
# over one PNG.
$byJs = @{}
foreach ($js in Get-ChildItem (Join-Path $repoRoot "tools\weapons") -Filter *.js) {
    $jsrc = Get-Content -Raw $js.FullName
    foreach ($m in [regex]::Matches($jsrc, 'path:\s*"Content/Items/[^"]*/(\w+)",[^\r\n]*?frames:\s*(\d+),\s*ticks:\s*(\d+)')) {
        $name = $m.Groups[1].Value
        $row = [regex]::Match($src, '\("' + $name + '",\s*(\d+),\s*(\d+)\)')
        if (-not $row.Success) { throw "tools\weapons\$($js.Name) draws $name as a strip of frames, but WeaponAnimationSystem does not list it." }
        if ($row.Groups[1].Value -ne $m.Groups[2].Value -or $row.Groups[2].Value -ne $m.Groups[3].Value) { throw "$name is ($($row.Groups[1].Value) frames, $($row.Groups[2].Value) ticks) in WeaponAnimationSystem but ($($m.Groups[2].Value), $($m.Groups[3].Value)) in tools\weapons\$($js.Name)." }
        $byJs[$name] = $js.Name
    }
}
# (a design of tools/trinkets is a line of a table: node says what each file draws)
Push-Location $repoRoot
$trinkets = & node -e "const fs=require('fs'),d='./tools/trinkets/';for(const f of fs.readdirSync(d))if(f.endsWith('.js'))for(const s of require(d+f).sprites)if(s.ticks)console.log(s.path.split('/').pop(),s.frames,s.ticks)" 2>&1
Pop-Location
if ($LASTEXITCODE) { throw "tools\trinkets does not load: $trinkets" }
foreach ($line in $trinkets) {
    $name, $frames, $ticks = "$line".Split(' ')
    $row = [regex]::Match($src, '\("' + $name + '",\s*(\d+),\s*(\d+)\)')
    if (-not $row.Success) { throw "tools\trinkets draws $name as a strip of frames, but WeaponAnimationSystem does not list it." }
    if ($row.Groups[1].Value -ne $frames -or $row.Groups[2].Value -ne $ticks) { throw "$name is ($($row.Groups[1].Value) frames, $($row.Groups[2].Value) ticks) in WeaponAnimationSystem but ($frames, $ticks) in tools\trinkets." }
    if ($drawn.ContainsKey($name)) { throw "$name is drawn by both $($drawn[$name]) and gen_trinkets.js." }
    $drawn[$name] = 'gen_trinkets.js'
}
foreach ($name in $byJs.Keys) {
    if ($drawn.ContainsKey($name) -and (Get-Content -Raw (Join-Path $repoRoot "tools\$($drawn[$name])")) -notmatch '\$byJs -contains') { throw "$($drawn[$name]) still draws $name over what tools\weapons\$($byJs[$name]) draws: it must skip the names gen_weapons.js draws." }
    $drawn[$name] = 'gen_weapons.js'
}
foreach ($name in $listed.Keys) { if (-not $drawn.ContainsKey($name)) { throw "WeaponAnimationSystem lists $name, but no weapon-kit generator draws it." } }
$itemsGen = Get-Content -Raw (Join-Path $repoRoot "tools\gen_items.ps1")
if (-not $itemsGen.Contains("weapon-kit\.ps1") -or -not $itemsGen.Contains("`$skip += `$m.Groups[1].Value")) { throw "gen_items.ps1 no longer skips the weapons the weapon-kit generators draw: it would overwrite them." }

Write-Host "Weapon animation source smoke test passed ($($entries.Count) animated weapons and accessories, table and strips in step)."

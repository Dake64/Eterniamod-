# tools/gen_poster_release.ps1 -- the #mod-news poster of a release that is not one subclass
# (2026-12-13, Eternia 0.11: the Prototypes reborn and every weapon redrawn).
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_poster_release.ps1 -Out docs\discord-posts\<date>-0.11-poster.png
#
# gen_poster.ps1 draws a finished subclass (cards, armour worn, weapons, accessory family); this one
# draws what 0.11 changed, in the same look (the dark gradient, the warm glow, gold headings, the
# footer): both Prototypes as the game draws them (frame 0 of the body with its _Glow layer, phases
# 1-2 and 3), the wall of every animated weapon (frame 0, at the size the game shows it), and the
# accessories redrawn so far (frame 0, twice the size). Everything comes from the mod's own PNGs
# and Content/Systems/WeaponAnimationSystem.cs, so a later redraw changes the poster by itself.
param([Parameter(Mandatory)][string]$Out, [string]$Version = '0.11')
$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Drawing

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)
function LoadPng($p){ $i = [System.Drawing.Image]::FromFile($p); $b = New-Object System.Drawing.Bitmap $i; $i.Dispose(); return $b }
function Frame0($p, $frames){ $b = LoadPng $p; if ($frames -le 1) { return $b }; $c = $b.Clone((New-Object System.Drawing.Rectangle 0, 0, $b.Width, ([int]($b.Height / $frames))), $b.PixelFormat); $b.Dispose(); return $c }

# What is animated, and where its PNG is.
$table = [regex]::Matches((Get-Content -Raw (Join-Path $repoRoot "Content\Systems\WeaponAnimationSystem.cs")), '\("(\w+)",\s*(\d+),\s*\d+\)')
$pngs = @{}; foreach ($f in Get-ChildItem (Join-Path $repoRoot "Content\Items\Weapons"), (Join-Path $repoRoot "Content\Items\Accessories") -Recurse -Filter *.png) { $pngs[$f.BaseName] = $f.FullName }
$weapons = @(); $accessories = @()
foreach ($m in $table) { $n = $m.Groups[1].Value; $p = $pngs[$n]; if (-not $p) { throw "$n is animated but has no PNG." }
  $e = @{ N = $n; P = $p; F = [int]$m.Groups[2].Value }; if ($p -match '\\Accessories\\') { $accessories += $e } else { $weapons += $e } }

# The layout. (PowerShell names ignore case: $W is the poster, so a boss's width is $bw.)
$W = 1680; $perRow = 19; $cell = 84; $rows = [Math]::Ceiling($weapons.Count / $perRow)
$bossTop = 206; $bossBottom = $bossTop + 400
$wallHead = $bossBottom + 46; $wallTop = $wallHead + 40; $wallBottom = $wallTop + $rows * $cell
$accHead = $wallBottom + 26; $accTop = $accHead + 44
$H = $accTop + 96 + 40

$bmp = New-Object System.Drawing.Bitmap $W, $H
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.SmoothingMode = 'AntiAlias'; $g.TextRenderingHint = 'AntiAliasGridFit'
$bg = New-Object System.Drawing.Drawing2D.LinearGradientBrush (New-Object System.Drawing.Rectangle 0, 0, $W, $H), ([System.Drawing.Color]::FromArgb(255, 34, 29, 20)), ([System.Drawing.Color]::FromArgb(255, 16, 14, 12)), 90
$g.FillRectangle($bg, 0, 0, $W, $H)
function Glow($cx, $cy, $rx, $ry, $a, $col){
  $path = New-Object System.Drawing.Drawing2D.GraphicsPath; $path.AddEllipse([float]($cx - $rx), [float]($cy - $ry), [float](2 * $rx), [float](2 * $ry))
  $br = New-Object System.Drawing.Drawing2D.PathGradientBrush $path
  $br.CenterColor = [System.Drawing.Color]::FromArgb($a, $col[0], $col[1], $col[2]); $br.SurroundColors = @([System.Drawing.Color]::FromArgb(0, $col[0], $col[1], $col[2]))
  $g.FillPath($br, $path); $br.Dispose(); $path.Dispose()
}
Glow ($W / 2) 70 620 160 60 @(255, 190, 90)
$goldB = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 240, 190, 80))
$white = [System.Drawing.Brushes]::White
$soft = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 214, 210, 200))
$stageB = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 206, 176, 112))
$center = New-Object System.Drawing.StringFormat; $center.Alignment = 'Center'
function F($size, $style = 'Regular'){ New-Object System.Drawing.Font 'Segoe UI', $size, ([System.Drawing.FontStyle]$style) }
function TextC($s, $font, $brush, $cx, $y, $w){ $g.DrawString($s, $font, $brush, (New-Object System.Drawing.RectangleF ([float]($cx - $w / 2)), ([float]$y), ([float]$w), 400), $center) }
function Pixel($img, $x, $y, $k){ $g.InterpolationMode = 'NearestNeighbor'; $g.PixelOffsetMode = 'Half'; $g.DrawImage($img, [float][Math]::Round($x), [float][Math]::Round($y), [float]($img.Width * $k), [float]($img.Height * $k)); $g.PixelOffsetMode = 'Default' }

TextC "ETERNIA $Version" (F 40 'Bold') $white ($W / 2) 22 1400
TextC "The Prototypes reborn, and every weapon moves $([char]0x2014) out now" (F 15) $soft ($W / 2) 92 1400

# The two Prototypes, each in phases 1-2 and 3, bottoms aligned.
$bosses = @(
  @{ N = 'Prototype01'; Name = "PROTOTYPE-01 $([char]0x00B7) THE FAILED VESSEL"; Line = 'Made to hold the Eternal''s soul, it could not bear it: bone, black armour, a violet core in chains'; Col = @(170, 90, 255) }
  @{ N = 'Prototype02'; Name = "PROTOTYPE-02 $([char]0x00B7) THE VESSEL REPAIRED"; Line = 'The same body mended with gold, crowned and haloed, winged with blades'; Col = @(255, 200, 90) }
)
$gapIn = 16; $gapOut = 70
$widths = foreach ($b in $bosses) { $s = LoadPng (Join-Path $repoRoot "Content\NPCs\Bosses\$($b.N).png"); [int]$s.Width; $s.Dispose() }
$x = ($W - (2 * $widths[0] + $gapIn + $gapOut + 2 * $widths[1] + $gapIn)) / 2
for ($i = 0; $i -lt 2; $i++) { $b = $bosses[$i]; $bw = $widths[$i]; $pairW = 2 * $bw + $gapIn
  TextC $b.Name (F 18 'Bold') $goldB ($x + $pairW / 2) 140 ($pairW + 40)
  TextC $b.Line (F 10.5) $soft ($x + $pairW / 2) 172 ($pairW + 40)
  $j = 0
  foreach ($suffix in '', '_Phase3') {
    $body = Frame0 (Join-Path $repoRoot "Content\NPCs\Bosses\$($b.N)$suffix.png") 4
    $glow = Frame0 (Join-Path $repoRoot "Content\NPCs\Bosses\$($b.N)$($suffix)_Glow.png") 4
    $bx = $x + $j * ($bw + $gapIn); $by = $bossBottom - $body.Height
    Glow ($bx + $bw / 2) ($by + $body.Height * 0.45) ($bw * 0.55) ($body.Height * 0.5) 46 $b.Col
    Pixel $body $bx $by 1; Pixel $glow $bx $by 1
    TextC $(if ($suffix) { 'PHASE 3' } else { 'PHASES 1-2' }) (F 9.5 'Bold') $stageB ($bx + $bw / 2) ($bossBottom + 4) $bw
    $body.Dispose(); $glow.Dispose(); $j++ }
  $x += $pairW + $gapOut }

# The wall of weapons.
TextC "$($weapons.Count) WEAPONS REDRAWN $([char]0x2014) EVERY ONE ITS OWN DESIGN, EVERY ONE ANIMATED" (F 15 'Bold') $goldB ($W / 2) $wallHead 1500
$x0 = ($W - $perRow * $cell) / 2
for ($i = 0; $i -lt $weapons.Count; $i++) { $e = $weapons[$i]; $cx = $x0 + ($i % $perRow) * $cell + $cell / 2; $cy = $wallTop + [Math]::Floor($i / $perRow) * $cell + $cell / 2
  Glow $cx $cy 34 30 22 @(255, 190, 90)
  $ic = Frame0 $e.P $e.F; Pixel $ic ($cx - $ic.Width / 2) ($cy - $ic.Height / 2) 1; $ic.Dispose() }

# The accessories redrawn so far, twice the size.
TextC "THE WARRIOR'S $($accessories.Count) ACCESSORIES, REDRAWN AND ANIMATED $([char]0x2014) THE REST NEXT" (F 15 'Bold') $goldB ($W / 2) $accHead 1500
$acell = 92; $ax0 = ($W - $accessories.Count * $acell) / 2
for ($i = 0; $i -lt $accessories.Count; $i++) { $e = $accessories[$i]; $cx = $ax0 + $i * $acell + $acell / 2; $cy = $accTop + 44
  Glow $cx $cy 40 38 40 @(255, 190, 90)
  $ic = Frame0 $e.P $e.F; Pixel $ic ($cx - $ic.Width) ($cy - $ic.Height) 2; $ic.Dispose() }

$g.DrawString("Eternia $([char]0x00B7) an RPG overhaul for Terraria", (F 9), $goldB, [float]24, [float]($H - 26))
$g.Dispose()
$outPath = [IO.Path]::GetFullPath($(if ([IO.Path]::IsPathRooted($Out)) { $Out } else { Join-Path (Get-Location) $Out }))
$bmp.Save($outPath, [System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
Write-Host ("Poster: {0} ({1}x{2}; {3} weapons, {4} accessories)" -f $outPath, $W, $H, $weapons.Count, $accessories.Count)

$ErrorActionPreference="Stop"
Add-Type -AssemblyName System.Drawing

# tools/gen_icon.ps1 -- the mod's OLD icon, the cracked iron E (D-064). DO NOT RUN IT: since 2026-12-30 the logo is
# the crystal of the Soul and tools/gen_icon.js draws it (D-105); running this one would overwrite it.
#
# icon.png (80x80) and icon_small.png (30x30) were tModLoader's "MOD" placeholder logo and its
# "M" until 2026-09-17, then an Empty Soul: a flat gem in the four class colours. Since 2026-12-13
# (Eternia 0.11) the icon is THE E of Eternia (owner: "haz que el logo se vea interesante al verlo
# y lleve una E de eternia"; of three sketches he chose the cracked iron one):
#   - a heavy E of black iron, its top and bottom arms ending in a serif turned in, the middle arm
#     in a blade's point, lit from the top-left like every sprite of the mod;
#   - the Soul burning through it: violet cracks that run across the metal, a violet aura round
#     its edge, and soul smoke rising off its top;
#   - the Soul crystal set where the middle arm leaves the spine -- the four class colours
#     (Warrior red, Mage blue, Ranger green, Summoner amber) round a white core, the same crystal
#     the menu's reliquary frame wears (D-062).
# Drawn at 40x40 / 15x15 art and written 2x2, like the mod's sprites. (It was
# believed then that the Workshop had no image of its own: it does, icon_workshop.png.)
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_icon.ps1

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)

function NewArt($n) { $a = New-Object 'string[,]' $n, $n; return ,$a }
function P($a, $x, $y, $col) { $n = $a.GetLength(0); $x = [int][Math]::Floor($x); $y = [int][Math]::Floor($y); if ($x -ge 0 -and $y -ge 0 -and $x -lt $n -and $y -lt $n) { $a[$x, $y] = $col } }
function Hash($x, $y) { $h = ($x * 73856093) -bxor ($y * 19349663); return [Math]::Abs($h) % 100 }
function Mix($h1, $h2, $t) { $t = [Math]::Max(0.0, [Math]::Min(1.0, $t)); $a = [Convert]::ToInt32($h1, 16); $b = [Convert]::ToInt32($h2, 16)
  $r = [int](($a -shr 16) * (1 - $t) + ($b -shr 16) * $t); $gg = [int]((($a -shr 8) -band 255) * (1 - $t) + (($b -shr 8) -band 255) * $t); $bl = [int](($a -band 255) * (1 - $t) + ($b -band 255) * $t)
  return '{0:X2}{1:X2}{2:X2}' -f $r, $gg, $bl }
function Render($a) { $n = $a.GetLength(0); $b = New-Object System.Drawing.Bitmap ($n * 2), ($n * 2)
  for ($y = 0; $y -lt $n; $y++) { for ($x = 0; $x -lt $n; $x++) { $hex = $a[$x, $y]; if (-not $hex) { continue }; $col = [System.Drawing.ColorTranslator]::FromHtml('#' + $hex)
    $b.SetPixel($x * 2, $y * 2, $col); $b.SetPixel($x * 2 + 1, $y * 2, $col); $b.SetPixel($x * 2, $y * 2 + 1, $col); $b.SetPixel($x * 2 + 1, $y * 2 + 1, $col) } }
  return $b }

# (Hashtable keys ignore case in PowerShell, so no two keys differ only by case.)
$PAL = @{
  edge = '0E0A16'; bg1 = '0C0912'
  iron = '5E5A70'; ironL = '9A96AC'; ironD = '34303F'
  soulL = 'D8B0FF'; soulD = '5A2A9A'; smoke = '3A2A5A'
  war = 'C83A3A'; warL = 'F07068'; warD = '7E1E26'
  mag = '4A6AE0'; magL = '8AAAFF'; magD = '263A92'
  ran = '3AA048'; ranL = '76D27E'; ranD = '1A6428'
  sum = 'E0A030'; sumL = 'FFD670'; sumD = '9A6010'
  core = 'FFFFFF'; coreG = 'FFF2C8'
}

# The E inside a box (x0, y0, w, h): which part a pixel is ('spine', 'top', 'mid', 'bot' or '').
function EPart($px, $py, $x0, $y0, $w, $h) {
  $u = ($px - $x0) / $w; $v = ($py - $y0) / $h
  if ($u -lt 0 -or $u -gt 1 -or $v -lt 0 -or $v -gt 1) { return '' }
  $sw = 0.32; $ah = 0.18
  if ($u -le $sw) { if ($u -lt 0.07 -and ($v -lt 0.04 -or $v -gt 0.96)) { return '' }; return 'spine' }
  if ($v -le $ah) { if ($u -gt 0.80 -and $v -gt $ah * 0.5) { return 'top' }; if ($u -le 1 - ($v / $ah) * 0.06) { return 'top' }; return '' }
  if ($u -gt 0.84 -and $v -le $ah + 0.13 -and ($u - 0.84) / 0.16 -le 1 - ($v - $ah) / 0.13) { return 'top' }   # the top serif, pointing down
  if ($v -ge 1 - $ah) { if ($u -le 1 - ((1 - $v) / $ah) * 0.06) { return 'bot' }; return '' }
  if ($u -gt 0.84 -and $v -ge 1 - $ah - 0.13 -and ($u - 0.84) / 0.16 -le 1 - ((1 - $ah) - $v) / 0.13) { return 'bot' }   # the bottom serif, pointing up
  if ($v -ge 0.42 -and $v -le 0.58) { $tip = 0.86 - [Math]::Abs($v - 0.5) / 0.08 * 0.14; if ($u -le $tip) { return 'mid' } }   # the middle arm, a blade's point
  return ''
}
# Fill the E: $skin (part, d = pixels in from the edge, s = -1 lit side / +1 shaded / 0, x, y);
# outline it in $edgeCol; return its mask.
function DrawE($a, $x0, $y0, $w, $h, $skin, $edgeCol) { $n = $a.GetLength(0)
  $m = New-Object 'string[,]' $n, $n
  for ($y = 0; $y -lt $n; $y++) { for ($x = 0; $x -lt $n; $x++) { $m[$x, $y] = EPart ($x + 0.5) ($y + 0.5) $x0 $y0 $w $h } }
  for ($y = 0; $y -lt $n; $y++) { for ($x = 0; $x -lt $n; $x++) { if (-not $m[$x, $y]) { continue }
    $in = { param($i, $j) $i -ge 0 -and $j -ge 0 -and $i -lt $n -and $j -lt $n -and [bool]$m[$i, $j] }
    $up = 1; while (& $in $x ($y - $up)) { $up++ }; $lf = 1; while (& $in ($x - $lf) $y) { $lf++ }
    $dn = 1; while (& $in $x ($y + $dn)) { $dn++ }; $rt = 1; while (& $in ($x + $rt) $y) { $rt++ }
    $lit = [Math]::Min($up, $lf); $dk = [Math]::Min($dn, $rt); $s = $(if ($lit -lt $dk) { -1 } elseif ($dk -lt $lit) { 1 } else { 0 })
    P $a $x $y (& $skin $m[$x, $y] ([Math]::Min($lit, $dk)) $s $x $y) } }
  for ($y = 0; $y -lt $n; $y++) { for ($x = 0; $x -lt $n; $x++) { if ($m[$x, $y]) { continue }
    $near = $false; foreach ($d in @(@(1, 0), @(-1, 0), @(0, 1), @(0, -1))) { $i = $x + $d[0]; $j = $y + $d[1]; if ($i -ge 0 -and $j -ge 0 -and $i -lt $n -and $j -lt $n -and $m[$i, $j]) { $near = $true } }
    if ($near) { P $a $x $y $edgeCol } } }
  return ,$m }
# The aura: the pixels 1-$reach out past the outline glow, reaching higher above than below.
function Aura($a, $m, $cols, $reach) { $n = $a.GetLength(0); $r = [int][Math]::Ceiling($reach)
  for ($y = 0; $y -lt $n; $y++) { for ($x = 0; $x -lt $n; $x++) { if ($m[$x, $y]) { continue }
    $best = 99; for ($j = -$r - 2; $j -le $r; $j++) { for ($i = -$r; $i -le $r; $i++) { $xx = $x + $i; $yy = $y + $j
      if ($xx -ge 0 -and $yy -ge 0 -and $xx -lt $n -and $yy -lt $n -and $m[$xx, $yy]) { $d = [Math]::Sqrt($i * $i + $j * $j); if ($j -gt 0) { $d -= 0.8 }; if ($d -lt $best) { $best = $d } } } }
    if ($best -le 1.0) { continue }
    $cur = $a[$x, $y]; if ($best -le 2.0) { P $a $x $y (Mix $cur $cols[0] 0.75) } elseif ($best -le 3.0) { P $a $x $y (Mix $cur $cols[1] 0.5) } elseif ($best -le $reach) { P $a $x $y (Mix $cur $cols[2] 0.3) } } } }
# The Soul crystal: a diamond, four class quadrants, facets lit from the top-left, a white core.
function Crystal($a, $cx, $cy, $r, $coreR) {
  for ($y = [int]($cy - $r - 2); $y -le $cy + $r + 2; $y++) { for ($x = [int]($cx - $r - 2); $x -le $cx + $r + 2; $x++) {
    $dx = $x + 0.5 - $cx; $dy = $y + 0.5 - $cy; $mm = [Math]::Abs($dx) + [Math]::Abs($dy)
    if ($mm -le $r + 1.0 -and $mm -gt $r) { P $a $x $y $PAL.edge; continue }
    if ($mm -gt $r) { continue }
    $q = $(if ($dy -lt 0) { if ($dx -lt 0) { 'war' } else { 'mag' } } else { if ($dx -lt 0) { 'ran' } else { 'sum' } })
    $vert = [Math]::Abs($dy) -gt [Math]::Abs($dx); $sh = $(if ($vert) { if ($dy -lt 0) { 'L' } else { 'D' } } else { if ($dx -lt 0) { '' } else { 'D' } })
    $col = $PAL[$q + $sh]; if ($mm -gt $r - 1 -and $dx + $dy -lt 0) { $col = $PAL[$q + 'L'] }
    if ($mm -le $coreR) { $col = $PAL.core } elseif ($mm -le $coreR + 1.1) { $col = $PAL.coreG }
    P $a $x $y $col } } }
# The ground: dark, a violet glow behind the centre, a little grain, a dark edge.
function Ground($a, $glowCol, $glowR, $cy) { $n = $a.GetLength(0); $mid = ($n - 1) / 2
  for ($y = 0; $y -lt $n; $y++) { for ($x = 0; $x -lt $n; $x++) {
    $r = [Math]::Sqrt(($x - $mid) * ($x - $mid) + ($y - $cy) * ($y - $cy)) / ($n * 0.62)
    $col = Mix $glowCol $PAL.bg1 ($r / $glowR); if ((Hash $x $y) -lt 6) { $col = Mix $col $PAL.bg1 0.5 }
    P $a $x $y $col } }
  for ($i = 0; $i -lt $n; $i++) { P $a $i 0 $PAL.edge; P $a $i ($n - 1) $PAL.edge; P $a 0 $i $PAL.edge; P $a ($n - 1) $i $PAL.edge } }

function EIcon($n) { $a = NewArt $n; $big = $n -ge 30
  Ground $a '2A1A40' 0.9 ($n * 0.45)
  $x0 = [Math]::Round($n * 0.22); $y0 = [Math]::Round($n * 0.14); $w = [Math]::Round($n * 0.60); $h = [Math]::Round($n * 0.78)
  if ($big) { foreach ($sx in 14, 22, 29) { for ($t = 0; $t -le 6; $t++) { P $a ($sx + [Math]::Round([Math]::Sin($t * 0.9 + $sx) * 1.2)) ($y0 - 1 - $t) $(if ($t -lt 3) { $PAL.soulD } else { $PAL.smoke }) } } }   # soul smoke
  $cracks = @{}
  if ($big) { foreach ($q in @(@(10, 7), @(11, 8), @(11, 9), @(12, 10), @(12, 11), @(13, 12), @(19, 6), @(20, 7), @(20, 8), @(21, 8), @(10, 28), @(11, 29), @(11, 30), @(12, 31), @(13, 32), @(25, 32), @(26, 33), @(27, 32), @(22, 20), @(23, 21), @(24, 20))) { $cracks["$($q[0]),$($q[1])"] = $true } }
  $m = DrawE $a $x0 $y0 $w $h { param($part, $d, $s, $x, $y) if ($cracks.ContainsKey("$x,$y")) { return $PAL.soulL }
    if ($d -eq 1) { if ($s -lt 0) { return $PAL.ironL }; if ($s -gt 0) { return $PAL.ironD }; return $PAL.iron }; return $PAL.iron } $PAL.edge
  $cx = $x0 + $w * 0.27; $cy = $y0 + $h * 0.5
  if ($big) { Aura $a $m @('8A50D8', '5A30A0', '3A2266') 3.2; Crystal $a $cx $cy 4.6 1.2; foreach ($q in @(@(4, 10), @(35, 14), @(31, 36))) { P $a $q[0] $q[1] $PAL.soulL } }
  else { Aura $a $m @('8A50D8', '5A30A0', '3A2266') 2.0; Crystal $a $cx $cy 2.2 0.6 }
  return ,$a }

$big = Render (EIcon 40); $big.Save((Join-Path $repoRoot "icon.png"), [System.Drawing.Imaging.ImageFormat]::Png)
$small = Render (EIcon 15); $small.Save((Join-Path $repoRoot "icon_small.png"), [System.Drawing.Imaging.ImageFormat]::Png)
Write-Host ("icon.png {0}x{1}, icon_small.png {2}x{3}" -f $big.Width, $big.Height, $small.Width, $small.Height)
$prev = New-Object System.Drawing.Bitmap 400, 250; $g = [System.Drawing.Graphics]::FromImage($prev); $g.Clear([System.Drawing.Color]::FromArgb(255, 34, 36, 50)); $g.InterpolationMode = 'NearestNeighbor'; $g.PixelOffsetMode = 'Half'
$g.DrawImage($big, 10, 10, 240, 240); $g.DrawImage($big, 270, 10, 80, 80); $g.DrawImage($small, 270, 110, 30, 30); $g.DrawImage($small, 270, 150, 90, 90); $g.Dispose()
$prevPath = Join-Path $env:TEMP "eternia_icon_preview.png"; $prev.Save($prevPath); $prev.Dispose(); $big.Dispose(); $small.Dispose()
Write-Host "preview: $prevPath"

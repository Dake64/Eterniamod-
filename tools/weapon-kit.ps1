# tools/weapon-kit.ps1 -- the drawing kit behind the weapons that each have their OWN design
# (D-060): gen_swords.ps1 first, then the other families. Dot-source it:
#   . (Join-Path $PSScriptRoot "weapon-kit.ps1")
#
# Why not sprite-kit.ps1's Finish(): it paints the outline INSIDE a shape, so any part one or two
# pixels wide (a rapier's blade, a knuckle bow, a tooth) turns all outline; and its shading is
# automatic, so every weapon came out lit the same way. Here the drawing is by hand:
#
#   * The DIAGONAL LATTICE. A held weapon lies on the anti-diagonal, pommel bottom-left, point
#     top-right. Each pixel gets
#        a = x - y + (N-1)   how far along the weapon (0 at the bottom-left corner, 2N-2 at the top-right)
#        b = x + y - (N-1)   across it (0 on the axis; + toward the edge = down-right; - toward the spine)
#     A fixed b is one 45-degree line of pixels, so a range of b is a blade with clean staircase
#     sides and no stray corner pixels -- the way vanilla's swords are pixelled. a and b always
#     share their parity (a + b = 2x).
#   * The OUTLINE goes OUTSIDE the shape (an empty pixel touching a solid one, 4-way), so thin
#     parts keep their colour. It is a SELECTIVE outline: each rim pixel is the colour it touches,
#     sunk toward the weapon's dark -- a little less on the lit top-left side. Glows cast none.
#   * TONES are named by hand per part (codixel's rule: every tone patch has a reason you can
#     name). Ramps shift hue: shadows lean cool, lights lean warm.
#   * FRAMES stack top to bottom (Main.RegisterItemAnimation + DrawAnimationVertical, see
#     Content/Systems/WeaponAnimationSystem.cs). Every art pixel is a 2x2 block (D-028).

Add-Type -AssemblyName System.Drawing

function WGrid($w,$h){ $g = New-Object 'string[,]' $w,$h; for ($y=0;$y -lt $h;$y++){ for ($x=0;$x -lt $w;$x++){ $g[$x,$y] = '' } }; return ,$g }
# Fill an N x N grid from a function of (a, b, frame) that returns a palette key or ''.
function WLat($n,$fn,$f){
  $g = New-Object 'string[,]' $n,$n
  for ($y=0;$y -lt $n;$y++){ for ($x=0;$x -lt $n;$x++){ $g[$x,$y] = [string](& $fn ($x - $y + $n - 1) ($x + $y - $n + 1) $f) } }
  return ,$g
}
function WPut($g,$x,$y,$k){ $x = [int][Math]::Floor($x); $y = [int][Math]::Floor($y); if ($x -ge 0 -and $y -ge 0 -and $x -lt $g.GetLength(0) -and $y -lt $g.GetLength(1)) { $g[$x,$y] = $k } }
function WGet($g,$x,$y){ if ($x -ge 0 -and $y -ge 0 -and $x -lt $g.GetLength(0) -and $y -lt $g.GetLength(1)) { return $g[$x,$y] }; return '' }
# A lattice point (a, b) on an N x N grid; a point of the wrong parity is not a pixel and is skipped.
function WPutAB($g,$a,$b,$k){ $n = $g.GetLength(0); if (((($a + $b) % 2) + 2) % 2 -ne 0) { return }; WPut $g (($a + $b) / 2) (($b - $a) / 2 + $n - 1) $k }
function WXY($n,$a,$b){ return @((($a + $b) / 2.0), (($b - $a) / 2.0 + $n - 1)) }
# A stamp in screen space: rows of characters, '.' leaves the pixel alone; $map: char -> key.
function WStamp($g,$x0,$y0,$rows,$map){ for ($r=0;$r -lt $rows.Count;$r++){ $row = $rows[$r]; for ($c=0;$c -lt $row.Length;$c++){ $ch = [string]$row[$c]; if ($ch -ne '.') { WPut $g ($x0 + $c) ($y0 + $r) $map[$ch] } } } }
# A ring or a disc in screen space (radii in art pixels, pixel centres tested).
function WRing($g,$cx,$cy,$r0,$r1,$fn){
  for ($y=0;$y -lt $g.GetLength(1);$y++){ for ($x=0;$x -lt $g.GetLength(0);$x++){
    $dx = $x + 0.5 - $cx; $dy = $y + 0.5 - $cy; $r = [Math]::Sqrt($dx*$dx + $dy*$dy)
    if ($r -ge $r0 -and $r -le $r1) { $k = [string](& $fn $dx $dy $r); if ($k) { $g[$x,$y] = $k } } } }
}
# A 1-pixel line in screen space, pixel-perfect (no L-shaped corners): one pixel per step of the
# longer axis.
function WLine($g,$x0,$y0,$x1,$y1,$k){
  $dx = $x1 - $x0; $dy = $y1 - $y0; $n = [int][Math]::Max([Math]::Abs($dx), [Math]::Abs($dy)); if ($n -lt 1) { WPut $g $x0 $y0 $k; return }
  for ($i=0;$i -le $n;$i++){ WPut $g ([Math]::Round($x0 + $dx * $i / $n)) ([Math]::Round($y0 + $dy * $i / $n)) $k }
}
# The tone of a line across a part: the spine-side line lit, the edge-side line shaded.
function WSide($b,$lo,$hi,$l,$m,$d){ if ($b -le $lo + 0.5) { return $l }; if ($b -ge $hi - 0.5) { return $d }; return $m }
function WMod($v,$m){ return ((($v % $m) + $m) % $m) }

# The selective outline: marks 'O' rims as 'O:<key it touches>'. A rim pixel below/right of the
# shape (shadow side) remembers it with '!' so it sinks deeper.
function WOutline($g,$glow){
  $w = $g.GetLength(0); $h = $g.GetLength(1); $o = $g.Clone()
  for ($y=0;$y -lt $h;$y++){ for ($x=0;$x -lt $w;$x++){
    if ($g[$x,$y] -ne '') { continue }
    $hit = ''; $shadow = $false
    foreach ($d in @(@(1,0,$false),@(0,1,$false),@(-1,0,$true),@(0,-1,$true))) { $nx = $x + $d[0]; $ny = $y + $d[1]
      if ($nx -ge 0 -and $ny -ge 0 -and $nx -lt $w -and $ny -lt $h) { $k = $g[$nx,$ny]
        if ($k -ne '' -and -not ($glow -contains $k)) { if ($hit -eq '') { $hit = $k }; if ($d[2]) { $shadow = $true } } } }
    if ($hit -ne '') { $o[$x,$y] = $(if ($shadow) { "O!:$hit" } else { "O:$hit" }) }
  } }
  return ,$o
}
function WColor($hex){ return [System.Drawing.Color]::FromArgb(255,[Convert]::ToInt32($hex.Substring(0,2),16),[Convert]::ToInt32($hex.Substring(2,2),16),[Convert]::ToInt32($hex.Substring(4,2),16)) }
function WMix($a,$b,$k){ return [System.Drawing.Color]::FromArgb(255,[int][Math]::Round($a.R+($b.R-$a.R)*$k),[int][Math]::Round($a.G+($b.G-$a.G)*$k),[int][Math]::Round($a.B+($b.B-$a.B)*$k)) }
# Grid -> 2x2 bitmap. $pal: key -> hex. $dark: the hex every rim sinks toward. A key the palette
# lacks throws, so a typo never ships as a hole.
# The rim takes the colour of the MATERIAL it touches, not of each tone: 'steelL', 'steel' and
# 'steelD' share one rim (the key with its tone suffix -- L, D, M, W, Hot, Lit -- cut off, when
# that key exists). One rim per tone tripled the colour count for nothing. $ol remaps a key's
# rim by hand: a pale highlight on a dark material (knapped obsidian's glassy edge) would
# otherwise give that material a rim lighter than its body.
function WRender($g,$pal,$dark,$ol=@{}){
  $w = $g.GetLength(0); $h = $g.GetLength(1); $bmp = New-Object System.Drawing.Bitmap ($w*2),($h*2)
  $dk = WColor $dark; $cache = @{}
  for ($y=0;$y -lt $h;$y++){ for ($x=0;$x -lt $w;$x++){ $k = $g[$x,$y]; if ($k -eq '') { continue }
    if (-not $cache.ContainsKey($k)) {
      if ($k.StartsWith('O:') -or $k.StartsWith('O!:')) {
        $src = $k.Substring($k.IndexOf(':') + 1)
        if ($ol.ContainsKey($src)) { $src = $ol[$src] } else { $base = $src -creplace '(L|D|M|W|Hot|Lit)$', ''; if ($base -ne $src -and $pal.ContainsKey($base)) { $src = $base } }
        if (-not $pal.ContainsKey($src)) { throw "no colour for '$src'" }
        $cache[$k] = WMix (WColor $pal[$src]) $dk $(if ($k.StartsWith('O!')) { 0.80 } else { 0.68 })
      } else { if (-not $pal.ContainsKey($k)) { throw "no colour for '$k'" }; $cache[$k] = WColor $pal[$k] }
    }
    $c = $cache[$k]; $bmp.SetPixel($x*2,$y*2,$c); $bmp.SetPixel($x*2+1,$y*2,$c); $bmp.SetPixel($x*2,$y*2+1,$c); $bmp.SetPixel($x*2+1,$y*2+1,$c) } }
  return $bmp
}
# Frames stacked top to bottom into one sheet (all the same size).
function WStack($frames){
  $fw = $frames[0].Width; $fh = $frames[0].Height
  $sheet = New-Object System.Drawing.Bitmap $fw,($fh * $frames.Count)
  $gr = [System.Drawing.Graphics]::FromImage($sheet); $gr.CompositingMode = 'SourceCopy'
  for ($i=0;$i -lt $frames.Count;$i++){ $gr.DrawImageUnscaled($frames[$i], 0, $i * $fh) }
  $gr.Dispose(); return $sheet
}
# Preview: frame 0 of every sheet at $zoom, then each sheet's frames side by side, on a dark ground.
function WPreview($entries,$path,$zoom=3){
  $cell = 0; foreach ($e in $entries) { $cell = [Math]::Max($cell, [Math]::Max($e.B.Width, $e.FH)) }
  $cell = $cell * $zoom + 8; $cols = 5; $fmax = 1; foreach ($e in $entries) { $fmax = [Math]::Max($fmax, $e.F) }
  $rows = $entries.Count
  $o = New-Object System.Drawing.Bitmap (($fmax + 1) * $cell + 150), ($rows * $cell)
  $gr = [System.Drawing.Graphics]::FromImage($o); $gr.Clear([System.Drawing.Color]::FromArgb(255,52,58,88)); $gr.InterpolationMode = 'NearestNeighbor'; $gr.PixelOffsetMode = 'Half'
  $font = New-Object System.Drawing.Font 'Segoe UI', 8
  for ($i=0;$i -lt $entries.Count;$i++){ $e = $entries[$i]; $y = $i * $cell
    $gr.DrawString($e.N, $font, [System.Drawing.Brushes]::White, 4, $y + $cell / 2 - 6)
    for ($f=0;$f -lt $e.F;$f++){ $src = New-Object System.Drawing.Rectangle 0, ($f * $e.FH), $e.B.Width, $e.FH; $dst = New-Object System.Drawing.Rectangle (150 + $f * $cell + 4), ($y + 4), ($e.B.Width * $zoom), ($e.FH * $zoom); $gr.DrawImage($e.B, $dst, $src, [System.Drawing.GraphicsUnit]::Pixel) }
    $src = New-Object System.Drawing.Rectangle 0, 0, $e.B.Width, $e.FH; $dst = New-Object System.Drawing.Rectangle (150 + $fmax * $cell + 4), ($y + 4), $e.B.Width, $e.FH; $gr.DrawImage($e.B, $dst, $src, [System.Drawing.GraphicsUnit]::Pixel)
  }
  $gr.Dispose(); $o.Save($path, [System.Drawing.Imaging.ImageFormat]::Png); $o.Dispose()
}

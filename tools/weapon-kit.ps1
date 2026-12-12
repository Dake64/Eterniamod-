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
        if ($k -ne '' -and -not ($glow -ccontains $k)) { if ($hit -eq '') { $hit = $k }; if ($d[2]) { $shadow = $true } } } }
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
# $rim: how far a rim sinks toward $dark on the lit side and on the shadow side (the swords use the
# two; the side-view guns one, since WShade already lights each part's top).
function WRender($g,$pal,$dark,$ol=@{},$rim=@(0.68,0.80)){
  $w = $g.GetLength(0); $h = $g.GetLength(1); $bmp = New-Object System.Drawing.Bitmap ($w*2),($h*2)
  # Case-sensitive: 'pL' (a pump's lit top) and 'pl' (plasma) are two colours.
  $dk = WColor $dark; $cache = New-Object 'System.Collections.Generic.Dictionary[string,System.Drawing.Color]' ([StringComparer]::Ordinal)
  for ($y=0;$y -lt $h;$y++){ for ($x=0;$x -lt $w;$x++){ $k = $g[$x,$y]; if ($k -eq '') { continue }
    if (-not $cache.ContainsKey($k)) {
      if ($k.StartsWith('O:') -or $k.StartsWith('O!:')) {
        $src = $k.Substring($k.IndexOf(':') + 1)
        if ($ol.ContainsKey($src)) { $src = $ol[$src] } else { $base = $src -creplace '(L|D|M|W|Hot|Lit)$', ''; if ($base -ne $src -and $pal.ContainsKey($base)) { $src = $base } }
        if (-not $pal.ContainsKey($src)) { throw "no colour for '$src'" }
        $cache[$k] = WMix (WColor $pal[$src]) $dk $(if ($k.StartsWith('O!')) { $rim[1] } else { $rim[0] })
      } else { if (-not $pal.ContainsKey($k)) { throw "no colour for '$k'" }; $cache[$k] = WColor $pal[$k] }
    }
    $c = $cache[$k]; $bmp.SetPixel($x*2,$y*2,$c); $bmp.SetPixel($x*2+1,$y*2,$c); $bmp.SetPixel($x*2,$y*2+1,$c); $bmp.SetPixel($x*2+1,$y*2+1,$c) } }
  return $bmp
}
# Near-twin colours become one: two tones $t or less apart on every channel read as one at 2x2 but
# count as two, and a gun of eight materials made ~35 colours where vanilla's guns use 9-17. Done
# over every frame of a sheet at once, so a colour maps the same way in each (nothing flickers);
# the most used colour of a near-identical group stands for the rest.
function WMerge($frames,$t){
  $count = @{}
  foreach ($b in $frames) { for ($y=0;$y -lt $b.Height;$y+=2){ for ($x=0;$x -lt $b.Width;$x+=2){ $c = $b.GetPixel($x,$y); if ($c.A -eq 0) { continue }; $k = $c.ToArgb(); if ($count.ContainsKey($k)) { $count[$k]++ } else { $count[$k] = 1 } } } }
  $order = @($count.Keys | Sort-Object @{ Expression = { -$count[$_] } }, @{ Expression = { $_ } })
  $reps = @(); $map = @{}
  foreach ($k in $order) { $c = [System.Drawing.Color]::FromArgb($k); $hit = $null
    foreach ($r in $reps) { if ([Math]::Max([Math]::Max([Math]::Abs($c.R - $r.R), [Math]::Abs($c.G - $r.G)), [Math]::Abs($c.B - $r.B)) -le $t) { $hit = $r; break } }
    if ($hit) { $map[$k] = $hit } else { $reps += $c } }
  foreach ($b in $frames) { for ($y=0;$y -lt $b.Height;$y++){ for ($x=0;$x -lt $b.Width;$x++){ $c = $b.GetPixel($x,$y); if ($c.A -eq 0) { continue }; $k = $c.ToArgb(); if ($map.ContainsKey($k)) { $b.SetPixel($x,$y,$map[$k]) } } } }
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

# ---- Side-view weapons (guns, bows, staves): drawn in MATERIALS, then shaded ----
# A side-view weapon lies flat, muzzle or head to the right. It is built from boxes, lines and
# discs in art coordinates (the grid keeps a $script:WPad border for the outline). Each cell holds
# a MATERIAL ('steel', 'wood'); WShade turns it into tones by the top light: the top row of every
# part is lit ('steelL'), its bottom row shaded ('steelD'), the inside plain -- so each part reads
# as its own lit piece. A '!key' is a fixed tone (a glow, a rivet, a glint) and is not shaded.
# WTones fills in the L/D tones a palette leaves out, hue-shifted (lights warm, shadows cool).
$script:WPad = 1
function WB($g,$x0,$y0,$x1,$y1,$m){ for ($y=$y0;$y -le $y1;$y++){ for ($x=$x0;$x -le $x1;$x++){ WPut $g ($x + $script:WPad) ($y + $script:WPad) $m } } }
function WP($g,$x,$y,$m){ WPut $g ($x + $script:WPad) ($y + $script:WPad) $m }
function WL($g,$x0,$y0,$x1,$y1,$m){ WLine $g ($x0 + $script:WPad) ($y0 + $script:WPad) ($x1 + $script:WPad) ($y1 + $script:WPad) $m }
# A disc or ring of radius r0..r1 round (cx, cy) in art coordinates (pixel centres tested). $m is a
# material, or a scriptblock (dx, dy, r) -> material ('' leaves the cell alone).
function WC($g,$cx,$cy,$r0,$r1,$m){
  $p = $script:WPad
  for ($y=0;$y -lt $g.GetLength(1);$y++){ for ($x=0;$x -lt $g.GetLength(0);$x++){
    $dx = $x - $p + 0.5 - $cx; $dy = $y - $p + 0.5 - $cy; $r = [Math]::Sqrt($dx*$dx + $dy*$dy)
    if ($r -ge $r0 -and $r -le $r1) { $k = $(if ($m -is [scriptblock]) { [string](& $m $dx $dy $r) } else { $m }); if ($k) { $g[$x,$y] = $k } } } }
}
function WShade($g){
  $w = $g.GetLength(0); $h = $g.GetLength(1); $o = $g.Clone()
  for ($y=0;$y -lt $h;$y++){ for ($x=0;$x -lt $w;$x++){ $m = $g[$x,$y]; if ($m -eq '') { continue }
    if ($m.StartsWith('!')) { $o[$x,$y] = $m.Substring(1); continue }
    $up = $(if ($y -gt 0) { $g[$x,($y-1)] } else { '' }); $dn = $(if ($y -lt $h - 1) { $g[$x,($y+1)] } else { '' })
    if ($up -cne $m) { $o[$x,$y] = $m + 'L' } elseif ($dn -cne $m) { $o[$x,$y] = $m + 'D' } else { $o[$x,$y] = $m }
  } }
  return ,$o
}
# Palette -> a case-sensitive dictionary with every key's L and D tone ('cL' and 'cl' must not
# meet: a PowerShell hashtable would treat them as one key).
function WTones($pal,$lk=0.34,$dk=0.36){
  $d = New-Object 'System.Collections.Generic.Dictionary[string,string]' ([StringComparer]::Ordinal)
  foreach ($k in $pal.Keys) { $d[$k] = $pal[$k] }
  $warm = WColor 'FFF4E0'; $cool = WColor '1A1834'
  foreach ($k in @($pal.Keys)) {
    $c = WColor $pal[$k]
    if (-not $d.ContainsKey($k + 'L')) { $l = WMix $c $warm $lk; $d[$k + 'L'] = '{0:X2}{1:X2}{2:X2}' -f $l.R, $l.G, $l.B }
    if (-not $d.ContainsKey($k + 'D')) { $s = WMix $c $cool $dk; $d[$k + 'D'] = '{0:X2}{1:X2}{2:X2}' -f $s.R, $s.G, $s.B }
  }
  return ,$d
}
function WCopyPal($d){ return ,(New-Object 'System.Collections.Generic.Dictionary[string,string]' ($d, [StringComparer]::Ordinal)) }

# ---- Diagonal-held weapons (staves, sceptres, wands, tomes, orbs): moved here from gen_magic.ps1
# on 2026-12-12 so the Summoner's weapons share them. Art coordinates; WP adds the outline pad.
# Parameter names carry a prefix because a design's scriptblock runs inside them and would see
# their variables (PowerShell scopes by call).

# A shaft on the 45-degree diagonal from its butt (x0, y0), $len steps up-right, $th 1 or 2 wide:
# the upper-left pixel lit ('mL'), the lower-right one shaded ('mD'); one pixel wide, plain.
function MShaft($g, $msX, $msY, $msLen, $msTh, $msM) {
  for ($msI = 0; $msI -lt $msLen; $msI++) {
    if ($msTh -eq 1) { WP $g ($msX + $msI) ($msY - $msI) ('!' + $msM) }
    else { WP $g ($msX + $msI) ($msY - $msI) ('!' + $msM + 'L'); WP $g ($msX + $msI + 1) ($msY - $msI) ('!' + $msM + 'D') }
  }
}
# A staff: the shaft, with a band of $band at each step in $bands.
function MStaff($g, $mtX, $mtY, $mtLen, $mtM, $mtBand, $mtBands) {
  MShaft $g $mtX $mtY $mtLen 2 $mtM
  foreach ($mtK in $mtBands) { MShaft $g ($mtX + $mtK) ($mtY - $mtK) 1 2 $mtBand }
}
# A diamond round pixel (cx, cy): u = dx - dy runs along the up-right edges, v = dx + dy along the
# down-right ones; inside when |u| <= A and |v| <= B. $fn: a key, or a scriptblock (u, v) -> key.
function MDia($g, $mdCx, $mdCy, $mdA, $mdB, $mdFn) {
  $mdR = $mdA + $mdB
  for ($mdY = -$mdR; $mdY -le $mdR; $mdY++) { for ($mdX = -$mdR; $mdX -le $mdR; $mdX++) {
    $mdU = $mdX - $mdY; $mdV = $mdX + $mdY
    if ([Math]::Abs($mdU) -le $mdA -and [Math]::Abs($mdV) -le $mdB) {
      $mdK = $(if ($mdFn -is [scriptblock]) { [string](& $mdFn $mdU $mdV) } else { $mdFn })
      if ($mdK) { WP $g ($mdCx + $mdX) ($mdCy + $mdY) $mdK }
    }
  } }
}
# A closed tome as vanilla draws one: the diamond cover over the page block (paper, then its
# shadow, showing as two rows along the lower edges) over the back cover. The cover's outer
# lattice line is its trim (one pixel, a 45-degree step like vanilla's): lit on the upper-left
# edge, shaded on the lower-right one. (Two lines of trim left the cover a small diamond in a
# frame, 2026-12-12.)
function MBook($g, $mbCx, $mbCy, $mbA, $mbB, $mbCover, $mbTrim) {
  MDia $g $mbCx ($mbCy + 3) $mbA $mbB ('!' + $mbCover + 'D')
  MDia $g $mbCx ($mbCy + 2) $mbA $mbB '!pgS'
  MDia $g $mbCx ($mbCy + 1) $mbA $mbB '!pg'
  MDia $g $mbCx $mbCy $mbA $mbB { param($u, $v) if ($v -le -$mbB) { '!' + $mbTrim + 'L' } elseif ($v -ge $mbB) { '!' + $mbTrim + 'D' } elseif ([Math]::Abs($u) -ge $mbA) { '!' + $mbTrim } else { '!' + $mbCover } }
}
# A pointed shard (a long rhombus) round (cx, cy) along the 45-degree axis: |u|/A + |v|/B <= 1,
# its upper-left face lit, its lower-right face shaded.
function MShard($g, $msCx, $msCy, $msA, $msB, $msM) {
  MDia $g $msCx $msCy $msA $msB { param($u, $v) if ([Math]::Abs($u) / $msA + [Math]::Abs($v) / $msB -gt 1.0001) { '' } elseif ($v -lt 0) { '!' + $msM + 'L' } elseif ($v -gt 0) { '!' + $msM + 'D' } else { '!' + $msM } }
}
# Claws gripping an orb: one short tine per angle, from radius r0 out to r1.
function MClaws($g, $mwCx, $mwCy, $mwR0, $mwR1, $mwAngles, $mwK) {
  foreach ($mwA in $mwAngles) { $mwP = MAt $mwCx $mwCy $mwR0 $mwA; $mwQ = MAt $mwCx $mwCy $mwR1 $mwA; WL $g $mwP[0] $mwP[1] $mwQ[0] $mwQ[1] $mwK }
}
# A cut gem or a glass ball: a disc lit on its upper-left, shaded round its lower-right rim.
function MGem($g, $mgCx, $mgCy, $mgR, $mgM) {
  WC $g $mgCx $mgCy 0 $mgR { param($dx, $dy, $r) if (($dx + $dy) -gt 0.35 * $mgR -and $r -gt $mgR - 1.1) { '!' + $mgM + 'D' } elseif (($dx + $dy) -lt -0.5 * $mgR) { '!' + $mgM + 'L' } else { '!' + $mgM } }
}
# Rows of characters from (x0, y0); '.' leaves the pixel alone. $map: char -> key (a PowerShell
# hashtable: 'a' and 'A' are one key).
function MStamp($g, $mpX, $mpY, $mpRows, $mpMap) {
  for ($mpR = 0; $mpR -lt $mpRows.Count; $mpR++) { $mpRow = $mpRows[$mpR]; for ($mpC = 0; $mpC -lt $mpRow.Length; $mpC++) { $mpCh = [string]$mpRow[$mpC]; if ($mpCh -ne '.') { WP $g ($mpX + $mpC) ($mpY + $mpR) $mpMap[$mpCh] } } }
}
# The pixel at radius r, angle a (radians; y grows down) from the point (cx, cy).
function MAt($maCx, $maCy, $maR, $maA) { return @([int][Math]::Floor($maCx + $maR * [Math]::Cos($maA)), [int][Math]::Floor($maCy + $maR * [Math]::Sin($maA))) }
function MPol($g, $mlCx, $mlCy, $mlR, $mlA, $mlK) { $mlP = MAt $mlCx $mlCy $mlR $mlA; WP $g $mlP[0] $mlP[1] $mlK }
# The part of a ring r0..r1 round (cx, cy) whose angle lies between a0 and a1 (radians, y down:
# 0 = right, pi/2 = down, pi = left; a0 < a1, both may pass 2*pi). $k: a key, or a scriptblock
# (dx, dy, r) -> key, as WC's.
function MArc($g, $mcCx, $mcCy, $mcR0, $mcR1, $mcA0, $mcA1, $mcK) {
  WC $g $mcCx $mcCy $mcR0 $mcR1 { param($dx, $dy, $r) $an = [Math]::Atan2($dy, $dx); while ($an -lt $mcA0) { $an += 2 * [Math]::PI }
    if ($an -gt $mcA1) { '' } elseif ($mcK -is [scriptblock]) { & $mcK $dx $dy $r } else { $mcK } }
}

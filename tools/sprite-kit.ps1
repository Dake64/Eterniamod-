# tools/sprite-kit.ps1 -- the shared drawing kit behind gen_summons.ps1 and gen_whips.ps1.
#
# Everything is drawn at ART resolution on a grid of palette KEYS, then Finish() turns the
# grid into a texture the way the vanilla sprites are built (measured off decoded vanilla
# XNBs, see docs/decision-log.md "2x2"): a 1-pixel dark rim around every shape, a lit tone
# where a shape faces up/left, a shaded tone where it faces down/right, and every art pixel
# written as a 2x2 block. Frames stack vertically, which is what Main.projFrames expects.
#
# Palette entries are either a fixed hex colour ('F0B030' -- eyes, glows, teeth) or a
# three-tone hashtable @{m='..';l='..';s='..'} (mid / lit / shade) that Finish() shades.
# Keys must differ case-insensitively: PowerShell hashtables do not tell 'b' from 'B'.
#
# Dot-source it:  . (Join-Path $PSScriptRoot "sprite-kit.ps1")

Add-Type -AssemblyName System.Drawing

function C($hex){ [System.Drawing.Color]::FromArgb(255,[Convert]::ToInt32($hex.Substring(0,2),16),[Convert]::ToInt32($hex.Substring(2,2),16),[Convert]::ToInt32($hex.Substring(4,2),16)) }
function Mix($a,$b,$k){ [System.Drawing.Color]::FromArgb(255,[int][Math]::Round($a.R+($b.R-$a.R)*$k),[int][Math]::Round($a.G+($b.G-$a.G)*$k),[int][Math]::Round($a.B+($b.B-$a.B)*$k)) }
function Hex($col){ '{0:X2}{1:X2}{2:X2}' -f $col.R,$col.G,$col.B }
# A three-tone family from one mid colour: lit toward white, shade toward black.
function Tone($mid,$litK=0.32,$shK=0.38){ $m = C $mid; return @{ m=$mid; l=(Hex (Mix $m ([System.Drawing.Color]::White) $litK)); s=(Hex (Mix $m ([System.Drawing.Color]::Black) $shK)) } }

function NewGrid($w,$h){ $g = New-Object 'string[,]' $w,$h; for ($y=0;$y -lt $h;$y++){ for ($x=0;$x -lt $w;$x++){ $g[$x,$y]='' } }; return ,$g }
function GW($g){ $g.GetLength(0) }
function GH($g){ $g.GetLength(1) }
function Px($g,$x,$y,$k){ $x=[int][Math]::Floor($x); $y=[int][Math]::Floor($y); if ($x -ge 0 -and $y -ge 0 -and $x -lt $g.GetLength(0) -and $y -lt $g.GetLength(1)) { $g[$x,$y]=$k } }
function At($g,$x,$y){ if ($x -ge 0 -and $y -ge 0 -and $x -lt $g.GetLength(0) -and $y -lt $g.GetLength(1)) { return $g[$x,$y] }; return '' }

# Filled ellipse; centre and radii in art pixels (fractions allowed). Tests pixel centres.
function Ellipse($g,$cx,$cy,$rx,$ry,$k){
  if ($rx -le 0 -or $ry -le 0) { return }
  $x0=[Math]::Floor($cx-$rx); $x1=[Math]::Ceiling($cx+$rx); $y0=[Math]::Floor($cy-$ry); $y1=[Math]::Ceiling($cy+$ry)
  for ($y=$y0;$y -le $y1;$y++){ for ($x=$x0;$x -le $x1;$x++){
    $dx=($x+0.5-$cx)/$rx; $dy=($y+0.5-$cy)/$ry
    if ($dx*$dx+$dy*$dy -le 1.0) { Px $g $x $y $k }
  } }
}
# Even-odd polygon; $pts is a flat list x0,y0,x1,y1,...
function Poly($g,$pts,$k){
  $n=[int]($pts.Count/2); $xs=@(); $ys=@()
  for ($i=0;$i -lt $n;$i++){ $xs+=[double]$pts[2*$i]; $ys+=[double]$pts[2*$i+1] }
  $x0=[Math]::Floor(($xs | Measure-Object -Minimum).Minimum); $x1=[Math]::Ceiling(($xs | Measure-Object -Maximum).Maximum)
  $y0=[Math]::Floor(($ys | Measure-Object -Minimum).Minimum); $y1=[Math]::Ceiling(($ys | Measure-Object -Maximum).Maximum)
  for ($y=$y0;$y -le $y1;$y++){ for ($x=$x0;$x -le $x1;$x++){
    $px=$x+0.5; $py=$y+0.5; $inside=$false; $j=$n-1
    for ($i=0;$i -lt $n;$i++){
      if ((($ys[$i] -gt $py) -ne ($ys[$j] -gt $py)) -and ($px -lt ($xs[$j]-$xs[$i])*($py-$ys[$i])/($ys[$j]-$ys[$i])+$xs[$i])) { $inside = -not $inside }
      $j=$i
    }
    if ($inside) { Px $g $x $y $k }
  } }
}
# Thick segment (a capsule): every pixel whose centre is within th/2 of the segment.
function Seg($g,$x0,$y0,$x1,$y1,$th,$k){
  $r=$th/2.0
  $bx0=[Math]::Floor([Math]::Min($x0,$x1)-$r); $bx1=[Math]::Ceiling([Math]::Max($x0,$x1)+$r)
  $by0=[Math]::Floor([Math]::Min($y0,$y1)-$r); $by1=[Math]::Ceiling([Math]::Max($y0,$y1)+$r)
  $vx=$x1-$x0; $vy=$y1-$y0; $L2=$vx*$vx+$vy*$vy
  for ($y=$by0;$y -le $by1;$y++){ for ($x=$bx0;$x -le $bx1;$x++){
    $px=$x+0.5; $py=$y+0.5
    $t = if ($L2 -le 0) { 0 } else { [Math]::Max(0.0,[Math]::Min(1.0,(($px-$x0)*$vx+($py-$y0)*$vy)/$L2)) }
    $cx=$x0+$t*$vx; $cy=$y0+$t*$vy
    if ((($px-$cx)*($px-$cx)+($py-$cy)*($py-$cy)) -le $r*$r) { Px $g $x $y $k }
  } }
}
function Box($g,$x0,$y0,$x1,$y1,$k){ for ($y=[Math]::Floor($y0);$y -le [Math]::Floor($y1);$y++){ for ($x=[Math]::Floor($x0);$x -le [Math]::Floor($x1);$x++){ Px $g $x $y $k } } }
# The coiled whip of the item icons (gen_items.ps1's Shp-WhipCoil, gen_whips.ps1's promotion
# icons), one silhouette for all of them: vanilla's -- the cord leaves a handle at the
# bottom-left, drops into a U and climbs the right side to a tip curled back over the top. The
# centre line of the cord on a 20x20 art grid, scaled by $sx/$sy. (2026-12-04; they were rings.)
function WhipCoilPath($sx=1.0,$sy=1.0){
  $path = @(@(6.6,13.4),@(8.4,11.8),@(9.9,12.6),@(10.8,14.8),@(12.4,16.4),@(14.4,16.0),@(15.8,13.8),@(16.4,10.6),@(16.2,7.0),@(15.0,4.0),@(13.0,2.6),@(11.2,3.0),@(10.2,4.8))
  $pts = @(); foreach ($p in $path) { $pts += ,@(($p[0]*$sx),($p[1]*$sy)) }
  return ,$pts
}
# Points every $step art pixels along a polyline, each as @(x, y, nx, ny): (nx, ny) is the unit
# vector pointing away from $mid -- out of the loop, where thorns and tufts go.
function PathMarks($pts,$step,$mid){
  $marks = @(); $acc = 0.0
  for ($i=0; $i -lt $pts.Count-1; $i++) {
    $ax=$pts[$i][0]; $ay=$pts[$i][1]; $bx=$pts[$i+1][0]; $by=$pts[$i+1][1]; $L=[Math]::Sqrt(($bx-$ax)*($bx-$ax)+($by-$ay)*($by-$ay))
    $t = $step - $acc
    while ($t -le $L) { $x=$ax+($bx-$ax)*$t/$L; $y=$ay+($by-$ay)*$t/$L; $nx=$x-$mid[0]; $ny=$y-$mid[1]; $nl=[Math]::Max(0.01,[Math]::Sqrt($nx*$nx+$ny*$ny)); $marks += ,@($x,$y,($nx/$nl),($ny/$nl)); $t += $step }
    $acc = $L - ($t - $step)
  }
  return ,$marks
}
# Mirror the grid left<->right (drawn facing right, wanted facing left)
function FlipX($g){ $w=GW $g; $h=GH $g; $o=NewGrid $w $h; for ($y=0;$y -lt $h;$y++){ for ($x=0;$x -lt $w;$x++){ $o[($w-1-$x),$y]=$g[$x,$y] } }; return ,$o }

# Grid -> 2x2 texture. $pal: key -> hex or @{m;l;s}; $outline: hex of the rim; $noRim: keys
# that never get a rim and never shade (glows, energy, light). A pixel is rim when a
# 4-neighbour is empty. Inside, a pixel whose up or left neighbour is rim is lit; whose down
# or right neighbour is rim is shaded; both or neither is the mid tone.
function Finish($g,$pal,$outline,$noRim=@()){
  $w=GW $g; $h=GH $g
  $rim = New-Object 'bool[,]' $w,$h
  for ($y=0;$y -lt $h;$y++){ for ($x=0;$x -lt $w;$x++){
    $k=$g[$x,$y]; if ($k -eq '') { continue }
    if ($noRim -contains $k) { continue }
    $rim[$x,$y] = ((At $g ($x-1) $y) -eq '') -or ((At $g ($x+1) $y) -eq '') -or ((At $g $x ($y-1)) -eq '') -or ((At $g $x ($y+1)) -eq '')
  } }
  # THE LIGHT (2026-09-17, owner: "no podemos hacer algo para mejorar los sprites?"). The old
  # model was three tones decided by touching an edge: lit if a pixel touched the up/left rim,
  # shaded if it touched the down/right rim, mid everywhere else -- so every interior was one
  # flat colour and every sprite read as a sticker. Now a pixel's tone is its DISTANCE to the
  # lit edge and to the shadow edge: a warm highlight one step in from the light, the lit tone
  # two steps in, the mid, the shade two steps from the dark side, a cool deep shade one step
  # from it. The second bands only appear where the form is thick enough to hold them (five
  # pixels), so thin parts keep the three tones that read at that size. Highlights lean warm
  # and deep shadows lean cool, the way painted pixel art does; and the rim on the lit side is
  # a shade lighter than the rim in shadow, so the outline belongs to the form instead of
  # being drawn around it.
  $warm = C 'FFF2C8'; $cool = C '181028'
  $toneCache = @{}
  function ToneOf($entry,$t){
    $key = "$($entry.m)|$t"
    if ($toneCache.ContainsKey($key)) { return $toneCache[$key] }
    $col = switch ($t) {
      'h' { Mix (C $entry.l) $warm 0.30 }
      'l' { C $entry.l }
      's' { C $entry.s }
      'd' { Mix (C $entry.s) $cool 0.35 }
      default { C $entry.m }
    }
    $toneCache[$key] = $col; return $col
  }
  function Reach([int]$x,[int]$y,[int]$dx,[int]$dy){
    # steps until the rim or the outside in one direction (1 = right next to it), at most 12
    for ($k=1;$k -le 12;$k++){ $xx=$x+$dx*$k; $yy=$y+$dy*$k
      if ($xx -lt 0 -or $yy -lt 0 -or $xx -ge $w -or $yy -ge $h) { return $k }
      if ($g[$xx,$yy] -eq '' -or $rim[$xx,$yy]) { return $k }
    }
    return 13
  }
  $darker = @{ h='l'; l='m'; m='s'; s='d'; d='d' }
  $bmp = New-Object System.Drawing.Bitmap ($w*2),($h*2)
  $oc = C $outline
  for ($y=0;$y -lt $h;$y++){ for ($x=0;$x -lt $w;$x++){
    $k=$g[$x,$y]; if ($k -eq '') { continue }
    if (-not $pal.ContainsKey($k)) { throw "palette has no key '$k'" }
    $entry=$pal[$k]
    if ($rim[$x,$y]) {
      # the rim: darkest where it faces the shadow, a shade lighter where it faces the light
      $litSide = (((At $g $x ($y-1)) -eq '') -or ((At $g ($x-1) $y) -eq '')) -and -not (((At $g $x ($y+1)) -eq '') -or ((At $g ($x+1) $y) -eq ''))
      $col = if ($litSide -and -not ($entry -is [string])) { Mix $oc (C $entry.m) 0.28 } else { $oc }
    }
    elseif ($entry -is [string]) { $col = C $entry }
    else {
      $up = Reach $x $y 0 (-1); $lf = Reach $x $y (-1) 0; $dn = Reach $x $y 0 1; $rt = Reach $x $y 1 0
      $dLit = [Math]::Min($up, $lf)
      $dShd = [Math]::Min($dn, $rt)
      # where the pixel sits between the light and the dark edge of its form (0 = at the light),
      # measured along the diagonal the light comes from, so the bands run at 45 degrees like a
      # top-left light would paint them, instead of in L-shaped steps
      $aLit = ($up + $lf) / 2.0; $aShd = ($dn + $rt) / 2.0
      $t = $aLit / ($aLit + $aShd)
      $tone =
        if ($dLit -eq 1 -and $dShd -gt 1) { 'h' }
        elseif ($dShd -eq 1 -and $dLit -gt 1) { 'd' }
        elseif ($dLit + $dShd -le 4) { 'm' }                 # too thin for bands
        elseif ($t -lt 0.38) { 'l' }
        elseif ($t -gt 0.66) { 's' }
        else { 'm' }
      # contact shadow: a part sitting under another part (a different toned key above or to
      # its left) is a step darker along that seam, the way a plate shades the plate below it
      $upK = At $g $x ($y-1); $lfK = At $g ($x-1) $y
      if (($upK -ne '' -and $upK -ne $k -and -not $rim[$x,($y-1)] -and -not ($pal[$upK] -is [string])) -or
          ($lfK -ne '' -and $lfK -ne $k -and -not $rim[($x-1),$y] -and -not ($pal[$lfK] -is [string]))) { $tone = $darker[$tone] }
      $col = ToneOf $entry $tone
    }
    $bmp.SetPixel($x*2,$y*2,$col); $bmp.SetPixel($x*2+1,$y*2,$col); $bmp.SetPixel($x*2,$y*2+1,$col); $bmp.SetPixel($x*2+1,$y*2+1,$col)
  } }
  return $bmp
}
# Frames stacked top to bottom into one sheet (all the same size).
function Stack($frames){
  $w=$frames[0].Width; $h=$frames[0].Height
  $sheet = New-Object System.Drawing.Bitmap $w,($h*$frames.Count)
  $gr=[System.Drawing.Graphics]::FromImage($sheet); $gr.CompositingMode=[System.Drawing.Drawing2D.CompositingMode]::SourceCopy
  for ($i=0;$i -lt $frames.Count;$i++){ $gr.DrawImageUnscaled($frames[$i],0,$i*$h) }
  $gr.Dispose(); return $sheet
}
function SavePng($bmp,$path){ $bmp.Save($path,[System.Drawing.Imaging.ImageFormat]::Png) }

# Preview: every sheet's frames side by side at 3x on a dark ground.
function Montage($entries,$path,$zoom=3,$cols=4){
  $cellW = 0; $cellH = 0
  foreach ($e in $entries) { $fw=$e.B.Width*$zoom; $fh=[int]($e.B.Height/$e.F)*$zoom; $cellW=[Math]::Max($cellW,$fw*$e.F+($e.F-1)*4+8); $cellH=[Math]::Max($cellH,$fh+22) }
  $rows=[Math]::Ceiling($entries.Count/$cols)
  $m = New-Object System.Drawing.Bitmap ([int]($cellW*$cols)),([int]($cellH*$rows))
  $gr=[System.Drawing.Graphics]::FromImage($m); $gr.InterpolationMode=[System.Drawing.Drawing2D.InterpolationMode]::NearestNeighbor; $gr.PixelOffsetMode=[System.Drawing.Drawing2D.PixelOffsetMode]::Half
  $gr.Clear([System.Drawing.Color]::FromArgb(255,58,62,96))
  $font = New-Object System.Drawing.Font 'Arial',9
  for ($i=0;$i -lt $entries.Count;$i++){
    $e=$entries[$i]; $cx=($i % $cols)*$cellW+4; $cy=[Math]::Floor($i/$cols)*$cellH
    $gr.DrawString($e.N,$font,[System.Drawing.Brushes]::White,$cx,$cy)
    $fh=[int]($e.B.Height/$e.F)
    for ($f=0;$f -lt $e.F;$f++){
      $src = New-Object System.Drawing.Rectangle 0,($f*$fh),$e.B.Width,$fh
      $dst = New-Object System.Drawing.Rectangle ([int]($cx+$f*($e.B.Width*$zoom+4))),([int]($cy+18)),($e.B.Width*$zoom),($fh*$zoom)
      $gr.DrawImage($e.B,$dst,$src,[System.Drawing.GraphicsUnit]::Pixel)
    }
  }
  $gr.Dispose(); $m.Save($path,[System.Drawing.Imaging.ImageFormat]::Png); $m.Dispose()
}

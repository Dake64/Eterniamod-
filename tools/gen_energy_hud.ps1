$ErrorActionPreference="Stop"
. (Join-Path $PSScriptRoot "sprite-kit.ps1")

# tools/gen_energy_hud.ps1 -- the Cursed Energy where the mana was (2026-09-30).
#
# The owner: "me gustaria que el primer nodo del arbol de pasivas te desbloquie la energia maldita
# (tu mana cambia de color a un color morado de corrupcion, y en vez de estrellas con gotas)".
# Once Dark Ritual turns a Mage's mana into Cursed Energy, CursedEnergyOverlay draws these over
# the three vanilla resource displays, texture for texture:
#
#   Classic     Drop.png           22x24  the star of the column, a drop with its own dark rim
#   Fancy       DropFill.png       22x24  the fill that sits in a panel's window (no dark rim:
#                                         the window is its edge); scaled by the game when partial
#               PanelTop.png       30x26  the column's panels: a gold plate with a DROP-shaped
#               PanelMiddle.png    30x22  window per slot (the vanilla window is a star). Top and
#               PanelBottom.png    30x28  bottom carry the caps; Single is one drop alone.
#               PanelSingle.png    30x32
#   Bars        BarFill.png        12x12  one segment of the bar, purple
#               BarMiddle.png      12x24  the bar's body: the rails and a purple-dark inside
#               BarEnd.png         46x40  the end piece: a drop-shaped gold medallion (vanilla's
#                                         holds a star)
#
# Every texture is the SIZE of the one it replaces, because the game places them by the vanilla
# frame (origin, source, stacking by height), and the overlay only swaps the texture. The layout
# numbers below were measured off the decoded vanilla sheets (sizes; where a fill sits in its
# slot; where the bar's rails run); none of Re-Logic's pixels are copied. All 2x2.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_energy_hud.ps1

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)
$out = Join-Path $repoRoot "Content\UI\CursedEnergy"
New-Item -ItemType Directory -Force $out | Out-Null

# --- The palette: the Cursed Mage's purples (CursedCorruption: Corruption 170,90,210; Energy
# 205,140,255) and a gold that sits beside vanilla's hearts. -----------------------------------
$purple  = Tone 'A458DC' 0.42 0.42
$shine   = 'F6E8FF'
$rimDrop = '1C0A2E'      # the Classic drop's outline
$rimFill = '3E1A5C'      # the Fancy fill's edge: the window's own colour, one step lit
$hole    = '1A0B28'      # an empty window
$holeRim = '2C1244'      # the window's inner edge
$gold    = Tone 'B8963E' 0.36 0.42
$goldRim = '2E2416'      # the plate's outline
$engrave = '5A4520'      # the plate engraved around each window

# A drop: a round belly of radius $r whose bottom sits on $bottom, and a tip straight up at $top,
# its two sides the tangents from the tip to the belly (a ball with a cone on it reads as an
# onion; the tangents make it a drop). Art pixels, fractions allowed.
function Drop($g,$cx,$top,$bottom,$r,$k){
  $cy = $bottom - $r
  $d = $cy - $top
  Ellipse $g $cx $cy $r $r $k
  if ($d -le $r) { return }
  $tx = $r * [Math]::Sqrt(1 - ($r / $d) * ($r / $d))
  $ty = $cy - $r * $r / $d
  Poly $g @($cx,$top, ($cx + $tx),$ty, ($cx - $tx),$ty) $k
}

# The pixels of one grid that hold key $k, as "x,y" strings.
function MaskOf($g,$k){ $m=@{}; for ($y=0;$y -lt (GH $g);$y++){ for ($x=0;$x -lt (GW $g);$x++){ if ($g[$x,$y] -eq $k) { $m["$x,$y"]=$true } } }; return $m }

# Crops rows [$y0, $y0+$rows) of a 2x bitmap made by Finish (rows in ART pixels).
function CropRows($bmp,$y0,$rows){
  $o = New-Object System.Drawing.Bitmap $bmp.Width,($rows*2)
  $gr=[System.Drawing.Graphics]::FromImage($o); $gr.CompositingMode=[System.Drawing.Drawing2D.CompositingMode]::SourceCopy
  $src = New-Object System.Drawing.Rectangle 0,($y0*2),$bmp.Width,($rows*2)
  $gr.DrawImage($bmp,(New-Object System.Drawing.Rectangle 0,0,$bmp.Width,($rows*2)),$src,[System.Drawing.GraphicsUnit]::Pixel)
  $gr.Dispose(); return $o
}

# Fixed colours straight onto a 2x bitmap (no rim, no tone): for the flat pieces of the bar.
function PaintRows($w,$rows){
  $h=$rows.Count; $bmp = New-Object System.Drawing.Bitmap ($w*2),($h*2)
  for ($y=0;$y -lt $h;$y++){ for ($x=0;$x -lt $w;$x++){
    $hex = $rows[$y][$x]; if (-not $hex) { continue }
    $col = C $hex
    $bmp.SetPixel($x*2,$y*2,$col); $bmp.SetPixel($x*2+1,$y*2,$col); $bmp.SetPixel($x*2,$y*2+1,$col); $bmp.SetPixel($x*2+1,$y*2+1,$col)
  } }
  return $bmp
}

$made=@()
function Save($bmp,$name){ SavePng $bmp (Join-Path $out ($name + ".png")); $script:made += @{N=$name;B=$bmp;F=1}; Write-Host ("  {0,-14} {1}x{2}" -f $name,$bmp.Width,$bmp.Height) }

# =====================================================================================
# CLASSIC: one drop per 20 mana, the size of the vanilla star (11x12 art), its own dark rim.
# =====================================================================================
$g = NewGrid 11 12
Drop $g 5.5 0 12 4.4 'drop'
Px $g 3 6 'shine'; Px $g 3 7 'shine'; Px $g 4 5 'shine'
Save (Finish $g @{ drop=$purple; shine=$shine } $rimDrop @('shine')) 'Drop'

# =====================================================================================
# FANCY: the fill (a slightly smaller drop, rows 1-10 of its 11x12 frame, so a slot of 11 rows
# keeps one row of gold between two drops) and the panels whose windows it fills.
# The game centres the fill on (15, 16 + 22 i) px from the column's top: in a Middle panel its
# frame's top is the panel's top; in the Top and Single panels it is two art rows down (their cap).
# =====================================================================================
$fill = NewGrid 11 12
Drop $fill 5.5 1 11 4.0 'drop'
$window = MaskOf $fill 'drop'
Px $fill 3 6 'shine'; Px $fill 3 7 'shine'; Px $fill 4 5 'shine'
Save (Finish $fill @{ drop=$purple; shine=$shine } $rimFill @('shine')) 'DropFill'

# A panel stack on one grid: $slots drop windows starting $capTop rows down, $capBottom rows of
# cap under the last. The caps round the column off; the plate is engraved around each window.
function PanelStack($slots,$capTop,$capBottom){
  $h = $capTop + 11 * $slots + $capBottom
  $g = NewGrid 15 $h
  Box $g 0 $capTop 14 ($capTop + 11 * $slots - 1) 'plate'
  if ($capTop -gt 0) { Box $g 5 0 9 0 'plate'; Box $g 2 1 12 1 'plate' }
  if ($capBottom -gt 0) { $b = $capTop + 11 * $slots; Box $g 0 $b 14 $b 'plate'; Box $g 1 ($b+1) 13 ($b+1) 'plate'; Box $g 4 ($b+2) 10 ($b+2) 'plate' }
  for ($s=0;$s -lt $slots;$s++){
    $dy = $capTop + 11 * $s
    foreach ($key in $window.Keys) { $p = $key.Split(','); $x=[int]$p[0]+2; $y=[int]$p[1]+$dy; $g[$x,$y]='hole' }
  }
  # the window's own edge, and the plate engraved around it
  $edge=@(); $eng=@()
  for ($y=0;$y -lt $h;$y++){ for ($x=0;$x -lt 15;$x++){
    $n4 = @((At $g ($x-1) $y),(At $g ($x+1) $y),(At $g $x ($y-1)),(At $g $x ($y+1)))
    if ($g[$x,$y] -eq 'hole' -and ($n4 -contains 'plate')) { $edge += ,@($x,$y) }
    if ($g[$x,$y] -eq 'plate' -and ($n4 -contains 'hole')) { $eng += ,@($x,$y) }
  } }
  foreach ($p in $edge) { $g[$p[0],$p[1]]='holeRim' }
  foreach ($p in $eng) { $g[$p[0],$p[1]]='engrave' }
  return ,$g
}
$panelPal = @{ plate=$gold; hole=$hole; holeRim=$holeRim; engrave=$engrave }
$noRim = @('hole','holeRim','engrave')

# Rendered with neighbours and cropped, so no seam between two panels gets an outline.
$stack = Finish (PanelStack 3 2 0) $panelPal $goldRim $noRim
Save (CropRows $stack 0 13) 'PanelTop'
Save (CropRows $stack 13 11) 'PanelMiddle'
$stack = Finish (PanelStack 2 0 3) $panelPal $goldRim $noRim
Save (CropRows $stack 11 14) 'PanelBottom'
Save (Finish (PanelStack 1 2 3) $panelPal $goldRim $noRim) 'PanelSingle'

# =====================================================================================
# BARS: a segment, the body, and the end piece. The body's rails run on rows 0-2 and 9-11 (the
# vanilla left cap, which stays, meets them there); the end piece is drawn 8 art px left and 3 up
# from its slot, so its column 8 is where the bar stops and its rows 3-14 are the bar's.
# =====================================================================================
$D = 'C890F4'; $M = '9A4ED6'; $S = '6A2C9E'; $Q = '8A42C4'; $X = '4A1C72'
Save (PaintRows 6 @(
  @($D,$D,$D,$D,$D,$Q),
  @($M,$M,$M,$M,$M,$Q),
  @($M,$M,$M,$M,$M,$Q),
  @($M,$M,$M,$M,$M,$Q),
  @($M,$M,$M,$M,$M,$Q),
  @($S,$S,$S,$S,$S,$X))) 'BarFill'

$r0='54481E'; $r1='B9973B'; $b0='2F261F'; $b1='8C6F2A'; $in='1C0C2C'; $ie='34164E'
Save (PaintRows 6 @(
  @($r0,$r0,$r0,$r0,$r0,$r0), @($r1,$r1,$r1,$r1,$r1,$r1), @($r0,$r0,$r0,$r0,$r0,$r0),
  @($ie,$ie,$ie,$ie,$ie,$ie),
  @($in,$in,$in,$in,$in,$ie), @($in,$in,$in,$in,$in,$ie), @($in,$in,$in,$in,$in,$ie), @($in,$in,$in,$in,$in,$ie), @($in,$in,$in,$in,$in,$ie),
  @($b0,$b0,$b0,$b0,$b0,$b0), @($b1,$b1,$b1,$b1,$b1,$b1), @($b0,$b0,$b0,$b0,$b0,$b0))) 'BarMiddle'

# The end piece: the rails run on past the bar's last column into a gold DROP standing over the
# bar's end, a purple drop inside it; a dark line on column 8 closes the bar.
$g = NewGrid 23 20
Box $g 8 3 16 3 'r0'; Box $g 8 4 16 4 'r1'; Box $g 8 5 16 5 'r0'
Box $g 8 12 13 12 'b0'; Box $g 8 13 13 13 'b1'; Box $g 8 14 13 14 'b0'
Box $g 8 6 8 11 'b0'
Box $g 9 6 13 11 'inside'
Drop $g 16 0 20 6.3 'frame'
Drop $g 16 3.2 17.6 4.1 'window'
Drop $g 16 4.6 16.4 3.2 'drop'
Px $g 14 10 'shine'; Px $g 14 11 'shine'; Px $g 15 9 'shine'
$endPal = @{ frame=$gold; r0=$r0; r1=$r1; b0=$b0; b1=$b1; inside=$in; window=$hole; drop=$purple; shine=$shine }
Save (Finish $g $endPal $goldRim @('r0','r1','b0','b1','inside','window','shine')) 'BarEnd'

Montage $made (Join-Path $env:TEMP "eternia_energy_hud_preview.png") 6 5
Write-Host ("{0} HUD textures (preview: {1}\eternia_energy_hud_preview.png)" -f $made.Count,$env:TEMP)

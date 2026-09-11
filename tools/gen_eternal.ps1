$ErrorActionPreference="Stop"
Add-Type -AssemblyName System.Drawing

# tools/gen_eternal.ps1 -- the Eternal (the mod's town NPC) at Terraria's pixel scale.
#
#   Content/NPCs/EternalNPC.png       40x1400: 25 frames of 40x56, the 1.4 town-NPC layout
#   Content/NPCs/EternalNPC_Head.png  28x28: the map / housing icon
#
# The previous sheet was drawn at 1x -- twice the density of every vanilla NPC -- and faced
# right, where vanilla NPC sheets face LEFT (the Guide's throwing arm reaches x=0). It also
# drew all 24 non-idle frames as walking, so sitting and attacking showed walk poses.
#
# Frame roles, the 1.4 layout for a 25-frame town NPC (ExtraFramesCount 9, AttackFrameCount 4):
#     0        standing
#     1        falling
#     2-15     walking (14)
#     16       sitting
#     17-20    talking / reacting
#     21-24    attacking: wind-up, wind-up, throw, release
#
# Design (docs/change-log.md 2026-09-10): a hooded keeper whose face is not the point, carrying
# a caged soul-light -- the one bright thing on him. Robe in the mod's violet, worn leather for
# the mantle and sash, the Soul as the accent. He faces left.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_eternal.ps1

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)
$outDir = Join-Path $repoRoot "Content\NPCs"
. (Join-Path $repoRoot "tools\vanilla-masks.ps1")     # canvas, Put/Get/Blit, PaintPlate (no vanilla decode needed)

function C($hex){ [System.Drawing.Color]::FromArgb(255,[Convert]::ToInt32($hex.Substring(0,2),16),[Convert]::ToInt32($hex.Substring(2,2),16),[Convert]::ToInt32($hex.Substring(4,2),16)) }
$P = @{
  O=C '0A0812'; S=C '1C1630'; K=C '2E2648'; M=C '4A3E68'; H=C '6E6090'; W=C '9C90B8'   # the robe
  B0=C '463C26'; B=C '6A5A3A'; B1=C '8E7C56'                                           # worn leather
  A0=C '8C7CC8'; A=C 'C8B8FF'; A1=C 'E8E0FF'; L=C 'FFFFFF'                             # the soul-light
  F=C '120E20'                                                                          # the dark inside the hood
}

function Rows($m,$rows,$dx,$dy){ foreach ($r in $rows) { for ($x=$r[1];$x -le $r[2];$x++){ $xx=$x+$dx; $yy=$r[0]+$dy; if ($xx -ge 0 -and $xx -lt 20 -and $yy -ge 0 -and $yy -lt 28) { $m[$xx,$yy] = $true } } } }
function Fill($g,$x0,$y0,$x1,$y1,$c){ for ($y=$y0;$y -le $y1;$y++){ for ($x=$x0;$x -le $x1;$x++){ Put $g $x $y $c } } }

# One frame. $bob lifts the whole figure (0 or -1), $sway leans the hem, $swing moves the lantern
# (negative = forward, he faces left), $step puts a foot forward (-1 front, 1 back, 0 together),
# $flare widens the hem (falling), $sit lowers him onto a seat, $lift raises the lantern arm.
function DrawEternal($g,$bob,$sway,$swing,$step,$flare,$sit,$lift){
  $dy = $bob                                                                          # sitting does not lower him: the game moves him onto the seat
  # --- the robe, widening to the floor; the hem trails the body ------------------------
  $robe = NewMask
  for ($y=12;$y -le 24;$y++){
    $t = ($y-12)/12.0
    $lean = [int][Math]::Round($sway*$t)
    $w = 3 + [int][Math]::Floor($t*3) + $flare
    Rows $robe @(,@($y,(10-$w),(10+$w))) $lean $dy       # ",": @(@(a,b,c)) flattens to a,b,c in PowerShell
  }
  if ($sit) {                                                                       # seated: the lap comes forward, the game puts the seat under him
    Rows $robe @(@(19,4,7),@(20,2,7),@(21,2,7),@(22,2,7),@(23,3,7),@(24,3,7)) 0 $dy
  }
  PaintPlate $g $robe 'M' 'H' 'K' 'O' 'S' 'W'
  foreach ($fx in @(8,12)) { for ($y=15;$y -le 22;$y++){ $lean=[int][Math]::Round($sway*(($y-12)/12.0)); if ((Get $g ($fx+$lean) ($y+$dy)) -eq 'M') { Put $g ($fx+$lean) ($y+$dy) 'K' } } }   # folds
  $hemLean = [int][Math]::Round($sway)
  for ($x=0;$x -lt 20;$x++){ if ((Get $g $x (24+$dy)) -ne '' -and (Get $g $x (24+$dy)) -ne 'O') { Put $g $x (24+$dy) 'B' } }   # the weighted hem band
  # --- feet under the hem -----------------------------------------------------------------
  if ($step -ne 0) { Fill $g (10+$step*3+$hemLean-1) (25+$dy) (10+$step*3+$hemLean) (25+$dy) 'K'; Put $g (10+$step*3+$hemLean-1) (25+$dy) 'O' }
  else { Fill $g (8+$hemLean) (25+$dy) (9+$hemLean) (25+$dy) 'K'; Fill $g (11+$hemLean) (25+$dy) (12+$hemLean) (25+$dy) 'K' }
  # --- the sash --------------------------------------------------------------------------
  for ($i=0;$i -lt 6;$i++){ $x=13-$i; $y=13+[int][Math]::Floor($i*0.5); if ((Get $g $x ($y+$dy)) -ne '' -and (Get $g $x ($y+$dy)) -ne 'O') { Put $g $x ($y+$dy) 'B0' } }
  # --- the mantle over the shoulders --------------------------------------------------
  $mantle = NewMask; Rows $mantle @(@(9,6,13),@(10,5,14),@(11,5,14),@(12,6,14)) 0 $dy
  PaintPlate $g $mantle 'B' 'B1' 'B0' 'O'
  # --- the hood: peaked, the face a void with two calm lights (he faces left) ----------
  $hood = NewMask; Rows $hood @(@(2,9,10),@(3,8,11),@(4,7,12),@(5,6,13),@(6,6,13),@(7,6,13),@(8,6,13),@(9,7,13)) 0 $dy
  PaintPlate $g $hood 'M' 'H' 'K' 'O' 'S' 'W'
  Fill $g 6 (5+$dy) 8 (8+$dy) 'F'; Put $g 5 (6+$dy) 'F'; Put $g 5 (7+$dy) 'F'          # the shadow inside
  Put $g 6 (6+$dy) 'A'; Put $g 7 (6+$dy) 'A'                                            # the eyes
  Put $g 9 (2+$dy) 'H'
  # --- the lantern, carried in front; swings a beat behind the body --------------------
  $lx = 3 + $swing
  $ly = 12 + $dy - $lift
  # the arm reaches from the shoulder to wherever the lantern swung
  $ax0 = 5; $ay0 = 11+$dy-$lift; $steps = [Math]::Max([Math]::Abs($lx-$ax0),[Math]::Abs($ly-$ay0))
  for ($i=0;$i -le $steps;$i++){ $t = if ($steps -eq 0) { 0 } else { $i/[double]$steps }; Put $g ([int][Math]::Round($ax0+($lx-$ax0)*$t)) ([int][Math]::Round($ay0+($ly-$ay0)*$t)) 'B' }
  Put $g ($lx) ($ly) 'B1'                                                            # the hand
  Put $g $lx ($ly+1) 'K'; Put $g $lx ($ly+2) 'O'                                          # the chain and cap
  Fill $g ($lx-1) ($ly+3) ($lx+1) ($ly+6) 'A'                                              # the cage: light behind bars
  Put $g ($lx-1) ($ly+3) 'O'; Put $g ($lx+1) ($ly+3) 'O'; Put $g ($lx-1) ($ly+6) 'O'; Put $g ($lx+1) ($ly+6) 'O'
  Put $g $lx ($ly+4) 'L'; Put $g $lx ($ly+5) 'A1'                                          # the soul inside
  Put $g ($lx-1) ($ly+4) 'A0'; Put $g ($lx+1) ($ly+5) 'A0'
  Fill $g ($lx-1) ($ly+7) ($lx+1) ($ly+7) 'O'
}

$sheet = New-Object System.Drawing.Bitmap 40,1400
for ($f=0;$f -lt 25;$f++){
  $bob=0; $sway=0; $swing=0; $step=0; $flare=0; $sit=0; $lift=0
  if ($f -eq 1) { $flare=1; $swing=1; $step=-1 }                                          # falling: the hem flares, the lantern trails up
  elseif ($f -ge 2 -and $f -le 15) {
    $phase = ($f-2)/14.0*6.28318
    $bob   = if ([Math]::Sin($phase*2.0) -gt 0.3) { -1 } else { 0 }                     # two bobs per stride
    $sway  = [int][Math]::Round([Math]::Sin($phase))
    $swing = -[int][Math]::Round([Math]::Sin($phase-1.25))                               # lags the body: it reads as carried
    $step  = if ([Math]::Sin($phase) -ge 0) { -1 } else { 1 }
  }
  elseif ($f -eq 16) { $sit=1; $swing=1 }                                                 # seated: lower, lantern set beside
  elseif ($f -ge 17 -and $f -le 20) { $lift = if (($f % 2) -eq 1) { 1 } else { 0 } }      # talking: the lantern lifts and drops
  elseif ($f -eq 21) { $swing=2; $lift=1 }                                                # wind-up
  elseif ($f -eq 22) { $swing=3; $lift=2 }
  elseif ($f -eq 23) { $swing=-2; $lift=1 }                                               # the throw
  elseif ($f -eq 24) { $swing=-2; $lift=0 }                                               # release
  $g = NewCanvas
  DrawEternal $g $bob $sway $swing $step $flare $sit $lift
  if ($f -eq 24) { Put $g 0 15 'A1'; Put $g 1 14 'A'; Put $g 0 17 'A' }                  # the light let go
  Blit $sheet $g 0 ($f*56) $P
}
$sheet.Save((Join-Path $outDir "EternalNPC.png"),[System.Drawing.Imaging.ImageFormat]::Png)

# --- the map / housing icon: the hood and the two lights, 14x14 art -----------------------
$icon = New-Object System.Drawing.Bitmap 28,28
$g = NewCanvas
$hood = NewMask; Rows $hood @(@(1,6,7),@(2,5,8),@(3,4,9),@(4,3,10),@(5,3,10),@(6,3,10),@(7,3,10),@(8,3,10),@(9,4,10),@(10,4,10),@(11,4,10),@(12,5,10)) 0 0
PaintPlate $g $hood 'M' 'H' 'K' 'O' 'S' 'W'
Fill $g 3 5 5 9 'F'; Put $g 2 6 'F'; Put $g 2 7 'F'; Put $g 2 8 'F'
Put $g 3 7 'A'; Put $g 4 7 'A'; Put $g 3 8 'A0'
$mantle = NewMask; Rows $mantle @(@(12,3,11),@(13,2,12)) 0 0
PaintPlate $g $mantle 'B' 'B1' 'B0' 'O'
Blit $icon $g 0 0 $P
$icon.Save((Join-Path $outDir "EternalNPC_Head.png"),[System.Drawing.Imaging.ImageFormat]::Png)

# --- preview: idle, fall, four walk frames, sit, talk, the throw, at 4x ----------------------
$show = @(0,1,2,5,9,12,16,17,21,23,24)
$prev = New-Object System.Drawing.Bitmap ($show.Count*180),244
$pg=[System.Drawing.Graphics]::FromImage($prev); $pg.InterpolationMode=[System.Drawing.Drawing2D.InterpolationMode]::NearestNeighbor; $pg.PixelOffsetMode=[System.Drawing.Drawing2D.PixelOffsetMode]::Half
$pg.Clear([System.Drawing.Color]::FromArgb(255,96,150,214))
$font=New-Object System.Drawing.Font "Arial",10; $brush=New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::White)
for ($i=0;$i -lt $show.Count;$i++){
  $frame = New-Object System.Drawing.Bitmap 40,56
  for ($y=0;$y -lt 56;$y++){ for ($x=0;$x -lt 40;$x++){ $c=$sheet.GetPixel($x,$show[$i]*56+$y); if ($c.A -gt 8) { $frame.SetPixel($x,$y,$c) } } }
  $pg.DrawImage($frame,$i*180+10,18,160,224); $pg.DrawString("f$($show[$i])",$font,$brush,[float]($i*180+10),2); $frame.Dispose()
}
$pg.Dispose(); $prev.Save((Join-Path $env:TEMP "eternia_eternal_preview.png"),[System.Drawing.Imaging.ImageFormat]::Png); $prev.Dispose()
$sheet.Dispose(); $icon.Dispose()
Write-Host "Eternal -> $outDir (25 frames at 2x, icon 28x28; preview $env:TEMP\eternia_eternal_preview.png)"

$ErrorActionPreference="Stop"
Add-Type -AssemblyName System.Drawing

# tools/gen_devset.ps1 -- generates the developer vanity set (Dake's Sovereign set):
#
#   Content/Items/Armor/Developer/DakesSovereignCrown.png / _Head.png / _Head_Glow.png
#   Content/Items/Armor/Developer/DakesSovereignMantle.png / _Body.png / _Back.png
#   Content/Items/Armor/Developer/DakesSovereignGreaves.png / _Legs.png
#
# THE PIXEL SCALE, MEASURED OFF THE GAME ITSELF. Every vanilla Terraria texture -- the player's
# own head/torso/arms/legs sheets, Armor_Head_1, Armor_Legs_1, Armor/Armor_1, items, projectiles,
# even Tiles_0 -- is 100% uniform 2x2 blocks (decoded from Content/Images/*.xnb with
# tools/xnbdump). One Terraria art pixel is 2x2 texture pixels. So this set is authored on a
# 20x28 grid per frame and written at 2x. Anything drawn at 1x on the player looks like a
# high-res hat on a low-res body.
#
# THE POSES ARE THE GAME'S. Armour must sit exactly on the player's body in every frame, so
# the coverage masks come from the player's own part sheets (Player_0_0 head, _3 torso, _7 arms,
# _9 hands, _10 legs) and the copper set (Armor_Head_1, Armor_Legs_1, Armor/Armor_1) -- as
# SILHOUETTES only, downsampled to art pixels. Everything painted on them, and everything that
# sticks out of them (the crown, the pauldron spikes, the claws, the cape), is this file's.
#
# Vanilla textures are Re-Logic's and never enter the repo. This script decodes them into
# %TEMP% from your own Terraria install (needs the game). Usage:
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_devset.ps1
#   (set TERRARIA_IMAGES if the game is not under D:\Steam\...\Terraria\Content\Images)

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)
$outDir = Join-Path $repoRoot "Content\Items\Armor\Developer"
New-Item -ItemType Directory -Force $outDir | Out-Null

# ---- 1. decode the vanilla sheets we need (into %TEMP%, never the repo) -------------------
$images = if ($env:TERRARIA_IMAGES) { $env:TERRARIA_IMAGES } else { "D:\Steam\steamapps\common\Terraria\Content\Images" }
if (-not (Test-Path $images)) { throw "Terraria images not found at $images; set TERRARIA_IMAGES." }
$work = Join-Path $env:TEMP "eternia_vanilla"
New-Item -ItemType Directory -Force $work | Out-Null

$needed = @{ head="Player_0_0"; torso="Player_0_3"; arms="Player_0_7"; hands="Player_0_9"; legs="Player_0_10"; helm="Armor_Head_1"; greaves="Armor_Legs_1"; body="Armor\Armor_1" }
$toDecode = @()
foreach ($k in $needed.Keys) {
  $base = Split-Path -Leaf $needed[$k]
  if (-not (Test-Path (Join-Path $work "$base.rgba"))) { Copy-Item (Join-Path $images ($needed[$k] + ".xnb")) (Join-Path $work "$base.xnb") -Force; $toDecode += (Join-Path $work "$base.xnb") }
}
if ($toDecode.Count -gt 0) {
  $tool = Join-Path $repoRoot "tools\xnbdump"
  & dotnet run --project $tool -- @toDecode | Out-Null
  if ($LASTEXITCODE -ne 0) { throw "xnbdump failed" }
}

function Load-Rgba($base) {
  $dim = (Get-Content (Join-Path $work "$base.dim")) -split ' '; $w=[int]$dim[0]; $h=[int]$dim[1]
  $data = [System.IO.File]::ReadAllBytes((Join-Path $work "$base.rgba"))
  return @{ W=$w; H=$h; D=$data }
}
# alpha at TEXTURE pixel (x,y)
function AlphaAt($img,$x,$y){ if ($x -lt 0 -or $y -lt 0 -or $x -ge $img.W -or $y -ge $img.H) { return 0 }; return $img.D[(($y*$img.W)+$x)*4+3] }
# mask of one 40x56 cell as a 20x28 bool grid (art pixels), cell origin at texture (ox,oy)
function CellMask($img,$ox,$oy){
  $m = New-Object 'bool[,]' 20,28
  for ($y=0;$y -lt 28;$y++){ for ($x=0;$x -lt 20;$x++){ $m[$x,$y] = ((AlphaAt $img ($ox+$x*2) ($oy+$y*2)) -gt 8) } }
  return ,$m
}
function MaskUnion($a,$b){ $m = New-Object 'bool[,]' 20,28; for ($y=0;$y -lt 28;$y++){ for ($x=0;$x -lt 20;$x++){ $m[$x,$y] = $a[$x,$y] -or $b[$x,$y] } }; return ,$m }
function MaskCount($m){ $n=0; for ($y=0;$y -lt 28;$y++){ for ($x=0;$x -lt 20;$x++){ if ($m[$x,$y]) { $n++ } } }; return $n }
function MaskBox($m){ $minx=99;$maxx=-1;$miny=99;$maxy=-1; for ($y=0;$y -lt 28;$y++){ for ($x=0;$x -lt 20;$x++){ if ($m[$x,$y]) { if($x -lt $minx){$minx=$x}; if($x -gt $maxx){$maxx=$x}; if($y -lt $miny){$miny=$y}; if($y -gt $maxy){$maxy=$y} } } }; return @($minx,$maxx,$miny,$maxy) }

$headSkin = Load-Rgba "Player_0_0"; $torsoSkin = Load-Rgba "Player_0_3"; $armSkin = Load-Rgba "Player_0_7"
$handSkin = Load-Rgba "Player_0_9"; $legSkin = Load-Rgba "Player_0_10"
$copperHelm = Load-Rgba "Armor_Head_1"; $copperLegs = Load-Rgba "Armor_Legs_1"; $copperBody = Load-Rgba "Armor_1"

# ---- 2. palette (mine) ------------------------------------------------------------------
function Col($r,$g,$b){ [System.Drawing.Color]::FromArgb(255,$r,$g,$b) }
$P = @{
  K0 = Col 14 8 20                       # outline / void
  A0 = Col 30 20 38;  A1 = Col 48 34 60;  A2 = Col 70 52 86;  A3 = Col 98 78 118;  A4 = Col 132 112 152   # blackened violet iron
  B0 = Col 58 6 16;   B1 = Col 110 14 30; B2 = Col 168 32 48; B3 = Col 214 72 80                          # old blood
  C0 = Col 150 132 116; C1 = Col 212 198 178; C2 = Col 246 240 228                                        # bone
  G0 = Col 255 80 20;   G1 = Col 255 160 60;  G2 = Col 255 230 150                                        # ember
}

# ---- 3. an art-pixel canvas (20x28) that writes 2x2 blocks -------------------------------
function NewCanvas(){ $g = New-Object 'string[,]' 20,28; for ($y=0;$y -lt 28;$y++){ for ($x=0;$x -lt 20;$x++){ $g[$x,$y]='' } }; return ,$g }
function Put($g,$x,$y,$c){ if ($x -ge 0 -and $y -ge 0 -and $x -lt 20 -and $y -lt 28) { $g[$x,$y]=$c } }
function Get($g,$x,$y){ if ($x -ge 0 -and $y -ge 0 -and $x -lt 20 -and $y -lt 28) { return $g[$x,$y] }; return '' }
function Blit($bmp,$g,$ox,$oy){
  for ($y=0;$y -lt 28;$y++){ for ($x=0;$x -lt 20;$x++){ $k=$g[$x,$y]; if ($k -eq '') { continue }
    $c=$P[$k]; $bmp.SetPixel($ox+$x*2,$oy+$y*2,$c); $bmp.SetPixel($ox+$x*2+1,$oy+$y*2,$c); $bmp.SetPixel($ox+$x*2,$oy+$y*2+1,$c); $bmp.SetPixel($ox+$x*2+1,$oy+$y*2+1,$c) } }
}

# Plate shading over a mask: outline where the mask meets outside, lit on the top/left inner
# edge, shadowed on the bottom/right inner edge, body colour elsewhere. This is the whole
# "Terraria plate" look and it is what makes a flat mask read as metal.
function PaintPlate($g,$m,$body,$lit,$shade,$outline){
  for ($y=0;$y -lt 28;$y++){ for ($x=0;$x -lt 20;$x++){
    if (-not $m[$x,$y]) { continue }
    $up    = ($y -eq 0)  -or (-not $m[$x,($y-1)])
    $down  = ($y -eq 27) -or (-not $m[$x,($y+1)])
    $left  = ($x -eq 0)  -or (-not $m[($x-1),$y])
    $right = ($x -eq 19) -or (-not $m[($x+1),$y])
    if ($up -or $down -or $left -or $right) { Put $g $x $y $outline; continue }
    $up2    = (-not $m[$x,($y-2)]) ; $left2 = (-not $m[($x-2),$y])
    $down2  = (-not $m[$x,($y+2)]) ; $right2 = (-not $m[($x+2),$y])
    if ($up2 -or $left2) { Put $g $x $y $lit } elseif ($down2 -or $right2) { Put $g $x $y $shade } else { Put $g $x $y $body }
  } }
}

# ---- 4. THE CROWN: 20 head frames + glow ---------------------------------------------------
# Frame bob follows the player's own head: frames 7-9 and 14-16 sit one art pixel higher.
function HeadBob($f){ if (($f -ge 7 -and $f -le 9) -or ($f -ge 14 -and $f -le 16)) { return -1 }; return 0 }

function DrawCrown($g,$glow,$dy){
  # helm shell: a full helm over the whole head, x5-15, y5-14 (+dy)
  $m = New-Object 'bool[,]' 20,28
  foreach ($row in @(@(5,7,13),@(6,6,14),@(7,5,15),@(8,5,15),@(9,5,15),@(10,5,15),@(11,5,15),@(12,5,15),@(13,6,15),@(14,7,14))) {
    for ($x=$row[1];$x -le $row[2];$x++){ $m[$x,($row[0]+$dy)] = $true } }
  PaintPlate $g $m 'A2' 'A3' 'A1' 'K0'
  # the face is a void with two ember slits: nothing of the wearer shows
  for ($y=8;$y -le 12;$y++){ for ($x=11;$x -le 14;$x++){ Put $g $x ($y+$dy) 'K0' } }
  Put $g 15 (9+$dy) 'K0'; Put $g 15 (10+$dy) 'K0'
  Put $g 11 (9+$dy) 'G1'; Put $g 12 (9+$dy) 'G0'; Put $g 13 (9+$dy) 'G1'
  Put $glow 11 (9+$dy) 'G1'; Put $glow 12 (9+$dy) 'G0'; Put $glow 13 (9+$dy) 'G1'
  # jaw guard line
  for ($x=11;$x -le 14;$x++){ Put $g $x (13+$dy) 'A1' }
  # the circlet: a band of old blood across the brow, a gem at the front
  for ($x=6;$x -le 14;$x++){ Put $g $x (7+$dy) 'B1' }
  Put $g 9 (7+$dy) 'B2'; Put $g 10 (7+$dy) 'B2'
  Put $g 14 (7+$dy) 'G1'; Put $glow 14 (7+$dy) 'G1'
  # the crown: five spires, the centre one tallest, bone-tipped. Above the helm at y0-4.
  foreach ($sp in @(@(6,3),@(8,2),@(10,0),@(12,2),@(14,3))) {
    $x=$sp[0]; $top=$sp[1]
    for ($y=$top+1;$y -le 4;$y++){ Put $g $x ($y+$dy) 'A1' }
    Put $g $x ($top+$dy) 'C1'
    if ($x -eq 10) { Put $g $x (1+$dy) 'C0'; Put $g $x (2+$dy) 'A3' }
    Put $g $x (4+$dy) 'A3'
  }
  # between the spires the crown's base ring
  for ($x=6;$x -le 14;$x++){ if ((Get $g $x (4+$dy)) -eq '') { Put $g $x (4+$dy) 'A0' } }
  Put $g 5 (5+$dy) 'K0'; Put $g 15 (5+$dy) 'K0'
  # two horns sweeping back from the temples (the wearer faces right; back is left)
  Put $g 4 (7+$dy) 'A2'; Put $g 4 (6+$dy) 'A3'; Put $g 3 (5+$dy) 'C1'
  Put $g 4 (10+$dy) 'A2'; Put $g 3 (10+$dy) 'A3'; Put $g 2 (9+$dy) 'C1'
}

$headSheet = New-Object System.Drawing.Bitmap 40,1120
$glowSheet = New-Object System.Drawing.Bitmap 40,1120
for ($f=0;$f -lt 20;$f++){
  $g = NewCanvas; $gl = NewCanvas
  DrawCrown $g $gl (HeadBob $f)
  Blit $headSheet $g 0 ($f*56); Blit $glowSheet $gl 0 ($f*56)
}
$headSheet.Save((Join-Path $outDir "DakesSovereignCrown_Head.png"),[System.Drawing.Imaging.ImageFormat]::Png)
$glowSheet.Save((Join-Path $outDir "DakesSovereignCrown_Head_Glow.png"),[System.Drawing.Imaging.ImageFormat]::Png)

# ---- 5. THE MANTLE: the 360x224 composite body sheet -------------------------------------
# 9 columns x 4 rows of 40x56. Torso at (0,0) (1,0) (0,2) (1,2); the front shoulder at (0,1)
# (0,3); arms in columns 2-8. Coverage per cell is the copper body's for the torso cells and
# the player's arm+hand skin for the arm cells (the set hides the arms, so it must draw them).
$bodySheet = New-Object System.Drawing.Bitmap 360,224

function DrawTorso($g,$m){
  PaintPlate $g $m 'A2' 'A3' 'A1' 'K0'
  $box = MaskBox $m; $top=$box[2]; $bottom=$box[3]
  # high collar rising behind the neck (back is left)
  Put $g 5 ($top-1) 'K0'; Put $g 5 $top 'A1'; Put $g 6 ($top-1) 'A1'; Put $g 7 ($top-1) 'A0'
  # sternum seam and the soul gem set in the chest
  for ($y=$top+1;$y -le $bottom-2;$y++){ if ($m[11,$y]) { Put $g 11 $y 'A1' } }
  if ($m[11,($top+2)]) { Put $g 11 ($top+2) 'G1' }
  if ($m[12,($top+2)]) { Put $g 12 ($top+2) 'G0' }
  # belt of old blood with a bone buckle
  for ($x=0;$x -lt 20;$x++){ if ($m[$x,($bottom-1)]) { Put $g $x ($bottom-1) 'B1' } }
  if ($m[12,($bottom-1)]) { Put $g 12 ($bottom-1) 'C1' }
}

function DrawPauldron($g){
  # a big front pauldron over the shoulder, two spikes off it, a bone tip on each
  $m = New-Object 'bool[,]' 20,28
  foreach ($row in @(@(12,4,8),@(13,3,8),@(14,3,8),@(15,4,7))) { for ($x=$row[1];$x -le $row[2];$x++){ $m[$x,$row[0]] = $true } }
  PaintPlate $g $m 'A2' 'A3' 'A1' 'K0'
  Put $g 5 13 'A3'; Put $g 6 13 'A3'
  Put $g 3 11 'A3'; Put $g 3 10 'C1'
  Put $g 5 11 'A2'; Put $g 5 10 'A3'; Put $g 5 9 'C1'
  Put $g 7 12 'B1'
}

# torso cells: the copper body's coverage at the same cell
foreach ($cell in @(@(0,0),@(1,0),@(0,2),@(1,2))) {
  $m = CellMask $copperBody ($cell[0]*40) ($cell[1]*56)
  $g = NewCanvas; DrawTorso $g $m; Blit $bodySheet $g ($cell[0]*40) ($cell[1]*56)
}
foreach ($cell in @(@(0,1),@(0,3))) { $g = NewCanvas; DrawPauldron $g; Blit $bodySheet $g ($cell[0]*40) ($cell[1]*56) }

# arm cells: vambrace over the arm, a gauntlet over the hand, claws off the hand's far end
function DrawArm($g,$arm,$hand){
  $u = MaskUnion $arm $hand
  if ((MaskCount $u) -eq 0) { return }
  PaintPlate $g $u 'A2' 'A3' 'A1' 'K0'
  # gauntlet: the hand pixels, in old blood, outlined
  $hc=0; $hx=0.0; $hy=0.0; $ax=0.0; $ay=0.0; $ac=0
  for ($y=0;$y -lt 28;$y++){ for ($x=0;$x -lt 20;$x++){ if ($hand[$x,$y]) { $hc++; $hx+=$x; $hy+=$y }; if ($arm[$x,$y]) { $ac++; $ax+=$x; $ay+=$y } } }
  if ($hc -eq 0) { return }
  $hx/=$hc; $hy/=$hc; if ($ac -gt 0) { $ax/=$ac; $ay/=$ac } else { $ax=$hx; $ay=$hy-4 }
  for ($y=0;$y -lt 28;$y++){ for ($x=0;$x -lt 20;$x++){ if ($hand[$x,$y] -and (Get $g $x $y) -ne 'K0') { Put $g $x $y 'B1' } } }
  # claws: one art pixel past the hand, in the direction the hand points away from the arm
  $dx = [Math]::Sign($hx-$ax); $dy = [Math]::Sign($hy-$ay)
  if ($dx -eq 0 -and $dy -eq 0) { $dy = 1 }
  for ($y=0;$y -lt 28;$y++){ for ($x=0;$x -lt 20;$x++){
    if (-not $hand[$x,$y]) { continue }
    $nx=$x+$dx; $ny=$y+$dy
    if ($nx -lt 0 -or $ny -lt 0 -or $nx -ge 20 -or $ny -ge 28) { continue }
    if (-not $u[$nx,$ny] -and (Get $g $nx $ny) -eq '') { Put $g $nx $ny 'C1' }
  } }
}
for ($col=2;$col -le 8;$col++){ for ($row=0;$row -lt 4;$row++){
  $arm = CellMask $armSkin ($col*40) ($row*56); $hand = CellMask $handSkin ($col*40) ($row*56)
  $g = NewCanvas; DrawArm $g $arm $hand; Blit $bodySheet $g ($col*40) ($row*56)
} }
$bodySheet.Save((Join-Path $outDir "DakesSovereignMantle_Body.png"),[System.Drawing.Imaging.ImageFormat]::Png)

# ---- 6. THE CAPE: 20 back frames ----------------------------------------------------------
# Drawn behind the body. Hangs from the shoulders, rags at the hem, sways with the walk.
function DrawCape($g,$f){
  $dy = HeadBob $f
  $sway = 0
  if ($f -ge 6) { $sway = @(0,-1,-1,0,0,1,1,0,0,-1,-1,0,0,1)[($f-6) % 14] }
  if ($f -eq 5) { $sway = -2 }                             # jump: it flares back
  $m = New-Object 'bool[,]' 20,28
  for ($y=13;$y -le 25;$y++){
    $t = ($y-13)/12.0
    $lean = [int][Math]::Round($sway*$t)
    $x0 = 4 - [int][Math]::Floor($t*2) + $lean; $x1 = 9 + [int][Math]::Floor($t*1) + $lean
    for ($x=$x0;$x -le $x1;$x++){ if ($x -ge 0 -and $x -lt 20) { $m[$x,($y+$dy)] = $true } }
  }
  # ragged hem: three tears, the middle one deepest
  foreach ($tear in @(@(3,1),@(6,3),@(9,2))) {
    $x=$tear[0]+[int][Math]::Round($sway)
    for ($k=0;$k -lt $tear[1];$k++){ if ($x -ge 0 -and $x -lt 20) { $m[$x,(25-$k+$dy)] = $false } }
  }
  PaintPlate $g $m 'B1' 'B2' 'B0' 'K0'
  # two folds running down it, and the underside darker toward the hem
  for ($y=15;$y -le 24;$y++){
    $lean=[int][Math]::Round($sway*(($y-13)/12.0))
    foreach ($fx in @(5,8)) { if ($m[($fx+$lean),($y+$dy)] -and (Get $g ($fx+$lean) ($y+$dy)) -ne 'K0') { Put $g ($fx+$lean) ($y+$dy) 'B0' } }
  }
  # the clasp line at the shoulders
  for ($x=4;$x -le 9;$x++){ if ($m[$x,(13+$dy)]) { Put $g $x (13+$dy) 'A1' } }
}
$backSheet = New-Object System.Drawing.Bitmap 40,1120
for ($f=0;$f -lt 20;$f++){ $g = NewCanvas; DrawCape $g $f; Blit $backSheet $g 0 ($f*56) }
$backSheet.Save((Join-Path $outDir "DakesSovereignMantle_Back.png"),[System.Drawing.Imaging.ImageFormat]::Png)

# ---- 7. THE GREAVES: 20 leg frames ---------------------------------------------------------
function DrawGreaves($g,$m){
  PaintPlate $g $m 'A2' 'A3' 'A1' 'K0'
  $box = MaskBox $m; $top=$box[2]; $bottom=$box[3]
  # knee cops in old blood across the middle row, boots dark below
  $knee = $top + [int][Math]::Floor(($bottom-$top)/2)
  for ($x=0;$x -lt 20;$x++){
    if ($m[$x,$knee] -and (Get $g $x $knee) -ne 'K0') { Put $g $x $knee 'B1' }
    if ($m[$x,$bottom] -and (Get $g $x $bottom) -ne 'K0') { Put $g $x $bottom 'A0' }
  }
  # a knee spike and toe claws off the front (right) edge
  $kx=-1; for ($x=19;$x -ge 0;$x--){ if ($m[$x,$knee]) { $kx=$x; break } }
  if ($kx -ge 0 -and $kx -lt 19) { Put $g ($kx+1) $knee 'C1' }
  $tx=-1; for ($x=19;$x -ge 0;$x--){ if ($m[$x,$bottom]) { $tx=$x; break } }
  if ($tx -ge 0 -and $tx -lt 19) { Put $g ($tx+1) $bottom 'C1'; Put $g ($tx+1) ($bottom-1) 'C0' }
}
$legSheet = New-Object System.Drawing.Bitmap 40,1120
for ($f=0;$f -lt 20;$f++){
  $m = MaskUnion (CellMask $legSkin 0 ($f*56)) (CellMask $copperLegs 0 ($f*56))
  $g = NewCanvas; DrawGreaves $g $m; Blit $legSheet $g 0 ($f*56)
}
$legSheet.Save((Join-Path $outDir "DakesSovereignGreaves_Legs.png"),[System.Drawing.Imaging.ImageFormat]::Png)

# ---- 8. ICONS: the pieces as worn, cropped from frame 0, at 2x --------------------------
function CropIcon($src,$sx,$sy,$sw,$sh,$name){
  $icon = New-Object System.Drawing.Bitmap ($sw*2),($sh*2)
  for ($y=0;$y -lt $sh*2;$y++){ for ($x=0;$x -lt $sw*2;$x++){ $c=$src.GetPixel($sx*2+$x,$sy*2+$y); if ($c.A -gt 8) { $icon.SetPixel($x,$y,$c) } } }
  $icon.Save((Join-Path $outDir "$name.png"),[System.Drawing.Imaging.ImageFormat]::Png); $icon.Dispose()
}
CropIcon $headSheet 2 0 15 15 "DakesSovereignCrown"
# mantle icon: torso cell (0,0) with the pauldron cell (0,1) laid over it and the cape behind
$mantle = New-Object System.Drawing.Bitmap 40,56
for ($y=0;$y -lt 56;$y++){ for ($x=0;$x -lt 40;$x++){
  $c=$backSheet.GetPixel($x,$y); if ($c.A -gt 8) { $mantle.SetPixel($x,$y,$c) }
  $c=$bodySheet.GetPixel($x,$y); if ($c.A -gt 8) { $mantle.SetPixel($x,$y,$c) }
  $c=$bodySheet.GetPixel($x,56+$y); if ($c.A -gt 8) { $mantle.SetPixel($x,$y,$c) } } }
CropIcon $mantle 2 9 14 17 "DakesSovereignMantle"
CropIcon $legSheet 4 19 14 9 "DakesSovereignGreaves"
$mantle.Dispose()

# ---- 9. preview: the set worn, frames 0 5 8 15, at 4x ------------------------------------
$prev = New-Object System.Drawing.Bitmap (4*40*4),(56*4)
$pg=[System.Drawing.Graphics]::FromImage($prev); $pg.InterpolationMode=[System.Drawing.Drawing2D.InterpolationMode]::NearestNeighbor; $pg.PixelOffsetMode=[System.Drawing.Drawing2D.PixelOffsetMode]::Half
$pg.Clear([System.Drawing.Color]::FromArgb(255,96,150,214))   # a day sky, so dark iron shows its silhouette
$i=0
foreach ($f in @(0,5,8,15)) {
  $frame = New-Object System.Drawing.Bitmap 40,56
  # The wearer faces right. Draw order as the game does it: cape, back arm (cell 8,0: it hangs
  # on the far side, mostly behind the chest), legs, torso (0,0), head, front arm (cell 2,0,
  # the near arm hanging over the chest's back edge), then the pauldron (0,1) over that arm.
  foreach ($layer in @(@{S=$backSheet;X=0;Y=$f*56},@{S=$bodySheet;X=320;Y=0},@{S=$legSheet;X=0;Y=$f*56},@{S=$bodySheet;X=0;Y=0},@{S=$headSheet;X=0;Y=$f*56},@{S=$bodySheet;X=80;Y=0},@{S=$bodySheet;X=0;Y=56})) {
    for ($y=0;$y -lt 56;$y++){ for ($x=0;$x -lt 40;$x++){ $c=$layer.S.GetPixel($layer.X+$x,$layer.Y+$y); if ($c.A -gt 8) { $frame.SetPixel($x,$y,$c) } } } }
  $pg.DrawImage($frame,$i*160,0,160,224); $frame.Dispose(); $i++
}
$pg.Dispose(); $prev.Save((Join-Path $env:TEMP "eternia_devset_preview.png"),[System.Drawing.Imaging.ImageFormat]::Png); $prev.Dispose()
$headSheet.Dispose(); $glowSheet.Dispose(); $bodySheet.Dispose(); $backSheet.Dispose(); $legSheet.Dispose()
Write-Host "developer set -> $outDir (preview: $env:TEMP\eternia_devset_preview.png)"

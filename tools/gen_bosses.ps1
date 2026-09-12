$ErrorActionPreference="Stop"
. (Join-Path $PSScriptRoot "sprite-kit.ps1")

# tools/gen_bosses.ps1 -- Prototype-01 and Prototype-02 at Terraria's 2x2 pixel scale.
#
# The bosses were the last big art still at 1x (160x160 with 160 art pixels a side): next to
# the 2x player, the 2x minions and the 2x armour they read as a high-resolution render pasted
# on a low-resolution game. Same designs as before, redrawn at 80x80 art px -> 160x160:
#
#   Prototype-01, the crude first attempt: an asymmetric riveted slab of a torso, a boxy head
#   with one cyan visor, one working arm ending in a claw and one arm SNAPPED OFF at the elbow
#   with cables hanging out, two stubby piston legs with mismatched feet, and a round socket
#   cut into the chest where DrawCore burns the Soul (sprite centre + (0,-6) texture px).
#
#   Prototype-02, the Hardmode rebuild: symmetric, sleeker head with two antennae and a
#   purple visor, two vent stacks on the shoulders with lit slots, a drone pod on each flank,
#   two pincer arms, jointed legs on thruster feet, a hexagonal socket with purple rays.
#
# Kept from the old test's lessons: a boss is a DARK mass (mean luminance under 90, so it
# reads as a silhouette against the sky) with a few hot lights in it (peak over 180). The
# boss-bar icons are the heads alone (18x18 art -> 36x36), and PrototypeCore is a soft
# stepped glow (16x16 art -> 32x32, alpha in 2x2 blocks) that DrawCore scales and tints.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_bosses.ps1

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)
$dir = Join-Path $repoRoot "Content\NPCs\Bosses"

$steel  = Tone '3A424E' 0.32 0.42
$steel2 = Tone '2C323C' 0.3 0.4
$dark   = '161A20'
$rivet  = '7A8694'

function Rivets($g,$pts){ foreach ($p in $pts) { Px $g $p[0] $p[1] 'rivet' } }

# ============================== PROTOTYPE-01 ==============================
function Draw01($g){
  # legs: stubby pistons, the right foot a bigger plate than the left (it was never finished)
  Box $g 24 58 33 70 'steel2'; Box $g 22 70 36 74 'steel'
  Box $g 46 58 55 68 'steel2'; Box $g 43 68 60 74 'steel'
  Seg $g 28.5 60 28.5 68 2 'piston'; Seg $g 50.5 60 50.5 66 2 'piston'
  # torso: a slab, wider at the shoulders, cut rough
  Poly $g @(16,22,64,20,66,44,60,60,20,60,14,44) 'steel'
  Poly $g @(20,26,60,25,61,42,57,56,23,56,18,42) 'steel2'
  # plates and seams
  Box $g 22 44 58 46 'dark'; Box $g 40 26 41 56 'dark'
  Rivets $g @(@(23,28),@(30,28),@(50,28),@(57,28),@(23,52),@(57,52),@(23,40),@(57,40))
  # the core socket: a round cavity with a bright lit rim (DrawCore burns inside it)
  Ellipse $g 40 37 9.5 9.5 'ring'; Ellipse $g 40 37 7.5 7.5 'cavity'; Ellipse $g 40 37 3.2 3.2 'hot'
  foreach ($a in 0,60,120,180,240,300) { $r=[Math]::PI*$a/180; Px $g (40+8.6*[Math]::Cos($r)) (37+8.6*[Math]::Sin($r)) 'lamp' }
  # head: boxy, off-centre, one visor
  Box $g 30 8 52 22 'steel'; Box $g 33 11 49 20 'steel2'; Box $g 33 14 49 16 'visor'; Px $g 42 15 'hot'
  Box $g 28 20 54 22 'dark'; Rivets $g @(@(31,9),@(51,9),@(31,21),@(51,21))
  Seg $g 46 8 49 3 1.6 'steel2'   # one bent antenna
  # left arm (screen left): whole, heavy, a claw at the end
  Box $g 4 24 16 34 'steel'; Box $g 5 34 13 52 'steel2'; Box $g 3 52 15 58 'steel'
  Poly $g @(3,58,8,58,5,68,1,64) 'claw'; Poly $g @(9,58,15,58,14,68,10,64) 'claw'
  Rivets $g @(@(6,26),@(13,26),@(6,54),@(13,54)); Px $g 9 40 'lamp'
  # right arm: snapped off at the elbow, cables hanging
  Box $g 64 24 76 34 'steel'; Box $g 66 34 75 44 'steel2'
  Poly $g @(66,44,75,44,74,47,70,45,68,48,66,46) 'dark'
  Seg $g 69 46 68 56 1 'cable'; Seg $g 72 46 74 54 1 'cable2'; Px $g 68 57 'spark'; Px $g 74 55 'spark'
  Rivets $g @(@(66,26),@(74,26))
}

# ============================== PROTOTYPE-02 ==============================
function Draw02($g){
  # legs: jointed, on thruster feet
  Poly $g @(26,56,34,56,32,66,24,66) 'steel2'; Poly $g @(46,56,54,56,56,66,48,66) 'steel2'
  Box $g 22 66 36 71 'steel'; Box $g 44 66 58 71 'steel'
  Box $g 25 71 33 74 'nozzle'; Box $g 47 71 55 74 'nozzle'; Px $g 29 75 'glow'; Px $g 51 75 'glow'
  # vent stacks on the shoulders, slots lit purple
  Box $g 8 14 20 40 'steel2'; Box $g 60 14 72 40 'steel2'
  Box $g 7 12 21 15 'steel'; Box $g 59 12 73 15 'steel'
  foreach ($y in @(18,22,26,30,34)) { Box $g 10 $y 18 $y 'glow'; Box $g 62 $y 70 $y 'glow' }
  # torso: angular chest, symmetric
  Poly $g @(18,22,62,22,64,40,58,58,22,58,16,40) 'steel'
  Poly $g @(22,26,58,26,60,40,55,55,25,55,20,40) 'steel2'
  Seg $g 40 26 40 55 1 'dark'; Box $g 24 46 56 47 'dark'
  Rivets $g @(@(24,28),@(56,28),@(24,52),@(56,52))
  # the socket: hexagonal, with rays
  Poly $g @(40,26.5,49,31.5,49,42.5,40,47.5,31,42.5,31,31.5) 'ring'
  Poly $g @(40,29,46.5,32.5,46.5,41.5,40,45,33.5,41.5,33.5,32.5) 'cavity'
  foreach ($a in 0,60,120,180,240,300) { $r=[Math]::PI*$a/180; Seg $g 40 37 (40+6.5*[Math]::Cos($r)) (37+6.5*[Math]::Sin($r)) 0.8 'ray' }
  Ellipse $g 40 37 2.6 2.6 'hot'
  # drone pods on the flanks
  Ellipse $g 12 48 5.5 6.5 'pod'; Ellipse $g 68 48 5.5 6.5 'pod'; Px $g 12 48 'lamp'; Px $g 68 48 'lamp'
  # head: sleek, two antennae, purple visor
  Poly $g @(30,10,50,10,52,22,28,22) 'steel'; Poly $g @(32,12,48,12,50,20,30,20) 'steel2'
  Box $g 32 15 48 16 'visor'; Px $g 36 15 'hot'; Px $g 44 15 'hot'
  Seg $g 34 10 30 2 1.4 'steel2'; Seg $g 46 10 50 2 1.4 'steel2'; Px $g 30 1 'glow'; Px $g 50 1 'glow'
  # pincer arms
  Box $g 2 26 10 34 'steel'; Box $g 3 34 9 54 'steel2'; Box $g 70 26 78 34 'steel'; Box $g 71 34 77 54 'steel2'
  Poly $g @(2,54,6,54,4,66,1,60) 'claw'; Poly $g @(7,54,11,54,12,62,8,66) 'claw'
  Poly $g @(69,54,73,54,72,66,68,62) 'claw'; Poly $g @(74,54,78,54,78.6,60,76,66) 'claw'
  Rivets $g @(@(4,28),@(8,28),@(72,28),@(76,28))
}

$pal01 = @{ steel=$steel; steel2=$steel2; dark=$dark; rivet=$rivet; piston=(Tone '6A7280' 0.3 0.3); ring=(Tone '4A5260' 0.35 0.4); cavity='0C1016'; hot='E8FBFF'; lamp='40D8FF'; visor='0A2030'; claw=(Tone '2E3440' 0.3 0.4); cable='C06A20'; cable2='40A0C0'; spark='FFFFFF' }
$pal02 = @{ steel=$steel; steel2=$steel2; dark=$dark; rivet=$rivet; nozzle=(Tone '2A2E38' 0.3 0.4); glow='B040FF'; ring=(Tone '4A4260' 0.35 0.4); cavity='0C0A16'; ray='8030D0'; hot='F4E8FF'; pod=(Tone '303646' 0.3 0.4); lamp='C060FF'; visor='1A0A30'; claw=(Tone '2E3440' 0.3 0.4) }

$made=@()
foreach ($b in @(@{n='Prototype01'; draw=${function:Draw01}; pal=$pal01; noRim=@('hot','lamp','spark','cable','cable2')}, @{n='Prototype02'; draw=${function:Draw02}; pal=$pal02; noRim=@('hot','lamp','glow','ray')})) {
  $g = NewGrid 80 80
  & $b.draw $g
  $bmp = Finish $g $b.pal '0E1014' $b.noRim
  SavePng $bmp (Join-Path $dir ($b.n + ".png")); $made += @{N=$b.n;B=$bmp;F=1}
  Write-Host ("  {0,-18} {1}x{2}" -f $b.n,$bmp.Width,$bmp.Height)
}

# ---- boss-bar icons: the heads alone at 18x18 art
$g = NewGrid 18 18
Box $g 2 4 15 15 'steel'; Box $g 4 6 13 13 'steel2'; Box $g 4 8 13 9 'visor'; Px $g 9 8 'hot'; Box $g 1 14 16 15 'dark'
Rivets $g @(@(3,5),@(14,5),@(3,13),@(14,13)); Seg $g 12 4 14 1 1.2 'steel2'
$bmp = Finish $g $pal01 '0E1014' @('hot'); SavePng $bmp (Join-Path $dir "Prototype01_Head_Boss.png"); $made += @{N='Prototype01_Head_Boss';B=$bmp;F=1}
$g = NewGrid 18 18
Poly $g @(3,5,15,5,16,15,2,15) 'steel'; Poly $g @(5,7,13,7,14,13,4,13) 'steel2'; Box $g 5 9 13 9 'visor'; Px $g 7 9 'hot'; Px $g 11 9 'hot'
Seg $g 5 5 3 1 1.2 'steel2'; Seg $g 13 5 15 1 1.2 'steel2'; Px $g 3 0 'glow'; Px $g 15 0 'glow'
$bmp = Finish $g $pal02 '0E1014' @('hot','glow'); SavePng $bmp (Join-Path $dir "Prototype02_Head_Boss.png"); $made += @{N='Prototype02_Head_Boss';B=$bmp;F=1}

# ---- the core glow: a soft white ball, alpha stepping down in rings, every ring 2x2 blocks
$core = New-Object System.Drawing.Bitmap 32,32
for ($y=0;$y -lt 16;$y++){ for ($x=0;$x -lt 16;$x++){
  $d = [Math]::Sqrt(($x+0.5-8)*($x+0.5-8)+($y+0.5-8)*($y+0.5-8))
  $a = if ($d -le 2.5) { 255 } elseif ($d -le 4) { 200 } elseif ($d -le 5.5) { 130 } elseif ($d -le 7) { 70 } elseif ($d -le 8) { 30 } else { 0 }
  if ($a -eq 0) { continue }
  $col = [System.Drawing.Color]::FromArgb($a,255,255,255)
  $core.SetPixel($x*2,$y*2,$col); $core.SetPixel($x*2+1,$y*2,$col); $core.SetPixel($x*2,$y*2+1,$col); $core.SetPixel($x*2+1,$y*2+1,$col)
} }
SavePng $core (Join-Path $dir "PrototypeCore.png"); $made += @{N='PrototypeCore';B=$core;F=1}

Montage $made (Join-Path $env:TEMP "eternia_bosses_preview.png") 2 5
Write-Host ("{0} boss sprites (preview: {1}\eternia_bosses_preview.png)" -f $made.Count,$env:TEMP)

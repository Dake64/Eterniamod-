$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Drawing
. (Join-Path $PSScriptRoot "sprite-kit.ps1")

# tools/gen_bossloot.ps1 -- what the Prototypes leave behind (D-059), at Terraria's 2x2 pixel scale:
#
#   Content/Items/Bosses/Loot/Prototype0N{Bag,Mask,Trophy,Relic}.png  the item icons
#   Content/Items/Bosses/Loot/Prototype0NMask_Head.png                the mask on the player
#   Content/Tiles/Furniture/PrototypeTrophy.png                       both trophies on a wall
#   Content/Tiles/Furniture/PrototypeRelic.png                        the relics' pedestal
#   Content/Tiles/Furniture/PrototypeRelic_Relic.png                  the gold relics above it
#
# Sizes are vanilla's, measured off the game's own textures (tools/xnbdump, 2026-12-11): a boss
# bag 32x32 (Skeletron's, Item_3323), a mask 20x24 (Item_1281) worn as a 40x1120 head sheet of
# 20 frames (Armor_Head_98), a trophy 32x32 (Item_1363) hung as a 3x3 tile (Tiles_240, 54x54 a
# style), a relic 32x50 (Item_4927) standing as a 3x4 pedestal (Tiles_617, 54x144: its two
# facings stacked) under a 50x50 floating statue (Extra_198). Every one is drawn here; nothing
# of Re-Logic's enters the repo.
#
# The faces are the bosses' own: the heads gen_bosses.ps1 draws for the boss bar (an 18-unit
# layout), here scaled -- the trophy at 1:1, the relic at 1.25, the icons smaller -- in the
# bosses' own colours (the same hexes as gen_bosses.ps1's $pal01 and $pal02), the relics in gold.
# 02's follow its own new head since D-097 (2026-12-27, tools/prototype/icons.js): horns that rise
# round a crown of five spires, a white star, and the four Souls' gems (Gems02) round it.
# PowerShell names ignore case: $Y and $y are ONE variable.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_bossloot.ps1

$repoRoot = Split-Path -Parent $PSScriptRoot
$lootDir = Join-Path $repoRoot "Content\Items\Bosses\Loot"
$tileDir = Join-Path $repoRoot "Content\Tiles\Furniture"
New-Item -ItemType Directory -Force $lootDir, $tileDir | Out-Null

# ---- palettes: the bosses' own (gen_bosses.ps1), gold for the relics
$pal01 = @{
  bone=(Tone 'A99AB8' 0.34 0.45); armor=(Tone '302442' 0.32 0.4); chain=(Tone '665A7E' 0.38 0.45)
  cloth=@{ m='4A2270'; l='6A3A9E'; s='35103F' }; shadow='171321'; ivory='CFC2DE'
  hot='E8D9F4'; core='D77BFF'; glow='9B43EF'; glowdim='5E2A96'
}
$pal02 = @{
  bone=(Tone 'CBC1B0' 0.3 0.45); gold=(Tone 'C39433' 0.36 0.42); cloth=@{ m='7A1F2F'; l='A0343F'; s='4A101C' }
  gilt='EBC152'; ivory='EDE3D0'; shadow='15111E'; hot='FFF7DC'; core='FFE27E'; glow='FFC640'; glowdim='C8892C'; halo='E9B23E'
  star='FFF1C4'; war='FF7A30'; mage='58BEFF'; ran='7CEB52'; sum='EE62F2'
}
$out01 = '120E1A'; $out02 = '120E14'
$lights01 = @('hot','core','glow','glowdim')
$lights02 = @('hot','core','glow','glowdim','halo','gilt','star','war','mage','ran','sum')

# ---- the faces, from the boss-bar heads (18 units across), at any scale and place
function HP($g,$pts,$ox,$oy,$s,$k){ $o=New-Object 'double[]' $pts.Count; for ($i=0;$i -lt $pts.Count;$i++){ $o[$i] = if ($i % 2 -eq 0) { $ox + $pts[$i]*$s } else { $oy + $pts[$i]*$s } }; Poly $g $o $k }
function HX($g,$x,$y,$ox,$oy,$s,$k){ Px $g ($ox + $x*$s) ($oy + $y*$s) $k }
# The eye: a star, its arms 2 long from scale 1 up, 1 below.
function Star($g,$cx,$cy,$s,$k='glow'){
  $cx=[Math]::Floor($cx); $cy=[Math]::Floor($cy)
  Px $g $cx $cy 'hot'
  foreach ($d in @(@(1,0),@(-1,0),@(0,1),@(0,-1))) { Px $g ($cx+$d[0]) ($cy+$d[1]) $k; if ($s -ge 0.95) { Px $g ($cx+2*$d[0]) ($cy+2*$d[1]) 'glowdim' } }
}
# 01: the bone cowl, its swept horns and broken crown, the black face, the one star of an eye
function Head01($g,$ox,$oy,$s){
  HP $g @(5.5,7, 3.5,4, 1.5,1.5, 4.5,3.5, 7,5.5) $ox $oy $s 'bone'
  HP $g @(12.5,7, 14.5,4, 16.5,1.5, 13.5,3.5, 11,5.5) $ox $oy $s 'bone'
  HP $g @(4,7, 6,3.5, 7.5,1.5, 8.5,4, 9.5,4, 10.5,1.5, 12,3.5, 14,7, 14,11, 12,14, 9,16.5, 6,14, 4,11) $ox $oy $s 'bone'
  HP $g @(6,7, 12,7, 12,10.5, 10.5,13, 9,14.5, 7.5,13, 6,10.5) $ox $oy $s 'shadow'
  if ($s -ge 0.95) { HX $g 8 4 $ox $oy $s 'shadow'; HX $g 8 3 $ox $oy $s 'glow' }
  Star $g ($ox + 9*$s) ($oy + 9*$s) $s
}
# The four Souls' gems (D-097), as its halo carries them: the Warrior's and the Mage's above, the Summoner's and
# the Ranger's below. x0,y0 and x1,y1: the top left corners of the 2x2 gems (1x1 when small).
function Gems02($g,$x0,$y0,$x1,$y1,$n=2){
  foreach ($q in @(@($x0,$y0,'war'), @($x1,$y0,'mage'), @($x0,$y1,'sum'), @($x1,$y1,'ran'))) {
    for ($j=0;$j -lt $n;$j++){ for ($i=0;$i -lt $n;$i++){ Px $g ($q[0]+$i) ($q[1]+$j) $q[2] } }
    if ($n -gt 1) { Px $g ($q[0]) ($q[1]) 'hot' }
  }
}
# 02: the same cowl made whole between rising horns, under a crown of five spires (and, big enough, its halo
# with the four gems), the star white
function Head02($g,$ox,$oy,$s,$halo=$true){
  if ($halo) { $n=[Math]::Ceiling(18*$s); for ($y=0;$y -lt $n;$y++){ for ($x=0;$x -lt $n;$x++){ $d=[Math]::Sqrt(($x+0.5-9*$s)*($x+0.5-9*$s)+($y+0.5-9*$s)*($y+0.5-9*$s)); if ($d -ge 7.3*$s -and $d -le 7.3*$s+1.1) { Px $g ($ox+$x) ($oy+$y) 'halo' } } } }
  HP $g @(5,10, 2.4,8, 1.8,5, 3,2, 3.9,2, 3.7,5, 5.5,7.5) $ox $oy $s 'bone'
  HP $g @(13,10, 15.6,8, 16.2,5, 15,2, 14.1,2, 14.3,5, 12.5,7.5) $ox $oy $s 'bone'
  HP $g @(4,8, 6,5.5, 12,5.5, 14,8, 14,11.5, 12,14.5, 9,16.5, 6,14.5, 4,11.5) $ox $oy $s 'bone'
  HP $g @(5,7, 5,3.5, 6,4.5, 7,2.2, 8,3.8, 9,0.4, 10,3.8, 11,2.2, 12,4.5, 13,3.5, 13,7) $ox $oy $s 'gold'
  HX $g 9 4 $ox $oy $s 'core'
  HP $g @(6,8, 12,8, 12,11, 10.5,13.5, 9,15, 7.5,13.5, 6,11) $ox $oy $s 'shadow'
  Star $g ($ox + 9*$s) ($oy + 10*$s) $s 'star'
  if ($halo) { $n=[int][Math]::Round(2*$s); $a=[Math]::Floor(2.4*$s); $b=[Math]::Floor(13.6*$s); Gems02 $g ([Math]::Floor($ox+$a)) ([Math]::Floor($oy+$a)) ([Math]::Floor($ox+$b)) ([Math]::Floor($oy+$b)) $n }
}

function Paste($dst,$src,$ox,$oy){ for ($y=0;$y -lt (GH $src);$y++){ for ($x=0;$x -lt (GW $src);$x++){ if ($src[$x,$y] -ne '') { Px $dst ($ox+$x) ($oy+$y) $src[$x,$y] } } } }
# A finished picture cut into 16x16 tiles laid out with vanilla's 2-pixel gaps (18 a tile).
function ToTiles($sheet,$bmp,$ox,$oy){ for ($r=0;$r -lt $bmp.Height/16;$r++){ for ($c=0;$c -lt $bmp.Width/16;$c++){ for ($y=0;$y -lt 16;$y++){ for ($x=0;$x -lt 16;$x++){ $col=$bmp.GetPixel($c*16+$x,$r*16+$y); if ($col.A -gt 0) { $sheet.SetPixel($ox+$c*18+$x,$oy+$r*18+$y,$col) } } } } } }
function With($pal,$more){ $p = $pal.Clone(); foreach ($k in $more.Keys) { $p[$k] = $more[$k] }; return $p }
function Row($g,$y,$x0,$x1,$k){ for ($x=$x0;$x -le $x1;$x++){ Px $g $x $y $k } }
function Over($dst,$src,$x,$y){ $gr=[System.Drawing.Graphics]::FromImage($dst); $gr.DrawImageUnscaled($src,$x,$y); $gr.Dispose() }
$made = @()
function Save($bmp,$dir,$name,$frames=1){ SavePng $bmp (Join-Path $dir "$name.png"); $script:made += @{N=$name;B=$bmp;F=$frames} }

# ============================== THE TREASURE BAGS (16x16 art) ==============================
# A round sack gathered at the neck, the boss's face big on its front (as vanilla's bags carry
# theirs), its bone a flat pale tone ('ivory', the bosses' talon colour) so it reads on the cloth.
# 01's sack is its violet rag, bound with a turn of its chain; 02's is its crimson cape cloth,
# tied with a gold cord and a tassel, the face under a gold crown. Centred on column 8.
function BagBody($g){
  Ellipse $g 6.5 2.3 1.6 1.6 'cloth'; Ellipse $g 10.5 2.3 1.6 1.6 'cloth'; Ellipse $g 8.5 1.7 1.6 1.6 'cloth'
  Box $g 6 3 11 5 'cloth'
  Ellipse $g 8.5 10.8 7.4 5.4 'cloth'
}
# The face: a cowl 9 wide narrowing to a point, a black shield inside it, the star on top.
function BagFace($g,$top,$star='glow'){
  $rows = @(@(6,10,$null), @(5,11,$null), @(4,12,@(6,10)), @(4,12,@(5,11)), @(4,12,@(5,11)), @(5,11,@(6,10)), @(6,10,@(7,9)), @(7,9,@(8,8)), @(8,8,$null))
  for ($i=0;$i -lt $rows.Count;$i++){ $r=$rows[$i]; Row $g ($top+$i) $r[0] $r[1] 'ivory'; if ($r[2]) { Row $g ($top+$i) $r[2][0] $r[2][1] 'shadow' } }
  $c = $top + 4
  Px $g 8 $c 'hot'; foreach ($d in @(@(-1,0),@(1,0),@(0,-1),@(0,1))) { Px $g (8+$d[0]) ($c+$d[1]) $star }
  Px $g 6 $c 'glowdim'; Px $g 10 $c 'glowdim'; Px $g 8 ($c+2) 'glowdim'
}
$g = NewGrid 16 16; BagBody $g
Row $g 4 5 12 'chain'; foreach ($x in 7,10) { Px $g $x 4 'armor' }; Px $g 5 5 'chain'; Px $g 4 6 'chain'
BagFace $g 6
Px $g 3 7 'ivory'; Px $g 13 7 'ivory'; Px $g 8 6 'shadow'
Save (Finish $g $pal01 $out01 $lights01) $lootDir 'Prototype01Bag'

$g = NewGrid 16 16; BagBody $g
Row $g 4 6 11 'gold'; Px $g 12 5 'gold'; Px $g 13 6 'gold'; Px $g 13 7 'gilt'
BagFace $g 7 'star'
Px $g 5 6 'gilt'; Px $g 8 6 'gilt'; Px $g 11 6 'gilt'; Row $g 7 5 11 'gilt'; Px $g 8 7 'core'
Gems02 $g 3 8 13 13 1
Save (Finish $g $pal02 $out02 $lights02) $lootDir 'Prototype02Bag'

# ============================== THE MASKS ==============================
# The icons: the boss-bar heads redrawn on 16x16 (vanilla's masks are 10x12; sprite_check allows
# up to 135 %, and under 16 the bone round the face went one pixel thin -- a one-pixel part is all
# outline). Symmetric about column 8; 01's horns swept out, its crown's right spike snapped; 02
# whole under its crown, a gem in it, gold mending the cracks of its cheek.
function MaskIcon01(){
  $g = NewGrid 16 16
  Poly $g @(3,8, 0.3,2.5, 5,5) 'bone'; Poly $g @(14,8, 16.7,2.5, 12,5) 'bone'
  Poly $g @(2,7, 3,4.5, 4.5,3, 5.5,0.8, 7,2.5, 10,2.5, 11.5,1.8, 12.5,3, 14,4.5, 15,7, 15,10.5, 13,13, 8.5,15.8, 4,13, 2,10.5) 'bone'
  Poly $g @(5,6, 12,6, 12,9.5, 10.5,11.8, 8.5,13.5, 6.5,11.8, 5,9.5) 'shadow'
  Px $g 8 9 'hot'; Px $g 7 9 'glow'; Px $g 9 9 'glow'; Px $g 8 8 'glow'; Px $g 8 10 'glow'
  return ,$g
}
function MaskIcon02(){
  $g = NewGrid 16 16
  Poly $g @(3,10, 0.4,8, 0.2,4, 1.4,1, 2.4,1, 2.4,4.5, 4,7) 'bone'; Poly $g @(14,10, 16.6,8, 16.8,4, 15.6,1, 14.6,1, 14.6,4.5, 13,7) 'bone'
  Poly $g @(2,7.5, 3.5,5, 13.5,5, 15,7.5, 15,10.5, 13,13, 8.5,15.8, 4,13, 2,10.5) 'bone'
  Poly $g @(3.5,6, 3.5,1.5, 5.5,3.2, 7,0.5, 8.5,2.5, 10,0.5, 11.5,3.2, 13.5,1.5, 13.5,6) 'gold'
  Px $g 8 3 'core'
  Poly $g @(5,7, 12,7, 12,10, 10.5,12.2, 8.5,13.8, 6.5,12.2, 5,10) 'shadow'
  Px $g 8 10 'hot'; Px $g 7 10 'star'; Px $g 9 10 'star'; Px $g 8 9 'star'; Px $g 8 11 'star'
  # the gems of the crown
  Px $g 4 5 'war'; Px $g 6 5 'mage'; Px $g 10 5 'ran'; Px $g 12 5 'sum'
  return ,$g
}
Save (Finish (MaskIcon01) $pal01 $out01 $lights01) $lootDir 'Prototype01Mask'
Save (Finish (MaskIcon02) $pal02 $out02 $lights02) $lootDir 'Prototype02Mask'

# Worn: the player's head is x5-14, y5-14 of each 20x28 frame, facing right (the developer crown,
# gen_devset.ps1, measured it), and it bobs a pixel up in frames 7-9 and 14-16 (HeadBob). The
# mask covers it whole (the code hides the wearer's head, ArmorIDs.Head.Sets.DrawHead): the cowl
# over the skull, the face on the front half, the horns swept back to the left.
function WornHeadBob($f){ if (($f -ge 7 -and $f -le 9) -or ($f -ge 14 -and $f -le 16)) { return -1 }; return 0 }
# The cowl is round over the skull and comes to a point under the face; every spike and horn is
# two pixels wide at its root, so it keeps its colour under the outline.
function WornCowl($g){
  Poly $g @(5,8, 5.5,5.5, 7,4, 9,3.2, 12,3.2, 14,4, 15.5,6, 16,8.5, 16,12, 14.5,14.5, 12.5,16, 10.5,14.8, 7.5,14.8, 5.5,13, 5,11) 'bone'
}
function WornFace($g,$top,$star='glow'){
  Poly $g @(10,$top, 15.2,$top, 15.2,($top+4), 13.8,($top+6), 12.6,($top+7.5), 11.4,($top+6), 10,($top+4)) 'shadow'
  $c = [int][Math]::Floor($top + 2.5)
  Px $g 12 $c 'hot'; Px $g 11 $c $star; Px $g 13 $c $star; Px $g 12 ($c-1) $star; Px $g 12 ($c+1) $star
}
function Worn01($g,$dy){
  Poly $g @(6,8.5, 2.5,3.5, 7.5,5.5) 'bone'
  WornCowl $g
  Poly $g @(6.8,4.5, 7.5,0.8, 9.2,3.6) 'bone'; Poly $g @(10,3.4, 11.2,0.5, 12.4,3.4) 'bone'; Poly $g @(13,3.8, 14.4,2.2, 15.2,5) 'bone'
  WornFace $g 7.5
  Px $g 8 9 'shadow'; Px $g 8 10 'shadow'; Px $g 7 11 'shadow'
}
function Worn02($g,$dy){
  Poly $g @(6,10.5, 3,9, 1.6,5.5, 2.6,1.8, 4,1.8, 4,5, 6.5,7) 'bone'
  WornCowl $g
  Poly $g @(6,6, 6,3, 7.6,4.2, 9,1, 10.4,3.6, 12,0.8, 13.6,3.6, 15,1.2, 15.6,4, 15.6,6) 'gold'
  Px $g 12 4 'core'; Px $g 7 5 'war'; Px $g 9 5 'mage'; Px $g 14 5 'ran'
  WornFace $g 8 'star'
  Px $g 9 9 'gilt'; Px $g 9 10 'gilt'; Px $g 8 11 'gilt'
}

foreach ($m in @(@{n='Prototype01Mask_Head'; d=${function:Worn01}; p=$pal01; o=$out01; l=$lights01},
                 @{n='Prototype02Mask_Head'; d=${function:Worn02}; p=$pal02; o=$out02; l=$lights02})) {
  $sheet = New-Object System.Drawing.Bitmap 40,1120
  for ($f=0;$f -lt 20;$f++){
    $g = NewGrid 20 28; & $m.d $g 0
    $bmp = Finish $g $m.p $m.o $m.l
    Over $sheet $bmp 0 ($f*56 + (WornHeadBob $f)*2); $bmp.Dispose()
  }
  Save $sheet $lootDir $m.n 20
}

# ============================== THE TROPHIES ==============================
# A wooden plaque, chamfered, a darker panel inside, the boss-bar head mounted on it at 1:1 with
# its own outline (each part finished alone, then stacked, as gen_bosses.ps1 does). On the wall
# it is a 3x3 tile (24x24 art); both trophies share one tile, one style each (style 0 = 01).
$wood = @{ wood=@{m='8E5C38'; l='B07A4C'; s='5C3820'}; panel=@{m='6A4026'; l='845238'; s='452814'} }
$outWood = '2A160A'
function Plaque($w,$h){
  $g = NewGrid $w $h
  Poly $g @(1.5,0, ($w-1.5),0, $w,1.5, $w,($h-1.5), ($w-1.5),$h, 1.5,$h, 0,($h-1.5), 0,1.5) 'wood'
  Box $g 2 2 ($w-3) ($h-3) 'panel'
  return ,$g
}
$trophySheet = New-Object System.Drawing.Bitmap 108,54
foreach ($t in @(@{s=0; d=${function:Head01}; p=$pal01; o=$out01; l=$lights01}, @{s=1; d=${function:Head02}; p=$pal02; o=$out02; l=$lights02})) {
  $board = Finish (Plaque 24 24) $wood $outWood
  $g = NewGrid 24 24; & $t.d $g 3 3 1
  $head = Finish $g $t.p $t.o $t.l
  Over $board $head 0 0; $head.Dispose()
  ToTiles $trophySheet $board ($t.s*54) 0; $board.Dispose()
}
Save $trophySheet $tileDir 'PrototypeTrophy'

# The icons: the plaque at 17x16 art (vanilla's Skeletron Trophy is 17x16), the bag's flat face on
# it -- the boss-bar head at this size is all outline.
$g = Plaque 17 16; BagFace $g 4
Px $g 3 5 'ivory'; Px $g 13 5 'ivory'; Px $g 2 4 'ivory'; Px $g 14 4 'ivory'; Px $g 6 3 'ivory'; Px $g 10 3 'ivory'; Px $g 10 2 'ivory'
Save (Finish $g (With $pal01 $wood) $outWood $lights01) $lootDir 'Prototype01Trophy'
$g = Plaque 17 16; BagFace $g 4 'star'
Px $g 5 2 'gilt'; Px $g 8 2 'gilt'; Px $g 11 2 'gilt'; Row $g 3 5 11 'gilt'; Px $g 8 3 'core'
Gems02 $g 3 3 13 11 1
Save (Finish $g (With $pal02 $wood) $outWood $lights02) $lootDir 'Prototype02Trophy'

# ============================== THE RELICS ==============================
# Master Mode's gold statues: the boss-bar head at 1.3 cast in gold, floating over a shared
# pedestal that tile code draws the statue above (PrototypeRelic.SpecialDraw). The statues are
# 50x50 a frame (vanilla's, Extra_198), one frame per boss, stacked (frame 0 = 01).
$gold = @{
  bone=@{m='D2A63E'; l='F0D06C'; s='946820'}; gold=@{m='E4BC50'; l='FBE28C'; s='A87C26'}; ivory='F0D06C'
  shadow='3C2808'; hot='FFF8D8'; core='FFE9A0'; glow='F8D468'; glowdim='C8963A'; gilt='FFE9A0'; halo='E4BC50'
  inset='4A3210'; gem='FFF0B0'; star='F8D468'; war='FFE9A0'; mage='FFE9A0'; ran='FFE9A0'; sum='FFE9A0'
}
$outGold = '2A1A04'; $lightsGold = @('hot','core','glow','glowdim','halo','gilt','gem','star','war','mage','ran','sum')
$relicSheet = New-Object System.Drawing.Bitmap 50,100
$g = NewGrid 25 25; Head01 $g 0.8 0.8 1.3; $b = Finish $g $gold $outGold $lightsGold; Over $relicSheet $b 0 0; $b.Dispose()
$g = NewGrid 25 25; Head02 $g 0.8 0.8 1.3; $b = Finish $g $gold $outGold $lightsGold; Over $relicSheet $b 0 50; $b.Dispose()
Save $relicSheet $tileDir 'PrototypeRelic_Relic' 2

# The pedestal: the bottom row of a 3x4 tile (24x8 art), a gold plinth with a dark recess and a
# gem; the three rows above it stay empty (the statue is drawn there). Its two facings stacked
# (54x144), the same picture: it is symmetric.
function Pedestal($w){
  $g = NewGrid $w 8; $m = [int]($w/2)
  Box $g 1 0 ($w-2) 1 'gold'; Box $g 3 2 ($w-4) 5 'gold'; Box $g 0 6 ($w-1) 7 'gold'
  Box $g 5 3 ($w-6) 4 'inset'; Px $g ($m-1) 3 'gem'; Px $g $m 3 'gem'; Px $g ($m-1) 4 'glowdim'; Px $g $m 4 'glowdim'
  return ,$g
}
$pedestalSheet = New-Object System.Drawing.Bitmap 54,144
$b = Finish (Pedestal 24) $gold $outGold $lightsGold
ToTiles $pedestalSheet $b 0 54; ToTiles $pedestalSheet $b 0 126; $b.Dispose()
Save $pedestalSheet $tileDir 'PrototypeRelic'

# The icons: the mask icon cast in gold floating over a small pedestal (vanilla's are 16x25 art).
foreach ($r in @(@{n='Prototype01Relic'; i=(MaskIcon01)}, @{n='Prototype02Relic'; i=(MaskIcon02)})) {
  $g = NewGrid 16 25; Paste $g $r.i 0 0; Paste $g (Pedestal 16) 0 17
  Save (Finish $g $gold $outGold $lightsGold) $lootDir $r.n
}

Montage $made (Join-Path $env:TEMP "eternia_bossloot_preview.png") 4 4
Write-Host ("{0} boss loot sprites (preview: {1}\eternia_bossloot_preview.png)" -f $made.Count,$env:TEMP)

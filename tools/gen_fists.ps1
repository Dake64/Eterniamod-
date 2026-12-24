$ErrorActionPreference = "Stop"

# tools/gen_fists.ps1 -- the Fighter's 13 fist weapons, one by one (D-060). (The punch each one
# throws, <Fist>_Punch.png, is tools/gen_punches.ps1's; their materials match: the seed table
# there.)
#
# Until 2026-12-12 gen_items.ps1 drew them from one template: an upright glove, fingers up,
# recoloured thirteen times. Now each is a FIST PUNCHING RIGHT, side on, the way the emoji draws
# one: the cuff on the left, the back of the hand, and on the front the four curled fingers
# stacked top to bottom -- each a roll lit on top over a shadowed crease, its tip a knuckle bump
# -- with the thumb lying along the top. The fists are used like a gun (ItemUseStyleID.Shoot), so
# the game holds the sprite level and turns it toward the cursor: the knuckles lead.
#
# A diagonal draft (fingers to the top-right, like vanilla's claws) was tried first and read as
# thirteen bottles: no finger, no knuckle showed. The stacked rolls are what say "fist" at 1x.
#
# FFist builds the fist from a few numbers (cuff width and flare, wrist, back of the hand, the
# four finger lengths, the thumb) and asks the weapon's own SKIN for every pixel's colour, so
# each wears its own: cloth wraps and a loose tail, an iron knuckle-duster, a gold plate and a
# flipping coin, vines and thorns, rock split by lava, bone talons, a boxing glove with a winged
# cuff, mythril plates growing ice, a halo, an eclipse crescent, a beetle's shell and horn, moon
# crystal, four fragment gems in shadowflame. Four frames each.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_fists.ps1
#   ($env:ETERNIA_ONLY = 'IronKnuckles,EternalFury' draws just those)

. (Join-Path $PSScriptRoot "weapon-kit.ps1")
$repoRoot = Split-Path -Parent $PSScriptRoot
$fistDir = Join-Path $repoRoot "Content\Items\Weapons\Fighter"
$items = @()

# ---- helpers (prefixed names: see weapon-kit.ps1)

# A fist punching right, its thumb's top row at (x, y). $o: cw (cuff width), flare (rows the cuff
# grows at its open end, top and bottom), ww (wrist), bw (back of the hand), fing (the four finger
# lengths, index to little finger; 0 draws none), tl (thumb length; 0 draws none).
# Rows: the thumb y..y+1, finger i y+2+2i..y+3+2i; the cuff y+1..y+9 (more where it flares).
# $skin (zone, i, a, b, n) -> key ('' leaves the pixel empty):
#   'cuff', 'wrist', 'back': a = column from the fist's left, b = row from its top, n = 0;
#   'fing' (i = 0..3) and 'thumb' (i = -1): a = 0 at the hand .. n-1 at the tip, b = 0 on the lit
#   top row, 1 on the crease below it.
function FFist($g, $ffX, $ffY, $ffO, $ffSkin) {
  $ffHx = $ffX + $ffO.cw + $ffO.ww + $ffO.bw
  for ($ffC = 0; $ffC -lt $ffO.cw; $ffC++) {
    $ffFl = [int][Math]::Floor($ffO.flare * ($ffO.cw - 1 - $ffC) / [Math]::Max(1, $ffO.cw - 1) + 0.5)
    for ($ffR = 1 - $ffFl; $ffR -le 9 + $ffFl; $ffR++) { FPx $g ($ffX + $ffC) ($ffY + $ffR) (& $ffSkin 'cuff' 0 $ffC $ffR 0) } }
  for ($ffC = $ffO.cw; $ffC -lt $ffO.cw + $ffO.ww; $ffC++) { for ($ffR = 2; $ffR -le 8; $ffR++) { FPx $g ($ffX + $ffC) ($ffY + $ffR) (& $ffSkin 'wrist' 0 $ffC $ffR 0) } }
  for ($ffC = $ffO.cw + $ffO.ww; $ffC -lt $ffO.cw + $ffO.ww + $ffO.bw; $ffC++) { for ($ffR = 1; $ffR -le 9; $ffR++) { FPx $g ($ffX + $ffC) ($ffY + $ffR) (& $ffSkin 'back' 0 $ffC $ffR 0) } }
  for ($ffI = 0; $ffI -lt 4; $ffI++) { $ffL = $ffO.fing[$ffI]; if ($ffL -le 0) { continue }; $ffR = $ffY + 2 + 2 * $ffI
    for ($ffA = 0; $ffA -lt $ffL; $ffA++) { FPx $g ($ffHx + $ffA) $ffR (& $ffSkin 'fing' $ffI $ffA 0 $ffL) }
    for ($ffA = 0; $ffA -lt $ffL - 1; $ffA++) { FPx $g ($ffHx + $ffA) ($ffR + 1) (& $ffSkin 'fing' $ffI $ffA 1 $ffL) } }
  if ($ffO.tl -gt 0) {
    for ($ffA = -2; $ffA -lt $ffO.tl; $ffA++) { FPx $g ($ffHx + $ffA) ($ffY + 1) (& $ffSkin 'thumb' -1 $ffA 1 $ffO.tl) }
    for ($ffA = -1; $ffA -lt $ffO.tl - 1; $ffA++) { FPx $g ($ffHx + $ffA) $ffY (& $ffSkin 'thumb' -1 $ffA 0 $ffO.tl) } }
}
function FPx($g, $fpX, $fpY, $fpK) { $fpK = [string]$fpK; if ($fpK) { WP $g $fpX $fpY $fpK } }
# The plain skin of one material per part ($m: cuff, back, fing, thumb): the cuff and the back
# shaded by the top light (WShade), each finger a roll over its crease, its last two pixels the
# knuckle, catching the light.
function FDef($fdZ, $fdA, $fdB, $fdN, $fdM) {
  switch ($fdZ) {
    'cuff' { return $fdM.cuff }
    'wrist' { return '!' + $fdM.cuff + 'D' }
    'back' { return $fdM.back }
    'fing' { if ($fdB -eq 1) { return '!' + $fdM.fing + 'D' }; if ($fdA -ge $fdN - 2) { return '!' + $fdM.fing + 'L' }; return '!' + $fdM.fing }
    'thumb' { if ($fdB -eq 1) { return '!' + $fdM.thumb + 'D' }; return '!' + $fdM.thumb + 'L' }
  }
  return ''
}

$std = @{ cw=3; flare=1; ww=1; bw=3; fing=@(5,6,5,4); tl=4 }

# The starter: a bare hand wrapped in cloth -- the wraps ring the wrist, cross the back in one
# diagonal turn and cover the knuckles, the fingertips bare -- and the wrap's loose end trails behind,
# fluttering (FLURRY: keep punching).
$items += @{ n='PaddedFists'; W=15; H=10; t=9; dark='0A0806'; glow=@()
  pal=@{ cl='D8C8A8'; clD='9A8A6A'; clL='F4ECD8'; sk='C89870' }
  d={ param($g,$f)
    $o = @{ cw=2; flare=0; ww=1; bw=3; fing=@(4,5,5,4); tl=3 }
    FFist $g 4 0 $o { param($z, $i, $a, $b, $n)
      switch ($z) {
        'fing' { if ($a -lt 2) { $(if ($b -eq 0) { '!cl' } else { '!clD' }) } else { FDef $z $a $b $n @{ fing='sk' } } }
        'thumb' { FDef $z $a $b $n @{ thumb='sk' } }
        'back' { if ((WMod ($a - $b) 5) -eq 0) { '!clD' } elseif ($b -le 1) { '!clL' } else { '!cl' } }
        default { if ($a -eq 1) { '!clD' } elseif ($b -le 2) { '!clL' } else { '!cl' } } } }
    $tail = @( @(@(0,0),@(-1,0),@(-2,1),@(-3,1)), @(@(0,0),@(-1,0),@(-2,0),@(-3,1)),
               @(@(0,0),@(-1,1),@(-2,1),@(-3,0)), @(@(0,0),@(-1,0),@(-2,1),@(-3,2)) )[$f]
    foreach ($p in $tail) { WP $g (3 + $p[0]) (6 + $p[1]) $(if ($p[0] -le -2) { '!clD' } else { '!cl' }) } } }

# Iron: a leather glove with an iron knuckle-duster over the fingers, its bar standing past them
# top and bottom, a ring boss on each finger; a glint runs down the bar (THROUGH).
$items += @{ n='IronKnuckles'; W=13; H=11; t=14; dark='1A120C'; glow=@('gl')
  pal=@{ lg='5A3A22'; lt='A06A3A'; ir='C8CCD2'; gl='FFFFFF' }
  d={ param($g,$f)
    FFist $g 0 0 $std { param($z, $i, $a, $b, $n) FDef $z $a $b $n @{ cuff='lg'; back='lt'; fing='lt'; thumb='lt' } }
    for ($y = 1; $y -le 10; $y++) { WP $g 10 $y '!irL'; WP $g 11 $y '!irD' }
    foreach ($y in 2, 4, 6, 8) { WP $g 11 $y '!ir'; WP $g 12 $y '!irD' }
    WP $g 10 (1 + 2 * $f) '!gl' } }

# The prospector's: a work glove with a wide flared cuff, a seam stitched down it, a strap
# across the back of the hand fastened with a gold buckle -- and a coin flipping over the knuckles (GOLD FEVER).
$items += @{ n='ProspectorsGauntlets'; W=15; H=14; t=7; dark='100A04'; glow=@()
  pal=@{ cf='6A4A2A'; cfL='B08C5C'; lb='8A6A3A'; lbL='E0C8A0'; au='FFD040' }
  d={ param($g,$f)
    $o = @{ cw=4; flare=2; ww=1; bw=3; fing=@(4,5,5,4); tl=4 }
    FFist $g 0 2 $o { param($z, $i, $a, $b, $n)
      if ($z -eq 'cuff' -and $a -eq 2 -and (WMod $b 2) -eq 0) { return '!cfL' }
      if ($z -eq 'back' -and $a -in 5, 7 -and $b -ge 4 -and $b -le 7) { if ($a -eq 5) { return '!auL' }; return '!auD' }
      if ($z -eq 'back' -and $a -eq 6 -and $b -in 4, 7) { return '!au' }
      if ($z -in 'wrist', 'back' -and $b -in 5, 6) { return '!cfD' }
      FDef $z $a $b $n @{ cuff='cf'; back='lb'; fing='lb'; thumb='lb' } }
    $y = 2 - @(0,1,2,1)[$f]
    if ($f % 2 -eq 0) { WP $g 13 $y '!auL'; WP $g 14 $y '!au'; WP $g 13 ($y + 1) '!au'; WP $g 14 ($y + 1) '!auD' }
    else { WP $g 13 $y '!au'; WP $g 13 ($y + 1) '!auD' } } }

# The jungle's: a bark cuff, a glove of living vine wound round and round, thorns standing off
# the cuff, the thumb and the palm -- and spores drifting off the knuckles (BRAMBLE).
$items += @{ n='ThornfistGauntlets'; W=16; H=15; t=8; dark='0E1808'; glow=@('sp')
  pal=@{ bk='5A4A2A'; vn='3E6B2A'; th='E8E0A0'; sp='C8FF60' }
  d={ param($g,$f)
    FFist $g 0 3 $std { param($z, $i, $a, $b, $n)
      if ($z -in 'wrist', 'back' -and (WMod ($a + $b) 4) -eq 0) { return '!vnL' }
      FDef $z $a $b $n @{ cuff='bk'; back='vn'; fing='vn'; thumb='vn' } }
    foreach ($t in @(@(2,3,1,-1), @(7,2,1,-1), @(5,13,1,1))) { WP $g $t[0] $t[1] '!th'; WP $g ($t[0] + $t[2]) ($t[1] + $t[3]) '!thL' }
    for ($k = 0; $k -lt 3; $k++) { $ph = WMod ($f + $k) 4; if ($ph -eq 3) { continue }
      WP $g (12 + $k + $ph) (3 - $ph - ($k % 2)) '!sp' } } }

# Hellstone: a bulky fist of dark rock, lava glowing where the fingers meet at the knuckles and
# in a crack down the back, pulsing; flame licks off the knuckles (HEAT).
$items += @{ n='MoltenKnuckles'; W=14; H=15; t=11; dark='1E0A06'; glow=@('lv','fl','flH')
  pal=@{ rk='5A2E22'; rkL='A06A50'; lv='FF7A20'; fl='FF9A30'; flH='FFE07A' }
  fr=@{ lv=@('FFB050','FFD878','FFB050','FF7A20') }
  d={ param($g,$f)
    $o = @{ cw=3; flare=2; ww=1; bw=4; fing=@(5,6,6,5); tl=4 }
    $crack = @('4,3', '5,4', '5,5', '6,6', '6,7', '7,8', '1,5', '2,6')
    FFist $g 0 3 $o { param($z, $i, $a, $b, $n)
      if ($z -in 'fing', 'thumb' -and $b -eq 1 -and $a -ge $n - 3) { return '!lv' }
      if ($z -in 'cuff', 'wrist', 'back' -and $crack -contains "$a,$b") { return '!lv' }
      FDef $z $a $b $n @{ cuff='rk'; back='rk'; fing='rk'; thumb='rk' } }
    $fl = @( @('..h.','.ff.','ff..'), @('.h..','.fh.','.ff.'), @('...h','..f.','.ff.'), @('..h.','.hf.','ff..') )[$f]
    MStamp $g 10 0 $fl @{ f='!fl'; h='!flH' } } }

# The evil-biome boss's: a hand of crimson flesh that will not close -- three bone talons splay out
# of it, a vein branches and pulses across its back, blood drips off the middle talon (FEAST).
$items += @{ n='BloodfeastGauntlets'; W=15; H=13; t=8; dark='2A0608'; glow=@('vn','bd')
  pal=@{ fl='B01E2D'; bn='F0E0D0'; vn='FF6A72'; bd='D81A2A' }
  fr=@{ vn=@('8A1020','FF6A72','FFB0B0','FF6A72') }
  d={ param($g,$f)
    $o = @{ cw=3; flare=1; ww=1; bw=4; fing=@(0,0,0,0); tl=0 }
    $vein = @('1,5', '2,5', '3,4', '4,4', '5,5', '6,5', '7,4', '5,6', '6,7')
    FFist $g 0 1 $o { param($z, $i, $a, $b, $n)
      if ($vein -contains "$a,$b") { return '!vn' }
      FDef $z $a $b $n @{ cuff='fl'; back='fl' } }
    # each talon: its root row, length, slope (rows per column; the top one rises, the bottom one falls)
    foreach ($t in @(@(3,6,-0.4), @(5.5,7,0), @(8,6,0.4))) { $L = $t[1]
      for ($x = 0; $x -lt $L; $x++) { $y = [int][Math]::Floor($t[0] + $t[2] * $x)
        WP $g (8 + $x) $y $(if ($x -ge $L - 2) { '!bnL' } else { '!bn' }); if ($x -lt $L - 2) { WP $g (8 + $x) ($y + 1) '!bnD' } } }
    if ($f -lt 3) { WP $g 14 (7 + $f) '!bd' } } }

# The Peleador's promotion glove: a boxing glove, silver-white, the thumb lying along its top, a
# red band round the cuff and its laces -- and a little wing on the cuff beating (FOOTWORK).
$items += @{ n='TrainingGauntlet'; W=16; H=13; t=9; dark='1A1A22'; glow=@()
  pal=@{ cf='E0E0E8'; rb='C83A3A'; gv='B8B8C4'; lc='5A5A68'; wg='FFFFFF' }
  d={ param($g,$f)
    WB $g 1 4 2 11 'cf'; WB $g 3 4 4 11 'rb'; for ($y = 5; $y -le 10; $y += 2) { WP $g 1 $y '!lc' }
    WC $g 10 7.5 0 6 { param($dx, $dy, $r) if (($dx / 5.6) * ($dx / 5.6) + ($dy / 5.0) * ($dy / 5.0) -gt 1) { '' } elseif ($dx + $dy -lt -5) { '!gvL' } elseif ($dx + $dy -gt 4.5) { '!gvD' } else { '!gv' } }
    for ($x = 6; $x -le 11; $x++) { WP $g $x 3 '!gvD' }; for ($x = 7; $x -le 11; $x++) { WP $g $x 2 '!gvL' }
    $w = @( @('w...','ww..','.ww.'), @('....','www.','.ww.'), @('....','.ww.','www.'), @('....','www.','.ww.') )[$f]
    MStamp $g 0 1 $w @{ w='!wg' } } }

# Mythril: a plated back seamed down its middle, a ridged cuff -- and ice growing off the
# knuckles in three shards, the middle one growing, a glint at its tip (ICICLES).
$items += @{ n='MythrilBrawlers'; W=16; H=14; t=9; dark='0E1E1A'; glow=@('icH')
  pal=@{ my='4AA890'; ic='A0E8FF'; icH='F4FFFF' }
  d={ param($g,$f)
    FFist $g 0 3 $std { param($z, $i, $a, $b, $n)
      if ($z -eq 'back' -and $a -eq 5) { return '!myD' }
      if ($z -eq 'cuff' -and $a -eq 0) { return '!myL' }
      FDef $z $a $b $n @{ cuff='my'; back='my'; fing='my'; thumb='my' } }
    $grow = @(2,3,4,3)[$f]
    foreach ($s in @(@(11,4,2), @(13,6,$grow), @(10,2,2))) { for ($k = 0; $k -lt $s[2]; $k++) { WP $g ($s[0] + $k) ($s[1] - $k) '!icL'; WP $g ($s[0] + $k + 1) ($s[1] - $k) '!ic' } }
    WP $g (13 + $grow) (6 - $grow + 1) '!icH' } }

# Hallowed: cream plates on a flared gold cuff, every knuckle capped in gold, and a halo over the fist,
# a light running round it (RADIANCE).
$items += @{ n='HallowedKnuckles'; W=13; H=14; t=12; dark='1E1A0A'; glow=@('hl','sp')
  pal=@{ hw='F0E4B0'; au='E0B040'; hl='FFE070'; sp='FFFFFF' }
  d={ param($g,$f)
    $o = @{ cw=3; flare=2; ww=1; bw=3; fing=@(5,6,5,4); tl=4 }
    FFist $g 0 3 $o { param($z, $i, $a, $b, $n)
      if ($z -eq 'fing' -and $a -ge $n - 2) { if ($b -eq 0) { return '!auL' }; return '!auD' }
      FDef $z $a $b $n @{ cuff='au'; back='hw'; fing='hw'; thumb='hw' } }
    MStamp $g 4 0 @('.hhh.', 'h...h', '.hhh.') @{ h='!hl' }
    $s = @(@(4,1), @(6,0), @(8,1), @(6,2))[$f]; WP $g $s[0] $s[1] '!sp' } }

# The eclipse's: a gauntlet dark as the sun gone out, its cuff edged in gold, a gold crescent
# curving round the front of the fist; a glint runs along the crescent, ichor drips off its foot
# (ECLIPSE).
$items += @{ n='NightfallGauntlets'; W=15; H=15; t=9; dark='0A0812'; glow=@('ic','gl')
  pal=@{ nf='4A3A70'; au='FFD040'; ic='FFD040'; gl='FFFFFF' }
  d={ param($g,$f)
    FFist $g 0 1 $std { param($z, $i, $a, $b, $n)
      if ($z -eq 'cuff' -and $a -eq 0) { return '!au' }
      FDef $z $a $b $n @{ cuff='nf'; back='nf'; fing='nf'; thumb='nf' } }
    MArc $g 7.5 6.5 5 6.2 (-0.42 * [Math]::PI) (0.42 * [Math]::PI) { param($dx, $dy, $r) if ($dy -gt 1) { '!auD' } elseif ($dy -lt -1.5) { '!auL' } else { '!au' } }
    $p = MAt 7.5 6.5 5.6 ((-0.35 + 0.23 * $f) * [Math]::PI); WP $g $p[0] $p[1] '!gl'
    if ($f -lt 3) { WP $g 9 (12 + $f) '!ic' } } }

# The Plaguebringer's: a beetle's carapace domed over the back of the fist, seamed down its
# middle, a pale horn curving up off its front, thick at the root -- venom dripping from the horn (CONTAGION).
$items += @{ n='PlaguebringerFists'; W=15; H=15; t=9; dark='080C04'; glow=@('vm')
  pal=@{ bt='6A8A3A'; btL='C0D890'; sh='3A4A2A'; shL='7A9A5A'; hn='D8D8A8'; vm='C8FF60' }
  d={ param($g,$f)
    $o = @{ cw=3; flare=1; ww=1; bw=4; fing=@(4,5,5,4); tl=3 }
    FFist $g 0 4 $o { param($z, $i, $a, $b, $n) FDef $z $a $b $n @{ cuff='bt'; back='bt'; fing='bt'; thumb='bt' } }
    WC $g 6 4.5 0 4.2 { param($dx, $dy, $r) if ($dy -gt 0.6 -or ($dx / 4.2) * ($dx / 4.2) + ($dy / 2.6) * ($dy / 2.6) -gt 1) { '' } elseif ([Math]::Abs($dx) -lt 0.6) { '!shD' } elseif ($dx + 2 * $dy -lt -3) { '!shL' } else { '!sh' } }
    MStamp $g 8 0 @('....L', '...hL', '..hhD', '.hhD.', 'hhD..') @{ h='!hn'; L='!hnL'; D='!hnD' }
    if ($f -lt 3) { WP $g 13 (2 + $f) '!vm' } } }

# Luminite: a gauntlet cut from the moon's crystal, crystals rising off its back, crystal points
# on its knuckles -- and motes of light falling into it from all round (GRAVITY).
$items += @{ n='LuminiteKnuckles'; W=16; H=16; t=8; dark='08181A'; glow=@('mt')
  pal=@{ lm='78E0D8'; mt='FFFFFF' }
  d={ param($g,$f)
    FFist $g 0 4 $std { param($z, $i, $a, $b, $n)
      if ($z -in 'cuff', 'wrist', 'back' -and ($a - $b) -eq 0) { return '!lmL' }
      FDef $z $a $b $n @{ cuff='lm'; back='lm'; fing='lm'; thumb='lm' } }
    foreach ($s in @(@(12,6), @(13,8), @(12,10))) { WP $g $s[0] $s[1] '!lmL' }
    MStamp $g 3 0 @('..L....', '.LL..L.', '.LD.LL.', 'LLD.LD.', 'LDD.LDD') @{ L='!lmL'; D='!lmD' }
    for ($k = 0; $k -lt 3; $k++) { $ph = WMod ($f + $k) 4; if ($ph -eq 3) { continue }
      $p = MAt 10 9.5 (6 - 1.4 * $ph) ($k * 2.1 - 1.2 + $ph * 0.45); WP $g $p[0] $p[1] '!mt' } } }

# The capstone: a great gauntlet of gold, its cuff flared to points, the four fragments set in a
# cross on the back of the hand and waking one by one, shadowflame flickering round the knuckles (FURY).
$items += @{ n='EternalFury'; W=17; H=15; t=12; dark='1A1208'; glow=@('sf','sfH')
  pal=@{ gd='D0B060'; so='F08030'; vo='30D0B0'; ne='F060D0'; st='60A0FF'; sf='A060FF'; sfH='E0C0FF' }
  d={ param($g,$f)
    $o = @{ cw=4; flare=2; ww=1; bw=4; fing=@(5,6,6,5); tl=4 }
    $gems = @('so', 'vo', 'ne', 'st'); $set = @('7,3', '8,5', '7,7', '6,5')
    FFist $g 0 2 $o { param($z, $i, $a, $b, $n)
      $k = [array]::IndexOf($set, "$a,$b"); if ($z -eq 'back' -and $k -ge 0) { if ($k -eq $f) { return '!' + $gems[$k] + 'L' }; return '!' + $gems[$k] }
      if ($z -eq 'back' -and $a -eq 7 -and $b -eq 5) { return '!gdD' }
      FDef $z $a $b $n @{ cuff='gd'; back='gd'; fing='gd'; thumb='gd' } }
    WP $g 0 0 '!gdL'; WP $g 0 14 '!gdD'
    for ($k = 0; $k -lt 5; $k++) { $y = 2 + 2 * $k + ($k % 2); $long = (($k + $f) % 2) -eq 0
      WP $g $(if ($k -in 0, 4) { 14 } else { 15 }) $y '!sf'; if ($long) { WP $g $(if ($k -in 0, 4) { 15 } else { 16 }) $y '!sfH' } } } }

# ---------------------------------------------------------------------------------------------
$Only = $env:ETERNIA_ONLY
$lightK = 0.50; $rimK = @(0.76, 0.76); $mergeT = 10
$made = @()
# A fist with a design of its own in tools/weapons (D-069) is drawn by node tools/gen_weapons.js and
# is skipped here.
$byJs = @(Get-ChildItem (Join-Path $PSScriptRoot 'weapons') -Filter *.js | % { [regex]::Matches((Get-Content -Raw $_.FullName), 'path:\s*"[^"]*/(\w+)"') | % { $_.Groups[1].Value } })
foreach ($s in $items) {
  if ($Only -and -not (($Only -split ',') -contains $s.n)) { continue }
  if ($byJs -contains $s.n) { continue }
  $tones = WTones $s.pal $lightK
  $frames = @()
  for ($f=0;$f -lt 4;$f++){
    # A part whose colour changes frame by frame keeps its frame-0 rim: an outline never flickers.
    $pal = WCopyPal $tones; $ol = @{}
    if ($s.fr) { foreach ($k in $s.fr.Keys) { $pal[$k] = $s.fr[$k][$f]; if (-not ($s.glow -ccontains $k)) { $pal[$k + '~rim'] = $tones[$k]; $ol[$k] = $k + '~rim' } } }
    $g = WGrid ($s.W + 2) ($s.H + 2)
    & $s.d $g $f
    $g = WShade $g
    $g = WOutline $g $s.glow
    $frames += (WRender $g $pal $s.dark $ol $rimK)
  }
  WMerge $frames $mergeT
  $sheet = WStack $frames; foreach ($b in $frames) { $b.Dispose() }
  $sheet.Save((Join-Path $fistDir ($s.n + ".png")), [System.Drawing.Imaging.ImageFormat]::Png)
  $made += @{ N=$s.n; B=$sheet; F=4; FH=[int]($sheet.Height / 4) }
  Write-Host ("  {0,-24} {1}x{2} a frame   (`"{0}`", 4, {3})," -f $s.n, $sheet.Width, ($sheet.Height / 4), $s.t)
}
$prev = Join-Path $env:TEMP "eternia_fists_preview.png"
WPreview $made $prev 3
foreach ($m in $made) { $m.B.Dispose() }
Write-Host ("{0} fist weapons (preview: {1})" -f $made.Count, $prev)

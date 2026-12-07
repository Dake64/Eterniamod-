$ErrorActionPreference="Stop"
. (Join-Path $PSScriptRoot "sprite-kit.ps1")

# tools/gen_summons.ps1 -- sprites for the 23 minions: the Beast Tamer's pack (6), the Advanced
# Summoner's legion (6), the Tech Summoner's drones (6) and the Necromancer's undead (5).
#
# Until now every one of them was drawn with a placeholder (the Summoner Soul icon, or one
# shared skeleton), so a wolf, a golem and a drone were the same blob in play. Each family
# has its own silhouette language, each member its own body and palette, and every sheet is
# 4 frames stacked (Main.projFrames = 4): a run cycle for the pack, a flap for the wyvern, a
# hover/flicker for spirits, a rotor blur and blinking lights for drones, a shamble for the
# undead. All facing RIGHT (spriteDirection flips them), at Terraria's 2x2 pixel scale.
# Measured off decoded vanilla minions for size only: 28-56 texture px a side, 3-8 frames.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_summons.ps1

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)
$summ = Join-Path $repoRoot "Content\Projectiles\Summoner"
$necro = Join-Path $repoRoot "Content\Projectiles\Necromancer"

# ---- shared motion tables (4 frames) -----------------------------------------------------
$runF = @(3,1,-3,-1)      # front feet: forward, gathering, back, gathering
$runB = @(-3,-1,3,-1)     # back feet, the opposite phase
$bobT = @(0,-1,-1,0)      # the body lifts while the legs gather
$hover = @(0,-1,0,1)      # a slow float

# A four-legged runner. $s: body/head/legs/tail/ears spec; $f: frame. Far legs first (dark),
# then tail and body, then near legs, then the head, so everything overlaps the vanilla way.
function Quadruped($g,$f,$s){
  $bob = $bobT[$f]
  $fdx = $runF[$f]; $bdx = $runB[$f]
  $lt = $s.legTop + $bob; $len = $s.legLen; $th = $s.legTh
  $lift = 0.6
  # far legs (the other side of the body), slightly behind and darker
  Seg $g ($s.shoulder+1.5) $lt ($s.shoulder+1.5-$fdx*0.8) ($lt+$len-[Math]::Abs($fdx)*$lift) $th 'far'
  Seg $g ($s.hip+1.5) $lt ($s.hip+1.5-$bdx*0.8) ($lt+$len-[Math]::Abs($bdx)*$lift) $th 'far'
  if ($s.tail) { $t=$s.tail; Seg $g $t[0] ($t[1]+$bob) $t[2] ($t[3]+$bob+$s.tailBob*(($f % 2)*2-1)) $t[4] 'body' }
  if ($s.tailTuft) { $t=$s.tailTuft; Ellipse $g $t[0] ($t[1]+$bob+$s.tailBob*(($f % 2)*2-1)) $t[2] $t[3] 'belly' }
  $b=$s.body; Ellipse $g $b[0] ($b[1]+$bob) $b[2] $b[3] 'body'
  if ($s.chest) { $c=$s.chest; Ellipse $g $c[0] ($c[1]+$bob) $c[2] $c[3] 'body' }
  if ($s.belly) { $c=$s.belly; Ellipse $g $c[0] ($c[1]+$bob) $c[2] $c[3] 'belly' }
  if ($s.mane) { Poly $g ($s.mane | ForEach-Object -Begin {$i=0} -Process { if ($i % 2 -eq 1) { $_+$bob } else { $_ }; $i++ }) 'dark' }
  # near legs
  Seg $g $s.shoulder $lt ($s.shoulder+$fdx) ($lt+$len-[Math]::Abs($fdx)*$lift) $th 'body'
  Seg $g $s.hip $lt ($s.hip+$bdx) ($lt+$len-[Math]::Abs($bdx)*$lift) $th 'body'
  if ($s.paws) { Px $g ($s.shoulder+$fdx+0.5) ($lt+$len-[Math]::Abs($fdx)*$lift+0.4) 'dark'; Px $g ($s.hip+$bdx+0.5) ($lt+$len-[Math]::Abs($bdx)*$lift+0.4) 'dark' }
  # head
  foreach ($e in $s.earsBack) { Poly $g ($e | ForEach-Object -Begin {$i=0} -Process { if ($i % 2 -eq 1) { $_+$bob } else { $_ }; $i++ }) 'far' }
  $hd=$s.head; Ellipse $g $hd[0] ($hd[1]+$bob) $hd[2] $hd[3] 'body'
  if ($s.muzzle) { $m=$s.muzzle; Ellipse $g $m[0] ($m[1]+$bob) $m[2] $m[3] $s.muzzleKey }
  foreach ($e in $s.ears) { Poly $g ($e | ForEach-Object -Begin {$i=0} -Process { if ($i % 2 -eq 1) { $_+$bob } else { $_ }; $i++ }) 'body' }
  if ($s.earsInner) { foreach ($p in $s.earsInner) { Px $g $p[0] ($p[1]+$bob) 'belly' } }
  if ($s.nose) { Px $g $s.nose[0] ($s.nose[1]+$bob) 'dark' }
  if ($s.mouth) { $m=$s.mouth; Seg $g $m[0] ($m[1]+$bob) $m[2] ($m[3]+$bob) 0.8 'dark' }
  Px $g $s.eye[0] ($s.eye[1]+$bob) 'eye'
  if ($s.extra) { & $s.extra $g $f $bob }
}

$creatures = @(
 # ============================== THE PACK (Beast Tamer) ==================================
 @{ n='WolfMinion'; dir=$summ; w=22; h=16; outline='161A22'
    pal=@{ body=(Tone '6E7A8A'); far=(Tone '4A5462' 0.2 0.3); belly=(Tone 'B0B8C2' 0.3 0.25); dark='2A2E36'; eye='F0B030' }
    draw={ param($g,$f) Quadruped $g $f @{
      body=@(10.5,8,6.5,3.2); chest=@(14.5,8.4,3,3); belly=@(10.5,9.6,4.8,1.4)
      head=@(17.5,5.6,3,2.6); muzzle=@(20.2,6.4,1.9,1.3); muzzleKey='belly'; nose=@(21.5,6); mouth=@(19.5,7.4,21,7.4)
      ears=@(,@(16,4,17.2,0.6,18.4,3.6)); earsBack=@(,@(18.2,3.6,19.2,1.4,20,3.8)); earsInner=@(,@(17.2,2.6))
      eye=@(18.6,5); shoulder=14.5; hip=7; legTop=9.5; legLen=5.5; legTh=1.6; paws=$true
      tail=@(4.5,7.2,1.6,4.2,2.0); tailBob=0.6; tailTuft=@(1.8,4.0,1.6,1.3) } } },
 @{ n='BoarMinion'; dir=$summ; w=24; h=17; outline='1E1410'
    pal=@{ body=(Tone '7A4A32'); far=(Tone '52301E' 0.2 0.3); belly=(Tone 'C89078' 0.3 0.25); dark='2E1A12'; eye='E04040'; tusk='F4ECD4' }
    draw={ param($g,$f) Quadruped $g $f @{
      body=@(11,9.2,7.8,4.4); chest=@(16,9.6,4,4.2); belly=@(11,11.4,5.5,1.6)
      head=@(18.8,8.2,3.8,3.4); muzzle=@(22,9.2,1.7,1.3); muzzleKey='belly'; nose=@(23,9); mouth=@(21,10.4,22.4,10.4)
      ears=@(,@(16.6,5.4,17.6,3.2,18.8,5.6)); earsBack=@(); earsInner=@()
      mane=@(5,5.6,7,4.4,8.5,5.4,10,4.2,11.5,5.2,13,4.2,14.5,5.4,16,4.6,17,5.8,14,6.4,8,6.4)
      eye=@(19.8,7.4); shoulder=15.5; hip=8; legTop=12; legLen=4.4; legTh=1.8; paws=$true
      tail=@(3.6,7.4,1.4,5.2,1.0); tailBob=0.5
      extra={ param($g,$f,$bob) Seg $g 20.6 (10.4+$bob) 20.2 (12.2+$bob) 1.0 'tusk'; Seg $g 22.2 (10.6+$bob) 22.8 (12+$bob) 0.9 'tusk' } } } },
 @{ n='BearMinion'; dir=$summ; w=26; h=23; outline='16100A'
    pal=@{ body=(Tone '5A3A24'); far=(Tone '3E2818' 0.2 0.3); belly=(Tone 'A08058' 0.3 0.25); dark='1E140C'; eye='F0C040'; tusk='EAE2D2' }
    draw={ param($g,$f) Quadruped $g $f @{
      body=@(12,12.5,8.4,6.2); chest=@(18,12.6,4.6,5.6); belly=@(12,15.4,5.5,2.2)
      head=@(20,7.2,4.2,3.6); muzzle=@(23.2,8.4,2.1,1.6); muzzleKey='belly'; nose=@(24.6,8); mouth=@(22.4,9.6,24,9.6)
      ears=@(@(16.6,5.2,17.2,3,18.8,4.4),@(20.6,4.2,22,2.8,22.8,4.8)); earsBack=@(); earsInner=@(@(17.4,4),@(21.6,3.8))
      eye=@(21.2,6.4); shoulder=17.5; hip=8.5; legTop=16; legLen=6.2; legTh=3; paws=$false
      # the claws, only under a paw that is down: on the frame where the legs lift they hung in the air (2026-12-05)
      extra={ param($g,$f,$bob) $fdx=$runF[$f]; $bdx=$runB[$f]; foreach ($p in @(@((17.5+$fdx),22.2),@((8.5+$bdx),22.2))) { foreach ($dx in -1,1) { $cx=[int][Math]::Floor($p[0]+$dx); if ((At $g $cx 21) -ne '') { Px $g $cx $p[1] 'tusk' } } } } } } },
 @{ n='SabertoothMinion'; dir=$summ; w=25; h=17; outline='2A1A0A'
    pal=@{ body=(Tone 'C08A46'); far=(Tone '8A6030' 0.2 0.3); belly=(Tone 'DCB878' 0.25 0.2); dark='4A2E14'; eye='60E060'; tusk='FFFFFF' }
    draw={ param($g,$f) Quadruped $g $f @{
      body=@(11,9,7.4,3.6); chest=@(15.5,9.2,3.4,3.4); belly=@(12,11.2,4,0.9)
      head=@(18.8,6.4,3.6,3); muzzle=@(21.6,7.6,1.9,1.4); muzzleKey='belly'; nose=@(23,7.2); mouth=@(20.6,8.8,22.4,8.8)
      ears=@(,@(16.4,4.6,17.4,2.4,18.6,4.6)); earsBack=@(,@(19,4.4,20,2.8,20.8,4.8)); earsInner=@(,@(17.4,4))
      eye=@(19.8,5.8); shoulder=15.5; hip=7.5; legTop=10.5; legLen=5.5; legTh=1.8; paws=$true
      tail=@(4,8,0.8,3.2,1.4); tailBob=0.8
      extra={ param($g,$f,$bob) Seg $g 20.8 (9+$bob) 20.6 (12+$bob) 1.0 'tusk'; Seg $g 22.4 (9+$bob) 22.6 (11.6+$bob) 1.0 'tusk'
        foreach ($p in @(@(8,9.6),@(11.5,10.2),@(14.5,9.4))) { Px $g $p[0] ($p[1]+$bob) 'dark' } } } } },
 @{ n='RaptorMinion'; dir=$summ; w=24; h=19; outline='0E1A0C'
    pal=@{ body=(Tone '4E8A3E'); far=(Tone '32602A' 0.2 0.3); belly=(Tone 'C8C890' 0.3 0.25); dark='1C3418'; eye='F0E040'; tusk='FFFFFF' }
    draw={ param($g,$f)
      $bob=$bobT[$f]; $fdx=$runF[$f]; $bdx=$runB[$f]
      # far leg: thigh then shin, one phase behind the near leg
      Seg $g 12 (11.5+$bob) (13.2-$bdx*0.5) (14.4+$bob) 2.2 'far'; Seg $g (13.2-$bdx*0.5) (14.4+$bob) (12.6-$bdx) (18+$bob-[Math]::Abs($bdx)*0.3) 1.4 'far'
      # tail, body, neck, head
      Poly $g @(6,(8+$bob),6.5,(11+$bob),0.5,(9.6+$bob-$fdx*0.15),0.2,(8.4+$bob-$fdx*0.15)) 'body'
      Ellipse $g 11 (9.6+$bob) 6 3.1 'body'
      Ellipse $g 11.4 (11.2+$bob) 4 1.4 'belly'
      Seg $g 15.4 (8.4+$bob) 17.8 (4+$bob) 2.6 'body'
      Ellipse $g 19.2 (3.4+$bob) 3.6 1.9 'body'
      Poly $g @(19,(4.4+$bob),23,(4.2+$bob),22,(6+$bob),19.6,(5.6+$bob)) 'belly'   # jaw
      Px $g 21.4 (5.4+$bob) 'tusk'; Px $g 20.2 (5.6+$bob) 'tusk'
      Px $g 20 (3+$bob) 'eye'
      # near leg with a knee, foot claws
      Seg $g 10 (11.5+$bob) (11.4+$fdx*0.5) (14.6+$bob) 2.4 'body'; Seg $g (11.4+$fdx*0.5) (14.6+$bob) (11+$fdx) (18.2+$bob-[Math]::Abs($fdx)*0.3) 1.5 'body'
      Px $g (11.6+$fdx) (18.3+$bob-[Math]::Abs($fdx)*0.3) 'tusk'
      # small arms
      Seg $g 14.6 (9.6+$bob) (16.4+$fdx*0.2) (11.2+$bob) 1.1 'body'
      # stripes down the back
      foreach ($x in @(8,10.5,13)) { Seg $g $x (7+$bob) ($x+0.6) (8.6+$bob) 0.9 'dark' } } },
 @{ n='WyvernMinion'; dir=$summ; w=28; h=22; outline='120E24'
    pal=@{ body=(Tone '4A3A8A'); far=(Tone '30265A' 0.2 0.3); belly=(Tone '8A7AC0' 0.3 0.25); wing=(Tone 'A02A4A' 0.28 0.35); dark='1A1030'; eye='F0F060'; tusk='E8E0D0' }
    draw={ param($g,$f)
      $bob=$hover[$f]*0.5
      $wy=@(0.5,4,8.5,4)[$f]                 # wing tip: up, mid, down, mid
      # far wing (behind the body)
      Poly $g @(15,(9+$bob),9,($wy+$bob),4.5,($wy+2.5+$bob),9.5,(8.5+$bob),13,(10+$bob)) 'far'
      # tail and body
      Seg $g 7 (12+$bob) 1.2 (15.5+$bob+$hover[$f]*0.4) 1.8 'body'
      Poly $g @(1.6,(14+$bob),0,(12.6+$bob),0.2,(17.6+$bob)) 'wing'
      Ellipse $g 13 (12.2+$bob) 7.2 3.6 'body'
      Ellipse $g 13.4 (13.8+$bob) 5 1.5 'belly'
      # legs tucked
      Seg $g 10 (15+$bob) 9.2 (17.6+$bob) 1.4 'far'; Seg $g 15 (15+$bob) 15.6 (17.8+$bob) 1.4 'body'
      # neck and head
      Seg $g 18.4 (10.6+$bob) 22.4 (5.4+$bob) 3 'body'
      Ellipse $g 23.6 (4.4+$bob) 3.4 2.2 'body'
      Poly $g @(24,(5.2+$bob),27.6,(5.4+$bob),26.4,(6.6+$bob),23.6,(6.4+$bob)) 'belly'
      Seg $g 22.4 (2.8+$bob) 20.6 (0.6+$bob) 1.2 'tusk'; Seg $g 24 (2.4+$bob) 23.2 (0.4+$bob) 1.0 'tusk'
      Px $g 24.4 (3.6+$bob) 'eye'; Px $g 26.2 (5.8+$bob) 'tusk'
      # near wing: membrane and its leading bone
      Poly $g @(13,(9.4+$bob),8,($wy+1+$bob),3,($wy+4+$bob),8.5,(9.4+$bob),11.5,(10.6+$bob)) 'wing'
      Seg $g 13.4 (9.4+$bob) 4.2 ($wy+2.2+$bob) 1.5 'body'
      Seg $g 8.4 ($wy+1.6+$bob) 6 (7.4+$bob) 0.9 'dark' } },

 # ============================== THE LEGION (Advanced Summoner) =========================
 @{ n='WispMinion'; dir=$summ; w=11; h=12; outline='5A2A9A'
    pal=@{ flame=(Tone 'B070FF' 0.3 0.3); core='F0E0FF'; eye='FFFFFF' }; noRim=@('core')
    draw={ param($g,$f)
      $flick=@(0,1.2,0.4,1.6)[$f]
      Poly $g @(2.2,7,5.5,(0.4+$flick),8.8,7) 'flame'
      Ellipse $g 5.5 7.6 3.6 3.5 'flame'
      Poly $g @(4.4,10,5.5,(11.8-$flick*0.4),6.6,10) 'flame'
      Ellipse $g 5.5 8.2 1.7 1.8 'core'
      Px $g 4.2 7 'eye'; Px $g 6.4 7 'eye' } },
 @{ n='SpiritSoldierMinion'; dir=$summ; w=15; h=19; outline='2A2A5A'
    pal=@{ body=(Tone '8A80D0' 0.3 0.3); metal=(Tone 'A8B0C0'); dark='1A1A30'; eye='C0FFFF'; blade='D8F4FF' }; noRim=@()
    draw={ param($g,$f)
      $bob=$hover[$f]*0.5; $wig=@(0,1,0,-1)[$f]
      # spectral tail, then torso, pauldrons, helmet
      Poly $g @(4.5,(12+$bob),10.5,(12+$bob),(9.5+$wig),(18+$bob),7.5,(15.5+$bob),(5.5-$wig),(18.4+$bob)) 'body'
      Poly $g @(3.2,(7+$bob),11.8,(7+$bob),11,(13+$bob),4,(13+$bob)) 'body'
      Seg $g 12 (9+$bob) 13.8 (3.2+$bob) 1.3 'blade'; Seg $g 11.2 (9.6+$bob) 12.8 (9.2+$bob) 1.2 'metal'
      Ellipse $g 3.4 (8+$bob) 1.8 1.5 'metal'; Ellipse $g 11.4 (8+$bob) 1.8 1.5 'metal'
      Ellipse $g 7.5 (4+$bob) 3.6 3.3 'metal'
      Box $g 5.2 (4+$bob) 10 (4.6+$bob) 'dark'
      Px $g 6.2 (4+$bob) 'eye'; Px $g 8.8 (4+$bob) 'eye'
      Seg $g 7.5 (0.8+$bob) 7.5 (3+$bob) 1.2 'body' } },
 @{ n='ArcaneConstructMinion'; dir=$summ; w=17; h=17; outline='202030'
    pal=@{ stone=(Tone '8A8A96'); dark='38384A'; rune=@('C080FF','E0B0FF','C080FF','9A50E0'); eye='D0A0FF' }; noRim=@('rune')
    draw={ param($g,$f)
      $bob=$hover[$f]*0.5; $orb=@(0,1,2,1)[$f]
      Box $g 6 (1+$bob) 10 (4+$bob) 'stone'
      Box $g 4 (5+$bob) 12 (13+$bob) 'stone'
      Box $g 1.5 (5.5+$bob) 3 (9.5+$bob) 'stone'; Box $g 13 (5.5+$bob) 14.5 (9.5+$bob) 'stone'
      Box $g 7 (2+$bob) 9 (2+$bob) 'eye'
      # the rune on the chest, its glow pulsing over the frames
      Px $g 8 (7+$bob) 'rune'; Px $g 8 (8+$bob) 'rune'; Px $g 8 (9+$bob) 'rune'; Px $g 7 (8+$bob) 'rune'; Px $g 9 (8+$bob) 'rune'; Px $g 8 (11+$bob) 'rune'
      Seg $g 5 (11.5+$bob) 6.5 (12.5+$bob) 0.8 'dark'; Seg $g 10.5 (6+$bob) 11.5 (7.5+$bob) 0.8 'dark'
      # orbiting fragments
      Box $g 0 (12+$orb) 1 (13+$orb) 'stone'; Box $g 15 (11-$orb) 16 (12-$orb) 'stone'; Box $g 3 (15.5-$orb*0.5) 4 (16-$orb*0.5) 'stone' } },
 @{ n='FusionGolemMinion'; dir=$summ; w=20; h=20; outline='16161E'
    pal=@{ stone=(Tone '6A6A78'); dark='2A2A34'; core='FFB040'; hot=@('FF6020','FFD080','FF8030','FFF0A0'); eye='FFB040' }; noRim=@('core','hot')
    draw={ param($g,$f)
      $bob=$hover[$f]*0.5
      Box $g 7 (1+$bob) 12 (5+$bob) 'stone'
      Box $g 4 (6+$bob) 15 (16+$bob) 'stone'
      Box $g 1 (7+$bob) 3 (14+$bob) 'stone'; Box $g 16 (7+$bob) 18 (14+$bob) 'stone'
      Box $g 0.5 (13+$bob) 3.5 (15.5+$bob) 'stone'; Box $g 15.5 (13+$bob) 18.5 (15.5+$bob) 'stone'
      Box $g 5 (17+$bob) 8 (19+$bob) 'stone'; Box $g 11 (17+$bob) 14 (19+$bob) 'stone'
      Box $g 8 (2.5+$bob) 11 (2.5+$bob) 'eye'
      Ellipse $g 9.5 (11+$bob) 2.7 2.7 'core'
      Ellipse $g 9.5 (11+$bob) 1.3 1.3 'hot'
      foreach ($p in @(@(6,8),@(6,9),@(13,13),@(13,14),@(12,15))) { Px $g $p[0] ($p[1]+$bob) 'dark' } } },
 @{ n='ArcSentinelMinion'; dir=$summ; w=15; h=15; outline='102040'
    pal=@{ metal=(Tone '3A6AA0'); ring=(Tone '6A9AD0' 0.3 0.3); eyew='FFFFFF'; iris='2060E0'; pupil='081030'; arc=@('A0F0FF','E0FFFF','A0F0FF','60C0FF') }; noRim=@('arc')
    draw={ param($g,$f)
      $bob=$hover[$f]*0.5
      Ellipse $g 7.5 (8+$bob) 7.2 2.2 'ring'
      Ellipse $g 7.5 (7.5+$bob) 5 5 'metal'
      Ellipse $g 8.6 (7.2+$bob) 2.3 2.3 'eyew'
      Ellipse $g 9.2 (7.2+$bob) 1.3 1.3 'iris'
      Px $g 9.4 (7+$bob) 'pupil'
      $a=@(@(2,1,4,3),@(11,0.6,9.4,2.6),@(1.4,3,3.6,4.2),@(12.6,2,10.6,3.6))[$f]
      Seg $g $a[0] ($a[1]+$bob) $a[2] ($a[3]+$bob) 0.9 'arc'
      Px $g 7.5 (1.4+$bob+($f % 2)*0.6) 'arc'; Px $g (4+$f) (0.8+$bob) 'arc' } },
 # The Phantom Lancer (D-052 step 5, 2026-12-06): a spectral knight trailing a ghost's tail, its
 # lance couched and pointing ahead -- the head glows, the tail streams.
 @{ n='PhantomLancerMinion'; dir=$summ; w=21; h=17; outline='16223A'
    pal=@{ body=(Tone '7A9AD0' 0.3 0.3); metal=(Tone 'B0C4DC'); dark='14203A'; eye='E0FFFF'; lance=@('C8F0FF','F0FFFF','C8F0FF','A0E0FF') }; noRim=@('lance')
    draw={ param($g,$f)
      $bob=$hover[$f]*0.5; $wig=@(0,1,0,-1)[$f]
      # the ghost's tail streaming back, then the torso, the pauldron and the helm
      Poly $g @(4.5,(9+$bob),10,(9+$bob),(8+$wig),(15.6+$bob),5.6,(13+$bob),(1.6-$wig),(15.8+$bob)) 'body'
      Poly $g @(4,(4.4+$bob),11.2,(4.4+$bob),10.4,(10.2+$bob),4.6,(10.2+$bob)) 'body'
      Ellipse $g 10.4 (5.6+$bob) 2 1.7 'metal'
      Ellipse $g 7.6 (2.8+$bob) 3.2 2.7 'metal'
      Box $g 7.8 (2.4+$bob) 10.4 (3.2+$bob) 'dark'
      Px $g 9.2 (2.8+$bob) 'eye'
      # the lance, couched: the shaft, then its glowing head
      Seg $g 2.6 (9+$bob) 16.4 (6.6+$bob) 1.5 'metal'
      Poly $g @(15.6,(5+$bob),20.6,(6.2+$bob),15.6,(8+$bob)) 'lance' } },
 @{ n='SingularityWraithMinion'; dir=$summ; w=19; h=19; outline='0A0814'
    pal=@{ cloak=(Tone '2A2240' 0.28 0.4); trim='8040C0'; void='080610'; eye='FF60FF'; halo=@('9050E0','B080FF','9050E0','7030C0'); core='FFFFFF' }; noRim=@('halo','core')
    draw={ param($g,$f)
      $bob=$hover[$f]*0.5; $tat=@(0,1,0,-1)[$f]
      Poly $g @(5,(7+$bob),14,(7+$bob),16.4,(15+$bob),13,(18.5+$bob+$tat),11.6,(15+$bob),9.5,(18.2+$bob-$tat),7.6,(15+$bob),5.4,(18.4+$bob+$tat),2.6,(15+$bob)) 'cloak'
      Ellipse $g 9.5 (11.2+$bob) 3.2 3.2 'halo'
      Ellipse $g 9.5 (11.2+$bob) 1.8 1.8 'core'
      Seg $g 4.2 (9+$bob) 3 (15+$bob) 0.8 'trim'; Seg $g 14.8 (9+$bob) 16 (15+$bob) 0.8 'trim'
      Ellipse $g 9.5 (5+$bob) 4.2 3.8 'cloak'
      Ellipse $g 10.4 (5.8+$bob) 2.4 2 'void'
      Px $g 9.6 (5.4+$bob) 'eye'; Px $g 11.6 (5.4+$bob) 'eye' } },

 # ============================== THE FLEET (Tech Summoner) ==============================
 @{ n='ScoutDrone'; dir=$summ; w=15; h=12; outline='1E2428'
    pal=@{ hull=(Tone 'A0A8B0'); dark='3A424A'; rotor='7A8890'; lens='40E0FF'; led=@('FF4040','601818','FF4040','601818') }; noRim=@('rotor')
    draw={ param($g,$f)
      $bob=$hover[$f]*0.5; $spin=@(0,1,2,1)[$f]
      # rotor arms and blades (the blur changes width each frame)
      Seg $g 4 (5.4+$bob) 2.2 (3.2+$bob) 1.0 'dark'; Seg $g 11 (5.4+$bob) 12.8 (3.2+$bob) 1.0 'dark'
      Seg $g (0.4+$spin*0.5) (2.6+$bob) (4.6-$spin*0.5) (2.6+$bob) 1.0 'rotor'; Seg $g (10.4+$spin*0.5) (2.6+$bob) (14.6-$spin*0.5) (2.6+$bob) 1.0 'rotor'
      Ellipse $g 7.5 (7.4+$bob) 4.4 2.6 'hull'
      Ellipse $g 10 (7.4+$bob) 1.5 1.5 'lens'
      Px $g 5 (7+$bob) 'led'
      Seg $g 5 (10+$bob) 6 (11.2+$bob) 0.9 'dark'; Seg $g 10 (10+$bob) 9 (11.2+$bob) 0.9 'dark' } },
 @{ n='RepeaterDrone'; dir=$summ; w=16; h=14; outline='1C2020'
    pal=@{ hull=(Tone '6A7078'); dark='2A3034'; rotor='9AA4AA'; gun=(Tone '3E4448' 0.3 0.3); led=@('FF9020','FF9020','7A4010','FF9020'); flash=@('FFE080','','FFE080','') }; noRim=@('rotor','flash')
    draw={ param($g,$f)
      $bob=$hover[$f]*0.5; $spin=@(0,1,2,1)[$f]
      Seg $g 7.5 (3.6+$bob) 7.5 (5.2+$bob) 1.0 'dark'
      Seg $g (2.6+$spin*0.6) (3+$bob) (12.4-$spin*0.6) (3+$bob) 1.0 'rotor'
      Ellipse $g 7 (8+$bob) 4.8 3 'hull'
      Box $g 5 (10+$bob) 8 (12+$bob) 'dark'
      Seg $g 10 (6.8+$bob) 14.6 (6.8+$bob) 1.2 'gun'; Seg $g 10 (9.2+$bob) 14.6 (9.2+$bob) 1.2 'gun'
      if ($f % 2 -eq 0) { Px $g 15.2 (6.8+$bob) 'flash'; Px $g 15.2 (9.2+$bob) 'flash' }
      Px $g 4 (7.6+$bob) 'led' } },
 @{ n='TeslaDrone'; dir=$summ; w=15; h=15; outline='182028'
    pal=@{ hull=(Tone '6A7A90'); dark='283038'; rotor='A0B0C0'; copper=(Tone 'C07A40'); metal=(Tone 'C0C8D0'); arc=@('80E0FF','FFFFFF','80E0FF','40A0FF') }; noRim=@('rotor','arc')
    draw={ param($g,$f)
      $bob=$hover[$f]*0.5; $spin=@(0,1,2,1)[$f]
      Seg $g (0.6+$spin*0.5) (7+$bob) (4.4-$spin*0.5) (7+$bob) 1.0 'rotor'; Seg $g (10.6+$spin*0.5) (7+$bob) (14.4-$spin*0.5) (7+$bob) 1.0 'rotor'
      Seg $g 3.5 (7.6+$bob) 5 (9.4+$bob) 1.0 'dark'; Seg $g 11.5 (7.6+$bob) 10 (9.4+$bob) 1.0 'dark'
      Ellipse $g 7.5 (10.6+$bob) 4.6 2.8 'hull'
      Box $g 6 (4+$bob) 9 (8+$bob) 'copper'
      foreach ($y in @(5,7)) { Seg $g 6 ($y+$bob) 9 ($y+$bob) 0.6 'dark' }
      Ellipse $g 7.5 (2.6+$bob) 1.9 1.9 'metal'
      $a=@(@(9.5,1,12,0.4),@(5.5,1,3,0.2),@(9.6,1.6,11.6,3.4),@(5.4,1.4,3.4,3))[$f]
      Seg $g $a[0] ($a[1]+$bob) $a[2] ($a[3]+$bob) 0.9 'arc'
      Px $g 4 (10.2+$bob) 'arc'; Px $g 11 (10.2+$bob) 'arc' } },
 @{ n='RailDrone'; dir=$summ; w=19; h=12; outline='141820'
    pal=@{ hull=(Tone '50586A'); dark='202630'; rotor='8A94A4'; rail=(Tone 'A0B0C0'); lens='FF4040'; charge=@('','FFE0A0','FFFFFF','FFE0A0') }; noRim=@('rotor','charge')
    draw={ param($g,$f)
      $bob=$hover[$f]*0.5; $spin=@(0,1,2,1)[$f]
      Seg $g 6 (2.4+$bob) 6 (4+$bob) 1.0 'dark'
      Seg $g (1.6+$spin*0.6) (1.8+$bob) (10.4-$spin*0.6) (1.8+$bob) 1.0 'rotor'
      Poly $g @(2,(5+$bob),0.2,(3.4+$bob),0.4,(9+$bob),2.4,(8+$bob)) 'hull'   # tail fin
      Ellipse $g 6.5 (6.8+$bob) 4.6 2.8 'hull'
      Seg $g 9 (6.4+$bob) 18 (6.4+$bob) 1.6 'rail'
      Seg $g 9.5 (5.2+$bob) 12.5 (5.2+$bob) 0.8 'dark'
      Px $g 6 (5.6+$bob) 'lens'
      if ($f -gt 0) { Px $g 18 (6.4+$bob) 'charge'; if ($f -eq 2) { Px $g 17 (5.6+$bob) 'charge'; Px $g 17 (7.2+$bob) 'charge' } } } },
 @{ n='PlasmaDrone'; dir=$summ; w=17; h=15; outline='202838'
    pal=@{ hull=(Tone 'B0C0D0'); dark='3A4656'; rotor='C8D4E0'; plasma=@('FF7040','FF9060','FF7040','E05030'); hot=@('FFD080','FFF0C0','FFD080','FFC060'); led='40E0FF' }; noRim=@('rotor','plasma','hot')
    draw={ param($g,$f)
      $bob=$hover[$f]*0.5; $spin=@(0,1,2,1)[$f]
      Seg $g 5 (4+$bob) 4 (2.4+$bob) 1.0 'dark'; Seg $g 11 (4+$bob) 12 (2.4+$bob) 1.0 'dark'
      Seg $g (1.6+$spin*0.5) (2+$bob) (6.4-$spin*0.5) (2+$bob) 1.0 'rotor'; Seg $g (9.6+$spin*0.5) (2+$bob) (14.4-$spin*0.5) (2+$bob) 1.0 'rotor'
      Ellipse $g 7.5 (8.2+$bob) 5.2 3.2 'hull'
      Box $g 4 (11+$bob) 11 (12.4+$bob) 'dark'
      Ellipse $g 12.4 (8.4+$bob) 2.8 2.6 'plasma'
      Ellipse $g 12.6 (8.4+$bob) 1.3 1.2 'hot'
      Px $g 4 (7.6+$bob) 'led'; Px $g 6 (7.6+$bob) 'led' } },
 @{ n='OmegaDrone'; dir=$summ; w=20; h=18; outline='0E0E14'
    pal=@{ hull=(Tone '2E2E38' 0.3 0.4); gold=(Tone 'E0B040'); dark='141418'; rotor='C0C0C8'; led=@('60F0FF','B0FFFF','60F0FF','2090B0'); flash=@('FFFFFF','','FFFFFF','') }; noRim=@('rotor','led','flash')
    draw={ param($g,$f)
      $bob=$hover[$f]*0.5; $spin=@(0,1,2,1)[$f]
      Seg $g 8 (4.4+$bob) 8 (6+$bob) 1.2 'dark'
      Seg $g (2.6+$spin*0.7) (3.8+$bob) (13.4-$spin*0.7) (3.8+$bob) 1.2 'rotor'
      Poly $g @(3,(6.6+$bob),13,(6.6+$bob),12,(4.4+$bob),10,(5.8+$bob),8,(3.4+$bob),6,(5.8+$bob),4,(4.4+$bob)) 'gold'   # the crest
      Ellipse $g 8 (10.6+$bob) 6.4 3.8 'hull'
      Poly $g @(1.8,(9+$bob),0,(7.4+$bob),0.2,(13.4+$bob),2.4,(12.4+$bob)) 'gold'   # tail fins
      Box $g 5 (14+$bob) 11 (15.6+$bob) 'gold'
      foreach ($y in @(8.6,10.6,12.6)) { Seg $g 12.6 ($y+$bob) 18.6 ($y+$bob) 1.2 'gold'; if ($f % 2 -eq 0) { Px $g 19.2 ($y+$bob) 'flash' } }
      Ellipse $g 7.4 (10.6+$bob) 1.9 1.9 'led'
      Px $g 3.6 (10+$bob) 'led' } },

 # ============================== THE RAISED (Necromancer) ===============================
 @{ n='SkeletonMinion'; dir=$necro; w=16; h=23; outline='2A2418'
    pal=@{ bone=(Tone 'E8E0C8' 0.3 0.3); socket='0C0A08'; glow=@('60FF60','A0FFA0','60FF60','30C030'); dark='4A4030' }; noRim=@('glow')
    draw={ param($g,$f)
      $bob=$hover[$f]*0.5; $dx=@(2,0,-2,0)[$f]; $arm=@(0,1,0,-1)[$f]
      # legs, pelvis, spine, ribs, arms, skull
      Seg $g 7 (16.4+$bob) (6-$dx) (22+$bob) 1.3 'bone'; Seg $g 9 (16.4+$bob) (10+$dx) (22+$bob) 1.3 'bone'
      Box $g 6 (14.4+$bob) 10 (15.6+$bob) 'bone'
      Seg $g 8 (7.6+$bob) 8 (14.6+$bob) 1.3 'bone'
      foreach ($y in @(9,11,13)) { Seg $g 5.4 ($y+$bob) 10.6 ($y+$bob) 0.9 'bone' }
      Seg $g 5.4 (8.6+$bob) (2.6+$arm*0.3) (13.4+$bob+$arm) 1.1 'bone'; Seg $g 10.6 (8.6+$bob) (13.6-$arm*0.3) (12.8+$bob-$arm) 1.1 'bone'
      Ellipse $g 8 (4+$bob) 3.3 3.1 'bone'
      Box $g 6.4 (6.4+$bob) 9.6 (7.6+$bob) 'bone'
      Seg $g 7 (6.6+$bob) 9 (6.6+$bob) 0.6 'dark'
      Px $g 6.4 (4+$bob) 'socket'; Px $g 9.6 (4+$bob) 'socket'; Px $g 6.4 (4+$bob) 'glow'; Px $g 9.6 (4+$bob) 'glow'
      Px $g 8 (5.4+$bob) 'dark' } },
 @{ n='ZombieMinion'; dir=$necro; w=17; h=24; outline='121A10'
    pal=@{ skin=(Tone '6E8A5A'); shirt=(Tone '5A4A6A'); pants=(Tone '3A3A4A' 0.25 0.35); dark='1E2A1A'; eye='F0F060'; hair='2A3020' }; noRim=@()
    draw={ param($g,$f)
      $bob=$hover[$f]*0.5; $dx=@(2,0,-2,0)[$f]; $arm=@(0,0.8,0,-0.8)[$f]
      Seg $g 7 (15.8+$bob) (6-$dx) (22.8+$bob) 2.3 'pants'; Seg $g 10.5 (15.8+$bob) (11.4+$dx) (22.8+$bob) 2.3 'pants'
      Poly $g @(5,(7.6+$bob),12,(7.6+$bob),12.6,(15.4+$bob),10.6,(16.2+$bob),9,(15+$bob),7,(16.4+$bob),4.6,(15.2+$bob)) 'shirt'
      Seg $g 12 (9.2+$bob) 16.4 (9.6+$bob+$arm) 2.0 'skin'; Seg $g 11.8 (11.8+$bob) 16 (12.2+$bob-$arm) 2.0 'skin'
      Ellipse $g 8.6 (4.2+$bob) 3.4 3.3 'skin'
      Poly $g @(5.4,(3+$bob),7,(0.8+$bob),10.4,(0.6+$bob),12,(2.6+$bob),11,(2.4+$bob),8.6,(1.8+$bob),6.2,(3.4+$bob)) 'hair'
      Px $g 7.4 (4+$bob) 'eye'; Px $g 10.2 (4+$bob) 'eye'
      Seg $g 8 (6.2+$bob) 10.4 (6.4+$bob) 0.8 'dark'
      Px $g 4.6 (10+$bob) 'dark'; Px $g 11.6 (13+$bob) 'dark' } },
 @{ n='DemonEyeMinion'; dir=$necro; w=18; h=14; outline='2A1418'
    pal=@{ sclera=(Tone 'E8E4DC' 0.3 0.25); iris=(Tone 'C02020' 0.3 0.3); pupil='080404'; vein='C05060'; nerve=(Tone 'B04050' 0.25 0.3) }; noRim=@()
    draw={ param($g,$f)
      $bob=$hover[$f]*0.5; $wag=@(0,1,0,-1)[$f]
      Seg $g 4 (8+$bob) 0.6 (10.4+$bob+$wag) 1.7 'nerve'
      Ellipse $g 9.8 (7+$bob) 6.4 5.6 'sclera'
      foreach ($v in @(@(5,5,6.6,6.4),@(5.4,9.6,7,8.4),@(8,2.2,8.8,3.6),@(8,11.8,8.8,10.6))) { Seg $g $v[0] ($v[1]+$bob) $v[2] ($v[3]+$bob) 0.7 'vein' }
      Ellipse $g 12.4 (7+$bob) 2.8 2.9 'iris'
      Ellipse $g 12.9 (7+$bob) 1.3 1.4 'pupil' } },
 @{ n='EyeSpiritMinion'; dir=$necro; w=20; h=20; outline='3A6A5A'
    pal=@{ aura=@('7AD6A8','8AE0B8','7AD6A8','6AC098'); sclera=(Tone 'D8ECE8' 0.3 0.2); iris=(Tone '4060C0' 0.3 0.3); pupil='060810'; wisp='A0FFC8' }; noRim=@('aura','wisp')
    draw={ param($g,$f)
      $bob=$hover[$f]*0.5; $pulse=@(0,0.4,0,-0.3)[$f]
      Ellipse $g 10 (10+$bob) (8.6+$pulse) (8.6+$pulse) 'aura'
      foreach ($w in @(@(3,10,0.4,7.2),@(3.6,13,1,15.6),@(16.8,4.2,19.4,2.2))) { Seg $g $w[0] ($w[1]+$bob) $w[2] ($w[3]+$bob-$pulse*2) 1.0 'wisp' }
      Ellipse $g 10 (10+$bob) 6.4 6.1 'sclera'
      Ellipse $g 12.6 (10+$bob) 3.2 3.2 'iris'
      Ellipse $g 13.2 (10+$bob) (1.5+$pulse*0.5) (1.5+$pulse*0.5) 'pupil' } },
 @{ n='GuardianSlimeMinion'; dir=$necro; w=22; h=18; outline='163060'
    pal=@{ slime=(Tone '4080E0' 0.3 0.35); shine='B0D8FF'; dark='183060'; gold=(Tone 'F0D060' 0.3 0.3); gem='E04060' }; noRim=@()
    draw={ param($g,$f)
      $sq=@(@(10,6.6),@(10.6,6.0),@(11,5.5),@(10.6,6.0))[$f]
      $top = 17.4-2*$sq[1]
      Ellipse $g 11 (17.4-$sq[1]) $sq[0] $sq[1] 'slime'
      Ellipse $g (7.4) ($top+2.6) 2 1.1 'shine'
      Px $g 9 ($top+4.4) 'dark'; Px $g 13 ($top+4.4) 'dark'
      Poly $g @(7,($top+1),15,($top+1),14.6,($top-2.6),12.8,($top-0.8),11,($top-3.6),9.2,($top-0.8),7.4,($top-2.6)) 'gold'
      Px $g 11 ($top-0.4) 'gem' } }
)

$made = @()
foreach ($def in $creatures) {
  # per-frame palettes: an entry that is an array picks its colour by frame (pulsing glows)
  $frames = @()
  for ($f=0;$f -lt 4;$f++){
    $g = NewGrid $def.w $def.h
    & $def.draw $g $f
    $pal = @{}
    foreach ($k in $def.pal.Keys) { $v=$def.pal[$k]; if ($v -is [array]) { $pal[$k] = $v[$f] } else { $pal[$k] = $v } }
    # an empty per-frame colour means "not drawn this frame"
    foreach ($k in @($pal.Keys)) { if ($pal[$k] -is [string] -and $pal[$k] -eq '') { for ($y=0;$y -lt $def.h;$y++){ for ($x=0;$x -lt $def.w;$x++){ if ($g[$x,$y] -eq $k) { $g[$x,$y]='' } } }; $pal[$k]='000000' } }
    $noRim = @(); if ($def.noRim) { $noRim = $def.noRim }
    $frames += ,(Finish $g $pal $def.outline $noRim)
  }
  $sheet = Stack $frames
  SavePng $sheet (Join-Path $def.dir ($def.n + ".png"))
  $made += @{N=$def.n;B=$sheet;F=4}
  Write-Host ("  {0,-24} {1}x{2}  (4 frames of {1}x{3})" -f $def.n,$sheet.Width,$sheet.Height,($sheet.Height/4))
}
Montage $made (Join-Path $env:TEMP "eternia_summons_preview.png") 3 3
Write-Host ("{0} minion sheets (preview: {1}\eternia_summons_preview.png)" -f $made.Count,$env:TEMP)

# ---- the fleet's bolt (DroneLaser): a slim energy dart pointing UP, since the projectile
# turns its sprite by velocity angle + PiOver2. Drawn near-white: GetAlpha tints it cyan.
# Four frames stacked (Main.projFrames = 4, 2026-12-05): the tail flickers and the white core
# pulses, brightest at the tip on frames 0 and 2.
$tailY = @(12,11.2,12,10.6); $coreTop = @(1.2,2.0,1.2,2.4); $coreEnd = @(10.6,9.8,10.6,9.2)
$boltFrames = @()
for ($f=0;$f -lt 4;$f++) {
  $g = NewGrid 5 12
  Poly $g @(2.5,0,4.6,3.2,4.4,9,2.5,$tailY[$f],0.6,9,0.4,3.2) 'edge'
  Seg $g 2.5 $coreTop[$f] 2.5 $coreEnd[$f] 1.2 'core'
  $boltFrames += ,(Finish $g @{ edge='9AE6FF'; core='FFFFFF' } '3AA0C8' @('core'))
}
$bolt = Stack $boltFrames
SavePng $bolt (Join-Path $summ "DroneLaser.png")
Write-Host ("  {0,-24} {1}x{2}" -f 'DroneLaser',$bolt.Width,$bolt.Height)

$ErrorActionPreference="Stop"
. (Join-Path $PSScriptRoot "sprite-kit.ps1")

# tools/gen_summons.ps1 -- sprites for the 18 minions: the Advanced Summoner's legion (7), the
# Tech Summoner's drones (6) and the Necromancer's undead (5); also the drones' bolt and their SCRAP. The Beast Tamer's old pack (a
# wolf, a boar, a bear, a sabertooth, a raptor and a wyvern) was deleted on 2026-12-07 (D-053):
# its tamed creatures draw their own vanilla sprite at runtime (TamedCreatureMinion).
#
# Until now every one of them was drawn with a placeholder (the Summoner Soul icon, or one
# shared skeleton), so a wolf, a golem and a drone were the same blob in play. Each family
# has its own silhouette language, each member its own body and palette, and every sheet is
# 4 frames stacked (Main.projFrames = 4): a hover/flicker for spirits, a rotor blur and
# blinking lights for drones, a shamble for the undead. All facing RIGHT (spriteDirection flips
# them), at Terraria's 2x2 pixel scale.
# Measured off decoded vanilla minions for size only: 28-56 texture px a side, 3-8 frames.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_summons.ps1

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)
$summ = Join-Path $repoRoot "Content\Projectiles\Summoner"
$necro = Join-Path $repoRoot "Content\Projectiles\Necromancer"

# ---- shared motion tables (4 frames) -----------------------------------------------------
$hover = @(0,-1,0,1)      # a slow float

$creatures = @(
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
 @{ n='MissileDrone'; dir=$summ; w=19; h=15; outline='181C12'   # post-Plantera (D-054, step 3): a launcher pod of two missiles under an olive hull
    pal=@{ hull=(Tone '5E6A4C'); dark='252A1C'; rotor='A0A898'; rack=(Tone '4A5238'); missile=(Tone 'C8CCB8' 0.25 0.3); tip='F05A30'; led=@('FF6A30','FFB080','FF6A30','C03A18'); flame=@('','FFD060','','FFD060') }; noRim=@('rotor','led','flame','tip')
    draw={ param($g,$f)
      $bob=$hover[$f]*0.5; $spin=@(0,1,2,1)[$f]
      Seg $g 7.5 (2.6+$bob) 7.5 (4.4+$bob) 1.0 'dark'
      Seg $g (2.4+$spin*0.6) (2.2+$bob) (12.6-$spin*0.6) (2.2+$bob) 1.0 'rotor'
      Ellipse $g 7.5 (7.2+$bob) 5 2.6 'hull'
      Box $g 4 (9.6+$bob) 11 (10.6+$bob) 'rack'
      Box $g 3 (11+$bob) 14 (12.6+$bob) 'missile'; Px $g 15 (11.4+$bob) 'tip'; Px $g 15 (12.2+$bob) 'tip'; Px $g 16 (11.8+$bob) 'tip'
      Seg $g 3.4 (11+$bob) 3.4 (12.6+$bob) 0.8 'rack'; Seg $g 8 (11+$bob) 8 (12.6+$bob) 0.8 'rack'
      if ($f % 2 -eq 1) { Px $g 2.2 (11.8+$bob) 'flame' }
      Px $g 10 (6.6+$bob) 'led' } },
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
# Redrawn one by one with codixel (D-078): the legion and the drones belong to gen_weapons.js
# (tools/weapons/LegionStandards.js, DroneKits.js) and are skipped here.
$byJs = @(Get-ChildItem (Join-Path $PSScriptRoot 'weapons') -Filter *.js | % { [regex]::Matches((Get-Content -Raw $_.FullName), 'path:\s*"[^"]*/(\w+)"') | % { $_.Groups[1].Value } })
foreach ($def in $creatures) {
  if ($byJs -contains $def.n) { continue }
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

# ---- the ASSEMBLE suits' shots (D-054, 2026-12-09), four frames each, near-white where the code
# tints them with the suit's colour:
#   SuitBolt   the Scout's, Repeater's and Omega's arm shot: a round head and a tapering tail, a dart
#              pointing UP like the drones' bolt (it turns by velocity + PiOver2);
#   TeslaArc   the Tesla gauntlet's arc: a jagged spark, a new zigzag every frame;
#   PlasmaOrb  the Plasma cannon's ball: a magenta shell whose hot core swells and shrinks;
#   RailBeam   the Rail arm's beam: a long needle pointing UP, its core running the length of it;
#   DroneMissile  the Missile Drone's (and the Missile suit's) rocket pointing UP: an orange nose,
#              an olive body with a band, two fins, its flame flickering. Its own colours (not tinted).
function Save-Shot($name, $frames) {
  $sheet = Stack $frames
  SavePng $sheet (Join-Path $summ "$name.png")
  Write-Host ("  {0,-24} {1}x{2}" -f $name,$sheet.Width,$sheet.Height)
}

$frames = @()
for ($f=0;$f -lt 4;$f++) {
  $g = NewGrid 6 10
  $flick = @(0,0.8,0.2,1.2)[$f]; $pulse = @(0,0.4,0.1,0.5)[$f]
  Ellipse $g 3 3 2.6 2.8 'edge'
  Poly $g @(0.3,3.2,5.7,3.2,4.3,(9.9-$flick),1.7,(9.9-$flick)) 'edge'
  Ellipse $g 3 2.8 (1.1+$pulse) (1.3+$pulse) 'core'
  $frames += ,(Finish $g @{ edge='E8F4FF'; core='FFFFFF' } 'A8C0D0' @('core'))
}
Save-Shot 'SuitBolt' $frames

$zig = @( @(0.6,0.6,4,3,2,4.6,7.4,7.4), @(7.4,0.6,3.6,3.4,6,4.8,0.6,7.4), @(0.6,4,3.2,1.6,4.8,6.4,7.4,3.2), @(4,0.4,2.2,3.6,5.8,4.4,3.6,7.6) )
$frames = @()
for ($f=0;$f -lt 4;$f++) {
  $g = NewGrid 8 8
  $p = $zig[$f]
  Seg $g $p[0] $p[1] $p[2] $p[3] 1.5 'bolt'; Seg $g $p[2] $p[3] $p[4] $p[5] 1.5 'bolt'; Seg $g $p[4] $p[5] $p[6] $p[7] 1.5 'bolt'
  Px $g $p[2] $p[3] 'core'; Px $g $p[4] $p[5] 'core'
  $frames += ,(Finish $g @{ bolt='C8F4FF'; core='FFFFFF' } '3AA0C8' @('core'))
}
Save-Shot 'TeslaArc' $frames

$frames = @()
for ($f=0;$f -lt 4;$f++) {
  $g = NewGrid 12 12
  $pulse = @(0,0.4,0.8,0.4)[$f]
  Ellipse $g 6 6 5.3 5.3 'shell'
  Ellipse $g 6 6 (1.9+$pulse) (1.9+$pulse) 'hot'
  Px $g 4 4 'core'; Px $g 5 3.6 'core'
  $frames += ,(Finish $g @{ shell=(Tone 'F070C0' 0.3 0.3); hot='FFB8E4'; core='FFFFFF' } '7A1E58' @('hot','core'))
}
Save-Shot 'PlasmaOrb' $frames

$frames = @()
for ($f=0;$f -lt 4;$f++) {
  $g = NewGrid 4 16
  $tail = @(15.8,14.8,15.8,14.2)[$f]
  Poly $g @(2,0,3.8,3,3.4,$tail,0.6,$tail,0.2,3) 'edge'
  Seg $g 2 1.2 2 ($tail-1.4) 0.9 'core'
  $frames += ,(Finish $g @{ edge='B8D0FF'; core='FFFFFF' } '4A68C8' @('core'))
}
Save-Shot 'RailBeam' $frames

$frames = @()
for ($f=0;$f -lt 4;$f++) {
  $g = NewGrid 8 15
  $fl = @(0,1.2,0.5,1.6)[$f]
  Poly $g @(4,0,6.2,3.4,1.8,3.4) 'tip'
  Box $g 2 3.2 6 9.6 'body'
  Seg $g 2.2 6 5.8 6 0.9 'band'
  Poly $g @(2,7,0.2,11,2,10.2) 'fin'; Poly $g @(6,7,7.8,11,6,10.2) 'fin'
  Box $g 3 9.6 5 10.6 'dark'
  Poly $g @(2.8,10.8,5.2,10.8,4,(12.6+$fl)) 'flame'; Px $g 4 11.2 'hot'
  $frames += ,(Finish $g @{ tip='F05A30'; body=(Tone 'C8CCB8' 0.25 0.3); band='5E6A4C'; fin=(Tone '6E7A58'); dark='2A2E24'; flame='FFB040'; hot='FFF0A0' } '20241A' @('flame','hot','tip'))
}
Save-Shot 'DroneMissile' $frames

# ---- the Tech Summoner's SCRAP (D-054, 2026-12-09): the pieces the drones' shots knock off what
# they hit, lying on the ground for their engineer alone to pick up (Content\Tech\ScrapSystem). Three
# frames stacked, one piece each, picked at random as it falls: a bolt, a gear, a bent plate. Small
# (9x9 art, 18x18) and plain steel, thick enough that each keeps a lit face inside its outline,
# with a light glint so they read as metal at a glance.
$scrapTech = Join-Path $repoRoot "Content\Tech"
$scrapPal = @{ metal=(Tone 'B4BEC6'); plate=(Tone '94A4B0'); dark='2A3036'; rivet='F0F6FA' }
$scrapFrames = @()
foreach ($piece in 0..2) {
  $g = NewGrid 9 9
  switch ($piece) {
    0 { # a bolt: a hexagonal head and a thick shaft, lying aslant
        Poly $g @(0.4,2,2,0.4,5,0.4,6.6,2,6.6,4.6,5,6.2,2,6.2,0.4,4.6) 'metal'
        Seg $g 4.6 4.6 8.4 8.4 2.8 'metal'
        Px $g 3.4 3.2 'dark'
        Px $g 2 1.6 'rivet' }
    1 { # a gear: a disc with eight teeth and its hole
        Ellipse $g 4.5 4.5 3.3 3.3 'metal'
        Box $g 3.6 0 5.4 8.9 'metal'; Box $g 0 3.6 8.9 5.4 'metal'
        Seg $g 4.5 4.5 1.2 1.2 1.7 'metal'; Seg $g 4.5 4.5 7.8 1.2 1.7 'metal'
        Seg $g 4.5 4.5 1.2 7.8 1.7 'metal'; Seg $g 4.5 4.5 7.8 7.8 1.7 'metal'
        Px $g 4.4 4.4 'dark'
        Px $g 3 2.6 'rivet' }
    2 { # a bent plate: a skewed sheet with two rivets
        Poly $g @(0.4,2.4,7,0.4,8.6,6.2,1.6,8.6) 'plate'
        Px $g 2.6 3.4 'rivet'; Px $g 6 2.6 'rivet'; Px $g 4.6 6 'dark' }
  }
  $scrapFrames += ,(Finish $g $scrapPal '1C2226' @('rivet'))
}
$scrap = Stack $scrapFrames
SavePng $scrap (Join-Path $scrapTech "ScrapPiece.png")
Write-Host ("  {0,-24} {1}x{2}  (3 pieces of {1}x{3})" -f 'ScrapPiece',$scrap.Width,$scrap.Height,($scrap.Height/3))

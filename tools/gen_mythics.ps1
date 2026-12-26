$ErrorActionPreference="Stop"
. (Join-Path $PSScriptRoot "sprite-kit.ps1")

# tools/gen_mythics.ps1 -- the Beast Tamer's mythic creatures (D-053 step 5, 2026-12-08):
#   Content/NPCs/Mythic        NO LONGER: since D-090 (2026-12-26) the five beasts (Griffin, Manticore,
#                              Phoenix, Hydra, Star Dragon) are painted by tools/gen_beasts.js. Their
#                              first drawings stay below for the record and are never written;
#   Content/Projectiles/Mythic their four shots (spike, flame, venom, star);
#   Content/Items/Taming       what they drop (feather, spine, ember, two scales) and their five
#                              delicacies (the only food each one takes).
#
# A creature's sheet faces LEFT, like every vanilla NPC sheet (the game and the tamed minion flip
# it). It holds 4 frames to move and, under them, 4 more: its PRIMAL FORM's look (TameSpecies.
# PrimalLook = 4), the same body in the same pose with its fire lit -- glowing eyes, burning or
# shining parts (drawn in noRim keys: what glows has no dark outline). The wild creature only
# shows the first four. A WALKER (Manticore, Hydra) keeps its two bottom art rows empty: vanilla
# stands a sheet 4 texture px (2 art px) below the hitbox, so the feet touch the ground.
# The shots point UP (their AI turns them by velocity + PiOver2); the star is symmetric.
# Everything at Terraria's 2x2 scale, lit from the top-left by Finish().
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_mythics.ps1

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)
$npcs  = Join-Path $repoRoot "Content\NPCs\Mythic"
$shots = Join-Path $repoRoot "Content\Projectiles\Mythic"
$items = Join-Path $repoRoot "Content\Items\Taming"

$sway = @(0,1,0,-1)            # a slow rise and fall
$flap = @(-1,0,1,0)            # wings: up, level, down, level

# A wing (or a membrane) from its root on the back to a tip that rises and falls with the flap.
function Wing($g,$rx,$ry,$len,$f,$k,$tipK){
  $a = @(-1.15,-0.55,0.35,-0.55)[$f]          # angle from horizontal, negative = up
  $tx = $rx + [Math]::Cos($a)*$len; $ty = $ry + [Math]::Sin($a)*$len
  $bx = $rx + [Math]::Cos($a+0.55)*$len*0.82; $by = $ry + [Math]::Sin($a+0.55)*$len*0.82
  Poly $g @(($rx-2),($ry+1),$tx,$ty,($tx+1.5),($ty+1.5),$bx,$by,($rx+3),($ry+2.5)) $k
  if ($tipK) { Poly $g @($tx,$ty,($tx+1.5),($ty+1.5),($tx*0.75+$bx*0.25),($ty*0.75+$by*0.25)) $tipK; Ellipse $g ($tx*0.8+$bx*0.2) ($ty*0.8+$by*0.2) 1.4 1.4 $tipK }
  return @($tx,$ty)
}

$creatures = @(
 # ================================ THE GRIFFIN ================================
 # Eagle in front (white head and chest, gold beak and talons), lion behind (tawny body, tufted
 # tail), brown wings. PRIMAL: gold wings with burning tips, a crest of light, glowing eyes.
 @{ n='Griffin'; dir=$npcs; w=38; h=30; outline='3A2814'
    pal=@{ fur=(Tone 'C8964A' 0.3 0.35); tuft=(Tone '6A4426'); feather=(Tone 'ECE6D6' 0.2 0.28); beak=(Tone 'E8B030' 0.3 0.3)
           wing=(Tone '8A6238' 0.3 0.35); wingback=(Tone '5E4226' 0.25 0.3); eye='1A1010'; talon=(Tone 'D89A20')
           gold=(Tone 'F0C040' 0.35 0.3); flare='FFF0A0'; glow='FFF8C0' }
    noRim=@('flare','glow')
    draw={ param($g,$f,$p)
      $b = $sway[$f]*0.5
      $wk = if ($p) { 'gold' } else { 'wingback' }
      [void](Wing $g 23 (12+$b) 13 (($f+1)%4) $wk $(if ($p) { 'flare' } else { $null }))   # the far wing, a beat behind
      Seg $g 30 (16+$b) 35 (11+$b) 1.4 'fur'; Ellipse $g 35.6 (10.4+$b) 1.7 1.9 'tuft'                  # the tail
      Seg $g 27 (19+$b) 31 (24+$b) 2.4 'fur'; Seg $g 24 (20+$b) 27 (25+$b) 2.4 'fur'                    # hind legs, trailing
      Ellipse $g 22.5 (16.5+$b) 9 5.4 'fur'                                                              # the lion's body
      Ellipse $g 14 (14+$b) 5 5.2 'feather'                                                              # the chest
      Seg $g 15 (19+$b) 13.4 (24+$b) 1.8 'feather'; Seg $g 13.4 (24+$b) 12.4 (26.4+$b) 1.4 'talon'      # a front leg
      Ellipse $g 9 (9+$b) 4.3 3.8 'feather'                                                              # the head
      Poly $g @(10,(6+$b),12.8,(2.8+$b),12.4,(7+$b)) 'feather'                                          # an ear tuft
      Poly $g @(5.4,(7.6+$b),1.2,(9.4+$b),2.8,(11.6+$b),5.8,(11+$b)) 'beak'                             # the hooked beak
      if ($p) { Poly $g @(8,(5.6+$b),9.6,(1.2+$b-$f%2),11,(5.2+$b)) 'flare'; Px $g 7.6 (8+$b) 'glow'; Px $g 8.6 (8+$b) 'glow' }
      else { Px $g 7.8 (8+$b) 'eye' }
      $nk = if ($p) { 'gold' } else { 'wing' }
      [void](Wing $g 21 (13+$b) 14 $f $nk $(if ($p) { 'flare' } else { $null }))                         # the near wing
    } },

 # ================================ THE MANTICORE ================================
 # A lion with a red mane and a scorpion's tail of purple chitin arched over its back, a green
 # stinger. PRIMAL: the mane bursts into flame, the stinger and the eyes glow.
 @{ n='Manticore'; dir=$npcs; w=42; h=28; outline='2E1A0E'
    pal=@{ fur=(Tone 'C8883E' 0.3 0.35); mane=(Tone '9A2E1C' 0.3 0.35); face=(Tone 'D8A462' 0.3 0.3); dark='241008'
           chitin=(Tone '5A3270' 0.3 0.35); sting=(Tone '3A6A30'); venom='B0FF70'; tooth='F4F0E0'; eye='FFE060'
           flame=(Tone 'FF8A28' 0.4 0.25); flamecore='FFE680'; glow='FFF4B0' }
    noRim=@('venom','flamecore','glow','eye')
    draw={ param($g,$f,$p)
      $legs = @(@(1.5,-1.5,-1.5,1.5),@(0.5,-0.5,-0.5,0.5),@(-1.5,1.5,1.5,-1.5),@(-0.5,0.5,0.5,-0.5))[$f]
      $b = [Math]::Abs($sway[$f])*-0.5
      $t = $sway[$f]
      # the scorpion tail, behind: up from the rump, over the back, the stinger pointing forward
      Seg $g 34 (14+$b) 37.6 (8+$b) 2.6 'chitin'; Seg $g 37.6 (8+$b) 36 (3+$b+$t*0.3) 2.4 'chitin'
      Seg $g 36 (3+$b+$t*0.3) 31.4 (2+$b+$t*0.5) 2.2 'chitin'
      Ellipse $g 37.4 (8+$b) 1.7 1.7 'chitin'; Ellipse $g 36 (3.2+$b+$t*0.3) 1.6 1.6 'chitin'
      Poly $g @(31.6,(0.6+$b+$t*0.5),27.6,(2.6+$b+$t*0.5),31.6,(3.6+$b+$t*0.5)) $(if ($p) { 'venom' } else { 'sting' })
      # legs (far pair first), paws dark
      $xs = @(16,19.5,29,32.5)
      for ($i=0;$i -lt 4;$i++){ $x=$xs[$i]; Seg $g $x (18+$b) ($x+$legs[$i]) 24.4 2.6 'fur'; Px $g ($x+$legs[$i]-1) 25 'dark'; Px $g ($x+$legs[$i]) 25 'dark' }
      Ellipse $g 25 (16+$b) 11 5.4 'fur'                                                                # the body
      # the mane, the face, the muzzle
      $mk = if ($p) { 'flame' } else { 'mane' }
      Ellipse $g 13.4 (12+$b) 6.6 7 $mk
      if ($p) { Poly $g @(9,(6+$b),11,(0.6+$b+$f%2),13,(5.4+$b)) 'flame'; Poly $g @(14,(5.4+$b),16.4,(1+$b-$f%2),17.6,(6.4+$b)) 'flame'; Ellipse $g 14.6 (9.6+$b) 2.4 3 'flamecore' }
      Ellipse $g 10.2 (13+$b) 4.4 4 'face'
      Ellipse $g 6.6 (15.2+$b) 2.4 1.9 'face'
      Px $g 4.8 (14.4+$b) 'dark'; Px $g 5.6 (16.8+$b) 'tooth'; Px $g 6.6 (16.8+$b) 'tooth'
      Px $g 9.2 (12+$b) $(if ($p) { 'glow' } else { 'eye' })
    } },

 # ================================ THE PHOENIX ================================
 # A red bird of fire: gold beak, a crest of three flames, wings of flame, a long burning tail.
 # PRIMAL: a white-hot heart, the flames taller and brighter.
 @{ n='Phoenix'; dir=$npcs; w=40; h=32; outline='4A1406'
    pal=@{ plume=(Tone 'D8401A' 0.3 0.35); wing=(Tone 'EA6420' 0.3 0.35); tail=(Tone 'F08A24' 0.3 0.3); beak=(Tone 'F4C040' 0.3 0.3)
           eye='1A0A04'; flame='FFD050'; core='FFF8D8'; glow='FFFFFF' }
    noRim=@('flame','core','glow')
    draw={ param($g,$f,$p)
      $b = $sway[$f]*0.6; $s = @(0,1.4,0,-1.4)[$f]
      $long = if ($p) { 2.5 } else { 0 }
      # the tail: three long burning feathers streaming back
      Poly $g @(21,(15+$b),(37+$long),(10+$b+$s),(34+$long),(15+$b),(39+$long),(19+$b-$s),(33+$long),(20+$b),(36+$long),(25+$b+$s),22,(19+$b)) 'tail'
      Seg $g 24 (17+$b) (34+$long) (12+$b+$s) 1 'flame'; Seg $g 24 (18+$b) (36+$long) (19+$b-$s) 1 'flame'
      [void](Wing $g 20 (13+$b) 13 (($f+1)%4) 'wing' 'flame')                                         # the far wing
      Ellipse $g 17 (16+$b) 6.2 4.6 'plume'                                                            # the body
      if ($p) { Ellipse $g 17 (16.4+$b) 3 2.2 'core' }
      Ellipse $g 10 (11+$b) 3.6 3.3 'plume'                                                            # the head
      $c = if ($p) { 1.5 } else { 0 }
      Seg $g 10.6 (8+$b) (12.6) (3.4+$b-$c) 1.2 'flame'; Seg $g 11.6 (8.6+$b) (16) (4.6+$b-$c) 1.2 'flame'; Seg $g 9.6 (8+$b) (9) (4+$b-$c) 1.2 'flame'
      Poly $g @(7,(9.6+$b),3.2,(11.4+$b),7,(12.8+$b)) 'beak'
      Px $g 9.2 (10.4+$b) $(if ($p) { 'glow' } else { 'eye' })
      [void](Wing $g 18 (14+$b) 14 $f 'wing' $(if ($p) { 'core' } else { 'flame' }))                  # the near wing
    } },

 # ================================ THE HYDRA ================================
 # A heavy green serpent-beast with a cream belly, four short clawed legs, a thick tail and three
 # long necks, each with a crested head. PRIMAL: red-hot crests, glowing eyes, venom dripping.
 @{ n='Hydra'; dir=$npcs; w=52; h=42; outline='0E2410'
    pal=@{ scale=(Tone '3E8A44' 0.3 0.38); belly=(Tone 'C8D68E' 0.25 0.3); crest=(Tone 'B03028' 0.3 0.35); claw='E8E4D0'
           eye='FFD040'; tooth='F4F0E0'; crestglow='FF6A40'; glow='FFF0A0'; venom='90FF60' }
    noRim=@('eye','crestglow','glow','venom')
    draw={ param($g,$f,$p)
      $legs = @(@(1,-1,-1,1),@(0,0,0,0),@(-1,1,1,-1),@(0,0,0,0))[$f]
      $hy = @(@(0,1,0,-1),@(1,0,-1,0),@(0,-1,0,1))
      # the tail and the far legs
      Poly $g @(42,25,51,31,50.4,33,42,32) 'scale'
      $xs = @(24,29,37,42)
      for ($i=0;$i -lt 4;$i++){ $x=$xs[$i]; Seg $g $x 33 ($x+$legs[$i]) 38.4 3.2 'scale'; Px $g ($x+$legs[$i]-1.4) 39 'claw'; Px $g ($x+$legs[$i]+0.4) 39 'claw' }
      Ellipse $g 32 28.6 13 8 'scale'                                                                  # the body
      Ellipse $g 30.6 32.4 10 3.6 'belly'
      # three necks to three heads: low, middle, high
      $heads = @(@(9,27,20,31),@(13,13,21,22),@(23,7,27,18))
      for ($h=0;$h -lt 3;$h++){
        $hx=$heads[$h][0]; $hy0=$heads[$h][1] + $hy[$h][$f]; $mx=$heads[$h][2]; $my=$heads[$h][3]
        Seg $g 27 25 $mx $my 3.8 'scale'; Seg $g $mx $my ($hx+2) ($hy0+0.6) 3.2 'scale'
        Ellipse $g $hx $hy0 3.8 2.6 'scale'                                                            # the head
        Poly $g @(($hx-2.6),($hy0-1.2),($hx-6.4),($hy0+0.4),($hx-2.4),($hy0+1.8)) 'scale'               # the snout
        Px $g ($hx-4.6) ($hy0+1.2) 'tooth'
        Poly $g @(($hx-0.6),($hy0-2),($hx+1.4),($hy0-5.2),($hx+2.6),($hy0-1.6)) $(if ($p) { 'crestglow' } else { 'crest' })
        Px $g ($hx-1) ($hy0-0.8) $(if ($p) { 'glow' } else { 'eye' })
        if ($p -and (($f + $h) % 2 -eq 0)) { Px $g ($hx-5) ($hy0+2.6) 'venom'; Px $g ($hx-5) ($hy0+3.6) 'venom' }
      }
    } },

 # ================================ THE STAR DRAGON ================================
 # A long night-blue dragon with a pale belly, a white horn, gold eyes and great dark wings sown
 # with stars. PRIMAL: a cyan light runs down its spine, the stars burn brighter.
 @{ n='StarDragon'; dir=$npcs; w=54; h=30; outline='0A0C24'
    pal=@{ hide=(Tone '2A3A86' 0.3 0.38); belly=(Tone '8A98D4' 0.25 0.3); horn=(Tone 'DCD6F0' 0.2 0.3); wing=(Tone '1C2458' 0.3 0.35)
           eye='FFE060'; star='FFFFFF'; aura='7EE6FF'; glow='FFFFFF' }
    noRim=@('eye','star','aura','glow')
    draw={ param($g,$f,$p)
      $b = $sway[$f]*0.5; $t = $sway[($f+1)%4]
      [void](Wing $g 27 (12+$b) 15 (($f+1)%4) 'wing' $null)                                          # the far wing
      # the body: neck, chest, belly, tail tapering away
      Seg $g 12 (13+$b) 22 (17+$b) 5 'hide'; Seg $g 22 (17+$b) 34 (16+$b) 6 'hide'
      Seg $g 34 (16+$b) 44 (13+$b+$t*0.5) 4 'hide'; Seg $g 44 (13+$b+$t*0.5) 52.6 (9+$b+$t) 2 'hide'
      Seg $g 16 (16+$b) 33 (18.4+$b) 1.6 'belly'
      Seg $g 22 (19+$b) 20.6 (24+$b) 1.8 'hide'; Seg $g 33 (18.6+$b) 34.4 (23.6+$b) 1.8 'hide'         # the claws
      Ellipse $g 9 (12+$b) 4.6 3.1 'hide'                                                              # the head
      Poly $g @(5,(10.6+$b),1.2,(12.4+$b),5,(14.4+$b)) 'hide'
      Seg $g 11 (10+$b) 15.4 (5.4+$b) 1.3 'horn'
      Px $g 7.8 (11.2+$b) $(if ($p) { 'glow' } else { 'eye' })
      if ($p) { Seg $g 13 (11.6+$b) 22 (15.4+$b) 0.9 'aura'; Seg $g 22 (15.4+$b) 34 (14.4+$b) 0.9 'aura'; Seg $g 34 (14.4+$b) 44 (11.6+$b+$t*0.5) 0.9 'aura' }
      $tip = Wing $g 25 (13+$b) 17 $f 'wing' $null                                                     # the near wing
      Seg $g 24 (13+$b) $tip[0] $tip[1] 1 'horn'
      $specks = @(@(27,9),@(30,5),@(23,6),@(32,10),@(26,2),@(29,13))
      $lit = if ($p) { 6 } else { 3 }
      for ($i=0;$i -lt $lit;$i++){ $sx=$specks[($i+$f)%6][0]; $sy=$specks[($i+$f)%6][1] + $b + $flap[$f]*2; if ((At $g $sx $sy) -eq 'wing') { Px $g $sx $sy 'star' } }
    } }
)

$made = @()
foreach ($def in @()) {   # $creatures: tools/gen_beasts.js paints them now (D-090)
  $frames = @()
  foreach ($p in @($false,$true)) {
    for ($f=0;$f -lt 4;$f++){
      $g = NewGrid $def.w $def.h
      & $def.draw $g $f $p
      $frames += ,(Finish $g $def.pal $def.outline $def.noRim)
    }
  }
  $sheet = Stack $frames
  SavePng $sheet (Join-Path $def.dir ($def.n + ".png"))
  $made += @{N=$def.n;B=$sheet;F=8}
  Write-Host ("  {0,-20} {1}x{2}  (8 frames of {1}x{3}: 4 moving, 4 PRIMAL)" -f $def.n,$sheet.Width,$sheet.Height,($sheet.Height/8))
}

# ================================ THE SHOTS (pointing UP) ================================
$shotDefs = @(
 @{ n='ManticoreSpike'; w=5; h=11; frames=1; outline='1E0E28'; noRim=@('venom')
    pal=@{ chitin=(Tone '5A3270' 0.3 0.35); venom='B0FF70' }
    draw={ param($g,$f) Poly $g @(2.5,0,4.4,4,3.4,10.6,1.6,10.6,0.6,4) 'chitin'; Poly $g @(2.5,0,3.6,2.8,1.4,2.8) 'venom' } },
 @{ n='PhoenixFlame'; w=8; h=12; frames=4; outline='5A1A04'; noRim=@('core','flame')
    pal=@{ fire=(Tone 'F07020' 0.3 0.3); flame='FFC040'; core='FFF8D8' }
    draw={ param($g,$f)
      $s = @(0,1,0,-1)[$f]; $len = @(11.6,10.6,11.2,10.2)[$f]
      Ellipse $g 4 4 3.4 3.4 'fire'
      Poly $g @(1,5,7,5,(5.4+$s*0.5),8.6,(4+$s),$len,(2.6+$s*0.5),8.6) 'fire'
      Poly $g @(2.4,5.6,5.6,5.6,(4+$s*0.6),($len-2.4)) 'flame'
      Ellipse $g 4 4.2 1.8 1.9 'core' } },
 @{ n='HydraVenom'; w=7; h=8; frames=4; outline='0E3010'; noRim=@('shine')
    pal=@{ venom=(Tone '5AD850' 0.3 0.35); shine='E0FFD0' }
    draw={ param($g,$f)
      $sq = @(@(3,3.2),@(3.3,2.9),@(3,3.2),@(2.7,3.5))[$f]
      Ellipse $g 3.5 4.6 $sq[0] $sq[1] 'venom'; Poly $g @(2.4,2,3.5,0,4.6,2) 'venom'; Px $g 2.4 3.6 'shine' } },
 @{ n='StarBreath'; w=9; h=9; frames=4; outline='1A2A60'; noRim=@('core')
    pal=@{ star=(Tone 'A8D8FF' 0.3 0.3); core='FFFFFF' }
    draw={ param($g,$f)
      $o = @(4.4,3.8,4.4,4.0)[$f]
      $pts=@(); for ($i=0;$i -lt 10;$i++){ $a=-[Math]::PI/2+$i*[Math]::PI/5; $rr = if ($i % 2 -eq 0) { $o } else { 1.9 }; $pts += (4.5+$rr*[Math]::Cos($a)); $pts += (4.5+$rr*[Math]::Sin($a)) }
      Poly $g $pts 'star'; Ellipse $g 4.5 4.5 1.3 1.3 'core' } }
)
foreach ($def in $shotDefs) {
  $frames = @()
  for ($f=0;$f -lt $def.frames;$f++){ $g = NewGrid $def.w $def.h; & $def.draw $g $f; $frames += ,(Finish $g $def.pal $def.outline $def.noRim) }
  $sheet = if ($def.frames -gt 1) { Stack $frames } else { $frames[0] }
  SavePng $sheet (Join-Path $shots ($def.n + ".png"))
  $made += @{N=$def.n;B=$sheet;F=$def.frames}
  Write-Host ("  {0,-20} {1}x{2}  ({3} frames)" -f $def.n,$sheet.Width,$sheet.Height,$def.frames)
}

# ================================ THE ITEMS ================================
# What they drop, and their delicacies: each on a white plate, its dish on top.
function Plate($g){ Ellipse $g 8 9.2 7.6 2.6 'plate'; Ellipse $g 8 8.8 5.4 1.5 'plate2' }
$plate = @{ plate=(Tone 'E2E2EA' 0.2 0.3); plate2=(Tone 'C8C8D4' 0.2 0.25) }
function With($a,$b){ $o=@{}; foreach ($k in $a.Keys){ $o[$k]=$a[$k] }; foreach ($k in $b.Keys){ $o[$k]=$b[$k] }; return $o }

$itemDefs = @(
 @{ n='GriffinFeather'; w=10; h=16; outline='4A3A20'; noRim=@()
    pal=@{ vane=(Tone 'EEE8DA' 0.2 0.3); tip=(Tone 'D8A838' 0.3 0.3); quill=(Tone 'B89060') }
    draw={ param($g)
      Poly $g @(8.6,0.6,9.4,3,6.4,10.6,3.4,13,3,11,5,6) 'vane'
      Poly $g @(8.6,0.6,9.4,3,8,6,6.6,4.6) 'tip'
      Seg $g 8.4 1.6 1.4 15 0.9 'quill' } },
 @{ n='ManticoreSpine'; w=10; h=15; outline='1E0E28'; noRim=@('venom')
    pal=@{ chitin=(Tone '5E3474' 0.3 0.35); band=(Tone '3A1E4C'); venom='B0FF70' }
    draw={ param($g)
      Poly $g @(2,14.4,5.6,14.6,7.6,9,8.4,3.4,6.6,0.6,5.4,4,4.6,9) 'chitin'
      Seg $g 3.2 11.4 6.6 11.8 1 'band'; Seg $g 4.6 7.4 7.6 7.6 1 'band'
      Poly $g @(6.6,0.6,8.4,3.4,6,3.2) 'venom' } },
 @{ n='PhoenixEmber'; w=12; h=15; outline='4A1406'; noRim=@('flame','core')
    pal=@{ plume=(Tone 'E04A1A' 0.3 0.35); flame='FFC040'; core='FFF8D8' }
    draw={ param($g)
      Poly $g @(6,0.4,9.6,5,10.4,9.6,8.6,13,6,14.6,3.4,13,1.6,9.6,2.4,5) 'plume'
      Poly $g @(6,3,8.4,7,8.6,10.6,6,13,3.4,10.6,3.6,7) 'flame'
      Ellipse $g 6 10 1.6 2 'core' } },
 @{ n='HydraScale'; w=13; h=13; outline='0E2410'; noRim=@()
    pal=@{ scale=(Tone '3E8A44' 0.35 0.38); rim=(Tone '7AC06A' 0.3 0.3) }
    draw={ param($g)
      Poly $g @(6.5,12.6,1,7,1,3.6,3.4,1,9.6,1,12,3.6,12,7) 'scale'
      Seg $g 3.4 3.4 9.6 3.4 1 'rim'; Seg $g 6.5 3.6 6.5 10 1 'rim' } },
 @{ n='StarDragonScale'; w=13; h=13; outline='0A0C24'; noRim=@('star')
    pal=@{ hide=(Tone '2A3A86' 0.35 0.38); star='FFFFFF' }
    draw={ param($g)
      Poly $g @(6.5,12.6,1,7,1,3.6,3.4,1,9.6,1,12,3.6,12,7) 'hide'
      Px $g 4 4 'star'; Px $g 8.6 3.4 'star'; Px $g 6.6 7.4 'star'; Px $g 9.4 8 'star' } },

 @{ n='GriffinDelicacy'; w=16; h=12; outline='3A2C1C'; noRim=@('dust')
    pal=(With $plate @{ fish=(Tone 'C87838' 0.3 0.35); dust='FFD0F0' })
    draw={ param($g)
      Plate $g
      Ellipse $g 7.6 6.6 5 2.6 'fish'; Poly $g @(12,6.6,15.4,4.4,15,8.8) 'fish'
      Px $g 5 5 'dust'; Px $g 8 4 'dust'; Px $g 10.6 5.6 'dust'; Px $g 6.6 7.4 'dust' } },
 @{ n='ManticoreDelicacy'; w=16; h=12; outline='3A1C0E'; noRim=@('soul')
    pal=(With $plate @{ fish=(Tone 'C87838' 0.3 0.35); mandible=(Tone '8A5A2A' 0.3 0.3); soul='FF7A50' })
    draw={ param($g)
      Plate $g
      Ellipse $g 8 6.8 5 2.6 'fish'
      Seg $g 4 7 2.6 2.4 1.4 'mandible'; Seg $g 12 7 13.4 2.4 1.4 'mandible'
      Ellipse $g 8 4.8 1.4 1.4 'soul' } },
 @{ n='PhoenixDelicacy'; w=16; h=12; outline='3A1404'; noRim=@('flame')
    pal=(With $plate @{ bun=(Tone 'C8502A' 0.3 0.35); seed='2A1408'; flame='FFC040' })
    draw={ param($g)
      Plate $g
      Ellipse $g 8 6.4 4.6 3 'bun'
      Px $g 6 6 'seed'; Px $g 9.4 5.4 'seed'; Px $g 8 7.6 'seed'
      Poly $g @(6.6,3.6,8,0.4,9.4,3.6) 'flame' } },
 @{ n='HydraDelicacy'; w=16; h=12; outline='0E2410'; noRim=@('spore')
    pal=(With $plate @{ leaf=(Tone '4E9A3A' 0.3 0.35); fish=(Tone 'C87838' 0.3 0.35); spore='C0FF60' })
    draw={ param($g)
      Plate $g
      Ellipse $g 8 6.6 5.6 2.6 'fish'
      Poly $g @(5,4,11,4,10.4,9,5.6,9) 'leaf'
      Px $g 3.4 4 'spore'; Px $g 12.6 3.6 'spore'; Px $g 8 2.6 'spore' } },
 @{ n='StarDragonDelicacy'; w=16; h=12; outline='0A0C24'; noRim=@('star')
    pal=(With $plate @{ cake=(Tone '7AB0E0' 0.3 0.35); lum=(Tone '5AE0C8' 0.3 0.3); star='FFE680' })
    draw={ param($g)
      Plate $g
      Ellipse $g 8 6.8 5 2.4 'cake'; Box $g 4 5 12 6 'lum'
      $pts=@(); for ($i=0;$i -lt 10;$i++){ $a=-[Math]::PI/2+$i*[Math]::PI/5; $rr = if ($i % 2 -eq 0) { 3 } else { 1.3 }; $pts += (8+$rr*[Math]::Cos($a)); $pts += (3.4+$rr*[Math]::Sin($a)) }
      Poly $g $pts 'star' } }
)
foreach ($def in $itemDefs) {
  $g = NewGrid $def.w $def.h
  & $def.draw $g
  $bmp = Finish $g $def.pal $def.outline $def.noRim
  SavePng $bmp (Join-Path $items ($def.n + ".png"))
  $made += @{N=$def.n;B=$bmp;F=1}
  Write-Host ("  {0,-20} {1}x{2}" -f $def.n,$bmp.Width,$bmp.Height)
}

Montage $made (Join-Path $env:TEMP "eternia_mythics_preview.png") 3 2
Write-Host ("{0} sheets (preview: {1}\eternia_mythics_preview.png)" -f $made.Count,$env:TEMP)

$ErrorActionPreference="Stop"
. (Join-Path $PSScriptRoot "sprite-kit.ps1")

# tools/gen_bolts.ps1 -- the 22 projectiles that had no sprite of their own, since 2026-09-25
# every Infinity weapon's own bolt (twelve looks for ManaBolt, picked by signature), and since
# 2026-09-30 every curse weapon's (sixteen looks for CurseBolt, picked by signature).
#
# The five base bolts (Fire/Ice/Lightning/Cursed bolt, the Fighter's punch) turned out to be
# tModLoader's own "MOD" placeholder image -- an 80x80 logo -- and three 16x16 "M"s; the
# mage's apprentice wand was literally shooting the logo. Fourteen more projectiles borrowed
# one of those (every Ranger energy bolt, the boss's drone, plasma bolt and shockwave, the
# curse bolt and orb, the elemental bolt, the practice yoyo), relying on GetAlpha tints to
# colour the logo. Three Swordsman effects (bone spike, thorn seed, ember patch) borrowed a
# slash sprite and never drew it.
#
# Convention: a DART points UP on the sheet, and its AI turns it with
# velocity.ToRotation() + PiOver2 (the Ranger bolts already did; the apprentice bolts now do).
# Orbs and things that spin are symmetric. Whatever is tinted by GetAlpha is drawn near-white
# so the tint gives it its colour; the rest is drawn in full colour. All 2x2.
#
# Animation (2026-12-05, owner: "mejora todos los proyectiles y dales mejor animacion"): an entry
# with frames=N is drawn N times -- its draw block gets the frame index as a third argument -- and
# the frames are stacked top to bottom. Its class declares Main.projFrames = N and steps through them
# with ProjectileFx.Animate; ProjectileFx.Draw draws the frame and its trail. Each frame keeps the
# same outline and size, so nothing flickers but what should (a flame's tail, a glint, a crackle).
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_bolts.ps1

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)
$proj = Join-Path $repoRoot "Content\Projectiles"

# A dart pointing up: head at the top, tail fading at the bottom.
function Dart($g,$cx,$top,$len,$w,$body,$core){
  Poly $g @($cx,$top,($cx+$w/2),($top+$len*0.3),($cx+$w/2*0.8),($top+$len*0.8),$cx,($top+$len),($cx-$w/2*0.8),($top+$len*0.8),($cx-$w/2),($top+$len*0.3)) $body
  Seg $g $cx ($top+1.2) $cx ($top+$len*0.78) ([Math]::Max(0.8,$w*0.4)) $core
}
function Star5($g,$cx,$cy,$outer,$inner,$k){
  $pts=@(); for ($i=0;$i -lt 10;$i++){ $a=-[Math]::PI/2+$i*[Math]::PI/5; $rr = if ($i % 2 -eq 0) { $outer } else { $inner }; $pts += ($cx+$rr*[Math]::Cos($a)); $pts += ($cy+$rr*[Math]::Sin($a)) }
  Poly $g $pts $k
}
# An n-pointed star, turned by $rot radians (0 = a point straight up).
function StarN($g,$cx,$cy,$outer,$inner,$points,$rot,$k){
  $pts=@(); for ($i=0;$i -lt 2*$points;$i++){ $a=-[Math]::PI/2+$rot+$i*[Math]::PI/$points; $rr = if ($i % 2 -eq 0) { $outer } else { $inner }; $pts += ($cx+$rr*[Math]::Cos($a)); $pts += ($cy+$rr*[Math]::Sin($a)) }
  Poly $g $pts $k
}

$sprites = @(
 # ---------------- the five base bolts (full colour, no tint) ----------------
 @{ n='FireBoltProjectile'; dir=$proj; w=8; h=14; frames=4; outline='5A1A08'; noRim=@('core')
    draw={ param($g,$s,$f)
      $sway = @(0,1,0,-1)[$f]; $len = @(13.6,12.4,13.2,12.0)[$f]; $cr = @(1.7,2.0,1.7,1.4)[$f]
      Ellipse $g 4 4.2 3.4 3.6 'fire'
      Poly $g @(1.2,5,6.8,5,(5.4+$sway*0.5),9.6,(4+$sway),$len,(2.6+$sway*0.5),9.6) 'fire'
      Poly $g @(2.4,7,5.6,7,(4+$sway*0.6),($len-2.2)) 'red'
      Ellipse $g 4 4.4 $cr ($cr+0.2) 'core'; Px $g 2.2 2.4 'core' }
    pal=@{ fire=(Tone 'F07A20' 0.3 0.3); red=(Tone 'C83A18' 0.25 0.3); core='FFF0A0' } },
 @{ n='IceBoltProjectile'; dir=$proj; w=8; h=16; frames=4; outline='1E3A6A'; noRim=@('shine','glint')
    draw={ param($g,$s,$f)
      Poly $g @(4,0.4,7.4,4.4,6.6,11,4,15.6,1.4,11,0.6,4.4) 'ice'; Poly $g @(4,2.4,5.8,5,5.2,10,4,12.6,2.8,10,2.2,5) 'ice2'
      $y0 = 3.4 + $f*1.8; Seg $g 2.6 $y0 2.5 ($y0+3.2) 0.8 'shine'
      if ($f -eq 0) { Px $g 4 1.4 'glint' } elseif ($f -eq 2) { Px $g 5.4 6 'glint' } }
    pal=@{ ice=(Tone '8AC8F0' 0.3 0.3); ice2=(Tone 'C8ECFF' 0.2 0.25); shine='FFFFFF'; glint='FFFFFF' } },
 @{ n='LightningBoltProjectile'; dir=$proj; w=8; h=16; frames=4; outline='A07810'; noRim=@('core')
    draw={ param($g,$s,$f)
      $paths = @(
        @(@(5.5,0.6),@(2.6,6),@(5.2,7.6),@(2.2,15.4)),
        @(@(4.4,0.6),@(6,5),@(2.6,8.2),@(4.6,10.2),@(2.6,15.4)),
        @(@(5.6,0.6),@(3,5.6),@(5.6,8.6),@(3.4,15.4)),
        @(@(4,0.6),@(2.4,4),@(5.6,7.2),@(2.6,11),@(3.6,15.4)))
      $pts = $paths[$f]
      for ($i=0;$i -lt $pts.Count-1;$i++) { Seg $g $pts[$i][0] $pts[$i][1] $pts[$i+1][0] $pts[$i+1][1] 3.2 'bolt' }
      if ($f -eq 1) { Seg $g 4.6 10.2 6.6 13 1.8 'bolt' } elseif ($f -eq 3) { Seg $g 2.4 4 0.8 6.6 1.8 'bolt' }
      for ($i=0;$i -lt $pts.Count-1;$i++) { Seg $g $pts[$i][0] $pts[$i][1] $pts[$i+1][0] $pts[$i+1][1] 0.8 'core' } }
    pal=@{ bolt=(Tone 'F0D040' 0.3 0.3); core='FFFFFF' } },
 # The Nullsteel Scepter's own surge (D-065, 2026-12-13): a heavy fork of void lightning, thicker
 # than the Revenite's yellow bolt, violet round a white-lilac core; a second fork splits off its foot
 # and swaps sides every frame. (The black seam is in its ribbon, drawn in the game.)
 @{ n='NullsteelSurge'; dir=$proj; w=10; h=18; frames=4; outline='6A30B0'; noRim=@('core')
    draw={ param($g,$s,$f)
      $paths = @(
        @(@(5.6,0.6),@(3,6),@(6.6,9.4),@(3.8,17.4)),
        @(@(4.4,0.6),@(7,5.6),@(3.4,9.6),@(6,17.4)),
        @(@(5.8,0.6),@(3.2,5),@(6.4,10.2),@(4,17.4)),
        @(@(4.2,0.6),@(6.8,6.4),@(3,10.6),@(5.6,17.4)))
      $pts = $paths[$f]; $fork = @(2.8,-2.8,2.6,-2.6)[$f]
      for ($i=0;$i -lt $pts.Count-1;$i++) { Seg $g $pts[$i][0] $pts[$i][1] $pts[$i+1][0] $pts[$i+1][1] 4 'bolt' }
      Seg $g $pts[2][0] $pts[2][1] ($pts[2][0] + $fork) 15.6 2.2 'bolt'
      for ($i=0;$i -lt $pts.Count-1;$i++) { Seg $g $pts[$i][0] $pts[$i][1] $pts[$i+1][0] $pts[$i+1][1] 1 'core' }
      Px $g $pts[0][0] 1.4 'spark' }
    pal=@{ bolt=(Tone 'B868FF' 0.25 0.25); core='F0DCFF'; spark='FFFFFF' } },
 @{ n='CursedBoltProjectile'; dir=$proj; w=9; h=14; frames=4; outline='2A0A3A'; noRim=@('core')
    draw={ param($g,$s,$f)
      $sway = @(0,1,0,-1)[$f]; $len = @(13.6,12.6,13.2,12.2)[$f]; $lick = @(4.6,5.6,4.6,3.6)[$f]
      Ellipse $g 4.5 5 3.8 4 'flame'
      Poly $g @(1,6,8,6,(6.4+$sway*0.5),10.4,(4.5+$sway),$len,(2.6+$sway*0.5),10.4) 'flame'
      Poly $g @(($lick-1),0.2,($lick+1),1.4,4.8,4) 'flame'
      Ellipse $g 4.5 5.4 1.8 2 'core'; Px $g 3.4 3.4 'dark'; Px $g 5.6 3.4 'dark' }
    pal=@{ flame=(Tone '8A3AC0' 0.3 0.3); core='B8FF90'; dark='1A0620' } }, @{ n='FighterPunchProjectile'; dir=$proj; w=15; h=15; outline='6A3A10'; noRim=@('glow')
    draw={ param($g) Ellipse $g 7.5 8.6 6.6 5.4 'ki'; Box $g 2.4 3.6 12.6 7.2 'ki'; foreach ($x in @(3.6,6.2,8.8,11.4)) { Ellipse $g $x 3.8 1.5 1.6 'ki' }; foreach ($x in @(5,7.6,10.2)) { Seg $g $x 4.4 $x 7 0.7 'line' }; Seg $g 2.6 9.6 5.4 11.8 1.6 'ki'; Px $g 13.4 2.4 'glow'; Px $g 1.2 2.4 'glow'; Px $g 7.6 0.6 'glow' }
    pal=@{ ki=(Tone 'F0C060' 0.3 0.3); line='8A5020'; glow='FFF8D0' } },

 # ---------------- the Ranger's energy bolts (tinted by GetAlpha: drawn pale) ----------------
 @{ n='EnergyBolt'; dir=(Join-Path $proj 'Ranger'); w=5; h=12; frames=4; outline='90B8C8'; noRim=@('core','spark')
    draw={ param($g,$s,$f) $len=@(11.4,10.4,11.4,9.8)[$f]
      Dart $g 2.5 0.4 $len 4.6 'body' 'core'
      if ($f -eq 0 -or $f -eq 2) { Px $g 2.5 0.4 'spark' } }
    pal=@{ body=(Tone 'D8F0FF' 0.2 0.2); core='FFFFFF'; spark='FFFFFF' } },
 @{ n='EnergyChainBolt'; dir=(Join-Path $proj 'Ranger'); w=9; h=12; frames=4; outline='90B8C8'; noRim=@('core','arc')
    draw={ param($g,$s,$f)
      Dart $g 4.5 0.4 11.4 4.4 'body' 'core'
      $arcs = @(
        @(@(3,4,0.6,2),@(6,5,8.4,3.2),@(3,8,1,9.6)),
        @(@(6,3.4,8.4,1.6),@(3,6,0.6,4.6),@(6,8.4,8,10)),
        @(@(3,3,1,1),@(6,6.4,8.4,5),@(3,9,0.6,10.6)),
        @(@(6,4,8.4,2.6),@(3,5.4,0.8,7),@(6,9,8.2,10.6)))
      foreach ($a in $arcs[$f]) { Seg $g $a[0] $a[1] $a[2] $a[3] 0.9 'arc' } }
    pal=@{ body=(Tone 'D8F0FF' 0.2 0.2); core='FFFFFF'; arc='F0FFFF' } },
 @{ n='EnergyHomingBolt'; dir=(Join-Path $proj 'Ranger'); w=7; h=13; frames=4; outline='90C8B8'; noRim=@('core')
    draw={ param($g,$s,$f) $o=@(0,0.6,0,-0.4)[$f]; $len=@(10.6,10,10.6,9.6)[$f]
      Dart $g 3.5 0.4 $len 4.4 'body' 'core'
      Poly $g @(1.6,9,(0.2-$o),12.6,2.4,11) 'fin'; Poly $g @(5.4,9,(6.8+$o),12.6,4.6,11) 'fin' }
    pal=@{ body=(Tone 'D8FFF4' 0.2 0.2); core='FFFFFF'; fin=(Tone 'B8E8DC' 0.2 0.25) } },
 @{ n='EnergyPlasmaBolt'; dir=(Join-Path $proj 'Ranger'); w=9; h=9; frames=4; outline='C8A080'; noRim=@('core','halo')
    draw={ param($g,$s,$f) $hr=4.4; $cr=@(1.6,2.1,2.6,2.1)[$f]
      Ellipse $g 4.5 4.5 $hr $hr 'halo'; Ellipse $g 4.5 4.5 3.2 3.2 'body'; Ellipse $g 4.5 4.5 $cr $cr 'core' }
    pal=@{ halo='FFE8D0'; body=(Tone 'FFF0E0' 0.2 0.2); core='FFFFFF' } },
 # THE DISCHARGE (2026-12-05, D-051): not a bolt but one SEGMENT of the Energy Gunner's ray, seen
 # side-on -- a brightness map (dim haze at the edges, a white core) that EnergyDischarge tints
 # (cyan, red for an Overload) and tiles end to end along the ray. Everything glows, so nothing has
 # an outline (an outline would draw a seam every 32 px); every wobble repeats within the 16 columns
 # so the tiles meet. Four frames: the bright band ripples and two sparks crackle at its edge.
 @{ n='EnergyDischarge'; dir=(Join-Path $proj 'Ranger'); w=16; h=11; frames=4; outline='3A4A55'; noRim=@('haze','glow','bright','core','spark')
    draw={ param($g,$s,$f)
      for ($x=0;$x -lt 16;$x++) {
        $wg = [int][Math]::Round(0.9*[Math]::Sin(2*[Math]::PI*$x/16 + $f*[Math]::PI/2))
        $wb = [Math]::Max(0,[int][Math]::Round([Math]::Sin(2*[Math]::PI*$x/8 + $f*[Math]::PI/2)))
        Box $g $x 1 $x 9 'haze'
        Box $g $x (5-3-$wg) $x (5+3+$wg) 'glow'
        Box $g $x (5-1-$wb) $x (5+1+$wb) 'bright'
        Px $g $x 5 'core' }
      $sparks = @(@(@(3,0),@(11,10)),@(@(7,10),@(14,0)),@(@(1,10),@(9,0)),@(@(5,0),@(13,10)))[$f]
      foreach ($p in $sparks) { Px $g $p[0] $p[1] 'spark' } }
    pal=@{ haze='3A4A55'; glow='7890A0'; bright='C0D8E8'; core='FFFFFF'; spark='E8F4FF' } },
 @{ n='ConstellationArrow'; dir=(Join-Path $proj 'Ranger'); w=9; h=20; frames=4; outline='B8A060'; noRim=@('core','star')
    draw={ param($g,$s,$f) $k=@(1.0,0.7,1.0,1.2)[$f]
      Seg $g 4.5 5 4.5 18.6 1.4 'shaft'
      Poly $g @(4.5,(4.4-4.2*$k),(4.5+1.7*$k),(4.4-0.8*$k),(4.5+4.5*$k),4.4,(4.5+1.7*$k),(4.4+0.8*$k),4.5,(4.4+4.2*$k),(4.5-1.7*$k),(4.4+0.8*$k),(4.5-4.5*$k),4.4,(4.5-1.7*$k),(4.4-0.8*$k)) 'star'
      Px $g 4.5 4.4 'core'; Poly $g @(4.5,14,7,17,6.4,19.4,4.5,17.4,2.6,19.4,2,17) 'fletch' }
    pal=@{ shaft=(Tone 'F0E8C8' 0.2 0.25); star='FFFFFF'; core='FFF8C0'; fletch=(Tone 'E0D8B0' 0.2 0.25) } },
 @{ n='StarShard'; dir=(Join-Path $proj 'Ranger'); w=9; h=9; frames=4; outline='B8A060'; noRim=@('core')
    draw={ param($g,$s,$f) $o=@(4.6,4.3,4.6,4.9)[$f]; $i=@(2.0,1.6,2.0,1.8)[$f]; $c=@(1.2,0.8,1.2,1.7)[$f]
      Star5 $g 4.5 4.6 $o $i 'star'; Ellipse $g 4.5 4.6 $c $c 'core' }
    pal=@{ star=(Tone 'FFF4D0' 0.2 0.2); core='FFFFFF' } },
 @{ n='SpectralDragon'; dir=(Join-Path $proj 'Ranger'); w=13; h=22; frames=4; outline='7090C0'; noRim=@('eye','core')
    draw={ param($g,$s,$f) $sw=@(0,1,0,-1)[$f]; $jaw=@(0,0.8,1.4,0.8)[$f]
      Seg $g 6.5 11 (6.5+$sw) 21 4.4 'body'; Poly $g @((4+$sw),18,(9+$sw),18,(7.6+$sw),21.8,(5.4+$sw),21.8) 'body'
      Ellipse $g 6.5 7 4.6 4.2 'body'; Poly $g @(3.4,8.6,9.6,8.6,10.6,(12+$jaw),6.5,(11+$jaw),2.4,(12+$jaw)) 'body'    # skull and jaw
      Seg $g 3.8 4 2 0.4 1.3 'horn'; Seg $g 9.2 4 11 0.4 1.3 'horn'
      Px $g 4.6 6.4 'eye'; Px $g 8.4 6.4 'eye'
      if ($f -eq 2) { Px $g 4.6 5.4 'eye'; Px $g 8.4 5.4 'eye' }
      Px $g 3.6 (9.6+$jaw*0.5) 'core'; Px $g 9.4 (9.6+$jaw*0.5) 'core'; Px $g 6.5 10 'core'
      foreach ($y in @(13,16,19)) { $dx = $sw*($y-11)/10; Seg $g (4.6+$dx) $y (8.4+$dx) $y 0.8 'rib' } }
    pal=@{ body=(Tone 'E0ECFF' 0.2 0.25); horn=(Tone 'F4F8FF' 0.1 0.2); eye='FFFFFF'; core='FFFFFF'; rib='B8CCF0' } },
 # ---------------- the boss's shots ----------------
 # What each Prototype throws out to hunt you (PrototypeSeeker, 2026-12-11), in its own colours.
 # Prototype-02's wing blade (D-057): one of the blades of its wings, dark steel, a gold spine and
 # tip, a gold collar at the root; a glint runs up it. Points UP (it flies head first).
 @{ n='PrototypeDrone'; dir=(Join-Path $proj 'Bosses'); w=9; h=20; frames=4; outline='120E14'; noRim=@('glint')
    draw={ param($g,$s,$f)
      Poly $g @(4.5,0, 8.2,6, 7.4,14.5, 4.5,17.5, 1.6,14.5, 0.8,6) 'steel'
      Poly $g @(4.5,0, 7,4.8, 2,4.8) 'gold'
      Seg $g 4.5 6 4.5 12 1 'gilt'
      Poly $g @(2.4,15.6, 6.6,15.6, 5.8,19.6, 3.2,19.6) 'gold'
      $gy=@(13,10,7,4)[$f]; Px $g 3 $gy 'glint'; if ($f -eq 3) { Px $g 4.5 1.5 'glint' } }
    pal=@{ steel=(Tone '4A4468' 0.34 0.4); gold=(Tone 'C39433' 0.36 0.42); gilt='EBC152'; glint='FFF7DC' } },
 # Prototype-01's chain (D-056): one link of the chains that held it, in their worn metal;
 # PrototypeChainLash draws it again and again along the lash, every other one squashed edge-on.
 @{ n='PrototypeChainLash'; dir=(Join-Path $proj 'Bosses'); w=7; h=10; outline='120E1A'; noRim=@()
    draw={ param($g) Ellipse $g 3.5 5 3.4 4.9 'link'; Ellipse $g 3.5 5 1.4 2.9 '' }
    pal=@{ link=(Tone '7A6C94' 0.38 0.45) } },
 # Prototype-01's soul wisp (D-056): violet soul-fire leaking out of the Failed Vessel, a bright
 # head and a flickering tail. Points UP (it flies head first, its tail behind it).
 @{ n='PrototypeSoulWisp'; dir=(Join-Path $proj 'Bosses'); w=11; h=17; frames=4; outline='2A0F46'; noRim=@('hot','core')
    draw={ param($g,$s,$f) $sw=@(0,0.9,0,-0.9)[$f]; $hr=@(3.6,3.9,3.6,3.3)[$f]; $tl=@(15.5,14.5,16.4,14.8)[$f]
      Poly $g @(1.6,6.5, 5.5,0.6, 9.4,6.5, (8+$sw),10.5, (5.5+$sw*1.6),$tl, (3+$sw),10.5) 'flame'
      Ellipse $g 5.5 5.8 $hr $hr 'flame'
      Poly $g @(3.6,7, 5.5,3, 7.4,7, (5.5+$sw),11.5) 'hot'
      Ellipse $g 5.5 6 1.6 1.6 'core' }
    pal=@{ flame=(Tone '8E3CE6' 0.34 0.4); hot='D77BFF'; core='F6ECFF' } },
 @{ n='PrototypePlasmaBolt'; dir=(Join-Path $proj 'Bosses'); w=8; h=16; frames=4; outline='9C9CA6'; noRim=@('core','spark')
    draw={ param($g,$s,$f) $len=@(15.2,14.0,15.2,13.4)[$f]
      Dart $g 4 0.4 $len 7 'body' 'core'
      if ($f -eq 0 -or $f -eq 2) { Px $g 4 0.6 'spark' } }
    pal=@{ body=(Tone 'ECECF0' 0.2 0.2); core='FFFFFF'; spark='FFFFFF' } }, @{ n='PrototypeShockwave'; dir=(Join-Path $proj 'Bosses'); w=4; h=4; outline='9C9CA6'; noRim=@()
    draw={ param($g) Ellipse $g 2 2 1.9 1.9 'ring' }
    pal=@{ ring=(Tone 'E2E2E8' 0.2 0.2) } },
 # Prototype-01 as a Warrior (D-070, 2026-12-18). Drawn pale, like every Prototype shot: the code
 # tints them with the Prototype's colour (PrototypeShotColors). All light, so nothing has a rim.
 # Its WARNING: one chevron pointing along the line; PrototypeWarningLine repeats it every 16 px
 # down the path of the blow to come, so the warning also says which way the blow goes.
 @{ n='PrototypeWarningLine'; dir=(Join-Path $proj 'Bosses'); w=8; h=6; outline='9C9CA6'; noRim=@('dim','lit')
    draw={ param($g) Box $g 0 2.5 7.9 3.4 'dim'; Seg $g 2 0.6 5.4 3 1 'lit'; Seg $g 5.4 3 2 5.4 1 'lit' }
    pal=@{ dim='B8B8C4'; lit='FFFFFF' } },
 # Its EXECUTION: a stretch of a tear in the air, white-hot down its middle, ragged at its edges;
 # PrototypeExecutionRift repeats it all along the cut.
 @{ n='PrototypeExecutionRift'; dir=(Join-Path $proj 'Bosses'); w=8; h=12; outline='9C9CA6'; noRim=@('haze','body','core')
    draw={ param($g)
      Poly $g @(0,3, 2,2.2, 3.5,3.2, 5,1.6, 6.5,2.8, 8,2.2, 8,9.8, 6.5,9.2, 5,10.6, 3.5,8.8, 2,9.8, 0,9) 'haze'
      Poly $g @(0,4.4, 2.5,4, 4.5,4.6, 6,3.8, 8,4.4, 8,7.6, 6,8.2, 4.5,7.4, 2.5,8, 0,7.6) 'body'
      Box $g 0 5.2 7.9 6.4 'core' }
    pal=@{ haze='8A8A9A'; body='D8D8E4'; core='FFFFFF' } },
 # Its BLADE'S SMEAR: the band of light a great sword leaves behind it, bright at its leading edge
 # and fading behind; PrototypeBladeStrike stretches it along the blade.
 @{ n='PrototypeBladeStrike'; dir=(Join-Path $proj 'Bosses'); w=4; h=4; outline='9C9CA6'; noRim=@('edge','mid','fade')
    draw={ param($g) Box $g 0 0 3.9 0.9 'edge'; Box $g 0 1 3.9 1.9 'mid'; Box $g 0 2 3.9 3.9 'fade' }
    pal=@{ edge='FFFFFF'; mid='C8C8D4'; fade='7E7E8E' } },
 # Its FISSURE: a low wall of fire standing in a crack in the ground, its tongues licking up out of
 # step (4 frames). PrototypeGroundRupture draws it standing on its feet.
 @{ n='PrototypeGroundRupture'; dir=(Join-Path $proj 'Bosses'); w=14; h=24; frames=4; outline='9C9CA6'; noRim=@('flame','hot','core')
    draw={ param($g,$s,$f)
      $h1=@(14,17,12,16)[$f]; $h2=@(20,16,22,18)[$f]; $h3=@(13,15,17,12)[$f]; $ln=@(0,0.8,0,-0.8)[$f]
      Poly $g @(0.5,23.5, 1.5,(24-$h1*0.6), (3+$ln),(24-$h1), 4.5,(24-$h1*0.5), (7+$ln),(24-$h2), 9.5,(24-$h3*0.55), (11+$ln),(24-$h3), 12.5,(24-$h3*0.5), 13.5,23.5) 'flame'
      Poly $g @(2.5,23.5, (4+$ln*0.6),(24-$h1*0.55), 5.5,(24-$h2*0.4), (7+$ln*0.6),(24-$h2*0.75), 8.5,(24-$h2*0.4), (10+$ln*0.6),(24-$h3*0.55), 11.5,23.5) 'hot'
      Box $g 1 22 12.9 23.9 'core' }
    pal=@{ flame='9E9EAE'; hot='DCDCE8'; core='FFFFFF' } },
 # Prototype-01 as a Mage (D-070, 2026-12-18): pale like the Warrior's, tinted by the code.
 # Its RUNE TRAP: a circle of runes seen from above -- two rings, eight glyphs between them that
 # turn a step each frame, a six-pointed star in the middle. PrototypeRuneTrap lays it flat on the
 # ground (squashed) and fills it with light until it bursts.
 @{ n='PrototypeRuneTrap'; dir=(Join-Path $proj 'Bosses'); w=24; h=24; frames=4; outline='9C9CA6'; noRim=@('ring','mark','dim','core')
    draw={ param($g,$s,$f)
      for ($y=0;$y -lt 24;$y++){ for ($x=0;$x -lt 24;$x++){
        $d=[Math]::Sqrt(($x+0.5-12)*($x+0.5-12)+($y+0.5-12)*($y+0.5-12))
        if ($d -ge 10.6 -and $d -le 11.8) { Px $g $x $y 'ring' } elseif ($d -ge 7.2 -and $d -le 8.1) { Px $g $x $y 'dim' } } }
      for ($i=0;$i -lt 8;$i++){
        $a = ($i/8)*2*[Math]::PI + $f*[Math]::PI/16
        $cx = 12 + 9.4*[Math]::Cos($a); $cy = 12 + 9.4*[Math]::Sin($a)
        if ($i % 2 -eq 0) { Seg $g ($cx-0.8*[Math]::Sin($a)) ($cy+0.8*[Math]::Cos($a)) ($cx+0.8*[Math]::Sin($a)) ($cy-0.8*[Math]::Cos($a)) 1 'mark' }
        else { Px $g $cx $cy 'mark' }
      }
      for ($i=0;$i -lt 6;$i++){
        $a1 = ($i/6)*2*[Math]::PI - $f*[Math]::PI/24; $a2 = $a1 + 2*[Math]::PI/3
        Seg $g (12+6.6*[Math]::Cos($a1)) (12+6.6*[Math]::Sin($a1)) (12+6.6*[Math]::Cos($a2)) (12+6.6*[Math]::Sin($a2)) 1 'dim'
      }
      Ellipse $g 12 12 1.6 1.6 'core' }
    pal=@{ ring='E4E4EC'; mark='FFFFFF'; dim='9A9AAA'; core='FFFFFF' } },
 # Its RUNE PILLAR: a stretch of a column of fire, its edges licking in waves that repeat every 24
 # rows (so PrototypeRunePillar stacks it up the column without a seam), its heart white.
 @{ n='PrototypeRunePillar'; dir=(Join-Path $proj 'Bosses'); w=16; h=24; frames=4; outline='9C9CA6'; noRim=@('flame','hot','core')
    draw={ param($g,$s,$f)
      for ($y=0;$y -lt 24;$y++){
        $ph = 2*[Math]::PI*($y/24) + $f*[Math]::PI/2
        $l = 2.2 + 1.4*[Math]::Sin($ph); $r = 13.8 + 1.4*[Math]::Sin($ph + 2.1)
        $hl = 5 + 1*[Math]::Sin($ph + 1); $hr = 11 + 1*[Math]::Sin($ph + 3)
        for ($x=0;$x -lt 16;$x++){
          $c = $x + 0.5
          if ($c -ge 7.2 -and $c -le 8.8) { Px $g $x $y 'core' } elseif ($c -ge $hl -and $c -le $hr) { Px $g $x $y 'hot' } elseif ($c -ge $l -and $c -le $r) { Px $g $x $y 'flame' }
        } } }
    pal=@{ flame='9E9EAE'; hot='DCDCE8'; core='FFFFFF' } },
 # Its ORB: a ball of light -- a dim halo, its body, a white heart lit from the top left -- and four
 # sparks circling it a step each frame. (2026-12-18: first drawn 14 wide with no halo, it read as
 # a little square; now 18 with three rings.)
 @{ n='PrototypeArcaneOrb'; dir=(Join-Path $proj 'Bosses'); w=18; h=18; frames=4; outline='9C9CA6'; noRim=@('haze','glow','core','spark')
    draw={ param($g,$s,$f)
      Ellipse $g 9 9 7.0 7.0 'haze'; Ellipse $g 9 9 5.2 5.2 'glow'; Ellipse $g 8.6 8.6 3.0 3.0 'core'; Px $g 7.4 6.8 'spark'
      for ($i=0;$i -lt 4;$i++){ $a = $i*[Math]::PI/2 + $f*[Math]::PI/8; Px $g (9+8.2*[Math]::Cos($a)) (9+8.2*[Math]::Sin($a)) 'spark' } }
    pal=@{ haze='8E8E9E'; glow='C8C8D4'; core='FFFFFF'; spark='FFFFFF' } },
 # Its BEAM: a stretch of the arcane ray lying along +x, its haze waving in a wave that repeats
 # every 8 columns (PrototypeArcaneBeam lays it end to end without a seam), a white core.
 @{ n='PrototypeArcaneBeam'; dir=(Join-Path $proj 'Bosses'); w=8; h=16; frames=4; outline='9C9CA6'; noRim=@('haze','body','core')
    draw={ param($g,$s,$f)
      for ($x=0;$x -lt 8;$x++){
        $ph = 2*[Math]::PI*($x/8) + $f*[Math]::PI/2
        $ht = 1.4 + 1.1*[Math]::Sin($ph); $hb = 14.6 - 1.1*[Math]::Sin($ph + 1.6)
        for ($y=0;$y -lt 16;$y++){
          $c = $y + 0.5
          if ($c -ge 6.6 -and $c -le 9.4) { Px $g $x $y 'core' } elseif ($c -ge 4.2 -and $c -le 11.8) { Px $g $x $y 'body' } elseif ($c -ge $ht -and $c -le $hb) { Px $g $x $y 'haze' }
        } } }
    pal=@{ haze='8A8A9A'; body='D8D8E4'; core='FFFFFF' } },
 # Its FALLING STAR: a four-pointed star at its head and a tail of light behind it, a bright streak
 # down the tail's middle; it twinkles. Points UP (it falls head first). (2026-12-18: first drawn
 # 12 wide with a thread of a tail, it vanished on its own warning line; now 16 wide.)
 @{ n='PrototypeFallingStar'; dir=(Join-Path $proj 'Bosses'); w=16; h=24; frames=4; outline='9C9CA6'; noRim=@('tail','streak','glow','core')
    draw={ param($g,$s,$f)
      $tl = @(23.5,22,23,21.5)[$f]; $r = @(7.2,6.2,6.8,6.0)[$f]
      Poly $g @(4.4,9, 8,7, 11.6,9, 9.6,16, 8,$tl, 6.4,16) 'tail'
      Poly $g @(6.8,9, 8,8, 9.2,9, 8.6,15, 8,($tl-3), 7.4,15) 'streak'
      Poly $g @(8,(7.5-$r), 9.4,6.1, (8+$r),7.5, 9.4,8.9, 8,(7.5+$r), 6.6,8.9, (8-$r),7.5, 6.6,6.1) 'glow'
      Ellipse $g 8 7.5 2.0 2.0 'core'
      if ($f -eq 0 -or $f -eq 2) { Px $g 8 (8-$r) 'core' } }
    pal=@{ tail='9A9AAA'; streak='E8E8F0'; glow='DCDCE8'; core='FFFFFF' } },
 # ---------------- Prototype-01 as a Ranger (D-070, 2026-12-18) ----------------
 # Its ARROW: a head of light, a shaft of bone and three vanes; a glint runs down the head and the
 # vanes flutter. Points UP (it flies head first).
 @{ n='PrototypeBoneArrow'; dir=(Join-Path $proj 'Bosses'); w=8; h=22; frames=4; outline='9C9CA6'; noRim=@('head','core')
    draw={ param($g,$s,$f)
      $vy = @(0,0.6,0,-0.6)[$f]
      Poly $g @(1,(14+$vy), 3,13, 3,19, 0.5,(21.5+$vy)) 'vane'; Poly $g @(7,(14-$vy), 5,13, 5,19, 7.5,(21.5-$vy)) 'vane'
      Box $g 3 6 4 20 'shaft'
      Poly $g @(4,0, 7.5,6, 5,5.2, 5,7, 3,7, 3,5.2, 0.5,6) 'head'
      Px $g 4 (1 + $f) 'core' }
    pal=@{ head='E0E0EA'; shaft='A0A0B0'; vane='C4C4D2'; core='FFFFFF' } },
 # Its MARKED SHOT: a heavy arrowhead of light with a white heart, a bright shaft, and a spiral of
 # light wound round the shaft that turns a quarter each frame. Points UP.
 @{ n='PrototypePiercingShot'; dir=(Join-Path $proj 'Bosses'); w=12; h=24; frames=4; outline='9C9CA6'; noRim=@('glow','core','streak','tail')
    draw={ param($g,$s,$f)
      for ($y=10;$y -lt 24;$y++){ $x = 5.5 + 3.4*[Math]::Sin($f*[Math]::PI/2 + $y*0.9); Px $g $x $y 'tail' }
      Box $g 5 9 6 23 'streak'
      Poly $g @(6,0, 11.5,9, 8,8, 8,10.5, 4,10.5, 4,8, 0.5,9) 'glow'
      Poly $g @(6,1.8, 8.6,7.4, 6,8.8, 3.4,7.4) 'core' }
    pal=@{ glow='DCDCE8'; core='FFFFFF'; streak='E8E8F0'; tail='9A9AAA' } },

 # ---------------- curse, elements, the yoyo ----------------
 @{ n='CurseBolt'; dir=$proj; w=8; h=8; outline='C0A0D8'; noRim=@('core')
    draw={ param($g) Ellipse $g 4 4 3.8 3.8 'body'; Ellipse $g 4 4 1.7 1.7 'core'; Px $g 0.6 1 'body'; Px $g 7 6.6 'body' }
    pal=@{ body=(Tone 'F0E4FF' 0.2 0.2); core='FFFFFF' } },
 # Four frames (2026-12-05): a heartbeat -- the spikes draw in while the void at its heart swells.
 @{ n='CurseOrb'; dir=$proj; w=12; h=12; frames=4; outline='C0A0D8'; noRim=@('void')
    draw={ param($g,$s,$f)
      $sp = @(5.8,5.5,5.2,5.5)[$f]; $vr = @(1.8,2.0,2.2,2.0)[$f]
      foreach ($a in 0,45,90,135,180,225,270,315) { $r=[Math]::PI*$a/180; Seg $g 6 6 (6+$sp*[Math]::Cos($r)) (6+$sp*[Math]::Sin($r)) 1.2 'spike' }
      Ellipse $g 6 6 4 4 'body'; Ellipse $g 6 6 $vr $vr 'void' }
    pal=@{ spike=(Tone 'E0D0F4' 0.2 0.25); body=(Tone 'F4ECFF' 0.15 0.2); void='2A0A3A' } },
 @{ n='ElementalArsenalBolt'; dir=$proj; w=7; h=7; outline='B0B0B8'; noRim=@('core','spark')
    draw={ param($g) Ellipse $g 3.5 3.5 3.3 3.3 'body'; Ellipse $g 3.5 3.5 1.5 1.5 'core'; Px $g 3.5 0 'spark'; Px $g 3.5 6.5 'spark'; Px $g 0 3.5 'spark'; Px $g 6.5 3.5 'spark' }
    pal=@{ body=(Tone 'F0F0F4' 0.1 0.2); core='FFFFFF'; spark='FFFFFF' } },
 @{ n='PracticeYoyoProjectile'; dir=(Join-Path $proj 'Promotion'); w=8; h=8; outline='3A2410'; noRim=@()
    draw={ param($g) Ellipse $g 4 4 3.8 3.8 'wood'; Ellipse $g 4 4 2.4 2.4 'wood2'; Px $g 4 4 'axle'; Px $g 2.4 2.2 'shine' }
    pal=@{ wood=(Tone 'A06A38' 0.3 0.3); wood2=(Tone 'C89058' 0.25 0.25); axle='2A1808'; shine='F0D8B0' } },

 # ---------------- the Swordsman's planted effects (full colour) ----------------
 # Four frames each (2026-12-05). The spike is a life, not a loop: BoneSpike.cs picks the frame
 # by age -- 0 and 1 burst up out of the ground (the bottom row is the ground), 2 stands,
 # 3 crumbles in its last ticks.
 @{ n='BoneSpike'; dir=(Join-Path $proj 'Warrior'); w=9; h=22; frames=4; outline='4A4030'; noRim=@()
    draw={ param($g,$s,$f)
      $r = @(11,5,0,0)[$f]; $sh = @(3,1.5,0,0)[$f]
      if ($f -lt 3) { Poly $g @(4.5,(0.2+$r),7.2,(8+$r),8.6,(21.8+$r),0.4,(21.8+$r),1.8,(8+$r)) 'bone' }
      else { Poly $g @(1.8,8,3,5,4.2,6.6,5.8,4.4,7.2,8,8.6,21.8,0.4,21.8) 'bone' }
      Poly $g @(0,21.8,2.6,(15+$sh),3.6,21.8) 'bone'; Poly $g @(9,21.8,6.4,(16+$sh),5.4,21.8) 'bone'
      if ($f -eq 1 -or $f -eq 2) { Seg $g 4 (6+$r) 3.4 (12+$r) 0.7 'crack'; Seg $g 5.6 (13+$r) 6.2 (18+$r) 0.7 'crack'; Px $g 4.5 (3+$r) 'shine' }
      if ($f -eq 3) { Seg $g 4 7 3.2 14 0.7 'crack'; Seg $g 5.6 11 6.4 19 0.7 'crack'; Seg $g 2.4 16 3.4 20 0.7 'crack' } }
    pal=@{ bone=(Tone 'E8E0C8' 0.25 0.3); crack='8A7A58'; shine='FFFBEE' } },
 # The thorns breathe: tucked in (frame 0), out to full length (frame 2). It measured 0.28
 # contrast at 7x7 (2026-12-04): Finish draws the outline INSIDE the shape, so its 1-pixel thorns
 # were all outline and the seed showed a 3x3 centre. Now 11x11: a bigger seed, thorns wide at
 # the base, and pale points that take no outline (noRim).
 @{ n='ThornSeed'; dir=(Join-Path $proj 'Warrior'); w=11; h=11; frames=4; outline='14240E'; noRim=@('tip')
    draw={ param($g,$s,$f)
      $t = @(4.2,4.8,5.5,4.8)[$f]; $c = 5.5
      Ellipse $g $c $c 3.2 3.2 'seed'
      Poly $g @($c,($c-$t),($c+1.3),($c-2),($c-1.3),($c-2)) 'thorn'
      Poly $g @($c,($c+$t),($c+1.3),($c+2),($c-1.3),($c+2)) 'thorn'
      Poly $g @(($c-$t),$c,($c-2),($c-1.3),($c-2),($c+1.3)) 'thorn'
      Poly $g @(($c+$t),$c,($c+2),($c-1.3),($c+2),($c+1.3)) 'thorn'
      Px $g $c ($c-$t+0.4) 'tip'; Px $g $c ($c+$t-0.4) 'tip'; Px $g ($c-$t+0.4) $c 'tip'; Px $g ($c+$t-0.4) $c 'tip'
      Px $g 4 4 'shine'; Px $g 5 4 'shine'; Px $g 4 5 'shine' }
    pal=@{ seed=(Tone '5E9438' 0.35 0.3); thorn=(Tone '3A5E24' 0.25 0.3); tip='C8D890'; shine='D8F0A8' } },
 # The cracks flicker: full (frame 0), dimming (1), flaring (2), nearly out (3).
 @{ n='EmberPatch'; dir=(Join-Path $proj 'Warrior'); w=10; h=10; frames=4; outline='2A0A04'; noRim=@('glow','hot')
    draw={ param($g,$s,$f)
      $a = @(1,0.7,1.15,0.5)[$f]
      Ellipse $g 5 5.6 4.8 3.8 'crust'; Ellipse $g 3.6 3.6 1.6 1.4 'crust'
      Seg $g (5-3*$a) 5.6 (5+3*$a) 5.4 0.9 'glow'; Seg $g (4.8-0.8*$a) (5.4-2.2*$a) (4.8+0.8*$a) (5.4+2.2*$a) 0.8 'glow'
      if ($f -ne 3) { Px $g 6.4 4.4 'hot' }
      if ($f -eq 0 -or $f -eq 2) { Px $g 3 6.6 'hot' }
      if ($f -ge 2) { Px $g 5 5.4 'hot' } }
    pal=@{ crust=(Tone '4A2418' 0.2 0.3); glow='FF8020'; hot='FFE080' } },

 # ---------------- the Infinity arsenal (2026-09-23) ----------------
 # A dart of pure mana, drawn near-white: ManaBolt.GetAlpha tints it per signature (star gold,
 # siphon violet, loop mint...). Points UP; the AI turns it with velocity.ToRotation() + PiOver2.
 @{ n='ManaBolt'; dir=$proj; w=6; h=14; outline='A8B0C8'; noRim=@('core')
    draw={ param($g) Dart $g 3 0.4 13.2 5 'body' 'core'; Px $g 3 1.4 'core' }
    pal=@{ body=(Tone 'EEF2FF' 0.1 0.2); core='FFFFFF' } },
 # The Boundless Orb's singularity: full colour -- a dark knot inside a bright ring, spun.
 @{ n='ManaSingularity'; dir=$proj; w=14; h=14; outline='1A2050'; noRim=@('ring','spark')
    draw={ param($g) Ellipse $g 7 7 6.4 6.4 'halo'; Ellipse $g 7 7 4.6 4.6 'ring'; Ellipse $g 7 7 3 3 'void'; Px $g 7 0.6 'spark'; Px $g 13.4 7 'spark'; Px $g 7 13.4 'spark'; Px $g 0.6 7 'spark'; Px $g 5.6 5.6 'glint' }
    pal=@{ halo=(Tone '4A60C0' 0.25 0.3); ring='C8D8FF'; void='0E1238'; spark='FFFFFF'; glint='6A80E0' } },
 # ---------------- every Infinity weapon's own bolt (2026-09-25) ----------------
 # The arsenal fired one near-white dart tinted seven ways: in flight the Mana Spark and the
 # Arcane Siphon were the same shot in two colours. Each look is drawn in full colour and
 # ManaBolt.PreDraw picks it by the bolt's signature: darts point UP and turn with the velocity,
 # the star, the ring, the spark, the crystal and the orb spin, the runes stand upright.
 @{ n='ManaBolt_Spark'; dir=$proj; w=7; h=7; outline='1E3A7A'; noRim=@('core')
    draw={ param($g) StarN $g 3.5 3.5 3.4 1.0 4 0 'body'; StarN $g 3.5 3.5 2.2 0.8 4 ([Math]::PI/4) 'body'; Ellipse $g 3.5 3.5 1.0 1.0 'core' }
    pal=@{ body=(Tone '8AB8FF' 0.3 0.3); core='FFFFFF' } },
 @{ n='ManaBolt_Star'; dir=$proj; w=9; h=9; outline='8A5A10'; noRim=@('star','lit','core')
    draw={ param($g) Star5 $g 4.5 4.6 4.5 1.9 'star'; Star5 $g 4.5 4.6 2.8 1.2 'lit'; Ellipse $g 4.5 4.6 0.9 0.9 'core' }
    pal=@{ star='F2A820'; lit='FFDC5A'; core='FFFFFF' } },
 @{ n='ManaBolt_Well'; dir=$proj; w=7; h=10; outline='153A6A'; noRim=@('shine')
    draw={ param($g) Ellipse $g 3.5 6.3 3.2 3.4 'water'; Poly $g @(3.5,0.2,5.8,4.6,1.2,4.6) 'water'; Px $g 2.2 5.2 'shine'; Px $g 2.6 4.4 'shine' }
    pal=@{ water=(Tone '4AA0EE' 0.35 0.35); shine='F0FAFF' } },
 @{ n='ManaBolt_Siphon'; dir=$proj; w=8; h=12; outline='2A0E4A'; noRim=@('glow')
    draw={ param($g) Ellipse $g 4 6.6 3.7 5.9 'fang'; Ellipse $g 5.9 7.6 2.9 5.2 ''; Poly $g @(3.4,0.2,4.6,0.2,4.6,2.6) 'fang'; Seg $g 1.6 3.4 1.4 8.6 0.6 'glow' }
    pal=@{ fang=(Tone '9A58E0' 0.35 0.3); glow='F0C0FF' } },
 @{ n='ManaBolt_Recursion'; dir=$proj; w=7; h=11; outline='0E3A4A'; noRim=@('glint','edge')
    draw={ param($g) Poly $g @(3.5,0.2,6.8,5.5,3.5,10.8,0.2,5.5) 'facetL'; Poly $g @(3.5,0.2,6.8,5.5,3.5,10.8) 'facetR'; Seg $g 3.5 1.6 3.5 9.4 0.6 'edge'; Px $g 2 4.5 'glint' }
    pal=@{ facetL=(Tone '8AE8FF' 0.3 0.25); facetR=(Tone '3AB0D8' 0.25 0.3); edge='D8FAFF'; glint='FFFFFF' } },
 @{ n='ManaBolt_Shard'; dir=$proj; w=4; h=7; outline='0E3A4A'; noRim=@('glint')
    draw={ param($g) Poly $g @(2,0.2,3.8,3.5,2,6.8,0.2,3.5) 'shard'; Px $g 1.4 2.6 'glint' }
    pal=@{ shard=(Tone 'A8F0FF' 0.25 0.3); glint='FFFFFF' } },
 @{ n='ManaBolt_Loop'; dir=$proj; w=9; h=9; outline='0A4A3A'; noRim=@('hot')
    draw={ param($g) Ellipse $g 4.5 4.5 4.3 4.3 'ring'; Ellipse $g 4.5 4.5 2.3 2.3 ''; Px $g 6.5 1.2 'hot'; Px $g 7.6 2.4 'hot'; Px $g 7.9 3.8 'hot' }
    pal=@{ ring=(Tone '5AE8B8' 0.3 0.3); hot='F0FFF8' } },
 @{ n='ManaBolt_Rune0'; dir=$proj; w=7; h=9; outline='1A2A5A'; noRim=@('rune')
    draw={ param($g) foreach ($k in @(@('edge',2.2),@('rune',0.9))) { Seg $g 2.5 1 2.5 8 $k[1] $k[0]; Seg $g 2.5 2 5 1 $k[1] $k[0]; Seg $g 2.5 4.2 5 3.2 $k[1] $k[0] } }
    pal=@{ edge=(Tone '7A96E0' 0.3 0.3); rune='FFFFFF' } },
 @{ n='ManaBolt_Rune1'; dir=$proj; w=7; h=9; outline='1A2A5A'; noRim=@('rune')
    draw={ param($g) foreach ($cy in @(2.9,6.1)) { Ellipse $g 3.5 $cy 2.3 2.2 'edge' }; foreach ($cy in @(2.9,6.1)) { Ellipse $g 3.5 $cy 1.6 1.6 'rune'; Ellipse $g 3.5 $cy 0.6 0.6 '' } }
    pal=@{ edge=(Tone '7A96E0' 0.3 0.3); rune='FFFFFF' } },
 @{ n='ManaBolt_Rune2'; dir=$proj; w=7; h=9; outline='1A2A5A'; noRim=@('rune')
    draw={ param($g) foreach ($k in @(@('edge',2.2),@('rune',0.9))) { Seg $g 3.5 1 3.5 8 $k[1] $k[0]; Seg $g 3.5 4 1.2 1.4 $k[1] $k[0]; Seg $g 3.5 4 5.8 1.4 $k[1] $k[0] } }
    pal=@{ edge=(Tone '7A96E0' 0.3 0.3); rune='FFFFFF' } },
 @{ n='ManaBolt_Page'; dir=$proj; w=7; h=8; outline='3A2A5A'; noRim=@('ink')
    draw={ param($g) Box $g 0.5 0.5 6.2 7.2 'paper'; Poly $g @(4.6,0.3,6.5,0.3,6.5,2.3) ''; Poly $g @(4.6,0.5,4.6,2.2,6.3,2.2) 'fold'; Seg $g 1.6 3.4 5 3.4 0.6 'ink'; Seg $g 1.6 5.2 4.4 5.2 0.6 'ink' }
    pal=@{ paper=(Tone 'E6DEF8' 0.2 0.25); fold=(Tone 'B8A8E0' 0.2 0.25); ink='7A9CFF' } },
 @{ n='ManaBolt_Orb'; dir=$proj; w=9; h=9; outline='0A1438'; noRim=@('glint','swirl')
    draw={ param($g) Ellipse $g 4.5 4.5 4.3 4.3 'orb'; Px $g 3 5.5 'swirl'; Px $g 4 6.3 'swirl'; Px $g 5.4 6 'swirl'; Px $g 6 4.6 'swirl'; Px $g 5.2 3.4 'swirl'; Px $g 2.4 2.4 'glint' }
    pal=@{ orb=(Tone '3A5AD8' 0.35 0.35); swirl='A8C0FF'; glint='FFFFFF' } },
 # The Arcane Overload's drops (2026-09-26): a drop of mana that orbits the Infinity Mage (the
 # readout's drop, small, tip up) and the bolt it fires -- a round head leading, a tail behind,
 # pointing UP like every dart here.
 # Four frames each (2026-12-05): the drop wobbles like water (its belly squashes and stretches,
 # the shine slides with it); the bolt's tail flickers.
 @{ n='OverloadDrop'; dir=$proj; w=9; h=12; frames=4; outline='143A6E'; noRim=@('shine')
    draw={ param($g,$s,$f)
      $rx = @(4.2,4.4,4.2,4.0)[$f]; $ry = @(3.8,3.6,3.8,4.0)[$f]; $cy = 12 - $ry - 0.2; $sy = @(0,0.4,0,-0.4)[$f]
      Ellipse $g 4.5 $cy $rx $ry 'water'; Poly $g @(4.5,0.2,8.2,6.4,0.8,6.4) 'water'
      Px $g 2.4 (6.6+$sy) 'shine'; Px $g 2.6 (5.6+$sy) 'shine'; Px $g 3.4 (4.4+$sy) 'shine' }
    pal=@{ water=(Tone '8CC8FF' 0.4 0.35); shine='FFFFFF' } },
 @{ n='OverloadDropBolt'; dir=$proj; w=5; h=8; frames=4; outline='1A4A8A'; noRim=@('core')
    draw={ param($g,$s,$f)
      $tail = @(7.8,7.0,7.8,6.6)[$f]
      Ellipse $g 2.5 2.4 2.3 2.2 'water'; Poly $g @(0.6,2.8,4.4,2.8,2.5,$tail) 'water'
      Px $g 2 1.6 'core'; Px $g 2.5 2.6 'core'; if ($f -eq 0 -or $f -eq 2) { Px $g 2.5 3.6 'core' } }
    pal=@{ water=(Tone 'B8E0FF' 0.4 0.35); core='FFFFFF' } },

 # ---------------- every curse weapon's own bolt (2026-09-30) ----------------
 # Eleven of the twelve curse weapons fired one purple ball (owner: "hiciste que cada arma sea
 # unica?"). CurseBolt.PreDraw picks a look by the bolt's signature (CurseSignatures), in full
 # colour: darts point UP and turn with the flight (Eclipse, Forbidden, Sin, Blaze, Necro,
 # Sentence); the void, the collapse, the rift, its shards and the black sun spin; the hex, the
 # skull, the wraith, the flame and the pool stand upright, and the skull and the wraith face
 # RIGHT (they flip to face their way).
 @{ n='CurseBolt_Hex'; dir=$proj; w=9; h=9; outline='2A0A3A'; noRim=@('glyph','eye')
    draw={ param($g) Ellipse $g 4.5 4.5 4.4 4.4 'ring'; Ellipse $g 4.5 4.5 3.1 3.1 ''; Seg $g 2.7 3.2 6.3 3.2 0.8 'glyph'; Seg $g 2.7 3.2 4.5 6.6 0.8 'glyph'; Seg $g 6.3 3.2 4.5 6.6 0.8 'glyph'; Px $g 4.5 4.4 'eye' }
    pal=@{ ring=(Tone 'A050E0' 0.3 0.3); glyph='F0C8FF'; eye='FFFFFF' } },
 @{ n='CurseBolt_Void'; dir=$proj; w=9; h=9; outline='1A0828'; noRim=@('void','glow')
    draw={ param($g) Ellipse $g 4.5 4.5 4.3 4.3 'rim'; Ellipse $g 4.5 4.5 2.9 2.9 'void'; Px $g 1.2 3 'glow'; Px $g 7.8 6 'glow'; Px $g 3 7.8 'glow'; Px $g 6 1.2 'glow'; Px $g 5.4 3.6 'glow' }
    pal=@{ rim=(Tone '6A3AB0' 0.3 0.3); void='0A0412'; glow='D0A8FF' } },
 @{ n='CurseBolt_Eclipse'; dir=$proj; w=6; h=9; outline='0A0612'; noRim=@('corona','spark')
    draw={ param($g) Poly $g @(1.2,4.6,4.8,4.6,3,8.8) 'tail'; Ellipse $g 3 3.2 2.8 2.8 'corona'; Ellipse $g 3 3.7 2.2 2.2 'moon'; Px $g 3 0.3 'spark' }
    pal=@{ tail=(Tone '5A3A8A' 0.3 0.3); corona='F0E0FF'; moon='120A1C'; spark='FFFFFF' } },
 @{ n='CurseBolt_BlackSun'; dir=$proj; w=13; h=13; outline='2A1840'; noRim=@('ray','corona','sun')
    draw={ param($g) foreach ($a in 0,45,90,135,180,225,270,315) { $r=[Math]::PI*$a/180; Seg $g 6.5 6.5 (6.5+6.2*[Math]::Cos($r)) (6.5+6.2*[Math]::Sin($r)) 1 'ray' }; Ellipse $g 6.5 6.5 4.7 4.7 'corona'; Ellipse $g 6.5 6.5 3.7 3.7 'sun' }
    pal=@{ ray='E8D0FF'; corona='F4E8FF'; sun='08040E' } },
 @{ n='CurseBolt_Forbidden'; dir=$proj; w=8; h=11; outline='1E0A2A'; noRim=@('seal')
    draw={ param($g) Ellipse $g 4 4.4 3.7 3.8 'ooze'; Poly $g @(1.4,6,6.6,6,4,10.8) 'ooze'; Seg $g 2.6 3 5.4 5.8 0.7 'seal'; Seg $g 5.4 3 2.6 5.8 0.7 'seal' }
    pal=@{ ooze=(Tone '8040B0' 0.3 0.3); seal='B8FF50' } },
 @{ n='CurseBolt_Pool'; dir=$proj; w=24; h=7; outline='142A08'; noRim=@('shine','bubble')
    draw={ param($g) Ellipse $g 12 4.6 11.6 2.3 'pool'; Seg $g 6 3.8 10 3.8 0.6 'shine'; Px $g 16 4.2 'bubble'; Px $g 18.6 3.6 'bubble'; Ellipse $g 8 1.6 0.9 0.9 'bubble'; Px $g 14.4 0.6 'bubble' }
    pal=@{ pool=(Tone '5A9A28' 0.35 0.3); shine='D8FF90'; bubble='B8F070' } },
 @{ n='CurseBolt_Abyss'; dir=$proj; w=11; h=11; outline='0A0210'; noRim=@('eye')
    draw={ param($g) Ellipse $g 5.5 4.6 4.2 3.8 'bone'; Poly $g @(3.2,6.6,7.8,6.6,7,9.8,4,9.8) 'bone'; Ellipse $g 3.9 4.8 0.9 1.1 'eye'; Ellipse $g 7.1 4.8 0.9 1.1 'eye'; Px $g 5.5 6.6 'dark'; Seg $g 4.2 8.4 6.8 8.4 0.5 'dark'; Px $g 5 9.2 'dark'; Px $g 6 9.2 'dark'; Seg $g 2.4 2.4 0.4 0.2 1.1 'horn'; Seg $g 8.6 2.4 10.6 0.2 1.1 'horn' }
    pal=@{ bone=(Tone '5A2A80' 0.3 0.3); eye='E070FF'; dark='14041E'; horn=(Tone '2A1438' 0.2 0.3) } },
 @{ n='CurseBolt_Sin'; dir=$proj; w=7; h=11; outline='2A0410'; noRim=@('core')
    draw={ param($g) Poly $g @(3.5,0.2,6.2,4,5,10.8,3.5,8.6,2,10.8,0.8,4) 'thorn'; Seg $g 3.5 1.4 3.5 7 0.8 'core'; Px $g 0.4 5.6 'thorn'; Px $g 6.4 5.6 'thorn' }
    pal=@{ thorn=(Tone 'B01E50' 0.35 0.3); core='FF90B0' } },
 @{ n='CurseBolt_Blaze'; dir=$proj; w=8; h=12; outline='143A06'; noRim=@('core')
    draw={ param($g) Ellipse $g 4 4 3.4 3.4 'fire'; Poly $g @(1,4.6,7,4.6,5.6,9,4,11.8,2.4,9) 'fire'; Ellipse $g 4 4.2 1.6 1.7 'core' }
    pal=@{ fire=(Tone '6ACC20' 0.3 0.3); core='E8FFB0' } },
 @{ n='CurseBolt_Flame'; dir=$proj; w=6; h=8; outline='1A4008'; noRim=@('core')
    draw={ param($g) Poly $g @(0.8,6.2,5.2,6.2,4.2,2.6,3,0.2,1.8,2.8) 'fire'; Ellipse $g 3 6 2.4 1.8 'fire'; Ellipse $g 3 5.8 1 1.2 'core' }
    pal=@{ fire=(Tone '7ADC30' 0.3 0.3); core='F0FFC0' } },
 @{ n='CurseBolt_Rift'; dir=$proj; w=9; h=11; outline='1E0838'; noRim=@('crack')
    draw={ param($g) Poly $g @(4.5,0.2,8.4,5.5,4.5,10.8,0.6,5.5) 'facetL'; Poly $g @(4.5,0.2,8.4,5.5,4.5,10.8) 'facetR'; Seg $g 3 3 5.8 6.4 0.6 'crack'; Seg $g 5.8 6.4 4 8.6 0.6 'crack' }
    pal=@{ facetL=(Tone 'A060F0' 0.3 0.25); facetR=(Tone '6A28B8' 0.25 0.3); crack='FFE8FF' } },
 @{ n='CurseBolt_Shard'; dir=$proj; w=4; h=7; outline='1E0838'; noRim=@('glint')
    draw={ param($g) Poly $g @(2,0.2,3.8,3.5,2,6.8,0.2,3.5) 'shard'; Px $g 1.4 2.6 'glint' }
    pal=@{ shard=(Tone '9050E0' 0.3 0.3); glint='F4E0FF' } },
 # THE SINGULARITY WELL (2026-12-05, D-051 step 5): what the Singularity Rifle's fifth shot opens --
 # a dark heart in a violet swirl, three arms curling into it. Tinted near-white by its own
 # GetAlpha; it spins by its rotation, and the four frames tighten the arms so it seems to draw in.
 @{ n='SingularityWell'; dir=(Join-Path $proj 'Ranger'); w=15; h=15; frames=4; outline='1A0A2E'; noRim=@('arm','glow')
    draw={ param($g,$s,$f) $t=@(0,0.35,0.7,0.35)[$f]
      Ellipse $g 7.5 7.5 7 7 'haze'
      for ($k=0;$k -lt 3;$k++) { for ($j=0;$j -lt 9;$j++) { $a=$k*2*[Math]::PI/3 + $j*0.32 + $t; $r=6.4-$j*0.55; Px $g (7.5+$r*[Math]::Cos($a)) (7.5+$r*[Math]::Sin($a)) 'arm' } }
      Ellipse $g 7.5 7.5 2.4 2.4 'heart'; Ellipse $g 7.5 7.5 1.2 1.2 'glow' }
    pal=@{ haze=(Tone 'B8A0E8' 0.25 0.3); arm='F0E8FF'; heart=(Tone '2A1A48' 0.2 0.2); glow='E0D0FF' } },
 # THE ECHO (2026-12-06, D-052 step 1): an ascended summon's echo, and the Moon Lord's last burst
 # drawn bigger -- a spectral wisp, head UP, that leaps to another foe. Near-white: its own GetAlpha
 # tints it violet. The four frames sway and stretch its tail.
 @{ n='AscensionEcho'; dir=(Join-Path $proj 'Summoner'); w=7; h=11; frames=4; outline='3A2060'; noRim=@('glow','core')
    draw={ param($g,$s,$f) $sway=@(0,0.6,0,-0.6)[$f]; $len=@(10.6,9.8,10.4,9.4)[$f]
      Ellipse $g 3.5 3.4 3 3 'body'
      Poly $g @(0.8,4,6.2,4,(4.6+$sway*0.5),7.6,(3.5+$sway),$len,(2.4+$sway*0.5),7.6) 'body'
      Ellipse $g 3.5 3.4 1.8 1.8 'glow'
      Px $g 3.5 3 'core'; Px $g (3.5+$sway) 7.4 'glow' }
    pal=@{ body=(Tone 'D8C8F0' 0.25 0.3); glow='F4ECFF'; core='FFFFFF' } },
 @{ n='CurseBolt_Collapse'; dir=$proj; w=11; h=11; outline='14062A'; noRim=@('core','ring2')
    draw={ param($g) Ellipse $g 5.5 5.5 5.2 5.2 'ring1'; Ellipse $g 5.5 5.5 4.1 4.1 ''; Ellipse $g 5.5 5.5 3.1 3.1 'ring2'; Ellipse $g 5.5 5.5 2.1 2.1 ''; Ellipse $g 5.5 5.5 1.2 1.2 'core' }
    pal=@{ ring1=(Tone '7A48D0' 0.25 0.3); ring2=(Tone 'B088FF' 0.2 0.25); core='FFFFFF' } },
 @{ n='CurseBolt_Necro'; dir=$proj; w=8; h=12; outline='0A2414'; noRim=@('eye')
    draw={ param($g) Ellipse $g 4 3.6 3.2 3 'skull'; Box $g 2.6 5.6 5.4 6.8 'skull'; Px $g 2.8 3.4 'eye'; Px $g 5.2 3.4 'eye'; Poly $g @(1.6,7,6.4,7,5,11.6,4,9.6,3,11.6) 'wisp' }
    pal=@{ skull=(Tone 'C8E8C8' 0.2 0.25); eye='40FF90'; wisp=(Tone '2A8A50' 0.3 0.3) } },
 @{ n='CurseBolt_Wraith'; dir=$proj; w=10; h=9; outline='0A2A18'; noRim=@('eye')
    draw={ param($g) Ellipse $g 6.4 4.2 3.2 3 'skull'; Box $g 5 6 7.8 7.2 'skull'; Px $g 5.4 4 'eye'; Px $g 7.6 4 'eye'; Poly $g @(4,2.6,4,6.6,0.2,5.4,1.6,4.4,0.2,3.2) 'wisp' }
    pal=@{ skull=(Tone 'D8FFE0' 0.2 0.25); eye='20C060'; wisp=(Tone '5ADC8A' 0.3 0.3) } },
 @{ n='CurseBolt_Sentence'; dir=$proj; w=7; h=13; outline='2A0404'; noRim=@('edge')
    draw={ param($g) Poly $g @(3.5,0.2,6,3,5.4,9.4,1.6,9.4,1,3) 'blade'; Box $g 0.4 9.4 6.6 10.4 'guard'; Seg $g 3.5 10.6 3.5 12.8 1.2 'grip'; Seg $g 3.5 1.2 3.5 8.6 0.6 'edge' }
    pal=@{ blade=(Tone 'C02828' 0.3 0.3); guard='3A0A0A'; grip='5A1A1A'; edge='FFB0A0' } }
)

# ---------------- every elemental staff's own missile (2026-10-01) ----------------
# Sixteen staves fired ElementalArsenalBolt's one round dot, tinted four ways (owner: "las armas
# hazlas unicas tambien para cada elemento"). ElementalArsenalBolt.PreDraw picks a look by the
# bolt's signature (ElementalSignature), in full colour: darts point UP and turn with the flight
# (the ember, the firebird, the crystals, the air blade, the rock spear, the icicle, the
# Apprentice's bolts, the comets); the spark, the magma, the storm, the whirlwind, the boulder,
# the Sage's orbs and the Heart's seeds spin; the glyphs and the cinder stand upright.
$sprites += @(
 @{ n='ElementalArsenalBolt_Ember'; dir=$proj; w=7; h=11; outline='5A1A08'; noRim=@('hot','core')
    draw={ param($g) Ellipse $g 3.5 3.8 3 3 'flame'; Poly $g @(0.8,4.6,6.2,4.6,4.8,8.4,3.5,10.8,2.2,8.4) 'flame'; Ellipse $g 3.5 4 1.6 1.7 'hot'; Px $g 3 3.2 'core' }
    pal=@{ flame=(Tone 'E8641E' 0.3 0.3); hot='FFC040'; core='FFF6D0' } },
 @{ n='ElementalArsenalBolt_Spark'; dir=$proj; w=9; h=9; outline='6A3A08'; noRim=@('spark2','core')
    draw={ param($g) StarN $g 4.5 4.5 4.5 1.9 4 0 'spark'; StarN $g 4.5 4.5 3.2 1.4 4 ([Math]::PI/4) 'spark'; Ellipse $g 4.5 4.5 1.9 1.9 'spark2'; Px $g 4 4 'core' }
    pal=@{ spark=(Tone 'F8B030' 0.3 0.3); spark2='FFE090'; core='FFFFFF' } },
 @{ n='ElementalArsenalBolt_Magma'; dir=$proj; w=11; h=11; outline='1A0806'; noRim=@('glow','hot')
    draw={ param($g) Ellipse $g 5.5 5.5 5 4.7 'crust'; Seg $g 2.4 4 5.2 5.6 0.9 'glow'; Seg $g 5.2 5.6 8.2 3.6 0.9 'glow'; Seg $g 5.2 5.6 6 8.8 0.9 'glow'; Seg $g 3 7.6 4.4 9 0.8 'glow'; Ellipse $g 5.5 5.5 1.3 1.3 'hot'; Px $g 3 2 'glow' }
    pal=@{ crust=(Tone '4A2420' 0.25 0.3); glow='FF7A28'; hot='FFD060' } },
 @{ n='ElementalArsenalBolt_Phoenix'; dir=$proj; w=13; h=13; outline='5A1408'; noRim=@('head','eye')
    draw={ param($g)
      Poly $g @(4.6,8,8.4,8,10,12.8,6.5,10.4,3,12.8) 'tail'
      Poly $g @(5.6,4.6,0.3,2.6,1,6,2.4,8.2,5.4,8.4) 'wing'; Poly $g @(7.4,4.6,12.7,2.6,12,6,10.6,8.2,7.6,8.4) 'wing'
      Poly $g @(6.5,1.6,8.2,5,7.6,9,5.4,9,4.8,5) 'body'
      Ellipse $g 6.5 2.6 1.7 1.7 'head'; Px $g 6.5 2.2 'eye' }
    pal=@{ tail=(Tone 'D84418' 0.3 0.3); wing=(Tone 'F0A030' 0.3 0.3); body=(Tone 'F06A20' 0.3 0.3); head='FFE070'; eye='FFFFFF' } },
 @{ n='ElementalArsenalBolt_Boreal'; dir=$proj; w=7; h=13; outline='1E3A6A'; noRim=@('shine')
    draw={ param($g) Poly $g @(3.5,0.3,6.4,3.4,6.4,9.4,3.5,12.7,0.6,9.4,0.6,3.4) 'ice'; Poly $g @(3.5,0.3,6.4,3.4,3.5,5) 'ice2'; Seg $g 2 4 2 9 0.8 'shine' }
    pal=@{ ice=(Tone '78C0F0' 0.3 0.3); ice2=(Tone 'C0E8FF' 0.2 0.25); shine='FFFFFF' } },
 @{ n='ElementalArsenalBolt_Glacier'; dir=$proj; w=11; h=17; outline='163060'; noRim=@('shine')
    draw={ param($g)
      Poly $g @(5.5,0.3,9.8,4.6,9.8,12,5.5,16.6,1.2,12,1.2,4.6) 'ice'
      Poly $g @(1.2,4.6,5.5,6.4,5.5,16.6,1.2,12) 'ice3'
      Poly $g @(5.5,0.3,9.8,4.6,5.5,6.4) 'ice2'
      Poly $g @(1.2,8,0,9.6,0.4,12,1.4,11) 'ice2'
      Seg $g 7.4 6.4 7.4 12.4 0.9 'shine' }
    pal=@{ ice=(Tone '6AB0EC' 0.3 0.3); ice2=(Tone 'C8ECFF' 0.2 0.25); ice3=(Tone '4A90D8' 0.3 0.3); shine='FFFFFF' } },
 @{ n='ElementalArsenalBolt_Gale'; dir=$proj; w=13; h=9; outline='2A6A48'; noRim=@('pale')
    draw={ param($g) Ellipse $g 6.5 6.6 6.3 6 'air'; Ellipse $g 6.5 9 5 4.6 ''; Px $g 4 1.6 'pale'; Px $g 6.5 1 'pale'; Px $g 9 1.6 'pale' }
    pal=@{ air=(Tone 'A8F0C8' 0.2 0.3); pale='F0FFF8' } },
 @{ n='ElementalArsenalBolt_Storm'; dir=$proj; w=11; h=11; outline='1A1E2E'; noRim=@('bolt')
    draw={ param($g)
      Ellipse $g 5.5 5.5 5.1 5.1 'cloud'; Ellipse $g 4.6 4.4 2.6 2.4 'cloud2'; Ellipse $g 7 6.8 2.2 2 'cloud2'
      Seg $g 3.6 2.6 6 5.2 0.9 'bolt'; Seg $g 6 5.2 4.6 6 0.9 'bolt'; Seg $g 4.6 6 7.4 8.6 0.9 'bolt'; Px $g 1.6 7.6 'bolt'; Px $g 9 2.4 'bolt' }
    pal=@{ cloud=(Tone '5A6480' 0.3 0.3); cloud2=(Tone '8A94B0' 0.25 0.3); bolt='FFF4A0' } },
 @{ n='ElementalArsenalBolt_Squall'; dir=$proj; w=13; h=13; outline='245A40'; noRim=@('pale')
    draw={ param($g)
      foreach ($pass in @(@{k='wind';t=2.4}, @{k='pale';t=1.0})) {
        for ($arm=0;$arm -lt 3;$arm++) {
          for ($i=0;$i -lt 7;$i++) {
            $a0 = $arm*2*[Math]::PI/3 + $i*0.32; $r0 = 1.2 + $i*0.72
            $a1 = $a0 + 0.32; $r1 = $r0 + 0.72
            Seg $g (6.5+$r0*[Math]::Cos($a0)) (6.5+$r0*[Math]::Sin($a0)) (6.5+$r1*[Math]::Cos($a1)) (6.5+$r1*[Math]::Sin($a1)) $pass.t $pass.k
          }
        }
      }
      Ellipse $g 6.5 6.5 1.4 1.4 'pale' }
    pal=@{ wind=(Tone 'A0E8C4' 0.25 0.3); pale='F0FFF8' } },
 @{ n='ElementalArsenalBolt_Boulder'; dir=$proj; w=13; h=13; outline='1A1E28'; noRim=@('fleck','crack')
    draw={ param($g)
      Poly $g @(4,0.6,9,0.4,12.4,4,12.6,9,9.4,12.4,4.2,12.6,0.6,9.2,0.4,4.2) 'granite'
      foreach ($p in @(@(3,4),@(6,3),@(9,5),@(4,8),@(8,9),@(10,7))) { Px $g $p[0] $p[1] 'fleck' }
      Seg $g 5 5 7.6 7.4 0.8 'crack' }
    pal=@{ granite=(Tone '5C6678' 0.3 0.35); fleck='C8D4E8'; crack='323848' } },
 @{ n='ElementalArsenalBolt_Seismic'; dir=$proj; w=11; h=15; outline='2E1C0C'; noRim=@('crack','glint')
    draw={ param($g)
      Poly $g @(5.5,0.3,9.4,5,10.6,10.4,7.6,14.6,3.4,14.6,0.4,10.4,1.6,5) 'rock'
      Poly $g @(5.5,0.3,9.4,5,6,7.2) 'rock2'
      Seg $g 4 7 6.4 10 0.8 'crack'; Seg $g 6.4 10 5.4 13 0.8 'crack'; Px $g 7 9 'glint' }
    pal=@{ rock=(Tone 'A07444' 0.3 0.35); rock2=(Tone 'C89A64' 0.25 0.3); crack='5A3A1E'; glint='F0C070' } },
 @{ n='ElementalArsenalBolt_Cinder'; dir=$proj; w=5; h=5; outline='4A1406'; noRim=@('hot')
    draw={ param($g) Ellipse $g 2.5 2.6 2.2 2.2 'cinder'; Px $g 2 2 'hot' }
    pal=@{ cinder=(Tone 'E86020' 0.3 0.3); hot='FFE070' } },
 @{ n='ElementalArsenalBolt_Icicle'; dir=$proj; w=5; h=9; outline='1E3A6A'; noRim=@('shine')
    draw={ param($g) Poly $g @(2.5,0.2,4.6,3,3.6,8.8,1.4,8.8,0.4,3) 'ice'; Seg $g 1.8 2.4 1.8 6.6 0.7 'shine' }
    pal=@{ ice=(Tone '90D0F8' 0.25 0.3); shine='FFFFFF' } }
)

# The staves of many elements: each draws its motif in the four elements' colours, with a touch of
# each element (a flame lick, a droplet, a wisp, a crack). Fire, Water, Wind, Earth -- the order
# of ElementalAttunement.Names, which names the files.
$elementNames = @('Fire','Water','Wind','Earth')
$elementOutlines = @('5A1A08','142E5A','1E4A34','3A2412')
$elementPals = @(
  @{ main=(Tone 'F06A24' 0.3 0.3); dark=(Tone 'B03A14' 0.25 0.3); light='FFC860'; core='FFF6D0'; glow='FF9A40'; leaf='6AC860' },
  @{ main=(Tone '3E88E0' 0.3 0.3); dark=(Tone '2458A8' 0.25 0.3); light='A8DCFF'; core='FFFFFF'; glow='78C0FF'; leaf='6AC860' },
  @{ main=(Tone '62D49A' 0.3 0.3); dark=(Tone '3A9A6A' 0.25 0.3); light='D0FFE4'; core='FFFFFF'; glow='A0F4C8'; leaf='6AC860' },
  @{ main=(Tone 'A87444' 0.3 0.3); dark=(Tone '6E4A2A' 0.25 0.3); light='E0BE88'; core='FFF0D0'; glow='E8B870'; leaf='6AC860' }
)
$motifs = @(
 # The Elemental Apprentice Staff: a dart of your element.
 @{ n='Apprentice'; w=7; h=12
    draw={ param($g,$s) $e=$s.el
      Dart $g 3.5 0.4 11.2 5.6 'main' 'light'
      switch ($e) {
        0 { Poly $g @(1.4,8.4,2.8,7.4,2.4,11.6) 'dark'; Poly $g @(5.6,8.4,4.2,7.4,4.6,11.6) 'dark' }
        1 { Ellipse $g 3.5 3.4 2.7 2.9 'main'; Px $g 2.4 2.4 'core' }
        2 { Seg $g 0.6 5.6 1.8 9.6 0.8 'light'; Seg $g 6.4 5.6 5.2 9.6 0.8 'light' }
        3 { Box $g 1.8 3.4 5.2 7.6 'main'; Px $g 2.6 4.4 'dark'; Px $g 4.4 6.4 'dark' }
      }
      Px $g 3.5 1.6 'core' } },
 # The Elemental Sage Scepter: an orb of your element, motes about it.
 @{ n='Sage'; w=11; h=11
    draw={ param($g,$s) $e=$s.el
      Ellipse $g 5.5 5.5 4.6 4.6 'main'; Ellipse $g 5.5 5.5 2.7 2.7 'light'; Ellipse $g 5.5 5.5 1.2 1.2 'core'
      Px $g 5 0 'glow'; Px $g 10 5 'glow'; Px $g 5 10 'glow'; Px $g 0 5 'glow'
      switch ($e) {
        0 { Seg $g 3.6 2.2 3 0.6 0.9 'main'; Seg $g 7.4 2.2 8 0.6 0.9 'main' }
        1 { Seg $g 2.8 4 4 2.6 0.8 'core' }
        2 { Seg $g 2.6 7.4 5.5 5.5 0.8 'dark'; Seg $g 5.5 5.5 8.4 3.6 0.8 'dark' }
        3 { Seg $g 3 4 5.4 6 0.8 'dark'; Seg $g 5.4 6 7.8 5 0.8 'dark' }
      } } },
 # The Grimoire of the Four Elements: the element's alchemical sign -- fire and air point up,
 # water and earth down, air and earth crossed by a bar.
 @{ n='Glyph'; w=11; h=11
    draw={ param($g,$s) $e=$s.el
      $up = ($e -eq 0 -or $e -eq 2)
      $p = if ($up) { @(5.5,1,10,9.6,1,9.6) } else { @(1,1.4,10,1.4,5.5,10) }
      foreach ($pass in @(@{k='main';t=2.4}, @{k='glow';t=0.9})) {
        Seg $g $p[0] $p[1] $p[2] $p[3] $pass.t $pass.k; Seg $g $p[2] $p[3] $p[4] $p[5] $pass.t $pass.k; Seg $g $p[4] $p[5] $p[0] $p[1] $pass.t $pass.k
        if ($e -eq 2) { Seg $g 1.8 6.4 9.2 6.4 ($pass.t * 0.9) $pass.k }
        if ($e -eq 3) { Seg $g 1.8 5 9.2 5 ($pass.t * 0.9) $pass.k }
      }
      if ($up) { Ellipse $g 5.5 6.6 1 1 'core' } else { Ellipse $g 5.5 4 1 1 'core' } } },
 # The Cataclysm Staff: a comet of the element (Earth's head is a rock).
 @{ n='Comet'; w=9; h=17
    draw={ param($g,$s) $e=$s.el
      Poly $g @(1.4,5.6,7.6,5.6,6.2,11.4,4.5,16.6,2.8,11.4) 'dark'
      Poly $g @(3,6,6,6,4.5,13.4) 'light'
      if ($e -eq 3) { Poly $g @(1,3.2,2.8,0.6,6.4,0.6,8.2,3.4,7.4,7,4.4,8,1.6,6.8) 'main'; Seg $g 3 2.6 5 4.6 0.7 'dark'; Px $g 6 5.4 'dark' }
      else { Ellipse $g 4.5 4.2 3.9 3.9 'main' }
      Ellipse $g 4.5 3.8 1.7 1.7 'core'
      switch ($e) {
        0 { Px $g 1 9 'main'; Px $g 7.8 9.6 'main'; Px $g 2.4 13.4 'glow' }
        1 { Px $g 2 14.4 'light'; Px $g 7 12.6 'light'; Px $g 5.6 15.6 'light' }
        2 { Seg $g 2.4 5.8 6 2.4 0.7 'light' }
      } } },
 # The Heart of Gaia: a heart of the world in the element's colours, a sprout at its notch.
 @{ n='Gaia'; w=11; h=11
    draw={ param($g,$s) $e=$s.el
      Ellipse $g 3.7 4.4 2.9 2.9 'main'; Ellipse $g 7.3 4.4 2.9 2.9 'main'; Poly $g @(0.9,5.2,10.1,5.2,5.5,10.6) 'main'
      Ellipse $g 3.4 3.8 1.1 1.1 'light'; Px $g 6.8 6 'core'
      Seg $g 5.5 2.6 6.6 0.6 0.9 'leaf'; Px $g 7.2 0.4 'leaf'
      switch ($e) {
        0 { Px $g 0.4 2.6 'glow'; Px $g 10.4 2.6 'glow' }
        1 { Px $g 5.5 7.8 'glow' }
        2 { Px $g 0.2 6.2 'glow'; Px $g 10.6 6.2 'glow' }
        3 { Seg $g 6.6 3.6 8.2 5.2 0.7 'dark' }
      } } }
)
foreach ($m in $motifs) {
  for ($e=0;$e -lt 4;$e++) {
    $sprites += @{ n=('ElementalArsenalBolt_' + $m.n + $elementNames[$e]); el=$e; dir=$proj; w=$m.w; h=$m.h; outline=$elementOutlines[$e]; noRim=@('light','core','glow','leaf'); draw=$m.draw; pal=$elementPals[$e] }
  }
}

$made=@()
foreach ($s in $sprites) {
  # frames=N: the draw block runs once per frame (its third argument), stacked top to bottom
  $count = if ($s.frames) { $s.frames } else { 1 }
  $frames = @()
  for ($f=0;$f -lt $count;$f++) {
    $g = NewGrid $s.w $s.h
    & $s.draw $g $s $f
    $frames += ,(Finish $g $s.pal $s.outline $s.noRim)
  }
  $bmp = if ($count -gt 1) { Stack $frames } else { $frames[0] }
  SavePng $bmp (Join-Path $s.dir ($s.n + ".png"))
  $made += @{N=$s.n;B=$bmp;F=1}
  Write-Host ("  {0,-24} {1}x{2}" -f $s.n,$bmp.Width,$bmp.Height)
}
Montage $made (Join-Path $env:TEMP "eternia_bolts_preview.png") 4 6
Write-Host ("{0} projectile sprites (preview: {1}\eternia_bolts_preview.png)" -f $made.Count,$env:TEMP)

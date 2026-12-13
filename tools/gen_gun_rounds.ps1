$ErrorActionPreference="Stop"
. (Join-Path $PSScriptRoot "sprite-kit.ps1")

# tools/gen_gun_rounds.ps1 -- THE GUNS' OWN ROUNDS (D-065, 2026-12-13; the owner: "quiero q cada
# proyectil se sienta unico como en calamity", and for the ammo: "deja algunas q se conviertan y otras
# q conserven su efecto"). The 15 Gunslinger guns, the 9 tech prototypes and the Training Pistol fired
# vanilla's bullets. Now each fires a round of its own, drawn here: its own shape and colour, four
# frames of its own motion. The classes are in Content/Projectiles/Ranger/Guns (one per round, its
# .png beside it); the trail, the halo and the burst are drawn in the game (ShotFx), not on the sheet.
# A gun that keeps its ammo's effect dresses the ammo's bullet in its round (GunRoundLook).
#
# Conventions (as tools/gen_energy_shots.ps1): a round points UP, its head at the top (the game
# turns it along its flight, pinned 2 art pixels below the top); orbs are symmetric. Rounds are
# small, as a bullet is: 3 to 10 art pixels a side. Glowing things are in noRim (flat, no outline);
# only metal -- slugs, balls, bolts -- gets an outline and the kit's light. Frames keep the same
# size and stack top to bottom. All 2x2.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_gun_rounds.ps1
#   $env:ETERNIA_ONLY = 'ScrapShot,StormRound'   # only these (the rest stay as they are)

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)
$dir = Join-Path $repoRoot "Content\Projectiles\Ranger\Guns"
if (-not (Test-Path $dir)) { New-Item -ItemType Directory -Path $dir | Out-Null }

# An n-pointed star, turned by $rot radians (0 = a point straight up).
function StarN($g,$cx,$cy,$outer,$inner,$points,$rot,$k){
  $pts=@(); for ($i=0;$i -lt 2*$points;$i++){ $a=-[Math]::PI/2+$rot+$i*[Math]::PI/$points; $rr = if ($i % 2 -eq 0) { $outer } else { $inner }; $pts += ($cx+$rr*[Math]::Cos($a)); $pts += ($cy+$rr*[Math]::Sin($a)) }
  Poly $g $pts $k
}
# A pixel on a circle around a centre, at an angle (0 = right, clockwise on screen).
function OnRing($g,$cx,$cy,$rx,$ry,$a,$k){ Px $g ($cx+$rx*[Math]::Cos($a)) ($cy+$ry*[Math]::Sin($a)) $k }

$P = [Math]::PI
$sprites = @(
 # ---- The guns that KEEP the ammo's effect: their look, worn by the ammo's bullet ---------------

 # Scrap Pistol -- a bent rusty bolt, tumbling: its dent and its glint wander.
 @{ n='ScrapShot'; w=4; h=7; outline='3A2010'; noRim=@('hi')
    draw={ param($g,$s,$f)
      Box $g 0 0 3 1 'iron'; Box $g 1 2 2 6 'rust'
      Px $g @(1,2,2,1)[$f] @(3,4,5,4)[$f] 'drust'; Px $g @(0,1,2,3)[$f] 0 'hi' }
    pal=@{ iron=(Tone '8A8078'); rust=(Tone 'C8743C'); drust='7A3A18'; hi='F0D0B0' } },

 # Twin Derringer -- a little brass ball, a glint going round it.
 @{ n='DerringerBall'; w=5; h=5; outline='5A3E10'; noRim=@('hi')
    draw={ param($g,$s,$f)
      Ellipse $g 2.5 2.5 2.5 2.5 'brass'
      OnRing $g 2.5 2.5 1.4 1.4 ($f*$P/2 - 3*$P/4) 'hi' }
    pal=@{ brass=(Tone 'ECC45A'); hi='FFFBE0' } },

 # Chatterbox -- a white-hot pellet that rattles side to side.
 @{ n='ChatterPellet'; w=4; h=5; outline='603010'; noRim=@('hot','core')
    draw={ param($g,$s,$f) $x = @(1,0,1,2)[$f]
      Box $g $x 1 ($x+1) 4 'hot'; Box $g $x 0 ($x+1) 0 'core'; Px $g $x 1 'core' }
    pal=@{ hot='FFBA6E'; core='FFFAE6' } },

 # Autoloader -- a buckshot slug in a brass band; a dark stripe runs round the band (it spins).
 @{ n='AutoloaderSlug'; w=6; h=7; outline='302820'; noRim=@('stripe')
    draw={ param($g,$s,$f)
      Ellipse $g 3 2 2.6 2.2 'lead'; Box $g 0 2 5 6 'lead'; Box $g 0 4 5 5 'brass'
      $x = @(1,2,3,4)[$f]; Px $g $x 4 'stripe'; Px $g $x 5 'stripe' }
    pal=@{ lead=(Tone '8C96A0'); brass=(Tone 'FFB046'); stripe='8A5A18' } },

 # Mythril Ripper -- a thin needle of mythril; a glint runs down it.
 @{ n='MythrilNeedle'; w=3; h=12; outline='0A4A3A'; noRim=@('myth','tip','glint')
    draw={ param($g,$s,$f)
      Box $g 1 0 1 11 'myth'; Box $g 0 3 2 9 'myth'; Box $g 0 3 0 9 'dmyth'; Px $g 1 0 'tip'
      Px $g @(0,1,2,1)[$f] (3 + $f*2) 'glint' }
    pal=@{ myth='50E6BE'; dmyth='209A80'; tip='FFFFFF'; glint='E0FFF8' } },

 # Suppressor -- a matte black round; only a dull steel line catches the light.
 @{ n='SuppressorRound'; w=4; h=7; outline='101014'; noRim=@('steel')
    draw={ param($g,$s,$f)
      Box $g 1 0 2 1 'black'; Box $g 0 2 3 6 'black'
      Px $g 1 (2 + $f) 'steel' }
    pal=@{ black=(Tone '2E3138' 0.25 0.3); steel='7888A0' } },

 # Chlorophyte Autogun -- a green seed-pod; spores cling to it and drift round it.
 @{ n='SporeRound'; w=6; h=8; outline='1E4A10'; noRim=@('spore')
    draw={ param($g,$s,$f)
      Ellipse $g 3 4 2.6 3.8 'leaf'; Box $g 3 1 3 7 'dleaf'
      $a = $f*$P/2; OnRing $g 3 4 2.6 3.6 $a 'spore'; OnRing $g 3 4 2.6 3.6 ($a+$P) 'spore' }
    pal=@{ leaf=(Tone '78DC50'); dleaf='3C8A28'; spore='DCFF9C' } },

 # Training Pistol -- a bright practice round; a glint runs down it.
 @{ n='TrainingRound'; w=4; h=7; outline='604010'; noRim=@('hi')
    draw={ param($g,$s,$f)
      Box $g 1 0 2 1 'tip'; Box $g 0 2 3 6 'gold'
      Px $g @(1,2,1,2)[$f] (2 + $f) 'hi' }
    pal=@{ gold=(Tone 'FFE278'); tip=(Tone 'FFF4C0'); hi='FFFFFF' } },

 # ---- The guns that CONVERT the ammo: their round is the bullet ------------------------------------

 # Hellfire Repeater -- a slug wrapped in flame; the flame licks longer and shorter.
 @{ n='HellfireRound'; w=6; h=10; outline='501000'; noRim=@('fire','fire2','core')
    draw={ param($g,$s,$f) $tl=@(9.8,8.6,9.4,8.2)[$f]; $sw=@(0,0.7,0,-0.7)[$f]
      Poly $g @(3,0, 5.8,4, (4.6+$sw),$tl, (3+$sw),($tl-1.5), (1.4+$sw),$tl, 0.2,4) 'fire'
      Poly $g @(3,1.2, 4.6,4.2, (3+$sw),($tl-2.4), 1.4,4.2) 'fire2'
      Box $g 2 2 3 4 'core' }
    pal=@{ fire='FF7E1E'; fire2='FFC85A'; core='FFF6D8' } },

 # Frost Sweeper -- a sliver of ice; a glint climbs its facet.
 @{ n='FrostShard'; w=5; h=10; outline='1A3A6A'; noRim=@('ice','ice2','glint')
    draw={ param($g,$s,$f)
      Poly $g @(2.5,0, 4.9,4, 2.5,9.9, 0.1,4) 'ice'; Poly $g @(2.5,0, 2.5,9.9, 0.1,4) 'ice2'
      Px $g @(2,1,2,3)[$f] (1 + $f*2) 'glint' }
    pal=@{ ice='96DCFF'; ice2='C8F0FF'; glint='FFFFFF' } },

 # Rattler SMG -- a snake's fang, venom running down its groove.
 @{ n='RattlerFang'; w=4; h=9; outline='303010'; noRim=@('venom')
    draw={ param($g,$s,$f)
      Poly $g @(1.4,0, 3.8,2, 3.4,8.9, 0.4,8.9, 0.6,2.4) 'bone'
      Px $g 2 (1 + $f*2) 'venom'; Px $g 2 (2 + $f*2) 'venom' }
    pal=@{ bone=(Tone 'F0EAD2'); venom='96E63C' } },

 # Storm Minigun -- a yellow lightning bolt; it flips its zigzag.
 @{ n='StormRound'; w=6; h=8; outline='604000'; noRim=@('bolt','core')
    draw={ param($g,$s,$f) $m = if ($f % 2 -eq 0) { 1 } else { -1 }; $c = 3
      Seg $g $c 0 ($c+1.6*$m) 3 1.4 'bolt'; Seg $g ($c+1.6*$m) 3 ($c-1.6*$m) 4.4 1.4 'bolt'; Seg $g ($c-1.6*$m) 4.4 $c 7.9 1.4 'bolt'
      Seg $g $c 0.5 ($c+1.2*$m) 3 0.6 'core'; Seg $g ($c-1.2*$m) 4.4 $c 7 0.6 'core' }
    pal=@{ bolt='FFF078'; core='FFFFFF' } },

 # Singularity Barrage -- a violet bead with a dark heart; a glint goes round its rim.
 @{ n='CollapseRound'; w=6; h=6; outline='200840'; noRim=@('violet','dark','hi')
    draw={ param($g,$s,$f)
      Ellipse $g 3 3 3 3 'violet'; Ellipse $g 3 3 1.5 1.5 'dark'
      OnRing $g 3 3 2.3 2.3 ($f*$P/2 - $P/2) 'hi' }
    pal=@{ violet='AA5AFF'; dark='1C0A30'; hi='F0E0FF' } },

 # Spectral Shredder -- a pale wisp with two dark eyes; its tail sways.
 @{ n='PhantomRound'; w=6; h=10; outline='204050'; noRim=@('spirit','spirit2','eye')
    draw={ param($g,$s,$f) $sw=@(0,0.8,0,-0.8)[$f]
      Poly $g @(0.6,3, 5.4,3, (4.4+$sw),7, (3+$sw),9.9, (1.6+$sw),7) 'spirit2'
      Ellipse $g 3 3 2.8 2.8 'spirit'; Px $g 2 3 'eye'; Px $g 3 3 'eye' }
    pal=@{ spirit='C8F8FF'; spirit2='78D8F0'; eye='1A3848' } },

 # Twin Vortex SMG -- a teal dart, a white stripe spiralling round it.
 @{ n='VortexTwin'; w=5; h=9; outline='0A4038'; noRim=@('teal','stripe')
    draw={ param($g,$s,$f)
      Poly $g @(2.5,0, 4.9,4.6, 2.5,8.9, 0.1,4.6) 'teal'
      $y = 1 + $f*2; Px $g @(1,2,3,2)[$f] $y 'stripe'; Px $g @(2,3,2,1)[$f] ($y+1) 'stripe' }
    pal=@{ teal='3CE6BE'; stripe='FFFFFF' } },

 # Vortex Ripper -- a long lance of vortex light, spiral stripes running down it.
 @{ n='VortexLance'; w=4; h=16; outline='0A4038'; noRim=@('teal','core','stripe')
    draw={ param($g,$s,$f)
      Poly $g @(2,0, 3.9,3, 3.4,15.9, 0.6,15.9, 0.1,3) 'teal'; Box $g 1 1 2 12 'core'
      for ($y = $f; $y -lt 16; $y += 4) { Px $g @(0,3)[[int][Math]::Floor($y/4) % 2] $y 'stripe' } }
    pal=@{ teal='50FFC8'; core='E8FFF8'; stripe='FFFFFF' } },

 # Coil Pistol -- a copper slug; the magnet's blue rings ride down it.
 @{ n='CoilSlug'; w=5; h=8; outline='402010'; noRim=@('field')
    draw={ param($g,$s,$f)
      Box $g 2 0 2 0 'copper'; Box $g 1 1 3 7 'copper'
      foreach ($y in @(((1 + $f*2) % 8), ((5 + $f*2) % 8))) { Px $g 0 $y 'field'; Px $g 4 $y 'field' } }
    pal=@{ copper=(Tone 'D2823C'); field='5AAAFF' } },

 # Electromagnetic Rifle -- a long white dart; its field flickers side to side.
 @{ n='FieldDart'; w=3; h=14; outline='1A3A6A'; noRim=@('white','field')
    draw={ param($g,$s,$f)
      Box $g 1 0 1 13 'white'
      for ($y = 2 + $f % 2; $y -lt 13; $y += 2) { Px $g @(0,2)[[int][Math]::Floor(($y + $f) / 2) % 2] $y 'field' } }
    pal=@{ white='F0F8FF'; field='78BEFF' } },

 # Experimental Photon Rifle -- a bead of yellow light, pulsing.
 @{ n='PhotonBead'; w=5; h=5; outline='604000'; noRim=@('gold','core')
    draw={ param($g,$s,$f) $r = @(2.5,2.2,2.5,2.0)[$f]
      Ellipse $g 2.5 2.5 $r $r 'gold'; Box $g 2 2 2 2 'core'; if ($f % 2 -eq 0) { Box $g 1 2 3 2 'core'; Box $g 2 1 2 3 'core' } }
    pal=@{ gold='FFEC82'; core='FFFFFF' } },

 # Experimental Plasma Shotgun -- a wobbling pink blob with a drip behind.
 @{ n='PlasmaSpatter'; w=6; h=7; outline='501038'; noRim=@('plasma','core')
    draw={ param($g,$s,$f) $rx=@(2.6,3,2.4,2.8)[$f]; $ry=@(2.8,2.4,3,2.6)[$f]
      Ellipse $g 3 3 $rx $ry 'plasma'; Poly $g @(2,4.5, 4,4.5, (3+@(0,0.6,0,-0.6)[$f]),6.9) 'plasma'; Box $g 2 2 3 3 'core' }
    pal=@{ plasma='FF5AC8'; core='FFE0F4' } },

 # Pulse Launcher -- a green charge that beats: its hollow swells and shrinks.
 @{ n='PulseCharge'; w=6; h=6; outline='0A4020'; noRim=@('green','core')
    draw={ param($g,$s,$f) $r = @(1.0,1.6,2.0,1.6)[$f]
      Ellipse $g 3 3 3 3 'green'; Ellipse $g 3 3 $r $r ''; Box $g 2 2 3 3 'core' }
    pal=@{ green='64FFAA'; core='E8FFF0' } },

 # Railgun Prototype -- a crude slug glowing at the nose, between two rails; heat runs down them.
 @{ n='ProtoSlug'; w=5; h=10; outline='302018'; noRim=@('hot','heat')
    draw={ param($g,$s,$f)
      Box $g 1 0 3 9 'steel'; Box $g 1 0 3 1 'hot'; Box $g 0 3 0 9 'rail'; Box $g 4 3 4 9 'rail'
      Px $g 0 (3 + $f*2) 'heat'; Px $g 4 (3 + $f*2) 'heat' }
    pal=@{ steel=(Tone '969088'); rail=(Tone '5A5650'); hot='FF9A3C'; heat='FFC878' } },

 # Spark Carbine -- a little yellow spark, turning.
 @{ n='CarbineSpark'; w=6; h=6; outline='604000'; noRim=@('spark','core')
    draw={ param($g,$s,$f)
      StarN $g 3 3 3.1 1.2 4 ($f*$P/8) 'spark'; Box $g 2 2 3 3 'core' }
    pal=@{ spark='FFE65A'; core='FFFFFF' } },

 # Tesla Repeater -- a small ball of charge, arcs jumping round its edge.
 @{ n='TeslaBead'; w=6; h=6; outline='0A2850'; noRim=@('blue','core','arc')
    draw={ param($g,$s,$f)
      Ellipse $g 3 3 2.4 2.4 'blue'; Box $g 2 2 3 3 'core'
      $a = $f*$P/2 + 0.4; OnRing $g 3 3 2.9 2.9 $a 'arc'; OnRing $g 3 3 2.9 2.9 ($a+2.4) 'arc' }
    pal=@{ blue='8CC8FF'; core='FFFFFF'; arc='E0F4FF' } },

 # Unstable Plasma Cannon -- a big green orb with violet veins, swelling and shrinking.
 @{ n='UnstableOrb'; w=10; h=10; outline='103010'; noRim=@('plasma','vein','core')
    draw={ param($g,$s,$f) $r = @(4.6,5,4.4,4.8)[$f]
      Ellipse $g 5 5 $r $r 'plasma'
      $a = $f*$P/4; Seg $g (5+3*[Math]::Cos($a)) (5+3*[Math]::Sin($a)) 5 5 0.8 'vein'; Seg $g (5-3*[Math]::Cos($a+1)) (5-3*[Math]::Sin($a+1)) 5 5 0.8 'vein'
      Ellipse $g 5 5 1.6 1.6 'core' }
    pal=@{ plasma='78FF6E'; vein='BE6EFF'; core='F0FFE8' } }
)

$only = if ($env:ETERNIA_ONLY) { $env:ETERNIA_ONLY -split ',' | % { $_.Trim() } } else { $null }
$made=@()
foreach ($s in $sprites) {
  if ($only -and $only -notcontains $s.n) { continue }
  $frames = @()
  for ($f=0;$f -lt 4;$f++) {
    $g = NewGrid $s.w $s.h
    & $s.draw $g $s $f
    $frames += ,(Finish $g $s.pal $s.outline $s.noRim)
  }
  $bmp = Stack $frames
  SavePng $bmp (Join-Path $dir ($s.n + ".png"))
  $made += @{N=$s.n;B=$bmp;F=4}
  Write-Host ("  {0,-18} {1}x{2}" -f $s.n,$bmp.Width,$bmp.Height)
}
Montage $made (Join-Path $env:TEMP "eternia_gun_rounds_preview.png") 6 9
Write-Host ("{0} gun rounds (preview: {1}\eternia_gun_rounds_preview.png)" -f $made.Count,$env:TEMP)

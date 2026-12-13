$ErrorActionPreference="Stop"
. (Join-Path $PSScriptRoot "sprite-kit.ps1")

# tools/gen_energy_shots.ps1 -- THE ENERGY ARSENAL'S OWN SHOTS (D-065, 2026-12-13; the owner:
# "quiero q cada proyectil se sienta unico como en calamity, que se sienta fantaseoso y asi, y que
# las armas no ocupen el mismo proyectil que tengan diferentes animaciones"). The 21 energy weapons
# and the Energy Sidearm fired four pale bolts between them, told apart only by a tint. Now each
# fires a shot of its own, drawn here: its own shape and colour, four frames of its own motion.
# The classes are in Content/Projectiles/Ranger/Energy (one per shot, its .png beside it); the
# trail, the halo and the burst are drawn in the game (ShotFx), not on the sheet.
#
# Conventions (as tools/gen_bolts.ps1): a DART points UP and its class turns it along its flight;
# orbs are symmetric. Everything that glows is in noRim (flat, no outline); only solid things --
# the Railgun's steel slug, the Celestial star -- get an outline and the kit's light. Drawn in full
# colour, except the Plasma Carbine's glob: pale, so the game can paint it green, or orange for a
# hot round. Each frame keeps the same size; frames stack top to bottom. All 2x2.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_energy_shots.ps1
#   $env:ETERNIA_ONLY = 'LaserLance,PulseRing'   # only these (the rest stay as they are)

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)
$dir = Join-Path $repoRoot "Content\Projectiles\Ranger\Energy"
if (-not (Test-Path $dir)) { New-Item -ItemType Directory -Path $dir | Out-Null }

function Dart($g,$cx,$top,$len,$w,$body,$core){
  Poly $g @($cx,$top,($cx+$w/2),($top+$len*0.3),($cx+$w/2*0.8),($top+$len*0.8),$cx,($top+$len),($cx-$w/2*0.8),($top+$len*0.8),($cx-$w/2),($top+$len*0.3)) $body
  Seg $g $cx ($top+1.2) $cx ($top+$len*0.78) ([Math]::Max(0.8,$w*0.4)) $core
}
# An n-pointed star, turned by $rot radians (0 = a point straight up).
function StarN($g,$cx,$cy,$outer,$inner,$points,$rot,$k){
  $pts=@(); for ($i=0;$i -lt 2*$points;$i++){ $a=-[Math]::PI/2+$rot+$i*[Math]::PI/$points; $rr = if ($i % 2 -eq 0) { $outer } else { $inner }; $pts += ($cx+$rr*[Math]::Cos($a)); $pts += ($cy+$rr*[Math]::Sin($a)) }
  Poly $g $pts $k
}
# A pixel on a circle (or an ellipse) around a centre, at an angle (0 = right, clockwise on screen).
function OnRing($g,$cx,$cy,$rx,$ry,$a,$k){ Px $g ($cx+$rx*[Math]::Cos($a)) ($cy+$ry*[Math]::Sin($a)) $k }

$P = [Math]::PI
$sprites = @(
 # Laser Rifle -- a red lance, ruler-straight (its signature: the steady line); a glint runs down it.
 @{ n='LaserLance'; w=3; h=14; outline='600810'; noRim=@('red','dred','core','pink','glint')
    draw={ param($g,$s,$f)
      Box $g 0 2 2 10 'red'; Box $g 1 0 1 13 'red'
      Box $g 0 11 2 11 'dred'; Px $g 1 12 'dred'; Px $g 1 13 'dred'
      Box $g 1 1 1 10 'core'; Px $g 1 0 'pink'
      $gy = 2 + $f*2; Px $g 0 $gy 'glint'; Px $g 2 ($gy+1) 'glint' }
    pal=@{ red='FF3838'; dred='A01020'; core='FFFFFF'; pink='FFC0C0'; glint='FFD8D8' } },

 # Pulse SMG -- a ring of cold light, a pulse; it breathes thin and thick, a glint goes round it.
 @{ n='PulseRing'; w=8; h=8; outline='1A4A6A'; noRim=@('ring','hi','core','core2')
    draw={ param($g,$s,$f)
      Ellipse $g 4 4 3.9 3.9 'ring'; Ellipse $g 4 4 @(2.3,2.7,2.3,2.0)[$f] @(2.3,2.7,2.3,2.0)[$f] ''
      Box $g 3 3 4 4 $(if ($f % 2 -eq 0) { 'core' } else { 'core2' })
      $a = $f*$P/2 - $P/4; OnRing $g 4 4 3.3 3.3 $a 'hi'; OnRing $g 4 4 3.3 3.3 ($a+0.45) 'hi' }
    pal=@{ ring='8AD8FF'; hi='FFFFFF'; core='E8FBFF'; core2='B0E8FF' } },

 # Plasma Carbine -- a wobbling glob of plasma with a drip behind it. Drawn PALE: the game paints it
 # green, or orange for a hot round (fired at 40% heat and over).
 @{ n='PlasmaGlob'; w=8; h=10; outline='404040'; noRim=@('body','glow','core','shine')
    draw={ param($g,$s,$f)
      $rx=@(3.3,3.7,3.1,3.5)[$f]; $ry=@(3.9,3.4,4.1,3.6)[$f]; $sw=@(0,0.6,0,-0.6)[$f]; $tl=@(9.6,9.0,9.8,9.2)[$f]
      Ellipse $g 4 4.2 $rx $ry 'body'
      Poly $g @(2.4,6.2,5.6,6.2,(4+$sw),$tl) 'body'
      Ellipse $g 4 3.8 ($rx*0.58) ($ry*0.55) 'glow'
      Box $g 3 3 4 3 'core'; Px $g 2 2 'shine' }
    pal=@{ body='B8B8B8'; glow='E0E0E0'; core='FFFFFF'; shine='FFFFFF' } },

 # Beam Pistol -- a spearhead of cyan light (its signature: the spearhead, feeding on every foe it
 # pierces); a glint runs along its edge.
 @{ n='BeamSpearhead'; w=7; h=12; outline='0A5868'; noRim=@('pale','core','glint')
    draw={ param($g,$s,$f)
      Poly $g @(3.5,0,6.9,6.2,4.6,5.0,4.6,11.8,2.4,11.8,2.4,5.0,0.1,6.2) 'cyan'
      Poly $g @(3.5,1.6,5.2,5.0,3.5,4.2,1.8,5.0) 'pale'
      Seg $g 3.5 4.4 3.5 11 1 'core'
      $gp = @(@(3,1),@(2,3),@(1,5),@(3,8))[$f]; Px $g $gp[0] $gp[1] 'glint' }
    pal=@{ cyan=(Tone '38D8EC' 0.3 0.3); pale='B0F8FF'; core='FFFFFF'; glint='FFFFFF' } },

 # Railgun Mk II -- a steel slug between two rails of blue light; bright dashes race down the rails.
 @{ n='RailSlug'; w=7; h=13; outline='262C36'; noRim=@('rail','railhi','tip')
    draw={ param($g,$s,$f)
      for ($y=3;$y -le 11;$y++) { $k = if ((($y + $f) % 3) -eq 0) { 'railhi' } else { 'rail' }; Px $g 0 $y $k; Px $g 6 $y $k }
      Poly $g @(3.5,0.4,5.2,3,5.2,12.4,1.8,12.4,1.8,3) 'steel'
      Box $g 2 10 4 11 'band'; Px $g 3 1 'tip' }
    pal=@{ steel=(Tone '9AA4B4' 0.3 0.35); band=(Tone 'C87840' 0.3 0.3); tip='E0F4FF'; rail='4AA8FF'; railhi='E0F4FF' } },

 # Plasma Shotgun -- a fat pink pellet; a spark flickers round its edge.
 @{ n='PlasmaPellet'; w=6; h=6; outline='6A1050'; noRim=@('pink','pink2','core','spark')
    draw={ param($g,$s,$f)
      Ellipse $g 3 3 2.9 2.9 'pink'; Ellipse $g 3 3 1.9 1.9 'pink2'; Box $g 2 2 3 3 'core'
      $sp = @(@(0,0),@(5,0),@(5,5),@(0,5))[$f]; Px $g $sp[0] $sp[1] 'spark' }
    pal=@{ pink='FF50C8'; pink2='FF9AE0'; core='FFFFFF'; spark='FFD0F0' } },

 # Tesla Cannon -- a ball of lightning; three arcs leap off it, never twice the same.
 @{ n='TeslaOrb'; w=11; h=11; outline='1A3A6A'; noRim=@('ball','ball2','core','arc')
    draw={ param($g,$s,$f)
      Ellipse $g 5.5 5.5 3.3 3.3 'ball'; Ellipse $g 5.5 5.5 2.0 2.0 'ball2'; Ellipse $g 5.5 5.5 1.1 1.1 'core'
      foreach ($a in @(@(0.3,2.4,4.4),@(1.0,3.1,5.2),@(0.0,1.9,3.8),@(1.5,3.6,5.6))[$f]) {
        $x1=5.5+3.0*[Math]::Cos($a); $y1=5.5+3.0*[Math]::Sin($a)
        $xm=5.5+4.3*[Math]::Cos($a+0.4); $ym=5.5+4.3*[Math]::Sin($a+0.4)
        $x2=5.5+5.4*[Math]::Cos($a-0.1); $y2=5.5+5.4*[Math]::Sin($a-0.1)
        Seg $g $x1 $y1 $xm $ym 0.9 'arc'; Seg $g $xm $ym $x2 $y2 0.9 'arc' } }
    pal=@{ ball='5AA0F8'; ball2='A8D8FF'; core='FFFFFF'; arc='E8FAFF' } },

 # Arc Cannon -- a yellow spark with a zigzag tail, a bolt of lightning in small; it twists every frame.
 @{ n='ArcSpark'; w=7; h=13; outline='6A5008'; noRim=@('bolt','bulb','core')
    draw={ param($g,$s,$f)
      $pts = @(@(3.5,0.6,1.0,4.6,5.2,6.4,1.4,9.6,4.2,12.6),@(3.5,0.6,5.8,4.2,1.6,6.6,5.4,9.2,2.6,12.6),@(3.5,0.6,1.2,4.0,5.6,5.6,2.0,10.0,3.8,12.6),@(3.5,0.6,5.6,4.8,1.4,6.0,4.8,10.2,2.8,12.6))[$f]
      for ($i=0;$i -lt 8;$i+=2) { Seg $g $pts[$i] $pts[$i+1] $pts[$i+2] $pts[$i+3] 1.8 'bolt' }
      for ($i=0;$i -lt 8;$i+=2) { Seg $g $pts[$i] $pts[$i+1] $pts[$i+2] $pts[$i+3] 0.7 'core' }
      Ellipse $g 3.5 1.4 1.4 1.3 'bulb'; Px $g 3 1 'core' }
    pal=@{ bolt='FFD028'; bulb='FFF080'; core='FFFFFF' } },

 # Ion Rifle -- an ion with an electron orbit round it; two electrons go round.
 @{ n='IonSeeker'; w=11; h=11; outline='0A4A40'; noRim=@('orbit','ion','core','e')
    draw={ param($g,$s,$f)
      Ellipse $g 5.5 5.5 5.3 2.5 'orbit'; Ellipse $g 5.5 5.5 4.2 1.5 ''
      Ellipse $g 5.5 5.5 2.4 2.4 'ion'; Ellipse $g 5.5 5.5 1.2 1.2 'core'
      $a = $f*$P/2 + $P/6; OnRing $g 5.5 5.5 4.7 1.9 $a 'e'; OnRing $g 5.5 5.5 4.7 1.9 ($a+$P) 'e' }
    pal=@{ orbit='40E0C0'; ion='A8FFF0'; core='FFFFFF'; e='FFFFFF' } },

 # Photon Blaster -- a golden diamond with a lens flare that turns between + and x.
 @{ n='PhotonFlare'; w=11; h=11; outline='6A4A08'; noRim=@('ray','gold','gold2','core')
    draw={ param($g,$s,$f)
      $L = @(5.4,4.0,5.0,3.6)[$f]
      if ($f % 2 -eq 0) { Seg $g 5.5 (5.5-$L) 5.5 (5.5+$L) 1 'ray'; Seg $g (5.5-$L) 5.5 (5.5+$L) 5.5 1 'ray' }
      else { $d=$L*0.75; Seg $g (5.5-$d) (5.5-$d) (5.5+$d) (5.5+$d) 1 'ray'; Seg $g (5.5-$d) (5.5+$d) (5.5+$d) (5.5-$d) 1 'ray' }
      Poly $g @(5.5,2.6,8.4,5.5,5.5,8.4,2.6,5.5) 'gold'; Poly $g @(5.5,3.8,7.2,5.5,5.5,7.2,3.8,5.5) 'gold2'
      Ellipse $g 5.5 5.5 1 1 'core' }
    pal=@{ ray='FFF4C0'; gold='FFB828'; gold2='FFE680'; core='FFFFFF' } },

 # Hyper Beam -- a violet ray with a diamond head; two side currents ripple along it.
 @{ n='HyperRay'; w=5; h=16; outline='3A1060'; noRim=@('violet','core','side','pale')
    draw={ param($g,$s,$f)
      Seg $g 2.5 1.5 2.5 15 2.6 'violet'
      for ($y=4;$y -le 14;$y++) { $o = [int][Math]::Round(1.5 + 0.9*[Math]::Sin(($y + $f*2)*0.9)); if ($o -ge 2) { Px $g (2-$o) $y 'side'; Px $g (2+$o) $y 'side' } }
      Poly $g @(2.5,0,4.2,2.6,2.5,4.4,0.8,2.6) 'pale'; Seg $g 2.5 1 2.5 13 0.9 'core' }
    pal=@{ violet='B050FF'; core='F8E8FF'; side='8A3AE0'; pale='E0B0FF' } },

 # Pulse Accelerator -- two lime chevrons, one after the other, lighting in turn: faster, faster.
 @{ n='AcceleratorChevron'; w=9; h=11; outline='2A5008'; noRim=@('lime','hi','dim')
    draw={ param($g,$s,$f)
      $k = @(@('hi','lime'),@('hi','hi'),@('lime','hi'),@('dim','lime'))[$f]
      foreach ($c in @(@(0.4,$k[0]),@(5.2,$k[1]))) { $y=$c[0]; Poly $g @(4.5,$y,8.6,($y+4.2),6.6,($y+4.2),4.5,($y+2.2),2.4,($y+4.2),0.4,($y+4.2)) $c[1] }
      Px $g 4 10 'lime' }
    pal=@{ lime='8CF040'; hi='E8FFB0'; dim='5AB020' } },

 # Quantum Rifle -- an indigo diamond that will not stay one thing: it glitches, half of it a pixel
 # aside with a cyan or a magenta fringe.
 @{ n='QuantumPhase'; w=9; h=9; outline='2A1A6A'; noRim=@('q','q2','core','qc','qm')
    draw={ param($g,$s,$f)
      Poly $g @(4.5,0.4,8.6,4.5,4.5,8.6,0.4,4.5) 'q'; Poly $g @(4.5,2.4,6.6,4.5,4.5,6.6,2.4,4.5) 'q2'
      Px $g 4 4 $(if ($f -eq 2) { 'qc' } else { 'core' })
      if ($f -eq 1) { foreach ($y in 1..3) { for ($x=8;$x -ge 1;$x--) { $g[$x,$y] = $g[($x-1),$y] }; $g[0,$y] = ''; for ($x=0;$x -lt 9;$x++) { if ($g[$x,$y] -ne '') { $g[$x,$y] = 'qc'; break } } } }
      if ($f -eq 3) { foreach ($y in 5..7) { for ($x=0;$x -le 7;$x++) { $g[$x,$y] = $g[($x+1),$y] }; $g[8,$y] = ''; for ($x=8;$x -ge 0;$x--) { if ($g[$x,$y] -ne '') { $g[$x,$y] = 'qm'; break } } } } }
    pal=@{ q='7A5CFF'; q2='B8A8FF'; core='FFFFFF'; qc='50F0FF'; qm='FF50D8' } },

 # Fusion Rifle -- a white-hot slug in an orange corona that licks and flickers.
 @{ n='FusionSlug'; w=8; h=12; outline='6A2008'; noRim=@('corona','hot','core','flick')
    draw={ param($g,$s,$f)
      $sw=@(0,0.7,0,-0.7)[$f]
      Ellipse $g 4 5.4 3.6 4.8 'corona'; Poly $g @(2,8.6,6,8.6,(4+$sw),11.8) 'corona'
      Ellipse $g 4 4.8 2.5 3.8 'hot'; Ellipse $g 4 4.2 1.2 2.6 'core'
      foreach ($p in @(@(@(0,4),@(7,7)),@(@(7,3),@(1,8)),@(@(0,6),@(6,1)),@(@(7,5),@(1,2)))[$f]) { Px $g $p[0] $p[1] 'flick' } }
    pal=@{ corona='FF7A18'; hot='FFD040'; core='FFFFFF'; flick='FFF0A0' } },

 # Neutron Launcher -- a white star so dense it bends the light: a dark ring round it, three
 # specks of light caught on the ring, turning.
 @{ n='NeutronStar'; w=13; h=13; outline='0A1030'; noRim=@('lens','star','core','dot')
    draw={ param($g,$s,$f)
      Ellipse $g 6.5 6.5 6.2 6.2 'lens'; Ellipse $g 6.5 6.5 4.6 4.6 ''
      Ellipse $g 6.5 6.5 2.3 2.3 'star'; Ellipse $g 6.5 6.5 1.1 1.1 'core'
      foreach ($k in 0..2) { OnRing $g 6.5 6.5 5.4 5.4 ($f*$P/6 + $k*2*$P/3) 'dot' } }
    pal=@{ lens='2A3C9A'; star='A8D0FF'; core='FFFFFF'; dot='C8E0FF' } },

 # Nova Cannon -- a small sun: an eight-pointed corona that turns round a white heart.
 @{ n='NovaCore'; w=13; h=13; outline='6A2A08'; noRim=@('corona','sun','sun2','core')
    draw={ param($g,$s,$f)
      StarN $g 6.5 6.5 6.3 3.6 8 ($f*$P/16) 'corona'
      Ellipse $g 6.5 6.5 3.6 3.6 'sun'; Ellipse $g 6.5 6.5 2.2 2.2 'sun2'; Ellipse $g 6.5 6.5 1.1 1.1 'core' }
    pal=@{ corona='FF7A1A'; sun='FFC028'; sun2='FFE680'; core='FFFFF0' } },

 # Celestial Beam -- a pale gold ray with a star at its point that twinkles.
 @{ n='CelestialRay'; w=5; h=14; outline='6A5A20'; noRim=@('gold','core','tw','sp')
    draw={ param($g,$s,$f)
      Seg $g 2.5 2 2.5 13.6 2.4 'gold'; Seg $g 2.5 1 2.5 11 0.9 'core'; Px $g 2 0 'tw'
      if ($f % 2 -eq 0) { Px $g 0 2 'tw'; Px $g 4 2 'tw' } else { Px $g 1 1 'tw'; Px $g 3 1 'tw' }
      Px $g $(if ($f -lt 2) { 0 } else { 4 }) (5 + $f*2) 'sp' }
    pal=@{ gold='FFE8A0'; core='FFFFFF'; tw='FFFFFF'; sp='FFF0C0' } },

 # The Celestial Beam's starfall: a gold star, turning as it falls.
 @{ n='CelestialStar'; w=13; h=13; outline='8A4A08'; noRim=@('star2','core')
    draw={ param($g,$s,$f)
      StarN $g 6.5 6.5 6.2 2.7 5 ($f*$P/10) 'star'; StarN $g 6.5 6.5 3.4 1.5 5 ($f*$P/10) 'star2'; Ellipse $g 6.5 6.5 1.0 1.0 'core' }
    pal=@{ star=(Tone 'FFC830' 0.3 0.3); star2='FFF0A0'; core='FFFFFF' } },

 # Antimatter Cannon -- a ball of nothing, black, its edge burning pink-white where it meets the world.
 @{ n='AntimatterOrb'; w=11; h=11; outline='100010'; noRim=@('rim','rimhi','void','sheen')
    draw={ param($g,$s,$f)
      Ellipse $g 5.5 5.5 5.0 5.0 'rim'; Ellipse $g 5.5 5.5 3.7 3.7 'void'; Px $g 4 4 'sheen'; Px $g 3 5 'sheen'
      $a = $f*$P/2 + $P/4; OnRing $g 5.5 5.5 4.5 4.5 $a 'rimhi'; OnRing $g 5.5 5.5 4.5 4.5 ($a+$P) 'rimhi' }
    pal=@{ rim='FF8AE0'; rimhi='FFFFFF'; void='0E0612'; sheen='4A2050' } },

 # Eternia Reactor Cannon -- the Soul crystal itself (the icon's, D-064): four quarters, one a class,
 # a white heart that beats, two gold sparks going round.
 @{ n='ReactorCore'; w=11; h=11; outline='0E0A16'; noRim=@('war','mag','ran','sum','core','gold')
    draw={ param($g,$s,$f)
      Poly $g @(5.5,0.4,5.5,5.5,0.4,5.5) 'war'; Poly $g @(5.5,0.4,10.6,5.5,5.5,5.5) 'mag'
      Poly $g @(0.4,5.5,5.5,5.5,5.5,10.6) 'ran'; Poly $g @(5.5,5.5,10.6,5.5,5.5,10.6) 'sum'
      $r = @(1.3,1.8,2.2,1.8)[$f]; Ellipse $g 5.5 5.5 $r $r 'core'
      $a = $f*$P/4; OnRing $g 5.5 5.5 5.3 5.3 $a 'gold'; OnRing $g 5.5 5.5 5.3 5.3 ($a+$P) 'gold' }
    pal=@{ war='F07068'; mag='8AAAFF'; ran='76D27E'; sum='FFD670'; core='FFFFFF'; gold='FFF2C8' } },

 # Singularity Rifle -- a black round in a violet accretion glow; a hot spot runs round it.
 @{ n='SingularityRound'; w=9; h=12; outline='12061E'; noRim=@('acc','acchi','dark','hot')
    draw={ param($g,$s,$f)
      Ellipse $g 4.5 6 3.9 4.6 'acc'; Ellipse $g 4.5 6.2 2.6 3.4 'dark'; Ellipse $g 4.5 2.4 1 0.9 'hot'
      OnRing $g 4.5 6 3.5 4.2 ($f*$P/2 - $P/2) 'acchi' }
    pal=@{ acc='A050F0'; acchi='F0C8FF'; dark='12061E'; hot='E8C0FF' } },

 # Stellar Railgun -- a comet: a golden head and a long blue tail, sparkles caught in it.
 @{ n='StellarComet'; w=9; h=16; outline='204060'; noRim=@('tail','tail2','coma','coma2','core','sp')
    draw={ param($g,$s,$f)
      $sw=@(0,0.6,0,-0.6)[$f]
      Poly $g @(1.6,5,7.4,5,(5.6+$sw),15.6,4.5,12,(3.4+$sw),15.6) 'tail'; Poly $g @(3,5,6,5,(4.5+$sw*0.5),13) 'tail2'
      Ellipse $g 4.5 4.2 3.3 3.3 'coma'; Ellipse $g 4.5 3.8 1.9 1.9 'coma2'; Ellipse $g 4.5 3.6 0.9 0.9 'core'
      foreach ($p in @(@(@(3,9),@(6,12)),@(@(5,10),@(3,13)),@(@(4,11),@(6,8)),@(@(3,12),@(5,9)))[$f]) { Px $g $p[0] $p[1] 'sp' } }
    pal=@{ tail='4AC8FF'; tail2='B0ECFF'; coma='FFD860'; coma2='FFF4C0'; core='FFFFFF'; sp='FFFFFF' } },

 # Energy Sidearm -- the promotion's plain cyan dart, now its own.
 @{ n='SidearmBolt'; w=5; h=12; outline='1A5A70'; noRim=@('body','core','spark')
    draw={ param($g,$s,$f) $len=@(11.4,10.4,11.4,9.8)[$f]
      Dart $g 2.5 0.4 $len 4.6 'body' 'core'; if ($f -eq 0 -or $f -eq 2) { Px $g 2.5 0.4 'spark' } }
    pal=@{ body='60D8FF'; core='FFFFFF'; spark='FFFFFF' } }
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
  Write-Host ("  {0,-20} {1}x{2}" -f $s.n,$bmp.Width,$bmp.Height)
}
Montage $made (Join-Path $env:TEMP "eternia_energy_shots_preview.png") 4 8
Write-Host ("{0} energy shots (preview: {1}\eternia_energy_shots_preview.png)" -f $made.Count,$env:TEMP)

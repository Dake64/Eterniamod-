$ErrorActionPreference="Stop"
. (Join-Path $PSScriptRoot "sprite-kit.ps1")

# tools/gen_bow_arrows.ps1 -- THE BOWS' OWN ARROWS (D-065, 2026-12-13; the owner: "quiero q cada
# proyectil se sienta unico como en calamity", and for the ammo: "deja algunas q se conviertan y otras
# q conserven su efecto"). The 16 Archer bows, the Archer's Longbow and the Ranger's three bows fired
# vanilla's arrows. Now each fires an arrow of its own, drawn here: its own head, shaft and fletching,
# four frames of its own motion (a glint runs down it, the fletching flutters, a head burns). The
# classes are in Content/Projectiles/Ranger/Bows (one per arrow, its .png beside it); the trail and
# the burst are drawn in the game (ShotFx). A bow that keeps its ammo's effect dresses the ammo's
# arrow in its own (GunRoundLook). The Virtuoso's Resonant Crossbow waits with its closed subclass
# (D-061).
#
# Conventions: an arrow points UP, its head at the top (the game turns it along its flight, pinned 2
# art pixels below the top); the shaft is one art pixel wide, so everything is in noRim (an outline
# would eat it): the dark and light tones are chosen by hand. Frames keep the same size and stack top
# to bottom. All 2x2.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_bow_arrows.ps1
#   $env:ETERNIA_ONLY = 'MoltenArrow,RimeArrow'   # only these (the rest stay as they are)

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)
$dir = Join-Path $repoRoot "Content\Projectiles\Ranger\Bows"
if (-not (Test-Path $dir)) { New-Item -ItemType Directory -Path $dir | Out-Null }

# A broadhead on column 2 of a 5-wide grid: a point, a body, barbs on row $top+3.
function Head($g,$top,$k,$edge){
  Px $g 2 $top $k; Box $g 1 ($top+1) 3 ($top+2) $k; Px $g 0 ($top+3) $edge; Px $g 4 ($top+3) $edge; Px $g 2 ($top+3) $k
  Px $g 1 ($top+1) $edge
}
# The shaft, one pixel wide, from row $from to row $to.
function Shaft($g,$from,$to,$k){ Box $g 2 $from 2 $to $k }
# Fletching: two vanes either side of the shaft's foot, $len rows, fluttering by $f (one vane drops a row).
function Fletch($g,$bottom,$len,$k,$f){
  $l = $len - @(0,1,0,0)[$f]; $r = $len - @(0,0,0,1)[$f]
  Box $g 1 ($bottom-$l+1) 1 $bottom $k; Box $g 3 ($bottom-$r+1) 3 $bottom $k
  Px $g 0 $bottom $k; Px $g 4 $bottom $k
}
# A glint running down the shaft, one row a frame from $from, every $step rows.
function Glint($g,$from,$step,$k,$f){ Px $g 2 ($from + $f*$step) $k }

$all = @('head','edge','shaft','dark','fl','fl2','hi','gl','gl2','c1','c2','c3','c4')
$sprites = @(
 # ---- The bows that CONVERT the ammo: their arrow is the arrow ----------------------------------

 # Molten Longbow -- a hellstone shaft, its head white-hot; flames lick off the fletching.
 @{ n='MoltenArrow'; w=5; h=15; outline='300800'
    draw={ param($g,$s,$f)
      Shaft $g 4 13 'shaft'; Head $g 0 'head' 'edge'; Fletch $g 14 3 'fl' $f
      Px $g @(0,4,1,3)[$f] @(10,11,9,10)[$f] 'fl2'; Glint $g 5 2 'hi' $f }
    pal=@{ head='FFE6A0'; edge='FF8A1E'; shaft='6A2A20'; fl='FF7A1E'; fl2='FFC850'; hi='FF5A28' } },

 # Frostpiercer -- an arrow of clear ice; a glint climbs it.
 @{ n='RimeArrow'; w=5; h=15; outline='1A3A6A'
    draw={ param($g,$s,$f)
      Shaft $g 4 13 'shaft'; Head $g 0 'head' 'edge'; Fletch $g 14 3 'fl' $f; Glint $g 12 -2 'hi' $f }
    pal=@{ head='E8FAFF'; edge='96DCFF'; shaft='96DCFF'; fl='C8F0FF'; hi='FFFFFF' } },

 # Jungle Stinger -- a hornet's stinger on a striped shaft; a drop of poison runs down it.
 @{ n='StingerArrow'; w=5; h=15; outline='202000'
    draw={ param($g,$s,$f)
      Shaft $g 3 13 'shaft'; for ($y=4;$y -le 13;$y+=2) { Px $g 2 $y 'dark' }
      Px $g 2 0 'head'; Px $g 2 1 'head'; Box $g 1 2 3 3 'edge'; Fletch $g 14 3 'fl' $f; Glint $g 4 2 'gl' $f }
    pal=@{ head='2A2A10'; edge='3A3A18'; shaft='FFD83C'; dark='2A2A10'; fl='C8E678'; gl='A0E632' } },

 # Corrupt Hunter -- an ebonstone arrow; a bead of golden ichor runs down it.
 @{ n='BlightArrow'; w=5; h=15; outline='200A30'
    draw={ param($g,$s,$f)
      Shaft $g 4 13 'shaft'; Head $g 0 'head' 'edge'; Fletch $g 14 3 'fl' $f; Glint $g 5 2 'gl' $f }
    pal=@{ head='B48CDC'; edge='5A3878'; shaft='4A3060'; fl='7A9A3C'; gl='FFD23C' } },

 # Crimson Hunter -- a crimstone arrow with a vein that pulses down it.
 @{ n='BloodArrow'; w=5; h=15; outline='300808'
    draw={ param($g,$s,$f)
      Shaft $g 4 13 'shaft'; Head $g 0 'head' 'edge'; Fletch $g 14 3 'fl' $f; Glint $g 5 2 'gl' $f; Glint $g 6 2 'gl2' $f }
    pal=@{ head='FF8C8C'; edge='B4202C'; shaft='6A2028'; fl='DC2832'; gl='FF3C46'; gl2='B4202C' } },

 # Dragonbone Bow -- a bone arrow with a fin for a fletching, the dragon's spirit flickering on it.
 @{ n='DragonboneArrow'; w=5; h=15; outline='303028'
    draw={ param($g,$s,$f)
      Shaft $g 4 13 'shaft'; Head $g 0 'head' 'edge'; Fletch $g 14 4 'fl' $f; Glint $g 12 -2 'gl' $f }
    pal=@{ head='F4EEDC'; edge='C8C0A8'; shaft='E0D8C0'; fl='50E6C8'; gl='A0FFF0' } },

 # Eclipse Recurve -- a black arrow; a corona of fire burns round its head.
 @{ n='EclipseArrow'; w=5; h=15; outline='100810'
    draw={ param($g,$s,$f)
      Shaft $g 4 13 'shaft'; Head $g 0 'head' 'head'; Fletch $g 14 3 'fl' $f
      $c = @(@(0,1),@(4,1),@(4,4),@(0,4))[$f]; Px $g $c[0] $c[1] 'hi'; Px $g 2 0 'gl' }
    pal=@{ head='1E1018'; shaft='2A1A24'; fl='3A2430'; hi='FF9628'; gl='FFC864' } },

 # Temple Judgement -- a Lihzahrd arrow, its head a little sun that pulses.
 @{ n='JudgementArrow'; w=5; h=15; outline='301800'
    draw={ param($g,$s,$f)
      Shaft $g 4 13 'shaft'; Head $g 0 $(if ($f % 2 -eq 0) { 'head' } else { 'hi' }) 'edge'; Px $g 2 2 'hi'
      Fletch $g 14 3 'fl' $f; for ($y=6;$y -le 12;$y+=3) { Px $g 2 $y 'dark' } }
    pal=@{ head='FFBE3C'; hi='FFF0B4'; edge='C8641E'; shaft='8C5A28'; dark='5A3414'; fl='DC8C32' } },

 # Celestial Horizon -- an arrow of night sky, a star for a head; stars wink down the shaft.
 @{ n='HorizonArrow'; w=5; h=15; outline='101030'
    draw={ param($g,$s,$f)
      Shaft $g 3 13 'shaft'; Px $g 2 0 'head'; Box $g 1 1 3 1 'head'; Px $g 2 2 'head'; Px $g 0 1 'edge'; Px $g 4 1 'edge'
      Fletch $g 14 3 'fl' $f; Px $g 2 (4 + (($f*3) % 9)) 'gl'; Px $g 2 (4 + (($f*3 + 5) % 9)) 'gl2' }
    pal=@{ head='FFFFFF'; edge='96AAFF'; shaft='2A3070'; fl='FFAADC'; gl='FFFFFF'; gl2='FFAADC' } },

 # Eternal Horizon -- white and gold, its head the Soul's crystal in the four class colours.
 @{ n='EternityArrow'; w=5; h=16; outline='302810'
    draw={ param($g,$s,$f)
      Shaft $g 4 14 'shaft'
      $c = @('c1','c2','c3','c4'); $k = $f
      Px $g 2 0 'hi'; Px $g 1 1 $c[$k % 4]; Px $g 3 1 $c[($k+1) % 4]; Px $g 1 2 $c[($k+3) % 4]; Px $g 3 2 $c[($k+2) % 4]; Px $g 2 1 'hi'; Px $g 2 2 'hi'; Px $g 2 3 'head'
      Px $g 0 2 'edge'; Px $g 4 2 'edge'; Fletch $g 15 3 'fl' $f; Glint $g 5 2 'gl' $f }
    pal=@{ hi='FFFFFF'; head='FFE696'; edge='C8A050'; shaft='F4EEDC'; fl='FFD264'; gl='FFE696'; c1='E63C3C'; c2='50DC6E'; c3='5A96FF'; c4='C86EFF' } },

 # ---- The bows that KEEP the ammo's effect: their look, worn by the ammo's arrow -----------------

 # Hunter's Branch -- a whittled twig, a flint head, a leaf for a fletching.
 @{ n='BranchArrow'; w=5; h=14; outline='302010'
    draw={ param($g,$s,$f)
      Shaft $g 3 13 'shaft'; Px $g 2 0 'head'; Box $g 1 1 3 2 'head'; Px $g 1 1 'edge'
      Px $g 1 (11 - @(0,1,0,0)[$f]) 'fl'; Box $g 1 (12 - @(0,1,0,0)[$f]) 1 13 'fl'; Px $g 3 13 'dark' }
    pal=@{ head='A0A0A0'; edge='6E6E6E'; shaft='8C643C'; dark='5A3C1E'; fl='6EB43C' } },

 # Woodland Longbow -- a long ash arrow with green fletching; a glint runs down it.
 @{ n='WoodlandArrow'; w=5; h=16; outline='302010'
    draw={ param($g,$s,$f)
      Shaft $g 4 15 'shaft'; Head $g 0 'head' 'edge'; Fletch $g 15 4 'fl' $f; Glint $g 5 2 'hi' $f }
    pal=@{ head='C8C8D2'; edge='8C8C96'; shaft='C8A070'; fl='6EC850'; hi='F0DCB4' } },

 # Falcon Bow -- barred falcon feathers for a fletching.
 @{ n='FalconArrow'; w=5; h=15; outline='302010'
    draw={ param($g,$s,$f)
      Shaft $g 4 14 'shaft'; Head $g 0 'head' 'edge'; Fletch $g 14 4 'fl' $f
      Px $g 1 12 'fl2'; Px $g 3 12 'fl2'; Px $g 0 14 'fl2'; Px $g 4 14 'fl2'; Glint $g 5 2 'hi' $f }
    pal=@{ head='D2D2DC'; edge='96969E'; shaft='8C643C'; fl='F0E6D2'; fl2='8C5A32'; hi='C8A070' } },

 # Mythril Precision Bow -- a mythril arrow with a needle head; a glint runs down it.
 @{ n='MythrilArrow'; w=5; h=15; outline='0A4A3A'
    draw={ param($g,$s,$f)
      Shaft $g 3 13 'shaft'; Px $g 2 0 'hi'; Box $g 2 1 2 2 'head'; Px $g 1 2 'edge'; Px $g 3 2 'edge'
      Fletch $g 14 3 'fl' $f; Glint $g 4 2 'hi' $f }
    pal=@{ head='50E6BE'; edge='209A80'; shaft='3CB496'; fl='8CF0D2'; hi='E0FFF8' } },

 # Wind Whisper -- a pale arrow; its fletching flutters hard.
 @{ n='WhisperArrow'; w=5; h=15; outline='304050'
    draw={ param($g,$s,$f)
      Shaft $g 4 13 'shaft'; Head $g 0 'head' 'edge'; Fletch $g 14 (3 + @(0,1,0,1)[$f]) 'fl' $f; Glint $g 12 -2 'hi' $f }
    pal=@{ head='C8F5FF'; edge='8CC8DC'; shaft='E6F0F4'; fl='AAE6FF'; hi='FFFFFF' } },

 # Chlorophyte Sniper Bow -- a chlorophyte arrow with a long head; a scope's glint runs down it.
 @{ n='SniperArrow'; w=5; h=16; outline='1E4A10'
    draw={ param($g,$s,$f)
      Shaft $g 5 14 'shaft'; Px $g 2 0 'hi'; Box $g 2 1 2 3 'head'; Box $g 1 3 3 4 'head'; Px $g 0 4 'edge'; Px $g 4 4 'edge'
      Fletch $g 15 3 'fl' $f; Glint $g 6 2 'hi' $f }
    pal=@{ head='78E65A'; edge='3C8A28'; shaft='5AA03C'; fl='B4F08C'; hi='E6FFDC' } },

 # Longbow -- the Archer's promotion arrow: a long wooden shaft, a steel head, gold fletching.
 @{ n='LongbowArrow'; w=5; h=17; outline='302010'
    draw={ param($g,$s,$f)
      Shaft $g 4 16 'shaft'; Head $g 0 'head' 'edge'; Fletch $g 16 4 'fl' $f; Glint $g 5 2 'hi' $f }
    pal=@{ head='DCDCE6'; edge='9696A0'; shaft='A0784A'; fl='FFD278'; hi='F0DCB4' } },

 # Nullsteel Repeater -- a short bolt of void steel, its violet edge flickering.
 @{ n='NullsteelBolt'; w=5; h=11; outline='0C0814'
    draw={ param($g,$s,$f)
      Shaft $g 3 10 'shaft'; Px $g 2 0 'hi'; Box $g 1 1 3 2 'head'; Px $g @(1,3,1,3)[$f] 1 'gl'
      Box $g 1 9 1 10 'fl'; Box $g 3 9 3 10 'fl'; Glint $g 4 2 'gl' $f }
    pal=@{ head='3A2A58'; hi='DCB4FF'; shaft='2A1E40'; fl='B060FF'; gl='B060FF' } },

 # Revenite Longbow -- green metal, a red head.
 @{ n='ReveniteArrow'; w=5; h=15; outline='0C1410'
    draw={ param($g,$s,$f)
      Shaft $g 4 13 'shaft'; Head $g 0 'head' 'edge'; Fletch $g 14 3 'fl' $f; Glint $g 5 2 'hi' $f }
    pal=@{ head='E65050'; edge='A02828'; shaft='2E6A44'; fl='5AB478'; hi='8CDCA0' } },

 # Training Bow -- a practice arrow: a blunt round head, white fletching.
 @{ n='TrainingArrow'; w=5; h=14; outline='302010'
    draw={ param($g,$s,$f)
      Shaft $g 3 13 'shaft'; Box $g 1 0 3 2 'head'; Px $g 1 0 'dark'; Px $g 3 0 'dark'; Fletch $g 13 3 'fl' $f; Glint $g 4 2 'hi' $f }
    pal=@{ head='F0F0E6'; dark='B4B4AA'; shaft='A0784A'; fl='FFFFFF'; hi='D2B48C' } }
)

$only = if ($env:ETERNIA_ONLY) { $env:ETERNIA_ONLY -split ',' | % { $_.Trim() } } else { $null }
$made=@()
foreach ($s in $sprites) {
  if ($only -and $only -notcontains $s.n) { continue }
  $frames = @()
  for ($f=0;$f -lt 4;$f++) {
    $g = NewGrid $s.w $s.h
    & $s.draw $g $s $f
    $frames += ,(Finish $g $s.pal $s.outline $all)
  }
  $bmp = Stack $frames
  SavePng $bmp (Join-Path $dir ($s.n + ".png"))
  $made += @{N=$s.n;B=$bmp;F=4}
  Write-Host ("  {0,-18} {1}x{2}" -f $s.n,$bmp.Width,$bmp.Height)
}
Montage $made (Join-Path $env:TEMP "eternia_bow_arrows_preview.png") 6 10
Write-Host ("{0} bow arrows (preview: {1}\eternia_bow_arrows_preview.png)" -f $made.Count,$env:TEMP)

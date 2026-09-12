$ErrorActionPreference="Stop"
. (Join-Path $PSScriptRoot "sprite-kit.ps1")

# tools/gen_icon.ps1 -- the mod's own icon for the mod menu and the Workshop.
#
# icon.png (80x80) and icon_small.png (30x30) were tModLoader's "MOD" placeholder logo and
# its "M" -- the first thing anyone installing the mod saw. The icon is the mod's premise: an
# Empty Soul, a faceted gem, lit in the four class colours it can be bound to (Warrior red,
# Mage blue, Ranger green, Summoner amber) around a white core, on a dark ground. Drawn at
# 40x40 / 15x15 art and written 2x2, so it looks like the mod's own sprites.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_icon.ps1

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)

function SoulIcon($n){
  # $n = art size (square). Ground, halo, gem, facets, core, sparks -- all proportional.
  $g = NewGrid $n $n
  $c = $n/2.0
  Box $g 0 0 ($n-1) ($n-1) 'ground'
  Box $g 0 0 ($n-1) 0 'edge'; Box $g 0 ($n-1) ($n-1) ($n-1) 'edge'; Box $g 0 0 0 ($n-1) 'edge'; Box $g ($n-1) 0 ($n-1) ($n-1) 'edge'
  Ellipse $g $c ($c+$n*0.04) ($n*0.36) ($n*0.4) 'halo'
  # the gem: a teardrop, point up
  $top=$n*0.1; $bot=$n*0.9; $mid=$n*0.42; $hw=$n*0.27
  Poly $g @($c,$top,($c+$hw),$mid,($c+$hw*0.5),($bot-$n*0.16),$c,$bot,($c-$hw*0.5),($bot-$n*0.16),($c-$hw),$mid) 'rim'
  $in=$n*0.05
  Poly $g @($c,($top+$in*1.4),($c+$hw-$in),$mid,($c+$hw*0.5-$in*0.8),($bot-$n*0.16-$in*0.4),$c,($bot-$in*1.2),($c-$hw*0.5+$in*0.8),($bot-$n*0.16-$in*0.4),($c-$hw+$in),$mid) 'gem'
  # four facets: quadrants around the core, each a class colour
  $cy=$n*0.5
  Poly $g @($c,($top+$in*1.4),($c-$hw+$in),$mid,$c,$cy) 'war'
  Poly $g @($c,($top+$in*1.4),($c+$hw-$in),$mid,$c,$cy) 'mage'
  Poly $g @(($c-$hw+$in),$mid,($c-$hw*0.5+$in*0.8),($bot-$n*0.16-$in*0.4),$c,($bot-$in*1.2),$c,$cy) 'ranger'
  Poly $g @(($c+$hw-$in),$mid,($c+$hw*0.5-$in*0.8),($bot-$n*0.16-$in*0.4),$c,($bot-$in*1.2),$c,$cy) 'summ'
  Ellipse $g $c $cy ($n*0.09) ($n*0.09) 'core'
  Px $g ($c-$hw*0.5) ($mid-$n*0.06) 'shine'
  if ($n -ge 30) { Px $g ($n*0.14) ($n*0.2) 'spark'; Px $g ($n*0.86) ($n*0.3) 'spark'; Px $g ($n*0.2) ($n*0.8) 'spark'; Px $g ($n*0.84) ($n*0.76) 'spark' }
  $pal = @{ ground='1A1628'; edge='3A3050'; halo='262040'; rim='0C0A16'; gem=(Tone '4A4468' 0.25 0.3)
            war=(Tone 'B01E2D' 0.35 0.3); mage=(Tone '4A50C8' 0.35 0.3); ranger=(Tone '3E9A3A' 0.35 0.3); summ=(Tone 'D08A28' 0.35 0.3)
            core='FFFFFF'; shine='F0F0FF'; spark='C8C0E8' }
  return (Finish $g $pal '0C0A16' @('ground','edge','halo','core','shine','spark'))
}

$big = SoulIcon 40
SavePng $big (Join-Path $repoRoot "icon.png")
$small = SoulIcon 15
SavePng $small (Join-Path $repoRoot "icon_small.png")
Write-Host ("icon.png {0}x{1}, icon_small.png {2}x{3}" -f $big.Width,$big.Height,$small.Width,$small.Height)
Montage @(@{N='icon';B=$big;F=1},@{N='icon_small';B=$small;F=1}) (Join-Path $env:TEMP "eternia_icon_preview.png") 3 2

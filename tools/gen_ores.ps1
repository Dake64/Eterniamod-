$ErrorActionPreference="Stop"
# REPLACED by  node tools/gen_ores.js  (D-082, 2026-12-25). Kept for its history: running it would write
# the old art over the new, so it stops here.
throw "gen_ores.ps1 was replaced: run  node tools/gen_ores.js"
. (Join-Path $PSScriptRoot "sprite-kit.ps1")

# tools/gen_ores.ps1 -- the six soul-metal ores at Terraria's 2x2 pixel scale: tile sheets,
# ore drops and bars. The previous set (docs/ore-design.md) was drawn at 1x; its generator
# never made it into the repo. Same rules, at art resolution:
#
#   - the ROCK is one desaturated grey shared by all six; only the metal tells them apart;
#   - each metal shares its palette with the armour set of the same name (main + accent);
#   - the tile sheet is the full 288x270 solid-tile grid (16x15 cells of 18 px, 16x16 frames),
#     every frame a whole block: stone with a faint speckle, ONE low-contrast rim row, three
#     metal blobs (lit top-left, shaded bottom-right, one carrying the Spelunker sparkle) laid
#     out by a deterministic hash of the frame index so a vein is not one stamp repeated and a
#     regeneration does not churn 4,000 frames;
#   - the drop is three chunks of metal, each with a crescent of rock under it and an accent
#     vein across it, 12x12 art -> 24x24;
#   - the bar is an ingot in three-quarter view (top face lit, front mid, side shaded), the
#     vanilla bar size, 15x12 art -> 30x24.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_ores.ps1

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)
$tiles = Join-Path $repoRoot "Content\Tiles\Ores"
$place = Join-Path $repoRoot "Content\Items\Placeable"
$mats  = Join-Path $repoRoot "Content\Items\Materials"

$ores = @(
 @{ n='Soulstone'; main='9AA0AA'; acc='B8A24A' },
 @{ n='Animite';   main='C0902E'; acc='E8E0C0' },
 @{ n='Revenite';  main='2E6A44'; acc='C43838' },
 @{ n='Wraithite'; main='7A2030'; acc='F0A0AC' },
 @{ n='Nullsteel'; main='3A2A58'; acc='B060FF' },
 @{ n='Aetherium'; main='4A8AC8'; acc='F0F4FF' }
)

# the shared rock
$rockMid = C '5C5C64'; $rockLight = C '686870'; $rockDark = C '4E4E56'; $rockRim = C '44444C'
function Hn($x,$y,$s){ $v=[Math]::Sin($x*12.9898+$y*78.233+$s*37.719)*43758.5453; return ($v-[Math]::Floor($v)) }

function MetalTones($o){
  $m = C $o.main
  return @{ m=$m; l=(Mix $m ([System.Drawing.Color]::White) 0.38); s=(Mix $m ([System.Drawing.Color]::Black) 0.4); rim=(Mix $m ([System.Drawing.Color]::Black) 0.62); acc=(C $o.acc) }
}

# ---- one 8x8 art frame of the tile, written as 2x2 at (ox,oy) on the sheet ----
function TileFrame($sheet,$ox,$oy,$o,$seed){
  $t = MetalTones $o
  $art = New-Object 'object[,]' 8,8
  for ($y=0;$y -lt 8;$y++){ for ($x=0;$x -lt 8;$x++){
    $h = Hn $x $y $seed
    $col = if ($h -lt 0.18) { $rockDark } elseif ($h -gt 0.82) { $rockLight } else { $rockMid }
    if ($x -eq 0 -or $y -eq 0 -or $x -eq 7 -or $y -eq 7) { $col = Mix $col $rockRim 0.5 }   # one faint rim row
    $art[$x,$y] = $col
  } }
  # three blobs, positions from the hash, kept off the rim row so the block reads whole
  $spark = [int][Math]::Floor((Hn 3 7 $seed)*3)
  for ($i=0;$i -lt 3;$i++){
    $cx = 1.5 + 4.5*(Hn ($i*3) 1 $seed); $cy = 1.5 + 4.5*(Hn 2 ($i*5) $seed)
    $r = 1.0 + 0.9*(Hn ($i+9) ($i+4) $seed)
    for ($y=1;$y -lt 7;$y++){ for ($x=1;$x -lt 7;$x++){
      $dx=$x+0.5-$cx; $dy=$y+0.5-$cy; $d=[Math]::Sqrt($dx*$dx+$dy*$dy)
      if ($d -gt $r) { continue }
      $col = $t.m
      if ($dx+$dy -lt -0.6*$r) { $col = $t.l } elseif ($dx+$dy -gt 0.6*$r) { $col = $t.s }
      $art[$x,$y] = $col
    } }
    if ($i -eq $spark) { $sx=[int][Math]::Floor($cx); $sy=[int][Math]::Floor($cy); if ($sx -ge 1 -and $sx -le 6 -and $sy -ge 1 -and $sy -le 6) { $art[$sx,$sy] = $t.acc } }
  }
  for ($y=0;$y -lt 8;$y++){ for ($x=0;$x -lt 8;$x++){ $c=$art[$x,$y]; $sheet.SetPixel($ox+$x*2,$oy+$y*2,$c); $sheet.SetPixel($ox+$x*2+1,$oy+$y*2,$c); $sheet.SetPixel($ox+$x*2,$oy+$y*2+1,$c); $sheet.SetPixel($ox+$x*2+1,$oy+$y*2+1,$c) } }
}

$made=@()
foreach ($o in $ores) {
  # the tile sheet
  $sheet = New-Object System.Drawing.Bitmap 288,270
  for ($row=0;$row -lt 15;$row++){ for ($col=0;$col -lt 16;$col++){ TileFrame $sheet ($col*18) ($row*18) $o ($row*16+$col+1) } }
  SavePng $sheet (Join-Path $tiles ($o.n + "OreTile.png"))
  $made += @{N=($o.n+'OreTile');B=$sheet;F=1}

  # the drop: three chunks, rock crescents, accent veins
  $g = NewGrid 12 12
  # lit tones pushed hard: the dark metals (Revenite, Nullsteel) sit under luminance 100 at
  # their mid tone, and a drop has to read by its light in a hotbar
  $pal = @{ metal=(Tone $o.main 0.5 0.4); rock=(Tone '5C5C64' 0.2 0.3); acc=(Hex (Mix (C $o.acc) ([System.Drawing.Color]::White) 0.3)); shine=(Hex (Mix (C $o.main) ([System.Drawing.Color]::White) 0.7)) }
  foreach ($c in @(@(4.0,6.8,2.6,2.2),@(7.6,4.6,2.2,1.9),@(6.4,8.8,1.4,1.2))) {
    Ellipse $g ($c[0]+0.8) ($c[1]+0.6) ($c[2]*0.95) ($c[3]*0.9) 'rock'
    Ellipse $g $c[0] $c[1] $c[2] $c[3] 'metal'
  }
  Seg $g 2.4 6.6 5.4 5.4 0.7 'acc'; Seg $g 6.4 5 8.8 3.8 0.7 'acc'
  Px $g 3 5.6 'shine'; Px $g 6.8 3.6 'shine'; Px $g 5.8 8.2 'shine'
  $bmp = Finish $g $pal (Hex (Mix (C $o.main) ([System.Drawing.Color]::Black) 0.65)) @('acc','shine')
  SavePng $bmp (Join-Path $place ($o.n + "Ore.png")); $made += @{N=($o.n+'Ore');B=$bmp;F=1}

  # the bar: three-quarter ingot
  $g = NewGrid 15 12
  Poly $g @(3,3,12,3,14,6,5,6) 'top'
  Poly $g @(1,6,10,6,10,11,1,11) 'front'
  Poly $g @(10,6,14,6,14,11,10,11) 'side'
  Seg $g 4.2 4.4 11.2 4.4 0.7 'shine'
  $m = C $o.main
  $pal = @{ top=(Tone (Hex (Mix $m ([System.Drawing.Color]::White) 0.25)) 0.3 0.2); front=(Tone $o.main 0.25 0.3); side=(Tone (Hex (Mix $m ([System.Drawing.Color]::Black) 0.3)) 0.2 0.35); shine=(Hex (Mix $m ([System.Drawing.Color]::White) 0.6)) }
  $bmp = Finish $g $pal (Hex (Mix $m ([System.Drawing.Color]::Black) 0.65)) @('shine')
  SavePng $bmp (Join-Path $mats ($o.n + "Bar.png")); $made += @{N=($o.n+'Bar');B=$bmp;F=1}
  Write-Host ("  {0,-10} tile 288x270, ore 24x24, bar 30x24" -f $o.n)
}

# preview: the first six frames of each sheet plus drop and bar
$prev = New-Object System.Drawing.Bitmap 760,(6*70)
$gr=[System.Drawing.Graphics]::FromImage($prev); $gr.InterpolationMode=[System.Drawing.Drawing2D.InterpolationMode]::NearestNeighbor; $gr.PixelOffsetMode=[System.Drawing.Drawing2D.PixelOffsetMode]::Half; $gr.Clear([System.Drawing.Color]::FromArgb(255,58,62,96))
for ($i=0;$i -lt 6;$i++){
  $o=$ores[$i]; $y=$i*70
  $sheet = $made[$i*3].B; $src = New-Object System.Drawing.Rectangle 0,0,108,18; $dst = New-Object System.Drawing.Rectangle 4,($y+4),324,54
  $gr.DrawImage($sheet,$dst,$src,[System.Drawing.GraphicsUnit]::Pixel)
  $gr.DrawImage($made[$i*3+1].B,340,($y+4),60,60); $gr.DrawImage($made[$i*3+2].B,410,($y+4),90,72)
}
$gr.Dispose(); $prev.Save((Join-Path $env:TEMP "eternia_ores_preview.png"),[System.Drawing.Imaging.ImageFormat]::Png)
Write-Host ("6 ores (preview: {0}\eternia_ores_preview.png)" -f $env:TEMP)

# tools/vanilla-masks.ps1 -- shared by the armour generators. Dot-source it.
#
# Two things every piece of armour needs and nothing in the repo may contain:
#
#   1. THE GAME'S POSES. Armour must sit on the player's body in all 20 frames and all 36
#      composite body cells, so the coverage masks come from the player's own part sheets and
#      the copper set, decoded from your Terraria install into %TEMP% as SILHOUETTES. Re-Logic's
#      textures never enter the repo; this needs the game on disk.
#   2. THE PIXEL SCALE. Every vanilla texture is 2x2 texture pixels per art pixel (measured:
#      100% uniform 2x2 blocks in every sheet decoded). So art is authored on a 20x28 grid per
#      frame and written at 2x through Blit.
#
# Provides: Load-Rgba, CellMask, MaskUnion, MaskCount, MaskBox, NewCanvas, Put, Get, Blit,
# PaintPlate, HeadBob, and the decoded sheets $headSkin/$torsoSkin/$armSkin/$handSkin/
# $legSkin/$copperHelm/$copperLegs/$copperBody.

Add-Type -AssemblyName System.Drawing

function Initialize-VanillaMasks($repoRoot) {
  $images = if ($env:TERRARIA_IMAGES) { $env:TERRARIA_IMAGES } else { "D:\Steam\steamapps\common\Terraria\Content\Images" }
  if (-not (Test-Path $images)) { throw "Terraria images not found at $images; set TERRARIA_IMAGES." }
  $script:maskWork = Join-Path $env:TEMP "eternia_vanilla"
  New-Item -ItemType Directory -Force $script:maskWork | Out-Null

  $needed = @{ head="Player_0_0"; torso="Player_0_3"; arms="Player_0_7"; hands="Player_0_9"; legs="Player_0_10"; helm="Armor_Head_1"; greaves="Armor_Legs_1"; body="Armor\Armor_1" }
  $toDecode = @()
  foreach ($k in $needed.Keys) {
    $base = Split-Path -Leaf $needed[$k]
    if (-not (Test-Path (Join-Path $script:maskWork "$base.rgba"))) {
      Copy-Item (Join-Path $images ($needed[$k] + ".xnb")) (Join-Path $script:maskWork "$base.xnb") -Force
      $toDecode += (Join-Path $script:maskWork "$base.xnb")
    }
  }
  if ($toDecode.Count -gt 0) {
    & dotnet run --project (Join-Path $repoRoot "tools\xnbdump") -- @toDecode | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "xnbdump failed" }
  }

  $script:headSkin = Load-Rgba "Player_0_0"; $script:torsoSkin = Load-Rgba "Player_0_3"; $script:armSkin = Load-Rgba "Player_0_7"
  $script:handSkin = Load-Rgba "Player_0_9"; $script:legSkin = Load-Rgba "Player_0_10"
  $script:copperHelm = Load-Rgba "Armor_Head_1"; $script:copperLegs = Load-Rgba "Armor_Legs_1"; $script:copperBody = Load-Rgba "Armor_1"
}

function Load-Rgba($base) {
  $dim = (Get-Content (Join-Path $script:maskWork "$base.dim")) -split ' '; $w=[int]$dim[0]; $h=[int]$dim[1]
  $data = [System.IO.File]::ReadAllBytes((Join-Path $script:maskWork "$base.rgba"))
  return @{ W=$w; H=$h; D=$data }
}
# alpha at TEXTURE pixel (x,y)
function AlphaAt($img,$x,$y){ if ($x -lt 0 -or $y -lt 0 -or $x -ge $img.W -or $y -ge $img.H) { return 0 }; return $img.D[(($y*$img.W)+$x)*4+3] }
# mask of one 40x56 cell as a 20x28 bool grid (art pixels), cell origin at texture (ox,oy)
function CellMask($img,$ox,$oy){
  $m = New-Object 'bool[,]' 20,28
  for ($y=0;$y -lt 28;$y++){ for ($x=0;$x -lt 20;$x++){ $m[$x,$y] = ((AlphaAt $img ($ox+$x*2) ($oy+$y*2)) -gt 8) } }
  return ,$m
}
function NewMask(){ return ,(New-Object 'bool[,]' 20,28) }
function MaskUnion($a,$b){ $m = New-Object 'bool[,]' 20,28; for ($y=0;$y -lt 28;$y++){ for ($x=0;$x -lt 20;$x++){ $m[$x,$y] = $a[$x,$y] -or $b[$x,$y] } }; return ,$m }
function MaskCount($m){ $n=0; for ($y=0;$y -lt 28;$y++){ for ($x=0;$x -lt 20;$x++){ if ($m[$x,$y]) { $n++ } } }; return $n }
function MaskBox($m){ $minx=99;$maxx=-1;$miny=99;$maxy=-1; for ($y=0;$y -lt 28;$y++){ for ($x=0;$x -lt 20;$x++){ if ($m[$x,$y]) { if($x -lt $minx){$minx=$x}; if($x -gt $maxx){$maxx=$x}; if($y -lt $miny){$miny=$y}; if($y -gt $maxy){$maxy=$y} } } }; return @($minx,$maxx,$miny,$maxy) }

# ---- an art-pixel canvas (20x28) that writes 2x2 blocks -------------------------------
function NewCanvas(){ $g = New-Object 'string[,]' 20,28; for ($y=0;$y -lt 28;$y++){ for ($x=0;$x -lt 20;$x++){ $g[$x,$y]='' } }; return ,$g }
function Put($g,$x,$y,$c){ if ($x -ge 0 -and $y -ge 0 -and $x -lt 20 -and $y -lt 28) { $g[$x,$y]=$c } }
function Get($g,$x,$y){ if ($x -ge 0 -and $y -ge 0 -and $x -lt 20 -and $y -lt 28) { return $g[$x,$y] }; return '' }
function Blit($bmp,$g,$ox,$oy,$pal){
  for ($y=0;$y -lt 28;$y++){ for ($x=0;$x -lt 20;$x++){ $k=$g[$x,$y]; if ($k -eq '') { continue }
    $c=$pal[$k]; if ($null -eq $c) { throw "palette has no tone '$k'" }
    $bmp.SetPixel($ox+$x*2,$oy+$y*2,$c); $bmp.SetPixel($ox+$x*2+1,$oy+$y*2,$c); $bmp.SetPixel($ox+$x*2,$oy+$y*2+1,$c); $bmp.SetPixel($ox+$x*2+1,$oy+$y*2+1,$c) } }
}

# Plate shading over a mask: outline where the mask meets outside, lit on the top/left inner
# edge, shadowed on the bottom/right inner edge, body colour elsewhere. This is the whole
# "Terraria plate" look and it is what makes a flat mask read as metal.
#
# Optional: $deep paints the ring inside the bottom/right outline (a deeper shadow than $shade,
# which then moves one ring further in) and $spec drops one specular pixel where the lit top
# and left rings meet. Both add the tones vanilla armour icons carry (median 9) that a
# four-tone plate lacks. Omitted, behaviour is exactly the four-tone version.
function PaintPlate($g,$m,$body,$lit,$shade,$outline,$deep=$null,$spec=$null){
  # THE LIGHT ON ARMOUR (2026-09-17, owner: "no podemos hacer algo para mejorar los sprites?").
  # It was: outline at the edge, one lit pixel inside the up/left edge, one shaded pixel
  # inside the down/right edge, the body flat. Now the body itself carries the light: a pixel's
  # tone is where it sits between the lit edge and the dark edge of its form, measured along
  # the diagonal the light comes from (top-left), so a plate goes lit -> mid-lit -> body ->
  # mid-dark -> shade -> deep across its width instead of being one flat colour with a bright
  # line on top. The mid tones are the body mixed toward lit and toward shade (BuildPalette
  # makes 'ML'/'MS', 'BL'/'BS'). Thin parts (under six pixels through) keep the old three tones.
  $specDone = $false
  $midLit = $body + 'L'; $midShade = $body + 'S'
  function ReachM($x,$y,$dx,$dy){ for ($k=1;$k -le 12;$k++){ $xx=$x+$dx*$k; $yy=$y+$dy*$k; if ($xx -lt 0 -or $yy -lt 0 -or $xx -ge 20 -or $yy -ge 28) { return $k }; if (-not $m[$xx,$yy]) { return $k } }; return 13 }
  for ($y=0;$y -lt 28;$y++){ for ($x=0;$x -lt 20;$x++){
    if (-not $m[$x,$y]) { continue }
    $up = ReachM $x $y 0 (-1); $lf = ReachM $x $y (-1) 0; $dn = ReachM $x $y 0 1; $rt = ReachM $x $y 1 0
    if ($up -eq 1 -or $dn -eq 1 -or $lf -eq 1 -or $rt -eq 1) { Put $g $x $y $outline; continue }
    $dLit = [Math]::Min($up,$lf); $dShd = [Math]::Min($dn,$rt)
    if ($dLit -eq 2) {
      if ($spec -and -not $specDone -and $up -eq 2 -and $lf -eq 2) { Put $g $x $y $spec; $specDone = $true } else { Put $g $x $y $lit }
    }
    elseif ($dShd -eq 2) { if ($deep) { Put $g $x $y $deep } else { Put $g $x $y $shade } }
    elseif ($deep -and $dShd -eq 3) { Put $g $x $y $shade }
    elseif ($up + $lf + $dn + $rt -le 12) { Put $g $x $y $body }                      # too thin for a gradient
    else {
      $aLit = ($up + $lf) / 2.0; $aShd = ($dn + $rt) / 2.0; $t = $aLit / ($aLit + $aShd)
      if ($t -lt 0.4) { Put $g $x $y $midLit } elseif ($t -gt 0.62) { Put $g $x $y $midShade } else { Put $g $x $y $body }
    }
  } }
}

# Frame bob follows the player's own head: frames 7-9 and 14-16 sit one art pixel higher.
function HeadBob($f){ if (($f -ge 7 -and $f -le 9) -or ($f -ge 14 -and $f -le 16)) { return -1 }; return 0 }

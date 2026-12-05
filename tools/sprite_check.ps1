# tools/sprite_check.ps1 -- reviews Eternia's sprites the way a pixel artist would, and puts them
# next to the vanilla items they stand in for. (2026-12-04, owner: "una mejora de todo en
# cuestion de sprites". The rules come from .claude/skills/eternia-sprites/SKILL.md.)
#
#   tools\sprite_check.ps1 -Path Content\Items\Weapons\Ranger\Revolver.png -Vanilla Revolver
#   tools\sprite_check.ps1 -Path Content\Items\Weapons\Ranger -Vanilla FlintlockPistol,Megashark
#   tools\sprite_check.ps1 -Path Content\Items\Weapons\Ranger\Revolver.png -Vanilla 2269
#   tools\sprite_check.ps1 -Path Content\Projectiles\Summoner\LeatherWhipProjectile.png -Vanilla Projectile_841
#
# For every sprite it measures, on the ART grid (one art pixel = one 2x2 block):
#   - the 2x2 rule (every block one colour);
#   - colours, and the drawn size against the first vanilla item given;
#   - specks: an opaque art pixel with no opaque neighbour, floating on its own;
#   - noise: an inside pixel whose colour none of its 8 neighbours shares (single-pixel islands
#     read as dirt at 1x; glints and gems are the exception, so this is a share, not a ban);
#   - the rim: how much of the edge is darker than the inside's median brightness;
#   - the light: does brightness fall from top-left to bottom-right (+1) or rise (-1)?
#   - pillow shading: bright middle, dark all round, with no direction (+1 = pure pillow);
#   - the hue shift: are the highlights warmer than the shadows?
# Vanilla items (-Vanilla: names or IDs) are decoded from your Terraria install by tools/xnbdump
# into %TEMP%\eternia_vanilla -- Re-Logic's textures never enter the repo -- and measured the same
# way, as a reference. Everything is drawn on one sheet (-Out, default in %TEMP%) at 1x and
# zoomed. The numbers are heuristics, and vanilla trips some of them too: the eye in game decides.
param(
  [Parameter(Mandatory = $true)][string[]]$Path,
  [string[]]$Vanilla = @(),
  [string]$Out = (Join-Path $env:TEMP 'eternia_sprite_check.png'),
  [int]$Zoom = 4,
  [string]$TerrariaImages = $(if ($env:TERRARIA_IMAGES) { $env:TERRARIA_IMAGES } else { 'D:\Steam\steamapps\common\Terraria\Content\Images' })
)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$repo = Split-Path -Parent $PSScriptRoot

# The limits a warning starts at (calibrated on vanilla items, 2026-12-04; see the skill).
# Twenty vanilla items (guns, bows, staves, swords, a pickaxe, a potion, accessories) measured:
# noise 6-62% (most under 34%), rim 47-100% (the glass potion and the book are the low ones),
# light -0.17..+0.44, pillow never above +0.15, contrast 0.37-0.86, colours 6-40.
$NoiseWarn    = 0.45   # share of inside pixels that are single-pixel colour islands ...
$NoiseMinInside = 30   # ... judged only when the sprite has at least this many inside pixels
$RimDarkWarn  = 0.80   # share of the edge that must be darker than the inside's median
$PillowWarn   = 0.45   # pillow score above this ...
$PillowDir    = 0.10   # ... while the light score is below this
$LightWarn    = -0.20  # light score below this: lit from the bottom-right
$ContrastWarn = 0.35   # brightness spread (5th to 95th percentile, 0-1) below this reads muddy;
                       # with a vanilla item given, the bar is 3/4 of ITS contrast instead
$ColourMax    = 48     # colours in one sprite, when there is no vanilla to compare with

# ---------- reading ----------
function Read-Png([string]$file) {
  $bmp = [System.Drawing.Bitmap]::FromFile($file)
  try {
    $w = $bmp.Width; $h = $bmp.Height
    $rect = New-Object System.Drawing.Rectangle 0, 0, $w, $h
    $bd = $bmp.LockBits($rect, [System.Drawing.Imaging.ImageLockMode]::ReadOnly, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $stride = $bd.Stride
    $raw = New-Object byte[] ($stride * $h)
    [System.Runtime.InteropServices.Marshal]::Copy($bd.Scan0, $raw, 0, $raw.Length)
    $bmp.UnlockBits($bd)
  } finally { $bmp.Dispose() }
  $a = New-Object byte[] ($w * $h * 4)
  for ($y = 0; $y -lt $h; $y++) { for ($x = 0; $x -lt $w; $x++) {
    $s = $y * $stride + $x * 4; $d = ($y * $w + $x) * 4
    $a[$d] = $raw[$s + 2]; $a[$d + 1] = $raw[$s + 1]; $a[$d + 2] = $raw[$s]; $a[$d + 3] = $raw[$s + 3]
  } }
  return @{ W = $w; H = $h; A = $a }
}

# xnbdump's output: raw RGBA, premultiplied the way the content pipeline stores it.
function Read-Rgba([string]$base) {
  $dim = (Get-Content "$base.dim") -split ' '; $w = [int]$dim[0]; $h = [int]$dim[1]
  $d = [System.IO.File]::ReadAllBytes("$base.rgba")
  for ($i = 0; $i -lt $w * $h * 4; $i += 4) {
    $al = $d[$i + 3]
    if ($al -gt 0 -and $al -lt 255) { for ($k = 0; $k -lt 3; $k++) { $d[$i + $k] = [byte][Math]::Min(255, [int]($d[$i + $k] * 255 / $al)) } }
  }
  return @{ W = $w; H = $h; A = $d }
}

function Invoke-Xnbdump([string[]]$arguments) {
  # a build line on stderr must not stop the script: read it, judge by the exit code
  $ErrorActionPreference = 'Continue'
  $lines = & dotnet run --project (Join-Path $repo 'tools\xnbdump') -- @arguments 2>&1
  if ($LASTEXITCODE -ne 0) { throw "tools\xnbdump failed:`n$($lines -join "`n")" }
  return $lines
}

# ---------- the art grid ----------
function To-Art($img) {
  $w = $img.W; $h = $img.H; $A = $img.A
  $filled = 0; $uniform = 0
  if ($w % 2 -eq 0 -and $h % 2 -eq 0) {
    for ($y = 0; $y -lt $h; $y += 2) { for ($x = 0; $x -lt $w; $x += 2) {
      $i0 = ($y * $w + $x) * 4; $i1 = $i0 + 4; $i2 = $i0 + $w * 4; $i3 = $i2 + 4
      if ($A[$i0 + 3] -le 8 -and $A[$i1 + 3] -le 8 -and $A[$i2 + 3] -le 8 -and $A[$i3 + 3] -le 8) { continue }
      $filled++; $same = $true
      for ($k = 0; $k -lt 4; $k++) { if ($A[$i0 + $k] -ne $A[$i1 + $k] -or $A[$i0 + $k] -ne $A[$i2 + $k] -or $A[$i0 + $k] -ne $A[$i3 + $k]) { $same = $false; break } }
      if ($same) { $uniform++ }
    } }
  }
  $pct = if ($filled) { 100.0 * $uniform / $filled } else { 0 }
  $s = if ($pct -ge 99) { 2 } else { 1 }
  $aw = [int]($w / $s); $ah = [int]($h / $s); $n = $aw * $ah
  $R = New-Object int[] $n; $G = New-Object int[] $n; $B = New-Object int[] $n; $O = New-Object bool[] $n
  for ($y = 0; $y -lt $ah; $y++) { for ($x = 0; $x -lt $aw; $x++) {
    $i = (($y * $s) * $w + ($x * $s)) * 4; $j = $y * $aw + $x
    $R[$j] = $A[$i]; $G[$j] = $A[$i + 1]; $B[$j] = $A[$i + 2]; $O[$j] = $A[$i + 3] -gt 8
  } }
  return @{ W = $aw; H = $ah; R = $R; G = $G; B = $B; O = $O; Scale = $s; Uniform = [int]$pct }
}

# How warm a pixel's HUE is: +1 orange-yellow, -1 blue. Saturation does not count (a near-white
# highlight is as warm as its hue), but a grey (saturation under 0.12) has no hue: $null.
function Warmth([int]$r, [int]$g, [int]$b) {
  $mx = [Math]::Max($r, [Math]::Max($g, $b)); $mn = [Math]::Min($r, [Math]::Min($g, $b))
  if ($mx -eq 0 -or ($mx - $mn) / [double]$mx -lt 0.12) { return $null }
  $c = [double]($mx - $mn)
  $hue = if ($mx -eq $r) { 60 * ((($g - $b) / $c) % 6) } elseif ($mx -eq $g) { 60 * ((($b - $r) / $c) + 2) } else { 60 * ((($r - $g) / $c) + 4) }
  return [Math]::Cos(($hue - 45) * [Math]::PI / 180)
}

function Measure-Art($art) {
  $w = $art.W; $h = $art.H; $R = $art.R; $G = $art.G; $B = $art.B; $O = $art.O; $n = $w * $h
  $L = New-Object double[] $n
  for ($i = 0; $i -lt $n; $i++) { $L[$i] = 0.299 * $R[$i] + 0.587 * $G[$i] + 0.114 * $B[$i] }
  $op = { param($x, $y) $x -ge 0 -and $y -ge 0 -and $x -lt $w -and $y -lt $h -and $O[$y * $w + $x] }

  # rim, depth (steps from the outside; the rim is 1), bounding box, colours
  $depth = New-Object int[] $n; $queue = New-Object System.Collections.Generic.Queue[int]
  $colours = @{}; $count = 0; $x0 = $w; $y0 = $h; $x1 = -1; $y1 = -1
  for ($y = 0; $y -lt $h; $y++) { for ($x = 0; $x -lt $w; $x++) {
    $i = $y * $w + $x; if (-not $O[$i]) { continue }
    $count++; $colours["$($R[$i]),$($G[$i]),$($B[$i])"] = 1
    if ($x -lt $x0) { $x0 = $x }; if ($y -lt $y0) { $y0 = $y }; if ($x -gt $x1) { $x1 = $x }; if ($y -gt $y1) { $y1 = $y }
    if (-not ((& $op ($x - 1) $y) -and (& $op ($x + 1) $y) -and (& $op $x ($y - 1)) -and (& $op $x ($y + 1)))) { $depth[$i] = 1; $queue.Enqueue($i) }
  } }
  while ($queue.Count -gt 0) {
    $i = $queue.Dequeue(); $x = $i % $w; $y = [Math]::Floor($i / $w)
    foreach ($d in @(@(1, 0), @(-1, 0), @(0, 1), @(0, -1))) {
      $xx = $x + $d[0]; $yy = $y + $d[1]
      if ((& $op $xx $yy) -and $depth[$yy * $w + $xx] -eq 0) { $depth[$yy * $w + $xx] = $depth[$i] + 1; $queue.Enqueue($yy * $w + $xx) }
    }
  }
  $res = @{ Count = $count; Colours = $colours.Count; BoxW = [Math]::Max(0, $x1 - $x0 + 1); BoxH = [Math]::Max(0, $y1 - $y0 + 1)
            Specks = 0; Noise = $null; RimDark = $null; Light = $null; Pillow = $null; Hue = $null; Contrast = $null }
  if ($count -eq 0) { return $res }

  # value contrast: the spread of brightness over every drawn pixel, 5th to 95th percentile
  $allL = @(for ($i = 0; $i -lt $n; $i++) { if ($O[$i]) { $L[$i] } }) | Sort-Object
  $res.Contrast = ($allL[[int](($allL.Count - 1) * 0.95)] - $allL[[int](($allL.Count - 1) * 0.05)]) / 255.0

  $inside = New-Object System.Collections.Generic.List[int]; $rim = New-Object System.Collections.Generic.List[int]
  for ($i = 0; $i -lt $n; $i++) { if ($O[$i]) { if ($depth[$i] -eq 1) { $rim.Add($i) } else { $inside.Add($i) } } }

  # specks and noise
  $noise = 0
  for ($y = 0; $y -lt $h; $y++) { for ($x = 0; $x -lt $w; $x++) {
    $i = $y * $w + $x; if (-not $O[$i]) { continue }
    $neighbours = 0; $shared = $false
    for ($dy = -1; $dy -le 1; $dy++) { for ($dx = -1; $dx -le 1; $dx++) {
      if ($dx -eq 0 -and $dy -eq 0) { continue }
      if (& $op ($x + $dx) ($y + $dy)) {
        $neighbours++; $j = ($y + $dy) * $w + $x + $dx
        if ($R[$j] -eq $R[$i] -and $G[$j] -eq $G[$i] -and $B[$j] -eq $B[$i]) { $shared = $true }
      }
    } }
    if ($neighbours -eq 0) { $res.Specks++ }
    elseif ($depth[$i] -gt 1 -and -not $shared) { $noise++ }
  } }
  $res.Inside = $inside.Count
  if ($inside.Count -gt 0) { $res.Noise = $noise / [double]$inside.Count }

  # the rim against the inside's median brightness. Only the rim of a BODY counts: an edge pixel
  # with no inside pixel around it is a one-pixel line (a bowstring, a wire), which has no inside
  # to be darker than.
  if ($inside.Count -gt 0) {
    $sorted = @($inside | ForEach-Object { $L[$_] } | Sort-Object); $median = $sorted[[int]($sorted.Count / 2)]
    $bodyRim = @($rim | Where-Object {
      $x = $_ % $w; $y = [Math]::Floor($_ / $w); $hasInside = $false
      for ($dy = -1; $dy -le 1 -and -not $hasInside; $dy++) { for ($dx = -1; $dx -le 1; $dx++) {
        if ((& $op ($x + $dx) ($y + $dy)) -and $depth[($y + $dy) * $w + $x + $dx] -gt 1) { $hasInside = $true; break }
      } }
      $hasInside
    })
    if ($bodyRim.Count -gt 0) { $res.RimDark = @($bodyRim | Where-Object { $L[$_] -lt $median }).Count / [double]$bodyRim.Count }
  }

  # the light: brighter toward top-left (+) or bottom-right (-), between inside pixels only
  $dirSum = 0; $dirN = 0; $pilSum = 0; $pilN = 0
  foreach ($i in $inside) {
    $x = $i % $w; $y = [Math]::Floor($i / $w)
    foreach ($d in @(@(1, 0), @(0, 1), @(1, 1))) {
      $xx = $x + $d[0]; $yy = $y + $d[1]
      if (-not (& $op $xx $yy)) { continue }; $j = $yy * $w + $xx; if ($depth[$j] -le 1) { continue }
      $diff = $L[$i] - $L[$j]
      if ([Math]::Abs($diff) -ge 4) { $dirSum += [Math]::Sign($diff); $dirN++ }
      if ($d[0] + $d[1] -eq 1 -and $depth[$i] -ne $depth[$j] -and [Math]::Abs($diff) -ge 4) {
        $deeperBrighter = if ($depth[$i] -gt $depth[$j]) { $diff -gt 0 } else { $diff -lt 0 }
        $pilSum += $(if ($deeperBrighter) { 1 } else { -1 }); $pilN++
      }
    }
  }
  if ($dirN -ge 6) { $res.Light = $dirSum / [double]$dirN }
  if ($pilN -ge 6) { $res.Pillow = $pilSum / [double]$pilN }

  # the hue shift: highlights (top fifth by brightness) warmer than shadows (bottom fifth)?
  if ($inside.Count -ge 10) {
    $byL = @($inside | Sort-Object { $L[$_] }); $k = [Math]::Max(1, [int]($byL.Count / 5))
    $lo = @(); $hi = @()
    # (not $a/$b: PowerShell names ignore case, and $b IS the blue channel $B)
    for ($t = 0; $t -lt $k; $t++) {
      $dk = $byL[$t]; $lt = $byL[$byL.Count - 1 - $t]
      $wd = Warmth $R[$dk] $G[$dk] $B[$dk]; if ($null -ne $wd) { $lo += $wd }
      $wl = Warmth $R[$lt] $G[$lt] $B[$lt]; if ($null -ne $wl) { $hi += $wl }
    }
    if ($lo.Count -gt 0 -and $hi.Count -gt 0) { $res.Hue = ($hi | Measure-Object -Average).Average - ($lo | Measure-Object -Average).Average }
  }
  return $res
}

# ---------- what the numbers mean ----------
function Get-Warnings($m, $art, $ref) {
  $out = @()   # local; the script's -Out is untouched
  if ($art.Scale -ne 2) { $out += "NO esta a 2x2 ($($art.Uniform)% de bloques uniformes): regenerarlo desde tools/" }
  if ($m.Specks -gt 0) { $out += "$($m.Specks) pixel(es) suelto(s) flotando" }
  # noise is only judged on a real inside: a thin staff has a handful of inside pixels, and a
  # light gradient along it makes every one of them "alone" (vanilla's Magic Missile reads 62%)
  if ($null -ne $m.Noise -and $m.Inside -ge $NoiseMinInside -and $m.Noise -gt $NoiseWarn) { $out += ("ruido: {0:P0} del interior son pixeles sin vecino de su color" -f $m.Noise) }
  if ($null -ne $m.RimDark -and $m.RimDark -lt $RimDarkWarn) { $out += ("contorno claro: solo {0:P0} del borde es mas oscuro que el interior" -f $m.RimDark) }
  if ($null -ne $m.Pillow -and $m.Pillow -gt $PillowWarn -and ($null -eq $m.Light -or $m.Light -lt $PillowDir)) { $out += "sombreado de almohada: claro al centro y oscuro alrededor, sin direccion de luz" }
  elseif ($null -ne $m.Light -and $m.Light -lt $LightWarn) { $out += "la luz viene de abajo/derecha; la regla es arriba-izquierda" }
  if ($null -ne $m.Contrast -and $m.Count -gt 20) {
    if ($ref -and $null -ne $ref.M.Contrast -and $m.Contrast -lt 0.75 * $ref.M.Contrast) { $out += ("poco contraste: {0:N2} contra {1:N2} del vanilla (faltan brillos o sombras)" -f $m.Contrast, $ref.M.Contrast) }
    elseif (-not $ref -and $m.Contrast -lt $ContrastWarn) { $out += ("poco contraste: {0:N2} (vanilla va de 0.37 a 0.86); faltan brillos o sombras" -f $m.Contrast) }
  }
  if ($ref) {
    if ($m.Colours -gt 2 * $ref.M.Colours + 4) { $out += "demasiados colores: $($m.Colours) contra $($ref.M.Colours) del vanilla" }
    $mine = [Math]::Max($m.BoxW, $m.BoxH); $theirs = [Math]::Max($ref.M.BoxW, $ref.M.BoxH)
    if ($theirs -gt 0) { $ratio = $mine / [double]$theirs; if ($ratio -lt 0.75 -or $ratio -gt 1.35) { $out += ("tamano: {0:P0} del vanilla ({1}x{2} contra {3}x{4} de arte)" -f $ratio, $m.BoxW, $m.BoxH, $ref.M.BoxW, $ref.M.BoxH) } }
  }
  elseif ($m.Colours -gt $ColourMax) { $out += "demasiados colores: $($m.Colours)" }
  if ($m.Count -gt 40 -and $m.Colours -lt 5) { $out += "muy pocos colores ($($m.Colours)): se vera plano" }
  return , $out
}

function Fmt($v, $f) { if ($null -eq $v) { '  - ' } else { $f -f $v } }
function Line($e) {
  $m = $e.M; $a = $e.Art
  $tag = if ($e.Vanilla) { '[vanilla] ' } else { '' }
  "{0}{1}  {2}x{3} textura, {4}x{5} de arte dibujado, {6} colores" -f $tag, $e.Name, $e.Img.W, $e.Img.H, $m.BoxW, $m.BoxH, $m.Colours
  "    sueltos {0}  ruido {1}  contorno oscuro {2}  contraste {3}  luz {4}  almohada {5}  tono {6}" -f $m.Specks, (Fmt $m.Noise '{0:P0}'), (Fmt $m.RimDark '{0:P0}'), (Fmt $m.Contrast '{0:N2}'), (Fmt $m.Light '{0:+0.00;-0.00}'), (Fmt $m.Pillow '{0:+0.00;-0.00}'), (Fmt $m.Hue '{0:+0.00;-0.00}')
}

# ---------- vanilla ----------
$entries = New-Object System.Collections.Generic.List[object]
$vanillaEntries = @()
if ($Vanilla.Count -gt 0) {
  if (-not (Test-Path $TerrariaImages)) { throw "Terraria images not found at $TerrariaImages; set TERRARIA_IMAGES." }
  $Vanilla = @($Vanilla | ForEach-Object { $_ -split ',' } | Where-Object { $_ -ne '' })
  # label -> texture name. An item by its ItemID name or number; any other texture by its file
  # name (Projectile_841, NPC_4, Buff_1: the whips' segments, the bosses' frames, the buff icons).
  $tex = [ordered]@{}
  $names = @($Vanilla | Where-Object { $_ -notmatch '^\d+$' -and $_ -notmatch '^[A-Za-z]+_\d+$' })
  foreach ($v in $Vanilla) {
    if ($v -match '^\d+$') { $tex["Item_$v ($v)"] = "Item_$v" }
    elseif ($v -match '^[A-Za-z]+_\d+$') { $tex[$v] = $v }
  }
  if ($names.Count -gt 0) {
    foreach ($line in (Invoke-Xnbdump (@('--itemid') + $names))) {
      if ("$line" -match '^(\w+) (\d+)$') { $tex["$($matches[1]) ($($matches[2]))"] = "Item_$($matches[2])" }
      elseif ("$line" -match '^(\w+) \?$') { throw "No vanilla item is called '$($matches[1])' (use its ItemID name, e.g. FlintlockPistol, or a texture name like Projectile_841)." }
    }
  }
  $work = Join-Path $env:TEMP 'eternia_vanilla'; New-Item -ItemType Directory -Force $work | Out-Null
  $toDecode = @()
  foreach ($t in $tex.Values) {
    $src = Join-Path $TerrariaImages "$t.xnb"
    if (-not (Test-Path $src)) { throw "No texture $src" }
    if (-not (Test-Path (Join-Path $work "$t.rgba"))) { Copy-Item $src (Join-Path $work "$t.xnb") -Force; $toDecode += (Join-Path $work "$t.xnb") }
  }
  if ($toDecode.Count -gt 0) { Invoke-Xnbdump $toDecode | Out-Null }
  foreach ($k in $tex.Keys) {
    $img = Read-Rgba (Join-Path $work $tex[$k])
    $art = To-Art $img
    $vanillaEntries += @{ Name = $k; Img = $img; Art = $art; M = (Measure-Art $art); Vanilla = $true; Warn = @() }
  }
}
$ref = if ($vanillaEntries.Count -gt 0) { $vanillaEntries[0] } else { $null }

# ---------- ours ----------
$files = foreach ($p in $Path) {
  $full = if ([System.IO.Path]::IsPathRooted($p)) { $p } else { Join-Path (Get-Location) $p }
  if (Test-Path $full -PathType Container) { Get-ChildItem $full -Filter *.png -Recurse | Sort-Object FullName | ForEach-Object FullName }
  elseif (Test-Path $full) { (Resolve-Path $full).Path }
  else { throw "Not found: $p" }
}
foreach ($f in $files) {
  $img = Read-Png $f; $art = To-Art $img; $m = Measure-Art $art
  $entries.Add(@{ Name = [System.IO.Path]::GetFileName($f); Img = $img; Art = $art; M = $m; Vanilla = $false; Warn = (Get-Warnings $m $art $ref) })
}

# ---------- the report ----------
$flagged = 0
foreach ($e in $entries) {
  Line $e
  if ($e.Warn.Count -eq 0) { "    OK" } else { $flagged++; foreach ($w in $e.Warn) { "    AVISO: $w" } }
}
if ($vanillaEntries.Count -gt 0) {
  ""; "Referencia (mismas medidas sobre vanilla):"
  foreach ($e in $vanillaEntries) { Line $e }
}

# ---------- the sheet: 1x and zoomed, ours first, vanilla after ----------
function To-Bitmap($img) {
  $bmp = New-Object System.Drawing.Bitmap $img.W, $img.H, ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
  $rect = New-Object System.Drawing.Rectangle 0, 0, $img.W, $img.H
  $bd = $bmp.LockBits($rect, [System.Drawing.Imaging.ImageLockMode]::WriteOnly, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
  $raw = New-Object byte[] ($bd.Stride * $img.H)
  for ($y = 0; $y -lt $img.H; $y++) { for ($x = 0; $x -lt $img.W; $x++) {
    $s = ($y * $img.W + $x) * 4; $d = $y * $bd.Stride + $x * 4
    $raw[$d] = $img.A[$s + 2]; $raw[$d + 1] = $img.A[$s + 1]; $raw[$d + 2] = $img.A[$s]; $raw[$d + 3] = $img.A[$s + 3]
  } }
  [System.Runtime.InteropServices.Marshal]::Copy($raw, 0, $bd.Scan0, $raw.Length); $bmp.UnlockBits($bd)
  return $bmp
}
$all = @($entries.ToArray()) + @($vanillaEntries)
$labelW = 330; $maxW = ($all | ForEach-Object { $_.Img.W } | Measure-Object -Maximum).Maximum
$rows = foreach ($e in $all) { $z = [Math]::Max(1, [Math]::Min($Zoom, [int][Math]::Floor(480 / [Math]::Max(1, $e.Img.H)))); @{ E = $e; Z = $z; H = [Math]::Max(44, $e.Img.H * $z) + 10 } }
$zoomW = ($rows | ForEach-Object { $_.E.Img.W * $_.Z } | Measure-Object -Maximum).Maximum
$sheetW = $labelW + $maxW + 24 + $zoomW + 16; $sheetH = ($rows | ForEach-Object { $_.H } | Measure-Object -Sum).Sum + 8
$sheet = New-Object System.Drawing.Bitmap ([int]$sheetW), ([int]$sheetH)
$gr = [System.Drawing.Graphics]::FromImage($sheet)
$gr.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::NearestNeighbor
$gr.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::Half
$gr.Clear([System.Drawing.Color]::FromArgb(255, 58, 62, 96))
$font = New-Object System.Drawing.Font 'Arial', 9
$gold = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 240, 200, 110))
$red = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 255, 130, 120))
$y = 4
foreach ($r in $rows) {
  $e = $r.E; $bmp = To-Bitmap $e.Img
  $brush = if ($e.Vanilla) { $gold } else { [System.Drawing.Brushes]::White }
  $gr.DrawString(("{0}{1}" -f $(if ($e.Vanilla) { 'vanilla: ' } else { '' }), $e.Name), $font, $brush, 6, $y)
  $gr.DrawString(("{0}x{1} de arte, {2} colores, x{3}" -f $e.M.BoxW, $e.M.BoxH, $e.M.Colours, $r.Z), $font, [System.Drawing.Brushes]::Gainsboro, 6, $y + 14)
  if ($e.Warn.Count -gt 0) { $gr.DrawString("$($e.Warn.Count) aviso(s)", $font, $red, 6, $y + 28) }
  $gr.DrawImage($bmp, (New-Object System.Drawing.Rectangle ($labelW), ($y + 2), $e.Img.W, $e.Img.H))
  $gr.DrawImage($bmp, (New-Object System.Drawing.Rectangle ($labelW + $maxW + 24), ($y + 2), ($e.Img.W * $r.Z), ($e.Img.H * $r.Z)))
  $bmp.Dispose(); $y += $r.H
}
$gr.Dispose()
$outDir = Split-Path -Parent $Out; if ($outDir) { New-Item -ItemType Directory -Force $outDir | Out-Null }
$sheet.Save($Out, [System.Drawing.Imaging.ImageFormat]::Png); $sheet.Dispose()
""
"{0} sprite(s), {1} con avisos. Hoja: {2}" -f $entries.Count, $flagged, $Out

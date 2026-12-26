$ErrorActionPreference = "Stop"

# The six soul-metal ores used to borrow vanilla art at all three levels -- the block in the
# world, the mineral that drops, the bar it smelts into -- so Soulstone looked exactly like
# Cobalt. They now have their own.
#
# A DECLARED TEXTURE PATH WITH NO FILE MAKES THE MOD FAIL TO LOAD, so that is the first thing
# checked here. The second is the one that actually went wrong while drawing them: all six ores
# share one grey stone, and the first pass drew the dropped mineral as mostly rock with a
# two-pixel glint of metal -- which made all six drops look like the same pebble in a hotbar.

Add-Type -AssemblyName System.Drawing

$repoRoot = Split-Path -Parent $PSScriptRoot

$ores = @("Soulstone", "Animite", "Revenite", "Wraithite", "Nullsteel", "Aetherium")

function Read-Bitmap($path) {
    # Image.FromFile keeps a lock on the file; copy into a Bitmap and drop the original.
    $src = [System.Drawing.Image]::FromFile($path)
    try { return New-Object System.Drawing.Bitmap $src } finally { $src.Dispose() }
}

# --- Every declared path has a file, and every sheet is the right shape ------

$expected = @{}
foreach ($ore in $ores) {
    $expected["Content\Tiles\Ores\${ore}OreTile.cs"]      = "Content\Tiles\Ores\${ore}OreTile.png"
    $expected["Content\Items\Placeable\${ore}Ore.cs"]     = "Content\Items\Placeable\${ore}Ore.png"
    $expected["Content\Items\Materials\${ore}Bar.cs"]     = "Content\Items\Materials\${ore}Bar.png"
}

foreach ($source in $expected.Keys) {
    $srcPath = Join-Path $repoRoot $source
    if (-not (Test-Path $srcPath)) { throw "Missing expected file: $source" }

    $text = Get-Content -Raw $srcPath

    if ($text -match 'Terraria/Images') {
        throw "$source still borrows vanilla art; it should point at Eternia's own sprite."
    }

    $png = $expected[$source]
    $rel = ($png -replace '\\', '/') -replace '\.png$', ''
    if ($text -notmatch [regex]::Escape("ETERNIA/$rel")) {
        throw "$source should declare Texture ""ETERNIA/$rel""."
    }

    $pngPath = Join-Path $repoRoot $png
    if (-not (Test-Path $pngPath)) {
        throw "Declared texture has no file: $png -- the mod would fail to load."
    }
}

# --- Tile sheets: the full standard solid-tile grid --------------------------

foreach ($ore in $ores) {
    $bmp = Read-Bitmap (Join-Path $repoRoot "Content\Tiles\Ores\${ore}OreTile.png")
    $w = $bmp.Width; $h = $bmp.Height
    $bmp.Dispose()

    # 16 columns x 15 rows of 18px cells. Anything smaller and the engine can ask for a
    # frame that is not in the sheet.
    if ($w -ne 288 -or $h -ne 270) {
        throw "${ore}OreTile.png is ${w}x${h}; a solid tile sheet must be 288x270 (16x15 cells of 18px)."
    }
}

# --- Item icons: no clipping, and the six must be tellable apart -------------

$means = @{}

foreach ($ore in $ores) {
    foreach ($kind in @("Items\Placeable\${ore}Ore", "Items\Materials\${ore}Bar")) {
        $bmp = Read-Bitmap (Join-Path $repoRoot "Content\$kind.png")
        try {
            $w = $bmp.Width; $h = $bmp.Height
            for ($x = 0; $x -lt $w; $x++) {
                if ($bmp.GetPixel($x, 0).A -ge 8 -or $bmp.GetPixel($x, $h - 1).A -ge 8) {
                    throw "$kind.png touches the canvas edge; it has been cropped."
                }
            }
            for ($y = 0; $y -lt $h; $y++) {
                if ($bmp.GetPixel(0, $y).A -ge 8 -or $bmp.GetPixel($w - 1, $y).A -ge 8) {
                    throw "$kind.png touches the canvas edge; it has been cropped."
                }
            }

            if ($kind -like "*Placeable*") {
                # Keep the lit pixels of each drop. The shared rock is filtered out further
                # down; averaging everything, or averaging before removing the rock, both let
                # six grey pebbles pass -- an earlier version of this test did exactly that.
                $lit = New-Object System.Collections.ArrayList
                for ($y = 0; $y -lt $h; $y++) {
                    for ($x = 0; $x -lt $w; $x++) {
                        $c = $bmp.GetPixel($x, $y)
                        if ($c.A -lt 8) { continue }
                        if ((0.299 * $c.R + 0.587 * $c.G + 0.114 * $c.B) -lt 100) { continue }
                        [void]$lit.Add(@($c.R, $c.G, $c.B))
                    }
                }
                if ($lit.Count -lt 20) { throw "${ore}Ore.png has almost no lit pixels; the metal is not showing." }
                $means[$ore] = $lit
            }
        } finally {
            $bmp.Dispose()
        }
    }
}

# The rock is identical in all six drops, so any lit tone present in EVERY ore is rock,
# not metal. Removing those first is the whole point: with the rock left in, six ores
# that had collapsed to grey pebbles still averaged far enough apart to pass.
$tones = @{}
foreach ($ore in $ores) {
    $h = @{}
    foreach ($p in $means[$ore]) { $h[("{0},{1},{2}" -f $p[0], $p[1], $p[2])] = 1 }
    $tones[$ore] = $h
}
$sharedRock = @{}
foreach ($k in $tones[$ores[0]].Keys) {
    $inAll = $true
    foreach ($ore in $ores) { if (-not $tones[$ore].ContainsKey($k)) { $inAll = $false; break } }
    if ($inAll) { $sharedRock[$k] = 1 }
}

$metal = @{}
foreach ($ore in $ores) {
    $r = 0.0; $g = 0.0; $b = 0.0; $n = 0
    foreach ($p in $means[$ore]) {
        if ($sharedRock.ContainsKey(("{0},{1},{2}" -f $p[0], $p[1], $p[2]))) { continue }
        $r += $p[0]; $g += $p[1]; $b += $p[2]; $n++
    }
    if ($n -lt 20) {
        throw "${ore}Ore.png is almost entirely shared rock; its own metal is not showing on the drop."
    }
    # Parenthesised on purpose: in PowerShell the comma binds tighter than the division,
    # so @($r / $n, $g / $n, ...) parses as $r / ($n, $g) / ... and throws.
    $metal[$ore] = @(($r / $n), ($g / $n), ($b / $n))
}

# Measured, not guessed: the closest pair is Revenite and Soulstone -- muted green against
# grey -- at 41. The broken versions of this art sat between 12 and 31, so 32 separates a
# real palette from a collapsed one while leaving room for ordinary tuning.
$MIN_DISTANCE = 32
foreach ($a in $ores) {
    foreach ($b in $ores) {
        if ($a -ge $b) { continue }
        $d = [Math]::Sqrt(
            [Math]::Pow($metal[$a][0] - $metal[$b][0], 2) +
            [Math]::Pow($metal[$a][1] - $metal[$b][1], 2) +
            [Math]::Pow($metal[$a][2] - $metal[$b][2], 2))
        if ($d -lt $MIN_DISTANCE) {
            throw "$a and $b ore drops are only $([int]$d) apart once the shared rock is removed; under $MIN_DISTANCE they read as the same pebble in a hotbar."
        }
    }
}

# Terraria's pixel scale is 2x2 (decision-log, 2026-09-11): every art pixel is a 2x2 block, in
# the tile frames too (vanilla Tiles_0 measured 100 % uniform). tools/gen_ores.js writes all
# three levels that way; the frames sit on an 18 px pitch, so blocks are checked per frame.
foreach ($ore in $ores) {
    foreach ($kind in @("Items\Placeable\${ore}Ore", "Items\Materials\${ore}Bar")) {
        $bmp = Read-Bitmap (Join-Path $repoRoot "Content\$kind.png")
        try {
            if ($bmp.Width % 2 -ne 0 -or $bmp.Height % 2 -ne 0) { throw "$kind.png is $($bmp.Width)x$($bmp.Height): not an even size, cannot be 2x2 blocks." }
            for ($y = 0; $y -lt $bmp.Height; $y += 2) { for ($x = 0; $x -lt $bmp.Width; $x += 2) {
                $a = $bmp.GetPixel($x, $y); $b2 = $bmp.GetPixel($x + 1, $y); $c2 = $bmp.GetPixel($x, $y + 1); $d2 = $bmp.GetPixel($x + 1, $y + 1)
                if ($a.A -eq 0 -and $b2.A -eq 0 -and $c2.A -eq 0 -and $d2.A -eq 0) { continue }
                if ($a.ToArgb() -ne $b2.ToArgb() -or $a.ToArgb() -ne $c2.ToArgb() -or $a.ToArgb() -ne $d2.ToArgb()) { throw "$kind.png is not 2x2-pure at ($x,$y)." }
            } }
        } finally { $bmp.Dispose() }
    }
}

# --- The frames say what surrounds them (D-082, 2026-12-25) ------------------
# Until now every frame was one whole square, on the belief that vanilla's edges follow no rule. They
# do: tools/ore-frames.js holds, for each cell, the neighbours the real WorldGen.TileFrame picks it
# for. So a hole is right on an open side and wrong anywhere else, which is what is checked: where a
# block touches its own ore or dirt the border is solid (or a vein would show the wall through it),
# and where it does not, the first pixel from the outside is the dark contour.
$cells = @()
foreach ($line in (Get-Content (Join-Path $repoRoot "tools\ore-frames.js"))) {
    if ($line -match '^\s*\["') { $cells += , @([regex]::Matches($line, '"([^"]+)"') | ForEach-Object { $_.Groups[1].Value }) }
}
if ($cells.Count -ne 15 -or $cells[0].Count -ne 16) { throw "tools/ore-frames.js should hold 15 rows of 16 cells." }

foreach ($ore in $ores) {
    $bmp = Read-Bitmap (Join-Path $repoRoot "Content\Tiles\Ores\${ore}OreTile.png")
    try {
        for ($row = 0; $row -lt 15; $row++) { for ($col = 0; $col -lt 16; $col++) {
            $art = New-Object 'object[,]' 8,8
            for ($y = 0; $y -lt 8; $y++) { for ($x = 0; $x -lt 8; $x++) {
                $px = $col * 18 + $x * 2; $py = $row * 18 + $y * 2
                $a = $bmp.GetPixel($px, $py)
                foreach ($o in @(@(1,0),@(0,1),@(1,1))) {
                    if ($bmp.GetPixel($px + $o[0], $py + $o[1]).ToArgb() -ne $a.ToArgb()) { throw "${ore}OreTile.png frame ($col,$row) is not 2x2-pure at ($x,$y)." }
                }
                $art[$x,$y] = $a
            } }
            $spec = $cells[$row][$col]
            if ($spec -eq "----") { continue }
            for ($k = 0; $k -lt 4; $k++) { for ($p = 2; $p -lt 6; $p++) {
                $first = $null
                for ($d = 0; $d -lt 3 -and $null -eq $first; $d++) {
                    $q = switch ($k) { 0 { $art[$p,$d] } 1 { $art[(7-$d),$p] } 2 { $art[$p,(7-$d)] } 3 { $art[$d,$p] } }
                    if ($q.A -gt 0) { $first = $q; $at = $d }
                }
                if ($spec[$k] -ne '.') {
                    if ($null -eq $first -or $at -gt 0) { throw "${ore}OreTile.png frame ($col,$row) has a hole on a side that touches its own ore or dirt." }
                } elseif ($null -eq $first -or ($first.R + $first.G + $first.B) -gt 150) {
                    throw "${ore}OreTile.png frame ($col,$row) should show its dark contour on its open side."
                }
            } }
        } }
    } finally { $bmp.Dispose() }
}

Write-Host "Ore sprite source smoke test passed (6 ores: tile sheets 288x270, drops and bars unclipped, distinguishable and 2x2)."

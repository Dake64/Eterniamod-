$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Drawing

# tools/gen_particles.ps1 -- the sprites of Eternia's particle library (Content\Particles), at
# the mod's 2x2 pixel scale: drawn on an art grid, every art pixel written as one 2x2 block, in
# white so a particle tints them with its own colour.
#
#   Glow   12x12 art (24x24): a soft light in four steps of alpha -- a flash, a halo.
#   Smoke  10x10 art (20x20): a round puff with a ragged edge -- smoke, dust, steam.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_particles.ps1

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)
$outDir = Join-Path $repoRoot "Content\Particles"
New-Item -ItemType Directory -Force $outDir | Out-Null

# One sprite: $alphaAt gives the alpha (0-255) of the art pixel at (x, y).
function Save-Art([string] $name, [int] $w, [int] $h, [scriptblock] $alphaAt) {
    $bmp = New-Object System.Drawing.Bitmap ($w * 2), ($h * 2), ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    for ($y = 0; $y -lt $h; $y++) {
        for ($x = 0; $x -lt $w; $x++) {
            $a = [int](& $alphaAt $x $y)
            if ($a -le 0) { continue }
            $c = [System.Drawing.Color]::FromArgb([Math]::Min(255, $a), 255, 255, 255)
            $bmp.SetPixel($x * 2, $y * 2, $c); $bmp.SetPixel($x * 2 + 1, $y * 2, $c)
            $bmp.SetPixel($x * 2, $y * 2 + 1, $c); $bmp.SetPixel($x * 2 + 1, $y * 2 + 1, $c)
        }
    }
    $bmp.Save((Join-Path $outDir "$name.png"), [System.Drawing.Imaging.ImageFormat]::Png)
    $bmp.Dispose()
    Write-Host ("  {0}.png ({1}x{2})" -f $name, ($w * 2), ($h * 2))
}

# Glow: rings of alpha around the centre, bright core to a faint rim.
Save-Art 'Glow' 12 12 {
    param($x, $y)
    $d = [Math]::Sqrt([Math]::Pow($x - 5.5, 2) + [Math]::Pow($y - 5.5, 2))
    if ($d -lt 1.6) { 255 } elseif ($d -lt 3.0) { 170 } elseif ($d -lt 4.4) { 95 } elseif ($d -lt 5.8) { 40 } else { 0 }
}

# Smoke: a dense core, a thinner body, and an edge that frays by a fixed pattern (the same puff
# every time the script runs).
Save-Art 'Smoke' 10 10 {
    param($x, $y)
    $d = [Math]::Sqrt([Math]::Pow($x - 4.5, 2) + [Math]::Pow($y - 4.5, 2))
    $edge = 3.6 + 0.7 * ((($x * 7 + $y * 13) % 5) / 4.0)
    if ($d -lt 2.2) { 235 } elseif ($d -lt $edge) { 170 } else { 0 }
}

$ErrorActionPreference = "Stop"

# Terraria's pixel scale is 2x2: every vanilla texture measured off the game's own XNBs is
# 100 % uniform 2x2 blocks (docs/decision-log.md, "La escala de pixel de Terraria es 2x2").
# On 2026-09-11/12 the last of the mod's art was brought to that scale -- armour, swords,
# summons, whips, bolts, buffs, slashes, bosses, ores, and the ~260 item icons -- so from here
# on the rule is global: EVERY PNG under Content is 2x2-pure. A 1x sprite next to the 2x
# player reads as a high-resolution render pasted on a low-resolution game.
#
# Uniform means: even dimensions, and every even-aligned 2x2 block is a single ARGB value.
# Fully transparent blocks are skipped. Read through LockBits: 570+ files, some 288x270.

Add-Type -AssemblyName System.Drawing
$repoRoot = Split-Path -Parent $PSScriptRoot
$content = Join-Path $repoRoot "Content"

$files = Get-ChildItem $content -Recurse -Filter *.png
if ($files.Count -lt 500) { throw "Expected 500+ PNGs under Content; found $($files.Count)." }

$bad = @()
foreach ($f in $files) {
    $img = [System.Drawing.Image]::FromFile($f.FullName); $bmp = New-Object System.Drawing.Bitmap $img; $img.Dispose()
    try {
        $w = $bmp.Width; $h = $bmp.Height
        if ($w % 2 -ne 0 -or $h % 2 -ne 0) { $bad += "$($f.FullName.Substring($repoRoot.Length + 1)) is ${w}x${h} (odd size)"; continue }
        $rect = New-Object System.Drawing.Rectangle 0, 0, $w, $h
        $data = $bmp.LockBits($rect, [System.Drawing.Imaging.ImageLockMode]::ReadOnly, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
        try {
            $stride = $data.Stride
            $bytes = New-Object byte[] ($stride * $h)
            [System.Runtime.InteropServices.Marshal]::Copy($data.Scan0, $bytes, 0, $bytes.Length)
            $px = [System.BitConverter]::ToInt32
            for ($y = 0; $y -lt $h; $y += 2) {
                $row0 = $y * $stride; $row1 = $row0 + $stride
                for ($x = 0; $x -lt $w; $x += 2) {
                    $i0 = $row0 + $x * 4; $i1 = $i0 + 4; $i2 = $row1 + $x * 4; $i3 = $i2 + 4
                    if ($bytes[$i0 + 3] -eq 0 -and $bytes[$i1 + 3] -eq 0 -and $bytes[$i2 + 3] -eq 0 -and $bytes[$i3 + 3] -eq 0) { continue }
                    $a = [System.BitConverter]::ToInt32($bytes, $i0)
                    if ($a -ne [System.BitConverter]::ToInt32($bytes, $i1) -or $a -ne [System.BitConverter]::ToInt32($bytes, $i2) -or $a -ne [System.BitConverter]::ToInt32($bytes, $i3)) {
                        $bad += "$($f.FullName.Substring($repoRoot.Length + 1)) at ($x,$y)"; $y = $h; break
                    }
                }
            }
        } finally { $bmp.UnlockBits($data) }
    } finally { $bmp.Dispose() }
}

if ($bad.Count -gt 0) {
    $shown = ($bad | Select-Object -First 10) -join "`n  "
    throw "$($bad.Count) PNG(s) under Content are not 2x2-pure -- art must be drawn at Terraria's pixel scale (see tools/*.ps1 generators):`n  $shown"
}

Write-Host "Pixel scale source smoke test passed ($($files.Count) PNGs, all 2x2 blocks)."

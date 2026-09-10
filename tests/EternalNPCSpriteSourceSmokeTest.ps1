$ErrorActionPreference = "Stop"

# The Eternal is the mod's only town NPC -- the keeper who hands out Souls, stocks gear for
# the Soul you carry, and tells you which subclass you are heading toward. His sheet and his
# map icon were both 80x80 squares of solid colour: tModLoader's own "MOD" placeholder.
#
# His sheet format is NOT a free choice. EternalNPC.cs sets
#
#     Main.npcFrameCount[NPC.type] = Main.npcFrameCount[NPCID.Guide]
#     AnimationType = NPCID.Guide
#
# so the sheet has to be the Guide's: 25 frames of 40x56, a 40x1400 strip. Get that wrong and
# nothing throws -- the game slices the strip at the wrong height and every frame is drawn cut
# in half. That is the main thing this test exists to catch.

Add-Type -AssemblyName System.Drawing

$repoRoot = Split-Path -Parent $PSScriptRoot
$npcDir = Join-Path $repoRoot "Content\NPCs"

function Read-Bitmap($path) {
    $src = [System.Drawing.Image]::FromFile($path)
    try { return New-Object System.Drawing.Bitmap $src } finally { $src.Dispose() }
}

# --- The source still asks for the Guide's layout ----------------------------

$src = Get-Content -Raw (Join-Path $npcDir "EternalNPC.cs")

if ($src -notmatch 'AnimationType\s*=\s*NPCID\.Guide') {
    throw "EternalNPC no longer animates as the Guide; the 40x1400 sheet below may be the wrong shape for it now."
}

# --- The sheet ---------------------------------------------------------------

$sheetPath = Join-Path $npcDir "EternalNPC.png"
if (-not (Test-Path $sheetPath)) { throw "Missing Content\NPCs\EternalNPC.png" }

$sheet = Read-Bitmap $sheetPath

try {
    if ($sheet.Width -ne 40 -or $sheet.Height -ne 1400) {
        throw "EternalNPC.png is $($sheet.Width)x$($sheet.Height); the Guide's layout is 40x1400 (25 frames of 40x56)."
    }

    $signatures = @{}
    $emptyFrames = @()

    for ($f = 0; $f -lt 25; $f++) {
        $filled = 0
        $sb = New-Object System.Text.StringBuilder

        for ($y = 0; $y -lt 56; $y++) {
            for ($x = 0; $x -lt 40; $x++) {
                $c = $sheet.GetPixel($x, $f * 56 + $y)
                if ($c.A -lt 8) { [void]$sb.Append('.'); continue }
                $filled++
                [void]$sb.Append([char](65 + (($c.R + $c.G * 3 + $c.B * 7) % 20)))
            }
        }

        # A solid rectangle is the placeholder, not a character.
        if ($filled -ge 40 * 56) {
            throw "EternalNPC.png frame $f is a solid filled rectangle -- that is the placeholder again."
        }

        if ($filled -lt 200) { $emptyFrames += $f }

        $key = $sb.ToString()
        if ($signatures.ContainsKey($key)) { $signatures[$key] += 1 }
        else { $signatures[$key] = 1 }
    }

    if ($emptyFrames.Count -gt 0) {
        throw "EternalNPC.png has near-empty frames ($($emptyFrames -join ', ')); the game will draw him as a gap while walking."
    }

    # He has to actually animate. Twenty-five copies of one pose is a still image in a strip.
    if ($signatures.Count -lt 6) {
        throw "EternalNPC.png has only $($signatures.Count) distinct frames out of 25; he does not animate."
    }
} finally {
    $sheet.Dispose()
}

# --- The map / housing icon ---------------------------------------------------

$headPath = Join-Path $npcDir "EternalNPC_Head.png"
if (-not (Test-Path $headPath)) { throw "Missing Content\NPCs\EternalNPC_Head.png" }

$head = Read-Bitmap $headPath
$headWidth = $head.Width

try {
    if ($head.Width -gt 40 -or $head.Height -gt 40) {
        throw "EternalNPC_Head.png is $($head.Width)x$($head.Height); a town NPC head icon is around 26px, not a full sprite."
    }

    $filled = 0
    for ($y = 0; $y -lt $head.Height; $y++) {
        for ($x = 0; $x -lt $head.Width; $x++) {
            if ($head.GetPixel($x, $y).A -ge 8) { $filled++ }
        }
    }

    if ($filled -ge $head.Width * $head.Height) {
        throw "EternalNPC_Head.png is a solid filled rectangle -- the placeholder again."
    }
} finally {
    $head.Dispose()
}

Write-Host "Eternal NPC sprite smoke test passed (sheet 40x1400, 25 frames, animated; icon ${headWidth}px)."

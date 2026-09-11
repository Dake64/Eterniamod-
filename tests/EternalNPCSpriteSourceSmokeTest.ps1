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

# THE FRAME COUNT MUST BE A NUMBER IN THIS FILE, and it must match the sheet.
#
# It used to read Main.npcFrameCount[NPCID.Guide], and that is what tore him apart while
# walking: the game slices the strip by whatever that holds, so if it is not 25 every frame is
# cut at the wrong height and you see the bottom of one drawing above the top of the next.
#
# Nothing throws when the two disagree. This test passed while he was visibly broken in game,
# because it only checked that the PNG was 40x1400 -- never that the CODE sliced it that way.
if ($src -notmatch 'Main\.npcFrameCount\[NPC\.type\]\s*=\s*(\d+)\s*;') {
    throw "EternalNPC does not declare a literal npcFrameCount. Inheriting one (from the Guide, say) silently slices the sheet at the wrong height."
}

$declaredFrames = [int]$Matches[1]

# The other two frame numbers must be literals too, and add up: 25 = 16 (stand, fall, 14
# walking) + 9 extra, of which the last 4 are the throw. Inherited from the Guide (26 frames)
# they put sitting on a walking frame.
if ($src -notmatch 'NPCID\.Sets\.ExtraFramesCount\[NPC\.type\]\s*=\s*(\d+)\s*;') { throw "EternalNPC does not declare a literal ExtraFramesCount." }
$extraFrames = [int]$Matches[1]
if ($src -notmatch 'NPCID\.Sets\.AttackFrameCount\[NPC\.type\]\s*=\s*(\d+)\s*;') { throw "EternalNPC does not declare a literal AttackFrameCount." }
$attackFrames = [int]$Matches[1]
if ($declaredFrames - $extraFrames -ne 16 -or $attackFrames -ne 4) {
    throw "EternalNPC declares $declaredFrames frames with $extraFrames extra and $attackFrames attack; the sheet is drawn for 16 + 9 with a 4-frame throw."
}

# AttackType 0 (throwing) needs something to throw, or the throw frames play over nothing.
if ($src -notmatch 'TownNPCAttackProj\(ref int projType' -or $src -notmatch 'projType = ProjectileID\.\w+') {
    throw "EternalNPC has a throwing AttackType but no TownNPCAttackProj projectile."
}

# --- The sheet ---------------------------------------------------------------

$sheetPath = Join-Path $npcDir "EternalNPC.png"
if (-not (Test-Path $sheetPath)) { throw "Missing Content\NPCs\EternalNPC.png" }

$sheet = Read-Bitmap $sheetPath

try {
    if ($sheet.Width -ne 40 -or $sheet.Height -ne 1400) {
        throw "EternalNPC.png is $($sheet.Width)x$($sheet.Height); the Guide's layout is 40x1400 (25 frames of 40x56)."
    }

    # The code and the sheet have to agree, which is the failure that actually happened.
    if ($declaredFrames * 56 -ne $sheet.Height) {
        throw "EternalNPC.cs declares $declaredFrames frames but the sheet is $($sheet.Height)px tall; the game would slice it at $([int]($sheet.Height / $declaredFrames))px and cut every frame in half."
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

    # The frame ROLES have to differ: standing, sitting, the wind-up and the release are four
    # different drawings, or sitting on a chair shows him standing.
    function FrameSig($f) { $sb = New-Object System.Text.StringBuilder; for ($y = 0; $y -lt 56; $y++) { for ($x = 0; $x -lt 40; $x++) { $c = $sheet.GetPixel($x, $f * 56 + $y); if ($c.A -lt 8) { [void]$sb.Append('.') } else { [void]$sb.Append([char](65 + (($c.R + $c.G * 3 + $c.B * 7) % 20))) } } }; return $sb.ToString() }
    $roles = @{ standing = (FrameSig 0); falling = (FrameSig 1); sitting = (FrameSig 16); windup = (FrameSig 22); release = (FrameSig 24) }
    $names = @($roles.Keys)
    for ($i = 0; $i -lt $names.Count; $i++) { for ($j = $i + 1; $j -lt $names.Count; $j++) {
        if ($roles[$names[$i]] -eq $roles[$names[$j]]) { throw "EternalNPC.png draws '$($names[$i])' and '$($names[$j])' identically; those frames have different jobs." }
    } }

    # Terraria's pixel scale (every vanilla NPC sheet is 100% 2x2 blocks), and vanilla NPC sheets
    # face LEFT: the lantern he carries in front -- the brightest pixels -- must sit in the left
    # half of the frame, or he walks backwards.
    $brightX = @()
    for ($y = 0; $y -lt 1400 - 1; $y += 2) { for ($x = 0; $x -lt 40 - 1; $x += 2) {
        $p = $sheet.GetPixel($x, $y); $q = $sheet.GetPixel($x + 1, $y); $r = $sheet.GetPixel($x, $y + 1); $s2 = $sheet.GetPixel($x + 1, $y + 1)
        if ($p.A -lt 8 -and $q.A -lt 8 -and $r.A -lt 8 -and $s2.A -lt 8) { continue }
        if ($q -ne $p -or $r -ne $p -or $s2 -ne $p) { throw "EternalNPC.png breaks the 2x2 pixel scale at ($x,$y); a 1x NPC beside a 2x player is the helmet problem again." }
        if ($p.A -gt 8 -and (0.299 * $p.R + 0.587 * $p.G + 0.114 * $p.B) -gt 225) { $brightX += $x }
    } }
    if ($brightX.Count -lt 20) { throw "EternalNPC.png has no bright pixels; the soul-light he carries is gone." }
    if (($brightX | Measure-Object -Average).Average -gt 20) { throw "EternalNPC.png carries its light on the right; vanilla NPC sheets face left, so in game he would walk backwards." }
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

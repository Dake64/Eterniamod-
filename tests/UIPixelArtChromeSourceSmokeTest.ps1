$ErrorActionPreference = "Stop"

# Every panel, tab, chip and bar in Eternia used to be a flat rectangle with a hairline
# border, which is what made the UI read as a web page dropped into Terraria rather than as
# part of it. The chrome now has the four things Terraria's own does:
#
#   thickness (2px, not 1)  ·  cut corners  ·  a bevel  ·  corner rivets
#
# These live in five shared helpers used from ~70 call sites, so it is cheap to lose: one
# edit that goes back to spriteBatch.Draw(pixel, rect, colour) reverts a whole screen and
# nothing fails. This test is what notices.

$repoRoot = Split-Path -Parent $PSScriptRoot
$path = Join-Path $repoRoot "Content\UI\EterniaUI.cs"

if (-not (Test-Path $path)) { throw "Missing Content\UI\EterniaUI.cs" }

$src = Get-Content -Raw $path

# --- The primitives exist ----------------------------------------------------

foreach ($primitive in @("FillChamfered", "DrawChamferedBorder", "Bevel", "Stud", "CornerStuds", "Scanlines",
                         "Diamond", "Filigree", "DrawInsetPlate")) {
    if ($src -notmatch "static\s+\w+\s+$primitive\s*\(") {
        throw "EterniaUI is missing the '$primitive' pixel-art primitive."
    }
}

# The RPG furniture specifically. A rivet says a machine was bolted together; a set stone
# says someone built a window. Corner fittings must be diamonds, and a panel's header must
# be a tapered rule carrying a stone rather than a plain bar.
$cornerBody = Get-Content -Raw $path
if ($cornerBody -notmatch 'CornerStuds[\s\S]{0,600}?Diamond\(') {
    throw "CornerStuds no longer sets diamonds at the corners; the frame is back to plain rivets."
}

# --- Each helper actually uses them ------------------------------------------
#
# Checked per method body, not across the file: having FillChamfered defined somewhere
# proves nothing if DrawPanel goes back to filling a plain rectangle.

function Get-MethodBody($source, $signature) {
    $start = $source.IndexOf($signature)
    if ($start -lt 0) { throw "Could not find '$signature' in EterniaUI.cs" }

    $braceAt = $source.IndexOf('{', $start)
    if ($braceAt -lt 0) { throw "No body for '$signature'" }

    $depth = 0
    for ($i = $braceAt; $i -lt $source.Length; $i++) {
        if ($source[$i] -eq '{') { $depth++ }
        elseif ($source[$i] -eq '}') {
            $depth--
            if ($depth -eq 0) { return $source.Substring($braceAt, $i - $braceAt + 1) }
        }
    }
    throw "Unbalanced braces reading '$signature'"
}

$required = @{
    "public static void DrawPanel("       = @("FillChamfered", "DrawChamferedBorder", "Bevel", "CornerStuds", "Scanlines", "Filigree")
    "public static void DrawInsetPlate("  = @("FillChamfered", "DrawChamferedBorder", "Bevel", "Diamond")
    "public static bool DrawButton("      = @("FillChamfered", "DrawChamferedBorder", "Bevel")
    "public static void DrawPill("        = @("FillChamfered", "DrawChamferedBorder", "Bevel")
    "public static void DrawProgressBar(" = @("FillChamfered", "DrawChamferedBorder", "Bevel")
}

# The segmented bar. A smooth fill is a loading bar; pips are an RPG bar.
if ((Get-MethodBody $src "public static void DrawProgressBar(") -notmatch "segment") {
    throw "DrawProgressBar has lost its notches; it is a smooth loading bar again."
}

foreach ($signature in $required.Keys) {
    $body = Get-MethodBody $src $signature
    $name = ($signature -replace 'public static \w+ ', '') -replace '\($', ''

    foreach ($primitive in $required[$signature]) {
        if ($body -notmatch [regex]::Escape($primitive)) {
            throw "$name no longer uses '$primitive' -- its chrome has gone back to flat rectangles."
        }
    }

    # Every pixel of chrome has to go through the primitives. A raw spriteBatch.Draw here
    # is a square-cornered rectangle by definition, and it is exactly how this regresses:
    # someone adds "one more highlight" as a plain Draw and the shape quietly goes flat.
    #
    # An earlier version of this check only looked for a Draw whose rect was literally named
    # "rect", which a flat fill of any other variable walked straight past.
    if ($body -match 'spriteBatch\.Draw\(') {
        throw "$name draws a raw rectangle instead of going through the pixel-art primitives; that corner is square and flat again."
    }
}

# --- The bevel and outline colours are still defined -------------------------

foreach ($colour in @("PanelHighlight", "PanelShadow", "PanelOutline")) {
    if ($src -notmatch "readonly\s+Color\s+$colour") {
        throw "EterniaUI is missing the '$colour' chrome colour; the bevel has nothing to shade with."
    }
}

# Terraria's chrome is 2px. A hairline is what reads as vector art.
if ($src -notmatch 'const\s+int\s+Px\s*=\s*2') {
    throw "The chrome thickness constant (Px = 2) is gone; borders would go back to hairlines."
}

# --- The level-up banner --------------------------------------------------------
#
# It was the last flat rectangle in the mod and the moment the whole progression system
# exists for. It now uses the shared chrome and has a real timeline, and both are easy to
# lose in one edit: dropping back to a raw Draw, or deleting the snap so it just fades in.

$bannerPath = Join-Path $repoRoot "Content\UI\LevelUpBannerUI.cs"
if (-not (Test-Path $bannerPath)) { throw "Missing Content\UI\LevelUpBannerUI.cs" }

$banner = Get-Content -Raw $bannerPath

if ($banner -notmatch 'EterniaUI\.DrawPanel\(') {
    throw "LevelUpBannerUI no longer draws through DrawPanel; it is a flat rectangle again."
}

foreach ($beat in @("SnapScale", "DrawRays", "DrawSweep")) {
    if ($banner -notmatch $beat) {
        throw "LevelUpBannerUI has lost '$beat'; the level-up went back to a plain fade."
    }
}

# The overshoot has to actually settle. The first version of SnapScale reached 0.82 just
# before t=1 and then returned a hard 1.0, so the landing ended in a jump -- the opposite
# of the weight an overshoot is for.
if ($banner -notmatch 'C3\s*=\s*Overshoot\s*\+\s*1f') {
    throw "SnapScale is no longer back-eased; check it still lands on 1.0 instead of snapping to it."
}

# Its accent must follow the player's Soul, not a hard-coded colour.
if ($banner -match 'Color\.Gold') {
    throw "LevelUpBannerUI is back to a fixed gold accent instead of the player's Soul colour."
}

Write-Host "UI pixel-art chrome smoke test passed (9 primitives, 5 helpers, diamonds set, bars notched, level-up animated)."

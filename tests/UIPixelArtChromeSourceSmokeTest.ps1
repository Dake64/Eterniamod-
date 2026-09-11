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

Write-Host "UI pixel-art chrome smoke test passed (9 primitives, 5 helpers using them, diamonds set, bars notched)."

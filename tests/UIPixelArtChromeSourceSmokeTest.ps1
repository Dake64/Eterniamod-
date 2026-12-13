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

# --- The soul reliquary (2026-12-12, the owner's pick: "usa la B") -------------
# Night-stone frame, a gold trim, the soul crystal of the mod's icon as a crest on every window
# and in its corners, a gold rule under the title. It is what makes the UI Eternia's own; one
# careless edit of DrawPanel would quietly turn it back into a generic violet box.
$panelBody = Get-MethodBody $src "public static void DrawPanel("
foreach ($piece in @("StoneGrain", "Gold", "Crest(", "crystals: true")) {
    if ($panelBody -notmatch [regex]::Escape($piece)) {
        throw "DrawPanel no longer draws the reliquary's '$piece'; the window is a plain box again."
    }
}
if ($panelBody -notmatch 'headerHeight < 0 && rect\.Width >= 240') {
    throw "Only a full window (sized by guess, wide enough) wears the crest; tooltips and strips must not."
}
$crestBody = Get-MethodBody $src "private static void Crest("
if ($crestBody -notmatch 'SoulCrystal\(' -or $crestBody -notmatch 'rect\.Y \+ 10' -or $crestBody -notmatch 'Diamond\(spriteBatch, cx, cy, 17,') {
    throw "The crest is the soul crystal set in gold, rising at most 7px over the frame (the hub's tabs sit 8px above)."
}
foreach ($soul in @("SoulRed", "SoulBlue", "SoulGreen", "SoulAmber")) {
    if ((Get-MethodBody $src "private static void SoulCrystal(") -notmatch $soul) {
        throw "The soul crystal has lost '$soul': it must keep the icon's four class colours."
    }
}
foreach ($colour in @("Gold", "GoldLight", "GoldDark", "TitleText")) {
    if ($src -notmatch "public static readonly Color $colour\b") { throw "EterniaUI is missing the reliquary colour '$colour'." }
}
if ((Get-Content -Raw (Join-Path $repoRoot "Content\UI\EterniaHubUI.cs")) -notmatch 'EterniaUI\.DrawTab\(') {
    throw "The hub's tabs must be drawn by EterniaUI.DrawTab (stone plates, the open one rimmed in gold)."
}
# The Codex is a hub page too: it once drew a frame of its own (gradient, brackets, glow) and was
# the one tab that did not look like the rest.
$codexUi = Get-Content -Raw (Join-Path $repoRoot "Content\UI\BossLogUI.cs")
if ($codexUi -notmatch 'EterniaUI\.DrawPanel\(spriteBatch, panel, Accent\)' -or $codexUi -notmatch 'EterniaUI\.DrawTab\(') {
    throw "The Boss Codex must wear the shared reliquary frame (EterniaUI.DrawPanel) and tabs (EterniaUI.DrawTab)."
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

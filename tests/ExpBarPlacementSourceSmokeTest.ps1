$ErrorActionPreference = "Stop"

# The EXP bar used to sit at the bottom-left, where the chat (and its level-up
# messages) cover it. It should live at the top-center, clear of the chat
# (bottom-left), minimap (top-right) and boss health bar (bottom-center).

$repoRoot = Split-Path -Parent $PSScriptRoot
$uiRoot = Join-Path $repoRoot "Content\UI"
$shared = Get-Content -Raw (Join-Path $uiRoot "EterniaUI.cs")

if ($shared -notmatch "public static Rectangle GetTopCenterPanel\(") {
    throw "EterniaUI should expose a GetTopCenterPanel helper."
}

# None of the HUD panels should live at the bottom-left where the chat covers them.
$hudPanels = @(
    "ExpBarUI",
    "ClassProgressionUI",
    "CursedMageUI",
    "ElementalistUI",
    "NecromancerUI")

foreach ($ui in $hudPanels) {
    $content = Get-Content -Raw (Join-Path $uiRoot "$ui.cs")

    if ($content -match "GetBottomLeftPanel") {
        throw "$ui should not sit at the bottom-left where the chat covers it."
    }
}

# The always-on progression HUD (EXP + class) sits at the top (row or center).
foreach ($ui in @("ExpBarUI", "ClassProgressionUI")) {
    $content = Get-Content -Raw (Join-Path $uiRoot "$ui.cs")

    if ($content -notmatch "GetTop(Center|Row)Panel") {
        throw "$ui should use a top placement so it stays visible."
    }
}

# The top row sits exactly where the vanilla inventory opens its coin and ammo columns (owner
# screenshot, 2026-09-16: "acomodar la barra de exp sin que tape el cuadro"). Hiding it was the
# first answer; the owner preferred it SMALLER ("en vez de quitarlo solo lo reduces del tamano").
# So: the settings, keybindings and map still hide the strips (ShouldDrawHudStrip), but the open
# inventory makes them COMPACT and slides them clear of the coin columns as one row
# (TryGetTopRowPanel / TryPlaceClearOfInventory); only a screen with no room hides them.
$gate = [regex]::Match($shared, 'public static bool ShouldDrawHudStrip\(Player player\)[\s\S]+?\n\s{8}\}').Value
if ([string]::IsNullOrEmpty($gate)) { throw "EterniaUI should expose ShouldDrawHudStrip for the top HUD strips." }
foreach ($flag in @('Main\.ingameOptionsWindow', 'Main\.InGameUI\.IsVisible', 'Main\.mapFullscreen')) {
    if ($gate -notmatch "!$flag") { throw "ShouldDrawHudStrip must hide the strips while $flag." }
}
if ($gate -match "playerInventory") { throw "The open inventory must not HIDE the strips: they shrink and slide clear of it instead." }
if ($gate -match "AnyMajorPanelOpen") { throw "ShouldDrawHudStrip must NOT hide the strips behind the mod's own panels: the EXP bar is the way into them." }

if ($shared -notmatch 'public static bool TopStripsCompact => Main\.playerInventory;') { throw "EterniaUI.TopStripsCompact: the strips draw compact while the inventory is open." }
if ($shared -notmatch 'public const int InventoryRightEdge = 660;') { throw "EterniaUI.InventoryRightEdge: where the inventory's coin and ammo columns end, in UI space." }
$place = [regex]::Match($shared, 'public static bool TryPlaceClearOfInventory\(ref Rectangle rect, int topRightReserve\)[\s\S]+?\n\s{8}\}').Value
if ($place -notmatch 'if \(!Main\.playerInventory\)\s*\{\s*return true;' -or $place -notmatch 'rect\.X = InventoryRightEdge;' -or $place -notmatch 'return rect\.Right <= Main\.screenWidth - topRightReserve;') {
    throw "TryPlaceClearOfInventory must slide a strip right of the open inventory and refuse it when it would run into the top-right widgets."
}
if ($shared -notmatch 'public static bool TryGetTopRowPanel\(' -or $shared -notmatch 'TryPlaceClearOfInventory\(ref row, TopRightReserveHudRow\)') {
    throw "TryGetTopRowPanel must place the EXP bar and the class panel as ONE row, so they never slide apart."
}
# AND CLEAR OF THE HOTBAR (a player, on the Workshop page, 2026-09-18: "the xp bar is covering
# some of the items on the hotbar"): on a narrow screen or a big UI scale the centred row began
# over the hotbar. The row never starts left of the hotbar's right edge, and each panel asks
# for its own room before the hearts -- the EXP bar first, the class panel the one to step aside.
$topRow = [regex]::Match($shared, 'public static bool TryGetTopRowPanel\([\s\S]+?\n\s{8}\}').Value
if ($shared -notmatch 'public const int HotbarRightEdge = 560;' -or $shared -notmatch 'public const int TopRightReserveHearts = 380;') { throw "EterniaUI must know where the hotbar ends (560, UI space) and what the hearts reserve (380)." }
if ($topRow -notmatch 'else if \(row\.X < HotbarRightEdge\)\s*\{\s*row\.X = HotbarRightEdge;') { throw "TryGetTopRowPanel must never start the row over the hotbar when the inventory is closed." }
if ($topRow -notmatch 'if \(panel\.Right > Main\.screenWidth - reserve\)\s*\{\s*panel = Rectangle\.Empty;\s*return false;' -or $topRow -match 'Math\.Clamp\(row\.X \+ offsetInRow') { throw "Each panel of the row must ask for its own room before the top-right HUD, never be clamped back over the hotbar." }

foreach ($ui in @("ExpBarUI", "ClassProgressionUI")) {
    $content = Get-Content -Raw (Join-Path $uiRoot "$ui.cs")
    if ($content -notmatch "EterniaUI\.ShouldDrawHudStrip\(player\)") { throw "$ui should gate on EterniaUI.ShouldDrawHudStrip (settings, keybindings, map)." }
    if ($content -notmatch 'bool compact = EterniaUI\.TopStripsCompact;' -or $content -notmatch 'EterniaUI\.TryGetTopRowPanel\(\s*compact \? 272 : 368,') {
        throw "$ui must draw compact (272 wide, not 368) while the inventory is open, through TryGetTopRowPanel."
    }
    if ($content -notmatch 'compact \? 558 : 750') { throw "$ui's compact row is 558 wide (two 272 panels and a 14 gap), 750 otherwise." }
    if ($content -match 'EterniaUI\.GetTopRowPanel\(') { throw "$ui should place itself through TryGetTopRowPanel, which knows about the open inventory." }
}
$expUi = Get-Content -Raw (Join-Path $uiRoot "ExpBarUI.cs")
if ($expUi -notmatch 'compact \? \(hasPoints \? 64 : 44\) : \(hasPoints \? 82 : 56\)') { throw "The compact EXP bar is 44 tall (64 with the points hint)." }
if ($expUi -notmatch 'compact \? 0\.48f : 0\.56f') { throw "The compact EXP bar's hint is smaller too." }
$classUi = Get-Content -Raw (Join-Path $uiRoot "ClassProgressionUI.cs")
if ($classUi -notmatch 'compact \? 56 : 72' -or $classUi -notmatch 'compact \? 286 : 382' -or $classUi -notmatch 'compact \? 0\.56f : 0\.66f') { throw "The compact class panel is 56 tall at row offset 286, with smaller text." }

Write-Host "EXP bar placement source smoke test passed."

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
# screenshot, 2026-09-16: "acomodar la barra de exp sin que tape el cuadro"). Rather than chase
# every resolution and UI scale with an offset, the strips step aside while the inventory, the
# settings or the full-screen map are open: EterniaUI.ShouldDrawHudStrip, used by both.
$gate = [regex]::Match($shared, 'public static bool ShouldDrawHudStrip\(Player player\)[\s\S]+?\n\s{8}\}').Value
if ([string]::IsNullOrEmpty($gate)) { throw "EterniaUI should expose ShouldDrawHudStrip for the top HUD strips." }
foreach ($flag in @('Main\.playerInventory', 'Main\.ingameOptionsWindow', 'Main\.InGameUI\.IsVisible', 'Main\.mapFullscreen')) {
    if ($gate -notmatch "!$flag") { throw "ShouldDrawHudStrip must hide the strips while $flag." }
}
if ($gate -match "AnyMajorPanelOpen") { throw "ShouldDrawHudStrip must NOT hide the strips behind the mod's own panels: the EXP bar is the way into them." }
foreach ($ui in @("ExpBarUI", "ClassProgressionUI")) {
    $content = Get-Content -Raw (Join-Path $uiRoot "$ui.cs")
    if ($content -notmatch "EterniaUI\.ShouldDrawHudStrip\(player\)") { throw "$ui should gate on EterniaUI.ShouldDrawHudStrip so it does not cover the open inventory." }
}

Write-Host "EXP bar placement source smoke test passed."

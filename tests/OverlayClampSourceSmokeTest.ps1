$ErrorActionPreference = "Stop"

# Player-anchored overlays (class resource bars, combo/heat/rage meters) draw at
# EterniaUI.WorldToUI(player.Top) + a fixed offset. Near a screen edge that puts
# the bar/pills off-screen. Every such overlay must route its anchor through
# EterniaUI.ClampWorldAnchored so the whole overlay stays visible.

$repoRoot = Split-Path -Parent $PSScriptRoot
$uiRoot = Join-Path $repoRoot "Content\UI"

$eternia = Get-Content -Raw (Join-Path $uiRoot "EterniaUI.cs")

if ($eternia -notmatch "public static Vector2 ClampWorldAnchored\(") {
    throw "EterniaUI should expose ClampWorldAnchored for player-anchored overlays."
}

$overlays = @(
    "ArcherFocusUI",
    "BerserkerUI",
    "EnergyHeatUI",
    "GunslingerUI",
    "StunnerChargeUI",
    "VirtuosoUI",
    "FighterComboUI",
    "GateOpeningUI",
    "GuardianBastionUI"
)

foreach ($overlay in $overlays) {
    $content = Get-Content -Raw (Join-Path $uiRoot "$overlay.cs")

    # Either clamp directly, or route through the shared floating resource bar
    # helper (EterniaUI.DrawFloatingResourceBar), which clamps internally.
    if ($content -notmatch "EterniaUI\.ClampWorldAnchored\(" -and
        $content -notmatch "Gauge\.Place\(player, GaugeArt\." -and
        $content -notmatch "EterniaUI\.DrawFloatingResourceBar\(") {
        throw "$overlay should clamp its player-anchored draw position via EterniaUI.ClampWorldAnchored (directly or through DrawFloatingResourceBar)."
    }
}

# Every layer here draws at InterfaceScaleType.UI, but the world is drawn through the game's zoom,
# so `world - Main.screenPosition` is only right at 100% zoom and interface scale (2026-12-19/20:
# the Crimson Trail drop, then 15 other overlays, sat in the wrong place). A point of the world goes
# through EterniaUI.WorldToUI -- or OverPlayer, the player's centre kept the same pixels under the
# head -- and nothing else in Content\UI subtracts the screen position.
# The drawn gauges (D-086) all sit where Gauge.Place puts them, and that is clamped.
$gauge = Get-Content -Raw (Join-Path $uiRoot "Gauge.cs")
if ($gauge -notmatch "public static Rectangle Place\([\s\S]*?EterniaUI\.ClampWorldAnchored\(") {
    throw "Gauge.Place should clamp the gauges via EterniaUI.ClampWorldAnchored."
}

if ($eternia -notmatch "public static Vector2 WorldToUI\(Vector2 world\)") {
    throw "EterniaUI should expose WorldToUI for the overlays that sit on something in the world."
}
if ($eternia -notmatch "public static Vector2 OverPlayer\(Player player\)[\s\S]*?WorldToUI\(player\.MountedCenter - head\) \+ head;") {
    throw "EterniaUI.OverPlayer should convert the top of the head (MountedCenter - 21) and add the 21 back in UI pixels."
}

foreach ($file in Get-ChildItem $uiRoot -Filter *.cs) {
    if ($file.Name -eq "EterniaUI.cs") { continue }
    $content = Get-Content -Raw $file.FullName
    if ($content -match "-\s*Main\.screenPosition") {
        throw "$($file.Name) places something with world - Main.screenPosition; use EterniaUI.WorldToUI (or OverPlayer) instead."
    }
}

Write-Host "Overlay clamp source smoke test passed."

$ErrorActionPreference = "Stop"

# Hover tooltips in the Stats and Passive panels were drawn inline while iterating
# rows/nodes, so later-drawn rows/panels covered them (tooltip appeared behind).
# Tooltips must be QUEUED during the pass and drawn last (on top) via EterniaUI's
# deferred tooltip helper.

$repoRoot = Split-Path -Parent $PSScriptRoot
$uiRoot = Join-Path $repoRoot "Content\UI"

$eternia = Get-Content -Raw (Join-Path $uiRoot "EterniaUI.cs")

if ($eternia -notmatch "public static void QueueTooltip\(" -or
    $eternia -notmatch "public static void DrawQueuedTooltip\(") {
    throw "EterniaUI should provide a deferred tooltip (QueueTooltip + DrawQueuedTooltip) so tooltips draw on top."
}

foreach ($ui in @("StatsUI", "PassiveUI")) {
    $content = Get-Content -Raw (Join-Path $uiRoot "$ui.cs")

    if ($content -notmatch "EterniaUI\.QueueTooltip\(") {
        throw "$ui should queue its hover tooltip via EterniaUI.QueueTooltip."
    }

    if ($content -notmatch "EterniaUI\.DrawQueuedTooltip\(") {
        throw "$ui should flush the queued tooltip via EterniaUI.DrawQueuedTooltip so it draws on top."
    }

    if ($content -match "EterniaUI\.DrawTooltip\(") {
        throw "$ui should not draw tooltips inline mid-pass (use the deferred QueueTooltip)."
    }
}

# --- The title band's rule must not strike the first line -----------------------------
#
# The owner's screenshot (2026-09-11): a five-line passive tooltip drew its accent rule
# straight through "+15% damage vs bleeding enemies". DrawPanel guessed a 56px title band
# from the panel's height, and the tooltip writes its first line at +48. The tooltip now
# tells DrawPanel its band height, and the arithmetic has to hold: band + frame (2px) +
# rule (2px) below the content start.
$ui = Get-Content -Raw (Join-Path $repoRoot "Content\UI\EterniaUI.cs")
if ($ui -notmatch 'int headerHeight = -1\)') { throw "DrawPanel must take an explicit headerHeight; guessing it from the panel height is what struck through the tooltip." }
if ($ui -notmatch 'const int TooltipHeaderHeight = (\d+);') { throw "DrawTooltip must declare TooltipHeaderHeight." }
$header = [int]$Matches[1]
if ($ui -notmatch 'const int TooltipContentStart = (\d+);') { throw "DrawTooltip must declare TooltipContentStart." }
$content = [int]$Matches[1]
if ($ui -notmatch 'DrawPanel\(spriteBatch, panel, accent, 0\.96f, headerHeight: TooltipHeaderHeight\)') { throw "DrawTooltip must pass its band height to DrawPanel." }
if ($ui -notmatch 'int y = panel\.Y \+ TooltipContentStart;') { throw "DrawTooltip must start its lines at TooltipContentStart." }
if ($header + 4 -gt $content) { throw "Tooltip band ($header) plus its rule reaches past the first line at +$content; the rule would strike the text again." }
if ($ui -notmatch 'panel\.Y \+ 15\), (Color\.White|TitleText), 0\.84f\)') { throw "The tooltip title moved; re-check it still sits inside the band." }

Write-Host "Tooltip z-order source smoke test passed (band $header, content at +$content)."

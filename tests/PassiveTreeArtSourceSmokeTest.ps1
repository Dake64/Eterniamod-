$ErrorActionPreference = "Stop"

# HOW THE PASSIVE TREE LOOKS AND MOVES (D-073, 2026-12-23). Owner: "podemos mejorar el arbol de
# habilidades? lo siento muy basico y hay varios iconos q salen del margen", and on the mock: "si
# hazlo asi". Where things sit is PassiveTreeLayoutSmokeTest's; this one keeps the promises made
# with the mock:
#   - nothing is drawn outside the canvas's frame;
#   - a node's icon says what it gives, its light says whose it is;
#   - a click learns on release, so a drag that starts on a node never buys it;
#   - the view glides between whole steps, the first of which shows the whole tree;
#   - only the drawing changed: buying still goes through ProgressionService.
$repoRoot = Split-Path -Parent $PSScriptRoot
$uiRoot = Join-Path $repoRoot "Content\UI"
$art = Get-Content -Raw (Join-Path $uiRoot "PassiveTreeArt.cs")
$page = Get-Content -Raw (Join-Path $uiRoot "PassiveUI.cs")
$toolkit = Get-Content -Raw (Join-Path $uiRoot "EterniaUI.cs")
$icons = Get-Content -Raw (Join-Path $uiRoot "EterniaIcons.cs")

# --- the sheet -----------------------------------------------------------------
Add-Type -AssemblyName System.Drawing
$sheet = New-Object System.Drawing.Bitmap (Join-Path $uiRoot "PassiveTree.png")
try {
    if ($sheet.Width -ne 560 -or $sheet.Height -ne 560) { throw "PassiveTree.png should be 5 x 5 cells of 112 (it is $($sheet.Width)x$($sheet.Height))." }
    # Every shape has its halo, its face and its rim; the middle of a rim is hollow, or it would hide the face.
    for ($column = 0; $column -lt 5; $column++) {
        $x = $column * 112 + 56
        foreach ($row in 0, 1, 2) { if ($sheet.GetPixel($x, $row * 112 + 56).A -ne 255) { throw "Column $column, row $row of PassiveTree.png is empty." } }
        if ($sheet.GetPixel($x, 3 * 112 + 56).A -ne 0) { throw "The rim of column $column is not hollow." }
    }
} finally { $sheet.Dispose() }
if ($art -notmatch 'private const int Cell = 112;') { throw "PassiveTreeArt should cut the sheet in cells of 112." }
if ($art -notmatch 'OuterHalo = 0, InnerHalo = 1, Face = 2, Rim = 3, Pieces = 4;') { throw "PassiveTreeArt's rows should be the sheet's (tools/gen_passive_tree.js)." }
if ($art -notmatch 'public override void Unload\(\)\s*\{\s*sheet = null;') { throw "PassiveTreeArt should drop its texture on Unload." }

# --- nothing leaves the frame --------------------------------------------------
if ($toolkit -notmatch 'public static void DrawClipped\(' -or $toolkit -notmatch 'Rectangle seen = Rectangle\.Intersect\(destination, clip\);') { throw "EterniaUI.DrawClipped should cut a sprite at its canvas's frame." }
if ($icons -notmatch 'public static void DrawClipped\(' -or $icons -notmatch 'EterniaUI\.DrawClipped\(') { throw "EterniaIcons.DrawClipped should cut an icon at its canvas's frame." }
if ($art -match 'EterniaIcons\.(Draw|DrawCentered)\(') { throw "The tree draws its icons with EterniaIcons.DrawClipped only: an unclipped one leaves the frame." }
$raw = [regex]::Matches($art, 'spriteBatch\.Draw\(').Count
if ($raw -ne 3) { throw "PassiveTreeArt draws raw pixels in three places only (its clipped Fill, a ribbon's body, a view key's body), not $raw." }
if ($art -notmatch 'private static float EdgeFade\(Rectangle box, Rectangle clip\)' -or [regex]::Matches($art, 'fade \*= EdgeFade\(').Count -ne 3) { throw "Names, costs and ribbons should fade out before the frame (EdgeFade)." }

# --- the icon says what the node gives -----------------------------------------
if ($page -notmatch 'PassiveTreeArt\.IconOf\(layout\.Node\)') { throw "Every node should wear the icon of what it gives." }
if ($art -notmatch 'if \(node\.Kind != PassiveKind\.Keystone\)') { throw "A keystone wears its branch's own icon." }
foreach ($named in [regex]::Matches($art, '\("[^"]+", EterniaIcons\.Icon\.(\w+)\)')) {
    if ($icons -notmatch ('\b' + $named.Groups[1].Value + ',')) { throw "EffectWords names an icon that does not exist: $($named.Groups[1].Value)." }
}

# --- a click is a press let go in place ----------------------------------------
if ($page -notmatch 'clicked = dragging && !dragMoved && onCanvas;') { throw "A node is learned when the button is let go without dragging, never on the press." }
if ($page -notmatch 'if \(layout\.State != PassiveTreeArt\.NodeState\.Available\)' -or $page -notmatch 'ProgressionService\.TryUnlockPassive\(Main\.LocalPlayer, layout\.Node\)') { throw "Learning a node should still go through ProgressionService.TryUnlockPassive, only when it can be taken." }

# --- the view ------------------------------------------------------------------
if ($page -notmatch 'ZoomSteps = \{ 0\.5f, 1f, 1\.5f, 2f \};') { throw "The zoom moves in steps where the art stays square (0.5, 1, 1.5, 2)." }
if ($page -notmatch 'if \(step == 0\)\s*\{\s*targetPanX = -\(tree\.Bounds\.Left \+ tree\.Bounds\.Right\) / 2f \* next;') { throw "The last step out should centre on the whole tree." }
if ($page -notmatch 'PlayerInput\.LockVanillaMouseScroll\("ETERNIA/Passives"\);') { throw "Zooming should not turn the hotbar." }
if ($page -notmatch 'GlideTo\(branch\.Name\);') { throw "A branch's card should take the view to that branch." }

# --- laid out once -------------------------------------------------------------
if ($page -notmatch 'tree\.KnownOwned == stats\.UnlockedPassives\.Count' -or $page -notmatch 'tree\.KnownPoints == level\.passivePoints') { throw "PassiveUI should ask what is owned again only when it can have changed." }

# --- the flash is one, and short -----------------------------------------------
if ($page -notmatch 'LearnedSeconds = 0\.8f;' -or $page -notmatch 'if \(progress < 0f \|\| progress >= 1f\)') { throw "Learning a node flashes once and goes out." }

Write-Host "Passive tree art source smoke test passed."

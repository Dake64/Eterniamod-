$ErrorActionPreference = "Stop"

# THE SOUL AND STATS PAGES ON THE TREE'S SKY (2026-12-23, D-075). Owner, on the new Passive Tree and
# the new Codex: "con esas mejoras tambien mejora el indice de soul y stats para que se vean igual".
#   1. SOUL (SoulConstellation): your character alive in the middle, the affinities of its Soul round
#      it with the path to each lit by how much you have, and the road to the subclass under them.
#   2. The character (PlayerPortrait) is drawn with the game's renderer, which writes straight to the
#      screen: the batch is ended first and ALWAYS begun again as the interface layer had it, and the
#      player is left exactly as it was.
#   3. STATS (StatStar): the five stats at the points of a star and the shape of your build inside.
#      A stone spends as its card's key does, except when the stat does nothing for your class.
#   4. Both use the Tree's own drawing (PassiveTreeArt): one style, not a copy of it.

$repoRoot = Split-Path -Parent $PSScriptRoot
$ui = Join-Path $repoRoot "Content\UI"
$soul = Get-Content -Raw (Join-Path $ui "SoulUI.cs")
$sky = Get-Content -Raw (Join-Path $ui "SoulConstellation.cs")
$portrait = Get-Content -Raw (Join-Path $ui "PlayerPortrait.cs")
$star = Get-Content -Raw (Join-Path $ui "StatStar.cs")
$stats = Get-Content -Raw (Join-Path $ui "StatsUI.cs")
$art = Get-Content -Raw (Join-Path $ui "PassiveTreeArt.cs")
$back = Get-Content -Raw (Join-Path $repoRoot "Content\Players\HeldItemOnBackLayer.cs")

# --- 1. Soul -------------------------------------------------------------------------------------
if ($soul -notmatch 'SoulConstellation\.Draw\(' -or $sky -notmatch 'PlayerPortrait\.Draw\(spriteBatch, player, feet, scale\)') { throw "The Soul page draws the constellation, with your character in it." }
if ($sky -notmatch 'MathHelper\.Clamp\(star\.Value / 100f, 0\.12f, 1f\)') { throw "The path to an affinity is lit by how much of it you have (100 is all of it)." }
if ($soul -notmatch 'Chosen = sheet\.Promoted \? leadsTo == sheet\.Subclass : dominant,') { throw "The gold ring is on your subclass's affinity once you have one, on the highest open one before." }
if ($sky -notmatch 'star\.Open \? EterniaIcons\.OfAffinity\(star\.Name\) : EterniaIcons\.Icon\.Lock' -or $sky -notmatch '"sealed"') { throw "A sealed affinity (D-061) wears the lock and says so." }
if ($sky -notmatch 'else if \(!crowded\)') { throw "With no room beside a stone its name goes under it." }

# --- 2. The portrait -------------------------------------------------------------------------------
if ($portrait -notmatch 'spriteBatch\.End\(\);\s*spriteBatch\.Begin\(SpriteSortMode\.Immediate, null, SamplerState\.PointClamp, null, null, null, Main\.UIScaleMatrix\);\s*try') { throw "What the page has drawn is sent before the character, or the character would be under it." }
if ($portrait -notmatch 'finally\s*\{\s*player\.socialIgnoreLight = ignoresLight;\s*player\.gravDir = gravity;\s*player\.heldProj = heldProjectile;\s*spriteBatch\.End\(\);\s*spriteBatch\.Begin\(SpriteSortMode\.Deferred, null, null, null, null, null, Main\.UIScaleMatrix\);') { throw "The player and the batch are put back whatever happens (GameInterfaceLayer.Draw begins it Deferred, all null, UIScaleMatrix)." }
if ($portrait -notmatch 'catch \(Exception e\)\s*\{\s*failed = true;' -or $portrait -notmatch 'if \(failed\)\s*\{\s*return false;' -or $sky -notmatch 'if \(!PlayerPortrait\.Draw\(spriteBatch, player, feet, scale\)\)\s*\{\s*PassiveTreeArt\.DrawCore\(') { throw "If the character cannot be drawn, the page says so once in the log and shows the Soul instead." }
if ($portrait -notmatch 'player\.socialIgnoreLight = true;' -or $back -notmatch 'if \(player\.socialIgnoreLight\)\s*\{\s*color = item\.GetAlpha\(Color\.White\);') { throw "The character and the weapon on its back are drawn in full light, also in a cave." }

# --- 3. Stats ------------------------------------------------------------------------------------------
if ($star -notmatch 'Math\.Max\(Least, values\[i\] / \(float\)highest\)') { throw "The figure is measured against your highest stat: points have no ceiling." }
if ($stats -notmatch 'bool can = unspent > 0 && rows\[stone\]\.Stat\.Matters\(soul\);') { throw "A stone of a stat that does nothing for your class spends nothing: points are permanent." }
if ([regex]::Matches($stats, 'ProgressionService\.TrySpendStatPoints\(').Count -ne 1 -or [regex]::Matches($stats, '\bSpend\(player, ').Count -ne 2) { throw "The stone and the card's key spend through the same Spend." }
if ($stats -notmatch 'if \(clicked\)\s*\{\s*Main\.mouseLeftRelease = false;') { throw "A click spent on a stone is consumed, or it repeats." }
if ($stats -notmatch 'SpentSeconds = 0\.7f;' -or $star -notmatch 'spentProgress >= 0f && spentProgress < 1f') { throw "Spending flashes once and goes out." }

# --- 4. One style ----------------------------------------------------------------------------------------
foreach ($page in @(@{ Name = "SoulConstellation"; Text = $sky }, @{ Name = "StatStar"; Text = $star })) {
    foreach ($piece in @('PassiveTreeArt\.DrawSky\(', 'PassiveTreeArt\.DrawLink\(', 'PassiveTreeArt\.DrawSetting\(', 'PassiveTreeArt\.DrawChosen\(')) {
        if ($page.Text -notmatch $piece) { throw "$($page.Name) should be drawn with the Tree's own pieces ($piece)." }
    }
    if ($page.Text -match 'spriteBatch\.Draw\(' -or $page.Text -match 'EterniaIcons\.(Draw|DrawCentered)\(') { throw "$($page.Name) draws only through the clipped helpers: nothing leaves the frame of its sky." }
}
if ($art -notmatch 'public static void DrawVein\(' -or $soul -notmatch 'PassiveTreeArt\.DrawVein\(' -or $stats -notmatch 'PassiveTreeArt\.DrawVein\(') { throw "The bars of both pages are the Tree's lit paths (DrawVein)." }

Write-Host "Soul constellation source smoke test passed."

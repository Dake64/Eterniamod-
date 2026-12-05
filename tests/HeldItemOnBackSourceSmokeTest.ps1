$ErrorActionPreference = "Stop"

# The held item rides on the player's back while it is not in use (Content/Players/
# HeldItemOnBackLayer.cs). The owner asked for what the "weapons on back" mods do, built in
# and on by default. What has to stay true for it to work and not misbehave:
#
#   - it is a PlayerDrawLayer placed Between the back accessories and the head-back layer (over a
#     cape, behind the body) with its OWN visibility -- not a child of BackAcc, which is hidden
#     whenever no back accessory is worn;
#   - it never draws in the shadow/afterimage passes, on the dead, the invisible, or ghosts;
#   - it never draws while the item is in use -- the game draws it in the hand then, and the
#     sheath would be a second copy;
#   - it draws only weapons and tools with a use animation: nothing held out permanently
#     (holdStyle), nothing consumable, nothing that places, nothing with noUseGraphic (yoyos);
#   - it reads the item's real texture (loaded on demand) and animation frame, lights it like
#     the held item, and mirrors both the sprite and the turn when facing left or upside down;
#   - there is no ModConfig toggle: the mod has none, by the owner's standing rule.

$repoRoot = Split-Path -Parent $PSScriptRoot
$path = Join-Path $repoRoot "Content\Players\HeldItemOnBackLayer.cs"
if (-not (Test-Path $path)) { throw "Missing Content\Players\HeldItemOnBackLayer.cs" }
$src = Get-Content -Raw $path

if ($src -notmatch 'class HeldItemOnBackLayer\s*:\s*PlayerDrawLayer') { throw "HeldItemOnBackLayer must be a PlayerDrawLayer." }
# Between(), never AfterParent/BeforeParent: a child layer inherits its parent's visibility
# and moves with it, and the sheath should depend on neither. (Vanilla layers are always
# Visible, so this was NOT why the first version failed to show; that is still open.)
if ($src -notmatch 'new Between\(PlayerDrawLayers\.BackAcc, PlayerDrawLayers\.HeadBack\)') { throw "The sheath must sit Between BackAcc and HeadBack: over a cape, behind the body, with its own visibility." }
if ($src -match 'new (AfterParent|BeforeParent)\(') { throw "The sheath must not be a child layer; it would vanish whenever the parent (e.g. BackAcc with no back accessory) is hidden." }

foreach ($guard in @('drawInfo\.shadow != 0f', 'player\.dead', 'player\.invis', 'player\.ghost', 'player\.itemAnimation <= 0')) {
    if ($src -notmatch $guard) { throw "GetDefaultVisibility no longer checks '$guard'." }
}

# createTile/createWall: "-1 places nothing", written either way (">= 0" or "> -1", the same test).
foreach ($rule in @('item\.holdStyle != 0', 'item\.consumable', 'item\.noUseGraphic', 'item\.createTile (>= 0|> -1)', 'item\.createWall (>= 0|> -1)', 'ItemUseStyleID\.None', 'item\.damage > 0', 'item\.pick > 0 \|\| item\.axe > 0 \|\| item\.hammer > 0')) {
    if ($src -notmatch $rule) { throw "ShowsOnBack lost the rule '$rule'; a torch, a block or a yoyo would end up sheathed." }
}

# THE COLOUR (2026-12-04). This test used to REQUIRE item.GetAlpha(drawInfo.itemColor), and that
# was the bug: drawInfo.itemColor is (0,0,0,0) while the item is not in use, so the sheath was
# drawn fully transparent -- 3714 of 3719 draws in the diagnostic's own logs (the one that
# showed was the Rainbow Gun, whose GetAlpha ignores the light). The colour is the light where
# the player stands, through the item's GetAlpha.
foreach ($draw in @('Main\.instance\.LoadItem\(item\.type\)', 'TextureAssets\.Item\[item\.type\]', 'Main\.itemAnimations\[item\.type\]', 'item\.GetAlpha\(Lighting\.GetColor\(', 'drawInfo\.DrawDataCache\.Add', 'SpriteEffects\.FlipHorizontally', 'SpriteEffects\.FlipVertically', 'player\.gravDir')) {
    if ($src -notmatch $draw) { throw "Draw no longer does '$draw'." }
}
$code = ($src -split "`n" | Where-Object { $_ -notmatch '^\s*//' }) -join "`n"
if ($code -match 'drawInfo\.itemColor') { throw "The sheath must not take drawInfo.itemColor: it is transparent while the item is not in use." }

# The 2026-09-11 diagnostic wrote thousands of [sheath] lines into client.log per session; its
# question is answered and it must not come back.
if ($code -match 'Logger\.Info|\[sheath\]|DiagFrame') { throw "No per-frame logging in a player draw layer." }

# The turn and the mirror have to travel together, or a left-facing player wears the sword
# hilt-down.
if ($src -notmatch 'float rotation = direction \* MathHelper\.PiOver2 \* gravity') { throw "The sheath rotation must follow direction and gravity." }
if ($src -notmatch 'MaxSpritePixels') { throw "Oversized sprites must be clamped; a 90px sprite on the back is a billboard." }

$all = (Get-ChildItem (Join-Path $repoRoot "Content") -Recurse -Filter *.cs | ForEach-Object { Get-Content -Raw $_.FullName }) -join "`n"
if ($all -match 'ModConfig') { throw "No ModConfig: the owner's standing rule." }

Write-Host "Held item on back smoke test passed."

$ErrorActionPreference = "Stop"

# Rare enemies should feel threatening: a rarity-colored aura that pulses and
# scales with rarity, plus a dramatic badge. Guard that the visual layers exist.

$repoRoot = Split-Path -Parent $PSScriptRoot
$content = Get-Content -Raw (Join-Path $repoRoot "Content\Globals\EterniaGlobalNPC.cs")

if ($content -notmatch "public override bool PreDraw\(") {
    throw "EterniaGlobalNPC should draw a rarity aura in PreDraw so rare enemies stand out."
}

if ($content -notmatch "GetRarityIntensity") {
    throw "Rarity visuals should scale with a per-rarity intensity (GetRarityIntensity)."
}

if ($content -notmatch "GlobalTimeWrappedHourly") {
    throw "Rarity visuals should pulse over time."
}

foreach ($tier in @("Mythic", "Ancient", "Nightmare")) {
    if ($content -notmatch "EnemyRarity\.$tier") {
        throw "Expanded rarity ladder should include the $tier tier for extra excitement."
    }
}

# A boss must stay recognisable under its aura. 2026-09-12: a Legendary Deerclops was lit
# pure orange-red by its own rarity light (~1.2, brighter than a torch) and wrapped in a
# solid shell of echo copies tuned for 30-40 px enemies -- it read as a fire elemental. So
# the boss light is capped and half-whitened, and the echoes thin with the sprite's bulk.
if ($content -notmatch 'lightScale = System\.Math\.Min\(lightScale, 0\.6f\);' -or
    $content -notmatch 'lightColor = Color\.Lerp\(color, Color\.White, 0\.5f\);') {
    throw "A boss's rarity light must be capped at 0.6 and blended halfway to white so the boss is not dyed by its aura."
}
# 2026-12-25 (D-081): the glow is no longer rings of tinted copies of the sprite, which is what grew
# into a shell. It is the sprite's own outline, one art pixel wide whatever its size, so there is
# nothing left to thin out with bulk; what must hold is that nobody brings the copies back.
$aura = Get-Content -Raw (Join-Path $repoRoot "Content\Rarities\RarityAura.cs")
if ($content -notmatch 'RarityAura\.DrawBehind' -or $content -notmatch 'RarityAura\.DrawInFront' -or $aura -notmatch 'body\.Shape\.Rings') {
    throw "The rarity glow must be the outline of the sprite (Silhouette), drawn by RarityAura."
}
if ($content -match 'TextureAssets\.Npc\[npc\.type\]\.Value,\s*drawPos') {
    throw "The aura must not be tinted copies of the sprite: on a boss they became a shell."
}

Write-Host "Rarity visuals source smoke test passed."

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
if ($content -notmatch 'float bulk =' -or $content -notmatch 'float bulkFade = 1f / \(float\)System\.Math\.Sqrt\(bulk\);' -or
    ([regex]::Matches($content, '\*\s*bulkFade;')).Count -lt 2) {
    throw "The aura echoes (inner and outer ring) must fade with the sprite's bulk so a boss keeps a rim, not a shell."
}

Write-Host "Rarity visuals source smoke test passed."

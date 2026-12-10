$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$statsPath = Join-Path $repoRoot "Content\Players\EterniaStatsPlayer.cs"
$necroPath = Join-Path $repoRoot "Content\Players\NecromancerPlayer.cs"

$stats = Get-Content -Raw $statsPath
$necro = Get-Content -Raw $necroPath

$expectedPassives = @(
    # (The old Energy nodes -- Energy Core, Overcharge, Plasma Reactor -- were retired on
    #  2026-12-05 with the Discharge's branch; EnergyBranchSourceSmokeTest pins the new 19.)
    "Heat Sink",
    "Scorch",
    "Twin Coils",
    "Bow Precision",
    "Eagle Eye",
    "Hunter Instinct",
    "Quick Trigger",
    "Rapid Chamber",
    "Deadshot",
    "Musical Soul",
    "Resonance",
    "Symphony Master",
    "Elemental Flux",
    "Kindling",
    "Ember Fury",
    "Pyromancer",
    "Wildfire",
    "Ripple",
    "Undertow",
    "Frozen Tide",
    "Tidecaller",
    "Zephyr",
    "Gale Force",
    "Tempest Winds",
    "Eye of the Storm",
    "Stone Skin",
    "Tremor",
    "Tectonic",
    "Mountain Heart",
    "Elemental Surge",
    "Dark Ritual",
    "Forbidden Hex",
    "Cursed Blood",
    "Infinite Pages",
    "Endless Wisdom",
    "Limit Break",
    "Arcane Melody",
    "Mystic Chorus",
    "Grand Orchestra",
    # (The old Beast nodes -- Wild Bond, Alpha Beast, Primal Instinct -- were retired on 2026-12-08
    #  with the Beast Tamer's branch; BeastBranchSourceSmokeTest pins the new 19.)
    "Scent of Blood",
    "Thick Hide",
    "Alpha's Call",
    # (The old Fusion nodes -- Fusion Mind, Perfect Fusion, Ultimate Fusion -- were retired on
    #  2026-12-06 with the Ascension's branch; FusionBranchSourceSmokeTest pins the new 19.)
    "Rallying Cry",
    "Exaltation",
    "First Light",
    # (The old Tech nodes -- Tech Protocol, Combat AI, War Machine -- were retired on 2026-12-10 with
    #  the Tech Summoner's branch; TechBranchSourceSmokeTest pins the new 19.)
    "Salvage Protocol",
    "Steady Arms",
    "Final Plate",
    "Necrotic Pact",
    "Bone Conduit",
    "Grave Legion"
)

foreach ($passive in $expectedPassives) {
    $pattern = 'HasActivePassive\(soulPlayer\.ActiveSoul,\s*"' +
        [regex]::Escape($passive) +
        '"\)'

    if ($stats -notmatch $pattern) {
        throw "EterniaStatsPlayer should apply runtime effects for passive '$passive'."
    }
}

if ($necro -notmatch 'HasActivePassive\(\s*soul\.ActiveSoul,\s*"Bone Conduit"\s*\)') {
    throw "NecromancerPlayer should make Bone Conduit affect the reserved-life mechanic."
}

if ($necro -notmatch 'ease \*= 0\.8f') {
    throw "Bone Conduit should ease the Necromancer's reserved-life toll."
}

Write-Host "Passive runtime effects source smoke test passed."

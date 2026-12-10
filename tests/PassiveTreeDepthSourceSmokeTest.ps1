$ErrorActionPreference = "Stop"

# Each affinity branch used to bottom out at 3 nodes. The trees were deepened so
# every branch offers 5 upgrades, and every new node must both exist as data in
# the registry AND apply a real runtime effect (checked by name in
# EterniaStatsPlayer). This test guards both halves.

$repoRoot = Split-Path -Parent $PSScriptRoot
$registryPath = Join-Path $repoRoot "Content\Passives\PassiveRegistry.cs"
$statsPath = Join-Path $repoRoot "Content\Players\EterniaStatsPlayer.cs"

$registry = Get-Content -Raw $registryPath
$stats = Get-Content -Raw $statsPath

# The two new tier-4 / tier-5 nodes added to each of the 18 branches.
$newNodes = @(
    # Warrior
    "Hemorrhage", "Crimson Reaper",
    # (Flow State / Perfect Rhythm are Combo-branch nodes: their runtime effect is
    #  in FighterPlayer now, not EterniaStatsPlayer -- see FighterComboSourceSmokeTest.)
    "Bulwark", "Unbreakable",
    "Keen Edge", "Lethal Precision",
    "Berserk Momentum", "Undying Wrath",
    "Crushing Blows", "Overwhelming Force",
    # Ranger
    # (Ion Surge / Fusion Cannon were the Energy branch's; it was written to the keystone on
    #  2026-12-05 and its nodes are pinned by EnergyBranchSourceSmokeTest.)
    "Piercing Shot", "Storm of Arrows",
    "Hair Trigger", "Bullet Storm",
    "Battle Hymn", "Grand Finale",
    # Mage
    # (The Elemental branch holds the five elements' short chains as its own nodes, so it
    #  has no tier-4/5 nodes here. Its runtime effects are covered by
    #  PassiveRuntimeEffectsSourceSmokeTest.)
    "Withering Curse", "Doom Bringer",
    "Boundless Mana", "Eternal Flow",
    "Harmonic Field", "Celestial Symphony",
    # Summoner
    # (Pack Leader / Savage Alpha were the Beast branch's; it was written to the keystone on
    #  2026-12-08 and its nodes are pinned by BeastBranchSourceSmokeTest.)
    # (Synchronized Assault / Transcendent Fusion were the Fusion branch's; it was written to the
    #  keystone on 2026-12-06 and its nodes are pinned by FusionBranchSourceSmokeTest.)
    # (Overclocked Core / Autonomous Legion were the Tech branch's; it was written to the keystone on
    #  2026-12-10 and its nodes are pinned by TechBranchSourceSmokeTest.)
    "Soul Harvest", "Legion of the Dead"
)

foreach ($node in $newNodes) {
    $registryPattern = 'new PassiveNode\(\s*"' + [regex]::Escape($node) + '"'
    if ($registry -notmatch $registryPattern) {
        throw "PassiveRegistry should define the new passive node '$node'."
    }

    $effectPattern = 'HasActivePassive\(soulPlayer\.ActiveSoul,\s*"' +
        [regex]::Escape($node) + '"\)'
    if ($stats -notmatch $effectPattern) {
        throw "EterniaStatsPlayer should apply a runtime effect for '$node'."
    }
}

# Every branch should now expose 5 nodes. Count PassiveNode definitions per class
# list; 6 warrior branches * 5 = 30, and 4 branches * 5 = 20 for the rest.
function Get-ListBody($text, $marker) {
    $start = $text.IndexOf($marker)
    if ($start -lt 0) { throw "Could not find list '$marker'." }
    $open = $text.IndexOf("{", $start)
    $depth = 0
    for ($i = $open; $i -lt $text.Length; $i++) {
        $c = $text[$i]
        if ($c -eq '{') { $depth++ }
        elseif ($c -eq '}') {
            $depth--
            if ($depth -eq 0) {
                return $text.Substring($open, $i - $open + 1)
            }
        }
    }
    throw "Unbalanced braces for '$marker'."
}

$expectedCounts = @{
    # Bleed grew from 9 to 12 (Blood Tithe / Open Veins / Merciless, the first nodes that pay
    # into Crimson Trail), then to 19 on 2026-09-13: seven authored Swordsman nodes replaced the
    # generated path filler after Merciless, so the branch is hand-written to the keystone.
    # Defense grew from 8 to 19 on 2026-09-18: eleven authored Escudero nodes (Guard, the
    # Bastion, the Retaliation, the reflect) replaced the generated path filler after Last
    # Bastion, so that branch too is hand-written to the keystone.
    "List<PassiveNode> WarriorPassives"  = 81
    # Ranger = Energy(19, written to the keystone in the Energy Gunner pass on 2026-12-05: the
    #          Discharge's nineteen nodes replaced the old eight) + Bow(19, written to the keystone in
    #          the Archer pass on 2026-10-02: eleven authored hunt nodes replaced the generated path
    #          filler after Volley) + Gun(19, written to the keystone in the Gunslinger pass on
    #          2026-10-07: eleven weak point nodes replaced the generated path filler after
    #          Executioner) + Music(8) = 65.
    "List<PassiveNode> RangerPassives"   = 65
    # Mage = Elemental(19: Flux/Momentum Shift/Grand Attunement + the five elements' three
    #        nodes each, one branch since 2026-09-19, + Primordial Tide, the Ultimate's node
    #        that replaced the path node on 2026-09-24) + Curse(19, written to the keystone in
    #        the Cursed Mage pass on 2026-09-24) + Infinity(19, written to the keystone in the
    #        Infinity Mage pass on 2026-09-23) + Arcane(8)
    #        + Shadow(8, the Necromancer's route, moved from the Summoner on 2026-09-19) = 73.
    "List<PassiveNode> MagePassives"     = 73
    # Summoner = Beast(19, written to the keystone in the Beast Tamer pass on 2026-12-08: the
    #            PACK's nineteen nodes replaced the old eight) + Fusion(19, written to the keystone in
    #            the Advanced Summoner pass on 2026-12-06: the Ascension's nineteen nodes replaced the
    #            old eight) + Tech(19, written to the keystone in the Tech Summoner pass on
    #            2026-12-10: ASSEMBLE's nineteen nodes replaced the old eight) = 57 (Shadow left with
    #            the Necromancer).
    "List<PassiveNode> SummonerPassives" = 57
}

foreach ($marker in $expectedCounts.Keys) {
    $body = Get-ListBody $registry $marker
    $count = ([regex]::Matches($body, "new PassiveNode\(")).Count
    if ($count -ne $expectedCounts[$marker]) {
        throw "$marker should contain $($expectedCounts[$marker]) nodes but has $count."
    }
}

Write-Host "Passive tree depth source smoke test passed."

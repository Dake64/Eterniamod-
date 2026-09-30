$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$playerPath = Join-Path $repoRoot "Content\Players\CursedMagePlayer.cs"
$tomePath = Join-Path $repoRoot "Content\Items\Weapons\Magic\CursedApprenticeTome.cs"
$projectilePath = Join-Path $repoRoot "Content\Projectiles\CursedBoltProjectile.cs"

$player = Get-Content -Raw $playerPath
$tome = Get-Content -Raw $tomePath
$projectile = Get-Content -Raw $projectilePath

if ($player -notmatch "public const int MinimumCastEnergy\s*=\s*3") {
    throw "CursedMagePlayer should define MinimumCastEnergy so the tome and regen use one bootstrap threshold."
}

if ($player -notmatch "public bool IsActiveCursedMage\(") {
    throw "CursedMagePlayer should expose IsActiveCursedMage for delayed projectiles and energy spending."
}

# Before the promotion the Energy bootstraps on a FIXED regen (there is no Corruption yet). Once
# promoted it comes from the Corruption alone -- none at zero (2026-09-30, the owner: "no te genera
# por si sola"; it had a floor of 1 a second): the way back from empty is worn Corruption, which
# never drains, a mana potion (the Energy is the mana) or a hit. CursedEnergyUnlockSourceSmokeTest
# pins the zero.
if ($player -notmatch "PreHardmodeRegen" -or $player -notmatch "c >= 26 \? 2 :") {
    throw "CursedMagePlayer should bootstrap energy on a fixed regen before the promotion, and scale it with the Corruption after."
}

# Curse weapons work pre-hardmode too -- from Dark Ritual on, the node that turns a Mage's mana
# into Cursed Energy (2026-09-30; it was "any Mage" until then). CursedEnergyUnlockSourceSmokeTest
# holds the rest of that rule.
if ($player -notmatch "ConsumeEnergy\(int amount\)[\s\S]*?if \(!EnergyUnlocked \|\| Player\.statMana < amount\)") {
    throw "CursedMagePlayer.ConsumeEnergy should spend the mana once Dark Ritual has turned it into Cursed Energy, and only then."
}

if ($tome -notmatch "CursedMagePlayer\.MinimumCastEnergy" -or
    $tome -match "CursedEnergy\s*>=\s*3" -or
    $tome -match "ConsumeEnergy\(3\)") {
    throw "CursedApprenticeTome should use CursedMagePlayer.MinimumCastEnergy instead of hard-coded 3."
}

if ($projectile -notmatch "if \(!cursed\.IsActiveCursedMage\(\)\)") {
    throw "CursedBoltProjectile should stop effects when the owner is no longer Cursed Mage."
}

Write-Host "Cursed Mage bootstrap source smoke test passed."

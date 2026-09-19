$ErrorActionPreference = "Stop"

# THE BERSERKER'S RAGE: where its stats land (2026-09-18, item 5 of the owner's 0.4 list). The
# Rage's damage, attack speed, defense cost and the Overrage bonuses were written in PostUpdate,
# which runs after the frame's item use, with ResetEffects wiping every stat before the next
# one: they reached the weapon tooltip and never a swing (the same fault the Fighter's Combo
# had until 2026-09-16). The stats belong in PostUpdateEquips, before the swing; the rhythm
# (decay, the Overrage flag, the life drain, the fire) stays in PostUpdate.

$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    return Get-Content -Raw $path
}

$berserker = Read-File (Join-Path $repoRoot "Content\Players\BerserkerPlayer.cs")

$equips = [regex]::Match($berserker, 'public override void PostUpdateEquips\(\)\s*\{([\s\S]+?)\n        \}').Groups[1].Value
if ([string]::IsNullOrEmpty($equips)) { throw "BerserkerPlayer needs PostUpdateEquips for the Rage's stats." }
if ($equips -notmatch 'if \(!IsActiveBerserker\(\)\)\s*\{\s*return;') { throw "The Rage's stats are the promoted Berserker's." }

foreach ($pair in @(
    @{ N = "melee damage per Rage";  P = 'Player\.GetDamage\(DamageClass\.Melee\) \+= Rage \* 0\.004f;' },
    @{ N = "attack speed per Rage";  P = 'Player\.GetAttackSpeed\(DamageClass\.Melee\) \+= Rage \* 0\.003f;' },
    @{ N = "defense cost per Rage";  P = 'Player\.statDefense -= Rage / 10;' },
    @{ N = "low-life bonus";         P = 'if \(lifePercent <= 0\.35f\)\s*\{\s*Player\.GetDamage\(DamageClass\.Melee\) \+= 0\.20f;' },
    @{ N = "Overrage damage";        P = 'if \(Rage >= MaxRage\)\s*\{\s*Player\.GetDamage\(DamageClass\.Melee\) \+= 0\.35f;' },
    @{ N = "Overrage attack speed";  P = 'Player\.GetAttackSpeed\(DamageClass\.Melee\) \+= 0\.20f;' },
    @{ N = "Overrage move speed";    P = 'Player\.moveSpeed \+= 0\.25f;' })) {
    if ($equips -notmatch $pair.P) { throw "'$($pair.N)' must set its stat inside PostUpdateEquips, where it reaches the swing." }
}

$post = [regex]::Match($berserker, 'public override void PostUpdate\(\)\s*\{([\s\S]+?)\n        \}').Groups[1].Value
if ([string]::IsNullOrEmpty($post)) { throw "BerserkerPlayer needs PostUpdate for the Rage's rhythm." }
foreach ($stat in @('GetDamage\(', 'GetAttackSpeed\(', 'statDefense', 'moveSpeed')) {
    if ($post -match $stat) { throw "PostUpdate must not write a stat ($stat): it would reach the tooltip and never a swing." }
}
if ($post -notmatch 'RageTimer--;' -or $post -notmatch 'Overrage = true;' -or $post -notmatch 'Player\.statLife--;') { throw "The rhythm stays in PostUpdate: the decay, the Overrage flag, the life drain." }

Write-Host "Berserker rage source smoke test passed."

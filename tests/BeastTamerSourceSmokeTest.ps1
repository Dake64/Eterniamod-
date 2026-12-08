$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-File($rel) {
    $p = Join-Path $repoRoot $rel
    if (-not (Test-Path $p)) { throw "Missing expected file: $rel" }
    return Get-Content -Raw $p
}

# --- Ferocity mechanic + passive shaping -------------------------------------

$player = Read-File "Content\Players\BeastTamerPlayer.cs"

foreach ($member in @("public float Ferocity", "const float MaxFerocity", "int FrenzyTimer", "IsActiveBeastTamer")) {
    if ($player -notmatch [regex]::Escape($member)) {
        throw "BeastTamerPlayer should expose '$member'."
    }
}

# Only the pack builds Ferocity; a full bar unleashes Primal Roar.
if ($player -notmatch "proj\.minion" -or $player -notmatch "Ferocity\s*\+=") {
    throw "Only minions/summon projectiles should build Ferocity."
}

if ($player -notmatch "PRIMAL ROAR" -or $player -notmatch "FrenzyTimer\s*=") {
    throw "A full Ferocity bar should unleash Primal Roar."
}

# Beast branch shapes the mechanic.
foreach ($node in @("Wild Bond", "Feral Roar", "Primal Instinct", "Savage Alpha", "Alpha Beast", "Bloodhound")) {
    if ($player -notmatch "HasBeast\(`"$node`"\)") {
        throw "Beast node '$node' should shape the Ferocity mechanic in BeastTamerPlayer."
    }
}

if ($player -notmatch "HasKeystone\(`"Apex Alpha`"\)") {
    throw "The Apex Alpha keystone should empower the frenzy."
}

# --- Minion infrastructure (shared buff pattern) -----------------------------

$buff = Read-File "Content\Buffs\BeastMinionBuff.cs"
if ($buff -notmatch "class BeastMinionBuff\s*:\s*ModBuff" -or $buff -notmatch "BeastMinionActive") {
    throw "BeastMinionBuff should keep the pack alive via BeastMinionPlayer.BeastMinionActive."
}

$mplayer = Read-File "Content\Players\BeastMinionPlayer.cs"
if ($mplayer -notmatch "BeastMinionActive" -or $mplayer -notmatch "ResetEffects") {
    throw "BeastMinionPlayer should reset BeastMinionActive each frame."
}

# The old pack (six beasts, their BeastMinion base and sprites) was deleted on 2026-12-07 with the
# owner's OK (D-053). The tamed creature is the only Beast Tamer minion now.
foreach ($gone in @("BeastMinion", "WolfMinion", "BoarMinion", "RaptorMinion", "BearMinion", "SabertoothMinion", "WyvernMinion")) {
    if (Test-Path (Join-Path $repoRoot "Content\Projectiles\Summoner\$gone.cs")) {
        throw "$gone belongs to the old pack, deleted with the owner's OK (D-053)."
    }
}
if (Test-Path (Join-Path $repoRoot "Content\Taming\BeastTameRegistry.cs")) {
    throw "BeastTameRegistry was the old taming table; TameSpeciesRegistry replaced it (D-053)."
}

# --- Staves ------------------------------------------------------------------

# Since 2026-12-07 (D-053) the six old staves are KEEPSAKES: those beasts went back to the wild.
# Every summon comes from taming and the Tamer's Whistle calls it (BeastTamingSourceSmokeTest).
$staffBase = Read-File "Content\Items\Weapons\Summoner\BeastStaff.cs"
if ($staffBase -notmatch "abstract class BeastStaff\s*:\s*ModItem") {
    throw "BeastStaff should stay the base of the six old staves."
}
if ($staffBase -match "NewProjectileDirect|useStyle|Item\.shoot|Item\.damage") {
    throw "The old beast staves are keepsakes (D-053): they summon nothing and deal no damage."
}

# The tamed creatures keep the shared pack buff alive, as the old beasts did, and are real
# summon-damage slot minions.
$tamed = Read-File "Content\Projectiles\Summoner\TamedCreatureMinion.cs"
if ($tamed -notmatch "BeastMinionBuff" -or $tamed -notmatch "BeastMinionActive = true") {
    throw "TamedCreatureMinion should stay out through the shared BeastMinionBuff."
}
if ($tamed -notmatch "Projectile\.minion\s*=\s*true" -or $tamed -notmatch "minionSlots" -or
    $tamed -notmatch "DamageClass\.Summon" -or $tamed -notmatch "MinionContactDamage") {
    throw "TamedCreatureMinion should be a summon-damage slot minion that strikes by contact."
}

foreach ($staff in @("WolfFangTotem", "BoarhideTotem", "RaptorTalon", "UrsineTotem", "SabertoothFang", "Wyrmcaller")) {
    $src = Read-File "Content\Items\Weapons\Summoner\$staff.cs"
    if ($src -notmatch "class $staff\s*:\s*BeastStaff") {
        throw "$staff should extend BeastStaff."
    }
    if ($src -match "MinionType|ProjectileType") {
        throw "$staff is a keepsake (D-053): it no longer points at any minion."
    }
}

# --- Whip arsenal: the Summoner's own weapon, pre-HM through endgame ---------

$whipBase = Read-File "Content\Items\Weapons\Summoner\SummonerWhip.cs"
if ($whipBase -notmatch "abstract class SummonerWhip\s*:\s*ModItem" -or
    $whipBase -notmatch "SummonMeleeSpeed" -or $whipBase -notmatch "WhipProjectile") {
    throw "SummonerWhip should be the base for every whip."
}

# Pre-Hardmode whips are open to ANY Summoner (the Beast Tamer does not exist yet).
$preHardmodeWhips = @{
    "LeatherLash" = "LeatherWhipProjectile"; "ThornLash" = "ThornWhipProjectile";
    "BloodfangWhip" = "BloodfangWhipProjectile"; "MoltenLash" = "MoltenWhipProjectile"
}
foreach ($whip in $preHardmodeWhips.Keys) {
    $item = Read-File "Content\Items\Weapons\Summoner\$whip.cs"
    if ($item -notmatch "class $whip\s*:\s*SummonerWhip" -or $item -notmatch $preHardmodeWhips[$whip]) {
        throw "$whip should be a SummonerWhip shooting $($preHardmodeWhips[$whip])."
    }

    $proj = Read-File "Content\Projectiles\Summoner\$($preHardmodeWhips[$whip]).cs"
    if ($proj -notmatch "BaseEterniaWhipProjectile") {
        throw "$($preHardmodeWhips[$whip]) should extend BaseEterniaWhipProjectile."
    }
    if ($proj -match "RequiredSubclass") {
        throw "$($preHardmodeWhips[$whip]) is pre-Hardmode and must NOT be locked to a subclass."
    }
}

# Hardmode whips are Beast Tamer gear.
$hardmodeWhips = @{
    "BeastcallerWhip" = "BeastWhipProjectile"; "FeralLash" = "FeralWhipProjectile";
    "SavageLash" = "SavageWhipProjectile"; "AlphasLash" = "AlphaWhipProjectile";
    "WildmendLash" = "WildmendWhipProjectile"
}
foreach ($whip in $hardmodeWhips.Keys) {
    $item = Read-File "Content\Items\Weapons\Summoner\$whip.cs"
    if ($item -notmatch "class $whip\s*:\s*SummonerWhip" -or $item -notmatch $hardmodeWhips[$whip]) {
        throw "$whip should be a SummonerWhip shooting $($hardmodeWhips[$whip])."
    }

    $proj = Read-File "Content\Projectiles\Summoner\$($hardmodeWhips[$whip]).cs"
    if ($proj -notmatch "RequiredSubclass" -or $proj -notmatch "Beast Tamer") {
        throw "$($hardmodeWhips[$whip]) should be Beast Tamer gear."
    }
}

Write-Host "Beast Tamer source smoke test passed."

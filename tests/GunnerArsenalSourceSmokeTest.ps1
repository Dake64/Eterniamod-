$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$rangerDir = Join-Path $repoRoot "Content\Items\Weapons\Ranger"
$globalsDir = Join-Path $repoRoot "Content\Globals"

function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    return Get-Content -Raw $path
}

# --- Base + dispatch ---------------------------------------------------------

$base = Read-File (Join-Path $rangerDir "GunnerGun.cs")

if ($base -notmatch "abstract class GunnerGun\s*:\s*ModItem") {
    throw "GunnerGun should be the base ModItem for every Gunslinger firearm."
}

# Bullet weapons (so the weak points read them), with per-gun spread / bullets-per-shot and the
# FAMILY each says (2026-10-07: how it reads the weak points -- WeakPointGlobalProjectile.FamilyOf).
if ($base -notmatch "useAmmo\s*=\s*AmmoID\.Bullet") {
    throw "Gunslinger guns should fire bullets (so the weak points read them)."
}

foreach ($v in @("BulletsPerShot", "SpreadDegrees", "OnBulletHit", "public virtual GunFamily Family")) {
    if ($base -notmatch $v) {
        throw "GunnerGun should expose '$v'."
    }
}

if ($base -notmatch "GetGlobalProjectile<GunnerGunGlobalProjectile>\(\);\s*tag\.gunType = Type;\s*tag\.Special = special;") {
    throw "GunnerGun.Shoot should tag each bullet with its gun type."
}

$global = Read-File (Join-Path $globalsDir "GunnerGunGlobalProjectile.cs")
if ($global -notmatch "InstancePerEntity" -or $global -notmatch "gun\.OnBulletHit\(") {
    throw "GunnerGunGlobalProjectile should dispatch on-hit signatures to the firing gun."
}

# --- Every gun exists and extends GunnerGun ----------------------------------

$guns = @(
    "ScrapPistol", "RattlerSMG", "TwinDerringer", "Chatterbox", "HellfireRepeater",
    "MythrilRipper", "Autoloader", "TwinVortexSMG", "Suppressor", "FrostSweeper",
    "ChlorophyteAutogun", "SpectralShredder", "VortexRipper", "StormMinigun",
    "SingularityBarrage"
)

$gunSrc = @{}
foreach ($gun in $guns) {
    $src = Read-File (Join-Path $rangerDir "$gun.cs")
    if ($src -notmatch "class $gun\s*:\s*GunnerGun") {
        throw "$gun should extend GunnerGun."
    }
    $gunSrc[$gun] = $src
}

# --- Signature effects wired -------------------------------------------------

if ($gunSrc["HellfireRepeater"] -notmatch "BuffID\.OnFire") {
    throw "HellfireRepeater bullets should burn."
}

# (The Suppressor fed extra Momentum until 2026-10-07; Momentum is gone.)
foreach ($g in $guns) {
    if ($gunSrc[$g] -match "Momentum|GunnerPlayer") {
        throw "$g still speaks of Momentum or the old Dead Eye; the Gunslinger reads weak points."
    }
}

if ($gunSrc["FrostSweeper"] -notmatch "BuffID\.Frostburn") {
    throw "FrostSweeper should chill and frost-burn."
}

# Multi-bullet guns fire more than one bullet per shot.
foreach ($twin in @("TwinDerringer", "TwinVortexSMG")) {
    if ($gunSrc[$twin] -notmatch "BulletsPerShot\s*=>\s*2") {
        throw "$twin should fire two bullets per shot."
    }
}

# The endgame minigun is a hose, and the only gun after the Moon Lord (its numbers are GunDps's).
if ($gunSrc["SingularityBarrage"] -notmatch "GunFamily\.Suppression" -or $gunSrc["SingularityBarrage"] -notmatch "ItemID\.LunarBar") {
    throw "SingularityBarrage should be the endgame minigun: a hose, forged from Luminite."
}
foreach ($g in $guns) {
    if ($g -ne "SingularityBarrage" -and $gunSrc[$g] -match "ItemID\.LunarBar") { throw "$g takes Luminite; only the Singularity Barrage comes after the Moon Lord." }
}

# --- Obtention ---------------------------------------------------------------

$drops = Read-File (Join-Path $globalsDir "GunnerObtentionGlobalNPC.cs")
if ($drops -notmatch "MartianSaucerCore" -or $drops -notmatch "StormMinigun") {
    throw "Storm Minigun should drop from the Martian Saucer."
}

Write-Host "Gunslinger arsenal source smoke test passed."

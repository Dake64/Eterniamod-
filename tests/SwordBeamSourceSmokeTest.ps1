$ErrorActionPreference = "Stop"

# The Swordsman's edge weapons throw a bleeding slash so they can hit from range
# like most melee weapons. This pins:
#  - every mod bleed sword (IBleedWeapon) fires a beam whose damage is set centrally
#    through BeamDamageFactor (one knob to tune; currently full sword damage, because
#    a halved beam got floored to 1 by Terraria's defense/2 subtraction),
#  - the beam applies bleed on projectile hit (chance for any Warrior, guaranteed +
#    Crimson Trail for the Swordsman), mirroring the direct edge-hit hooks.

$repoRoot = Split-Path -Parent $PSScriptRoot
$c = Join-Path $repoRoot "Content"

$globalItem = Get-Content -Raw (Join-Path $c "Globals\EterniaGlobalItem.cs")
$warriorBleed = Get-Content -Raw (Join-Path $c "Players\WarriorBleedPlayer.cs")
$swordsman = Get-Content -Raw (Join-Path $c "Players\SwordsmanPlayer.cs")

# --- The slash is set centrally for all bleed swords, at reduced damage ---------
if ($globalItem -notmatch "public override void SetDefaults\(Item item\)" -or
    $globalItem -notmatch "item\.ModItem is IBleedWeapon" -or
    $globalItem -notmatch "item\.shoot = ModContent\.ProjectileType<CrimsonSlash>") {
    throw "EterniaGlobalItem should give every IBleedWeapon sword the CrimsonSlash (item.shoot)."
}

if ($globalItem -notmatch "ModifyShootStats" -or
    $globalItem -notmatch "BeamDamageFactor") {
    throw "EterniaGlobalItem should set the thrown beam's damage centrally (BeamDamageFactor)."
}

# --- The beam is a lesser echo before the Wall ---------------------------------------
# 2026-09-12 playtest: level 6 with the Serrated Iron Blade took a common King Slime down in
# ~11 s. Blade + full beam doubles DPS on anything both reach, and a base Warrior has no
# Crimson Trail for the beam to feed yet. 70% pre-hardmode, 100% once you are a Swordsman.
if ($globalItem -notmatch "private const float PreHardmodeBeamDamageFactor = 0\.7f;" -or
    $globalItem -notmatch "Main\.hardMode \? BeamDamageFactor : PreHardmodeBeamDamageFactor") {
    throw "The beam should deal 70% before hardmode and 100% after (PreHardmodeBeamDamageFactor, switched on Main.hardMode)."
}
# The Ripping burst: only the leading shard bites for full; the two behind it are 35%. All
# three at full meant any boss ate 300% of a beam per swing.
if ($globalItem -notmatch "int shardDamage = i == 0 \? damage : Math\.Max\(1, \(int\)\(damage \* 0\.35f\)\);") {
    throw "The Ripping burst must deal full damage on the first shard only (trailing shards 35%)."
}

# --- Bleed applies on the beam (projectile) hit, not just the swing -------------
if ($warriorBleed -notmatch "public override void OnHitNPCWithProj\(") {
    throw "WarriorBleedPlayer should roll the bleed chance on the beam's projectile hit."
}

if ($warriorBleed -notmatch "CanInflictBleed\(Player\.HeldItem\)") {
    throw "The beam bleed should be gated to holding a bleed sword (Player.HeldItem)."
}

if ($swordsman -notmatch "public override void OnHitNPCWithProj\(" -or
    $swordsman -notmatch "ApplyBleed" -or
    $swordsman -notmatch "CrimsonTrailPlayer") {
    throw "SwordsmanPlayer should apply guaranteed bleed + Crimson Trail on the beam hit too."
}

# --- Both proj hooks only act on MELEE-class projectiles ------------------------
foreach ($pair in @(
    @{ Name = "WarriorBleedPlayer"; Content = $warriorBleed },
    @{ Name = "SwordsmanPlayer";    Content = $swordsman })) {
    if ($pair.Content -notmatch "proj\.DamageType\.CountsAsClass\(DamageClass\.Melee\)") {
        throw "$($pair.Name) beam hooks should only act on melee-class projectiles."
    }
}

# --- The custom slash projectile: unique per sword + balance baked in -----------
$slash = Get-Content -Raw (Join-Path $c "Projectiles\Warrior\CrimsonSlash.cs")

if ($slash -notmatch "class CrimsonSlash\s*:\s*ModProjectile" -or
    $slash -notmatch "DamageClass\.Melee" -or
    $slash -notmatch "IBleedWeapon bleed" -or
    $slash -notmatch "bleed\.SlashColor" -or
    $slash -notmatch "bleed\.SlashScale") {
    throw "CrimsonSlash should read the firing sword's SlashColor/SlashScale so each sword is unique."
}

# Balance (short reach + low pierce) lives in the projectile now.
if ($slash -notmatch "timeLeft = \d+" -or
    $slash -notmatch "penetrate = \d+") {
    throw "CrimsonSlash should bake in the short-range/low-pierce balance."
}

# The interface exposes the per-sword slash customization.
$iface = Get-Content -Raw (Join-Path $c "Items\IBleedWeapon.cs")
if ($iface -notmatch "Color SlashColor" -or $iface -notmatch "float SlashScale") {
    throw "IBleedWeapon should expose SlashColor/SlashScale for per-sword slashes."
}

# --- Slash speed: one default on the interface, applied through it, overridable ---
# The owner played the three starter blades and asked for their slashes to be MUCH slower.
# A per-sword SlashSpeed (default 15) feeds item.shootSpeed; the three declare 8 or less
# (roughly half; the Rapier's Lance style still multiplies its own by 1.7 at spawn).
if ($iface -notmatch "float SlashSpeed => 15f;") {
    throw "IBleedWeapon should declare the default slash speed (SlashSpeed => 15f)."
}
if ($globalItem -notmatch "item\.shootSpeed = bleed\.SlashSpeed;" -or
    $globalItem -match "item\.shootSpeed = \d") {
    throw "EterniaGlobalItem must take the slash speed from the sword (bleed.SlashSpeed), not a literal."
}
$warriorDir = Join-Path $repoRoot "Content\Items\Weapons\Warrior"
foreach ($starter in @("TrainingBlade", "SerratedIronBlade", "SilverlightRapier")) {
    $src = Get-Content -Raw (Join-Path $warriorDir "$starter.cs")
    if ($src -notmatch "public float SlashSpeed => (\d+(?:\.\d+)?)f;") {
        throw "$starter should override SlashSpeed: the owner asked for a much slower slash on the starter blades."
    }
    $speed = [double]$Matches[1]
    if ($speed -gt 8) {
        throw "$starter SlashSpeed is $speed; the starter blades were tuned to 8 or less (about half the 15 default)."
    }
}

# Every signature sword actually overrides the slash colour (unique look).
$warriorDir = Join-Path $repoRoot "Content\Items\Weapons\Warrior"
$swords = Get-ChildItem $warriorDir -Filter *.cs
$overrides = 0
foreach ($s in $swords) {
    if ((Get-Content -Raw $s.FullName) -match "SlashColor => new Color\(") { $overrides++ }
}
if ($overrides -lt 16) {
    throw "Expected every Warrior bleed sword to override SlashColor (found $overrides)."
}

Write-Host "Sword beam source smoke test passed."

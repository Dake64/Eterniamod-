$ErrorActionPreference = "Stop"

# The Cursed Mage runs in two phases:
#  Before the promotion (a Mage with Dark Ritual): only Cursed Energy, with a FIXED regen. No
#    Corruption/Burst.
#  Hardmode (promoted Cursed Mage): Corruption (0-200), carried by what you WEAR since
#    2026-09-30, drives energy regen and boosts magic damage/speed, at the cost of
#    defense/max-life/damage-taken and a Collapse at the top. Cursed Burst spends ALL of it for
#    power that scales with it (and a life drain while it runs) + refunds energy, and it climbs
#    back to what you wear.

$repoRoot = Split-Path -Parent $PSScriptRoot
$player = Get-Content -Raw (Join-Path $repoRoot "Content\Players\CursedMagePlayer.cs")

# --- Two gates: Mage-wide energy vs promoted Cursed Mage ----------------------
if ($player -notmatch "public bool IsActiveMage\(" -or
    $player -notmatch "public bool IsActiveCursedMage\(") {
    throw "CursedMagePlayer should expose IsActiveMage (energy) and IsActiveCursedMage (corruption/burst)."
}

# Corruption is gated to the promoted Cursed Mage (pre-hardmode it is 0).
if ($player -notmatch "TotalCorruption\s*=>[\s\S]*IsActiveCursedMage\(\)") {
    throw "TotalCorruption must be 0 unless the player is a promoted Cursed Mage."
}

# Pre-hardmode returns early before any corruption handling (the climb back after a Burst).
if ($player -notmatch "if \(!cursedMage\)\s*\{\s*return;\s*\}\s*Regrow\(\);") {
    throw "Pre-hardmode should skip all corruption/burst handling."
}

# --- Corruption reward + risk ------------------------------------------------
$effects = [regex]::Match(
    $player,
    "private void HandleCorruptionEffects\([\s\S]+?\n {8}\}",
    [System.Text.RegularExpressions.RegexOptions]::Singleline).Value
if ($effects -notmatch "GetDamage\(DamageClass\.Magic\)" -or
    $effects -notmatch "GetAttackSpeed\(DamageClass\.Magic\)") {
    throw "Corruption should reward magic damage and cast speed."
}
if ($effects -notmatch "statDefense" -or
    $effects -notmatch "statLifeMax2" -or
    $effects -notmatch "endurance") {
    throw "Corruption should cost defense, max life and damage taken (risk)."
}
# The stats are set in PostUpdateEquips, before the frame's cast (2026-09-18): a stat written
# in PostUpdate reached the tooltip and never a bolt (the Fighter's Combo had the same fault).
$equips = [regex]::Match(
    $player,
    "public override void PostUpdateEquips\([\s\S]+?\n {8}\}",
    [System.Text.RegularExpressions.RegexOptions]::Singleline).Value
if ($equips -notmatch "if \(!IsActiveCursedMage\(\)\)" -or $equips -notmatch "HandleCorruptionEffects\(\);") {
    throw "The Corruption's stats must be applied in PostUpdateEquips (gated to the Cursed Mage), not PostUpdate."
}
$post = [regex]::Match(
    $player,
    "public override void PostUpdate\(\)[\s\S]+?\n {8}\}",
    [System.Text.RegularExpressions.RegexOptions]::Singleline).Value
if ($post -match "HandleCorruptionEffects\(\)") {
    throw "PostUpdate must not apply the Corruption's stats (they would reach the tooltip and never a bolt)."
}
# The Collapse is a DRAIN (2026-09-24): it was a Player.Hurt every half second, twelve damage
# that defense cut to one and that handed out the mercy frames of a real hit -- held at the top,
# the Cursed Mage was nearly untouchable. CursedCorruptionSourceSmokeTest pins the drain itself.
$collapse = [regex]::Match(
    $player,
    "public override void UpdateBadLifeRegen\(\)[\s\S]+?\n {8}\}",
    [System.Text.RegularExpressions.RegexOptions]::Singleline).Value
if ($collapse -notmatch "int drain = Collapsing \? CursedCorruption\.CollapseLifeRegen : 0;" -or $collapse -notmatch "Player\.lifeRegen -= drain;") {
    throw "Extreme corruption should cause a Cursed Collapse: a life drain in UpdateBadLifeRegen."
}
if ($player -match "Player\.Hurt\(") {
    throw "The Collapse must not be a Player.Hurt (defense cuts it to one, and every tick hands out invincibility frames)."
}

# --- Cursed Burst: spend the corruption for power, and pay for it -------------
# It was an explosion around you until 2026-10-01; the owner wanted the power in YOUR hands: "que
# la habilidad cuando se gaste te de mucho daño pero recibas una penalizacion por manejar ese
# poder". CursedCorruptionSourceSmokeTest pins the numbers he chose.
$corruptionNumbers = Get-Content -Raw (Join-Path $repoRoot "Content\Progression\CursedCorruption.cs")
$burst = [regex]::Match(
    $player,
    "public void ActivateBurst\([\s\S]+?\n {8}\}",
    [System.Text.RegularExpressions.RegexOptions]::Singleline).Value
if ($burst -notmatch "CursedCorruption\.Power\(corruption, tier, bonus\)" -or $corruptionNumbers -notmatch "return points \* PowerPerPoint") {
    throw "The Cursed Burst's power should scale with the corruption spent."
}
if ($burst -match "SimpleStrikeNPC") {
    throw "The Cursed Burst strikes nothing: its power is your magic damage while it runs."
}
# It spends ALL of it, what you wear included, and it climbs back (Residual Malice, a deep Curse
# node, keeps a quarter of what went off).
if ($burst -notmatch 'spentCorruption = WornCorruption - \(HasCurse\("Residual Malice"\) \? corruption / 4 : 0\);' -or $burst -notmatch "GainEnergy\(") {
    throw "The Cursed Burst should spend the corruption and refund energy."
}

# --- The Curse passive tree shapes the mechanic ------------------------------
# Nodes keep their flat magic stat in EterniaStatsPlayer, and ALSO reshape the
# corruption mechanic here (read via HasCurse).
if ($player -notmatch "public bool HasCurse\(") {
    throw "CursedMagePlayer should expose HasCurse to let the Curse tree shape the mechanic."
}
foreach ($node in @("Dark Ritual",     # +energy regen
                    "Cursed Blood",     # more damage per corruption
                    "Doom Bringer",     # more cast speed per corruption
                    "Withering Curse",  # less defense loss
                    "Soul Rot",         # less max-life loss
                    "Blight",           # bigger burst
                    "Malediction")) {   # more refund + later collapse
    if ($player -notmatch ('HasCurse\("' + [regex]::Escape($node) + '"\)')) {
        throw "The Curse tree node '$node' should shape the corruption mechanic in CursedMagePlayer."
    }
}

Write-Host "Cursed Mage mechanic source smoke test passed."

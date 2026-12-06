$ErrorActionPreference = "Stop"

# THE DUEL FAMILY (2026-10-07, the Gunslinger pass; the owner: "haz todo lo necesario para tener la
# subclase lista"): the Gunslinger's accessories are ONE family with two combined tiers, the mirror
# of the Hunt, the Well, the Hex and the Element:
#
#   Recoil Damper -+- Hot Streak Rig -----+
#                  +- Dead Eye Regulator -+- Quickdraw Holster -+
#   Eternal Sight ------------------------------------------------+- Covenant of the Duel
#
# The Damper is the SIGHT (the points bigger), the Rig the RHYTHM's scar (shorter), the Regulator
# the KEY (Dead Eye resting less, the verbs longer). A combined piece gives what its parts gave in
# ONE slot -- the Damper counted once -- plus its own gift (the holster: Dead Eye a second less; the
# covenant: the called shot harder), and refuses to be equipped next to anything it absorbs. The
# two covenants carry the Eternal Sight, so they refuse each other.
#
# What it replaced: three loose pieces that fed MOMENTUM (gone with the Gunner), the Damper wearable
# beside both pieces forged from it, and no combined tier at all.

$repoRoot = Split-Path -Parent $PSScriptRoot
$accDir = Join-Path $repoRoot "Content\Items\Accessories"
function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    Get-Content -Raw $path
}

$family  = Read-File (Join-Path $repoRoot "Content\Items\DuelFamily.cs")
$damper  = Read-File (Join-Path $accDir "RecoilDamper.cs")
$rig     = Read-File (Join-Path $accDir "HotStreakRig.cs")
$reg     = Read-File (Join-Path $accDir "DeadEyeRegulator.cs")
$holster = Read-File (Join-Path $accDir "QuickdrawHolster.cs")
$sight   = Read-File (Join-Path $accDir "EternalSight.cs")
$coven   = Read-File (Join-Path $accDir "DuelCovenant.cs")
$player  = Read-File (Join-Path $repoRoot "Content\Players\GunslingerPlayer.cs")
$bullets = Read-File (Join-Path $repoRoot "Content\Globals\WeakPointGlobalProjectile.cs")

# --- The parts, so the sums below stay sums ---------------------------------------------------------
if ($damper -notmatch "player\.GetModPlayer<GunslingerPlayer>\(\)\.AccRadiusMult \+= 0\.15f;\s*player\.GetAttackSpeed\(DamageClass\.Ranged\) \+= 0\.05f;") {
    throw "Recoil Damper: the points 15% bigger, +5% ranged attack speed."
}
$damperShare = "gunslinger\.AccRadiusMult \+= 0\.15f;\s*player\.GetAttackSpeed\(DamageClass\.Ranged\) \+= 0\.05f;"
foreach ($half in @(@{ N = "HotStreakRig"; S = $rig }, @{ N = "DeadEyeRegulator"; S = $reg })) {
    if ($half.S -notmatch ("// The Damper's share\s*" + $damperShare)) { throw "$($half.N) gives what the Damper gave (it absorbs it)." }
}
$rigOwn = "gunslinger\.AccScarMult \*= 0\.80f;\s*player\.GetDamage\(DamageClass\.Ranged\) \+= 0\.06f;"
$regOwn = "gunslinger\.AccRestCut \+= 60;\s*gunslinger\.AccEffectMult \+= 0\.15f;\s*player\.GetCritChance\(DamageClass\.Ranged\) \+= 6f;"
if ($rig -notmatch ("// The rig's own\s*" + $rigOwn)) { throw "Hot Streak Rig: points scar 20% shorter, +6% ranged damage." }
if ($reg -notmatch ("// The regulator's own\s*" + $regOwn)) { throw "Dead Eye Regulator: Dead Eye 1 s less (2 s until the balance pass made the called shot the payoff), verbs 15% longer, +6% ranged crit." }

# --- The combined pieces give what their parts gave, in one slot, plus their own -------------------
if ($holster -notmatch ("// The Damper's share, once\s*" + $damperShare) -or
    $holster -notmatch ("// The Rig's share\s*" + $rigOwn) -or
    $holster -notmatch ("// The Regulator's share\s*" + $regOwn) -or
    $holster -notmatch "// The holster's own\s*gunslinger\.AccRestCut \+= 60;") {
    throw "The Quickdraw Holster carries the Damper once, the Rig and the Regulator, and adds its own: Dead Eye a second less."
}
# The covenant: the Holster's and the Sight's, summed -- 0.15 + 0.15, 0.15 + 0.10, 6% + 14%, 6 + 8.
if ($sight -notmatch 'gunslinger\.AccRadiusMult \+= 0\.15f;' -or $sight -notmatch 'gunslinger\.AccEffectMult \+= 0\.10f;' -or
    $sight -notmatch 'player\.GetDamage\(DamageClass\.Ranged\) \+= 0\.14f;' -or $sight -notmatch 'player\.GetCritChance\(DamageClass\.Ranged\) \+= 8f;') {
    throw "The Eternal Sight changed; the Covenant of the Duel copies its share -- update both."
}
foreach ($pin in @(
    'gunslinger\.AccRadiusMult \+= 0\.30f;', 'gunslinger\.AccScarMult \*= 0\.80f;', 'gunslinger\.AccRestCut \+= 120;', 'gunslinger\.AccEffectMult \+= 0\.25f;',
    'player\.GetAttackSpeed\(DamageClass\.Ranged\) \+= 0\.05f;', 'player\.GetDamage\(DamageClass\.Ranged\) \+= 0\.20f;', 'player\.GetCritChance\(DamageClass\.Ranged\) \+= 14f;',
    'energy\.AccHeatPerShotMult \*= 0\.85f;', 'energy\.AccDischargePower \+= 0\.10f;', 'archer\.AccFocusRegenMult \*= 1\.30f;', 'archer\.AccPerfectDamage \+= 0\.15f;',
    "// The covenant's own\s*gunslinger\.AccCalledDamage \+= 0\.20f;")) {
    if ($coven -notmatch $pin) { throw "The Covenant of the Duel must carry '$pin' (the sum of its parts and the Sight's gifts, plus its own)." }
}

# --- Forged FROM their parts, at their tier -----------------------------------------------------------
if ($damper -notmatch 'ItemID\.Shackle' -or $damper -notmatch 'TileID\.Anvils') { throw "The Recoil Damper is pre-hardmode (a Shackle, iron and leather at an anvil)." }
if ($rig -notmatch 'AddIngredient<RecoilDamper>\(1\)' -or $rig -notmatch 'ItemID\.RangerEmblem' -or $rig -notmatch 'ItemID\.SoulofMight') { throw "The Hot Streak Rig is the Damper with a Ranger Emblem and Souls of Might." }
if ($reg -notmatch 'AddIngredient<RecoilDamper>\(1\)' -or $reg -notmatch 'ItemID\.HallowedBar' -or $reg -notmatch 'ItemID\.SoulofSight') { throw "The Dead Eye Regulator is the Damper with Hallowed bars and Souls of Sight (before Plantera)." }
if ($reg -match 'SniperScope') { throw "The Sniper Scope comes after Plantera; the Regulator is a rung before it." }
if ($holster -notmatch 'AddIngredient<HotStreakRig>\(1\)' -or $holster -notmatch 'AddIngredient<DeadEyeRegulator>\(1\)' -or $holster -notmatch 'ItemID\.ShroomiteBar') { throw "The Quickdraw Holster is forged from the Rig and the Regulator, after Plantera (Shroomite)." }
if ($coven -notmatch 'AddIngredient<QuickdrawHolster>\(1\)' -or $coven -notmatch 'AddIngredient<EternalSight>\(1\)' -or $coven -notmatch 'TileID\.LunarCraftingStation') { throw "The Covenant of the Duel is forged from the Holster and the Eternal Sight at the Ancient Manipulator." }

# --- Absorption, both directions; the two covenants refuse each other ---------------------------------
if ($family -notmatch '!Absorbs\(equipped\.type, incoming\.type\) && !Absorbs\(incoming\.type, equipped\.type\)') { throw "DuelFamily checks absorption in both directions." }
$absorbs = [regex]::Match($family, "private static bool Absorbs\(int whole, int part\)(.*?)\n        \}", 'Singleline').Groups[1].Value
if ($absorbs -notmatch 'ItemType<HotStreakRig>\(\) \|\| whole == ModContent\.ItemType<DeadEyeRegulator>\(\)\)\s*\{\s*return part == ModContent\.ItemType<RecoilDamper>\(\);') { throw "The Rig and the Regulator must absorb the Damper." }
foreach ($part in @("RecoilDamper", "HotStreakRig", "DeadEyeRegulator")) {
    if ($absorbs -notmatch "whole == ModContent\.ItemType<QuickdrawHolster>\(\)\)\s*\{[^}]*?ItemType<$part>\(\)") { throw "The Quickdraw Holster must absorb $part." }
}
foreach ($part in @("RecoilDamper", "HotStreakRig", "DeadEyeRegulator", "QuickdrawHolster", "EternalSight", "HuntCovenant")) {
    if ($absorbs -notmatch "whole == ModContent\.ItemType<DuelCovenant>\(\)\)\s*\{[^}]*?ItemType<$part>\(\)") { throw "The Covenant of the Duel must refuse $part." }
}
foreach ($member in @(@{ N = "RecoilDamper"; S = $damper }, @{ N = "HotStreakRig"; S = $rig }, @{ N = "DeadEyeRegulator"; S = $reg }, @{ N = "QuickdrawHolster"; S = $holster }, @{ N = "DuelCovenant"; S = $coven }, @{ N = "EternalSight"; S = $sight })) {
    if ($member.S -notmatch 'DuelFamily\.CanEquipTogether\(equippedItem, incomingItem\)') { throw "$($member.N) must route CanAccessoryBeEquippedWith through DuelFamily." }
}

# --- The weak points read every hook the family pulls -----------------------------------------------
foreach ($pin in @('public float SpotRadiusMult => AccRadiusMult \*', 'WeakPointRules\.ScarFor\(AccScarMult\)', 'WeakPointRules\.RestFor\(MechanicTier\.Current\(\), AccRestCut\)', '\* AccEffectMult')) {
    if ($player -notmatch $pin) { throw "GunslingerPlayer must read every hook the family pulls ('$pin')." }
}
if ($bullets -notmatch '\(1f \+ gunslinger\.AccCalledDamage\);') { throw "The called shot must read AccCalledDamage (the covenant's own)." }

# --- Their own sprites, from the generator -------------------------------------------------------------
foreach ($name in @("RecoilDamper", "HotStreakRig", "DeadEyeRegulator", "QuickdrawHolster", "DuelCovenant")) {
    if (-not (Test-Path (Join-Path $accDir "$name.png"))) { throw "$name.png is missing; run tools\gen_items.ps1." }
}
$gen = Read-File (Join-Path $repoRoot "tools\gen_items.ps1")
foreach ($rule in @(@{ N = "QuickdrawHolster"; K = "bracer" }, @{ N = "DuelCovenant"; K = "medal" })) {
    $line = "elseif (`$n -match '$($rule.N)') { `$k='$($rule.K)' }"
    if ($gen -notmatch [regex]::Escape($line)) { throw "tools\gen_items.ps1 must draw $($rule.N) as its own shape ($($rule.K))." }
    if ($gen.IndexOf($line) -gt $gen.IndexOf("elseif (`$n -match 'Covenant')")) { throw "$($rule.N)'s rule must come before the generic Covenant rule." }
}

$hjson = Read-File (Join-Path $repoRoot "en-US.hjson")
foreach ($name in @("RecoilDamper", "HotStreakRig", "DeadEyeRegulator", "QuickdrawHolster", "DuelCovenant")) {
    if ($hjson -notmatch "$name\s*:\s*\{" -and $hjson -notmatch "$name\.DisplayName") { throw "en-US.hjson has no entry for $name." }
}
if ($hjson -match "Momentum (bleeds|builds)|Reach Dead Eye") { throw "A duel tooltip still promises Momentum." }

Write-Host "Duel family source smoke test passed."

$ErrorActionPreference = "Stop"

# The Crimson Trail accessory FAMILY (owner, 2026-09-13: "que tal si todos los accesorios los
# juntamos en uno"): two combined tiers that give what their parts gave in ONE slot -- the freed
# slots are the reward -- and refuse to be worn beside the parts they absorb, because every Trail
# multiplier in the mod multiplies and a part worn next to its whole would count twice.
#
#   Band -> Sigil / Chalice -> Crimson Reliquary -> (+ Eternal Bulwark) Sanguine Covenant

$repoRoot = Split-Path -Parent $PSScriptRoot
$accDir = Join-Path $repoRoot "Content\Items\Accessories"

function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    return Get-Content -Raw $path
}
function Mult($src, $name) {
    $m = [regex]::Match($src, "AccTrailGainMult \*= ([\d.]+)f")
    if (-not $m.Success) { throw "$name should multiply AccTrailGainMult." }
    return [double]$m.Groups[1].Value
}

$band   = Read-File (Join-Path $accDir "BloodletterBand.cs")
$sigil  = Read-File (Join-Path $accDir "HemophageSigil.cs")
$chal   = Read-File (Join-Path $accDir "CrimsonChalice.cs")
$bulw   = Read-File (Join-Path $accDir "EternalBulwark.cs")
$reliq  = Read-File (Join-Path $accDir "CrimsonReliquary.cs")
$coven  = Read-File (Join-Path $accDir "SanguineCovenant.cs")
$family = Read-File (Join-Path $repoRoot "Content\Items\CrimsonTrailFamily.cs")
$hjson  = Read-File (Join-Path $repoRoot "en-US.hjson")
$gen    = Read-File (Join-Path $repoRoot "tools\gen_items.ps1")

# --- 1. A combined piece gives its parts' numbers, never more --------------------------------

$mSigil = Mult $sigil "HemophageSigil"; $mChal = Mult $chal "CrimsonChalice"; $mBulw = Mult $bulw "EternalBulwark"
$mReliq = Mult $reliq "CrimsonReliquary"; $mCoven = Mult $coven "SanguineCovenant"

if ($mReliq -gt ($mSigil * $mChal) + 0.001) {
    throw "The Reliquary's Trail multiplier ($mReliq) must not exceed Sigil x Chalice ($($mSigil * $mChal)); the freed slot is the reward, not more numbers."
}
if ($mReliq -lt ($mSigil * $mChal) - 0.05) {
    throw "The Reliquary should give roughly what Sigil + Chalice gave ($($mSigil * $mChal)); found $mReliq."
}
if ($mCoven -gt ($mReliq * $mBulw) + 0.001) {
    throw "The Covenant's Trail multiplier ($mCoven) must not exceed Reliquary x Bulwark ($($mReliq * $mBulw))."
}
if ($mCoven -lt ($mReliq * $mBulw) - 0.06) {
    throw "The Covenant should give roughly what Reliquary + Bulwark gave ($($mReliq * $mBulw)); found $mCoven."
}

# The rest of what the parts gave, carried over.
foreach ($pin in @(
    @{ S = $reliq; N = "CrimsonReliquary"; P = 'GetDamage\(DamageClass\.Melee\) \+= 0\.05f' },
    @{ S = $reliq; N = "CrimsonReliquary"; P = 'GetCritChance\(DamageClass\.Melee\) \+= 12f' },
    @{ S = $reliq; N = "CrimsonReliquary"; P = 'player\.lifeRegen \+= 2' },
    @{ S = $coven; N = "SanguineCovenant"; P = 'GetDamage\(DamageClass\.Melee\) \+= 0\.17f' },
    @{ S = $coven; N = "SanguineCovenant"; P = 'player\.statDefense \+= 12' },
    @{ S = $coven; N = "SanguineCovenant"; P = 'fighter\.AccBonusMaxCombo \+= 5' },
    @{ S = $coven; N = "SanguineCovenant"; P = 'guardian\.AccAuraDamage \+= 0\.20f' })) {
    if ($pin.S -notmatch $pin.P) { throw "$($pin.N) should carry over '$($pin.P)' from its parts." }
}

# --- 2. Forged FROM the parts, at the right bench ---------------------------------------------

if ($reliq -notmatch 'AddIngredient<HemophageSigil>\(1\)' -or $reliq -notmatch 'AddIngredient<CrimsonChalice>\(1\)' -or
    $reliq -notmatch 'TileID\.MythrilAnvil') {
    throw "The Crimson Reliquary is forged from the Sigil and the Chalice at the Mythril Anvil."
}
if ($coven -notmatch 'AddIngredient<CrimsonReliquary>\(1\)' -or $coven -notmatch 'AddIngredient<EternalBulwark>\(1\)' -or
    $coven -notmatch 'TileID\.LunarCraftingStation') {
    throw "The Sanguine Covenant is forged from the Reliquary and the Eternal Bulwark at the Ancient Manipulator."
}

# --- 3. Never worn beside a part it absorbs, in BOTH directions -----------------------------

if ($family -notmatch 'public static bool CanEquipTogether\(Item equipped, Item incoming\) =>\s*!Absorbs\(equipped\.type, incoming\.type\) && !Absorbs\(incoming\.type, equipped\.type\);') {
    throw "CrimsonTrailFamily.CanEquipTogether must refuse in both directions (the hook is asked of the equipped AND the incoming item)."
}
$absorbs = [regex]::Match($family, "private static bool Absorbs\(int whole, int part\)(.*?)\n        \}", 'Singleline').Groups[1].Value
foreach ($part in @("BloodletterBand", "HemophageSigil", "CrimsonChalice")) {
    if ($absorbs -notmatch "ItemType<CrimsonReliquary>\(\)[\s\S]*?ItemType<$part>\(\)") { throw "The Reliquary must absorb $part." }
}
foreach ($part in @("BloodletterBand", "HemophageSigil", "CrimsonChalice", "CrimsonReliquary", "EternalBulwark")) {
    if ($absorbs -notmatch "ItemType<SanguineCovenant>\(\)[\s\S]*?ItemType<$part>\(\)") { throw "The Covenant must absorb $part." }
}
foreach ($member in @(
    @{ N = "BloodletterBand"; S = $band }, @{ N = "HemophageSigil"; S = $sigil }, @{ N = "CrimsonChalice"; S = $chal },
    @{ N = "EternalBulwark"; S = $bulw }, @{ N = "CrimsonReliquary"; S = $reliq }, @{ N = "SanguineCovenant"; S = $coven })) {
    # The Bulwark sits in BOTH families (each covenant contains it), so its hook ANDs the two.
    if ($member.S -notmatch 'CanAccessoryBeEquippedWith\(Item equippedItem, Item incomingItem, Player player\) =>\s*CrimsonTrailFamily\.CanEquipTogether\(equippedItem, incomingItem\)') {
        throw "$($member.N) must route CanAccessoryBeEquippedWith through CrimsonTrailFamily."
    }
}

# --- 4. Named, described, drawn -------------------------------------------------------------

foreach ($item in @("CrimsonReliquary", "SanguineCovenant")) {
    $block = [regex]::Match($hjson, "(?m)^\s*$item\s*:\s*\{([^}]*)\}").Groups[1].Value
    if ($block -notmatch "(?m)^\s*DisplayName\s*:\s*\S" -or $block -notmatch "(?m)^\s*Tooltip\s*:") {
        throw "$item needs a DisplayName and a Tooltip in en-US.hjson."
    }
    if ($block -notmatch "Will not be worn beside the pieces it was forged from") {
        throw "$item's tooltip should say it refuses its own parts, or the refusal looks like a bug."
    }
    if (-not (Test-Path (Join-Path $accDir "$item.png"))) { throw "$item.png is missing; run tools\gen_items.ps1." }
}

# --- 5. The icon generator stays deterministic -----------------------------------------------
# Adding the family's palette exposed that Windows PowerShell's Sort-Object is not stable: the
# tie order among same-length keys shifted and unrelated icons changed. Ties now go to the
# first DECLARED key, by hand, so a new material can never repaint an old item.
if ($gen -match 'Sort-Object -Property Length') {
    throw "gen_items.ps1 must not order palette keys with Sort-Object (unstable ties); MatchKey walks the [ordered] tables."
}
if ($gen -notmatch 'function MatchKey\(\$name,\$table\)' -or $gen -notmatch 'if \(\$k\.Length -le \$bestLen\) \{ continue \}') {
    throw "gen_items.ps1 should pick the longest key and, on a tie, the first declared."
}

Write-Host "Crimson Trail family source smoke test passed (Reliquary x$mReliq of x$([Math]::Round($mSigil * $mChal, 3)); Covenant x$mCoven of x$([Math]::Round($mReliq * $mBulw, 3)))."

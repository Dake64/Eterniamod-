$ErrorActionPreference = "Stop"

# ONLY CURSE SPELLS DRAW ON CURSED ENERGY (2026-09-30). The owner: "haz que algunas del vanilla sean
# de energia maldita solo las que tengan el aspecto de eso", and of three ways to treat every other
# magic weapon he chose "solo las malditas". Once Dark Ritual turns a Mage's mana into Cursed Energy:
#   1. the curse spells are the mod's curse weapons (ICurseWeapon: the twelve and the promotion's
#      tome) and fourteen vanilla spells that look cursed (evil biomes, demons, shadows, the dead);
#   2. every other magic weapon does not cast, and its tooltip says why; the vanilla curses say they
#      run on it and price themselves in it;
#   3. nothing changes for any other Soul.

$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-File($relative) {
    $path = Join-Path $repoRoot $relative
    if (-not (Test-Path $path)) { throw "Missing expected file: $relative" }
    return Get-Content -Raw $path
}

$arsenal = Read-File "Content\Progression\CurseArsenal.cs"
$global  = Read-File "Content\Globals\CurseArsenalGlobalItem.cs"
$tome    = Read-File "Content\Items\Weapons\Magic\CursedApprenticeTome.cs"
$weapon  = Read-File "Content\Items\Weapons\Magic\CurseWeapon.cs"
$readout = Read-File "Content\UI\CursedCorruptionUI.cs"

# --- 1. Who is a curse spell ----------------------------------------------------------------------
$vanilla = @("Vilethorn", "CrimsonRod", "DemonScythe", "BookofSkulls",
             "CursedFlames", "ClingerStaff", "GoldenShower", "SoulDrain", "UnholyTrident", "ShadowFlameHexDoll",
             "ShadowbeamStaff", "SpectreStaff", "BatScepter", "InfernoFork")
$set = [regex]::Match($arsenal, 'VanillaCurses = new HashSet<int>\s*\{([\s\S]*?)\};').Groups[1].Value
$listed = @([regex]::Matches($set, 'ItemID\.(\w+)') | ForEach-Object { $_.Groups[1].Value })
if ($listed.Count -ne $vanilla.Count) { throw "The vanilla curse spells are the fourteen the owner took; the set lists $($listed.Count)." }
foreach ($v in $vanilla) {
    if ($listed -notcontains $v) { throw "ItemID.$v is one of the vanilla curse spells." }
}
if ($arsenal -notmatch 'public static bool IsCurseSpell\(Item item\) =>\s*item != null && !item\.IsAir && \(item\.ModItem is ICurseWeapon \|\| VanillaCurses\.Contains\(item\.type\)\);') {
    throw "A curse spell is a mod curse weapon (ICurseWeapon) or one of the vanilla curses."
}
if ($weapon -notmatch 'public abstract class CurseWeapon : ModItem, ICurseWeapon' -or $tome -notmatch 'public class CursedApprenticeTome : ModItem, ICurseWeapon') {
    throw "The twelve curse weapons and the promotion's tome are curse spells (ICurseWeapon)."
}

# --- 2. Every other magic weapon stays quiet for a Soul whose mana is Cursed Energy ---------------
$barred = [regex]::Match($arsenal, 'public static bool IsBarredFor\(Player player, Item item\) =>[\s\S]+?;').Value
if ($barred -notmatch 'item\.damage > 0' -or $barred -notmatch 'CountsAsClass\(DamageClass\.Magic\)' -or $barred -notmatch '!IsCurseSpell\(item\)' -or $barred -notmatch 'GetModPlayer<CursedMagePlayer>\(\)\.EnergyUnlocked') {
    throw "A magic weapon that is no curse does not cast for a Soul whose mana is Cursed Energy -- and only for that Soul."
}
if ($global -notmatch 'public override bool CanUseItem\(Item item, Player player\) =>\s*!CurseArsenal\.IsBarredFor\(player, item\);') {
    throw "CurseArsenalGlobalItem.CanUseItem refuses what CurseArsenal bars."
}
if ($global -notmatch '!player\.GetModPlayer<CursedMagePlayer>\(\)\.EnergyUnlocked' -or
    $global -notmatch 'mana\.Text = \$"Uses \{player\.GetManaCost\(item\)\} Cursed Energy";' -or
    $global -notmatch '"EterniaCurseSpell", CurseText' -or $global -notmatch '"EterniaCurseBarred", BarredText') {
    throw "For a Soul whose mana is Cursed Energy the tooltips say it: a vanilla curse prices itself in Cursed Energy and says it runs on it; any other magic weapon says why it will not cast."
}

# --- 3. The flask stays up with any curse spell in hand -----------------------------------------
if ($readout -notmatch 'bool holdingCurse = CurseArsenal\.IsCurseSpell\(player\.HeldItem\);') {
    throw "The Corruption readout counts every curse spell in hand, the vanilla ones and the tome included."
}

# --- 4. The Ritualist set's Shadowflame reaches every curse spell (2026-09-30) ---------------------
# The owner chose "Llama Sombría" for the pre-hardmode set: whatever a curse spell fires leaves
# Shadowflame -- the vanilla curses too, and what their projectiles spawn (a Vilethorn's thorns, a
# Crimson Rod's rain) -- while the set is worn. The projectile remembers where it came from.
$tag = Read-File "Content\Globals\CurseSpellGlobalProjectile.cs"
$cursed = Read-File "Content\Players\CursedMagePlayer.cs"
if ($tag -notmatch 'public override bool InstancePerEntity => true;' -or
    $tag -notmatch 'source is EntitySource_ItemUse use && CurseArsenal\.IsCurseSpell\(use\.Item\)' -or
    $tag -notmatch 'source is EntitySource_Parent parent && parent\.Entity is Projectile from' -or
    $tag -notmatch 'fromCurse\.FromCurseSpell') {
    throw "A projectile is from a curse spell when a curse spell fired it, or a projectile from one spawned it."
}
if ($tag -notmatch 'if \(!FromCurseSpell' -or
    $tag -notmatch 'GetModPlayer<CursedMagePlayer>\(\)\.RitualShadowflame' -or
    $tag -notmatch 'target\.AddBuff\(BuffID\.ShadowFlame, CursedMagePlayer\.RitualShadowflameTicks\);') {
    throw "With the Ritualist set on, what a curse spell fired leaves Shadowflame on what it hits -- and nothing else does."
}
if ($cursed -notmatch 'public bool RitualShadowflame;' -or $cursed -notmatch 'RitualShadowflame = false;') {
    throw "RitualShadowflame is set by the armour every frame and reset with the other hooks."
}

Write-Host "Curse spells source smoke test passed."

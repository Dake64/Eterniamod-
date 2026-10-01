$ErrorActionPreference = "Stop"

# THE CURSE'S FIRST NODE TURNS THE MANA INTO CURSED ENERGY (2026-09-30). The owner: "me gustaria
# que el primer nodo del arbol de pasivas te desbloquie la energia maldita (tu mana cambia de color
# a un color morado de corrupcion, y en vez de estrellas con gotas)". Until then Cursed Energy was a
# pool of 100 beside the mana that every Mage held from the start, shown in a bar over the head.
# What this pins:
#   1. Dark Ritual unlocks it; the promoted Cursed Mage always holds it; a Mage promoted to another
#      path keeps a mana of its own.
#   2. The Energy IS the mana (one pool, the mana's max), not a second number beside it.
#   3. It refills at the curse's rate: vanilla's mana regeneration is held off while it is unlocked.
#   4. No curse spell casts without it, and the tooltip says why.
#   5. The HUD: the mana display's textures become purple drops in Classic, Fancy and Bars, the
#      life display untouched, every replacement the size of the texture it replaces.

Add-Type -AssemblyName System.Drawing
$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-File($relative) {
    $path = Join-Path $repoRoot $relative
    if (-not (Test-Path $path)) { throw "Missing expected file: $relative" }
    return Get-Content -Raw $path
}

function Get-Block($source, $signature) {
    return [regex]::Match(
        $source,
        [regex]::Escape($signature) + "[\s\S]+?\n {8}\}",
        [System.Text.RegularExpressions.RegexOptions]::Singleline).Value
}

$player   = Read-File "Content\Players\CursedMagePlayer.cs"
$weapon   = Read-File "Content\Items\Weapons\Magic\CurseWeapon.cs"
$registry = Read-File "Content\Passives\PassiveRegistry.cs"
$overlay  = Read-File "Content\UI\CursedEnergyOverlay.cs"
$readout  = Read-File "Content\UI\CursedCorruptionUI.cs"
$gen      = Read-File "tools\gen_energy_hud.ps1"

# --- 1. Who holds it ---------------------------------------------------------------------------
if ($player -notmatch 'public const string UnlockNode = "Dark Ritual";') { throw "The Cursed Energy is unlocked by Dark Ritual, the Curse branch's first node." }
if ($player -notmatch 'public bool EnergyUnlocked =>\s*IsActiveMage\(\) && CursePathOpen\(\) && \(IsActiveCursedMage\(\) \|\| HasCurse\(UnlockNode\)\);') {
    throw "EnergyUnlocked: a Mage whose Curse path is open, holding Dark Ritual (or the promoted Cursed Mage)."
}
$path = Get-Block $player "private bool CursePathOpen()"
if ($path -notmatch 'subclass == "Cursed Mage" \|\|\s*!ClassPromotionRules\.IsPromotionForSoul\(SoulId\.Mage, subclass\)') {
    throw "A Mage promoted to another path (Infinity, Elementalist...) keeps its own mana, Dark Ritual or not."
}
$firstCurse = [regex]::Match($registry, 'new PassiveNode\(\s*"([^"]+)",\s*"([^"]*)",\s*\d+,\s*"Curse",\s*\d+,\s*""')
if (-not $firstCurse.Success -or $firstCurse.Groups[1].Value -ne "Dark Ritual") { throw "Dark Ritual must stay the Curse branch's root (the node with no requirement)." }
if ($firstCurse.Groups[2].Value -notmatch '^Your mana turns into CURSED ENERGY' -or $firstCurse.Groups[2].Value -notmatch 'not with mana regeneration') {
    throw "Dark Ritual's card must say first what it unlocks: the mana turns into Cursed Energy, refilled by the curse."
}

# --- 2. One pool: the mana --------------------------------------------------------------------
if ($player -match 'public int CursedEnergy;' -or $player -match 'const int MaxCursedEnergy') { throw "The Cursed Energy is the mana now, not a pool of its own beside it." }
if ($player -notmatch 'public int CursedEnergy => EnergyUnlocked \? Player\.statMana : 0;' -or $player -notmatch 'public int MaxCursedEnergy => Player\.statManaMax2;') {
    throw "CursedEnergy reads the mana (0 for a Soul that does not hold it); its max is the mana's max."
}
$gain = Get-Block $player "public void GainEnergy(int amount)"
if ($gain -notmatch 'if \(amount <= 0 \|\| !EnergyUnlocked\)' -or $gain -notmatch 'Player\.statMana = System\.Math\.Min\(Player\.statManaMax2, Player\.statMana \+ amount\);') {
    throw "GainEnergy fills the mana up to its max, and nothing for a Soul without the Energy."
}
$spend = Get-Block $player "public bool ConsumeEnergy(int amount)"
if ($spend -notmatch 'if \(!EnergyUnlocked \|\| Player\.statMana < amount\)' -or $spend -notmatch 'Player\.statMana -= amount;') {
    throw "ConsumeEnergy spends the mana, only once it is Cursed Energy."
}

# --- 3. The curse's rate, not mana's ------------------------------------------------------------
$held = Get-Block $player "public override void PostUpdateMiscEffects()"
if ($held -notmatch 'if \(!EnergyUnlocked\)' -or $held -notmatch 'Player\.manaRegenDelay = HeldRegenDelay;') {
    throw "While the Energy is unlocked, vanilla's mana regeneration is held off (its delay kept up) in PostUpdateMiscEffects, the last hook before UpdateManaRegen."
}
$regen = Get-Block $player "private void HandleEnergyRegen(bool cursedMage)"
if ($regen -notmatch 'Player\.whoAmI != Main\.myPlayer \|\| !EnergyUnlocked' -or $regen -notmatch 'regen = PreHardmodeRegen;' -or $regen -notmatch 'GainEnergy\(regen\);') {
    throw "The curse's own rate is paid on the owner's copy (the mana is synced from there), once unlocked."
}
# The owner, 2026-09-30: "depende que tanta corrupcion tengas es que tanta energia maldita te va
# generando, no te genera por si sola". Once promoted, zero Corruption generates NOTHING -- not the
# band's old floor of 1, not the flat bonuses (nodes, gear, milestones) added after it.
# (While the Burst's power runs, the Energy comes back as if you still carried what you spent: the
# balance pass, 2026-10-01. Out of it, zero Corruption is zero Energy.)
$zero = [regex]::Match($regen, 'int c = System\.Math\.Max\(TotalCorruption, Unleashed \? BurstPoints : 0\);\s*if \(c <= 0\)\s*\{\s*return;\s*\}\s*regen =')
if (-not $zero.Success) { throw "A promoted Cursed Mage with no Corruption generates no Cursed Energy: the regen returns before the band and every bonus." }
if ($regen.IndexOf('regen += AccEnergyRegen;') -lt $zero.Index) { throw "The flat bonuses are added after the zero check, never before it." }
# ...and the flask says so while a curse is in hand, instead of a vial that silently stops.
if ($readout -notmatch 'else if \(mage\.CursedEnergy < mage\.MaxCursedEnergy\)\s*\{[\s\S]*?"NO CORRUPTION, NO ENERGY"') { throw "At zero Corruption the readout must say why the Energy does not come back." }
if ($readout -notmatch 'if \(c <= 0 && !holdingCurse && skill\.CanUseSkill\(\) && !mage\.Unleashed\)') { throw "At zero Corruption the flask hides when idle (not while the Burst's power runs): the Energy never refills there, so it cannot wait for a full vial." }

# --- 4. No Energy, no curse spell -- and the tooltip says why -----------------------------------
$canUse = Get-Block $weapon "public override bool CanUseItem(Player player)"
if ($canUse -notmatch 'return cursed\.EnergyUnlocked && cursed\.CursedEnergy >= cursed\.EnergyCostOf\(EnergyCost\);') { throw "A curse weapon casts only for a Soul that holds Cursed Energy." }
$tips = Get-Block $weapon "public override void ModifyTooltips(List<TooltipLine> tooltips)"
if ($tips -notmatch 'AddLockLine\(Mod, lines, cursed\);') { throw "A curse weapon's tooltip says why it will not cast yet." }
$lock = Get-Block $player "public string EnergyLockText()"
if ($lock -notmatch 'if \(EnergyUnlocked\)\s*\{\s*return string\.Empty;' -or $lock -notmatch '\{UnlockNode\}, the Curse branch''s first node, turns your mana into it') {
    throw "The lock line names the node that unlocks the Energy (and nothing once it is yours)."
}

# --- 5. The HUD --------------------------------------------------------------------------------
if ($overlay -notmatch 'public class CursedEnergyOverlay : ModResourceOverlay') { throw "The drops are a ModResourceOverlay over the vanilla displays." }
$pre = Get-Block $overlay "public override bool PreDrawResourceDisplay("
if ($pre -notmatch 'drawingEnergy = !drawingLife && Main\.LocalPlayer\.GetModPlayer<CursedMagePlayer>\(\)\.EnergyUnlocked;') { throw "Only the MANA display turns, and only for a local player who holds the Energy." }
$draw = Get-Block $overlay "public override bool PreDrawResource(ResourceOverlayDrawContext context)"
if ($draw -notmatch 'if \(!drawingEnergy\)' -or $draw -notmatch 'context\.texture = ours;\s*context\.Draw\(\);\s*return false;') {
    throw "PreDrawResource swaps the texture and draws it where the game placed the vanilla one."
}
if ($overlay -notmatch 'vanilla == TextureAssets\.Mana\)\s*\{\s*return classicDrop \?\?= ModContent\.Request<Texture2D>\(Folder \+ "Drop"\);') { throw "Classic's star (TextureAssets.Mana) becomes the drop." }
$swaps = @{
    'FancyFolder + "Star_Fill"' = 'DropFill'; 'FancyFolder + "Star_A"' = 'PanelTop'; 'FancyFolder + "Star_B"' = 'PanelMiddle'
    'FancyFolder + "Star_C"' = 'PanelBottom'; 'FancyFolder + "Star_Single"' = 'PanelSingle'
    'BarsFolder + "MP_Fill"' = 'BarFill'; 'BarsFolder + "MP_Panel_Middle"' = 'BarMiddle'; 'BarsFolder + "MP_Panel_Right"' = 'BarEnd'
}
foreach ($k in $swaps.Keys) {
    if ($overlay -notmatch ('\(' + [regex]::Escape($k) + ', "' + $swaps[$k] + '"\)')) { throw "The overlay must swap $k for $($swaps[$k])." }
}
if ($overlay -match '"Heart|HP_') { throw "The life display is never touched." }

# Every replacement is the size of the texture it replaces: the game places it by the vanilla frame.
$sizes = [ordered]@{ Drop = "22x24"; DropFill = "22x24"; PanelTop = "30x26"; PanelMiddle = "30x22"; PanelBottom = "30x28"; PanelSingle = "30x32"; BarFill = "12x12"; BarMiddle = "12x24"; BarEnd = "46x40" }
foreach ($name in $sizes.Keys) {
    $png = Join-Path $repoRoot "Content\UI\CursedEnergy\$name.png"
    if (-not (Test-Path $png)) { throw "Missing Content\UI\CursedEnergy\$name.png (tools/gen_energy_hud.ps1)." }
    $img = [System.Drawing.Image]::FromFile($png)
    try { $size = "$($img.Width)x$($img.Height)" } finally { $img.Dispose() }
    if ($size -ne $sizes[$name]) { throw "$name.png is $size; the vanilla texture it replaces is $($sizes[$name])." }
    if ($gen -notmatch "'$name'") { throw "$name.png must come from tools/gen_energy_hud.ps1." }
}

# The bar that floated over a Mage holding a curse weapon is gone: the drops are the Energy's place.
if ($readout -match '"CURSED ENERGY"') { throw "The pre-promotion floating energy bar was replaced by the mana display's drops." }

Write-Host "Cursed Energy unlock source smoke test passed."

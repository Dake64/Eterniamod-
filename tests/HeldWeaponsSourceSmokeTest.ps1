$ErrorActionPreference = "Stop"

# THE WEAPONS IMPROVED IN EVERY WAY (D-069, 2026-12-16; the owner: "mejora las armas ... quiero q
# las mejores en todos los aspectos", choosing "Todo + ataque propio", "Redibujar con Codixel" and
# "Muestra de 4"). A weapon of the sample -- one per class: the Molten Gutripper, the Chatterbox, the
# Elemental Sage Scepter, the Thorn Lash -- is redrawn from its own design (tools/weapons, run by
# tools/gen_weapons.js), lit by its own glow sheet, held or swung by its own look, and carries ONE
# attack of its own. What has to stay true:
#
#   * its design draws it; the old generator that still lists it skips it ($byJs);
#   * every _Glow sheet sits beside the sprite it lights, the same size (drawn over it, frame for
#     frame, at full strength: WeaponGlow, WeaponGlowGlobalItem, the whip and the barb);
#   * the sword is IHeldSwing: HeldSwing swings it (noMelee, noUseGraphic, its own sound), its combo
#     is counted by SwordDpsSourceSmokeTest; the gun and the staff are IHeldWeapon (HeldWeapon draws
#     them and never deals damage);
#   * each right-click attack is PAID: it deals no more a second than the left click, all of it
#     landing (D-025 stays the sword's and the gun's tests' job; this keeps the alt attacks honest):
#       - Both Barrels: 8 pellets at half speed = 4 pellets at full;
#       - Convergence: 4 bolts x 0.5 at 1/2.2 the speed = 0.91 of a bolt;
#       - Barb Volley: the lash + 5 barbs x 0.15 at 1/1.75 the speed = 1 lash;
#   * a big use reaches every client through the held projectile (MarkBig: ai[1] and netUpdate), not
#     through the right click, and its sound and light play once there, never on a server;
#   * the swing's sound plays once, on its first tick.

$repoRoot = Split-Path -Parent $PSScriptRoot
function Src($rel) { $p = Join-Path $repoRoot $rel; if (-not (Test-Path $p)) { throw "Missing $rel" }; return Get-Content -Raw $p }
function Num($src, $name, $file) {
    $m = [regex]::Match($src, "(?:public |private )?const (?:float|int) $name = ([0-9.]+)f?;")
    if (-not $m.Success) { throw "$file names no constant $name." }
    return [double]$m.Groups[1].Value
}

# --- the designs and their generators -------------------------------------------------------------
$sample = @{
    MoltenGutripper      = 'Content\Items\Weapons\Warrior\MoltenGutripper'
    Chatterbox           = 'Content\Items\Weapons\Ranger\Chatterbox'
    ElementalSageScepter = 'Content\Items\Weapons\Magic\ElementalSageScepter'
    ThornLash            = 'Content\Items\Weapons\Summoner\ThornLash'
}
foreach ($n in $sample.Keys) {
    if (-not (Test-Path (Join-Path $repoRoot "tools\weapons\$n.js"))) { throw "$n has no design in tools\weapons (D-069)." }
    if (-not (Test-Path (Join-Path $repoRoot "$($sample[$n])_Glow.png"))) { throw "$n has no glow sheet beside it: run node tools\gen_weapons.js." }
}
foreach ($g in 'gen_swords', 'gen_guns', 'gen_magic', 'gen_summon_items', 'gen_whips') {
    if ((Src "tools\$g.ps1") -notmatch '\$byJs -contains \$\w+\.n\) \{ continue \}') { throw "tools\$g.ps1 must skip the sprites a design in tools\weapons draws." }
}
if ((Src "tools\gen_items.ps1") -notmatch "Join-Path \`$PSScriptRoot 'weapons'") { throw "tools\gen_items.ps1 must skip the sprites a design in tools\weapons draws." }

# --- every glow sheet lights a sprite of its own size ------------------------------------------------
Add-Type -AssemblyName System.Drawing
foreach ($glow in Get-ChildItem (Join-Path $repoRoot "Content\Items\Weapons"), (Join-Path $repoRoot "Content\Projectiles") -Recurse -Filter *_Glow.png) {
    $base = $glow.FullName -replace '_Glow\.png$', '.png'
    if (-not (Test-Path $base)) { throw "$($glow.Name) lights nothing: no $([IO.Path]::GetFileName($base))." }
    $a = [System.Drawing.Image]::FromFile($glow.FullName); $b = [System.Drawing.Image]::FromFile($base)
    try { if ($a.Width -ne $b.Width -or $a.Height -ne $b.Height) { throw "$($glow.Name) is $($a.Width)x$($a.Height) but its sprite is $($b.Width)x$($b.Height)." } } finally { $a.Dispose(); $b.Dispose() }
}
foreach ($pin in @('_Glow', 'ModContent.HasAsset')) {
    if ((Src "Content\Systems\WeaponGlow.cs") -notmatch [regex]::Escape($pin)) { throw "WeaponGlow must find a weapon's sheet by '$pin'." }
}
if ((Src "Content\Globals\WeaponGlowGlobalItem.cs") -notmatch 'PostDrawInWorld[\s\S]*WeaponGlow\.For') { throw "A dropped weapon keeps its glow (WeaponGlowGlobalItem.PostDrawInWorld)." }
if ((Src "Content\Projectiles\Summoner\BaseEterniaWhipProjectile.cs") -notmatch 'Texture \+ "_Glow"') { throw "A whip with a glow sheet draws it over its lash." }

# --- held and swung by their own look -----------------------------------------------------------
$molten = Src "$($sample.MoltenGutripper).cs"
if ($molten -notmatch 'class MoltenGutripper\s*:[^{]*\bIHeldSwing\b') { throw "The Molten Gutripper is swung by hand (IHeldSwing)." }
foreach ($pin in @('Item.noMelee = true;', 'Item.noUseGraphic = true;', 'Item.UseSound = null;', 'ModContent.ProjectileType<MoltenFissure>()')) {
    if (-not $molten.Contains($pin)) { throw "MoltenGutripper lost '$pin': its swing (HeldSwing) hits and sounds, and its finisher splits the ground." }
}
$swing = Src "Content\Projectiles\Held\HeldSwing.cs"
foreach ($pin in @('ownerHitCheck = true', 'usesLocalNPCImmunity = true', 'SetCompositeArmFront', 'heldProj', 'CheckAABBvLineCollision', 'SwordIdentityGlobalItem', 'Projectile.owner == Main.myPlayer')) {
    if (-not $swing.Contains($pin)) { throw "HeldSwing lost '$pin'." }
}
if ($swing -notmatch 'if \(Projectile\.localAI\[0\] == 0f\)[\s\S]{0,700}SoundEngine\.PlaySound') { throw "The swing's sound plays once, on its first tick." }

foreach ($n in 'Chatterbox', 'ElementalSageScepter') {
    if ((Src "$($sample[$n]).cs") -notmatch "class $n\s*:[^{]*\bIHeldWeapon\b") { throw "$n is held by its own look (IHeldWeapon)." }
}
$held = Src "Content\Projectiles\Held\HeldWeapon.cs"
if ($held -notmatch 'public override bool\? CanDamage\(\) => false;') { throw "HeldWeapon only draws the weapon; it never deals damage." }
if ($held -notmatch 'ai\[1\]\+\+;\s*held\.netUpdate = true;') { throw "A big use reaches every client through the held projectile (MarkBig: ai[1] and netUpdate)." }
if ($held -notmatch '!Main\.dedServ\)\s*\{\s*held\.HeldBigUse') { throw "A big use's look and sound play on clients only." }
if ((Src "Content\Globals\HeldWeaponGlobalItem.cs") -notmatch 'item\.noUseGraphic = true;') { throw "Vanilla must not draw a held weapon a second time (noUseGraphic)." }
if ((Src "Content\Players\HeldItemOnBackLayer.cs") -notmatch 'item\.noUseGraphic && !drawsItself') { throw "A weapon that draws itself in the hand still rides on the back at rest." }

# --- the right-click attacks are paid -------------------------------------------------------------
$alts = @{ Chatterbox = $sample.Chatterbox; ElementalSageScepter = $sample.ElementalSageScepter; ThornLash = $sample.ThornLash }
foreach ($n in $alts.Keys) {
    $c = Src "$($alts[$n]).cs"
    foreach ($pin in @('public override bool AltFunctionUse(Player player) => true;', 'ItemsThatAllowRepeatedRightClick[Type] = true;', 'public override float UseSpeedMultiplier(Player player)')) {
        if (-not $c.Contains($pin)) { throw "$n's right-click attack lost '$pin'." }
    }
}
$gun = Src "$($sample.Chatterbox).cs"
$pellets = [double][regex]::Match($gun, 'BulletsPerShot => (\d+);').Groups[1].Value
$both = (Num $gun 'BothBarrelsPellets' 'Chatterbox') * (Num $gun 'BothBarrelsSpeed' 'Chatterbox')
if ($both -gt $pellets + 0.001) { throw "Both Barrels deals $both pellets a use time against the left click's $pellets." }
if ($gun -notmatch 'HeldWeapon\.MarkBig\(player, Item\)') { throw "Both Barrels must be seen by every client (HeldWeapon.MarkBig)." }

$staff = Src "$($sample.ElementalSageScepter).cs"
$conv = 4 * (Num $staff 'ConvergenceShare' 'ElementalSageScepter') / (Num $staff 'ConvergenceTime' 'ElementalSageScepter')
if ($conv -gt 1.001) { throw ("Convergence deals {0:0.00} of a bolt a use time; it must not outdo the left click." -f $conv) }
if ($staff -notmatch 'mult \*= ConvergenceMana;') { throw "Convergence costs ConvergenceMana times the mana." }
if ($staff -notmatch 'HeldWeapon\.MarkBig\(player, Item\)') { throw "Convergence must be seen by every client (HeldWeapon.MarkBig)." }

$lash = Src "Content\Projectiles\Summoner\ThornWhipProjectile.cs"
$volley = (1 + (Num $lash 'Barbs' 'ThornWhipProjectile') * (Num $lash 'BarbShare' 'ThornWhipProjectile')) / (Num $lash 'VolleyTime' 'ThornWhipProjectile')
if ($volley -gt 1.001) { throw ("The Barb Volley deals {0:0.00} of a lash a use time; it must not outdo the left click." -f $volley) }
if ($lash -notmatch 'Projectile\.owner != Main\.myPlayer \|\| !OwnerCanUseProjectile\(\)') { throw "Only the lash's owner throws the barbs, and only a Summoner's lash." }

Write-Host ("Held weapons source smoke test passed (the D-069 sample: Both Barrels {0:0.00}x, Convergence {1:0.00}x, Barb Volley {2:0.00}x the left click)." -f ($both / $pellets), $conv, $volley)

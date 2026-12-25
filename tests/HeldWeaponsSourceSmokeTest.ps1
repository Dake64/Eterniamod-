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
#   * a sword whose blade leaves the hilt has its hilt drawn alone beside it (_Hilt, D-078);
#   * the sword is IHeldMoves since D-077 (its own moves, HeldMove: noMelee, noUseGraphic, their own
#     sound), counted by SwordDpsSourceSmokeTest; the gun and the staff are IHeldWeapon (HeldWeapon draws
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
foreach ($g in 'gen_swords', 'gen_guns', 'gen_magic', 'gen_summon_items', 'gen_whips', 'gen_shields', 'gen_fists') {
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
# --- a hilt drawn alone (D-078) ----------------------------------------------------------------------
# A sword whose blade leaves the hilt (a whip of vertebrae, a stream of mercury, petals, the void, a
# blade of blood) has <Item>_Hilt.png: one picture the size of ONE frame of the item, so its grip falls
# on the hand like the sword's. A move that asks for the hilt alone needs its sword to have one.
foreach ($hilt in Get-ChildItem (Join-Path $repoRoot "Content\Items\Weapons") -Recurse -Filter *_Hilt.png) {
    $base = $hilt.FullName -replace '_Hilt\.png$', '.png'
    if (-not (Test-Path $base)) { throw "$($hilt.Name) is the hilt of nothing: no $([IO.Path]::GetFileName($base))." }
    $a = [System.Drawing.Image]::FromFile($hilt.FullName); $b = [System.Drawing.Image]::FromFile($base)
    try { if ($a.Width -ne $b.Width -or $a.Height -ne $b.Width) { throw "$($hilt.Name) is $($a.Width)x$($a.Height), not one $($b.Width)x$($b.Width) frame of its sword." } } finally { $a.Dispose(); $b.Dispose() }
}
$hiltOf = @{ VertebraLash = 'Warrior\BonewardenSabre'; MercuryBlade = 'Warrior\QuicksilverFang'; RiftCut = 'Warrior\NullsteelReaver'; PetalStorm = 'Warrior\CrimsonRequiem'; BloodCut = 'Promotion\BloodletterBlade' }
foreach ($move in Get-ChildItem (Join-Path $repoRoot "Content\Projectiles\Warrior\Moves") -Filter *.cs) {
    if ((Get-Content -Raw $move.FullName) -notmatch 'hilt: true') { continue }
    if (-not $hiltOf.ContainsKey($move.BaseName)) { throw "$($move.BaseName) draws a hilt alone: name its sword in this test's $('$')hiltOf and give it a _Hilt picture." }
    if (-not (Test-Path (Join-Path $repoRoot "Content\Items\Weapons\$($hiltOf[$move.BaseName])_Hilt.png"))) { throw "$($move.BaseName) draws $($hiltOf[$move.BaseName])'s hilt alone, but it has no _Hilt picture." }
}
if ((Src "Content\Projectiles\Held\HeldMove.cs") -notmatch 'WeaponGlow\.Hilt\(item') { throw "HeldMove draws a lone hilt from its own picture (WeaponGlow.Hilt), never by cutting a square off the sword." }

foreach ($pin in @('_Glow', '_Hilt', 'ModContent.HasAsset')) {
    if ((Src "Content\Systems\WeaponGlow.cs") -notmatch [regex]::Escape($pin)) { throw "WeaponGlow must find a weapon's sheet by '$pin'." }
}
if ((Src "Content\Globals\WeaponGlowGlobalItem.cs") -notmatch 'PostDrawInWorld[\s\S]*WeaponGlow\.For') { throw "A dropped weapon keeps its glow (WeaponGlowGlobalItem.PostDrawInWorld)." }
if ((Src "Content\Projectiles\Summoner\BaseEterniaWhipProjectile.cs") -notmatch 'Texture \+ "_Glow"') { throw "A whip with a glow sheet draws it over its lash." }

# --- held and swung by their own look -----------------------------------------------------------
$molten = Src "$($sample.MoltenGutripper).cs"
if (-not $molten.Contains('ModContent.ProjectileType<MoltenFissure>()')) { throw "The Molten Gutripper, white-hot, splits the ground (MoltenFissure)." }
$swing = Src "Content\Projectiles\Held\HeldSwing.cs"
foreach ($pin in @('ownerHitCheck = true', 'usesLocalNPCImmunity = true', 'SetCompositeArmFront', 'heldProj', 'CheckAABBvLineCollision', 'SwordIdentityGlobalItem', 'Projectile.owner == Main.myPlayer')) {
    if (-not $swing.Contains($pin)) { throw "HeldSwing lost '$pin'." }
}
if ($swing -notmatch 'if \(Projectile\.localAI\[0\] == 0f\)[\s\S]{0,700}SoundEngine\.PlaySound') { throw "The swing's sound plays once, on its first tick." }
# The finisher's strike lands in front, where the blade crosses the aim -- not where the blade ends,
# which is the ground (2026-12-19, the owner: the Revenite's heartbeat "siempre sale abajo").
if ($swing -notmatch 'MathHelper\.Lerp\(from, to, Ease\(t, windup\)\) >= 0f' -or $swing -notmatch 'swing\.Finisher\(owner, Projectile, StrikePoint\(owner, reach\), baseDamage\)' -or $swing -notmatch 'StrikePoint\(Player owner, float reach\) => Hand\(owner, Aim\) \+ Aim\.ToRotationVector2\(\) \* reach') {
    throw "The finisher's strike must land where the blade crosses the aim (StrikePoint), the moment it does."
}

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
    $pins = @('public override bool AltFunctionUse(Player player) => true;', 'ItemsThatAllowRepeatedRightClick[Type] = true;', 'public override float UseSpeedMultiplier(Player player)')
    # a gun of the Gunslinger's asks through GunnerGun (SecondUse), as its bows and its spells do (D-077)
    if ($n -eq 'Chatterbox') {
        if ((Src "Content\Items\Weapons\Ranger\GunnerGun.cs") -notmatch 'sealed override bool AltFunctionUse\(Player player\) => SecondUse\(player\);[\s\S]*ItemsThatAllowRepeatedRightClick\[Type\] = true;') { throw "GunnerGun gives every gun its right button (SecondUse)." }
        $pins = @('protected override bool SecondUse(Player player) => true;', 'public override bool SecondShoots => true;', $pins[2])
    }
    foreach ($pin in $pins) {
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

# --- the swords (D-069, 2026-12-17; their own moves D-077, 2026-12-24) --------------------------------
# Each has a design of its own with a glow sheet. In D-069 they all shared one combo -- down, up, finisher
# -- and only the finisher differed; the owner asked for more ("quiero que cada arma no se sienta otra arma
# de la subclase si no que se sienta una identidad por arma"), so NO sword shares the combo any more:
# each use starts one of ITS moves (IHeldMoves.StartMove), a HeldMove no other sword uses. Its frame is
# as big as its sprite (HeldMove reaches item.width * 1.05). The finishers of D-069 (HeldFinisher, drawn
# in light, no texture of their own) are the strikes those moves call. What they deal a second is
# counted by SwordDpsSourceSmokeTest; the rest of what they promise, by WeaponMovesSourceSmokeTest.
$finisherBase = Src "Content\Projectiles\Held\HeldFinisher.cs"
foreach ($pin in @('public abstract class HeldFinisher : ModProjectile', 'Projectile.usesLocalNPCImmunity = true;', 'public sealed override void AI()', 'if (!Main.dedServ)')) {
    if (-not $finisherBase.Contains($pin)) { throw "HeldFinisher lost '$pin': a finisher hits once per cooldown and draws its look on clients only." }
}
foreach ($f in Get-ChildItem (Join-Path $repoRoot "Content\Projectiles\Warrior\Finishers") -Filter *.cs) {
    if ((Get-Content -Raw $f.FullName) -notmatch "class $($f.BaseName)\s*:\s*HeldFinisher\b") { throw "$($f.BaseName) is a HeldFinisher." }
}
$hides = Src "Content\Globals\HeldWeaponGlobalItem.cs"
foreach ($pin in @('item.noMelee = true;', 'item.noUseGraphic = true;', 'item.UseSound = null;')) {
    if (-not $hides.Contains($pin)) { throw "HeldWeaponGlobalItem lost '$pin': a sword's moves (HeldMove) hit, are seen and sound, not vanilla's swing." }
}
$moveFamily = [ordered]@{
    TrainingBlade = 'Warrior|DrillStroke'; SerratedIronBlade = 'Warrior|SawBite'; SilverlightRapier = 'Warrior|SilverStitch'
    HuntersWarblade = 'Warrior|TrickBlade'; DreadReaver = 'Warrior|HarvestCut'; CorruptorsRipper = 'Warrior|BackhandCut'
    Thornrender = 'Warrior|BriarCut'; BonewardenSabre = 'Warrior|VertebraLash'; ReveniteCleaver = 'Warrior|BeatCut'
    MoltenGutripper = 'Warrior|HeatedCut'; SoulforgedSabre = 'Boss|ParryCut'; BloodletterBlade = 'Promotion|BloodCut'
    QuicksilverFang = 'Warrior|MercuryBlade'; SanguineCleaver = 'Warrior|ShoulderCleave'; HallowedBloodletter = 'Warrior|SoulStance'
    NullsteelReaver = 'Warrior|RiftCut'; SoulforgedGreatsaber = 'Boss|TriggerCut'; ChlorophyteHemoblade = 'Warrior|SpinningHemoblade'
    TitansGutcleaver = 'Warrior|TitanDrop'; CrimsonRequiem = 'Warrior|PetalStorm'; Exsanguinator = 'Warrior|SyringeThrust'
}
foreach ($n in $moveFamily.Keys) {
    $dir, $move = $moveFamily[$n] -split '\|'
    $path = "Content\Items\Weapons\$dir\$n"
    if (-not (Test-Path (Join-Path $repoRoot "tools\weapons\$n.js"))) { throw "$n has no design in tools\weapons (D-069)." }
    if (-not (Test-Path (Join-Path $repoRoot "$path`_Glow.png"))) { throw "$n has no glow sheet beside it: run node tools\gen_weapons.js." }
    $c = Src "$path.cs"
    if ($c -notmatch "class $n\s*:[^{]*\bIHeldMoves\b") { throw "$n has moves of its own (IHeldMoves)." }
    if ($c -notmatch "HeldMove\.Spawn<$move>\(") { throw "$n's move is its own: $move." }
    if ($c -match 'ComboLength|Finisher(Damage|Time|Extra)') { throw "$n left the shared combo: it has no finisher numbers." }
    if ((Src "Content\Projectiles\Warrior\Moves\$move.cs") -notmatch "class $move\s*:\s*HeldMove\b") { throw "$move is a HeldMove." }
    $img = [System.Drawing.Image]::FromFile((Join-Path $repoRoot "$path.png")); $w = $img.Width; $img.Dispose()
    if ($c -notmatch "Item\.width = $w;") { throw "$n's frame must be its sprite's width ($w): HeldMove places the hand on it." }
}
# --- the shields (D-069, 2026-12-17) ----------------------------------------------------------------
# Every Guardian shield has a design of its own with a glow sheet and is HELD UP by its own look:
# ShieldWeapon is an IHeldWeapon with HeldShield, so HeldWeapon draws it raised, face on, leaning toward
# the cursor (never turning with it), flashing nothing, its frame square and its sprite's own (it is
# held by its middle), and it pushes out each time a pulse lands -- HeldWeapon.Brace, called where the
# aura's pulse flash starts, on every client. The aura gives up the held-projectile slot to it. Each
# shield's own attack is its SIGNATURE, already its own (Temper, Splinters, Eruption...).
$shieldBase = Src "Content\Items\Weapons\Guardian\ShieldWeapon.cs"
if ($shieldBase -notmatch 'class ShieldWeapon\s*:[^{]*\bIHeldWeapon\b') { throw "Every shield is held up by its own look (ShieldWeapon : IHeldWeapon)." }
foreach ($pin in @('public bool HeldShield => true;', 'public Vector2 HeldGrip => new Vector2(Item.width / 2f, Item.height / 2f);')) {
    if (-not $shieldBase.Contains($pin)) { throw "ShieldWeapon lost '$pin'." }
}
if ((Src "Content\Items\IHeldWeapon.cs") -notmatch 'bool HeldFlash => !HeldDiagonal && !HeldShield;') { throw "A shield (and a staff) flashes nothing at its muzzle (IHeldWeapon.HeldFlash)." }
foreach ($pin in @('private static bool Flashes(IHeldWeapon held) => held.HeldFlash;', 'public static void Brace(Player player)', 'held.HeldShield ? Lean(owner) : AimOf(owner)')) {
    if (-not $held.Contains($pin)) { throw "HeldWeapon lost '$pin': a shield is raised, leans, flashes nothing and braces on a pulse." }
}
$aura = Src "Content\Projectiles\Guardian\DefensiveAuraProjectile.cs"
if ($aura -notmatch 'if \(owner\.HeldItem\?\.ModItem is not IHeldWeapon\)\s*\{\s*owner\.heldProj = Projectile\.whoAmI;') { throw "The aura gives the held-projectile slot to a shield that draws itself." }
if (([regex]::Matches($aura, 'Projectile\.localAI\[1\] = FlashTicks;\s*(Projectile\.ai\[2\]\+\+;\s*Projectile\.netUpdate = true;\s*)?Projectiles\.Held\.HeldWeapon\.Brace\(owner\);')).Count -lt 2) { throw "The shield braces wherever the aura's pulse flash starts: the owner's pulse and another player's." }
foreach ($png in Get-ChildItem (Join-Path $repoRoot "Content\Items\Weapons\Guardian") -Filter *.png | Where-Object { $_.Name -notmatch '_Glow\.png$' }) {
    $n = $png.BaseName
    if (-not (Test-Path (Join-Path $repoRoot "tools\weapons\$n.js"))) { throw "$n has no design in tools\weapons (D-069)." }
    if (-not (Test-Path ($png.FullName -replace '\.png$', '_Glow.png'))) { throw "$n has no glow sheet beside it: run node tools\gen_weapons.js." }
    $img = [System.Drawing.Image]::FromFile($png.FullName); $w = $img.Width; $h = $img.Height; $img.Dispose()
    if ($h % $w -ne 0) { throw "$n's frames must be square (it is held by its middle): $w x $h." }
    if ((Src "Content\Items\Weapons\Guardian\$n.cs") -notmatch "SetShieldDefaults\(size: $w,") { throw "$n's frame must be its sprite's width ($w): it is held by its middle." }
}
# --- the fists (D-069, 2026-12-17) ------------------------------------------------------------------
# Every Fighter fist is drawn by tools/weapons/Fists.js (one build, each gauntlet its own material,
# details and life) with a glow sheet, and WORN by its own look: IFistWeapon is an IHeldWeapon, so
# HeldWeapon draws the gauntlet on the hand and drives it forward on every punch (a negative
# kickback), flashing nothing. Its frame is the item's size: the grip sits at the cuff's end, the
# muzzle at the knuckles. Each fist's own attack is its SIGNATURE (Through, Flurry, Heat...).
# Since 2026-12-24 (D-078) the hands wear a sheet of their own, <Fist>_Worn (FistMovesSourceSmokeTest).
$fist = Src "Content\Items\IFistWeapon.cs"
if ($fist -notmatch 'interface IFistWeapon\s*:\s*IHeldWeapon\b') { throw "Every fist is worn by its own look (IFistWeapon : IHeldWeapon)." }
foreach ($pin in @('bool IHeldWeapon.HeldFlash => false;', 'float IHeldWeapon.HeldKickback => -7f;')) {
    if (-not $fist.Contains($pin)) { throw "IFistWeapon lost '$pin': a fist thrusts and flashes nothing." }
}
$fistDesign = Src "tools\weapons\Fists.js"
foreach ($png in Get-ChildItem (Join-Path $repoRoot "Content\Items\Weapons\Fighter") -Filter *.png | Where-Object { $_.Name -notmatch '_Glow\.png$|_Punch\.png$|_Worn\.png$' }) {
    $n = $png.BaseName
    if ($fistDesign -notmatch "path: `"Content/Items/Weapons/Fighter/$n`"") { throw "$n has no design in tools\weapons\Fists.js (D-069)." }
    if (-not (Test-Path ($png.FullName -replace '\.png$', '_Glow.png'))) { throw "$n has no glow sheet beside it: run node tools\gen_weapons.js --only Fists." }
    $img = [System.Drawing.Image]::FromFile($png.FullName); $w = $img.Width; $fh = $img.Height / 4; $img.Dispose()
    $c = Src "Content\Items\Weapons\Fighter\$n.cs"
    if ($c -notmatch "Item\.width = $w;" -or $c -notmatch "Item\.height = $fh;") { throw "$n's frame must be its sprite's ($w x $fh): HeldWeapon holds it at the cuff's end." }
}
# --- the magic weapons (D-069, 2026-12-17) ----------------------------------------------------------
# Every Mage weapon is drawn by a design in tools/weapons (the three arsenals and the Mage's own three)
# with a glow sheet, and HELD by its own look: the three arsenal bases are IHeldWeapons, a staff on the
# diagonal, a tome level, grip and head at HeldStaff's fractions of the item's frame -- which is why each
# weapon's Item.width/height is its sprite's frame -- thrusting as it casts, flashing nothing, a rune
# circle at its head in its own colour. Each one's own attack is its SIGNATURE.
foreach ($b in 'ElementalStaff', 'CurseWeapon', 'InfinityWeapon') {
    $c = Src "Content\Items\Weapons\Magic\$b.cs"
    if ($c -notmatch "class $b\s*:[^{]*\bIHeldWeapon\b") { throw "Every $b is held by its own look (IHeldWeapon)." }
    foreach ($pin in @('HeldStaff.Grip(Item, ', 'HeldStaff.Head(Item, ', 'public virtual bool HeldFlash => false;', 'public virtual float HeldKickback => -5f;')) {
        if (-not $c.Contains($pin)) { throw "$b lost '$pin': a magic weapon is held at HeldStaff's fractions, thrusts and flashes nothing." }
    }
}
$frameTable = Src "Content\Systems\WeaponAnimationSystem.cs"      # (four frames, or as many as a weapon has states, D-078)
$magicDesigns = (Get-ChildItem (Join-Path $repoRoot "tools\weapons") -Filter *.js | ForEach-Object { Get-Content -Raw $_.FullName }) -join "`n"
foreach ($png in Get-ChildItem (Join-Path $repoRoot "Content\Items\Weapons\Magic") -Filter *.png | Where-Object { $_.Name -notmatch '_Glow\.png$' }) {
    $n = $png.BaseName
    if ($magicDesigns -notmatch "path: `"Content/Items/Weapons/Magic/$n`"") { throw "$n has no design in tools\weapons (D-069)." }
    if (-not (Test-Path ($png.FullName -replace '\.png$', '_Glow.png'))) { throw "$n has no glow sheet beside it: run node tools\gen_weapons.js." }
    $c = Src "Content\Items\Weapons\Magic\$n.cs"
    if ($c -notmatch "class $n\s*:[^{]*\b(IHeldWeapon|ElementalStaff|CurseWeapon|InfinityWeapon)\b") { throw "$n is held by its own look (IHeldWeapon)." }
    if ($n -eq 'ElementalSageScepter') { continue }   # its grip and head are its own numbers
    $img = [System.Drawing.Image]::FromFile($png.FullName); $w = $img.Width; $fh = $img.Height / [int][regex]::Match($frameTable, '\("' + $n + '", (\d+), \d+\)').Groups[1].Value; $img.Dispose()
    if ($c -notmatch "Item\.width = $w;" -or $c -notmatch "Item\.height = $fh;") { throw "$n's frame must be its sprite's ($w x $fh): HeldStaff places the grip and the head by it." }
}
# --- the Ranger's bows and guns (D-069, 2026-12-17) -------------------------------------------------
# Every bow, crossbow and gun -- the Archer's, the Gunslinger's, the Energy Gunner's and the lab's, and
# the Ranger promotions -- is drawn by a design in tools/weapons (ArcherBows, RangerBows, GunslingerGuns,
# EnergyGuns, LabGuns, Chatterbox) and HELD by its own look: the three bases are IHeldWeapons whose
# virtual grip and muzzle each weapon overrides with its design's numbers (texture pixels on frame 0),
# so each weapon's Item.width/height is its sprite's frame. A bow draws back and flashes nothing; a gun
# kicks and flashes at its muzzle. Each one's own attack is its SIGNATURE (Hunt, weak points, heat).
foreach ($b in 'ArcherBow', 'GunnerGun', 'EnergyWeapon') {
    $c = Src "Content\Items\Weapons\Ranger\$b.cs"
    if ($c -notmatch "class $b\s*:[^{]*\bIHeldWeapon\b") { throw "Every $b is held by its own look (IHeldWeapon)." }
    foreach ($pin in @('public virtual Vector2 HeldGrip =>', 'public virtual Vector2 HeldMuzzle =>', 'public virtual float HeldKickback =>')) {
        if (-not $c.Contains($pin)) { throw "$b lost '$pin': each weapon overrides its own grip, muzzle and kick." }
    }
}
if ((Src "Content\Items\Weapons\Ranger\ArcherBow.cs") -notmatch 'public virtual bool HeldFlash => false;') { throw "A bow flashes nothing at its muzzle." }
foreach ($dir in 'Ranger', 'Promotion') {
    foreach ($png in Get-ChildItem (Join-Path $repoRoot "Content\Items\Weapons\$dir") -Filter *.png | Where-Object { $_.Name -notmatch '_(Glow|Hilt)\.png$' }) {
        $n = $png.BaseName
        $designed = $magicDesigns -match "path: `"Content/Items/Weapons/$dir/$n`""
        if ($dir -eq 'Promotion' -and -not $designed) { continue }   # the other classes' promotions have their own sections
        if (-not $designed) { throw "$n has no design in tools\weapons (D-069)." }
        $c = Src "Content\Items\Weapons\$dir\$n.cs"
        if ($dir -eq 'Promotion' -and $c -notmatch '\bIHeldWeapon\b') { continue }   # a promotion of another family (a mace, a yoyo) keeps vanilla's use
        if ($c -notmatch "class $n\s*:[^{]*\b(IHeldWeapon|IHeldSwing|ArcherBow|GunnerGun|PrototypeGun|EnergyWeapon|ElementalStaff|CurseWeapon|InfinityWeapon)\b") { throw "$n is held by its own look (IHeldWeapon)." }
        if ($c -notmatch 'HeldGrip' -and $c -notmatch 'class \w+\s*:\s*\w*(Staff|Weapon)\b') { throw "$n names its own grip and muzzle (from its design)." }
        $many = [int][regex]::Match((Src "Content\Systems\WeaponAnimationSystem.cs"), '\("' + $n + '", (\d+), \d+\)').Groups[1].Value; if ($many -lt 1) { $many = 4 }   # (a bow has five: its string, D-078)
        $img = [System.Drawing.Image]::FromFile($png.FullName); $w = $img.Width; $fh = $img.Height / $many; $img.Dispose()
        if ($c -notmatch "Item\.width = $w;" -or $c -notmatch "Item\.height = $fh;") { throw "$n's frame must be its sprite's ($w x $fh): its grip and muzzle are placed on it." }
    }
}
# --- the Summoner's whips, grimoires, standards and drones (D-069, 2026-12-17) -----------------------
# Every whip (and the three promotion whips), every Grimoire, legion standard and drone kit and the
# Tamer's Whistle is drawn by a design in tools/weapons with its frame as the item's size. A whip is
# swung by vanilla's whip (its lash keeps its own sheet, gen_whips.ps1); the books, the standards and
# the drones are HELD by their own look: a Grimoire open and level, a standard on the diagonal like a
# staff (drawn that way now), a drone level, nose to the cursor; none flashes. The six beast staves are
# keepsakes since D-053 (they summon nothing) and keep their old drawing.
foreach ($b in 'SpecializedGrimoire', 'LegionStaff', 'DroneKit') {
    $c = Src "Content\Items\Weapons\Summoner\$b.cs"
    if ($c -notmatch "class $b\s*:[^{]*\bIHeldWeapon\b") { throw "Every $b is held by its own look (IHeldWeapon)." }
    if (-not $c.Contains('public virtual bool HeldFlash => false;')) { throw "A $b flashes nothing at its muzzle." }
}
foreach ($pin in @('HeldStaff.Grip(Item, true)', 'HeldStaff.Head(Item, true)', 'public bool HeldDiagonal => true;')) {
    if (-not (Src "Content\Items\Weapons\Summoner\LegionStaff.cs").Contains($pin)) { throw "A legion standard is held as a staff on the diagonal: LegionStaff lost '$pin'." }
}
foreach ($png in Get-ChildItem (Join-Path $repoRoot "Content\Items\Weapons\Summoner") -Filter *.png | Where-Object { $_.Name -notmatch '_Glow\.png$' }) {
    $n = $png.BaseName
    $c = Src "Content\Items\Weapons\Summoner\$n.cs"
    if ($c -match "class $n\s*:\s*BeastStaff\b") { continue }
    if ($magicDesigns -notmatch "path: `"Content/Items/Weapons/Summoner/$n`"") { throw "$n has no design in tools\weapons (D-069)." }
    $img = [System.Drawing.Image]::FromFile($png.FullName); $w = $img.Width; $fh = $img.Height / 4; $img.Dispose()
    if ($c -notmatch "Item\.width = $w;" -or $c -notmatch "Item\.height = $fh;") { throw "$n's frame must be its sprite's ($w x $fh)." }
    if ($c -match "class $n\s*:[^{]*\b(SpecializedGrimoire|LegionStaff|DroneKit)\b" -or $n -eq 'BeginnerNecromancyBook') {
        if ($c -notmatch '\bIHeldWeapon\b' -and $c -notmatch ':\s*(SpecializedGrimoire|LegionStaff|DroneKit)\b') { throw "$n is held by its own look (IHeldWeapon)." }
    }
}
if ((Src "Content\Items\Weapons\Summoner\BeginnerNecromancyBook.cs") -notmatch 'class BeginnerNecromancyBook\s*:[^{]*\bIHeldWeapon\b') { throw "The Beginner's book is held open like the Grimoires (IHeldWeapon)." }
if ((Src "tools\gen_whips.ps1") -notmatch '\$byJs -contains \$ic\.n\) \{ continue \}') { throw "tools\gen_whips.ps1 must skip the promotion whip icons tools\weapons\SummonerWhips.js draws." }
Write-Host ("Held weapons source smoke test passed (the D-069 sample, the $($moveFamily.Count) swords, each with moves of its own, the shields, the fists, the magic weapons, the Ranger's bows and guns and the Summoner's whips, books, standards and drones: Both Barrels {0:0.00}x, Convergence {1:0.00}x, Barb Volley {2:0.00}x the left click)." -f ($both / $pellets), $conv, $volley)

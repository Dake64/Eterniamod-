$ErrorActionPreference = "Stop"

# EVERY WEAPON FIGHTS ITS OWN WAY (D-077, 2026-12-23). The owner: "quiero que cada arma no se sienta otra
# arma de la subclase si no que se sienta una identidad por arma". The sample is seven weapons, each with
# a gesture, a decision and an image no other has:
#
#   Quicksilver Fang       liquid metal: dagger, sword or spear by the distance to the cursor
#   Bonewarden Sabre       its spine lashes out and stays stretched while held
#   Exsanguinator          thrusts draw blood, the right click injects it
#   Prospector's Gauntlets coins in the air; a punch goes from one to the next into a foe
#   Book of Collapse       two pages clap shut on the foe; nothing flies
#   Vortex Ripper          stasis: rounds hang in the air and leave together
#   Molten Lash            held, a ring of fire; let go, one long lash
#
# Then family by family. The swords (2026-12-24; docs/identidad-armas.md says what each does):
#
#   Training Blade         the third stroke lifts, shoves or pins by the aim
#   Serrated Iron Blade    held, it saws, and tears what it sawed when it lets go
#   Silverlight Rapier     stitches; the right click passes through the foe, untouchable
#   Hunter's Warblade      folds and unfolds, short sword and long, a hook on the way
#   Dread Reaver           reaps what is nearly dead
#   Corruptor's Ripper     backhand; the right click sets a maw in the ground
#   Thornrender            each cut plants a thorn, the right click makes them all bloom
#   Revenite Cleaver       a heart in the blade: cut on its beat
#   Molten Gutripper       held, it heats: red, orange, white, and past it, cold
#   Soulforged Sabre       a guard that turns shots back
#   Bloodletter Blade      pays blood for a longer blade
#   Sanguine Cleaver       three steps on the shoulder, the last a guillotine
#   Hallowed Bloodletter   three souls, three ways to fight
#   Nullsteel Reaver       cuts where the cursor is, through a tear
#   Soulforged Greatsaber  a trigger pulled as the blade bites
#   Chlorophyte Hemoblade  thrown, it saws where the cursor is
#   Titan's Gutcleaver     leaps and falls: the higher, the harder
#   Crimson Requiem        comes apart into petals that follow the cursor
#
# The fists' and the shields' moves (2026-12-24) have tests of their own, FistMovesSourceSmokeTest and
# ShieldMovesSourceSmokeTest; here only that no weapon of any family shares its move with another.
#
# The swords' damage is SwordDpsSourceSmokeTest's job and the rifle's GunDpsSourceSmokeTest's. Here: that
# no gesture is shared, that the coins and the ring are paid for in time (the new move is never the
# better damage by more than a tenth), and what makes each one work in multiplayer.

$repoRoot = Split-Path -Parent $PSScriptRoot
function Src($rel) { $p = Join-Path $repoRoot $rel; if (-not (Test-Path $p)) { throw "Missing $rel" }; return Get-Content -Raw $p }
function Num($src, $name, $file) {
    $m = [regex]::Match($src, "const (?:float|int) $name = ([0-9.]+)f?[;,]")
    if (-not $m.Success) { throw "$file names no constant $name." }
    return [double]$m.Groups[1].Value
}
function Pins($src, $file, $pins) { foreach ($k in $pins.Keys) { if (-not $src.Contains($k)) { throw "$file lost '$k': $($pins[$k])" } } }

# --- no gesture is shared ---------------------------------------------------------------------------
$items = Get-ChildItem (Join-Path $repoRoot "Content\Items\Weapons") -Recurse -Filter *.cs
$moveOf = @{}
foreach ($f in $items) {
    $c = Get-Content -Raw $f.FullName
    foreach ($m in [regex]::Matches($c, '(?:HeldMove|FistMove|ShieldMove)\.Spawn<(\w+)>')) {
        $move = $m.Groups[1].Value
        if ($moveOf.ContainsKey($move) -and $moveOf[$move] -ne $f.BaseName) { throw "$($f.BaseName) and $($moveOf[$move]) share the move ${move}: every weapon has its own." }
        $moveOf[$move] = $f.BaseName
    }
    # A trap of C#: a class whose BASE is the IHeldWeapon must name the interface again, or its own
    # HeldCircle / HeldBigUse is never called and nothing says so.
    if ($c -match 'public (Color HeldCircle|void HeldBigUse)\(' -and $c -notmatch 'class \w+[^{]*\b(IHeldWeapon|IFistWeapon)\b') {
        throw "$($f.BaseName) writes a $($Matches[1]) but does not name IHeldWeapon in its class line: nothing would ever call it."
    }
}
foreach ($f in Get-ChildItem (Join-Path $repoRoot "Content\Projectiles") -Recurse -Filter *.cs | Where-Object { $_.Directory.Name -eq 'Moves' }) {
    if (-not $moveOf.ContainsKey($f.BaseName)) { throw "The move $($f.BaseName) belongs to no weapon." }
}

# --- what each sword's move promises (the swords, 2026-12-24) -------------------------------------------
# A cursor is only ever its owner's: a move that reads it asks whose move it is, or stands on Follow.
foreach ($f in Get-ChildItem (Join-Path $repoRoot "Content\Projectiles\Warrior\Moves") -Filter *.cs) {
    $c = Get-Content -Raw $f.FullName
    if ($c -match 'Main\.MouseWorld' -and $c -notmatch 'Main\.myPlayer') { throw "$($f.BaseName) reads the cursor without asking whose move it is (D-038)." }
}
$W = 'Content\Items\Weapons'; $M = 'Content\Projectiles\Warrior\Moves'
Pins (Src "$M\TitanDrop.cs") 'TitanDrop' @{
    'GetModPlayer<TitanDropPlayer>()' = 'the fall is faster than the game lets anyone fall.'
    'Owner.fallStart = ' = 'the fall never hurts the swordsman.'
    'private float Fallen => Projectile.velocity.X;' = 'the server knows how far it fell: it throws the foes.'
}
$fall = Num (Src "Content\Players\TitanDropPlayer.cs") 'FallSpeed' 'TitanDropPlayer'
if ($fall -gt 16) { throw "Falling $fall pixels a tick could go through a floor: one tile a tick at most." }
if ((Src "$W\Warrior\NullsteelReaver.cs") -notmatch 'Collision\.CanHitLine\(player\.MountedCenter') { throw "The Nullsteel Reaver's tear opens only where its swordsman can see." }
$ripper = Src "$W\Warrior\CorruptorsRipper.cs"
if ((Num $ripper 'MostMaws' 'CorruptorsRipper') -gt 3) { throw "The Corruptor's Ripper sets a couple of maws, not a floor of them." }
if ((Num (Src "$W\Warrior\Thornrender.cs") 'MostThorns' 'Thornrender') -gt 10) { throw "Thornrender's thorns have a limit." }
Pins (Src "$M\TriggerCut.cs") 'TriggerCut' @{
    'down && !wasDown' = 'the trigger must be pulled anew each time: holding it is not timing.'
    'saber.Cells > 0' = 'a cell a shot.'
}
$bloody = Src "$W\Promotion\BloodletterBlade.cs"
if ($bloody -match 'player\.Hurt\(') { throw "The Bloodletter's price is not a hit: Player.Hurt would make its swordsman untouchable (D-042)." }
if ((Src "$W\Warrior\SilverlightRapier.cs") -notmatch 'SetImmuneTimeForAllTypes') { throw "The Silverlight Rapier's pass goes through a foe untouched." }
foreach ($n in 'ReturnedShot', 'PlantedThorn', 'RevenantHeart', 'CorruptMaw') {
    if (-not (Test-Path (Join-Path $repoRoot "Content\Projectiles\Warrior\$n.cs"))) { throw "Missing $n, one of the swords' own things." }
}

# --- a move is started by its owner's client, once a use -----------------------------------------------
$player = Src "Content\Players\HeldSwingPlayer.cs"
if ($player -notmatch 'Player\.whoAmI != Main\.myPlayer[\s\S]*swing is IHeldMoves moves[\s\S]{0,200}moves\.StartMove\(') { throw "A move starts on its owner's client only (HeldSwingPlayer.PostItemCheck)." }
$base = Src "Content\Projectiles\Held\HeldMove.cs"
foreach ($pin in @('usesLocalNPCImmunity = true', 'ownerHitCheck', 'SetCompositeArmFront', 'heldProj', 'SwordIdentityGlobalItem')) {
    if (-not $base.Contains($pin)) { throw "HeldMove lost '$pin'." }
}

# --- Prospector's Gauntlets: the coins are paid for --------------------------------------------------
$fist = Src "Content\Items\Weapons\Fighter\ProspectorsGauntlets.cs"
$use = [double][regex]::Match($fist, 'Item\.useTime = (\d+);').Groups[1].Value
$coins = Num $fist 'MostCoins' 'ProspectorsGauntlets'
$toss = [Math]::Floor($use * (Num $fist 'CoinTime' 'ProspectorsGauntlets') + 0.0001)
$ricochet = (1 + $coins * (Num $fist 'CoinShare' 'ProspectorsGauntlets')) / (($coins * $toss + $use) / $use)
if ($ricochet -gt 1.1 -or $ricochet -lt 0.95) { throw ("A punch through every coin deals {0:0.00}x what plain punches would in that time (0.95 to 1.10): its worth is the aim it does not need." -f $ricochet) }
Pins $fist 'ProspectorsGauntlets' @{
    'ownedProjectileCounts[ModContent.ProjectileType<ProspectorCoin>()] < MostCoins' = 'no more than MostCoins in the air.'
    'FistEffects.Inflict(target, BuffID.Midas' = 'Gold Fever stays: it is the only fist that pays.'
}

# --- Book of Collapse: the same curse, closing -------------------------------------------------------
$bolt = Src "Content\Projectiles\CurseBolt.cs"
Pins $bolt 'CurseBolt' @{
    'Signature == CurseSignatures.Collapse && !CollapsePages.Strikes(Projectile) ? false : null;' = 'the pages strike when they meet, and only then.'
    'Projectile.localAI[2] = 1f;' = 'they close on ONE foe a cast (MagicDps counts one hit).'
    'Projectile.localAI[2] != 0f ||' = 'they close on ONE foe a cast (MagicDps counts one hit).'
    'Projectile.ownerHitCheck = Projectile.ai[2] == 0f;' = 'on the empty air they never strike through a wall.'
}
$pages = Src "Content\Projectiles\CollapsePages.cs"
if ($pages -notmatch 'if \(!Main\.dedServ\)\s*\{\s*Effects\(') { throw "The pages' sound and light play on clients only." }
if ((Src "Content\Items\Weapons\Magic\BookOfCollapse.cs") -notmatch 'CanHitLine\(player\.MountedCenter') { throw "The Book closes only on a foe its reader can see." }

# --- Vortex Ripper: stasis ---------------------------------------------------------------------------
$lance = Src "Content\Projectiles\Ranger\Guns\VortexLance.cs"
Pins $lance 'VortexLance' @{
    'public override bool? CanDamage() => Hangs || Waits ? false : null;' = 'a round in stasis is harmless.'
    'shot.Homing' = "Dead Eye's called shot never hangs: it has a point to reach."
}
if (([regex]::Matches($lance, 'round\.netUpdate = true;')).Count -lt 2) { throw "Both the stop and the release of a round reach every client (netUpdate)." }
$rifle = Src "Content\Items\Weapons\Ranger\VortexRipper.cs"
if ($rifle -notmatch 'override void HoldItem\(Player player\)\s*\{\s*if \(player\.whoAmI != Main\.myPlayer\)') { throw "Only the shooter's client reads the right click." }
if ($rifle -match 'AltFunctionUse') { throw "Stasis is not a use of the rifle: it is pressed with the trigger held, for no ammo." }

# --- Molten Lash: the round trip deals what lashing does ------------------------------------------------
$whip = Src "Content\Items\Weapons\Summoner\MoltenLash.cs"
$d = [regex]::Match($whip, 'SetWhipDefaults\((\d+), (\d+),')
$damage = [double]$d.Groups[1].Value; $time = [double]$d.Groups[2].Value
$lash = Src "Content\Projectiles\Summoner\MoltenWhipProjectile.cs"
$tag = [double][regex]::Match($lash, 'TagDamage => (\d+);').Groups[1].Value
$ring = Src "Content\Projectiles\Summoner\MoltenRing.cs"
$fire = Src "Content\Projectiles\Summoner\MoltenLashFire.cs"
$ripe = Num $ring 'RipeTicks' 'MoltenRing'; $every = Num $ring 'HitEvery' 'MoltenRing'
$plain = ($damage + $tag) / $time
$burns = [Math]::Floor((Num $fire 'Ticks' 'MoltenLashFire') / (Num $fire 'BurnEvery' 'MoltenLashFire'))
$dealt = ($damage + $tag) + $damage * (Num $ring 'RingShare' 'MoltenRing') * (1 + [Math]::Floor(($ripe - 1) / $every)) +
    ($damage * (Num $ring 'LongShare' 'MoltenRing') + $tag) + $damage * (Num $ring 'FireShare' 'MoltenRing') * $burns
$round = $dealt / ($time + $ripe + [Math]::Floor($time * (Num $ring 'LongTime' 'MoltenRing'))) / $plain
if ($round -gt 1.0 -or $round -lt 0.85) { throw ("The Molten Lash's round (lash, ring, long lash, fire) deals {0:0.00}x its lashes alone (0.85 to 1.00): what it gives is the room around you." -f $round) }
$ringOnly = (Num $ring 'RingShare' 'MoltenRing') * $damage / $every / $plain
if ($ringOnly -gt 0.8) { throw ("The ring alone deals {0:0.00}x the lash: it must be worth letting go." -f $ringOnly) }
Pins $fire 'MoltenLashFire' @{ 'Projectile.usesIDStaticNPCImmunity = true;' = 'the line of flames is one fire, however many tongues touch a foe.' }
if ($ring -notmatch 'Projectile\.owner == Main\.myPlayer && \(!Owner\.channel') { throw "Letting go is the owner's client's to see." }
if ($lash -notmatch 'Projectile\.owner != Main\.myPlayer \|\| !OwnerCanUseProjectile\(\)') { throw "Only the lash's owner sets the ground alight, and only a Summoner's lash." }

Write-Host ("Weapon moves source smoke test passed ({0} moves, none shared; coins {1:0.00}x a punch, the Molten round {2:0.00}x a lash)." -f $moveOf.Count, $ricochet, $round)

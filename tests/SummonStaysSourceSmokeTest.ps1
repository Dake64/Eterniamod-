$ErrorActionPreference = "Stop"

# WHAT YOU CALL STAYS, STRIKES, AND WHAT YOU CANNOT USE SAYS SO (2026-12-26).
#
# The owner: "quise invocar las nuevas invocaciones pero no salian y los latigos deplano no funcionan bien". Four bugs, found
# by running the real engine (a dedicated server with a player and a foe), none of which a compiler or these tests saw:
#
#   1. The legion, the drones and the tamed creatures were gone one tick after being called. Their shared buffs asked "is
#      any out?" of a flag wiped in ResetEffects; the engine runs a player's buffs right after that and BEFORE the
#      creatures move and say they are there, so the answer was always no. The answer has to be LAST tick's.
#   2. A whip of another subclass vanished in the air (its lash killed itself as soon as there was any foe in the world)
#      and the whip said nothing.
#   3. The Molten Lash, held down, turned its ring of fire over its head with nobody near: a foe at ten tiles was never hit.
#   4. A tamed Slime jumped over a foe that stood still, for ever; a Unicorn stopped a step short of it.

$repoRoot = Split-Path -Parent $PSScriptRoot
function Src($rel) { $p = Join-Path $repoRoot $rel; if (-not (Test-Path $p)) { throw "Missing $rel" }; return Get-Content -Raw $p }

# --- 1. The buff reads last tick's answer ---------------------------------------------------------------------
foreach ($m in @(
    @{ Buff = 'LegionMinionBuff'; Player = 'LegionMinionPlayer'; Flag = 'LegionMinionActive'; Keeps = 'LegionCount = counter;\s*counter = 0;'; Also = 'LegionMinionActive => LegionCount > 0;' },
    @{ Buff = 'DroneMinionBuff'; Player = 'DroneMinionPlayer'; Flag = 'DroneActive'; Keeps = 'DroneActive = reported;\s*reported = false;'; Also = 'reported = true;' },
    @{ Buff = 'BeastMinionBuff'; Player = 'BeastMinionPlayer'; Flag = 'BeastMinionActive'; Keeps = 'BeastMinionActive = Reported;\s*Reported = false;'; Also = 'public bool Reported;' }
)) {
    $buff = Src "Content\Buffs\$($m.Buff).cs"; $player = Src "Content\Players\$($m.Player).cs"
    if ($buff -notmatch "$($m.Player)>\(\)\.$($m.Flag)\b") { throw "$($m.Buff) should ask $($m.Player).$($m.Flag)." }
    if ($player -notmatch "(?s)ResetEffects\(\)\s*\{.{0,200}$($m.Keeps)") { throw "$($m.Player).ResetEffects must keep last tick's answer before it starts again: the buff reads it before any summon has moved." }
    if ($player -notmatch $m.Also) { throw "$($m.Player) lost how its summons report themselves." }
    if ($player -match "$($m.Flag) = false;") { throw "$($m.Player) wipes $($m.Flag): the buff then ends one tick after the summon is called." }
}

# Nobody sets the answer directly: a summon reports, and the player turns it into the answer.
foreach ($f in Get-ChildItem (Join-Path $repoRoot "Content\Projectiles\Summoner") -Recurse -Filter *.cs) {
    if ((Get-Content -Raw $f.FullName) -match '\b(LegionMinionActive|DroneActive|BeastMinionActive) = true') { throw "$($f.Name) sets the answer itself; it should report (ResetEffects would wipe it before the buff reads it)." }
}

# --- 2. A whip that is another subclass's says so, and is not swung ---------------------------------------------
$whip = Src "Content\Items\Weapons\Summoner\SummonerWhip.cs"
$lash = Src "Content\Projectiles\Summoner\BaseEterniaWhipProjectile.cs"
$lock = Src "Content\Items\Weapons\Promotion\SubclassLockHelper.cs"
if ($whip -notmatch 'CanUseItem\(Player player\) => SubclassLockHelper\.Allows\(player, Subclass\)') { throw "SummonerWhip must not be swung by whoever lacks its subclass: the lash would vanish in the air." }
if ($whip -notmatch 'SubclassLockHelper\.AddTooltip\(Mod, tooltips, Subclass\)') { throw "SummonerWhip's tooltip must say whose it is." }
if ($lash -notmatch 'public string Subclass => RequiredSubclass;') { throw "The whip reads whose it is from its lash, so the two can never disagree." }
if ($lock -notmatch '(?s)bool Allows\(.{0,700}CombatText\.NewText\(') { throw "SubclassLockHelper.Allows must say why it refuses." }
if ((Src "Content\Items\Weapons\Promotion\SubclassLockedItem.cs") -notmatch 'SubclassLockHelper\.Allows\(') { throw "A promotion's weapon should say why it cannot be used, too." }
foreach ($f in Get-ChildItem (Join-Path $repoRoot "Content\Items\Weapons\Summoner") -Filter *.cs) {
    $t = Get-Content -Raw $f.FullName
    if ($t -match ': SummonerWhip\b' -and $t -match 'override bool CanUseItem' -and $t -notmatch 'base\.CanUseItem\(player\)') { throw "$($f.BaseName) overrides CanUseItem without asking its base, and loses the lock." }
}

# --- 3. The Molten Lash only goes round with a foe near -----------------------------------------------------------
if ((Src "Content\Items\Weapons\Summoner\MoltenLash.cs") -notmatch 'if \(letGo \|\| !MoltenRing\.FoeNear\(player\)\)') { throw "Held with no foe near, the Molten Lash must go on lashing." }
if ((Src "Content\Projectiles\Summoner\MoltenRing.cs") -notmatch 'Age >= RipeTicks && !FoeNear\(Owner\)') { throw "A ripe ring with nobody near any more leaves by itself." }

# --- 4. A creature that strikes by touch comes to touch ------------------------------------------------------------
$tamed = Src "Content\Projectiles\Summoner\TamedCreatureMinion.cs"
if ($tamed -notmatch '\(target\.width \+ Projectile\.width\) \* 0\.5f - 8f') { throw "A walker must stop inside its prey, whatever the two measure." }
if ($tamed -notmatch 'MathHelper\.Clamp\(dx / HopTicks, -speed, speed\)') { throw "A slime's hop at prey is measured to come down on it." }

Write-Host "Summon stays source smoke test passed (3 shared buffs, the whips' lock, the Molten Lash and the walkers)."

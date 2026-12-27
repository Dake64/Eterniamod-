$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-File($rel) {
    $p = Join-Path $repoRoot $rel
    if (-not (Test-Path $p)) { throw "Missing expected file: $rel" }
    return Get-Content -Raw $p
}

# --- SCRAP and ASSEMBLE (D-054, docs/tech-summoner-assemble.md) ------------------
# Until 2026-12-09 the bar was a POWER CORE that charged by itself, spent on an OVERDRIVE of damage
# and defense. Now the drones' shots knock SCRAP off what they hit, you pick it up, and full, the key
# ASSEMBLES: the drones stick to you as a suit whose PLATES take the blows and whose weapon you fire.

$rules = Read-File "Content\Tech\AssembleRules.cs"
foreach ($member in @("public const float MaxScrap", "public const float ScrapPerPiece", "public const int SuitTicks",
                      "public const int RestTicks", "public static int Plates(", "public const int RebootTicks",
                      "public const int MinRestTicks")) {
    if ($rules -notmatch [regex]::Escape($member)) { throw "AssembleRules should hold '$member' (the numbers in one place, D-040)." }
}

$player = Read-File "Content\Players\TechSummonerPlayer.cs"

foreach ($member in @("public float Scrap", "MaxScrap", "public int SuitTimer", "public int Plates", "public int MaxPlates", "IsActiveTechSummoner")) {
    if ($player -notmatch [regex]::Escape($member)) {
        throw "TechSummonerPlayer should expose '$member'."
    }
}

# Nothing of the old battery is left.
if ($player -match "PowerCore|OverdriveTimer|statDefense") {
    throw "The Power Core and the Overdrive are gone (D-054): the suit's plates are the defense now."
}

# Scrap comes off what the drones' bolts hit, on the owner's client, and not while suited.
if ($player -notmatch "public override void OnHitNPCWithProj" -or
    $player -notmatch "ProjectileType<DroneLaser>\(\)" -or
    $player -notmatch "ScrapSystem\.Drop\(" -or
    $player -notmatch "CanCollectScrap => IsActiveTechSummoner\(\) && \(!Suited \|\| Wears\(SuitKind\.Repeater\) \|\| endlessAssembly\)") {
    throw "The drones' bolts should knock scrap off what they hit (ScrapSystem.Drop), only for an active Tech Summoner out of the suit (or in the Repeater's, or with ENDLESS ASSEMBLY)."
}

# The scrap is the engineer's alone: it lives on their client and never travels the network.
$scrap = Read-File "Content\Tech\ScrapSystem.cs"
if ($scrap -notmatch "class ScrapSystem\s*:\s*ModSystem" -or
    $scrap -notmatch "Main\.LocalPlayer" -or
    $scrap -notmatch "Main\.dedServ" -or
    $scrap -notmatch "PostDrawTiles" -or
    $scrap -notmatch "CollectScrap\(\)") {
    throw "ScrapSystem should keep, move, draw and hand the scrap to the local player only."
}
if ($scrap -match "GetPacket|ModPacket|NetMessage") {
    throw "Scrap is personal (D-054): it must not be sent over the network."
}
if (-not (Test-Path (Join-Path $repoRoot "Content\Tech\ScrapPiece.png"))) {
    throw "The scrap's sheet (Content\Tech\ScrapPiece.png, tools\gen_summons.ps1) is missing."
}

# ASSEMBLE: a full bar, the key, at least one drone out; the suit of the drone you have most of
# (RankKinds: most first, a tie to the more advanced).
if ($player -notmatch "EterniaKeybinds\.SkillKey\.JustPressed" -or
    $player -notmatch "Scrap < MaxScrap" -or
    $player -notmatch "Suit = kinds\[0\]" -or
    $player -notmatch "\.BeginDock\(" -or
    $player -notmatch "No drone is out") {
    throw "The key should ASSEMBLE the drones out into a suit once the scrap bar is full (and say so when no drone is out)."
}

# The key again takes the suit off; the rest follows it.
if ($player -notmatch "if \(Suited\)\s*\{\s*EndSuit\(broken: false\);" -or
    $player -notmatch "SetCooldown\(duration \+ restTicks\)" -or
    $player -notmatch "SetCooldown\(restTicks\)") {
    throw "The key again should release the suit, and the key should rest after the suit, however it ended."
}

# The plates take the blows before you; broken, the drones fall and reboot.
if ($player -notmatch "public override bool ConsumableDodge" -or
    $player -notmatch "modifiers\.ModifyHurtInfo \+= ThroughThePlates" -or
    $player -notmatch "EndSuit\(broken: true\)" -or
    $player -notmatch "AssembleRules\.RebootTicks") {
    throw "The plates should take whole blows (a dodge), let a bigger one through less hard, and when they break the drones reboot."
}

# Your click is the suit's weapon: what you hold waits.
if ($player -notmatch "SuitFiring = Player\.controlUseItem && !Player\.mouseInterface" -or
    $player -notmatch "public override bool CanUseItem") {
    throw "While suited, the click fires the suit's weapon and the item in hand waits."
}

# The Tech branch (step 5) turns the scrap and the suit (TechBranchSourceSmokeTest pins all 19).
foreach ($node in @("Salvage Protocol", "Calibrated Arms", "Extended Frame", "Steady Arms")) {
    if ($player -notmatch "HasTech\(`"$node`"\)") {
        throw "Tech node '$node' should shape the scrap or the suit."
    }
}

# The drones carry the suit to every client and fire at the cursor while docked.
$dock = Read-File "Content\Projectiles\Summoner\DroneMinion.cs"
foreach ($token in @("public int DockTicks", "public int RebootTicks", "public void BeginDock(", "public void EndDock(",
                     "public override void SendExtraAI", "public override void ReceiveExtraAI", "SuitFiring", "Main.MouseWorld",
                     "public virtual SuitKind Suit => SuitKind.None", "public float DamagePerSecond(Player player)",
                     "AssembleRules.ArmOffset", "public override bool OnTileCollide(Vector2 oldVelocity) => false")) {
    if ($dock -notmatch [regex]::Escape($token)) { throw "DroneMinion should dock, aim its arm and reboot ('$token')." }
}
foreach ($kind in @("Scout", "Repeater", "Tesla", "Plasma", "Rail", "Missile", "Omega")) {
    $dsrc = Read-File "Content\Projectiles\Summoner\${kind}Drone.cs"
    if ($dsrc -notmatch "public override SuitKind Suit => SuitKind\.$kind;") { throw "${kind}Drone should build the $kind suit." }
}

# --- The seven suits (step 2): each its weapon and its armour's gift -----------------------
$kinds = Read-File "Content\Tech\SuitKind.cs"
if ($kinds -notmatch "Scout = 1" -or $kinds -notmatch "Missile = 6" -or $kinds -notmatch "Omega = 7") {
    throw "SuitKind should list the seven suits in the world's order (the number is the tie-break rank)."
}

$weapon = Read-File "Content\Tech\SuitWeapon.cs"
foreach ($token in @("case SuitKind.Repeater:", "case SuitKind.Tesla:", "case SuitKind.Plasma:", "case SuitKind.Omega:", "case SuitKind.Missile:",
                     "ProjectileType<DroneMissile>()", "AssembleRules.MissileSalvo", "AssembleRules.MissileRetortKnockback",
                     "ProjectileType<SuitBolt>()", "ProjectileType<TeslaArc>()", "ProjectileType<PlasmaOrb>()", "ProjectileType<RailBeam>()",
                     "AssembleRules.RailChargeTicks", "AssembleRules.RepeaterSpinUpTicks", "tech.SuitPower", "drone.DamagePerSecond(player)",
                     "public static void Retort(")) {
    if ($weapon -notmatch [regex]::Escape($token)) { throw "SuitWeapon should fire each suit its own way, with the fleet's power ('$token')." }
}

foreach ($p in @("SuitBolt", "TeslaArc", "PlasmaOrb", "RailBeam", "DroneMissile")) {
    $src = Read-File "Content\Projectiles\Summoner\$p.cs"
    if ($src -notmatch "class $p\s*:\s*ModProjectile" -or $src -notmatch "DamageClass\.Summon" -or $src -notmatch "ProjectileID\.Sets\.MinionShot\[Type\] = true") {
        throw "$p should be a summon shot (summon damage, a minion shot: the whip's tag counts)."
    }
}
if ((Read-File "Content\Projectiles\Summoner\TeslaArc.cs") -notmatch "BuffType<Electrified>" -or
    (Read-File "Content\Projectiles\Summoner\PlasmaOrb.cs") -notmatch "BuffID\.OnFire" -or
    (Read-File "Content\Projectiles\Summoner\PlasmaOrb.cs") -notmatch "Projectile\.Resize\(AssembleRules\.PlasmaBlast") {
    throw "The Tesla's arc electrifies and the Plasma's ball bursts and burns."
}

# --- The tiers (step 4): a turret from Plantera, every kind from the Moon Lord ----------------
$rules = Read-File "Content\Tech\AssembleRules.cs"
foreach ($token in @("public static int TurretKinds(int tier)", "public static bool TurretGifts(int tier)", "public const float TurretShare",
                     "public static int TurretCadence(SuitKind kind)")) {
    if ($rules -notmatch [regex]::Escape($token)) { throw "AssembleRules should hold the tiers' turrets ('$token')." }
}
foreach ($token in @("public bool Wears(SuitKind kind)", "AssembleRules.TurretKinds(tier)", "AssembleRules.TurretGifts(tier)",
                     "Wears(SuitKind.Repeater)", "Wears(SuitKind.Scout)", "WornPlateMult()")) {
    if ($player -notmatch [regex]::Escape($token)) { throw "The suit should take on its turrets (and, from the Moon Lord, their armour) ('$token')." }
}
foreach ($token in @("private static void Turrets(", "Collision.CanHitLine", "AssembleRules.TurretShare", "tech.Wears(SuitKind.Tesla)",
                     "tech.Wears(SuitKind.Plasma)", "tech.Wears(SuitKind.Missile)")) {
    if ($weapon -notmatch [regex]::Escape($token)) { throw "The turrets should fire on their own and every worn armour answer a blow ('$token')." }
}
$awakening = Read-File "Content\Systems\AwakeningCeremony.cs"
if ($awakening -notmatch "THE SHOULDER TURRET" -or $awakening -notmatch "THE FULL ARSENAL") {
    throw "The Awakening's tiers should announce the shoulder turret (Plantera) and the full arsenal (the Moon Lord)."
}

# --- The Missile Drone (step 3): after Plantera, missiles that seek and burst -----------------
$missile = Read-File "Content\Projectiles\Summoner\DroneMissile.cs"
foreach ($token in @("npc.CanBeChasedBy(Projectile)", "AssembleRules.MissileTurn", "Projectile.Resize(", "AssembleRules.MissileRetortBlast",
                     "modifiers.HitDirectionOverride")) {
    if ($missile -notmatch [regex]::Escape($token)) { throw "DroneMissile should seek, burst and throw what it catches away ('$token')." }
}
if ((Read-File "Content\Projectiles\Summoner\MissileDrone.cs") -notmatch "ShotType => ModContent\.ProjectileType<DroneMissile>\(\)") {
    throw "MissileDrone should fire missiles, not the drones' bolt."
}
if ((Read-File "Content\Items\Weapons\Summoner\MissileDroneKit.cs") -notmatch "ItemID\.Ectoplasm") {
    throw "MissileDroneKit should need Ectoplasm: it comes after Plantera."
}
if ($player -notmatch [regex]::Escape("proj.type == ModContent.ProjectileType<DroneMissile>() && proj.ai[0] == 0f")) {
    throw "The Missile Drone's missiles should knock scrap off what they hit, like the drones' bolts (the suit's do not)."
}

foreach ($token in @("AssembleRules.MoveBonus((SuitKind)k)", "AssembleRules.ScoutJumpBoost", "AssembleRules.PlateBonus((SuitKind)k)",
                     "AssembleRules.RepeaterScrapMult", "SuitWeapon.Retort(", "public override void ModifyHitByNPC", "SuitWeapon.Update(Player, this)")) {
    if ($player -notmatch [regex]::Escape($token)) { throw "Each suit's armour should give its own gift ('$token')." }
}

# --- Drones are RANGED minions (they shoot; they do not ram) -----------------

$droneBase = Read-File "Content\Projectiles\Summoner\DroneMinion.cs"

if ($droneBase -notmatch "abstract class DroneMinion\s*:\s*ModProjectile") {
    throw "DroneMinion should be the base drone."
}

if ($droneBase -notmatch "MinionContactDamage\(\)\s*=>\s*false") {
    throw "Drones should NOT deal contact damage -- they shoot."
}

if ($droneBase -notmatch "ShotCooldown" -or $droneBase -notmatch "ShotType" -or
    $droneBase -notmatch "ConfigureShot") {
    throw "DroneMinion should fire a configurable bolt on a cooldown."
}

# Drone passives read at runtime.
if ($droneBase -notmatch "RapidCycling" -or $droneBase -notmatch "\.Uplink") {
    throw "Rapid Cycling (fire rate) and Targeting Uplink (range) should shape the drones."
}

$laser = Read-File "Content\Projectiles\Summoner\DroneLaser.cs"
if ($laser -notmatch "DamageClass\.Summon" -or $laser -notmatch "DebuffType") {
    throw "The drone bolt should be summon damage and carry its drone's debuff."
}

# --- Two-stage assembly: forge parts, then BUILD the drone -------------------

$components = @("DroneChassis", "ServoCore", "CommandChip")

foreach ($c in $components) {
    $src = Read-File "Content\Items\Materials\$c.cs"
    if ($src -notmatch "class $c\s*:\s*DroneComponent") {
        throw "$c should be a DroneComponent."
    }
    # Stage 1: parts are FORGED from the tech scrap that drops in the world.
    if ($src -notmatch "AddRecipes") {
        throw "$c should be crafted from tech materials."
    }
}

$kits = @{
    "ScoutDroneKit" = "ScoutDrone"; "RepeaterDroneKit" = "RepeaterDrone";
    "TeslaDroneKit" = "TeslaDrone"; "PlasmaDroneKit" = "PlasmaDrone";
    "RailDroneKit" = "RailDrone"; "MissileDroneKit" = "MissileDrone"; "OmegaDroneKit" = "OmegaDrone"
}

foreach ($kit in $kits.Keys) {
    $drone = $kits[$kit]

    $dsrc = Read-File "Content\Projectiles\Summoner\$drone.cs"
    if ($dsrc -notmatch "class $drone\s*:\s*DroneMinion") {
        throw "$drone should extend DroneMinion."
    }

    $ksrc = Read-File "Content\Items\Weapons\Summoner\$kit.cs"
    if ($ksrc -notmatch "class $kit\s*:\s*DroneKit" -or $ksrc -notmatch $drone) {
        throw "$kit should be a DroneKit deploying a $drone."
    }

    # Stage 2: every drone is ASSEMBLED from the forged parts.
    if ($ksrc -notmatch "AddIngredient<DroneChassis>" -or
        $ksrc -notmatch "AddIngredient<ServoCore>" -or
        $ksrc -notmatch "AddIngredient<CommandChip>") {
        throw "$kit should be assembled from a Chassis, a Servo Core and a Command Chip."
    }
}

$kitBase = Read-File "Content\Items\Weapons\Summoner\DroneKit.cs"
if ($kitBase -notmatch "AddBuff\(ModContent\.BuffType<DroneMinionBuff>" -or
    $kitBase -notmatch "NewProjectileDirect") {
    throw "DroneKit should deploy its drone and apply the shared fleet buff."
}

# --- Hardmode Tech whips -----------------------------------------------------

# Since 2026-12-13 (D-065) the Circuit Lash swings a whip of its own, not the Tech Whip's.
$whips = @{ "CircuitLash" = "CircuitLashProjectile"; "OmegaLash" = "OmegaWhipProjectile" }

foreach ($whip in $whips.Keys) {
    $item = Read-File "Content\Items\Weapons\Summoner\$whip.cs"
    if ($item -notmatch "class $whip\s*:\s*SummonerWhip" -or $item -notmatch $whips[$whip]) {
        throw "$whip should be a SummonerWhip shooting $($whips[$whip])."
    }

    $proj = Read-File "Content\Projectiles\Summoner\$($whips[$whip]).cs"
    if ($proj -notmatch "RequiredSubclass" -or $proj -notmatch "Tech Summoner") {
        throw "$($whips[$whip]) should be Tech Summoner gear."
    }
}

# --- The simulation (step 9, tools\sim_tech_assemble.ps1, 2026-12-10) ------------------------------------
# The key was weighed with these against the other two Summoners: +17/+25/+46/+53/+112% (it was
# +41/+57/+70/+95/+174%). Change one and run the simulation again.
$rules = Read-File "Content\Tech\AssembleRules.cs"
foreach ($pin in @('public const int SuitTicks = 10 \* 60;', 'public const int RestTicks = 15 \* 60;',
                   'SuitPower\(int tier\) => tier >= MechanicTier\.Deepened \? 1\.3f : 1\.1f;', 'public const float TurretShare = 0\.4f;',
                   'public const float PiecesPerDroneSecond = 0\.14f;',
                   'DronePieceChance\(int shotCooldown, float slots\) => PiecesPerDroneSecond \* slots \* shotCooldown / 60f;')) {
    if ($rules -notmatch $pin) { throw "AssembleRules changed ('$pin'): run tools\sim_tech_assemble.ps1 again and keep the key beside its siblings." }
}
# A drone's shot carries its own chance of scrap (the seconds it stands for): a slow drone scavenges as
# much as a quick one.
$droneBase = Read-File "Content\Projectiles\Summoner\DroneMinion.cs"
foreach ($pin in @('float chance = AssembleRules\.DronePieceChance\(ShotCooldown, Projectile\.minionSlots\);', 'laser\.PieceChance = chance;', 'missile\.PieceChance = chance;')) {
    if ($droneBase -notmatch $pin) { throw "A drone gives its shot its share of the scrap ('$pin')." }
}
$player = Read-File "Content\Players\TechSummonerPlayer.cs"
if ($player -notmatch 'proj\.ModProjectile is DroneLaser laser \? laser\.PieceChance :' -or
    $player -notmatch 'proj\.ModProjectile is DroneMissile missile && proj\.ai\[0\] == 0f \? missile\.PieceChance :') {
    throw "The scrap a drone's shot knocks off is the shot's own chance; a suit's shot keeps PieceChance."
}
if ($player -notmatch 'SuitPower = AssembleRules\.SuitPower\(tier\);') { throw "The suit takes the tier's power when it goes on." }
$sim = Read-File "tools\sim_tech_assemble.ps1"
foreach ($pin in @("'PiecesPerDroneSecond'", "'SuitTicks'", "'RestTicks'", '\$codePower = @', 'DreadnoughtSet\.cs')) {
    if ($sim -notmatch $pin) { throw "tools\sim_tech_assemble.ps1 reads the game's numbers ('$pin')." }
}

Write-Host "Tech Summoner source smoke test passed."

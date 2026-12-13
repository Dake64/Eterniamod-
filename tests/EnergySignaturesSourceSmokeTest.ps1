$ErrorActionPreference = "Stop"

# THE ENERGY ARSENAL'S SIGNATURES (D-051, Energy Gunner step 5, 2026-12-05; the owner: "haz todo el
# energy gunner"; docs/energy-gunner-discharge.md, section 7). The 21 energy weapons fired the same
# few bolts, told apart by their numbers; each has a signature now, and the Energy Sidearm is a real
# energy gun. This test:
#   1. compiles Content/Progression/EnergySignatureRules.cs alone (no Terraria types) and runs its rules;
#   2. checks every weapon wires its own signature, and the bolts, the player and the NPC state read
#      them where the rules say;
#   3. checks the new art comes from the generators and the texts say what the code does.
# The damage window (0.85x-1x vanilla, counting what a signature adds on one foe) is
# EnergyDpsSourceSmokeTest's.

$repoRoot = Split-Path -Parent $PSScriptRoot
function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    Get-Content -Raw $path
}

# --- 1. The rules, compiled alone ----------------------------------------------------------------
$rulesPath = Join-Path $repoRoot "Content\Progression\EnergySignatureRules.cs"
$rules = Read-File $rulesPath
if ($rules -match 'using Terraria|using Microsoft') { throw "EnergySignatureRules must stay free of Terraria and XNA types (this test compiles it alone)." }

$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("eternia-signature-test-" + [System.Guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $tempRoot | Out-Null
try {
    @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>disable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <Compile Include="$rulesPath" Link="EnergySignatureRules.cs" />
  </ItemGroup>
</Project>
"@ | Set-Content -Path (Join-Path $tempRoot "SignatureTest.csproj") -Encoding UTF8

    @'
using S = Eternia.Content.Progression.EnergySignatureRules;

static void Eq(float expected, float actual, string scenario)
{
    if (Math.Abs(expected - actual) > 0.001f) throw new Exception($"{scenario}: expected {expected}, got {actual}");
}

static void True(bool condition, string scenario)
{
    if (!condition) throw new Exception(scenario);
}

// The Pulse SMG's cold burst: half the heat after a second of fire.
Eq(3f, S.PulseHeat(3f, 59), "under a second: the full 3");
Eq(1.5f, S.PulseHeat(3f, 60), "a second of fire: half");

// The Pulse Accelerator: +2% a shot in a row, +20% at most.
Eq(0f, S.AccelBonus(0), "no streak: nothing");
Eq(0.10f, S.AccelBonus(5), "five in a row: +10%");
Eq(0.20f, S.AccelBonus(10), "ten in a row: +20%");
Eq(0.20f, S.AccelBonus(40), "...and never more");
Eq(0f, S.AccelBonus(-3), "a broken count never slows it");

// The Ion Rifle's charges: +3% each, five at most.
Eq(1f, S.IonMult(0), "no charge: x1");
Eq(1.09f, S.IonMult(3), "three charges: x1.09");
Eq(1.15f, S.IonMult(5), "five: x1.15");
Eq(1.15f, S.IonMult(9), "...never past five");

// The Tesla Cannon: a third leap from 70%.
True(S.TeslaJumpsAt(69.9f) == 2, "below 70%: two leaps");
True(S.TeslaJumpsAt(70f) == 3, "from 70%: three");

// The Photon Blaster's push and the Antimatter Cannon's blast: +100% at full heat.
Eq(4f, S.GrowWithHeat(4f, 0f), "cold: as it is");
Eq(6f, S.GrowWithHeat(4f, 50f), "half heat: +50%");
Eq(8f, S.GrowWithHeat(4f, 100f), "full heat: twice");
Eq(8f, S.GrowWithHeat(4f, 140f), "...never past twice");

// Every Nth shot.
True(!S.EveryNth(4, 5) && S.EveryNth(5, 5) && S.EveryNth(10, 5), "the fifth and the tenth, not the fourth");
True(!S.EveryNth(0, 5) && !S.EveryNth(5, 0), "never the 0th, never every 0th");

// The ids are distinct (a bolt's ai[1] must say one thing).
var ids = new[] { S.None, S.HotRound, S.Spearhead, S.PointBlank, S.IonCharge, S.Electrify, S.Gravity, S.Nova, S.StarCaller, S.Star, S.Annihilation, S.WellOpener, S.StellarTrail };
True(ids.Distinct().Count() == ids.Length, "every signature id is its own");

Console.WriteLine("Signature rules OK.");
'@ | Set-Content -Path (Join-Path $tempRoot "Program.cs") -Encoding UTF8

    $output = & dotnet run --project (Join-Path $tempRoot "SignatureTest.csproj") 2>&1
    if ($LASTEXITCODE -ne 0) { throw "The signature rules failed:`n$($output -join "`n")" }
    $output | Select-Object -Last 1 | Write-Host
}
finally {
    Remove-Item -Recurse -Force $tempRoot -ErrorAction SilentlyContinue
}

# --- 2. Every weapon wires its own signature -------------------------------------------------------
$dir = Join-Path $repoRoot "Content\Items\Weapons\Ranger"
$wired = [ordered]@{
    'PulseSMG'             = 'EnergySignatureRules\.PulseHeat\(HeatPerShot, player\.GetModPlayer<EnergyShooterPlayer>\(\)\.FiringTicks\)'
    'PlasmaCarbine'        = 'heatPercent >= EnergySignatureRules\.HotRoundFrom \? EnergySignatureRules\.HotRound'
    'LaserRifle'           = 'public override float DischargeLengthMult => EnergySignatureRules\.LaserRifleRayLength;'
    'BeamPistol'           = '=> EnergySignatureRules\.Spearhead;'
    'RailgunMkII'          = 'if \(heatPercent >= EnergySignatureRules\.RailgunHeavyFrom\)[\s\S]*bolt\.penetrate \*= EnergySignatureRules\.RailgunHeavyMult;[\s\S]*bolt\.knockBack \*= EnergySignatureRules\.RailgunHeavyMult;'
    'PlasmaShotgun'        = '=> EnergySignatureRules\.PointBlank;'
    'TeslaCannon'          = 'JumpsFor\(float heatPercent\) => EnergySignatureRules\.TeslaJumpsAt\(heatPercent\);'
    'IonRifle'             = '=> EnergySignatureRules\.IonCharge;'
    'PhotonBlaster'        = 'bolt\.knockBack = EnergySignatureRules\.GrowWithHeat\(bolt\.knockBack, heatPercent\);'
    'HyperBeam'            = 'public override bool DischargeSweeps => true;'
    'PulseAccelerator'     = 'UseSpeedMultiplier\(Player player\) =>\s*1f \+ EnergySignatureRules\.AccelBonus\(player\.GetModPlayer<EnergyShooterPlayer>\(\)\.StreakShots\);'
    'QuantumRifle'         = 'if \(EnergySignatureRules\.EveryNth\(\+\+shots, EnergySignatureRules\.QuantumEvery\)\)\s*\{\s*base\.Shoot\('
    'ArcCannon'            = '=> EnergySignatureRules\.Electrify;'
    'FusionRifle'          = 'energy\.IsActiveEnergyGunner\(\) && energy\.AtRedLine\)\s*\{\s*damage \*= 1f \+ EnergySignatureRules\.FusionRedLineDamage;'
    'NeutronLauncher'      = '=> EnergySignatureRules\.Gravity;'
    'NovaCannon'           = '=> EnergySignatureRules\.Nova;'
    'CelestialBeam'        = 'EnergySignatureRules\.EveryNth\(\+\+shots, EnergySignatureRules\.StarEvery\) \? EnergySignatureRules\.StarCaller'
    'AntimatterCannon'     = '=> EnergySignatureRules\.Annihilation;'
    'EterniaReactorCannon' = 'public override int DischargeRays => EnergySignatureRules\.ReactorRays;'
    'SingularityRifle'     = 'EnergySignatureRules\.EveryNth\(\+\+shots, EnergySignatureRules\.WellEvery\) \? EnergySignatureRules\.WellOpener'
    'StellarRailgun'       = '=> EnergySignatureRules\.StellarTrail;'
}
foreach ($name in $wired.Keys) {
    $src = Read-File (Join-Path $dir "$name.cs")
    if ($src -notmatch $wired[$name]) { throw "$name must wire its signature ('$($wired[$name])')." }
    if ($src -notmatch '// [^\n]*Its signature|// [^\n]*ACCELERATES \(its signature\)|signature, [A-Z]') { throw "$name's comment must say its signature." }
}
if ((Read-File (Join-Path $dir "FusionRifle.cs")) -notmatch 'HeatPerShot => 3\.7f \* EnergySignatureRules\.FusionHeat;') { throw "The Fusion Rifle runs hot: 30% over the 5-second rule (3.7 x 1.3)." }
if ((Read-File (Join-Path $dir "RailgunMkII.cs")) -notmatch 'HeatPerShot => 13f;') { throw "The Railgun Mk II runs hot: 13 heat a shot (10 x 1.3)." }

# The base and the interface carry the knobs.
$base = Read-File (Join-Path $dir "EnergyWeapon.cs")
foreach ($pin in @('Projectile\.NewProjectile\(\s*source, position, v, projType, damage, knockback, player\.whoAmI, jumps, signature, heat\);',
                   'float heat = player\.GetModPlayer<EnergyShooterPlayer>\(\)\.HeatPercent;', 'ModifyBolt\(bolt, heat\);',
                   'public virtual float HeatThisShot\(Player player\) => HeatPerShot;', 'public virtual float DischargeLengthMult => 1f;',
                   'public virtual bool DischargeSweeps => false;', 'public virtual int DischargeRays => 1;', 'public virtual bool PingsWhenReady => false;')) {
    if ($base -notmatch $pin) { throw "EnergyWeapon must carry '$pin'." }
}
$iface = Read-File (Join-Path $dir "IEnergyWeapon.cs")
foreach ($pin in @('float HeatThisShot\(Player player\) => HeatPerShot;', 'float DischargeLengthMult => 1f;', 'bool DischargeSweeps => false;', 'int DischargeRays => 1;', 'bool PingsWhenReady => false;')) {
    if ($iface -notmatch $pin) { throw "IEnergyWeapon must default '$pin'." }
}

# The Energy Sidearm: a real energy gun -- no ammo, an energy bolt (its own SidearmBolt since D-065), little heat, the ping.
$sidearm = Read-File (Join-Path $repoRoot "Content\Items\Weapons\Promotion\EnergySidearm.cs")
foreach ($pin in @('SubclassLockedItem, IEnergyWeapon', 'public float HeatPerShot => 6\.7f;', 'public bool PingsWhenReady => true;', 'Item\.useAmmo = AmmoID\.None;', 'Item\.shoot = ModContent\.ProjectileType<SidearmBolt>\(\);')) {
    if ($sidearm -notmatch $pin) { throw "The Energy Sidearm must carry '$pin'." }
}
if ($sidearm -match 'ProjectileID\.Bullet') { throw "The Energy Sidearm no longer fires bullets." }

# The player: the streak, the bent heat, the ping, the held weapon's Discharge, the spearhead's feed.
$player = Read-File (Join-Path $repoRoot "Content\Players\EnergyShooterPlayer.cs")
foreach ($pin in @('Heat \+= energy\.HeatThisShot\(Player\) \* heatMult \* AccHeatPerShotMult;', 'StreakShots\+\+;',
                   'if \(ticksSinceFire > EnergySignatureRules\.StreakGapTicks\)', 'energy\.PingsWhenReady && !wasReady',
                   'held\?\.DischargeLengthMult', 'held\?\.DischargeSweeps', 'held\?\.DischargeRays', 'EnergySignatureRules\.ReactorRayShare',
                   'public void FeedFromHit\(float heat, float damage\)', 'StreakShots = 0; // the Pulse Accelerator starts over')) {
    if ($player -notmatch $pin) { throw "EnergyShooterPlayer must carry '$pin'." }
}

# The four bolts call the signatures; the chain's leaps carry them on; the plasma's blast grows.
$projDir = Join-Path $repoRoot "Content\Projectiles\Ranger"
foreach ($bolt in @("EnergyBolt", "EnergyPlasmaBolt", "EnergyChainBolt", "EnergyHomingBolt")) {
    $src = Read-File (Join-Path $projDir "$bolt.cs")
    foreach ($pin in @('EnergyBoltSignatures\.AI\(Projectile\);', 'EnergyBoltSignatures\.ModifyHit\(Projectile, target, ref modifiers\);', 'EnergyBoltSignatures\.OnHit\(Projectile, target, hit, damageDone\);', 'EnergyBoltSignatures\.Tint\(Projectile\) \?\?')) {
        if ($src -notmatch $pin) { throw "$bolt must call '$pin'." }
    }
}
if ((Read-File (Join-Path $projDir "EnergyChainBolt.cs")) -notmatch 'Projectile\.owner,\s*0f,\s*Projectile\.ai\[1\],\s*Projectile\.ai\[2\]\);') { throw "A chain bolt's leap carries its signature and heat on (the Arc Cannon's arcs electrify)." }
if ((Read-File (Join-Path $projDir "EnergyPlasmaBolt.cs")) -notmatch 'EnergySignatureRules\.GrowWithHeat\(BlastRadius, EnergyBoltSignatures\.HeatOf\(Projectile\)\)') { throw "The Antimatter Cannon's blast grows with the heat." }

$sig = Read-File (Join-Path $projDir "EnergyBoltSignatures.cs")
foreach ($pin in @('if \(bolt\.owner != Main\.myPlayer\)', 'if \(Main\.netMode == NetmodeID\.MultiplayerClient\)', 'npc\.boss \|\| npc\.knockBackResist <= 0f',
                   '!Collision\.CanHitLine\(centre, 1, 1, npc\.position, npc\.width, npc\.height\)',
                   'target\.AddBuff\(BuffID\.OnFire, S\.HotRoundBurnTicks\);', 'FeedFromHit\(S\.SpearheadHeat, bolt\.damage\)', 'modifiers\.SourceDamage \*= S\.PointBlankMult;',
                   'modifiers\.SourceDamage \*= 1f \+ S\.NovaTargetShare;', 'modifiers\.SourceDamage \*= S\.IonMult\(', 'target\.AddBuff\(ModContent\.BuffType<Electrified>\(\), S\.ElectrifyTicks\);',
                   'ModContent\.ProjectileType<SingularityWell>\(\)', 'S\.StellarTrailShare', 'bolt\.damage \* S\.StarDamage')) {
    if ($sig -notmatch $pin) { throw "EnergyBoltSignatures must carry '$pin'." }
}
$npc = Read-File (Join-Path $repoRoot "Content\Globals\EnergySignatureGlobalNPC.cs")
if ($npc -notmatch 'modifiers\.Defense\.Flat -= EnergySignatureRules\.ElectrifyDefense;' -or $npc -notmatch 'InstancePerEntity => true') { throw "Electrified takes 8 defense off, like Ichor (Defense.Flat)." }
foreach ($buff in @("Electrified", "IonCharge")) {
    $src = Read-File (Join-Path $repoRoot "Content\Buffs\$buff.cs")
    if ($src -notmatch 'Main\.debuff\[Type\] = true;') { throw "$buff is a debuff." }
}
$well = Read-File (Join-Path $projDir "SingularityWell.cs")
foreach ($pin in @('EnergyBoltSignatures\.Tug\(Projectile\.Center, S\.WellRange', 'Projectile\.owner == Main\.myPlayer && Projectile\.timeLeft % S\.WellPulseTicks == 0', 'Projectile\.friendly = false;')) {
    if ($well -notmatch $pin) { throw "SingularityWell must carry '$pin'." }
}

# --- 3. The art and the texts -----------------------------------------------------------------------
foreach ($png in @("Content\Buffs\Electrified.png", "Content\Buffs\IonCharge.png", "Content\Projectiles\Ranger\SingularityWell.png")) {
    if (-not (Test-Path (Join-Path $repoRoot $png))) { throw "$png is missing; run its generator (tools\gen_buffs.ps1, tools\gen_bolts.ps1)." }
}
if ((Read-File (Join-Path $repoRoot "tools\gen_buffs.ps1")) -notmatch '"Electrified\.png"' -or (Read-File (Join-Path $repoRoot "tools\gen_buffs.ps1")) -notmatch '"IonCharge\.png"') { throw "tools\gen_buffs.ps1 draws the two signature debuffs." }
if ((Read-File (Join-Path $repoRoot "tools\gen_bolts.ps1")) -notmatch "n='SingularityWell'") { throw "tools\gen_bolts.ps1 draws the Singularity Well." }

$hjson = Read-File (Join-Path $repoRoot "en-US.hjson")
$tips = [ordered]@{
    'PulseSMG' = 'Cold burst'; 'PlasmaCarbine' = 'Hot rounds'; 'LaserRifle' = 'Steady line'; 'BeamPistol' = 'Spearhead'; 'RailgunMkII' = 'Dead weight'
    'PlasmaShotgun' = 'Point-blank'; 'TeslaCannon' = 'Extra arc'; 'IonRifle' = 'Ion charge'; 'PhotonBlaster' = 'Photon push'; 'HyperBeam' = 'Held beam'
    'PulseAccelerator' = 'Accelerates'; 'QuantumRifle' = 'Quantum leap'; 'ArcCannon' = 'Electrified'; 'FusionRifle' = 'Runs hot'; 'NeutronLauncher' = 'Gravity'
    'NovaCannon' = 'Nova:'; 'CelestialBeam' = 'Starfall'; 'AntimatterCannon' = 'Annihilation'; 'EterniaReactorCannon' = 'Twin reactor'; 'SingularityRifle' = 'Singularity:'
    'StellarRailgun' = 'Stellar trail'; 'EnergySidearm' = 'pings the moment'
}
foreach ($name in $tips.Keys) {
    $entry = [regex]::Match($hjson, "\t\t\t$name\s*:\s*\{(.*?)\n\t\t\t\}", 'Singleline').Groups[1].Value
    if ($entry -notmatch [regex]::Escape($tips[$name])) { throw "$name's tooltip must name its signature ('$($tips[$name])')." }
}
foreach ($old in @("holds the critical zone", "ridden in the critical zone", "Colossal heat, colossal reward", "Spikes heat hard")) {
    if ($hjson -match [regex]::Escape($old)) { throw "An energy tooltip still sells the old heat: '$old'." }
}
foreach ($key in @("Electrified", "IonCharge")) {
    if ($hjson -notmatch "\t\t\t$key\s*:\s*\{" -and $hjson -notmatch "$key\.DisplayName") { throw "en-US.hjson has no entry for the $key debuff." }
}

Write-Host "Energy signatures source smoke test passed."

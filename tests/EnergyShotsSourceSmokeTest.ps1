$ErrorActionPreference = "Stop"

# EVERY ENERGY WEAPON FIRES ITS OWN SHOT (D-065, 2026-12-13; the owner: "quiero q cada proyectil se
# sienta unico como en calamity, que se sienta fantaseoso y asi, y que las armas no ocupen el mismo
# proyectil que tengan diferentes animaciones", and "misma fuerza"). The 21 energy weapons and the
# Energy Sidearm fired four pale bolts between them; now each fires a class of its own in
# Content/Projectiles/Ranger/Energy, with its own sprite (tools/gen_energy_shots.ps1), flight motes,
# trail and burst (ShotFx). This test pins:
#   1. every weapon fires its own shot, and no two share one (the Celestial Beam's star is its own);
#   2. each shot is a subclass of one of the four energy bolts and changes only the LOOK -- no
#      SetDefaults, AI, ModifyHitNPC of its own, and an OnHitNPC only on top of the bolt's -- so the
#      mechanics and the damage are the bolt's, as before (EnergyDpsSourceSmokeTest's window holds);
#   3. its art: a 4-frame sheet beside it, 2x2-pure, drawn by the generator; its name in en-US.hjson;
#   4. the kit: the four bolts' look hooks, ShotFx, FlareParticle and ArcParticle.

$repoRoot = Split-Path -Parent $PSScriptRoot
function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    Get-Content -Raw $path
}

$shots = [ordered]@{
    'LaserRifle' = 'LaserLance'; 'PulseSMG' = 'PulseRing'; 'PlasmaCarbine' = 'PlasmaGlob'; 'BeamPistol' = 'BeamSpearhead'
    'RailgunMkII' = 'RailSlug'; 'PlasmaShotgun' = 'PlasmaPellet'; 'TeslaCannon' = 'TeslaOrb'; 'ArcCannon' = 'ArcSpark'
    'IonRifle' = 'IonSeeker'; 'PhotonBlaster' = 'PhotonFlare'; 'HyperBeam' = 'HyperRay'; 'PulseAccelerator' = 'AcceleratorChevron'
    'QuantumRifle' = 'QuantumPhase'; 'FusionRifle' = 'FusionSlug'; 'NeutronLauncher' = 'NeutronStar'; 'NovaCannon' = 'NovaCore'
    'CelestialBeam' = 'CelestialRay'; 'AntimatterCannon' = 'AntimatterOrb'; 'EterniaReactorCannon' = 'ReactorCore'
    'SingularityRifle' = 'SingularityRound'; 'StellarRailgun' = 'StellarComet'
}
$bases = @{
    'EnergyBolt' = @('LaserLance','PulseRing','PlasmaGlob','BeamSpearhead','RailSlug','PhotonFlare','HyperRay','AcceleratorChevron','FusionSlug','CelestialRay','CelestialStar','SingularityRound','StellarComet','SidearmBolt')
    'EnergyPlasmaBolt' = @('PlasmaPellet','NovaCore','AntimatterOrb','ReactorCore')
    'EnergyChainBolt' = @('TeslaOrb','ArcSpark')
    'EnergyHomingBolt' = @('IonSeeker','QuantumPhase','NeutronStar')
}
# Each weapon keeps the KIND of bolt it fired before: a plasma gun still blasts, a chain gun still
# leaps, a guided gun still seeks.
$wasKind = @{ 'AntimatterCannon' = 'EnergyPlasmaBolt'; 'EterniaReactorCannon' = 'EnergyPlasmaBolt'; 'NovaCannon' = 'EnergyPlasmaBolt'; 'PlasmaShotgun' = 'EnergyPlasmaBolt'
              'ArcCannon' = 'EnergyChainBolt'; 'TeslaCannon' = 'EnergyChainBolt'; 'IonRifle' = 'EnergyHomingBolt'; 'NeutronLauncher' = 'EnergyHomingBolt'; 'QuantumRifle' = 'EnergyHomingBolt' }

# --- 1. Every weapon, its own shot ----------------------------------------------------------------
$weaponDir = Join-Path $repoRoot "Content\Items\Weapons\Ranger"
$energyWeapons = Get-ChildItem $weaponDir -Filter *.cs | Where-Object { (Get-Content -Raw $_.FullName) -match ':\s*EnergyWeapon\b' } | ForEach-Object BaseName
foreach ($w in $energyWeapons) { if (-not $shots.Contains($w)) { throw "$w is an energy weapon with no shot of its own in this test (D-065): give it one." } }
foreach ($w in $shots.Keys) {
    $src = Read-File (Join-Path $weaponDir "$w.cs")
    if ($src -notmatch "protected override int EnergyProjectile =>\s*ModContent\.ProjectileType<$($shots[$w])>\(\);") { throw "$w must fire its own shot, $($shots[$w]) (EnergyProjectile)." }
    $kind = if ($wasKind.ContainsKey($w)) { $wasKind[$w] } else { 'EnergyBolt' }
    if ($bases[$kind] -notcontains $shots[$w]) { throw "$w fired an $kind; its own shot must be one too, so its mechanics stay ($($shots[$w]))." }
}
$unique = @($shots.Values | Select-Object -Unique)
if ($unique.Count -ne $shots.Count) { throw "Two energy weapons share a shot; each fires its own (D-065)." }
$sidearm = Read-File (Join-Path $repoRoot "Content\Items\Weapons\Promotion\EnergySidearm.cs")
if ($sidearm -notmatch 'Item\.shoot = ModContent\.ProjectileType<SidearmBolt>\(\);') { throw "The Energy Sidearm fires its own SidearmBolt." }
$sig = Read-File (Join-Path $repoRoot "Content\Projectiles\Ranger\EnergyBoltSignatures.cs")
if ($sig -notmatch 'ModContent\.ProjectileType<Energy\.CelestialStar>\(\)') { throw "The Celestial Beam's starfall calls down its own CelestialStar." }

# --- 2. Each shot: a subclass that changes only the look -------------------------------------------
$shotDir = Join-Path $repoRoot "Content\Projectiles\Ranger\Energy"
$gen = Read-File (Join-Path $repoRoot "tools\gen_energy_shots.ps1")
$hjson = Read-File (Join-Path $repoRoot "en-US.hjson")
Add-Type -AssemblyName System.Drawing
$all = foreach ($b in $bases.Keys) { foreach ($n in $bases[$b]) { @{ N = $n; B = $b } } }
foreach ($s in $all) {
    $src = Read-File (Join-Path $shotDir "$($s.N).cs")
    if ($src -notmatch "namespace Eternia\.Content\.Projectiles\.Ranger\.Energy") { throw "$($s.N) lives in Eternia.Content.Projectiles.Ranger.Energy (its texture path)." }
    if ($src -notmatch "public class $($s.N) : $($s.B)\b") { throw "$($s.N) must be a $($s.B)." }
    foreach ($forbidden in @('override void SetDefaults', 'override void AI\(', 'override void ModifyHitNPC', 'override void OnSpawn', 'Projectile\.penetrate\s*=', 'Projectile\.damage\s*=', 'Projectile\.extraUpdates\s*=', 'Projectile\.velocity\s*=')) {
        if ($src -match $forbidden) { throw "$($s.N) changes its bolt's mechanics ('$forbidden'); a shot of its own is only a look (D-065, same strength)." }
    }
    if ($src -match 'override void OnHitNPC' -and $src -notmatch 'base\.OnHitNPC\(target, hit, damageDone\);') { throw "$($s.N) overrides OnHitNPC without the bolt's own (its signature, its leap)." }
    foreach ($look in @('protected override void FlightFx\(\)', 'public override bool PreDraw', 'public override void OnKill', 'base\.SetStaticDefaults\(\);')) {
        if ($src -notmatch $look) { throw "$($s.N) must have its own look: '$look'." }
    }
    if ($src -notmatch '// The [^\n]*(own|starfall)') { throw "$($s.N)'s comment must say whose shot it is." }

    $png = Join-Path $shotDir "$($s.N).png"
    if (-not (Test-Path $png)) { throw "$($s.N) has no sprite; run tools\gen_energy_shots.ps1." }
    if ($gen -notmatch "n='$($s.N)'") { throw "tools\gen_energy_shots.ps1 must draw $($s.N)." }
    $bmp = [System.Drawing.Bitmap]::FromFile($png)
    try {
        if ($bmp.Height % 4 -ne 0) { throw "$($s.N).png must split into the bolt's 4 frames." }
        $fh = $bmp.Height / 4
        if ($bmp.Width -gt 48 -or $fh -gt 48 -or $bmp.Width -lt 4 -or $fh -lt 4) { throw "$($s.N).png frames are $($bmp.Width)x$fh; shots are small (4-48 px a side)." }
        for ($y = 0; $y -lt $bmp.Height; $y += 2) { for ($x = 0; $x -lt $bmp.Width; $x += 2) {
            $a = $bmp.GetPixel($x, $y).ToArgb()
            if ($a -ne $bmp.GetPixel($x + 1, $y).ToArgb() -or $a -ne $bmp.GetPixel($x, $y + 1).ToArgb() -or $a -ne $bmp.GetPixel($x + 1, $y + 1).ToArgb()) { throw "$($s.N).png is not 2x2-pure at ($x,$y)." }
        } }
    } finally { $bmp.Dispose() }

    if ($hjson -notmatch "$($s.N)\.DisplayName" -and $hjson -notmatch "(?s)\t\t\t$($s.N)\s*:\s*\{\s*DisplayName") { throw "en-US.hjson has no name for $($s.N)." }
}
$classes = @(Get-ChildItem $shotDir -Filter *.cs | ForEach-Object BaseName)
foreach ($c in $classes) { if (-not ($all | Where-Object { $_.N -eq $c })) { throw "$c.cs is in Energy\ but not in this test; add it." } }

# --- 3. The kit ------------------------------------------------------------------------------------
$projDir = Join-Path $repoRoot "Content\Projectiles\Ranger"
foreach ($b in $bases.Keys) {
    $src = Read-File (Join-Path $projDir "$b.cs")
    foreach ($pin in @('protected virtual void FlightFx\(\)', 'protected virtual int TicksPerFrame', 'FlightFx\(\);', 'ProjectileFx\.Animate\(Projectile, TicksPerFrame\);', 'Main\.projFrames\[Type\] = 4;')) {
        if ($src -notmatch $pin) { throw "$b must carry the look hook '$pin'." }
    }
}
$fx = Read-File (Join-Path $repoRoot "Content\Projectiles\ShotFx.cs")
foreach ($pin in @('public static void Ribbon\(', 'public static void Halo\(', 'public static void Flare\(', 'public static void Arc\(', 'public static void Muzzle\(', 'public static void Sprite\(',
                   'public static Color Light\(', 'if \(Main\.dedServ\)', 'private static readonly Dictionary<long, float> cells')) {
    if ($fx -notmatch $pin) { throw "ShotFx must carry '$pin'." }
}
foreach ($p in @('FlareParticle', 'ArcParticle')) {
    $src = Read-File (Join-Path $repoRoot "Content\Particles\$p.cs")
    if ($src -notmatch "public class $p : Particle" -or $src -notmatch 'public override bool Additive => true;') { throw "$p is an additive Particle." }
}

Write-Host "Energy shots source smoke test passed ($($all.Count) shots)."

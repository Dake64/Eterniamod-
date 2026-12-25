$ErrorActionPreference = "Stop"

# EVERY GUN FIRES ITS OWN ROUND (D-065, 2026-12-13; the owner: "quiero q cada proyectil se sienta
# unico como en calamity", and for the ammo: "deja algunas q se conviertan y otras q conserven su
# efecto"). The 15 Gunslinger guns, the 9 tech prototypes and the Training Pistol fired vanilla's
# bullets. Now each has a round of its own in Content/Projectiles/Ranger/Guns (a GunRound, its sprite
# from tools/gen_gun_rounds.ps1). The rule for the ammo:
#   - a gun whose signature IS its round (fire, frost, venom, thunder, the collapse, a phantom, a
#     vortex) and the tech prototypes CONVERT: every bullet becomes the round, and the ammo adds only
#     its damage, knockback and speed -- the DPS tests count the ammo's damage the same, so the
#     windows hold;
#   - a gun whose signature is how it shoots (its rhythm, its pellets, its sight, the weak points)
#     KEEPS the ammo's effect: the ammo's bullet flies as vanilla made it, dressed in the round's look
#     (GunRoundLook, synced so every client draws it).
# A round is only a look on a plain bullet: no hit hooks of its own, nothing that changes the numbers.

$repoRoot = Split-Path -Parent $PSScriptRoot
function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    Get-Content -Raw $path
}

$convert = [ordered]@{
    'HellfireRepeater' = 'HellfireRound'; 'FrostSweeper' = 'FrostShard'; 'RattlerSMG' = 'RattlerFang'; 'StormMinigun' = 'StormRound'
    'SingularityBarrage' = 'CollapseRound'; 'SpectralShredder' = 'PhantomRound'; 'TwinVortexSMG' = 'VortexTwin'; 'VortexRipper' = 'VortexLance'
}
$keep = [ordered]@{
    'ScrapPistol' = 'ScrapShot'; 'TwinDerringer' = 'DerringerBall'; 'Chatterbox' = 'ChatterPellet'; 'Autoloader' = 'AutoloaderSlug'
    'MythrilRipper' = 'MythrilNeedle'; 'Suppressor' = 'SuppressorRound'; 'ChlorophyteAutogun' = 'SporeRound'
}
$prototypes = [ordered]@{
    'CoilPistol' = 'CoilSlug'; 'ElectromagneticRifle' = 'FieldDart'; 'ExperimentalPhotonRifle' = 'PhotonBead'; 'ExperimentalPlasmaShotgun' = 'PlasmaSpatter'
    'PulseLauncher' = 'PulseCharge'; 'RailgunPrototype' = 'ProtoSlug'; 'SparkCarbine' = 'CarbineSpark'; 'TeslaRepeater' = 'TeslaBead'; 'UnstablePlasmaCannon' = 'UnstableOrb'
}
$weaponDir = Join-Path $repoRoot "Content\Items\Weapons\Ranger"

# --- 1. Every bullet gun, its own round, and no two share one -------------------------------------
$all = @{}
foreach ($m in @($convert, $keep, $prototypes)) { foreach ($k in $m.Keys) { $all[$k] = $m[$k] } }
$all['TrainingPistol'] = 'TrainingRound'
if (@($all.Values | Select-Object -Unique).Count -ne $all.Count) { throw "Two guns share a round; each fires its own (D-065)." }

Get-ChildItem (Join-Path $repoRoot "Content\Items") -Recurse -Filter *.cs | ForEach-Object {
    $src = Get-Content -Raw $_.FullName
    if ($src -match 'useAmmo\s*=\s*AmmoID\.Bullet' -and $src -notmatch 'abstract class' -and -not $all.ContainsKey($_.BaseName) -and $src -notmatch ':\s*GunnerGun\b') {
        throw "$($_.BaseName) fires bullets but has no round of its own in this test (D-065)."
    }
}

foreach ($g in $convert.Keys + $keep.Keys) {
    $src = Read-File (Join-Path $weaponDir "$g.cs")
    if ($src -notmatch "public override int Round => ModContent\.ProjectileType<$($all[$g])>\(\);") { throw "$g must fire its own round, $($all[$g])." }
    $converts = $src -match 'public override bool ConvertsAmmo => true;'
    if ($convert.Contains($g) -and -not $converts) { throw "$g's signature is its round: it converts its ammo." }
    if ($keep.Contains($g) -and $converts) { throw "$g's signature is how it shoots: it keeps the ammo's effect." }
}
foreach ($g in $prototypes.Keys) {
    $src = Read-File (Join-Path $weaponDir "$g.cs")
    # (a PrototypeGun since D-077, 2026-12-24: a GunnerGun that always converts)
    if ($src -notmatch "class $g : PrototypeGun\b" -or $src -notmatch "public override int Round => ModContent\.ProjectileType<$($prototypes[$g])>\(\);" -or
        (Read-File (Join-Path $weaponDir "PrototypeGun.cs")) -notmatch 'abstract class PrototypeGun : GunnerGun[\s\S]*sealed override bool ConvertsAmmo => true;') {
        throw "$g (a tech prototype) converts its ammo into its own $($prototypes[$g])."
    }
}
$training = Read-File (Join-Path $repoRoot "Content\Items\Weapons\Promotion\TrainingPistol.cs")
if ($training -notmatch 'SubclassLockedItem, IOwnRound' -or $training -notmatch 'ProjectileType<TrainingRound>\(\)' -or $training -notmatch 'public bool ConvertsAmmo => false;') {
    throw "The Training Pistol keeps its ammo's effect, wearing its TrainingRound."
}

# --- 2. The base gun: converts or dresses, and marks the heavy round ------------------------------
$base = Read-File (Join-Path $weaponDir "GunnerGun.cs")
foreach ($pin in @('public abstract class GunnerGun : ModItem, IOwnRound', 'public abstract int Round \{ get; \}', 'public virtual bool ConvertsAmmo => false;',
                   'if \(ConvertsAmmo\)\s*\{\s*type = Round;', 'heavy && ConvertsAmmo \? 1f : 0f', 'GunRoundLook\.MarkHeavy\(Main\.projectile\[p\]\);')) {
    if ($base -notmatch $pin) { throw "GunnerGun must carry '$pin'." }
}

# --- 3. The look on a kept bullet ------------------------------------------------------------------
$look = Read-File (Join-Path $repoRoot "Content\Globals\GunRoundLook.cs")
foreach ($pin in @('public override bool InstancePerEntity => true;', 'entity\.aiStyle == ProjAIStyleID\.Arrow', '!gun\.ConvertsAmmo',
                   'public override void SendExtraAI', 'public override void ReceiveExtraAI', 'TrailingMode\[projectile\.type\] < 0',
                   'look\.Paint\(projectile', 'Look\?\.Burst\(projectile', 'public static Color AmmoColor\(int type\)')) {
    if ($look -notmatch $pin) { throw "GunRoundLook must carry '$pin'." }
}
if ($look -match 'projectile\.(damage|penetrate|velocity|ai\[)\s*=' -or $look -match 'ModifyHitNPC|OnHitNPC') { throw "GunRoundLook is only a look: it never touches a bullet's numbers." }

# --- 4. Each round: a look on a plain bullet, its sprite, its name --------------------------------
$roundDir = Join-Path $repoRoot "Content\Projectiles\Ranger\Guns"
$gunRound = Read-File (Join-Path $roundDir "GunRound.cs")
foreach ($pin in @('Projectile\.width = 4;', 'Projectile\.height = 4;', 'Projectile\.penetrate = 1;', 'Projectile\.extraUpdates = 1;', 'Projectile\.timeLeft = 600;',
                   'public virtual void Fly\(Projectile p', 'public virtual void Paint\(Projectile p', 'public virtual void Burst\(Projectile p', 'Main\.projFrames\[Type\] = 4;')) {
    if ($gunRound -notmatch $pin) { throw "GunRound must carry '$pin' (a vanilla Bullet's numbers, and the look)." }
}
$gen = Read-File (Join-Path $repoRoot "tools\gen_gun_rounds.ps1")
$hjson = Read-File (Join-Path $repoRoot "en-US.hjson")
Add-Type -AssemblyName System.Drawing
foreach ($g in $all.Keys) {
    $r = $all[$g]
    $src = Read-File (Join-Path $roundDir "$r.cs")
    if ($src -notmatch "public class $r : GunRound\b") { throw "$r must be a GunRound." }
    if ($src -notmatch 'protected override Color Hue') { throw "$r must have its own colour." }
    if ($src -notmatch "// The [^\n]*'s own round \(D-065\)") { throw "$r's comment must say whose round it is." }
    # Two exceptions, D-077: the Rattler's fangs slither to the foe its viper is on (ai[0]); and the Vortex Ripper's STASIS stops its round in the air and lets it
    # go again, which is the whole weapon. It may steer itself; its numbers stay a bullet's all the same.
    $mechanics = @('override void SetDefaults', 'override void AI\(', 'override void ModifyHitNPC', 'override void OnHitNPC', '\.damage\s*=', '\.penetrate\s*=', '\.velocity\s*=')
    if ($r -eq 'RattlerFang') {
        $mechanics = $mechanics | Where-Object { $_ -notin @('override void AI\(', '\.velocity\s*=') }
        if ($src -notmatch 'base\.AI\(\);' -or $src -notmatch 'int i = \(int\)Projectile\.ai\[0\] - 1;') { throw "With no viper out the RattlerFang flies as every round does (ai[0], base.AI)." }
    }
    if ($r -eq 'VortexLance') {
        $mechanics = $mechanics | Where-Object { $_ -notin @('override void AI\(', '\.velocity\s*=') }
        if ($src -notmatch 'base\.AI\(\);') { throw "Out of its stasis the VortexLance flies as every round does (base.AI)." }
    }
    if ($r -eq 'PhotonBead') {
        # (the Experimental Photon Rifle's light bounces, which is the whole weapon: in as it goes out, no faster)
        $mechanics = $mechanics | Where-Object { $_ -ne '\.velocity\s*=' }
        if ($src -notmatch 'Bounced >= ExperimentalPhotonRifle\.Bounces') { throw "The PhotonBead bounces so many times and no more." }
    }
    foreach ($forbidden in $mechanics) {
        if ($src -match $forbidden) { throw "$r changes a bullet's mechanics ('$forbidden'); a round is only a look (D-065)." }
    }
    if ($gen -notmatch "n='$r'") { throw "tools\gen_gun_rounds.ps1 must draw $r." }
    $png = Join-Path $roundDir "$r.png"
    if (-not (Test-Path $png)) { throw "$r has no sprite; run tools\gen_gun_rounds.ps1." }
    $bmp = [System.Drawing.Bitmap]::FromFile($png)
    try {
        if ($bmp.Height % 4 -ne 0) { throw "$r.png must split into 4 frames." }
        $fh = $bmp.Height / 4
        if ($bmp.Width -gt 24 -or $fh -gt 32 -or $bmp.Width -lt 4 -or $fh -lt 4) { throw "$r.png frames are $($bmp.Width)x$fh; a round is small, as a bullet is." }
        for ($y = 0; $y -lt $bmp.Height; $y += 2) { for ($x = 0; $x -lt $bmp.Width; $x += 2) {
            $a = $bmp.GetPixel($x, $y).ToArgb()
            if ($a -ne $bmp.GetPixel($x + 1, $y).ToArgb() -or $a -ne $bmp.GetPixel($x, $y + 1).ToArgb() -or $a -ne $bmp.GetPixel($x + 1, $y + 1).ToArgb()) { throw "$r.png is not 2x2-pure at ($x,$y)." }
        } }
    } finally { $bmp.Dispose() }
    if ($hjson -notmatch "$r\.DisplayName" -and $hjson -notmatch "(?s)\t\t\t$r\s*:\s*\{\s*DisplayName") { throw "en-US.hjson has no name for $r." }
}
$classes = @(Get-ChildItem $roundDir -Filter *.cs | ForEach-Object BaseName | Where-Object { $_ -notin @('GunRound', 'IOwnRound') })
foreach ($c in $classes) { if ($all.Values -notcontains $c) { throw "$c.cs is in Guns\ but no gun fires it in this test; add it." } }

Write-Host "Gun rounds source smoke test passed ($($all.Count) guns: $($convert.Count + $prototypes.Count) convert, $($keep.Count + 1) keep the ammo)."

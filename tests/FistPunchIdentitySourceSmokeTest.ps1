$ErrorActionPreference = "Stop"

# Every fist throws ITS OWN punch. Owner, 2026-09-14: "el sprite del misil es el mismo vdd?" --
# all thirteen fists threw the same tan hand while every Swordsman blade had a slash of its own
# -- and then "haz que cada uno tenga un sprite diferente": not a recolour, a different HAND.
# Each fist ships a <Fist>_Punch.png beside its icon (tools/gen_punches.ps1: wraps, a knuckle
# bar, a gold plate, thorns, flames, a claw, a boxing glove, ice, a halo, a crescent, drips, a
# crystal, an aura; since 2026-12-24, D-078, tools/weapons/Fists.js draws it with the gauntlet it
# belongs to) and names the dust the punch trails; FighterPunchProjectile reads both off
# the held IFistWeapon when it spawns (and once in AI, for the remote clients that never see
# OnSpawn). None of it touches the numbers.

Add-Type -AssemblyName System.Drawing
$repoRoot = Split-Path -Parent $PSScriptRoot
$fistDir = Join-Path $repoRoot "Content\Items\Weapons\Fighter"

# Fist -> the dust its punch trails. A fist with a debuff trails THAT debuff, so the trail tells
# you what the hit will do; the rest trail what they are made of (cloth, iron, gold, light...);
# the bare trainer's glove keeps the interface's smoke.
$trail = [ordered]@{
    PaddedFists          = 'Cloud'          # wraps
    IronKnuckles         = 'Iron'           # filings
    ProspectorsGauntlets = 'GoldCoin'       # gold fever
    TrainingGauntlet     = $null            # bare knuckles: smoke
    ThornfistGauntlets   = 'Poisoned'
    MoltenKnuckles       = 'Torch'
    BloodfeastGauntlets  = 'Blood'
    MythrilBrawlers      = 'IceTorch'
    HallowedKnuckles     = 'Enchanted_Gold' # light
    NightfallGauntlets   = 'Ichor'
    PlaguebringerFists   = 'Venom'
    LuminiteKnuckles     = 'Electric'       # lunar charge
    EternalFury          = 'Shadowflame'
}

# --- 1. Every fist is an IFistWeapon with a punch sprite of its own, and the trail it names -----

$fists = Get-ChildItem -Path $fistDir -Filter "*.cs" | Where-Object { $_.Name -ne "FistEffects.cs" }
if ($fists.Count -ne $trail.Count) { throw "Expected $($trail.Count) fist weapons in $fistDir; found $($fists.Count). Add the new one to the trail table (and tools/gen_punches.ps1)." }

$hashes = @{}
$masks = @{}
foreach ($file in $fists) {
    $name = $file.BaseName
    if (-not $trail.Contains($name)) { throw "$name is not in the trail table; every fist names what its punch sheds." }
    $src = Get-Content -Raw $file.FullName

    if ($src -notmatch "class $name : ModItem, IFistWeapon") {
        throw "$name must implement IFistWeapon: the punch reads its sprite and dust off the interface, so a fist outside it throws the shared tan hand."
    }

    $expected = $trail[$name]
    $override = [regex]::Match($src, 'public int PunchDust => DustID\.(\w+);')
    if ($null -eq $expected) {
        if ($override.Success) { throw "$name's punch trails the interface's smoke, not DustID.$($override.Groups[1].Value); update the trail table if that changed on purpose." }
    }
    elseif (-not $override.Success -or $override.Groups[1].Value -ne $expected) {
        throw "$name's punch should trail DustID.$expected; found '$($override.Value)'."
    }

    $png = Join-Path $fistDir ($name + "_Punch.png")
    if (-not (Test-Path $png)) { throw "$name has no punch sprite ($png); run node tools/gen_weapons.js --only Fists." }

    $img = [System.Drawing.Image]::FromFile($png); $bmp = New-Object System.Drawing.Bitmap $img; $img.Dispose()
    try {
        $w = $bmp.Width; $h = $bmp.Height
        if ($w -ne $h -or $w -lt 24 -or $w -gt 36 -or ($w % 2) -ne 0) { throw "${name}_Punch.png is ${w}x${h}; a punch is a square 24..36 px at 2x2 (the 30x30 hitbox)." }
        $opaque = 0; $sb = New-Object System.Text.StringBuilder; $mb = New-Object System.Text.StringBuilder
        for ($y = 0; $y -lt $h; $y += 2) { for ($x = 0; $x -lt $w; $x += 2) {
            $p = $bmp.GetPixel($x, $y); [void]$sb.Append($p.ToArgb()); [void]$mb.Append([int]($p.A -gt 0)); if ($p.A -gt 0) { $opaque++ }
        } }
        if ($opaque -lt 40) { throw "${name}_Punch.png has only $opaque opaque art pixels; that is not a fist." }
        $hashes[$name] = $sb.ToString()
        $masks[$name] = "$w`:" + $mb.ToString()
    } finally { $bmp.Dispose() }
}

# --- 2. Thirteen fists, thirteen different HANDS (a different silhouette, not a recolour) -------

$names = @($hashes.Keys)
for ($i = 0; $i -lt $names.Count; $i++) { for ($j = $i + 1; $j -lt $names.Count; $j++) {
    if ($hashes[$names[$i]] -eq $hashes[$names[$j]]) { throw "$($names[$i]) and $($names[$j]) throw the same punch sprite." }
    if ($masks[$names[$i]] -eq $masks[$names[$j]]) { throw "$($names[$i]) and $($names[$j]) throw the same shape in different colours; each fist is a different hand." }
} }

# --- 3. The interface carries sprite and dust; the projectile uses them -------------------------

$iface = Get-Content -Raw (Join-Path $repoRoot "Content\Items\IFistWeapon.cs")
if ($iface -notmatch 'string PunchTexture => this is ModItem item \? item\.Texture \+ "_Punch" : null;') {
    throw "IFistWeapon.PunchTexture should default to the item's texture path plus _Punch."
}
if ($iface -notmatch 'int PunchDust => DustID\.Smoke;') { throw "IFistWeapon.PunchDust should default to smoke (bare knuckles)." }

$punch = Get-Content -Raw (Join-Path $repoRoot "Content\Projectiles\FighterPunchProjectile.cs")
if ($punch -match 'override\s+string\s+Texture') { throw "FighterPunchProjectile keeps its shared sprite as the fallback; no Texture override." }
$look = [regex]::Match($punch, 'private void LookAtFist\(\)(.*?)\n        \}', 'Singleline').Groups[1].Value
if ([string]::IsNullOrEmpty($look)) { throw "FighterPunchProjectile needs LookAtFist(), the one place it reads the held fist." }
if ($look -notmatch 'fistDust = fist\.PunchDust;' -or $look -notmatch 'fist\.PunchTexture' -or $look -notmatch 'ModContent\.HasAsset\(path\)' -or $look -notmatch 'fistTexture = ModContent\.Request<Texture2D>\(path\);') {
    throw "LookAtFist must take the fist's PunchDust and request its PunchTexture (only if the asset exists)."
}
if ($look -notmatch 'fist\.ConfigurePunch\(Projectile\);') { throw "LookAtFist must let the fist shape the punch (ConfigurePunch)." }
if ($punch -notmatch 'OnSpawn\([^)]*\)\s*\{[^}]*LookAtFist\(\);' -or $punch -notmatch 'public override void AI\(\)\s*\{\s*LookAtFist\(\);') {
    throw "The punch must look at its fist in OnSpawn AND once in AI (a remote client never runs OnSpawn)."
}
$preDraw = [regex]::Match($punch, 'public override bool PreDraw\(ref Color lightColor\)(.*?)\n        \}', 'Singleline').Groups[1].Value
if ($preDraw -notmatch 'if \(fistTexture == null \|\| Main\.dedServ\)\s*\{\s*return true;' -or $preDraw -notmatch 'Projectile\.rotation' -or $preDraw -notmatch 'return false;') {
    throw "PreDraw must draw the fist's own sprite (spinning with Projectile.rotation) and fall back to the shared one when the fist has none."
}
$ai = [regex]::Match($punch, 'public override void AI\(\)(.*?)\n        \}', 'Singleline').Groups[1].Value
if ($ai -notmatch 'fistDust\s*\)' -or $ai -match 'DustID\.Smoke') { throw "The punch's trail must be the fist's dust, not a hard-coded DustID.Smoke." }

# --- 4. The generators know every fist: Fists.js draws its punch, gen_punches.ps1 leaves it alone ---

$gen = Get-Content -Raw (Join-Path $repoRoot "tools\gen_punches.ps1")
$design = Get-Content -Raw (Join-Path $repoRoot "tools\weapons\Fists.js")
if ($design -notmatch '_Punch') { throw "tools/weapons/Fists.js draws every fist's punch (D-078)." }
foreach ($name in $trail.Keys) {
    if ($gen -notmatch "n='$name'") { throw "tools/gen_punches.ps1 does not draw a punch for $name." }
}

Write-Host "Fist punch identity source smoke test passed ($($fists.Count) fists, $($fists.Count) distinct punch sprites)."

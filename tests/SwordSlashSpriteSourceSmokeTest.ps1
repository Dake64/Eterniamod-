$ErrorActionPreference = "Stop"

# Every SlashStyle throws its OWN sprite. The owner's complaint was exact: "los proyectiles de
# las espadas tienen el mismo sprite". Four white crescents were shared by nineteen styles and
# tinted at draw time, so thirteen blades threw the identical shape in a slightly different red.
#
# This test ties the files to the code that uses them, per docs/decision-log.md (2026-09-10):
# "existe y mide X" proved nothing for the helmets or the Eternal. So it checks, in order:
#
#   1. the enum in the code, and one sprite per value -- a style without a file fails the mod
#      at load (CrimsonSlash requests them all in SetStaticDefaults);
#   2. that CrimsonSlash actually loads by style and draws the file UNTINTED, because the colour
#      is baked into the pixels -- a Color tint would multiply it back down to a flat red;
#   3. that the sprites are pixel art the way the reference is (measured off 36 Calamity sword
#      beams): hard alpha, a dark outline and a hot core, 5+ tones, no feathering;
#   4. that NO TWO ARE THE SAME -- the literal complaint;
#   5. that each style's colour is its weapon's SlashColor, so the art and the code agree;
#   6. that the arcs outside the enum (Guillotine, the two Soulforged blades', the bosses') are
#      pointed the way their rotation code expects. Since 2026-12-13 (D-065) the Greatsaber
#      throws its own arc (SoulGreatSlash, gold) instead of the Sabre's.

Add-Type -AssemblyName System.Drawing

$repoRoot = Split-Path -Parent $PSScriptRoot
$slashDir = Join-Path $repoRoot "Content\Projectiles\Warrior\Slashes"
$slashCs = Get-Content -Raw (Join-Path $repoRoot "Content\Projectiles\Warrior\CrimsonSlash.cs")
$ifaceCs = Get-Content -Raw (Join-Path $repoRoot "Content\Items\IBleedWeapon.cs")

function Read-Bitmap($path) {
    $src = [System.Drawing.Image]::FromFile($path)
    try { return New-Object System.Drawing.Bitmap $src } finally { $src.Dispose() }
}

function ToHue($c) {
    $r = $c.R / 255.0; $g = $c.G / 255.0; $b = $c.B / 255.0
    $mx = [Math]::Max($r, [Math]::Max($g, $b)); $mn = [Math]::Min($r, [Math]::Min($g, $b)); $d = $mx - $mn
    $l = ($mx + $mn) / 2.0
    if ($d -lt 1e-6) { return @(0.0, 0.0, $l) }
    $s = if ($l -gt 0.5) { $d / (2.0 - $mx - $mn) } else { $d / ($mx + $mn) }
    $h = 0.0
    if ($mx -eq $r) { $h = ($g - $b) / $d; if ($g -lt $b) { $h += 6.0 } }
    elseif ($mx -eq $g) { $h = ($b - $r) / $d + 2.0 }
    else { $h = ($r - $g) / $d + 4.0 }
    return @(($h * 60.0), $s, $l)
}

function HueDistance($a, $b) {
    $d = [Math]::Abs($a - $b) % 360.0
    if ($d -gt 180.0) { $d = 360.0 - $d }
    return $d
}

# --- 1. The enum, and one file per value ---------------------------------------------

if ($ifaceCs -notmatch '(?s)enum SlashStyle\s*\{(.*?)\}') {
    throw "IBleedWeapon.cs no longer declares the SlashStyle enum."
}

$styles = @()
foreach ($line in ($Matches[1] -split "`n")) {
    $clean = ($line -replace '//.*$', '').Trim().TrimEnd(',').Trim()
    if ($clean -match '^[A-Za-z_][A-Za-z0-9_]*$') { $styles += $clean }
}

if ($styles.Count -lt 19) {
    throw "Parsed only $($styles.Count) SlashStyle values; expected at least 19."
}

$missing = @($styles | Where-Object { -not (Test-Path (Join-Path $slashDir "$_.png")) })
if ($missing.Count -gt 0) {
    throw "SlashStyle values with no sprite in Content\Projectiles\Warrior\Slashes (the mod would fail to load): $($missing -join ', ')"
}

# --- 2. The code loads BY STYLE and draws the file untinted ----------------------------

if ($slashCs -notmatch '"ETERNIA/Content/Projectiles/Warrior/Slashes/"') {
    throw "CrimsonSlash no longer points at the Slashes folder."
}

if ($slashCs -notmatch 'Enum\.GetValues<SlashStyle>\(\)' -or $slashCs -notmatch 'SlashTextureFolder \+ s\b') {
    throw "CrimsonSlash must request one texture per SlashStyle value (folder + style name) so a missing file fails at load, not mid-fight."
}

if ($slashCs -notmatch 'styleTextures\[\(int\)style\]') {
    throw "CrimsonSlash.PreDraw must pick the texture by the slash's own style."
}

if ($slashCs -match 'CrimsonSlash_(Heavy|Pierce|Return)') {
    throw "CrimsonSlash still references the old shared crescents (_Heavy/_Pierce/_Return)."
}

# The colour is in the pixels now. Tinting by slashColor would flatten every sprite back into
# a single red, which is the exact bug this replaces.
if ($slashCs -match 'Color draw = slashColor') {
    throw "CrimsonSlash.PreDraw tints the sprite by slashColor; the colour is baked into the file and must be drawn with Color.White."
}

if ($slashCs -notmatch 'Color draw = Color\.White \* fade') {
    throw "CrimsonSlash.PreDraw should draw the sprite as Color.White * fade."
}

# Growing / Quake / Return write their swell into Projectile.scale; the draw has to read it or
# the hitbox grows while the picture does not.
if ($slashCs -notmatch 'float drawScale = Projectile\.scale \* pop') {
    throw "CrimsonSlash.PreDraw must draw at Projectile.scale so Growing/Quake/Return are visibly larger, not just hitbox-larger."
}

# --- 3 + 4. Pixel art, and no two alike ---------------------------------------------

$signatures = @{}
$others = @("Guillotine", "SoulSlash", "SoulGreatSlash", "PrototypeEnergySlash", "PrototypeClawSlash")
$allNames = @($styles) + $others

$hueOf = @{}

foreach ($name in $allNames) {
    $path = Join-Path $slashDir "$name.png"
    if (-not (Test-Path $path)) { throw "Missing Content\Projectiles\Warrior\Slashes\$name.png" }

    $bmp = Read-Bitmap $path
    try {
        $filled = 0; $semi = 0
        $colours = @{}
        $lumMin = 999.0; $lumMax = -1.0
        $sb = New-Object System.Text.StringBuilder
        # Hues are circular: 357 and 5 average to 1, not 181. Sum on the unit circle.
        $hueCos = 0.0; $hueSin = 0.0; $hueW = 0.0
        $minX = $bmp.Width; $maxX = -1; $minY = $bmp.Height; $maxY = -1
        $hotXs = @(); $hotYs = @()

        for ($y = 0; $y -lt $bmp.Height; $y++) {
            for ($x = 0; $x -lt $bmp.Width; $x++) {
                $c = $bmp.GetPixel($x, $y)
                if ($c.A -lt 8) { [void]$sb.Append('.'); continue }

                $filled++
                if ($c.A -lt 250) { $semi++ }
                $colours["$($c.R),$($c.G),$($c.B)"] = 1
                $lum = 0.299 * $c.R + 0.587 * $c.G + 0.114 * $c.B
                if ($lum -lt $lumMin) { $lumMin = $lum }
                if ($lum -gt $lumMax) { $lumMax = $lum }
                [void]$sb.Append([char](65 + (($c.R + $c.G * 3 + $c.B * 7) % 20)))

                if ($x -lt $minX) { $minX = $x }; if ($x -gt $maxX) { $maxX = $x }
                if ($y -lt $minY) { $minY = $y }; if ($y -gt $maxY) { $maxY = $y }
                if ($lum -gt 215) { $hotXs += $x; $hotYs += $y }

                # Hue of the body: mid-lightness, saturated pixels only (not the outline, not the
                # near-white core).
                $hsl = ToHue $c
                if ($hsl[1] -ge 0.25 -and $hsl[2] -ge 0.25 -and $hsl[2] -le 0.75) {
                    $rad = $hsl[0] * [Math]::PI / 180.0
                    $hueCos += [Math]::Cos($rad) * $hsl[1]; $hueSin += [Math]::Sin($rad) * $hsl[1]; $hueW += $hsl[1]
                }
            }
        }

        if ($filled -lt 60) { throw "$name.png is nearly empty ($filled px)." }
        if ($filled -ge $bmp.Width * $bmp.Height) { throw "$name.png is a solid filled rectangle -- a placeholder." }
        # Terraria's pixel scale: every art pixel is a 2x2 block (decision-log, 2026-09-11). The
        # slashes were the last projectile art still at 1x.
        if ($bmp.Width % 2 -ne 0 -or $bmp.Height % 2 -ne 0) { throw "$name.png is $($bmp.Width)x$($bmp.Height): not an even size, cannot be 2x2 blocks." }
        for ($y = 0; $y -lt $bmp.Height; $y += 2) { for ($x = 0; $x -lt $bmp.Width; $x += 2) {
            $a = $bmp.GetPixel($x, $y); $b2 = $bmp.GetPixel($x + 1, $y); $c2 = $bmp.GetPixel($x, $y + 1); $d2 = $bmp.GetPixel($x + 1, $y + 1)
            if ($a.A -lt 8 -and $b2.A -lt 8 -and $c2.A -lt 8 -and $d2.A -lt 8) { continue }
            if ($a.ToArgb() -ne $b2.ToArgb() -or $a.ToArgb() -ne $c2.ToArgb() -or $a.ToArgb() -ne $d2.ToArgb()) { throw "$name.png is not 2x2-pure at ($x,$y); slash art is drawn at Terraria's 2x2 scale." }
        } }
        if ($semi -gt 0) { throw "$name.png has $semi semi-transparent pixels; slash sprites are hard-edged pixel art (0% feathering in the reference)." }
        if ($colours.Count -lt 5) { throw "$name.png has only $($colours.Count) colours; a slash needs a rim, a body, a core and a hot tip (5+ tones), not a flat mask." }
        # A dark rim, or at least a real value range. The reference has both kinds: outlined
        # beams (Brimlash, lum 44-209) and rimless glows (Storm, lum 153-221); Phantom is the
        # latter on purpose. What neither is, is flat.
        if ($lumMin -gt 70 -and ($lumMax - $lumMin) -lt 90) { throw "$name.png is tonally flat (lum $([int]$lumMin)-$([int]$lumMax)); no rim, no depth." }
        if ($lumMax -lt 200) { throw "$name.png has no bright tone (brightest lum $([int]$lumMax)); it has no hot core." }
        if ($hotXs.Count -lt 4) { throw "$name.png has almost no hot pixels; the leading edge should burn." }

        # Orientation: the hot edge must be where the code's rotation expects the front to be.
        # +x for the Swordsman styles and the Guillotine (rotation = velocity.ToRotation()),
        # -y for the two Soul arcs (rotation = velocity.ToRotation() + PiOver2).
        $hotX = ($hotXs | Measure-Object -Average).Average
        $hotY = ($hotYs | Measure-Object -Average).Average
        $up = ($name -eq "SoulSlash" -or $name -eq "SoulGreatSlash" -or $name -eq "PrototypeEnergySlash" -or $name -eq "PrototypeClawSlash")
        if ($up) {
            if (($hotY - $minY) / [Math]::Max(1, $maxY - $minY) -gt 0.5) {
                throw "$name.png is not pointed UP (hot pixels sit low), but its code adds PiOver2 to the rotation."
            }
        }
        elseif (($hotX - $minX) / [Math]::Max(1, $maxX - $minX) -lt 0.5) {
            throw "$name.png is not pointed +x (hot pixels sit left), but its code rotates it by velocity.ToRotation()."
        }

        $key = $sb.ToString()
        if ($signatures.ContainsKey($key)) {
            throw "$name.png is pixel-identical to $($signatures[$key]).png -- two blades would throw the same sprite again."
        }
        $signatures[$key] = $name

        if ($hueW -gt 0) {
            $mean = [Math]::Atan2($hueSin, $hueCos) * 180.0 / [Math]::PI
            if ($mean -lt 0) { $mean += 360.0 }
            $hueOf[$name] = $mean
        }
    }
    finally {
        $bmp.Dispose()
    }
}

# --- 5. Each style's colour is its weapon's SlashColor -------------------------------

$weaponFiles = Get-ChildItem (Join-Path $repoRoot "Content\Items\Weapons") -Recurse -Filter *.cs
$checkedHues = 0

foreach ($f in $weaponFiles) {
    $src = Get-Content -Raw $f.FullName
    if ($src -notmatch 'SlashStyle\.(\w+)') { continue }
    $style = $Matches[1]
    if ($src -notmatch 'SlashColor\s*=>\s*new Color\(\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)\s*\)') { continue }

    $seed = [System.Drawing.Color]::FromArgb(255, [int]$Matches[1], [int]$Matches[2], [int]$Matches[3])
    $hsl = ToHue $seed
    if ($hsl[1] -lt 0.25) { continue }             # a bone-grey seed has no meaningful hue
    if (-not $hueOf.ContainsKey($style)) { continue }

    $dist = HueDistance $hsl[0] $hueOf[$style]
    if ($dist -gt 30) {
        throw "$style.png is hue $([int]$hueOf[$style]) but $($f.BaseName) declares SlashColor at hue $([int]$hsl[0]) -- the sprite was not generated from the weapon's colour."
    }
    $checkedHues++
}

if ($checkedHues -lt 15) {
    throw "Only $checkedHues style sprites could be checked against their weapon's SlashColor; expected 15+."
}

# The coupling above is only fair if the sprites can be regenerated from the code. The
# generator ships with the repo for that reason; without it, changing a SlashColor would
# leave a designer with a failing test and no way to fix it.
if (-not (Test-Path (Join-Path $repoRoot "tools\gen_slashes.ps1"))) {
    throw "tools\gen_slashes.ps1 is missing; the slash sprites could not be regenerated after a SlashColor change."
}

# --- 6. The three arcs outside the enum are referenced, and not tinted back down -----

$guillotine = Get-Content -Raw (Join-Path $repoRoot "Content\Projectiles\Warrior\SanguineGuillotine.cs")
if ($guillotine -notmatch '"ETERNIA/Content/Projectiles/Warrior/Slashes/Guillotine"') {
    throw "SanguineGuillotine should use its own Slashes/Guillotine sprite."
}
if ($guillotine -match 'return new Color\(\d+, \d+, \d+\) \* fade') {
    throw "SanguineGuillotine.GetAlpha still tints by a fixed colour; the sprite carries its own and would be multiplied down."
}

foreach ($pair in @(
    @{ File = "Content\Projectiles\Bosses\SoulSlash.cs"; Sprite = "SoulSlash" },
    @{ File = "Content\Projectiles\Bosses\PrototypeEnergySlash.cs"; Sprite = "PrototypeEnergySlash" },
    @{ File = "Content\Projectiles\Bosses\PrototypeClawSlash.cs"; Sprite = "PrototypeClawSlash" })) {
    $src = Get-Content -Raw (Join-Path $repoRoot $pair.File)
    if ($src -notmatch ('"ETERNIA/Content/Projectiles/Warrior/Slashes/' + $pair.Sprite + '"')) {
        throw "$($pair.File) should use its own Slashes/$($pair.Sprite) sprite."
    }
    if ($src -notmatch 'MathHelper\.PiOver2') {
        throw "$($pair.File) no longer rotates by PiOver2; its sprite is authored pointing UP and would fly sideways."
    }
    if ($src -match 'new Color\(150, 230, 255') {
        throw "$($pair.File) still tints its arc ice-blue; the sprite carries the colour now."
    }
}

# The Greatsaber's arc inherits the Sabre's flight (and so its PiOver2) and only swaps the sprite.
$great = Get-Content -Raw (Join-Path $repoRoot "Content\Projectiles\Bosses\SoulGreatSlash.cs")
if ($great -notmatch 'class SoulGreatSlash : SoulSlash' -or $great -notmatch '"ETERNIA/Content/Projectiles/Warrior/Slashes/SoulGreatSlash"') {
    throw "SoulGreatSlash should be a SoulSlash with its own Slashes/SoulGreatSlash sprite."
}
if ($great -match 'SetDefaults|AI\(\)|damage|penetrate') {
    throw "SoulGreatSlash should only change the look; its strike is the Sabre's arc's."
}
$greatsaber = Get-Content -Raw (Join-Path $repoRoot "Content\Items\Weapons\Boss\SoulforgedGreatsaber.cs")
if ($greatsaber -notmatch 'ProjectileType<SoulGreatSlash>') {
    throw "The Soulforged Greatsaber should throw its own arc, SoulGreatSlash, not the Sabre's."
}

# --- Nothing points at the old shared crescents any more -------------------------------

$leftovers = Get-ChildItem (Join-Path $repoRoot "Content") -Recurse -Filter *.cs |
    Where-Object { (Get-Content -Raw $_.FullName) -match 'Projectiles/Warrior/CrimsonSlash(_Heavy|_Pierce|_Return)?"' }
if ($leftovers) {
    throw "Still referencing the deleted shared crescent textures: $(($leftovers | ForEach-Object { $_.Name }) -join ', ')"
}

Write-Host "Sword slash sprite smoke test passed ($($styles.Count) styles + $($others.Count) arcs, all distinct, hues match $checkedHues weapons)."

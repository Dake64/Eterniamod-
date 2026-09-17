$ErrorActionPreference = "Stop"

# THE LIGHT ON EVERY SPRITE (2026-09-17). Owner: "no podemos hacer algo para mejorar los
# sprites y las animaciones?". Both renderers used to decide a pixel's tone by whether it
# TOUCHED an edge (lit next to the up/left rim, shaded next to the down/right rim, flat mid
# everywhere else), so every interior was one colour and every sprite read as a sticker. Now a
# pixel's tone is where it sits between the lit edge and the dark edge of its form, measured
# along the top-left light's diagonal: highlight, lit, mid, shade, deep -- with warm highlights,
# cool deep shadows, a lighter rim on the lit side and a contact shadow where one part sits
# under another. Thin parts keep the three tones that read at their size. This test pins the
# model in both renderers so a "simplification" cannot quietly flatten 600 sprites again.

$repoRoot = Split-Path -Parent $PSScriptRoot
$kit = Get-Content -Raw (Join-Path $repoRoot "tools\sprite-kit.ps1")
$masks = Get-Content -Raw (Join-Path $repoRoot "tools\vanilla-masks.ps1")
$armor = Get-Content -Raw (Join-Path $repoRoot "tools\gen_armor.ps1")

# --- sprite-kit Finish: the shared renderer (punches, bosses, items, summons, whips, ores, buffs, icon)
$finish = [regex]::Match($kit, 'function Finish\(\$g,\$pal,\$outline,\$noRim=@\(\)\)\{([\s\S]+?)\n\}').Groups[1].Value
if ([string]::IsNullOrEmpty($finish)) { throw "sprite-kit.ps1 must still define Finish(g, pal, outline, noRim)." }
foreach ($pin in @(
    '\$warm = C ''FFF2C8''; \$cool = C ''181028''',
    '''h'' \{ Mix \(C \$entry\.l\) \$warm 0\.30 \}',
    '''d'' \{ Mix \(C \$entry\.s\) \$cool 0\.35 \}',
    'function Reach\(\[int\]\$x,\[int\]\$y,\[int\]\$dx,\[int\]\$dy\)',
    '\$aLit = \(\$up \+ \$lf\) / 2\.0; \$aShd = \(\$dn \+ \$rt\) / 2\.0',
    '\$t = \$aLit / \(\$aLit \+ \$aShd\)',
    'if \(\$dLit -eq 1 -and \$dShd -gt 1\) \{ ''h'' \}',
    'elseif \(\$dShd -eq 1 -and \$dLit -gt 1\) \{ ''d'' \}',
    'elseif \(\$dLit \+ \$dShd -le 4\) \{ ''m'' \}',
    'elseif \(\$t -lt 0\.38\) \{ ''l'' \}',
    'elseif \(\$t -gt 0\.66\) \{ ''s'' \}',
    '\$tone = \$darker\[\$tone\]',
    'Mix \$oc \(C \$entry\.m\) 0\.28')) {
    if ($finish -notmatch $pin) { throw "sprite-kit Finish lost part of the light model: $pin" }
}

# --- vanilla-masks PaintPlate: the armour renderer (28 sets on the player's pose masks)
$plate = [regex]::Match($masks, 'function PaintPlate\(\$g,\$m,\$body,\$lit,\$shade,\$outline,\$deep=\$null,\$spec=\$null\)\{([\s\S]+?)\n\}').Groups[1].Value
if ([string]::IsNullOrEmpty($plate)) { throw "vanilla-masks.ps1 must still define PaintPlate(g, m, body, lit, shade, outline, deep, spec)." }
foreach ($pin in @(
    '\$midLit = \$body \+ ''L''; \$midShade = \$body \+ ''S''',
    'function ReachM\(\$x,\$y,\$dx,\$dy\)',
    'if \(\$up -eq 1 -or \$dn -eq 1 -or \$lf -eq 1 -or \$rt -eq 1\) \{ Put \$g \$x \$y \$outline; continue \}',
    'if \(\$dLit -eq 2\)',
    'elseif \(\$dShd -eq 2\) \{ if \(\$deep\) \{ Put \$g \$x \$y \$deep \} else \{ Put \$g \$x \$y \$shade \} \}',
    'elseif \(\$up \+ \$lf \+ \$dn \+ \$rt -le 12\) \{ Put \$g \$x \$y \$body \}',
    'if \(\$t -lt 0\.4\) \{ Put \$g \$x \$y \$midLit \} elseif \(\$t -gt 0\.62\) \{ Put \$g \$x \$y \$midShade \} else \{ Put \$g \$x \$y \$body \}')) {
    if ($plate -notmatch $pin) { throw "vanilla-masks PaintPlate lost part of the light model: $pin" }
}
# ...and the armour palette carries the mid tones PaintPlate paints with, for both body keys.
if ($armor -notmatch 'ML=\(Toward \$m \$h 0\.45\); MS=\(Toward \$m \$k 0\.5\)' -or $armor -notmatch 'BL=\(Toward \$bb \(Toward \$bb \$white 0\.28\) 0\.5\); BS=\(Toward \$bb \(Scale \$bb 0\.68\) 0\.5\)') {
    throw "gen_armor's BuildPalette must define ML/MS and BL/BS (the mid-lit and mid-dark of the M and B bodies) for PaintPlate."
}

# --- The punch flies knuckles first, with a thrust and afterimages (the Gancho's language)
$punch = Get-Content -Raw (Join-Path $repoRoot "Content\Projectiles\FighterPunchProjectile.cs")
if ($punch -notmatch 'ProjectileID\.Sets\.TrailCacheLength\[Projectile\.type\] = 5;' -or $punch -notmatch 'ProjectileID\.Sets\.TrailingMode\[Projectile\.type\] = 2;') { throw "The punch keeps a trail cache for its afterimages." }
if ($punch -notmatch 'Projectile\.rotation = Projectile\.velocity\.ToRotation\(\) \+ MathHelper\.PiOver2;' -or $punch -match 'Projectile\.rotation \+= 0\.4f;') { throw "The punch flies knuckles first along its velocity; it no longer spins." }
if ($punch -notmatch 'float thrust = 1f \+ 0\.25f \* MathHelper\.Clamp\(1f - age / 6f, 0f, 1f\);' -or $punch -notmatch 'Projectile\.scale \* thrust,') { throw "The punch thrusts: a quarter bigger as it leaves the hand, settling over six ticks." }
if ($punch -notmatch 'for \(int i = Projectile\.oldPos\.Length - 1; i > 0; i--\)[\s\S]{0,700}color \* \(0\.3f \* fade\),') { throw "The punch draws fading afterimages from oldPos before itself." }

Write-Host "Sprite light source smoke test passed."

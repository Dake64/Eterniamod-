$ErrorActionPreference = "Stop"

# The shield line (pre-hardmode + hardmode). Every shield shares the base mechanic
# (channel a Defensive Aura via DefensiveAuraProjectile, ShieldDamage-class damage -- neutral to every Soul, and the aura's bonuses are a stat on the weapon -- no swing, ANY
# class can use it) -- since 2026-09-18 through ONE base class, ShieldWeapon -- and differs
# in its aura identity, its damage, and its SIGNATURE: a named mechanic of its own, printed on
# the tooltip, reached through the IShieldWeapon hooks (the fists got thirteen signatures on
# 2026-09-16; the shields were thirteen vanilla debuffs). Aura damage rises tier to tier. Some
# shields are drop/chest rewards (obtention 2nd pass) instead of craftable.
#
# In tier order. Signature = the name on the tooltip; Hook = the source that makes it real;
# DropOnly = obtained by drop/chest instead of a recipe.

$repoRoot = Split-Path -Parent $PSScriptRoot
$g = Join-Path $repoRoot "Content\Items\Weapons\Guardian"

$preHardmode = @(
    @{ Name = "WoodenShield";  Cap = 20; Signature = "SPLINTERS"; Hook = 'ProjectileID\.WoodenArrowFriendly';                          DropOnly = $false }, # start
    @{ Name = "IronShield";    Cap = 26; Signature = "TEMPER";    Hook = 'shield\.Temper = System\.Math\.Min\(ShieldPlayer\.TemperMax'; DropOnly = $false }, # ore
    @{ Name = "CorruptShield"; Cap = 32; Signature = "ROT";       Hook = 'GetGlobalNPC<ShieldMarksNPC>\(\)\.AddRot\(\)';               DropOnly = $true  }, # evil boss
    @{ Name = "GlacialShield"; Cap = 36; Signature = "FROST";     Hook = 'marks\.Chill < ShieldMarksNPC\.ChillToFreeze';               DropOnly = $false }, # ice
    @{ Name = "EmberShield";   Cap = 42; Signature = "ERUPTION";  Hook = 'ProjectileID\.BallofFire';                                   DropOnly = $false }, # Underworld
    @{ Name = "HolyShield";    Cap = 50; Signature = "SANCTUARY"; Hook = 'ally\.AddBuff\(BuffID\.Ironskin';                            DropOnly = $false }  # final pre-WoF
)

$hardmode = @(
    @{ Name = "MythrilBulwark";    Cap = 66;  Signature = "RESONANCE";  Hook = 'Resonance \* ResonancePerStack';                         DropOnly = $false }, # HM ore
    @{ Name = "HallowedBulwark";   Cap = 82;  Signature = "RADIANCE";   Hook = 'ProjectileID\.HallowStar';                                DropOnly = $false }, # biome
    @{ Name = "NightfallBarrier";  Cap = 96;  Signature = "ECLIPSE";    Hook = 'Main\.dayTime \? 1f : NightRadiusMult';                  DropOnly = $false }, # event
    @{ Name = "PlaguebringerWall"; Cap = 114; Signature = "PLAGUE";     Hook = 'GetGlobalNPC<ShieldMarksNPC>\(\)\.AddPlague\(\)';        DropOnly = $false }, # boss
    @{ Name = "LuminiteBarrier";   Cap = 140; Signature = "LUNAR TIDE"; Hook = 'AuraRadiusMult\(Player owner\) => Tide\(\)';             DropOnly = $false }, # Luminite
    @{ Name = "EternalAegis";      Cap = 170; Signature = "AEGIS";      Hook = 'guardian\.AccReturnMultBonus \+= ReturnMultBonus';      DropOnly = $false }  # capstone
)

# --- The base every shield shares -------------------------------------------------------------
$base = Get-Content -Raw (Join-Path $g "ShieldWeapon.cs")
if ($base -notmatch "abstract class ShieldWeapon\s*:\s*ModItem,\s*IShieldWeapon") { throw "ShieldWeapon is the one base of the shield line (ModItem, IShieldWeapon)." }
foreach ($pin in @('Item\.DamageType = ModContent\.GetInstance<ShieldDamage>\(\);', 'Item\.channel = true;', 'Item\.noMelee = true;', 'DefensiveAuraProjectile', 'ownedProjectileCounts\[type\]\s*==\s*0', 'public abstract string SignatureName', 'public abstract string SignatureText', '"EterniaShieldSignature", \$"SIGNATURE - \{SignatureName\}: \{SignatureText\}"')) {
    if ($base -notmatch $pin) { throw "ShieldWeapon lost part of the shared mechanic: $pin" }
}
if ($base -match "Item\.damage\s*=") { throw "ShieldWeapon must not set Item.damage: each shield writes its own, in plain sight." }
$iface = Get-Content -Raw (Join-Path $repoRoot "Content\Items\IShieldWeapon.cs")
foreach ($hook in @('float AuraRadiusMult\(Player owner\) => 1f;', 'float PulseDamageMult\(Player owner\) => 1f;', 'void OnAuraPulseResolved\(Player owner, int landed\) \{ \}')) {
    if ($iface -notmatch $hook) { throw "IShieldWeapon lost a signature hook: $hook" }
}
$aura = Get-Content -Raw (Join-Path $repoRoot "Content\Projectiles\Guardian\DefensiveAuraProjectile.cs")
if ($aura -notmatch 'shield\.AuraRadiusMult\(owner\)' -or $aura -notmatch 'shield\.PulseDamageMult\(owner\)' -or $aura -notmatch 'shield\.OnAuraPulseResolved\(owner, landed\);') { throw "The aura must apply the shield's radius and damage hooks and report every pulse's count." }
if ($aura -notmatch 'if \(landed > 0\)\s*\{\s*owner\.GetModPlayer<ShieldPlayer>\(\)\.PulsesLanded\+\+;\s*\}\s*[\s\S]{0,300}shield\.OnAuraPulseResolved') { throw "A pulse that lands is counted (ShieldPlayer.PulsesLanded) BEFORE the signatures hear it, so 'every third pulse' counts this one." }
$shieldPlayer = Get-Content -Raw (Join-Path $repoRoot "Content\Players\ShieldPlayer.cs")
if ($shieldPlayer -notmatch 'PulsesLanded = 0;\s*Temper = 0;\s*Resonance = 0;' -or $shieldPlayer -notmatch 'Player\.statDefense \+= Temper;') { throw "ShieldPlayer clears the signatures' state when the shield comes down and applies Temper as defense." }
$marks = Get-Content -Raw (Join-Path $repoRoot "Content\NPCs\ShieldMarksNPC.cs")
if ($marks -notmatch 'modifiers\.ArmorPenetration \+= Rot \* RotPerStack;' -or $marks -notmatch 'modifiers\.FinalDamage \*= 1f \+ Plague \* PlaguePerStack;' -or $marks -notmatch 'ChillToFreeze = 3;') { throw "ShieldMarksNPC carries Rot (armour penetration for every hit), Plague (more damage from anyone) and Chill (three to freeze)." }

function Test-ShieldLine($line) {
    $previousDamage = 0

    foreach ($entry in $line) {
        $path = Join-Path $g "$($entry.Name).cs"

        if (!(Test-Path $path)) {
            throw "Missing shield '$($entry.Name)'."
        }

        $file = Get-Content -Raw $path

        # --- Shared base mechanic, through the base class ----------------------
        if ($file -notmatch "class $($entry.Name)\s*:\s*ShieldWeapon") {
            throw "$($entry.Name) should be a shield (: ShieldWeapon)."
        }
        if ($file -match "Item\.channel\s*=" -or $file -match "override bool Shoot\(") {
            throw "$($entry.Name) must not repeat the shared mechanic (ShieldWeapon has it)."
        }

        # Any class can use it -> NOT subclass-locked.
        if ($file -match "SubclassLockHelper" -or $file -match "SubclassLockedItem") {
            throw "$($entry.Name) must NOT be subclass-locked (any class can use shields)."
        }

        # Craftable, UNLESS it is a drop/chest reward (obtention 2nd pass).
        if ($entry.DropOnly) {
            if ($file -match "CreateRecipe\(\)") {
                throw "$($entry.Name) is a drop/chest reward and must NOT be craftable."
            }
        }
        elseif ($file -notmatch "CreateRecipe\(\)") {
            throw "$($entry.Name) should be craftable."
        }

        # --- The signature: named on the tooltip, real in the source ---------------
        if ($file -notmatch ('SignatureName => "' + [regex]::Escape($entry.Signature) + '";')) {
            throw "$($entry.Name) should carry the signature '$($entry.Signature)'."
        }
        if ($file -notmatch $entry.Hook) {
            throw "$($entry.Name)'s signature '$($entry.Signature)' lost its hook: $($entry.Hook)"
        }

        # --- Its own silhouette, from the generator ----------------------------
        if (-not (Test-Path (Join-Path $g "$($entry.Name).png"))) {
            throw "$($entry.Name) has no icon; run tools\gen_items.ps1."
        }

        # --- Aura damage progression ------------------------------------------
        $damage = [int][regex]::Match($file, "Item\.damage\s*=\s*(\d+);").Groups[1].Value
        if ($damage -le $previousDamage) {
            throw "$($entry.Name) aura does $damage, not more than the previous tier ($previousDamage)."
        }
        if ($damage -gt $entry.Cap) {
            throw "$($entry.Name) aura does $damage, above its tier cap ($($entry.Cap))."
        }
        $previousDamage = $damage
    }

    return $previousDamage
}

$topPre = Test-ShieldLine $preHardmode
$topHard = Test-ShieldLine $hardmode

# The promotion reward has its signature too (Discipline: Guard builds faster).
$training = Get-Content -Raw (Join-Path $g "TrainingShield.cs")
if ($training -notmatch 'SignatureName => "DISCIPLINE";' -or $training -notmatch 'AccGuardGainMult \*= 1\.25f;') { throw "The Training Shield's signature is DISCIPLINE: Guard builds 25% faster while it is held." }

# Thirteen shields, thirteen silhouettes: the generator names every one.
$gen = Get-Content -Raw (Join-Path $repoRoot "tools\gen_items.ps1")
foreach ($shape in @("'Wooden'", "'Training'", "'Iron'", "'Glacial'", "'Corrupt'", "'Ember'", "'Holy'", "'Mythril'", "'Hallowed'", "'Nightfall'", "'Plague'", "'Luminite'", "'Eternal'")) {
    if ($gen -notmatch ("function Shp-Shield[\s\S]*?" + [regex]::Escape($shape) + "\s+\{")) { throw "tools\gen_items.ps1's Shp-Shield must draw its own silhouette for $shape." }
}

# Hardmode shields must out-scale the whole pre-hardmode line.
$firstHard = [int][regex]::Match(
    (Get-Content -Raw (Join-Path $g "$($hardmode[0].Name).cs")),
    "Item\.damage\s*=\s*(\d+);").Groups[1].Value
if ($firstHard -le $topPre) {
    throw "The first Hardmode shield should out-damage the last pre-hardmode shield ($topPre)."
}

Write-Host "Shield arsenal source smoke test passed."

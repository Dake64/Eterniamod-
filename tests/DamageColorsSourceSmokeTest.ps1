$ErrorActionPreference = "Stop"

# DAMAGE COLOURS (2026-09-24). Owner: "mejor creamos un colored damage types nosotros para el mod
# sin tener dependencia". Eternia paints a hit's number and a weapon's damage line in the colour of
# the Soul its class belongs to, by itself. What has to stay true:
#   - no dependency: build.txt names no Colored Damage Types; the code only asks if it is loaded,
#     and steps aside when it is (the player chose that mod's colours);
#   - the four Soul classes each have a hit and a deeper crit colour in their Soul's family
#     (Warrior red-orange, Ranger green, Mage blue, Summoner purple), the shields one gold;
#   - whips are summons (their own class is checked before "counts as melee");
#   - only a strike's own number is painted: never a damage-over-time tick, and the class of a
#     strike is forgotten when the strike ends, even if it throws;
#   - nothing is hooked on a dedicated server;
#   - the tooltip touches vanilla's Damage line and nothing else.

$repoRoot = Split-Path -Parent $PSScriptRoot
$colors = Get-Content -Raw (Join-Path $repoRoot "Content\DamageClasses\DamageColors.cs")
$system = Get-Content -Raw (Join-Path $repoRoot "Content\Systems\DamageColorSystem.cs")
$tooltip = Get-Content -Raw (Join-Path $repoRoot "Content\Globals\DamageColorGlobalItem.cs")
$build = Get-Content -Raw (Join-Path $repoRoot "build.txt")

# --- No dependency ----------------------------------------------------------------------------------
if ($build -match 'ColoredDamageTypes') { throw "build.txt must not reference ColoredDamageTypes: the colours are Eternia's own." }
if ($colors -notmatch 'public const string ColoredDamageTypesMod = "ColoredDamageTypes";' -or $colors -notmatch 'Active = !ModLoader\.HasMod\(ColoredDamageTypesMod\)') {
    throw "DamageColors steps aside when Colored Damage Types is loaded (ModLoader.HasMod), and only asks."
}

# --- The palette: each Soul's family, a deeper crit -----------------------------------------------
function Get-Rgb([string] $name) {
    $m = [regex]::Match($colors, "public static readonly Color $name = new Color\((\d+), (\d+), (\d+)\);")
    if (-not $m.Success) { throw "DamageColors needs $name (a new Color(r, g, b))." }
    return @([int]$m.Groups[1].Value, [int]$m.Groups[2].Value, [int]$m.Groups[3].Value)
}
$families = @(
    @{ Name = 'Melee';  Test = { param($c) $c[0] -gt $c[1] -and $c[0] -gt $c[2] }; Family = 'red-orange (red strongest)' },
    @{ Name = 'Ranged'; Test = { param($c) $c[1] -gt $c[0] -and $c[1] -gt $c[2] }; Family = 'green (green strongest)' },
    @{ Name = 'Magic';  Test = { param($c) $c[2] -gt $c[0] -and $c[2] -gt $c[1] }; Family = 'blue (blue strongest)' },
    @{ Name = 'Summon'; Test = { param($c) $c[2] -gt $c[1] -and $c[0] -gt $c[1] }; Family = 'purple (blue and red over green)' }
)
foreach ($f in $families) {
    $hit = Get-Rgb "$($f.Name)Hit"
    $crit = Get-Rgb "$($f.Name)Crit"
    foreach ($c in @($hit, $crit)) {
        if (-not (& $f.Test $c)) { throw "$($f.Name)'s colours belong to its Soul's family: $($f.Family); got ($($c -join ', '))." }
    }
    if (($hit -join ',') -eq ($crit -join ',')) { throw "$($f.Name)'s crit must differ from its hit." }
    if (($crit | Measure-Object -Sum).Sum -ge ($hit | Measure-Object -Sum).Sum) { throw "$($f.Name)'s crit is the DEEPER shade (like vanilla's DamagedHostileCrit)." }
}
$shield = Get-Rgb 'ShieldHit'
if (-not ($shield[0] -gt $shield[2] -and $shield[1] -gt $shield[2])) { throw "The shields' colour is the Guardian's gold." }

# --- The mapping ----------------------------------------------------------------------------------------
if ($colors -notmatch 'type is ShieldDamage') { throw "ShieldDamage has its own colour." }
$whips = $colors.IndexOf('type == DamageClass.SummonMeleeSpeed')
$meleeCounts = $colors.IndexOf('type.CountsAsClass(DamageClass.Melee)')
if ($whips -lt 0 -or $meleeCounts -lt 0 -or $whips -gt $meleeCounts) { throw "Whips (SummonMeleeSpeed) are summons: their own class is checked before 'counts as melee'." }

# --- The number: a strike's own, never a tick ---------------------------------------------------------
if ($system -notmatch 'if \(Main\.dedServ \|\| !DamageColors\.Active\)') { throw "Nothing is hooked on a dedicated server or while Colored Damage Types is loaded." }
if ($system -notmatch 'On_NPC\.StrikeNPC_HitInfo_bool_bool \+= RememberClass' -or $system -notmatch 'On_CombatText\.NewText_Rectangle_Color_int_bool_bool \+= PaintNumber') { throw "The strike and the number are both hooked." }
if ($system -notmatch 'striking = hit\.DamageType;' -or $system -notmatch 'finally \{ striking = outer; \}') { throw "The strike's class is remembered for the strike only, and forgotten even if it throws." }
if ($system -notmatch 'striking != null && !dot && DamageColors\.TryGet') { throw "A damage-over-time tick (dot) keeps vanilla's colour." }
if ($system -notmatch 'color == CombatText\.DamagedHostile\)' -or $system -notmatch 'color == CombatText\.DamagedHostileCrit\)') { throw "Only the strike's own number (DamagedHostile / DamagedHostileCrit) is repainted." }

# --- The tooltip -------------------------------------------------------------------------------------------
if ($tooltip -notmatch 't\.Mod == "Terraria" && t\.Name == "Damage"') { throw "The tooltip colours vanilla's Damage line." }
if ($tooltip -notmatch '!DamageColors\.Active') { throw "The tooltip steps aside for Colored Damage Types too." }

Write-Host "Damage colours source smoke test passed."

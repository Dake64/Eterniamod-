$ErrorActionPreference = "Stop"

# EACH SUBCLASS ITS OWN GAUGE AND ITS OWN OPENING (D-086, 2026-12-26). The owner: "mejorar visualmente las
# habilidades de las subclases asi como su barra de cargar que tienen algunas, me gustaria que fueran unicas pero
# que se vean bien". Eleven gauges are drawn sheets (tools\gen_gauges.js, Content/UI/GaugeArt.cs); every subclass's
# Class Skill opens with a picture of its own behind the player (Content/Projectiles/SkillRite.cs). What stays true:
#   - the sizes GaugeArt.cs cuts the sheets by ARE those of the pictures, at 2x2, with their cells whole;
#   - no two subclasses share a sheet, and none goes back to the flat bar;
#   - an opening harms nothing, is made by the owner's client alone, and each skill performs its own.

Add-Type -AssemblyName System.Drawing
$repoRoot = Split-Path -Parent $PSScriptRoot
function Read-Code([string]$path) { Get-Content (Join-Path $repoRoot $path) -Raw }

# --- the sheets ---------------------------------------------------------------------------------------------------
$rows = @{ HawkEye = 3; Cylinder = 8; Cell = 1; Crown = 1; Paw = 2; Gear = 3; Fist = 1; Element = 4; Shield = 1; Drop = 1; Flask = 1 }
$art = Read-Code "Content/UI/GaugeArt.cs"
$sheets = [regex]::Matches($art, 'GaugeArt (\w+) = new GaugeArt\("(\w+)", (\d+), (\d+), (\d+)\);')
if ($sheets.Count -ne $rows.Count) { throw "GaugeArt.cs should name $($rows.Count) sheets, not $($sheets.Count)." }

foreach ($m in $sheets) {
    $name = $m.Groups[2].Value; $wide = [int]$m.Groups[3].Value * 2; $tall = [int]$m.Groups[4].Value * 2; $halo = [int]$m.Groups[5].Value
    if ($m.Groups[1].Value -ne $name) { throw "GaugeArt.$($m.Groups[1].Value) should read its own sheet, not $name." }
    $file = Join-Path $repoRoot "Content/UI/Gauges/$name.png"
    if (-not (Test-Path $file)) { throw "Missing $file (node tools/gen_gauges.js)." }
    $image = [System.Drawing.Image]::FromFile($file)
    try {
        if ($image.Width % $wide -ne 0 -or $image.Height -ne $tall * $rows[$name]) { throw "$name.png is $($image.Width)x$($image.Height): it does not hold whole cells of ${wide}x$tall in $($rows[$name]) row(s). Change GaugeArt.cs and tools/gen_gauges.js together." }
        if ($halo -ge $image.Width / $wide) { throw "$name.png has no column ${halo}: its halo." }
    } finally { $image.Dispose() }
}

# --- one a subclass -----------------------------------------------------------------------------------------------
$uses = [ordered]@{ ArcherFocusUI = "HawkEye"; GunslingerUI = "Cylinder"; EnergyHeatUI = "Cell"; AdvancedSummonerUI = "Crown"; BeastTamerUI = "Paw"; TechSummonerUI = "Gear"; FighterComboUI = "Fist"; ElementalAttunementUI = "Element"; GuardianBastionUI = "Shield"; InfinityOverflowUI = "Drop"; CursedCorruptionUI = "Flask" }
foreach ($ui in $uses.Keys) {
    $src = Read-Code "Content/UI/$ui.cs"
    $found = @([regex]::Matches($src, 'GaugeArt\.([A-Z]\w+)') | ForEach-Object { $_.Groups[1].Value } | Where-Object { $_ -ne "Pixel" } | Sort-Object -Unique)
    if ($found.Count -ne 1 -or $found[0] -ne $uses[$ui]) { throw "$ui should draw its own gauge, $($uses[$ui]), and no other's (it draws: $($found -join ', '))." }
    if ($src -match 'DrawFloatingResourceBar|DrawProgressBar') { throw "$ui went back to the flat bar every subclass had." }
}

# --- the openings -------------------------------------------------------------------------------------------------
$rite = Read-Code "Content/Projectiles/SkillRite.cs"
if ($rite -notmatch 'public override bool\? CanDamage\(\) => false;' -or $rite -notmatch 'Projectile\.friendly = false;' -or $rite -notmatch 'Projectile\.hostile = false;') { throw "An opening is a picture: it must never hurt anyone." }
if ($rite -notmatch 'if \(player\.whoAmI != Main\.myPlayer\)\s*\{\s*return;') { throw "Only the owner's client makes the opening; the game shows it to the others (D-038)." }

$kinds = @([regex]::Matches((Read-Code "Content/Projectiles/RiteKind.cs"), '(?m)^\s+([A-Z]\w+),\s+//') | ForEach-Object { $_.Groups[1].Value })
$skills = [ordered]@{ HawkEye = "Archer"; DeadEye = "Gunslinger"; Discharge = "EnergyShooter"; Ascension = "AdvancedSummoner"; PrimalForm = "BeastTamer"; Assemble = "TechSummoner"; Execution = "SwordsmanSkill"; Gate = "FighterSkill"; Bastion = "GuardianSkill"; Overload = "InfinityMage"; Burst = "CursedMage"; Infusion = "Elementalist" }
if (($kinds | Sort-Object) -join "," -ne (($skills.Keys | Sort-Object) -join ",")) { throw "RiteKind.cs and this test should name the same openings: $($kinds -join ', ')." }

$painter = Read-Code "Content/Projectiles/RiteArt.cs"
foreach ($kind in $skills.Keys) {
    if ((Read-Code "Content/Players/$($skills[$kind])Player.cs") -notmatch "SkillRite\.Perform\(\s*Player,\s*RiteKind\.$kind\b") { throw "$($skills[$kind])Player should open its skill with RiteKind.$kind." }
    if ($painter -notmatch "case RiteKind\.${kind}:") { throw "RiteArt.cs does not draw $kind." }
}

# The command of the Advanced Summoner was drawn twice: its own gauge and the shared bar over it.
if ((Read-Code "Content/UI/SubclassResourceUI.cs") -match 'AdvancedSummonerPlayer') { throw "The Advanced Summoner has a gauge of its own: the shared bar must not draw a second one on top." }

Write-Host "Subclass gauge source smoke test passed ($($sheets.Count) sheets, $($skills.Count) openings)."

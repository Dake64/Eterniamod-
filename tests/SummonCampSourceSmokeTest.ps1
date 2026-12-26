$ErrorActionPreference = "Stop"

# ROOM ROUND YOU (2026-12-26). The owner, with three lancers on top of the character: "me gustaria que las
# invocaciones no se pongan tan cerca del personaje, se ve feo asi". Every summon with no foe waits in one camp
# (SummonCampPlayer): on your flanks, Clear pixels away, each with as much room as its drawing. What has to stay true:
#   - legion, fleet, phalanx and tamed creatures all ask the camp; none goes back to a ring of its own;
#   - the room each asks for IS the size of its drawing (one of the four frames of its sheet), or they pile up again;
#   - the camp keeps clear of a body with a weapon in hand, is never in the floor, and does not follow a glance back.
# Where they really stand is measured in the engine: tools\engine-bench.ps1 "PhantomReliquary|Advanced Summoner|12|800|rest".

$repoRoot = Split-Path -Parent $PSScriptRoot
$summons = Join-Path $repoRoot "Content/Projectiles/Summoner"
$camp = Get-Content (Join-Path $repoRoot "Content/Players/SummonCampPlayer.cs") -Raw
function Read-Summon([string]$name) { Get-Content (Join-Path $summons "$name.cs") -Raw }

if ($camp -notmatch 'public const float Clear = (\d+)f;' -or [int]$Matches[1] -lt 48) { throw "Your summons should leave at least 48 pixels between your middle and the first of them." }
if ($camp -notmatch 'Ground\(at, body\.X / 4f, Player\.Bottom\.Y\) - row - over - body\.Y / 2f') { throw "A place in the camp is over the ground: no summon waits inside the floor." }
if ($camp -notmatch 'else if \(\+\+turned >= Glance\)') { throw "The camp's Facing should wait a moment: a glance back must not drag the phalanx or the pack across you." }

if ((Read-Summon "LegionMinion") -notmatch 'GetModPlayer<SummonCampPlayer>\(\)\.Place\(Bulk, Floats\)') { throw "The legion should wait in the camp." }
if ((Read-Summon "DroneMinion") -notmatch 'GetModPlayer<SummonCampPlayer>\(\)\.Place\(Bulk, 26f\)') { throw "The drones should wait in the camp." }
if ((Read-Summon "SpiritSoldierMinion") -notmatch 'SummonCampPlayer\.Clear \+ Bulk\.X / 2f \+ 5f \+ \(Ranks - 1\) / Files \* RankGap') { throw "The phalanx should leave you the camp's air behind its LAST row." }
if (([regex]::Matches((Read-Summon "TamedCreatureMinion"), 'GetModPlayer<SummonCampPlayer>\(\)\.Follow\(Projectile\.width\)')).Count -ne 2) { throw "The tamed creatures, on foot and in the air, should follow in the camp's file." }

$checked = 0
foreach ($file in Get-ChildItem $summons -Filter *.cs) {
    $src = Get-Content $file.FullName -Raw
    if ($src -notmatch 'class (\w+) : (?:LegionMinion|DroneMinion)\b') { continue }
    $name = $Matches[1]
    if ($src -notmatch 'protected override Vector2 Bulk => new Vector2\((\d+)f, (\d+)f\);') { throw "$name should say how much room it takes (Bulk)." }
    $wide = [int]$Matches[1]; $high = [int]$Matches[2]
    $png = [IO.File]::ReadAllBytes((Join-Path $summons "$name.png"))
    $w = $png[18] * 256 + $png[19]; $h = ($png[22] * 256 + $png[23]) / 4
    if ($wide -ne $w -or $high -ne $h) { throw "$name is drawn ${w}x${h} and asks for ${wide}x${high}: the camp would pile it on its neighbour." }
    $checked++
}
if ($checked -lt 14) { throw "Only $checked summons were read: seven of the legion and seven drones were expected." }

Write-Host "Summon camp source smoke test passed ($checked summons)."

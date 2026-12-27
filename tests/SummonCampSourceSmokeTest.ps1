$ErrorActionPreference = "Stop"

# THEY FOLLOW YOU (2026-12-26). The owner, with three lancers on top of the character: "me gustaria que las invocaciones
# no se pongan tan cerca del personaje, se ve feo asi"; and once they stood in their places on both flanks: "haz que te
# sigan, no que se queden a tu lado". Every summon with no foe goes after you in one file (SummonCampPlayer, D-091), on a
# leash: Clear pixels from you at least, and you get Slack farther before it starts. What has to stay true:
#   - legion, fleet, phalanx and tamed creatures all ask the same file; none goes back to a place of its own;
#   - the room each asks for IS the size of its drawing (one of the four frames of its sheet), or they pile up again;
#   - the file keeps clear of a body with a weapon in hand, is never in the floor, and turns only when you walk the other
#     way, not when you look back;
#   - inside its leash a summon stays where it is: that is what makes it follow and not stand nailed to you.
# THEY LIVE (D-092, 2026-12-27). Of that army standing still: "no me gusta que se queden asi de estaticas [...] me gustaria
# que se movieran dentro de un rango y que se sintieran que tuvieran vida como las de terraria vanilla". So while you stay
# somewhere each goes about on its own (Roam), and what has to stay true is:
#   - every kind of summon has a way of its own (Habit), all of them different; only the Omega wedge flies its own round;
#   - it is only for when there is no foe, and nobody goes where your body is or out of your sight;
#   - it is the same on every screen (a roll from the summon's identity, never a random number) and sends nothing.
# ON FOOT (D-098, 2026-12-27). Of ten riders in three rows over each other: "me gustaria que esos se movieran en el piso, no
# uno encima de otro, se ve raro". What has legs goes on them, following you and while you stay:
#   - the legion's on foot (OnFoot in their habit) ask for a place on the ground and march to it; they never Glide there;
#   - their file has one row, closed up as they are more, and its order is the one they are in, so none runs through another;
#   - the ground is the floor under the way you went, slopes and half blocks too, and the air only if you fly far over it.
# Where they really go is measured in the engine: tools\engine-bench.ps1 "PhantomReliquary|Advanced Summoner|12|1000|walk"
# and "...|12|1300|idle", which is also how vanilla's were measured.

$repoRoot = Split-Path -Parent $PSScriptRoot
$summons = Join-Path $repoRoot "Content/Projectiles/Summoner"
$camp = Get-Content (Join-Path $repoRoot "Content/Players/SummonCampPlayer.cs") -Raw
function Read-Summon([string]$name) { Get-Content (Join-Path $summons "$name.cs") -Raw }

if ($camp -notmatch 'public const float Clear = (\d+)f;' -or [int]$Matches[1] -lt 48) { throw "Your summons should leave at least 48 pixels between your middle and the first of them." }
if ($camp -notmatch 'public const float Slack = (\d+)f;' -or [int]$Matches[1] -lt 48) { throw "You should get some way ahead before your summons come after you." }
if ($camp -notmatch 'Ground\(x, body\.X / 4f, feet\) - seat\.Up - over - body\.Y / 2f') { throw "A place in the file is over the ground: no summon waits inside the floor." }
if ($camp -match 'Player\.direction') { throw "They follow the way you WALK: a glance back must not drag them across you." }
if ($camp -notmatch 'if \(\+\+turning < TurnTicks\)') { throw "A step back should not turn the whole file." }
if ($camp -notmatch 'edge = Math\.Min\(edge, far\);') { throw "Inside its leash a summon stays where it is." }

if ((Read-Summon "LegionMinion") -notmatch 'camp\.Place\(Projectile, Bulk, Floats, walks: Habit\.OnFoot\)') { throw "The legion should follow in the file." }
if ((Read-Summon "LegionMinion") -notmatch '(?s)if \(Habit\.OnFoot\)\s*\{\s*camp\.March\(Projectile, Bulk, place\.X, pace\);\s*\}\s*else\s*\{\s*Glide\(place, pace\);') { throw "What has legs should march on the ground, and only the others glide." }
foreach ($rider in "PhantomLancer", "SpiritSoldier", "FusionGolem", "ArcaneConstruct") { if ((Read-Summon "$($rider)Minion") -notmatch 'SummonHabit Manner = new\(\) \{ OnFoot = true,') { throw "$rider goes on foot." } }
if ($camp -notmatch 'at \+= \(seat\.Body\.X \+ Gap\) \* closed;' -or $camp -notmatch 'closed = Math\.Min\(1f, WalkersFile / ') { throw "Those on foot should make one file, closed up as they are more, never rows over each other." }
if ($camp -notmatch 'if \(turned \|\| fresh \|\| stayed && !Camped\)\s*\{\s*InStep\(\);') { throw "The file on foot should be in the order they are in when it forms." }
if ($camp -notmatch 'Stand\(who, body, Highest\(at, body\.X, went, Deep\) \?\? Highest\(at, body\.X, Player\.Bottom\.Y, Deep\) \?\? Player\.Bottom\.Y\);' -or $camp -notmatch 'tile\.IsHalfBlock' -or $camp -notmatch 'SlopeType\.SlopeDownLeft') { throw "Those on foot should have the floor of the way you went under them, slopes too." }
if ((Read-Summon "DroneMinion") -notmatch 'GetModPlayer<SummonCampPlayer>\(\)\.Place\(Projectile, Bulk, 26f\)') { throw "The drones should follow in the file." }
if ((Read-Summon "SpiritSoldierMinion") -notmatch '(?s)protected override void Rest\(Player player\)\s*\{.*?base\.Rest\(player\);.*?legion\.PhalanxAt = Projectile\.Center;') { throw "With no foe the soldiers march in the file like the others; the wall of shields forms from where the first of them is." }
if (([regex]::Matches((Read-Summon "TamedCreatureMinion"), 'camp\.Place\(Projectile, Projectile\.Size, ')).Count -ne 2) { throw "The tamed creatures, on foot and in the air, should follow in the same file." }

foreach ($kind in "LegionMinion", "DroneMinion") {
    if ((Read-Summon $kind) -notmatch 'camp\.Roam\(Projectile, Bulk, Habit, out SummonErrand errand\)') { throw "$($kind): while you stay somewhere, it goes about on its own." }
    if ((Read-Summon $kind) -notmatch 'protected abstract SummonHabit Habit') { throw "$($kind): every kind should have to say how it spends its time." }
}
if (([regex]::Matches((Read-Summon "TamedCreatureMinion"), 'camp\.Roam\(Projectile, Projectile\.Size, ')).Count -ne 2) { throw "The tamed creatures, on foot and in the air, should go about on their own while you stay." }
if ((Read-Summon "TamedCreatureMinion") -notmatch 'roams = target == null && ') { throw "A beast with prey does not stroll." }
if ($camp -notmatch 'Collision\.CanHitLine\(Player\.Center') { throw "Nobody should stroll out of your sight, behind a wall." }
if ($camp -match 'Main\.rand') { throw "Where a summon strolls to should be the same on every screen: no random numbers." }

$manners = @{}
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
    if ($src -match 'SummonHabit Manner = new\(\) (\{[^}]+\});') {
        if ($manners.ContainsKey($Matches[1])) { throw "$name spends its time exactly like $($manners[$Matches[1]])." }
        $manners[$Matches[1]] = $name
    }
    elseif ($name -ne "OmegaDrone") { throw "$name should have a way of its own to spend its time (Manner)." }
    $checked++
}
if ($checked -lt 14) { throw "Only $checked summons were read: seven of the legion and seven drones were expected." }

Write-Host "Summon camp source smoke test passed ($checked summons)."

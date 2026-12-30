# THE BEASTKEEPER'S LESSONS (D-104, 2026-12-30).
#
# The owner: "me gustaria que tengas q matar a los animales y llevarle al npc cierto material para que te lo desbloquie para tamear".
# What was agreed, and what would break in silence:
#   - every creature has its lesson, and only the Slime is free (a new Summoner must be able to tame something with no house built);
#   - until it is learned NOTHING subdues it: if the summons spared it (D-093) it could not be hunted for what the lesson costs;
#   - whoever had one in the Stable knows its kind: nobody loses what they tamed before;
#   - the eight parts made for this fall only for who still has the lesson to learn, and the SERVER decides that: it must be told.
$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot
function Read-Source([string]$path) { Get-Content -Raw (Join-Path $repoRoot $path) }

$registry = Read-Source "Content\Taming\TameSpeciesRegistry.cs"
$lessons = Read-Source "Content\Taming\BeastLessons.cs"
$rule = Read-Source "Content\Globals\TamingGlobalNPC.cs"
$player = Read-Source "Content\Players\BeastTamingPlayer.cs"
$drop = Read-Source "Content\Taming\LessonDropCondition.cs"
$loot = Read-Source "Content\Globals\BeastLessonGlobalNPC.cs"
$guide = Read-Source "Content\UI\BeastGuideUI.cs"
$mod = Read-Source "ETERNIA.cs"
$texts = Read-Source "en-US.hjson"

# --- The table ---
$ids = @([regex]::Matches($registry, 'Id = "(\w+)", DisplayName') | ForEach-Object { $_.Groups[1].Value })
$free = @()
$own = 0
foreach ($id in $ids) {
    $line = [regex]::Match($lessons, "\[`"$id`"\] = ([^\r\n]*)").Groups[1].Value
    if (-not $line) { throw "$id has no lesson in BeastLessons." }
    if ($line -match "^default") { $free += $id; continue }
    if ($line -notmatch "new BeastLesson\((ItemID\.\w+|ModContent\.ItemType<(\w+)>\(\)), (\d+)(, (\d+))?\)") { throw "${id}: the lesson could not be read: $line" }
    $part = $Matches[2]; $count = [int]$Matches[3]; $made = $Matches[4]
    if ($count -lt 1 -or $count -gt 5) { throw "$id asks for ${count}: there are twenty-three of them, a lesson asks for five at most." }
    if ($made) {
        $own++
        foreach ($file in "Content\Items\Taming\$part.cs", "Content\Items\Taming\$part.png") {
            if (-not (Test-Path (Join-Path $repoRoot $file))) { throw "$file is missing (node tools/gen_beast_parts.js)." }
        }
        if ((Read-Source "Content\Items\Taming\$part.cs") -notmatch "class $part : BeastPart") { throw "$part is a BeastPart." }
        if ($texts -notmatch "(?m)^\t\t\t$part(: \{|\.DisplayName: )") { throw "$part has no name in en-US.hjson." }
    }
}
if (($free -join ",") -ne "Slime") { throw "Only the Slime is free; free now: $($free -join ', ')." }
if ($own -ne 8) { throw "Eight creatures needed a part of their own; the table makes $own." }
if ($ids.Count -gt 62) { throw "What a player knows is kept in 64 bits." }

# --- Until it is learned, nothing subdues it ---
$strike = [regex]::Match($rule, "(?s)private bool StrikeCanSubdue\(.*?\n        \}").Value
if ($strike -notmatch "(?s)Knows\(species\)\)\s*\{\s*return false;\s*\}.*IsSummonHit") { throw "Neither a whip nor a summon subdues, or spares, a creature you have not learned." }
if ((Read-Source "Content\Globals\TameableGlobalNPC.cs") -notmatch "Knows\(species\)") { throw "It does not sparkle 'lash me' to who cannot tame it." }

# --- What a player knows: paid once, kept, and never taken from who already had one ---
$learn = [regex]::Match($player, "(?s)public bool Learn\(.*?\n        \}").Value
if ($learn -notmatch "Player\.whoAmI != Main\.myPlayer \|\| !CanLearn\(species\)" -or $learn -notmatch "item\.stack -= paid" -or $learn -notmatch "lessons \|= ") { throw "A lesson is paid for on the player's own client, once." }
if ($player -notmatch 'tag\["LearnedBeasts"\]' -or $player -notmatch 'GetList<string>\("LearnedBeasts"\)') { throw "What was learned is saved, by name." }
if ($player -notmatch "lessons \|= BeastLessons\.Bit\(creature\.Entry\)") { throw "Whoever has one in the Stable knows its kind (saves from before the lessons)." }

# --- The server knows what each player knows ---
if ($player -notmatch "EterniaMessageType\.BeastLessons" -or $player -notmatch "override void SyncPlayer" -or $player -notmatch "override void SendClientChanges" -or
    $mod -notmatch "(?s)case EterniaMessageType\.BeastLessons:.*?who = whoAmI;.*?ReceiveLessons\(known\);.*?SyncPlayer") { throw "The lessons travel to the server, and the sender is the player." }
if ($drop -notmatch "CanTame\(player, species\)" -or $drop -notmatch "Knows\(species\)" -or $drop -notmatch "playerInteraction") { throw "A part falls for whoever fought it and still has it to learn." }
if ($loot -notmatch "ItemDropRule\.ByCondition\(new LessonDropCondition\(species\)") { throw "The parts fall under that condition only." }

# --- The guide: what it costs, and the button ---
if ($guide -notmatch "(?s)if \(knows\)\s*\{\s*DrawSteps.*?else\s*\{\s*DrawLesson") { throw "The foot of the page is the lesson until it is learned, and then the steps." }
if ($guide -notmatch "taming\.Learn\(species\)") { throw "The lesson is paid for in the guide." }

Write-Host "Beast lesson source smoke test passed."

$ErrorActionPreference = "Stop"

# D-099 (2026-12-27, the owner: "despues de las terraspark las puedas juntar con alas y crear un accesorio
# junto"): the Terraspark Boots and ANY pair of wings in one slot. What has to stay true:
#   - it does what the two do because the game wears them from it (ApplyEquipFunctional), never by a copy of
#     their numbers (D-032: a joined accessory gives what its parts give);
#   - it does not go on beside the boots; beside other wings the game itself refuses it, by its wing slot;
#   - the pair it was made with is kept, saved, sent, and given back when another takes its place;
#   - no recipe of it can be undone in the Shimmer: that would give out a pair of wings that was not yours;
#   - the group takes every pair there is, but never this piece, which has wings as well.
# What it really does, against wearing the two apart, is measured in the engine for all 67 pairs:
#   tools\engine-bench.ps1 "WoodenSword|Warrior|0|0|join"

$repoRoot = Split-Path -Parent $PSScriptRoot
function Read-File($path) { $p = Join-Path $repoRoot $path; if (-not (Test-Path $p)) { throw "Missing expected file: $path" }; return Get-Content -Raw -Encoding UTF8 $p }

$dir = 'Content\Items\Accessories\Wings\WingedTerrasparkBoots'
$boots = Read-File "$dir.cs"
Read-File "$dir.png" | Out-Null

if ($boots -notmatch '(?s)override void UpdateAccessory\(.*?\{\s*player\.ApplyEquipFunctional\(Boots, hideVisual\);\s*player\.ApplyEquipFunctional\(Wings, hideVisual\);') { throw "The game itself should wear the boots and the wings, the wings last: they are the ones it flies with." }
if ($boots -match 'accRunSpeed|rocketBoots|lavaMax|waterWalk|wingTimeMax|moveSpeed') { throw "The joined piece should not copy the numbers of its parts." }
if ($boots -notmatch 'ContentSamples\.ItemsByType\[ItemID\.TerrasparkBoots\]') { throw "Its boots are the game's own Terraspark Boots." }
if ($boots -notmatch 'equippedItem\.type != ItemID\.TerrasparkBoots && incomingItem\.type != ItemID\.TerrasparkBoots') { throw "It should not be worn beside the Terraspark Boots (D-032)." }
if ($boots -notmatch '(?s)void Carry\(Item wings\)\s*\{.*?Item\.wingSlot = Wings\.wingSlot;') { throw "Its wing slot is its pair's: it is how the game draws it, and refuses a second pair." }
foreach ($part in 'tag\["wings"\] = ItemIO\.Save\(carried\)', 'LoadData\(TagCompound tag\) => Carry\(', 'NetSend\(BinaryWriter writer\) => ItemIO\.Send\(carried', 'NetReceive\(BinaryReader reader\) => Carry\(', 'Item\.NetStateChanged\(\);', '\[CloneByReference\]') {
    if ($boots -notmatch $part) { throw "The pair it carries should be saved and sent with it; missing: $part" }
}

$recipes = [regex]::Matches($boots, '(?s)CreateRecipe\(\).*?\.Register\(\);')
if ($recipes.Count -ne 2) { throw "Two recipes: the boots with a pair, and the piece with another pair." }
foreach ($r in $recipes) {
    if ($r.Value -notmatch 'AddRecipeGroup\(AnyWings\)' -or $r.Value -notmatch 'TileID\.TinkerersWorkbench' -or $r.Value -notmatch 'AddOnCraftCallback\(Join\)' -or $r.Value -notmatch 'DisableDecraft\(\)') { throw "Each recipe takes any wings at the Tinkerer's Workshop, keeps them (Join) and cannot be undone in the Shimmer." }
}
if ($recipes[0].Value -notmatch 'ItemID\.TerrasparkBoots' -or $recipes[0].Value -notmatch 'SoulofMight, 5' -or $recipes[0].Value -notmatch 'SoulofSight, 5' -or $recipes[0].Value -notmatch 'SoulofFright, 5') { throw "The first is made of the Terraspark Boots and five of each mechanical Soul." }
if ($recipes[1].Value -notmatch 'AddIngredient\(Type\)' -or $recipes[1].Value -match 'Soulof') { throw "Changing its wings costs nothing but the pair." }
if ($boots -notmatch '(?s)static void Join\(.*?QuickSpawnItem\(.*?before\.carried\);.*?Carry\(wings\?\.Clone\(\)\);') { throw "The pair it had should come back when another takes its place." }

$groups = Read-File 'Content\Systems\EterniaRecipeGroups.cs'
if ($groups -notmatch '(?s)WingedTerrasparkBoots\.AnyWings, "Any Wings".*?item\.wingSlot > 0.*?item\.type != ModContent\.ItemType<WingedTerrasparkBoots>\(\)') { throw "The group should hold every pair of wings but not the joined piece." }

$texts = Read-File 'en-US.hjson'
$m = [regex]::Match($texts, "(?s)\tWingedTerrasparkBoots: \{(.*?)\r?\n\t\t\t\}")
if (-not $m.Success) { throw "WingedTerrasparkBoots has no text in en-US.hjson." }
foreach ($need in 'Everything the Terraspark Boots do and everything your wings do', 'you get back the ones they had', 'Joined: "?Wings: \{0\}', 'NoWings:') { if ($m.Groups[1].Value -notmatch $need) { throw "Its text should have: $need" } }

Write-Host "Winged Terraspark Boots source smoke test passed (the game wears both, any pair, kept and given back)."

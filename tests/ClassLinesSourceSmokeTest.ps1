$ErrorActionPreference = "Stop"

# D-095 (2026-12-27, the owner: "si puedes meta mas accesorios"): four lines of three accessories, one
# a class, that ask nothing of the subclass. What has to stay true:
#   - each piece is made from the one before, belongs to its class and says how far along its line it
#     is (ClassLinePlayer does all the earlier steps did, so a combined piece never gives less: D-032);
#   - two pieces of one line are never worn together (ClassLines.CanEquipTogether, both ways);
#   - the tooltip's numbers are the code's (D-040), and it says it will not be worn beside its parts;
#   - only the wearer's own client decides, and a strike these add is no weapon's blow: it cannot feed
#     itself (NPC.StrikeNPC, never Player.ApplyDamageToNPC or a hit of a weapon's projectile).

$repoRoot = Split-Path -Parent $PSScriptRoot
function Read-File($path) { $p = Join-Path $repoRoot $path; if (-not (Test-Path $p)) { throw "Missing expected file: $path" }; return Get-Content -Raw -Encoding UTF8 $p }

$player = Read-File 'Content\Players\ClassLinePlayer.cs'
$lines = Read-File 'Content\Items\ClassLines.cs'
$texts = Read-File 'en-US.hjson'
function Number($name) {
    $m = [regex]::Match($player, "const (?:int|float) $name = ([\d.]+)f?;")
    if (-not $m.Success) { throw "ClassLinePlayer has no constant $name with a plain number." }
    return [double]::Parse($m.Groups[1].Value, [Globalization.CultureInfo]::InvariantCulture)
}
function Percent($name) { return [string][Math]::Round(100 * (Number $name)) + '%' }

$all = @(
    @{ Class = 'Warrior';  Field = 'Blade'; Damage = 'Melee';  Pieces = 'FirstBloodSpur', 'HeadsmansBuckle', 'GiantfallGorget' }
    @{ Class = 'Mage';     Field = 'Ink';   Damage = 'Magic';  Pieces = 'InkwellOfStars', 'LeylineLantern', 'StarfallAstrolabe' }
    @{ Class = 'Ranger';   Field = 'Arrow'; Damage = 'Ranged'; Pieces = 'FletchersSatchel', 'LongshotMonocle', 'RicochetCompass' }
    @{ Class = 'Summoner'; Field = 'Herd';  Damage = 'Summon'; Pieces = 'ShepherdsBell', 'MenagerieRing', 'Choirstone' }
)

# what each tooltip must say, from the numbers of the code
$says = @{
    FirstBloodSpur    = @((Percent FirstBlood))
    HeadsmansBuckle   = @((Percent FirstBlood), (Percent HeadsmanBonus), 'below a quarter')
    GiantfallGorget   = @((Percent FirstBlood), (Percent HeadsmanBonus), 'Every fifth blow', (Percent GiantShare))
    InkwellOfStars    = @("gives back $(Number InkMana) mana")
    LeylineLantern    = @("$(Number InkMana) mana", (Percent LeyDamage))
    StarfallAstrolabe = @("$(Number InkMana) mana", "Every $(Number StarMana) mana", (Percent StarShare))
    FletchersSatchel  = @((Percent AmmoKept), 'Every eighth shot', (Percent ShotBonus))
    LongshotMonocle   = @((Percent AmmoKept), (Percent ShotBonus), "$(Percent LongStep) more damage for every $(Number LongTiles) tiles", (Percent LongMost))
    RicochetCompass   = @((Percent AmmoKept), (Percent ShotBonus), (Percent LongMost), 'within 20 tiles', (Percent RicochetShare))
    ShepherdsBell     = @((Percent BellBonus), "$((Number BellTicks) / 60) seconds")
    MenagerieRing     = @((Percent BellBonus), (Percent KindBonus), "up to $(100 * (Number KindBonus) * (Number KindsMost))%")
    Choirstone        = @("Every $(Number ChoirEvery) blows", (Percent ChoirShare), '10 tiles')
}
if ((Number GiantEvery) -ne 5 -or (Number ShotEvery) -ne 8 -or (Number HeadsmanBelow) -ne 0.25) { throw "The tooltips say every fifth blow, every eighth shot and a quarter of its life in words: change both." }

foreach ($line in $all) {
    $before = $null
    for ($i = 0; $i -lt 3; $i++) {
        $name = $line.Pieces[$i]
        $src = Read-File "Content\Items\Accessories\$name.cs"
        if ($src -notmatch "class $name : $($line.Class)Accessory") { throw "$name should be the $($line.Class)'s." }
        if ($src -notmatch "GetModPlayer<ClassLinePlayer>\(\)\.$($line.Field) = $($i + 1);") { throw "$name is step $($i + 1) of the $($line.Class)'s line ($($line.Field))." }
        if ($src -notmatch 'ClassLines\.CanEquipTogether\(equippedItem, incomingItem\)') { throw "$name would be worn beside another piece of its line." }
        if ($before -and $src -notmatch "AddIngredient<$before>\(1\)") { throw "$name should be made from $before." }
        if (-not $lines.Contains("ModContent.ItemType<$name>()")) { throw "ClassLines does not know $name." }

        $m = [regex]::Match($texts, "(?s)\t$name`: \{(.*?)\r?\n\t\t\t\}")
        if (-not $m.Success) { throw "$name has no text in en-US.hjson." }
        $tip = $m.Groups[1].Value
        foreach ($need in $says[$name] + "For any $($line.Class)") { if (-not $tip.Contains($need)) { throw "$name's tooltip should say '$need' (the number is ClassLinePlayer's)." } }
        if ($before -and $tip -notmatch 'Will not be worn beside') { throw "$name's tooltip should say it is not worn beside what it was made from (D-032)." }

        # its own bonuses: written in the item, said in the tooltip
        foreach ($b in [regex]::Matches($src, "GetDamage\(DamageClass\.$($line.Damage)\) \+= ([\d.]+)f")) {
            $n = [Math]::Round(100 * [double]::Parse($b.Groups[1].Value, [Globalization.CultureInfo]::InvariantCulture))
            if ($tip -notmatch "\+$n% $($line.Damage.ToLower())( |mon )*damage") { throw "$name gives +$n% $($line.Damage) damage and its tooltip does not say so." }
        }
        foreach ($b in [regex]::Matches($src, "GetCritChance\(DamageClass\.$($line.Damage)\) \+= (\d+)f")) {
            if ($tip -notmatch "\+$($b.Groups[1].Value)% $($line.Damage.ToLower()) critical strike chance") { throw "$name gives +$($b.Groups[1].Value)% critical strike chance and its tooltip does not say so." }
        }
        $before = $name
    }
}

if (([regex]::Matches($player, 'Player\.whoAmI != Main\.myPlayer')).Count -lt 4) { throw "ClassLinePlayer: only the wearer's own client weighs a blow, counts it or strikes." }
if ($player -match 'ApplyDamageToNPC') { throw "ClassLinePlayer's strikes must not come back to the hit hooks (a fifth blow would feed the next)." }
if ($player -notmatch 'target\.StrikeNPC\(blow\)' -or $player -notmatch 'SendStrikeNPC\(target, blow\)') { throw "ClassLinePlayer's strikes go through NPC.StrikeNPC and are told to the server." }
if ($player -notmatch 'proj\.ModProjectile is not RicochetSpark') { throw "A ricochet's kill must not leap again: it would clear a crowd by itself." }
if ((Read-File 'Content\Players\CursedMagePlayer.cs') -notmatch 'GetModPlayer<ClassLinePlayer>\(\)\.Feed\(') { throw "Cursed Energy is the Cursed Mage's mana: spending it should feed the Astrolabe too." }

Write-Host "Class lines source smoke test passed (4 lines of 3, each made from the one before, tooltips in step with the code)."

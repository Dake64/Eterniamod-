$ErrorActionPreference = "Stop"

# D-096 (2026-12-27, the owner: "mete tambien alas de accesorios"): nine pairs of wings, two a class and
# one that is all four. What has to stay true:
#   - they fly like a vanilla pair of their stage (read from tModLoader.dll: Angel and Demon Wings 100 /
#     6.25 / 1, Beetle and Spectre 170 / 7.5 / 1, Solar and Stardust 180 / 9 / 2.5): what makes them the
#     class's own is ClassWingPlayer, not a longer flight;
#   - each second pair is made from the first, and the last from any of the second ones;
#   - the worn sheet is the game's: four poses, 62 px each, 2x2 art, not cut at the edges;
#   - hovering is done here: the game only does it for six wings of its own, by number, so a pair that
#     only sets WingStats' hover never hangs in the air (found on the engine bench);
#   - a dive counts by the fall of the last TWO ticks: the ground cuts the last one short (found on the
#     engine bench too: the Ironfeather's landing broke nothing);
#   - the tooltips' numbers are the code's (D-040).

$repoRoot = Split-Path -Parent $PSScriptRoot
function Read-File($path) { $p = Join-Path $repoRoot $path; if (-not (Test-Path $p)) { throw "Missing expected file: $path" }; return Get-Content -Raw -Encoding UTF8 $p }

$player = Read-File 'Content\Players\ClassWingPlayer.cs'
$texts = Read-File 'en-US.hjson'
$dir = 'Content\Items\Accessories\Wings'
$flights = @{ 1 = '100, 6.25f, 1f'; 2 = '170, 7.5f, 1f'; 3 = '180, 9f, 2.5f' }
$wings = @(
    @{ N = 'IronfeatherWings'; Step = 1; Does = 'Slam';  Class = 'Warrior' }
    @{ N = 'MeteorfallWings';  Step = 2; Does = 'Slam';  Class = 'Warrior';  From = 'IronfeatherWings' }
    @{ N = 'VellumWings';      Step = 1; Does = 'Drink'; Class = 'Mage' }
    @{ N = 'StarwrittenWings'; Step = 2; Does = 'Drink'; Class = 'Mage';     From = 'VellumWings' }
    @{ N = 'KestrelWings';     Step = 1; Does = 'Aim';   Class = 'Ranger' }
    @{ N = 'WindreaderWings';  Step = 2; Does = 'Aim';   Class = 'Ranger';   From = 'KestrelWings' }
    @{ N = 'BroodmothWings';   Step = 1; Does = 'Flock'; Class = 'Summoner' }
    @{ N = 'SwarmqueenWings';  Step = 2; Does = 'Flock'; Class = 'Summoner'; From = 'BroodmothWings' }
    @{ N = 'FourfoldWings';    Step = 3; Does = 'Slam', 'Drink', 'Aim', 'Flock' }
)

function Of($method, $step) {
    $m = [regex]::Match($player, "$method\(int step\) => ([^;]+);")
    if (-not $m.Success) { throw "ClassWingPlayer has no $method(int step)." }
    $body = $m.Groups[1].Value
    if ($body -match 'step switch \{ 1 => ([\d.]+)f?, 2 => ([\d.]+)f?, _ => ([\d.]+)f? \}') { return $Matches[$step] }
    if ($body -match 'step == 1 \? ([\d.]+)f? : ([\d.]+)f?') { return $Matches[[Math]::Min($step, 2)] }
    throw "$method is not written in a way this test reads."
}

Add-Type -AssemblyName System.Drawing
foreach ($w in $wings) {
    $src = Read-File "$dir\$($w.N).cs"
    if ($src -notmatch '\[AutoloadEquip\(EquipType\.Wings\)\]' -or $src -notmatch "class $($w.N) : EterniaWings") { throw "$($w.N) is not a pair of wings." }
    if (-not $src.Contains("Step => $($w.Step);")) { throw "$($w.N) is step $($w.Step)." }
    if (-not $src.Contains("new WingStats($($flights[$w.Step])")) { throw "$($w.N) should fly like a vanilla pair of its stage: $($flights[$w.Step])." }
    foreach ($does in $w.Does) { if ($src -notmatch "wings\.$does = Step;") { throw "$($w.N) should do its class's: $does." } }
    if ($w.From -and $src -notmatch "AddIngredient<$($w.From)>\(1\)") { throw "$($w.N) should be made from $($w.From)." }
    if ($src -notmatch 'ItemID\.SoulofFlight' -and -not $w.From) { throw "$($w.N) needs Souls of Flight, as every pair of early Hardmode." }

    $m = [regex]::Match($texts, "(?s)\t$($w.N): \{(.*?)\r?\n\t\t\t\}")
    if (-not $m.Success) { throw "$($w.N) has no text in en-US.hjson." }
    $tip = $m.Groups[1].Value
    if ($w.Class -and -not $tip.Contains("For any $($w.Class)")) { throw "$($w.N)'s tooltip should say whose it is." }
    $needs = @{
        Slam  = @("for $(Of SlamDamage $w.Step) melee damage", "within $(Of SlamReach $w.Step) tiles")
        Drink = @("$([int](Of DrinkTicks $w.Step) / 60) more second")
        Aim   = @("+$(Of AimCrit $w.Step)% ranged critical strike chance")
        Flock = @("up to $(([double](Of FlockMost $w.Step) / 60).ToString([Globalization.CultureInfo]::InvariantCulture)) seconds")
    }
    foreach ($does in $w.Does) { foreach ($need in $needs[$does]) { if (-not $tip.Contains($need)) { throw "$($w.N)'s tooltip should say '$need' (the number is ClassWingPlayer's)." } } }

    $sheet = [System.Drawing.Bitmap]::FromFile((Join-Path $repoRoot "$dir\$($w.N)_Wings.png"))
    try {
        if ($sheet.Height -ne 248 -or $sheet.Width % 2) { throw "$($w.N)_Wings.png is $($sheet.Width)x$($sheet.Height): the game cuts it in four poses of 62 px." }
        for ($y = 0; $y -lt $sheet.Height; $y += 2) { foreach ($x in 0, ($sheet.Width - 1)) { if ($sheet.GetPixel($x, $y).A) { throw "$($w.N)_Wings.png touches its side at row $y`: a feather is cut off." } } }
    } finally { $sheet.Dispose() }
}

$last = Read-File "$dir\FourfoldWings.cs"
if ($last -notmatch 'AddRecipeGroup\("EterniaSecondWings", 1\)' -or $last -notmatch 'AddIngredient<RefinedPrototypeCore>') { throw "The Fourfold Wings are made from any class's second pair and Prototype-02's cores." }
$groups = Read-File 'Content\Systems\EterniaRecipeGroups.cs'
foreach ($w in $wings | Where-Object { $_.Step -eq 2 }) { if ($groups -notmatch $w.N) { throw "The recipe group EterniaSecondWings lost $($w.N)." } }

if ($player -notmatch '(?s)override void PreUpdateMovement\(\).*?TryingToHoverDown.*?velocity\.Y = 1E-05f') { throw "ClassWingPlayer should hold the Ranger's wings in the air itself: the game does it only for its own." }
if ($player -notmatch 'Math\.Max\(falling, fell\) >= SlamAt') { throw "The landing should look at the last two ticks of the fall: the ground cuts the last one short." }
if ($player -notmatch '(?s)override void PostUpdate\(\)\s*\{\s*if \(Player\.whoAmI != Main\.myPlayer\)') { throw "Only the wearer's own client breaks the ground." }
if ($player -notmatch '(?s)if \(Player\.whoAmI == Main\.myPlayer\)\s*\{\s*Player\.statMana -= DrinkCost;') { throw "Only the wearer's own client pays the mana." }

Write-Host "Class wings source smoke test passed (9 pairs, vanilla flights of their stage, worn sheets whole, hover and landing done here)."

$ErrorActionPreference = "Stop"

# PROTOTYPE-01'S SKELETON AND ITS SCORE (D-079, 2026-12-25; docs/prototype01-design.md). The owner:
# "mejora el boss prototipo 1, en cuestion de patron de ataques y diseno y todo". The body used to be
# one still drawing with an arm that moved, and its attacks came at random. What this pins:
#
#   1. THE SKELETON is one: the joints and the lengths in PrototypeRig.cs are the ones the pieces were
#      drawn to in tools/prototype/kit.js. If they part, the arms come off at the elbow and nothing
#      throws: it only looks broken in the game.
#   2. FIVE VESSELS, all on it: each form builds a rig, its sheet of pieces is the right size and has
#      every piece its body uses, before and in phase 3.
#   3. THE SCORE: phrases, then a breather in which the boss has no defence -- the same promise after
#      every phrase -- and only the server reads it.
#   4. THE CHAINED VESSEL (no class Soul): its two attacks of its own, warned, harmless while warned,
#      its shots the server's, in the Prototype's colour, at the damage of the design.
#   5. ITS HEADS: each form's own on the map and the boss bar.
#   6. WHO DRAWS IT: tools/gen_prototype.js. tools/gen_bosses.ps1 must not write 01's sheets again: the
#      old drawing would come back over the new one the next time somebody runs it.

Add-Type -AssemblyName System.Drawing
$repoRoot = Split-Path -Parent $PSScriptRoot
$bossDir = Join-Path $repoRoot "Content\NPCs\Bosses"
$projDir = Join-Path $repoRoot "Content\Projectiles\Bosses"

$rig = Get-Content -Raw (Join-Path $bossDir "PrototypeRig.cs")
$kit = Get-Content -Raw (Join-Path $repoRoot "tools\prototype\kit.js")
$base = Get-Content -Raw (Join-Path $bossDir "PrototypeBoss.cs")
$formBase = Get-Content -Raw (Join-Path $bossDir "PrototypeForm.cs")
$p01 = Get-Content -Raw (Join-Path $bossDir "Prototype01.cs")
$chained = Get-Content -Raw (Join-Path $bossDir "PrototypeChainedForm.cs")

# --- 1. One skeleton -------------------------------------------------------------------------
$names = @([regex]::Match($rig, '(?s)public enum Piece\s*\{(.*?)\}').Groups[1].Value -split ',' | ForEach-Object { $_.Trim() } | Where-Object { $_ })
$cells = [regex]::Matches([regex]::Match($rig, '(?s)private static readonly int\[,\] Cells =\s*\{(.*?)\};').Groups[1].Value, '\{ (\d+), (\d+), (\d+), (\d+) \}')
if ($names.Count -ne 15 -or $cells.Count -ne 15) { throw "PrototypeRig should have 15 pieces and 15 cells ($($names.Count) and $($cells.Count))." }
$parts = [regex]::Match($kit, '(?s)const PARTS = \{(.*?)\n\};').Groups[1].Value
for ($i = 0; $i -lt 15; $i++) {
    $n = $names[$i].ToLower()
    $m = [regex]::Match($parts, "\b${n}: \[(\d+), (\d+), (\d+), (\d+)(, \d+)?\]")
    if (-not $m.Success) { throw "kit.js has no piece called $n." }
    for ($k = 1; $k -le 4; $k++) {
        if ($m.Groups[$k].Value -ne $cells[$i].Groups[$k].Value) { throw "The piece $n lies at [$($m.Groups[1].Value), $($m.Groups[2].Value)] with its joint at ($($m.Groups[3].Value), $($m.Groups[4].Value)) in kit.js, but PrototypeRig says $($cells[$i].Value)." }
    }
}
# The bones: kit.js counts art pixels, the game twice as many. (The shin is drawn to the ankle; its sole is
# the rig's own.)
foreach ($b in @(@('waist', 'WaistAt'), @('neck', 'NeckAt'), @('front', 'FrontAt'), @('rear', 'RearAt'), @('hipFront', 'HipFrontAt'), @('hipRear', 'HipRearAt'))) {
    $k = [regex]::Match($kit, "\b$($b[0]): \[(-?\d+), (-?\d+)\]"); $c = [regex]::Match($rig, "Vector2 $($b[1]) = new Vector2\((-?\d+)f, (-?\d+)f\);")
    if (-not $k.Success -or -not $c.Success) { throw "The bone $($b[0]) is missing from kit.js or from PrototypeRig." }
    if ([int]$c.Groups[1].Value -ne 2 * [int]$k.Groups[1].Value -or [int]$c.Groups[2].Value -ne 2 * [int]$k.Groups[2].Value) { throw "The bone $($b[0]) is at $($k.Value) in kit.js but $($c.Value) in PrototypeRig (it should be twice as much)." }
}
foreach ($b in @(@('upper', 'UpperLong'), @('fore', 'ForeLong'), @('thigh', 'ThighLong'))) {
    $k = [regex]::Match($kit, "\b$($b[0]): (\d+)[,\s]"); $c = [regex]::Match($rig, "const float $($b[1]) = (\d+)f;")
    if (-not $k.Success -or -not $c.Success -or [int]$c.Groups[1].Value -ne 2 * [int]$k.Groups[1].Value) { throw "The $($b[0]) is $($k.Groups[1].Value) art px long in kit.js; PrototypeRig.$($b[1]) should be twice that." }
}

# --- 2. Five vessels on it -------------------------------------------------------------------
$forms = [ordered]@{ PrototypeChainedForm = 'Prototype01'; PrototypeWarriorForm = 'Prototype01_Warrior'; PrototypeMageForm = 'Prototype01_Mage'; PrototypeRangerForm = 'Prototype01_Ranger'; PrototypeSummonerForm = 'Prototype01_Summoner' }
$wide = @{ mantle = 2 }
foreach ($name in $forms.Keys) {
    $src = Get-Content -Raw (Join-Path $bossDir "$name.cs"); $sheet = $forms[$name]
    if ($src -notmatch "public override string Sheet => `"$sheet`";") { throw "$name draws from $sheet's sheets." }
    if ($src -notmatch 'Rig = new PrototypeRig\(boss, Sheet, new PrototypeRig\.Pose\(') { throw "$name must hang on the skeleton with its own rest pose." }
    $legless = $src -match 'legs: false'; $scarf = $src -match 'scarf: true'
    $bmp = New-Object System.Drawing.Bitmap (Join-Path $bossDir "${sheet}Parts.png")
    try {
        if ($bmp.Width -ne 1024 -or $bmp.Height -ne 512) { throw "${sheet}Parts.png is $($bmp.Width)x$($bmp.Height); eight columns and four rows of 128 px cells are 1024x512." }
        for ($i = 0; $i -lt 15; $i++) {
            $n = $names[$i].ToLower()
            # (The chained vessel is bare: nothing on its back. The Mage floats in a robe: no legs under it.)
            if ($n -eq 'back' -and $name -eq 'PrototypeChainedForm') { continue }
            if (($n -eq 'scarf' -and -not $scarf) -or ($legless -and $n -in @('thigh', 'shin'))) { continue }
            foreach ($p3 in 0, 1) {
                $x0 = ([int]$cells[$i].Groups[1].Value + 4 * $p3) * 128; $y0 = [int]$cells[$i].Groups[2].Value * 128; $w = 128 * $(if ($wide[$n]) { $wide[$n] } else { 1 })
                $drawn = 0
                for ($y = $y0 + 3; $y -lt $y0 + 128; $y += 6) { for ($x = $x0 + 3; $x -lt $x0 + $w; $x += 6) { if ($bmp.GetPixel($x, $y).A -gt 0) { $drawn++ } } }
                if ($drawn -lt 8) { throw "${sheet}Parts.png has no $n$(if ($p3) { ' for phase 3' }); the body would miss a piece." }
            }
        }
    } finally { $bmp.Dispose() }
}
# The ropes (rags, chains) and the drawing are a client's; the joints are everyone's (the server fires from the hand).
if ($rig -notmatch 'if \(!Main\.dedServ\)') { throw "PrototypeRig's ropes are a client's alone (Main.dedServ)." }

# --- 3. The score ----------------------------------------------------------------------------
if ($formBase -notmatch '(?s)public int NextAttack\(int phase\).*?if \(beat >= now\.Length\)\s*\{\s*beat = 0;\s*phrase\+\+;\s*return BreatherAction;') { throw "Every phrase ends in a breather (PrototypeForm.NextAttack)." }
if ($formBase -notmatch '(?s)if \(scorePhase != phase\)\s*\{\s*scorePhase = phase;\s*phrase = beat = 0;') { throw "A new phase starts its score from the first phrase." }
if ($formBase -notmatch '(?s)public void Breathe\(\)\s*\{\s*int t = Boss\.ActionTimer;\s*NPC\.defense = 0;') { throw "In its breather the boss has no defence: that is the player's turn." }
if ($formBase -notmatch 'private int HangTicks => Boss\.Phase == 1 \? 112 : 92;' -or $formBase -notmatch 'private const int SpentTicks = 88;') { throw "A breather lasts about a second and a half to two (HangTicks 112 / 92, SpentTicks 88)." }
if ($base -notmatch '(?s)if \(\(int\)action == PrototypeForm\.BreatherAction && Form != null\)\s*\{\s*Form\.Breathe\(\);') { throw "PrototypeBoss must run the breather." }
if ($base -notmatch '(?s)private void ChooseAttack\(\).*?NetmodeID\.MultiplayerClient\)\s*\{\s*return;\s*\}.*?if \(Form != null\)\s*\{\s*action = \(Action\)Form\.NextAttack\(phase\);.*?NPC\.netUpdate = true;\s*return;') { throw "Only the server reads the score, and it sends what it picked." }

# --- 4. The chained vessel -------------------------------------------------------------------
foreach ($p in @('First', 'Second', 'Third')) {
    if ($chained -notmatch "(?s)private static readonly int\[\]\[\] $p =\s*\{.*?\};") { throw "The chained vessel has no $p score." }
}
$third = [regex]::Match($chained, '(?s)int\[\]\[\] Third =\s*\{(.*?)\};').Groups[1].Value
$before = [regex]::Match($chained, '(?s)int\[\]\[\] First =\s*\{(.*?)\};').Groups[1].Value + [regex]::Match($chained, '(?s)int\[\]\[\] Second =\s*\{(.*?)\};').Groups[1].Value
if ($before -notmatch 'FormAction\(Pendulum\)' -or $third -match 'FormAction\(Pendulum\)') { throw "The Pendulum hangs from its chains: phases 1 and 2, never once they have snapped." }
if ($third -notmatch 'FormAction\(FreeFall\)' -or $before -match 'FormAction\(FreeFall\)') { throw "The Free Fall is what it does once it is loose: phase 3 only." }
if ($third -notmatch 'PrototypeBoss\.CoreVentAction') { throw "The core vent (the Gunslinger's window) belongs to phase 3." }
if ($chained -notmatch '(?s)private void DoFreeFall\(Player player\).*?Warn\(') { throw "The Free Fall must mark where it lands first (Warn)." }
$calls = [regex]::Matches($chained, 'Projectile\.NewProjectile\(').Count
$colour = [regex]::Matches($chained, 'Main\.myPlayer, [^;]*Boss\.Colour\);').Count
if ($calls -eq 0 -or $calls -ne $colour) { throw "Every shot of the chained vessel must pass Main.myPlayer and the Prototype's colour ($colour of $calls do)." }
foreach ($m in [regex]::Matches($chained, 'Projectile\.NewProjectile\(')) {
    $start = [Math]::Max($chained.LastIndexOf('private void ', $m.Index), 0)
    if ($chained.Substring($start, $m.Index - $start) -notmatch 'NetmodeID\.MultiplayerClient|\bServer\b') { throw "A shot of the chained vessel is spawned without a server check." }
}
foreach ($d in @('BoltDamage = 20;', 'RingDamage = 28;')) { if ($chained -notmatch [regex]::Escape($d)) { throw "The chained vessel's damage moved: $d (change the design and this test together)." } }

# --- 5. Its heads ----------------------------------------------------------------------------
if ($p01 -notmatch 'Mod\.AddBossHeadTexture\(\$"\{Texture\}_\{name\}_Head_Boss"\)' -or $p01 -notmatch '(?s)public override void BossHeadSlot\(ref int index\)\s*\{\s*int kind = \(int\)NPC\.ai\[0\];') { throw "Each form shows its own head on the map and the boss bar (AddBossHeadTexture, BossHeadSlot by ai[0])." }

# --- 6. Who draws it -------------------------------------------------------------------------
$oldGen = Get-Content -Raw (Join-Path $repoRoot "tools\gen_bosses.ps1")
if ($oldGen -match "(?m)^[^#\r\n]*n\s*=\s*'Prototype01") { throw "tools/gen_bosses.ps1 lists a sheet of Prototype-01 again: running it would draw the old body over the new one (tools/gen_prototype.js draws it)." }
foreach ($shot in @('PrototypeCourtSword', 'PrototypeCageRib', 'PrototypePlantedArrow')) {
    if (-not (Test-Path (Join-Path $projDir "$shot.png"))) { throw "$shot has no sprite of its own (run node tools/gen_prototype.js)." }
    if ((Get-Content -Raw (Join-Path $projDir "$shot.cs")) -match 'override\s+string\s+Texture') { throw "$shot must draw its own sheet." }
}

Write-Host "Prototype rig source smoke test passed (one skeleton in the art and in the code, five vessels with every piece, phrases closed by a breather without defence, the chained vessel's own attacks, five heads, and only gen_prototype.js draws 01)."

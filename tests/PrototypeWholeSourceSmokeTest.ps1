$ErrorActionPreference = "Stop"

# PROTOTYPE-02, THE COMPLETE BEING (D-097, 2026-12-27; docs/prototype02-design.md). The owner: "me gustaria
# que el prototipo 2 tenga todas las variantes del prototipo 1 ... y contiene todas las souls ... le metieras
# mas brazos y se vea prestigioso como un ser completo". What this pins:
#
#   1. THE SKELETON is one: the cells and the joints in PrototypeWholeRig.cs are those the pieces were drawn
#      to in tools/prototype/whole.js. If they part, the arms come off at the elbow and nothing throws.
#   2. EVERY PIECE is on its sheets, before and in phase 3, at Terraria's 2x2.
#   3. FOUR SOULS, EIGHT ARMS: a pair of arms for each, and all of 01's forms in its attacks.
#   4. THE SCORE is the promise of the fight: one Soul at a time in phase 1, two in phase 2, three or four in
#      phase 3, all four in the last chord.
#   5. MULTIPLAYER (D-037): every shot is the server's and carries its Soul's colour; what the server locks is
#      read in the order it is written.
#   6. ITS ENTRANCE hurts nobody, and its breather ends.
#   7. WHO DRAWS IT: tools/gen_prototype02.js. tools/gen_bosses.ps1 must not write 02's sheets again.

Add-Type -AssemblyName System.Drawing
$repoRoot = Split-Path -Parent $PSScriptRoot
$bossDir = Join-Path $repoRoot "Content\NPCs\Bosses"
$read = { param($path) Get-Content -Raw -Encoding UTF8 (Join-Path $repoRoot $path) }

$rig = & $read "Content\NPCs\Bosses\PrototypeWholeRig.cs"
$form = & $read "Content\NPCs\Bosses\PrototypeWholeForm.cs"
$boss = & $read "Content\NPCs\Bosses\Prototype02.cs"
$art = & $read "tools\prototype\whole.js"

# --- 1. One skeleton -------------------------------------------------------------------------
$names = @([regex]::Match($rig, '(?s)public enum Piece\s*\{(.*?)\}').Groups[1].Value -split ',' | ForEach-Object { $_.Trim() } | Where-Object { $_ })
$cells = [regex]::Matches([regex]::Match($rig, '(?s)private static readonly int\[,\] Cells =\s*\{(.*?)\};').Groups[1].Value, '\{ (\d+), (\d+), (\d+), (\d+), (\d+), (\d+) \}')
$drawnCells = [regex]::Match($art, '(?s)const CELLS = \{(.*?)\n\};').Groups[1].Value
if ($names.Count -ne $cells.Count -or $names.Count -ne [regex]::Matches($drawnCells, '\w+: \[').Count) { throw "PrototypeWholeRig has $($names.Count) pieces and $($cells.Count) cells; whole.js draws $([regex]::Matches($drawnCells, '\w+: \[').Count)." }
for ($i = 0; $i -lt $names.Count; $i++) {
    $n = $names[$i].Substring(0, 1).ToLower() + $names[$i].Substring(1)
    $m = [regex]::Match($drawnCells, "\b${n}: \[(\d+), (\d+), (\d+), (\d+), (\d+), (\d+)\]")
    if (-not $m.Success) { throw "whole.js has no piece called $n." }
    for ($k = 1; $k -le 6; $k++) { if ($m.Groups[$k].Value -ne $cells[$i].Groups[$k].Value) { throw "The piece $n is $($m.Value) in whole.js, but PrototypeWholeRig says $($cells[$i].Value)." } }
}
# The bones: whole.js counts art pixels, the game twice as many.
foreach ($b in @('halo:HaloAt', 'neck:NeckAt', 'hips:HipsAt', 'thigh:ThighAt', 'tabard:TabardAt', 'pauldron:PauldronAt', 'shoulderMage:ShoulderMage', 'shoulderRanger:ShoulderRanger',
                 'shoulderWarrior:ShoulderWarrior', 'shoulderSummoner:ShoulderSummoner', 'hangMage:HangMage', 'hangRanger:HangRanger', 'hangWarrior:HangWarrior', 'hangSummoner:HangSummoner')) {
    $a, $c = $b -split ':'
    $k = [regex]::Match($art, "\b${a}: \[(-?\d+), (-?\d+)\]"); $g = [regex]::Match($rig, "Vector2 $c = new Vector2\((-?\d+)f, (-?\d+)f\);")
    if (-not $k.Success -or -not $g.Success) { throw "The bone $a is missing from whole.js or from PrototypeWholeRig." }
    if ([int]$g.Groups[1].Value -ne 2 * [int]$k.Groups[1].Value -or [int]$g.Groups[2].Value -ne 2 * [int]$k.Groups[2].Value) { throw "The bone $a is at $($k.Value) in whole.js but $($g.Value) in PrototypeWholeRig (it should be twice as much)." }
}
foreach ($b in @('upperLong:UpperLong', 'foreLong:ForeLong', 'thighLong:ThighLong', 'shinLong:ShinLong')) {
    $a, $c = $b -split ':'
    $k = [regex]::Match($art, "\b${a}: (\d+)[,\s]"); $g = [regex]::Match($rig, "const float $c = (\d+)f;")
    if (-not $k.Success -or -not $g.Success -or [int]$g.Groups[1].Value -ne 2 * [int]$k.Groups[1].Value) { throw "$a is $($k.Groups[1].Value) art px in whole.js; PrototypeWholeRig.$c should be twice that." }
}

# --- 2. Every piece on its sheets ------------------------------------------------------------
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @"
using System.Drawing; using System.Drawing.Imaging; using System.Runtime.InteropServices;
public static class WholePx {
    public static int[] Read(string path) {
        using (var b = new Bitmap(path)) {
            var d = b.LockBits(new Rectangle(0, 0, b.Width, b.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            var q = new int[b.Width * b.Height + 2]; Marshal.Copy(d.Scan0, q, 0, b.Width * b.Height); b.UnlockBits(d);
            q[q.Length - 2] = b.Width; q[q.Length - 1] = b.Height; return q;
        }
    }
    public static int Drawn(int[] q, int x, int y, int w, int h) {
        int n = 0, wide = q[q.Length - 2];
        for (int j = y; j < y + h; j++) for (int i = x; i < x + w; i++) if (((q[j * wide + i] >> 24) & 255) > 0) n++;
        return n;
    }
    public static int NotDoubled(int[] q) {
        int w = q[q.Length - 2], h = q[q.Length - 1], n = 0;
        for (int y = 0; y < h; y += 2) for (int x = 0; x < w; x += 2) { int c = q[y * w + x]; if (c != q[y * w + x + 1] || c != q[y * w + w + x] || c != q[y * w + w + x + 1]) n++; }
        return n;
    }
    public static int Stray(int[] body, int[] glow) {
        int n = 0;
        for (int i = 0; i < body.Length - 2; i++) if (((glow[i] >> 24) & 255) > 0 && ((body[i] >> 24) & 255) == 0) n++;
        return n;
    }
    public static int Apart(int[] a, int[] b) { int n = 0; for (int i = 0; i < a.Length - 2; i++) if (a[i] != b[i]) n++; return n; }
}
"@
$sheets = @{}
foreach ($suffix in "", "_Glow", "_Phase3", "_Phase3_Glow") {
    $path = Join-Path $bossDir "Prototype02Parts$suffix.png"
    if (-not (Test-Path $path)) { throw "Missing Prototype02Parts$suffix.png: run node tools/gen_prototype02.js." }
    $q = [WholePx]::Read($path); $sheets[$suffix] = $q
    if ($q[$q.Length - 2] -ne 1024 -or $q[$q.Length - 1] -ne 768) { throw "Prototype02Parts$suffix.png should be 1024x768 (whole.js, SHEET, doubled)." }
    if ([WholePx]::NotDoubled($q)) { throw "Prototype02Parts$suffix.png is not at Terraria's 2x2." }
}
foreach ($suffix in "", "_Phase3") {
    for ($i = 0; $i -lt $names.Count; $i++) {
        $c = $cells[$i].Groups
        if ([WholePx]::Drawn($sheets[$suffix], 2 * [int]$c[1].Value, 2 * [int]$c[2].Value, 2 * [int]$c[3].Value, 2 * [int]$c[4].Value) -lt 200) { throw "Prototype02Parts$suffix.png has no $($names[$i]) in its cell." }
    }
    if ([WholePx]::Stray($sheets[$suffix], $sheets["${suffix}_Glow"])) { throw "Prototype02Parts${suffix}_Glow.png lights where there is no piece." }
}
if ([WholePx]::Apart($sheets[""], $sheets["_Phase3"]) -lt 4000) { throw "Its phase 3 pieces should be cracked and tarnished, not the same ones." }

# --- 3. Four Souls, eight arms ---------------------------------------------------------------
if ($rig -notmatch 'public sealed class PrototypeWholeRig : PrototypeBody') { throw "The complete being has its own skeleton, a PrototypeBody." }
foreach ($soul in 'Mage', 'Ranger', 'Warrior', 'Summoner') {
    foreach ($piece in "Upper${soul}R", "Upper${soul}L", "Fore${soul}R", "Fore${soul}L", "Banner$soul") { if ($names -notcontains $piece) { throw "The $soul's $piece is missing: a pair of arms and a banner for each Soul." } }
}
foreach ($held in 'Sword', 'Staff', 'Tome', 'Bow', 'Arrow', 'Handle', 'Link', 'Claw', 'Halo') { if ($names -notcontains $held) { throw "It no longer carries its $held." } }
if ($boss -notmatch 'new PrototypeWholeForm\(this\)' -or $form -notmatch 'public override string Sheet => "Prototype02";' -or $form -notmatch 'public override PrototypeBody Skeleton => rig;') { throw "Prototype-02 should fight through PrototypeWholeForm, on its own skeleton and its own sheets." }
foreach ($shot in 'BladeStrike', 'CleaveWave', 'GroundRupture', 'CourtSword', 'ExecutionRift', 'RuneTrap', 'ArcaneOrb', 'ArcaneBeam', 'FallingStar', 'BoneArrow', 'BoneHound', 'BoneWing', 'CageRib') {
    if ($form -notmatch "ProjectileType<Prototype$shot>\(\)") { throw "It should keep the $shot of 01's forms: all of them are in it." }
}

# --- 4. The score ----------------------------------------------------------------------------
$order = @([regex]::Match($form, '(?s)private enum Part\s*\{(.*?)\}').Groups[1].Value -replace '//[^\n]*', '' -split ',' | ForEach-Object { $_.Trim() } | Where-Object { $_ })
$last = [regex]::Match($form, 'part <= Part\.(\w+) \? Pair\.Warrior : part <= Part\.(\w+) \? Pair\.Mage : part <= Part\.(\w+) \? Pair\.Ranger : Pair\.Summoner')
if (-not $last.Success) { throw "Whose(Part) should say which Soul each voice is." }
$soulOf = @{}
for ($i = 0; $i -lt $order.Count; $i++) {
    $soulOf[$order[$i]] = if ($i -le [array]::IndexOf($order, $last.Groups[1].Value)) { 'Warrior' } elseif ($i -le [array]::IndexOf($order, $last.Groups[2].Value)) { 'Mage' } elseif ($i -le [array]::IndexOf($order, $last.Groups[3].Value)) { 'Ranger' } else { 'Summoner' }
}
$chords = @([regex]::Matches([regex]::Match($form, '(?s)Voice\[\]\[\] Chords =\s*\{(.*?)\n        \};').Groups[1].Value, 'Chord\((.*)\)') | ForEach-Object { ,@([regex]::Matches($_.Groups[1].Value, 'Part\.(\w+)') | ForEach-Object { $soulOf[$_.Groups[1].Value] } | Sort-Object -Unique) })
$ids = @{}
foreach ($m in [regex]::Matches($form.Substring(0, $form.IndexOf("Voice[][] Chords")), "public const int (\w+) = (\d+);")) { $ids[$m.Groups[1].Value] = [int]$m.Groups[2].Value }
if ($chords.Count -ne $ids.Count) { throw "There are $($ids.Count) attack ids and $($chords.Count) chords." }
$most = @{ First = 1; Second = 2; Third = 4 }; $least = @{ First = 1; Second = 1; Third = 2 }
foreach ($phase in 'First', 'Second', 'Third') {
    $body = [regex]::Match($form, "(?s)int\[\]\[\] $phase =\s*\{(.*?)\n        \};").Groups[1].Value
    $phrases = [regex]::Matches($body, 'new\[\] \{(.*?)\},')
    if ($phrases.Count -lt 3) { throw "The $phase phase needs at least three phrases (a breather closes each)." }
    $met = @()
    foreach ($m in [regex]::Matches($body, 'FormAction\((\w+)\)')) {
        $souls = $chords[$ids[$m.Groups[1].Value]]; $met += $souls
        if ($souls.Count -gt $most[$phase] -or $souls.Count -lt $least[$phase]) { throw "$($m.Groups[1].Value) sounds $($souls.Count) Souls in the $phase phase." }
    }
    if (@($met | Sort-Object -Unique).Count -ne 4) { throw "Every Soul should fight in the $phase phase." }
}
if ($chords[$ids['Concord']].Count -ne 4) { throw "The Concord is all four Souls." }
if ($form -notmatch 'new\[\] \{ FormAction\(Concord\) \},\s*\};') { throw "The Concord closes the last phase, alone in its phrase: the breather follows it." }

# --- 5. The server's -------------------------------------------------------------------------
if ([regex]::Matches($form, 'NewProjectile\(').Count -ne 2) { throw "Every shot goes through Fire and every warning through Mark." }
foreach ($m in 'Fire', 'Mark') {
    if ($form -notmatch "(?s)private void $m\(Pair pair,[^\n]*\)\s*\{\s*if \(!Server\)\s*\{\s*return;\s*\}\s*Projectile\.NewProjectile\((?:(?!\n        \}).)*?PrototypeWholeRig\.ColourOf\(pair\)\);") { throw "$m must be the server's and carry its Soul's colour in ai[2]." }
}
if ($form -notmatch 'PrototypeBoss\.Damage\(\(int\)\(damage \* Boss\.DamageScale\)\)') { throw "Its shots hurt by the boss's own scale." }
# Each blow at the damage of the form of 01 it comes from (its scale makes it 02's).
foreach ($m in [regex]::Matches((('Warrior', 'Mage', 'Ranger', 'Summoner' | ForEach-Object { & $read "Content\NPCs\Bosses\Prototype${_}Form.cs" }) -join "`n"), 'private const int (\w+Damage) = (\d+);')) {
    $own = [regex]::Match($form, "private const int $($m.Groups[1].Value) = (\d+);")
    if ($own.Success -and $own.Groups[1].Value -ne $m.Groups[2].Value) { throw "$($m.Groups[1].Value) is $($own.Groups[1].Value) here and $($m.Groups[2].Value) in 01's form." }
}
# Each voice fires as its own Soul.
foreach ($soul in $soulOf.Keys) {
    $method = @{ Descent = 'Plummet|Land' }[$soul]; if (-not $method) { $method = "Play$soul" }
    foreach ($m in [regex]::Matches($form, "(?s)private void (?:$method)\(.*?\n        \}\r?\n")) {
        foreach ($f in [regex]::Matches($m.Value, '(?:Fire|Mark|Strike)\(Pair\.(\w+)')) { if ($f.Groups[1].Value -ne $soulOf[$soul]) { throw "$soul is the $($soulOf[$soul])'s, but it fires as the $($f.Groups[1].Value)." } }
    }
}
$colours = & $read "Content\Projectiles\Bosses\PrototypeShotColors.cs"
foreach ($table in 'Bodies', 'Sparks', 'Lights') { if ([regex]::Matches([regex]::Match($colours, "(?s) $table =\s*\{(.*?)\};").Groups[1].Value, 'new ').Count -ne 6) { throw "PrototypeShotColors.$table needs 01's, 02's gold and the four Souls'." } }

$sent = [regex]::Match($form, '(?s)public override void Send\(.*?\n        \}').Value; $got = [regex]::Match($form, '(?s)public override void Receive\(.*?\n        \}').Value
$wrote = @([regex]::Matches($sent, 'writer\.Write\((\(short\))?(\w+)') | ForEach-Object { $_.Groups[2].Value } | Select-Object -Unique) -join ' '
$reads = @([regex]::Matches($got, '(?m)^\s*(\w+)(?:\[i\])? = ') | ForEach-Object { $_.Groups[1].Value }) -join ' '
if (-not $wrote -or $wrote -ne $reads) { throw "It sends '$wrote' but reads '$reads'." }
if ([regex]::Matches($sent, 'writer\.Write\(\(short\)').Count -ne [regex]::Matches($got, 'ReadInt16').Count) { throw "What it sends as a short it must read as a short." }
if ([regex]::Matches($sent, 'writer\.Write\((?!\()').Count -ne [regex]::Matches($got, 'ReadSingle').Count) { throw "It must read as many numbers as it sends." }

# --- 6. The entrance and the breather --------------------------------------------------------
foreach ($name in 'ArrivalEffects', 'PoseArrival', 'DrawArrival', 'OwnBreath') {
    $body = [regex]::Match($form, "(?s)\b$name\([^\n]*\)\s*\{.*?\n        \}").Value
    if (-not $body) { throw "PrototypeWholeForm has no $name." }
    if ($body -match '\b(Fire|Mark|Strike)\(') { throw "$name must not spawn a shot: nothing hurts there." }
}
# However it is brought in it has somebody to fight (the engine bench, 2026-12-27: with no target it left at tick
# 72, before it had arrived), and its core is the one its ritual draws: the hand is raised empty.
$base = & $read "Content\NPCs\Bosses\PrototypeBoss.cs"
if ($base -notmatch '(?s)protected Player FindSummoner\(IEntitySource source\).*?NPC\.TargetClosest\(false\);.*?NPC\.target = summoner\.whoAmI;' -or $base -notmatch '(?s)public override void OnSpawn\(IEntitySource source\)\s*\{\s*FindSummoner\(source\);') { throw "Both Prototypes should find somebody to fight as they spawn." }
$core = & $read "Content\Items\Bosses\AwakenedSoulCore.cs"
if ($core -notmatch 'Item\.noUseGraphic = true;' -or $core -match 'Item\.UseSound') { throw "The Awakened Soul Core is raised unseen and in silence: the ritual draws it and sounds." }
if ($form -notmatch '(?s)bool OwnBreath\(int t\).*?if \(t >= QuietTicks \+ WakeTicks\)\s*\{\s*Boss\.Done\(\);') { throw "Its breather must end." }
if ($form -notmatch 'private int QuietTicks => ByPhase\((\d+), (\d+), (\d+)\);' -or [int]$Matches[3] -lt 90) { throw "Its breather lasts at least a second and a half in every phase." }

# --- 7. Who draws it, and who shows it -------------------------------------------------------
$old = & $read "tools\gen_bosses.ps1"
if ($old -match "@\{n='Prototype02'" -or $old -match 'Join-Path \$dir "Prototype02') { throw "tools/gen_bosses.ps1 must not draw Prototype-02: the old one would come back over the new." }
if (-not (Test-Path (Join-Path $repoRoot "tools\gen_prototype02.js"))) { throw "tools/gen_prototype02.js draws Prototype-02." }
$body = [System.Drawing.Image]::FromFile((Join-Path $bossDir "Prototype02.png"))
try { $high = $body.Height / 4 } finally { $body.Dispose() }
if ((& $read "Content\UI\BossScene.cs") -notmatch "Height = first \? 384 : $high,") { throw "The Codex's scene should know 02's sheet is $high px a frame." }

Write-Host "Prototype-02, the complete being: source smoke test passed."

$ErrorActionPreference = "Stop"

# Both Prototypes drew the vanilla GOLEM'S sprite, tinted, with the class Soul gem over the
# chest -- and BossHeadTexture pointed at that same gem, so the map marker and the boss bar
# showed a gem too. They now have their own body, their own icon and their own core glow.
#
# Three things can break here and none of them throws on its own:
#
#   1. A missing PNG. With the Texture override gone there is no fallback, so a boss whose
#      body or _Head_Boss icon is absent is a LOAD FAILURE.
#   2. The core reusing the body texture. DrawCore used to draw TextureAssets.Npc[Type],
#      which was fine when that was a gem and would stamp a second boss over the first now.
#   3. The two bosses ending up as the same image. They are a pre-Hardmode and a Hardmode
#      fight; if a player cannot tell them apart the progression stops reading.

Add-Type -AssemblyName System.Drawing

$repoRoot = Split-Path -Parent $PSScriptRoot
$bossDir = Join-Path $repoRoot "Content\NPCs\Bosses"

function Read-Bitmap($path) {
    $src = [System.Drawing.Image]::FromFile($path)
    try { return New-Object System.Drawing.Bitmap $src } finally { $src.Dispose() }
}

# What walks every pixel is compiled (2026-12-25: 01's sheets grew and the PowerShell loops took half a
# minute). It only counts; every rule and every message stays below.
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @"
using System; using System.Drawing; using System.Drawing.Imaging; using System.Runtime.InteropServices;
public static class BossPx {
    public static int[] Read(Bitmap b) {
        var d = b.LockBits(new Rectangle(0, 0, b.Width, b.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        var q = new int[b.Width * b.Height]; Marshal.Copy(d.Scan0, q, 0, q.Length); b.UnlockBits(d); return q;
    }
    static int A(int c) { return (c >> 24) & 255; }
    static double Lum(int c) { return 0.299 * ((c >> 16) & 255) + 0.587 * ((c >> 8) & 255) + 0.114 * (c & 255); }
    // minX, maxX, minY, maxY, mean luminance, peak
    public static double[] Measure(Bitmap b) {
        var q = Read(b); int w = b.Width, x0 = int.MaxValue, x1 = -1, y0 = int.MaxValue, y1 = -1, n = 0; double sum = 0, peak = 0;
        for (int i = 0; i < q.Length; i++) { if (A(q[i]) < 8) continue; int x = i % w, y = i / w; if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y; double l = Lum(q[i]); sum += l; n++; if (l > peak) peak = l; }
        return new double[] { x0, x1, y0, y1, sum / Math.Max(1, n), peak };
    }
    public static string Mask(Bitmap b) { var q = Read(b); var c = new char[q.Length]; for (int i = 0; i < q.Length; i++) c[i] = A(q[i]) >= 8 ? '#' : '.'; return new string(c); }
    // the first block that is not one colour, or null
    public static string NotDoubled(Bitmap b) {
        var q = Read(b); int w = b.Width;
        for (int y = 0; y + 1 < b.Height; y += 2) for (int x = 0; x + 1 < w; x += 2) {
            int a = q[y * w + x], r = q[y * w + x + 1], d = q[y * w + w + x], e = q[y * w + w + x + 1];
            if (A(a) == 0 && A(r) == 0 && A(d) == 0 && A(e) == 0) continue;
            if (a != r || a != d || a != e) return x + "," + y;
        }
        return null;
    }
    // over the art pixels: lit in the glow, drawn in the body, lit where the body is empty (its place, or -1),
    // pixels that differ from `other`, the body's luminance summed
    public static double[] Compare(Bitmap body, Bitmap glow, Bitmap other) {
        int[] b = Read(body), g = Read(glow), o = other == null ? null : Read(other); int w = body.Width; double lit = 0, drawn = 0, stray = -1, changed = 0, lum = 0;
        for (int y = 0; y < body.Height; y += 2) for (int x = 0; x < w; x += 2) {
            int i = y * w + x; if (A(b[i]) > 0) { drawn++; lum += Lum(b[i]); }
            if (A(g[i]) > 0) { lit++; if (A(b[i]) == 0 && stray < 0) stray = i; }
            if (o != null && o[i] != b[i]) changed++;
        }
        return new double[] { lit, drawn, stray, changed, lum };
    }
    // drawn in the first frame, and how much of it inside the box
    public static int[] Inside(Bitmap b, int fh, double x0, double y0, double bw, double bh) {
        var q = Read(b); int w = b.Width, drawn = 0, inside = 0;
        for (int y = 0; y < fh; y += 2) for (int x = 0; x < w; x += 2) if (A(q[y * w + x]) > 0) { drawn++; if (x >= x0 && x < x0 + bw && y >= y0 && y < y0 + bh) inside++; }
        return new int[] { drawn, inside };
    }
    public static int FramesApart(Bitmap b, int frames) {
        var q = Read(b); int w = b.Width, fh = b.Height / frames; var seen = new System.Collections.Generic.HashSet<string>();
        for (int f = 0; f < frames; f++) { var s = new System.Text.StringBuilder(); for (int y = f * fh; y < (f + 1) * fh; y += 2) for (int x = 0; x < w; x += 2) s.Append((char)(q[y * w + x] & 0xFFFF)).Append((char)((q[y * w + x] >> 16) & 0xFFFF)); seen.Add(s.ToString()); }
        return seen.Count;
    }
}
"@

# --- 1. Every file a Prototype needs exists ----------------------------------

$bosses = @("Prototype01", "Prototype02")
$required = @("PrototypeCore.png")

# Prototype-01 takes a form from whoever wakes it (D-070, 2026-12-18): each form brings its own body
# sheets ("<name>.png", "_Glow", "_Phase3", "_Phase3_Glow"), drawn by PreDraw from its SheetName,
# with the hitbox of the boss it belongs to. Every body sheet below is held to the same rules.
$bodies = @("Prototype01", "Prototype02", "Prototype01_Warrior", "Prototype01_Mage", "Prototype01_Ranger", "Prototype01_Summoner")
$hitboxOf = @{ Prototype01 = "Prototype01"; Prototype02 = "Prototype02"; Prototype01_Warrior = "Prototype01"; Prototype01_Mage = "Prototype01"; Prototype01_Ranger = "Prototype01"; Prototype01_Summoner = "Prototype01" }
$required += "Prototype01_Warrior.png"
$required += "Prototype01_Mage.png"
$required += "Prototype01_Ranger.png"
$required += "Prototype01_Summoner.png"

foreach ($boss in $bosses) {
    $required += "$boss.png"
    $required += "${boss}_Head_Boss.png"
}

# Since D-079 (2026-12-25) Prototype-01 is a SKELETON: each form's pieces lie on one sheet
# ("<name>Parts.png" and its _Glow) that PrototypeRig poses, and each form has its own head for the
# map and the boss bar. The body sheets are the same pieces put together at rest: the Codex shows them
# and they burn away as it dies. tools/gen_prototype.js draws all of it. PrototypeRigSourceSmokeTest
# holds the pieces to the skeleton. Prototype-02 is one too since D-097 (tools/gen_prototype02.js and
# PrototypeWholeSourceSmokeTest).
$forms01 = @("Prototype01", "Prototype01_Warrior", "Prototype01_Mage", "Prototype01_Ranger", "Prototype01_Summoner")
foreach ($form in $forms01) { $required += "${form}Parts.png"; $required += "${form}Parts_Glow.png"; if ($form -ne "Prototype01") { $required += "${form}_Head_Boss.png" } }

foreach ($file in $required) {
    if (-not (Test-Path (Join-Path $bossDir $file))) {
        throw "Missing $file -- the boss would fail to load or draw."
    }
}

# --- 2. No boss still borrows vanilla or the Soul gem ------------------------

$baseSrc = Get-Content -Raw (Join-Path $bossDir "PrototypeBoss.cs")

if ($baseSrc -match 'Texture\s*=>\s*"ETERNIA/Content/Items/Souls/') {
    throw "PrototypeBoss still points its Texture or BossHeadTexture at a class Soul icon."
}

if ($baseSrc -match 'TextureAssets\.Npc\[NPCID\.') {
    throw "PrototypeBoss still draws a vanilla NPC's sprite as its body."
}

# The core must load its own asset, not reuse the boss's own texture.
if ($baseSrc -notmatch 'PrototypeCore') {
    throw "DrawCore no longer loads PrototypeCore; if it reuses the body texture it stamps a second boss over the first."
}

# --- 3. The sprites are usable and tell the two bosses apart -----------------

$masks = @{}

foreach ($boss in $bodies) {
    $bmp = Read-Bitmap (Join-Path $bossDir "$boss.png")
    try {
        # Bigger than the old 92x112 hitbox but inside its canvas: art that touches the edge has
        # been cropped, and on a boss that shows as a limb sliced off mid-swing.
        $m = [BossPx]::Measure($bmp)
        $minX = [int]$m[0]; $maxX = [int]$m[1]; $minY = [int]$m[2]; $maxY = [int]$m[3]

        if ($minX -eq 0 -or $minY -eq 0 -or $maxX -eq $bmp.Width - 1 -or $maxY -eq $bmp.Height - 1) {
            throw "$boss.png touches its canvas edge; part of the boss has been cropped."
        }

        $w = $maxX - $minX + 1
        $h = $maxY - $minY + 1

        if ($w -lt 80 -or $h -lt 100) {
            throw "$boss.png is only ${w}x${h}; that is too small for a boss."
        }

        # --- the value structure, which is what makes them frightening -------
        #
        # A thing you are afraid of is a DARK mass with one hot light in it. The first
        # version of these sprites was mid-grey -- LIGHTER than the sky it floated
        # against -- and the only dark thing on screen was the core cavity, which is the
        # value structure of something harmless.
        #
        # This is asserted because it has already regressed silently once: darkening the
        # seed hexes did nothing (the ramp takes only hue and saturation from a seed), and
        # the render came back byte-identical while looking like the fix had landed.
        $mean = $m[4]; $peak = $m[5]

        # Terraria's daytime sky sits around 120-150. Above 90 the boss stops reading as a
        # silhouette against it.
        if ($mean -gt 90) {
            throw "$boss.png averages luminance $([int]$mean); over 90 it is lighter than the sky and reads as harmless."
        }

        # And the Soul has to be the brightest thing in the sprite by a long way.
        if ($peak -lt 180) {
            throw "$boss.png peaks at $([int]$peak); the core is not glowing brighter than its own plating."
        }

        $masks[$boss] = [BossPx]::Mask($bmp)
    } finally {
        $bmp.Dispose()
    }
}

if ($masks[$bosses[0]] -eq $masks[$bosses[1]]) {
    throw "Prototype01 and Prototype02 have the same silhouette; a pre-Hardmode and a Hardmode boss must not be one sprite."
}
foreach ($form in @("Prototype01_Warrior", "Prototype01_Mage", "Prototype01_Ranger", "Prototype01_Summoner")) {
    if ($masks[$form] -eq $masks["Prototype01"]) {
        throw "$form has 01's own silhouette; a form must look like another boss (D-070)."
    }
}
if ($masks["Prototype01_Mage"] -eq $masks["Prototype01_Warrior"]) {
    throw "The Mage and the Warrior share a silhouette; each form must look like another boss (D-070)."
}
foreach ($form in @("Prototype01_Warrior", "Prototype01_Mage")) {
    if ($masks["Prototype01_Ranger"] -eq $masks[$form]) { throw "The Ranger shares a silhouette with $form; each form must look like another boss (D-070)." }
}
foreach ($form in @("Prototype01_Warrior", "Prototype01_Mage", "Prototype01_Ranger")) {
    if ($masks["Prototype01_Summoner"] -eq $masks[$form]) { throw "The Summoner shares a silhouette with $form; each form must look like another boss (D-070)." }
}

# Five vessels, five heads: whoever wakes it sees at a glance, on the map, which one it is.
$headHashes = @{}
foreach ($form in $forms01) {
    $h = (Get-FileHash (Join-Path $bossDir "${form}_Head_Boss.png") -Algorithm MD5).Hash
    if ($headHashes.ContainsKey($h)) { throw "$form and $($headHashes[$h]) share a map head; each form has its own (tools/prototype/icons.js)." }
    $headHashes[$h] = $form
}

foreach ($boss in $bosses) {
    $a = (Get-FileHash (Join-Path $bossDir "${boss}_Head_Boss.png") -Algorithm MD5).Hash
    $b = (Get-FileHash (Join-Path $bossDir "$boss.png") -Algorithm MD5).Hash
    if ($a -eq $b) {
        throw "$boss ships its full body as its boss-bar icon; that icon is drawn at about 30px."
    }
}

# The bodies are four-frame idle sheets: four equal frames, one under another, at least as tall as
# they are wide (01's are 344x384 since it stands on its own legs, D-079), the frames not identical
# (it animates), and the boss declares, cycles and draws them.
foreach ($boss in $bodies) {
    $bmp = Read-Bitmap (Join-Path $bossDir "$boss.png")
    try {
        if ($bmp.Height % 4 -ne 0 -or $bmp.Height / 4 -lt $bmp.Width) { throw "$boss.png is $($bmp.Width)x$($bmp.Height); the body is a sheet of 4 frames stacked, each at least as tall as it is wide." }
        if ([BossPx]::FramesApart($bmp, 4) -lt 3) { throw "$boss.png: its frames are (nearly) identical; the idle does not animate." }
    } finally { $bmp.Dispose() }
}
if ($baseSrc -notmatch 'public const int Frames = 4;' -or $baseSrc -notmatch 'Main\.npcFrameCount\[Type\] = Frames;') { throw "PrototypeBoss must declare the 4-frame sheet (Main.npcFrameCount[Type] = Frames)." }
if ($baseSrc -notmatch 'public override void FindFrame\(int frameHeight\)' -or $baseSrc -notmatch 'NPC\.frame\.Y = \(NPC\.frame\.Y \+ frameHeight\) % \(frameHeight \* Frames\);') { throw "PrototypeBoss.FindFrame must cycle NPC.frame.Y through the sheet." }
if ($baseSrc -notmatch 'new Rectangle\(0, NPC\.frame\.Y, body\.Width, frameHeight\)') { throw "PrototypeBoss.PreDraw must draw the current frame (NPC.frame.Y), not always frame 0." }

# Terraria's pixel scale is 2x2 (decision-log, 2026-09-11); the bosses were the last big art
# drawn at 1x, a high-resolution render pasted on a low-resolution game. Bodies, icons and the
# core glow (whose alpha steps in rings) are all 2x2 blocks now (tools/gen_bosses.ps1).
foreach ($file in @("Prototype01.png", "Prototype02.png", "Prototype01_Head_Boss.png", "Prototype02_Head_Boss.png", "PrototypeCore.png",
                    "Prototype01Parts.png", "Prototype01_Phase3.png", "Prototype01_Link.png",
                    "Prototype01_Warrior.png", "Prototype01_Warrior_Phase3.png", "Prototype01_WarriorParts.png", "Prototype01_WarriorBlade.png", "Prototype01_Warrior_Head_Boss.png",
                    "Prototype01_Mage.png", "Prototype01_Mage_Phase3.png", "Prototype01_MageParts.png", "Prototype01_MageStaff.png", "Prototype01_MageTome.png", "Prototype01_Mage_Head_Boss.png",
                    "Prototype01_Ranger.png", "Prototype01_Ranger_Phase3.png", "Prototype01_RangerParts.png", "Prototype01_RangerBow.png", "Prototype01_Ranger_Head_Boss.png",
                    "Prototype01_Summoner.png", "Prototype01_Summoner_Phase3.png", "Prototype01_SummonerParts.png", "Prototype01_SummonerHandle.png", "Prototype01_SummonerHook.png", "Prototype01_Summoner_Head_Boss.png",
                    "..\..\Projectiles\Bosses\PrototypeCourtSword.png", "..\..\Projectiles\Bosses\PrototypePlantedArrow.png", "..\..\Projectiles\Bosses\PrototypeCageRib.png",
                    "..\..\Projectiles\Bosses\PrototypeBoneHound.png", "..\..\Projectiles\Bosses\PrototypeBoneWing.png", "..\..\Projectiles\Bosses\PrototypeBoneTotem.png")) {
    $bmp = Read-Bitmap (Join-Path $bossDir $file)
    try {
        if ($bmp.Width % 2 -ne 0 -or $bmp.Height % 2 -ne 0) { throw "$file is $($bmp.Width)x$($bmp.Height): not an even size, cannot be 2x2 blocks." }
        $odd = [BossPx]::NotDoubled($bmp)
        if ($odd) { throw "$file is not 2x2-pure at ($odd); boss art is drawn at Terraria's 2x2 scale." }
    } finally { $bmp.Dispose() }
}

$icon01 = (Get-FileHash (Join-Path $bossDir "Prototype01_Head_Boss.png") -Algorithm MD5).Hash
$icon02 = (Get-FileHash (Join-Path $bossDir "Prototype02_Head_Boss.png") -Algorithm MD5).Hash
if ($icon01 -eq $icon02) {
    throw "Both Prototypes ship the same boss-bar icon."
}

# The boss effects (2026-12-10, owner: "ponle los efectos como calamity"; D-055). Each body has a
# glow mask beside it (tools/gen_bosses.ps1 writes "<name>_Glow": its lights alone, frame for
# frame), and PreDraw adds it over the body with a bloom and along the afterimages. A glow sheet
# of another size would draw the wrong frame's lights on the body; a missing one is a load failure.
foreach ($boss in $bodies) {
    $glowPath = Join-Path $bossDir "${boss}_Glow.png"
    if (-not (Test-Path $glowPath)) { throw "$boss has no ${boss}_Glow.png; PreDraw requests it (run tools/gen_bosses.ps1)." }
    $body = Read-Bitmap (Join-Path $bossDir "$boss.png"); $glow = Read-Bitmap $glowPath
    try {
        if ($glow.Width -ne $body.Width -or $glow.Height -ne $body.Height) { throw "${boss}_Glow.png is $($glow.Width)x$($glow.Height) but the body is $($body.Width)x$($body.Height); the lights would land on the wrong frame." }
        $q = [BossPx]::Compare($body, $glow, $null); $lit = $q[0]; $total = $q[1]
        if ($q[2] -ge 0) { throw "${boss}_Glow.png lights a pixel at ($($q[2] % $body.Width),$([Math]::Floor($q[2] / $body.Width))) where the body is empty." }
        if ($lit -eq 0) { throw "${boss}_Glow.png is empty; the vessel has nothing to glow." }
        if ($lit -gt $total * 0.35) { throw "${boss}_Glow.png lights $lit of $total pixels; a glow mask is the lights, not the body." }
    } finally { $body.Dispose(); $glow.Dispose() }
}
# Phase 3 (2026-12-11): each boss has a second sheet, <name>_Phase3 and its _Glow, that PreDraw
# swaps in under 35% life -- 01 with its chains snapped, 02 with its gold cracked open. Same size
# and frames as the first (or the frame rectangle lands wrong), visibly different from it, still a
# dark mass with lights, and its glow mask kept to the lights.
foreach ($boss in $bodies) {
    $p3Path = Join-Path $bossDir "${boss}_Phase3.png"; $p3GlowPath = Join-Path $bossDir "${boss}_Phase3_Glow.png"
    if (-not (Test-Path $p3Path) -or -not (Test-Path $p3GlowPath)) { throw "$boss has no ${boss}_Phase3.png and _Phase3_Glow.png; PreDraw requests them in phase 3 (run tools/gen_bosses.ps1)." }
    $body = Read-Bitmap (Join-Path $bossDir "$boss.png"); $p3 = Read-Bitmap $p3Path; $p3Glow = Read-Bitmap $p3GlowPath
    try {
        if ($p3.Width -ne $body.Width -or $p3.Height -ne $body.Height -or $p3Glow.Width -ne $body.Width -or $p3Glow.Height -ne $body.Height) { throw "${boss}'s phase 3 sheets are not the size of its body sheet ($($body.Width)x$($body.Height))." }
        $q = [BossPx]::Compare($p3, $p3Glow, $body); $lit = $q[0]; $drawn = $q[1]; $changed = $q[3]; $lum = $q[4]
        if ($q[2] -ge 0) { throw "${boss}_Phase3_Glow.png lights a pixel at ($($q[2] % $p3.Width),$([Math]::Floor($q[2] / $p3.Width))) where the phase 3 body is empty." }
        if ($changed -lt $drawn * 0.03) { throw "${boss}_Phase3.png barely differs from $boss.png ($changed of $drawn pixels); phase 3 should read as broken at a glance." }
        if ($lum / [Math]::Max(1, $drawn) -gt 90) { throw "${boss}_Phase3.png is too bright on average ($([int]($lum / $drawn))); a boss is a dark mass with lights." }
        if ($lit -eq 0 -or $lit -gt $drawn * 0.35) { throw "${boss}_Phase3_Glow.png lights $lit of $drawn pixels; a glow mask is the lights, not the body." }
    } finally { $body.Dispose(); $p3.Dispose(); $p3Glow.Dispose() }
}
# The hitbox fits the body (2026-12-11): each boss's HitboxWidth x HitboxHeight, centred on the
# frame's centre (the point drawn on NPC.Center), must hold most of what is drawn -- the chains,
# hands, wing blades and the orb may stick out -- and be mostly body, not air.
foreach ($boss in $bodies) {
    $src = Get-Content -Raw (Join-Path $bossDir "$($hitboxOf[$boss]).cs")
    if ($src -notmatch 'HitboxWidth => (\d+);') { throw "$boss has no HitboxWidth." }; $bw = [int]$Matches[1]
    if ($src -notmatch 'HitboxHeight => (\d+);') { throw "$boss has no HitboxHeight." }; $bh = [int]$Matches[1]
    foreach ($sheet in @("$boss.png", "${boss}_Phase3.png")) {
        $bmp = Read-Bitmap (Join-Path $bossDir $sheet)
        try {
            $fh = $bmp.Height / 4; $x0 = $bmp.Width / 2 - $bw / 2; $y0 = $fh / 2 - $bh / 2
            $q = [BossPx]::Inside($bmp, $fh, $x0, $y0, $bw, $bh); $drawn = $q[0]; $inside = $q[1]
            if ($inside -lt $drawn * 0.75) { throw "$sheet keeps only $inside of $drawn drawn pixels inside its ${bw}x${bh} hitbox; whole parts of the body cannot be struck." }
            if ($inside -lt ($bw / 2) * ($bh / 2) * 0.40) { throw "$sheet fills less than 40% of its ${bw}x${bh} hitbox; shots that miss the body would hit." }
        } finally { $bmp.Dispose() }
    }
}

# The sheets go by SheetName: the boss's own name, or its form's sheet (D-070).
if ($baseSrc -notmatch 'protected string SheetName => Form\?\.Sheet \?\? Name;') {
    throw "PrototypeBoss must name its sheets after its form (SheetName => Form?.Sheet ?? Name)."
}
if ($baseSrc -notmatch '"ETERNIA/Content/NPCs/Bosses/" \+ SheetName \+ "_Phase3"' -or $baseSrc -notmatch '"ETERNIA/Content/NPCs/Bosses/" \+ SheetName \+ "_Phase3_Glow"' -or $baseSrc -notmatch 'BreakApart\(soul\);') {
    throw "PrototypeBoss should draw each boss's phase 3 sheet and break it apart as phase 3 begins."
}

if ($baseSrc -notmatch 'NPCID\.Sets\.TrailingMode\[Type\] = 3;' -or $baseSrc -notmatch 'NPCID\.Sets\.TrailCacheLength\[Type\] = TrailLength;') { throw "PrototypeBoss must keep its trail (TrailingMode 3) for the afterimages." }
foreach ($call in @('DrawAfterimages\(spriteBatch', 'DrawGlow\(spriteBatch', '"ETERNIA/Content/NPCs/Bosses/" \+ SheetName \+ "_Glow"', 'SoulFx\(\);')) {
    if ($baseSrc -notmatch $call) { throw "PrototypeBoss lost a boss effect: $call" }
}

# What the forms hold (D-070; the arms are pieces of the skeleton since D-079): the Warrior's
# greatsword, the Mage's staff and tome, the Ranger's bow, the Summoner's whip handle (its chain tied
# at the handle's end, HandleOut) and the hook at the whip's end -- drawn by the game, turned from a pivot on the MIDDLE row of each frame (a vertical flip
# when it faces left must keep the pivot in place), a glow sheet the same size, and long enough to
# hold the lengths the code turns them by. The weapons have two frames (as it starts /
# phase 3); the tome has six (open, a page lifting, a page turning; then the same burnt in phase 3).
$warriorSrc = Get-Content -Raw (Join-Path $bossDir "PrototypeWarriorForm.cs")
$mageSrc = Get-Content -Raw (Join-Path $bossDir "PrototypeMageForm.cs")
$rangerSrc = Get-Content -Raw (Join-Path $bossDir "PrototypeRangerForm.cs")
$summonerSrc = Get-Content -Raw (Join-Path $bossDir "PrototypeSummonerForm.cs")
foreach ($piece in @(@{ n = "Prototype01_WarriorBlade"; src = $warriorSrc; frames = 2; pivot = 'BladePivot = new Vector2\((\d+)f, (\d+)f\)'; reach = 'GripToTip = (\d+)f' },
                     @{ n = "Prototype01_MageStaff"; src = $mageSrc; frames = 2; pivot = 'StaffPivot = new Vector2\((\d+)f, (\d+)f\)'; reach = 'OrbAt = (\d+)f' },
                     @{ n = "Prototype01_MageTome"; src = $mageSrc; frames = 6; pivot = 'TomePivot = new Vector2\((\d+)f, (\d+)f\)'; reach = $null },
                     @{ n = "Prototype01_RangerBow"; src = $rangerSrc; frames = 2; pivot = 'BowPivot = new Vector2\((\d+)f, (\d+)f\)'; reach = $null },
                     @{ n = "Prototype01_SummonerHandle"; src = $summonerSrc; frames = 2; pivot = 'HandlePivot = new Vector2\((\d+)f, (\d+)f\)'; reach = 'HandleOut = (\d+)f' },
                     @{ n = "Prototype01_SummonerHook"; src = $summonerSrc; frames = 2; pivot = 'HookPivot = new Vector2\((\d+)f, (\d+)f\)'; reach = $null })) {
    $path = Join-Path $bossDir "$($piece.n).png"; $glowPath = Join-Path $bossDir "$($piece.n)_Glow.png"
    if (-not (Test-Path $path) -or -not (Test-Path $glowPath)) { throw "Missing $($piece.n).png or its _Glow; its form draws them (run node tools/gen_prototype.js)." }
    if ($piece.src -notmatch $piece.pivot) { throw "Its form lost the pivot of $($piece.n)." }; $px = [int]$Matches[1]; $py = [int]$Matches[2]
    $bmp = Read-Bitmap $path; $glow = Read-Bitmap $glowPath
    try {
        if ($glow.Width -ne $bmp.Width -or $glow.Height -ne $bmp.Height) { throw "$($piece.n)_Glow.png is not the size of $($piece.n).png." }
        if ($bmp.Height % $piece.frames -ne 0) { throw "$($piece.n).png is $($bmp.Height) px tall: that does not split into $($piece.frames) frames." }
        $fh = $bmp.Height / $piece.frames
        if ($py * 2 -ne $fh) { throw "$($piece.n): its pivot row $py is not the middle of its $fh px frame; flipped, it would jump." }
        if ($px -gt $bmp.Width) { throw "$($piece.n): its pivot column $px is off its $($bmp.Width) px frame." }
        if (-not $piece.reach) { continue }
        if ($piece.src -notmatch $piece.reach) { throw "Its form lost the length of $($piece.n)." }; $len = [int]$Matches[1]
        if ($px + $len -gt $bmp.Width) { throw "$($piece.n) is $($bmp.Width) px long but the code reaches $($px + $len) px along it." }
        # Within 3 art px of its end: a point tapers to nothing.
        $tipCol = [Math]::Min($bmp.Width - 1, $px + $len - 6)
        $solid = $false; for ($y = 0; $y -lt $fh; $y++) { if ($bmp.GetPixel($tipCol, $y).A -gt 0) { $solid = $true } }
        if (-not $solid) { throw "$($piece.n) is empty where the code puts its end ($tipCol px); what you see would not be what hits." }
    } finally { $bmp.Dispose(); $glow.Dispose() }
}
# The Summoner's creatures (PrototypeBoneHound, PrototypeBoneWing, PrototypeBoneTotem) live beside
# their classes in Projectiles/Bosses, drawn by tools/gen_bosses.ps1 like the pieces: 8 frames (4,
# and the same 4 burning in phase 3), a glow sheet the same size, every frame drawn.
$projBossDir = Join-Path $repoRoot "Content\Projectiles\Bosses"
foreach ($creature in @("PrototypeBoneHound", "PrototypeBoneWing", "PrototypeBoneTotem")) {
    $path = Join-Path $projBossDir "$creature.png"; $glowPath = Join-Path $projBossDir "${creature}_Glow.png"
    if (-not (Test-Path $path) -or -not (Test-Path $glowPath)) { throw "Missing $creature.png or its _Glow; the Summoner's creature draws them (run tools/gen_bosses.ps1)." }
    $bmp = Read-Bitmap $path; $glow = Read-Bitmap $glowPath
    try {
        if ($glow.Width -ne $bmp.Width -or $glow.Height -ne $bmp.Height) { throw "${creature}_Glow.png is not the size of $creature.png." }
        if ($bmp.Height % 8 -ne 0) { throw "$creature.png is $($bmp.Height) px tall: that does not split into 8 frames." }
        $fh = $bmp.Height / 8
        for ($f = 0; $f -lt 8; $f++) {
            $drawn = $false
            for ($y = $f * $fh; $y -lt ($f + 1) * $fh -and -not $drawn; $y += 2) { for ($x = 0; $x -lt $bmp.Width; $x += 2) { if ($bmp.GetPixel($x, $y).A -gt 0) { $drawn = $true; break } } }
            if (-not $drawn) { throw "$creature.png: frame $f is empty." }
        }
    } finally { $bmp.Dispose(); $glow.Dispose() }
}

# The Ranger's bow lies ACROSS its arm and the game ties its string at the two tips, TipBack px
# behind the grip and TipOut px out to either side (PrototypeRangerForm.Bowstring): both tips must
# be inside the frame and drawn (within 3 art px), or the string would hang from thin air.
if ($rangerSrc -notmatch 'BowPivot = new Vector2\((\d+)f, (\d+)f\)') { throw "The Ranger lost its bow's pivot." }; $gx = [int]$Matches[1]; $gy = [int]$Matches[2]
if ($rangerSrc -notmatch 'TipBack = (\d+)f;') { throw "The Ranger lost TipBack." }; $back = [int]$Matches[1]
if ($rangerSrc -notmatch 'TipOut = (\d+)f;') { throw "The Ranger lost TipOut." }; $out = [int]$Matches[1]
$bmp = Read-Bitmap (Join-Path $bossDir "Prototype01_RangerBow.png")
try {
    $fh = $bmp.Height / 2
    foreach ($ty in @(($gy - $out), ($gy + $out))) {
        $tx = $gx - $back
        if ($tx -lt 0 -or $ty -lt 0 -or $ty -ge $fh) { throw "The Ranger's bow tip ($tx,$ty) is off its $($bmp.Width)x$fh frame." }
        $hit = $false
        for ($y = [Math]::Max(0, $ty - 6); $y -le [Math]::Min($fh - 1, $ty + 6); $y++) { for ($x = [Math]::Max(0, $tx - 6); $x -le [Math]::Min($bmp.Width - 1, $tx + 6); $x++) { if ($bmp.GetPixel($x, $y).A -gt 0) { $hit = $true } } }
        if (-not $hit) { throw "The Ranger's bow has no tip where its string is tied ($tx,$ty)." }
    }
} finally { $bmp.Dispose() }

Write-Host "Boss sprite source smoke test passed (6 bodies with their phase 3 sheets and glow masks, 5 sheets of pieces, the Warrior's blade, the Mage's staff and tome, the Ranger's bow (its string's ends on its tips), the Summoner's handle, hook and 3 creatures, 6 icons, 1 core; no vanilla borrowing, distinct silhouettes, afterimages and glow)."

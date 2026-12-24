$ErrorActionPreference = "Stop"

# EVERY FIST FIGHTS ITS OWN WAY AND LOOKS IT (D-077 and D-078, 2026-12-24). The owner: "quiero que cada
# arma no se sienta otra arma de la subclase si no que se sienta una identidad por arma", and then "te
# falta mejorar los sprites tmb". Thirteen fists, thirteen ways:
#
#   Padded Fists           eight limbs: fist, elbow, flying knee, by the distance
#   Iron Knuckles          one punch: hold, stand still, breathe up to three times, let go
#   Prospector's Gauntlets coins in the air (WeaponMovesSourceSmokeTest, one of the first seven)
#   Thornfist Gauntlets    leaps on the foe and climbs it
#   Molten Knuckles        a rain of blows, and its heat in one uppercut
#   Bloodfeast Gauntlets   grabs a foe, chews on it and throws it; a boss gets bitten
#   Training Gauntlet      boxing: the hook, the slip, the counter
#   Mythril Brawlers       punches the ground: a row of ice
#   Hallowed Knuckles      the exact flash: a click in the instant the fist glints
#   Nightfall Gauntlets    a shadow behind the foe repeats every punch
#   Plaguebringer Fists    five points, touched one by one, and they burst
#   Luminite Knuckles      one hand pulls, the other pushes: the two collide
#   Eternal Fury           Fury grows arms, up to three pairs
#
# Here: that no fist shares its move, that the new gesture is paid for in time (what any hand can do on
# every use is worth no more than 1.3 of plain punches; what has to be timed, no more than 1.6), what
# makes each one work in multiplayer, and the sheet each hand wears.

Add-Type -AssemblyName System.Drawing
$repoRoot = Split-Path -Parent $PSScriptRoot
$fistDir = Join-Path $repoRoot "Content\Items\Weapons\Fighter"
$moveDir = Join-Path $repoRoot "Content\Projectiles\Fighter\Moves"
function Src($rel) { $p = Join-Path $repoRoot $rel; if (-not (Test-Path $p)) { throw "Missing $rel" }; return Get-Content -Raw $p }
function Num($src, $name) {
    $m = [regex]::Match($src, "const (?:float|int|uint) $name = ([0-9.]+)f?;")
    if (-not $m.Success) { throw "No constant $name." }
    return [double]$m.Groups[1].Value
}
function Use($src) { return [double][regex]::Match($src, 'Item\.useTime = (\d+);').Groups[1].Value }
function Pins($src, $file, $pins) { foreach ($k in $pins.Keys) { if (-not $src.Contains($k)) { throw "$file lost '$k': $($pins[$k])" } } }

# --- 1. A move is one fist's, and it knows whose ------------------------------------------------------
$wearer = @{}
foreach ($f in Get-ChildItem $fistDir -Filter *.cs) {
    foreach ($m in [regex]::Matches((Get-Content -Raw $f.FullName), 'FistMove\.Spawn<(\w+)>')) {
        $move = $m.Groups[1].Value
        if ($wearer.ContainsKey($move) -and $wearer[$move] -ne $f.BaseName) { throw "$($f.BaseName) and $($wearer[$move]) share the move $move." }
        $wearer[$move] = $f.BaseName
    }
}
foreach ($f in Get-ChildItem $moveDir -Filter *.cs) {
    $c = Get-Content -Raw $f.FullName
    if (-not $wearer.ContainsKey($f.BaseName)) { throw "The move $($f.BaseName) belongs to no fist." }
    if ($c -notmatch "class $($f.BaseName) : FistMove\b") { throw "$($f.BaseName) must be a FistMove: its blow lands like a punch (Combo, gates, the fist's signature)." }
    if ($c -notmatch "Wields\(Item item\) => item\.ModItem is $($wearer[$f.BaseName]);") { throw "$($f.BaseName) must end when the player puts the $($wearer[$f.BaseName]) away." }
    # A cursor is only ever its owner's (D-038): FollowAim asks, and whoever reads it by hand must too.
    if ($c -match 'Main\.MouseWorld' -and $c -notmatch 'Projectile\.owner == Main\.myPlayer') { throw "$($f.BaseName) reads the cursor without asking whose move it is (D-038)." }
}

# --- 2. What each one is worth, in plain punches of the same time -------------------------------------
$worth = [ordered]@{}
$s = Src "Content\Items\Weapons\Fighter\PaddedFists.cs"
$worth['PaddedFists'] = (1 + (Num $s 'ElbowDamage') + (Num $s 'KneeDamage')) / 3
$s = Src "Content\Items\Weapons\Fighter\IronKnuckles.cs"
if ($s -notmatch 'DamageOf\(int breaths\) => 1f \+ BreathDamage \* breaths;') { throw "Iron Knuckles: a breath is worth BreathDamage punches." }
$worth['IronKnuckles'] = (1 + (Num $s 'BreathDamage') * (Num $s 'Breaths')) / (1 + (Num $s 'Breaths'))
$s = Src "Content\Items\Weapons\Fighter\ThornfistGauntlets.cs"
$climb = Num $s 'ClimbTicks'
$worth['ThornfistGauntlets'] = ([Math]::Floor($climb / (Num $s 'TearEvery')) * (Num $s 'TearShare') + (Num $s 'KickDamage')) / ((($climb + (Num $s 'KickTicks'))) / (Use $s))
$s = Src "Content\Items\Weapons\Fighter\MoltenKnuckles.cs"
$heat = Num $s 'MostHeat'
$m = [regex]::Match($s, 'UpperDamage\(int heat\) => ([0-9.]+)f \+ ([0-9.]+)f \* heat;')
$worth['MoltenKnuckles'] = ($heat * (Num $s 'BlowDamage') + [double]$m.Groups[1].Value + [double]$m.Groups[2].Value * $heat) / ($heat * (Num $s 'BlowTime') + (Num $s 'UpperTicks') / (Use $s))
$s = Src "Content\Items\Weapons\Fighter\BloodfeastGauntlets.cs"
$worth['BloodfeastGauntlets'] = [Math]::Floor((Num $s 'BiteTicks') / (Num $s 'MouthfulTicks')) * (Num $s 'MouthfulDamage') / ((Num $s 'BiteTicks') / (Use $s))
$s = Src "Content\Items\Weapons\Fighter\MythrilBrawlers.cs"
$worth['MythrilBrawlers'] = (Num $s 'RowDamage') / ((Num $s 'RowTicks') / (Use $s))
$s = Src "Content\Items\Weapons\Fighter\NightfallGauntlets.cs"
$worth['NightfallGauntlets'] = 1 + (Num $s 'ShadowShare')
$s = Src "Content\Items\Weapons\Fighter\PlaguebringerFists.cs"
$worth['PlaguebringerFists'] = (5 * (Num $s 'TouchDamage') + (Num $s 'BurstDamage')) / (4 / (Num $s 'TouchSpeed') + 1 / (Num $s 'BreathSpeed'))
$s = Src "Content\Items\Weapons\Fighter\LuminiteKnuckles.cs"
$worth['LuminiteKnuckles'] = 1 + (Num $s 'CrashDamage') / ((Num $s 'CrashRest') / (Use $s))
$s = Src "Content\Items\Weapons\Fighter\EternalFury.cs"
$worth['EternalFury'] = 1 + 3 * (Num $s 'ArmsShare')
foreach ($n in $worth.Keys) {
    if ($worth[$n] -gt 1.3 -or $worth[$n] -lt 0.9) { throw ("{0}'s gesture deals {1:0.00}x its plain punches (0.90 to 1.30)." -f $n, $worth[$n]) }
}
# The two that are timed: the boxer who dodged a blow, and the flash in its instant.
$s = Src "Content\Items\Weapons\Fighter\TrainingGauntlet.cs"
$turn = ((Num $s 'SlipTicks') + (Use $s)) / (Use $s)
$answer = (Num $s 'AnswerDamage') / $turn
$empty = (Num $s 'CounterDamage') / $turn
if ($empty -ge 1) { throw ("Slipping at nothing deals {0:0.00}x punching: it must cost." -f $empty) }
if ($answer -gt 1.6 -or $answer -lt 1.2) { throw ("The counter to a dodged blow deals {0:0.00}x punching (1.20 to 1.60)." -f $answer) }
$s = Src "Content\Items\Weapons\Fighter\HallowedKnuckles.cs"
$m = [regex]::Match($s, 'FlashDamage\(int chain\) => ([0-9.]+)f \+ ([0-9.]+)f \* chain;')
# (a flash cannot come sooner than the glint, GlintAfter ticks after the last blow landed, and a hand
# answers some three ticks into it)
$flash = ([double]$m.Groups[1].Value + [double]$m.Groups[2].Value * (Num $s 'MostChain')) / (((Num $s 'GlintAfter') + 3) / (Use $s))
if ($flash -gt 1.6 -or $flash -lt 1.2) { throw ("The exact flash, chained, deals {0:0.00}x punching (1.20 to 1.60)." -f $flash) }

# --- 3. Multiplayer: who decides ------------------------------------------------------------------------
Pins (Src "Content\Projectiles\Held\FistMove.cs") 'FistMove' @{
    'writer.Write((short)Foe);' = 'whoever it holds reaches every client.'
    'if (Projectile.owner != Main.myPlayer || Main.GameUpdateCount % every != 0)' = "the aim is its owner's to change."
    'Main.GameUpdateCount - posed[player.whoAmI] <= 1' = 'the pose ends by itself, also when the count starts again in another world.'
}
Pins (Src "Content\NPCs\GrippedNPC.cs") 'GrippedNPC' @{
    'CanHitPlayer(NPC npc, Player target, ref int cooldownSlot) => !Held;' = 'a held foe hurts nobody.'
    '!npc.boss && npc.realLife < 0' = 'no boss and no piece of a longer foe is picked up.'
    '!npc.GetGlobalNPC<GrippedNPC>().Held' = "nobody takes a foe out of another player's hands."
}
$grip = Src "Content\Projectiles\Fighter\Moves\BeastGrip.cs"
if ($grip -notmatch 'Main\.netMode == NetmodeID\.Server && Age % 6 == 0\)\s*\{\s*foe\.netUpdate = true;') { throw "The server says where the held foe is (D-037)." }
if ((Src "Content\Projectiles\Fighter\ThrownBody.cs") -notmatch 'Main\.netMode != NetmodeID\.MultiplayerClient[^{]*\{\s*body\.velocity = Projectile\.velocity;\s*body\.netUpdate = true;') { throw "The server moves the thrown foe (D-037)." }

# A projectile drawn behind or before the players only is if it is hidden from the ordinary pass.
foreach ($f in Get-ChildItem (Join-Path $repoRoot "Content\Projectiles\Fighter") -Recurse -Filter *.cs) {
    $c = Get-Content -Raw $f.FullName
    if ($c -match 'override void DrawBehind' -and $c -notmatch 'Projectile\.hide = true;') { throw "$($f.BaseName) overrides DrawBehind and is not hidden: it would never be called." }
}

# --- 4. The hand each one wears (D-078) -----------------------------------------------------------------
$design = Src "tools\weapons\Fists.js"
if (-not $design.Contains('_Worn')) { throw "tools\weapons\Fists.js draws the worn hands (D-078)." }
$iface = Src "Content\Items\IFistWeapon.cs"
$table = Src "Content\Systems\WeaponAnimationSystem.cs"
if ($iface -notmatch 'string WornTexture => this is ModItem \w+ \? \w+\.Texture \+ "_Worn" : null;') { throw "IFistWeapon.WornTexture is the item's own _Worn sheet." }
$seen = @{}
$fists = @(Get-ChildItem $fistDir -Filter *.cs | Where-Object { $_.Name -ne 'FistEffects.cs' })
foreach ($f in $fists) {
    $ticks = [regex]::Match($design, "path: `"Content/Items/Weapons/Fighter/$($f.BaseName)`", ticks: (\d+)").Groups[1].Value
    if (-not $ticks -or $table -notmatch "\(`"$($f.BaseName)`", 4, $ticks\)") { throw "$($f.BaseName) is drawn at '$ticks' ticks a frame in Fists.js and not in WeaponAnimationSystem." }
    foreach ($suffix in '_Worn', '_Worn_Glow') {
        $png = Join-Path $fistDir "$($f.BaseName)$suffix.png"
        if (-not (Test-Path $png)) { throw "$($f.BaseName) has no $suffix sheet: run node tools\gen_weapons.js --only Fists." }
        $bmp = New-Object System.Drawing.Bitmap $png
        try {
            if ($bmp.Width -ne 34 -or $bmp.Height -ne 128) { throw "$($f.BaseName)$suffix must be four frames of 34 x 32 (34 x 128 in all; WornFist holds it by the wrist): it is $($bmp.Width) x $($bmp.Height)." }
            if ($suffix -eq '_Worn') {
                $key = New-Object System.Text.StringBuilder
                for ($y = 0; $y -lt 32; $y += 2) { for ($x = 0; $x -lt 34; $x += 2) { [void]$key.Append([int]($bmp.GetPixel($x, $y).A -gt 0)) } }
                $shape = $key.ToString()
                if ($seen.ContainsKey($shape)) { throw "$($f.BaseName) and $($seen[$shape]) wear the same shape: each fist is a different hand." }
                $seen[$shape] = $f.BaseName
            }
        } finally { $bmp.Dispose() }
    }
}

# --- 5. A number the tooltip promises comes from the code (D-040) ----------------------------------------
$hjson = Src "en-US.hjson"
foreach ($f in $fists) {
    $formats = (Get-Content -Raw $f.FullName) -match 'Tooltip => base\.Tooltip\.WithFormatArgs\('
    $block = [regex]::Match($hjson, "(?s)\t\t\t$($f.BaseName)`: \{(.*?)\n\t\t\t\}").Groups[1].Value
    if ($formats -ne ($block -match '\{0\}')) { throw "$($f.BaseName): its tooltip and its code disagree about a number ({0})." }
}

Write-Host ("Fist moves source smoke test passed ({0} moves; worth {1}; counter {2:0.00}, flash {3:0.00})." -f $wearer.Count, (($worth.Keys | ForEach-Object { "{0} {1:0.00}" -f $_, $worth[$_] }) -join ', '), $answer, $flash)

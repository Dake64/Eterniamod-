$ErrorActionPreference = "Stop"

# SWORD DPS (2026-09-24). A player's feedback in #suggestions: "the weapons are overtuned. They
# have much higher dps than similar weapons of their tier/progression and many of the early-game
# swords have large and/or rapid-fire projectiles." Owner: "haz lo primero del feedback". It was
# true: every bleed sword threw its slash on EVERY swing (70% before the Wall, 100% after), the fast
# blades swung four times a second, Quicksilver Fang threw two full slashes a swing and the
# Soulforged blades a full-damage crescent -- from 1.7x to 3.5x the DPS of a vanilla sword of the
# same tier. The per-hit caps (SwordsmanHardmodeArsenal) never saw it: the excess was speed.
#
# The rule now: a sword's damage per second -- the blade, plus its slash at the cadence
# SlashCadencePlayer allows (one volley per 30 ticks), at its share (70% before hardmode, 100%
# after; a pattern's extra pieces counted) -- is at most 1.7x a vanilla sword of its tier. The RPG
# growth (levels, stats, the tree) goes on top of that, so the weapon alone must not carry it.
# Reference DPS = the vanilla sword's damage x 60 / its use time (Terraria 1.4.4), approximate.

$repoRoot = Split-Path -Parent $PSScriptRoot
$weapons = Join-Path $repoRoot "Content\Items\Weapons"
$cadenceTicks = 30
$limit = 1.7

$cadence = Get-Content -Raw (Join-Path $repoRoot "Content\Players\SlashCadencePlayer.cs")
if ($cadence -notmatch "public const int CooldownTicks = $cadenceTicks;") { throw "SlashCadencePlayer.CooldownTicks is the $cadenceTicks this rule is measured with." }
$global = Get-Content -Raw (Join-Path $repoRoot "Content\Globals\EterniaGlobalItem.cs")
if ($global -notmatch '(?s)public override bool CanShoot\(Item item, Player player\).*?GetModPlayer<SlashCadencePlayer>\(\)\.TryFire\(\)') { throw "Every bleed sword's slash waits for SlashCadencePlayer (EterniaGlobalItem.CanShoot)." }
foreach ($blade in @('SoulforgedSabre', 'SoulforgedGreatsaber')) {
    $c = Get-Content -Raw (Join-Path $weapons "Boss\$blade.cs")
    if ($c -notmatch 'public override bool CanShoot\(Player player\)\s*\{\s*return player\.GetModPlayer<SlashCadencePlayer>\(\)\.TryFire\(\);') { throw "$blade's crescent waits for SlashCadencePlayer like every sword's slash." }
}
if ($global -notmatch 'slash, Math\.Max\(1, \(int\)\(damage \* 0\.6f\)\), knockback, player\.whoAmI\);') { throw "Quicksilver Fang's two fangs carry 60% each (the Cross pattern)." }

# Slash share: 0.7 before the Wall, 1.0 after (the Soulforged crescent is always 1.0). Pattern: the
# pieces of one volley -- Ripping 1 + 0.35 + 0.35, Echo 1 + 0.5, Cross 0.6 + 0.6.
$line = @(
    @{ File = 'Warrior\TrainingBlade';        Ref = 22;  Vs = 'Copper Broadsword';        Share = 0.7; Pattern = 1.0 },
    @{ File = 'Warrior\SerratedIronBlade';    Ref = 30;  Vs = 'Iron Broadsword';          Share = 0.7; Pattern = 1.7 },
    @{ File = 'Warrior\SilverlightRapier';    Ref = 33;  Vs = 'Silver/Tungsten Broadsword'; Share = 0.7; Pattern = 1.0 },
    @{ File = 'Warrior\HuntersWarblade';      Ref = 43;  Vs = 'Gold/Platinum Broadsword'; Share = 0.7; Pattern = 1.0 },
    @{ File = 'Warrior\DreadReaver';          Ref = 45;  Vs = 'the Eye of Cthulhu stage'; Share = 0.7; Pattern = 1.0 },
    @{ File = 'Warrior\CorruptorsRipper';     Ref = 52;  Vs = "Light's Bane / Blood Butcherer"; Share = 0.7; Pattern = 1.0 },
    @{ File = 'Warrior\Thornrender';          Ref = 65;  Vs = 'Blade of Grass / Bee Keeper'; Share = 0.7; Pattern = 1.0 },
    @{ File = 'Warrior\BonewardenSabre';      Ref = 67;  Vs = 'Muramasa';                 Share = 0.7; Pattern = 1.0 },
    @{ File = 'Warrior\ReveniteCleaver';      Ref = 64;  Vs = 'the hellstone stage';      Share = 0.7; Pattern = 1.0 },
    @{ File = 'Warrior\MoltenGutripper';      Ref = 64;  Vs = 'Fiery Greatsword';         Share = 0.7; Pattern = 1.0 },
    @{ File = 'Boss\SoulforgedSabre';         Ref = 93;  Vs = "Night's Edge";             Share = 1.0; Pattern = 1.0 },
    @{ File = 'Promotion\BloodletterBlade';   Ref = 100; Vs = 'Cobalt/Palladium Sword';   Share = 1.0; Pattern = 1.5 },
    @{ File = 'Warrior\QuicksilverFang';      Ref = 110; Vs = 'Mythril/Orichalcum Sword'; Share = 1.0; Pattern = 1.2 },
    @{ File = 'Warrior\SanguineCleaver';      Ref = 125; Vs = 'Adamantite/Titanium Sword'; Share = 1.0; Pattern = 1.0 },
    @{ File = 'Warrior\HallowedBloodletter';  Ref = 216; Vs = 'Excalibur';                Share = 1.0; Pattern = 1.0 },
    @{ File = 'Warrior\NullsteelReaver';      Ref = 216; Vs = 'Excalibur';                Share = 1.0; Pattern = 1.0 },
    @{ File = 'Boss\SoulforgedGreatsaber';    Ref = 216; Vs = 'Excalibur';                Share = 1.0; Pattern = 1.0 },
    @{ File = 'Warrior\Exsanguinator';        Ref = 857; Vs = 'Meowmere (200 / 14, from tModLoader.dll)'; Share = 1.0; Pattern = 1.0 }
)

# SWORDS SWUNG BY HAND (D-069, 2026-12-16; the rule grew, it did not loosen). A sword that is
# IHeldSwing swings a COMBO (ComboLength, 3 unless it says otherwise): plain swings, then a FINISHER
# that hits FinisherDamage times as hard, lasts FinisherTime times as long and adds FinisherExtra of
# the blade's damage with its own strike (the Molten Gutripper's fissure: two eruptions of 25%).
# Its blade DPS is damage x (swings - 1 + FinisherDamage + FinisherExtra) over (swings - 1 +
# FinisherTime) use times; its slash still waits for the cadence (the CanShoot pin above: the swing
# starts with the USE, HeldWeaponGlobalItem.UseAnimation -> HeldSwingPlayer.PostItemCheck, never
# with the shot) and is counted as before, at the swings per second the combo gives.
$heldGlobal = Get-Content -Raw (Join-Path $repoRoot "Content\Globals\HeldWeaponGlobalItem.cs")
$heldPlayer = Get-Content -Raw (Join-Path $repoRoot "Content\Players\HeldSwingPlayer.cs")
if ($heldGlobal -notmatch '(?s)override void UseAnimation\(Item item, Player player\).*?IHeldSwing.*?\.Queue\(\)' -or
    $heldPlayer -notmatch '(?s)override void PostItemCheck\(\).*?HeldSwing\.Spawn\(') { throw "A held sword swings on every use (UseAnimation queues, PostItemCheck spawns), whatever its slash does." }
if ($global -match 'IHeldSwing') { throw "The thrown slash must not know about the held swing (EterniaGlobalItem stays as it was)." }
function HeldNumber($src, $name, $file) {
    $m = [regex]::Match($src, "$name\s*(=>|=)\s*([0-9.]+)f?;")
    if (-not $m.Success) { throw "$file is IHeldSwing but names no $name." }
    return [double]$m.Groups[2].Value
}

# SWORDS WITH MOVES OF THEIR OWN (D-077, 2026-12-23): IHeldMoves swords have no combo, so each of their
# moves is counted with ITS numbers -- a share of the damage over a share of the use time, in the whole
# ticks the game rounds a use down to -- and the BEST way to use the sword must stay under the cap. The
# thrown slash is added only where that move throws it.
function Ticks($useTime, $share) { return [Math]::Max(1, [Math]::Floor($useTime * $share + 0.0001)) }
function Slash($damage, $swings, $w) { return $damage * [Math]::Min($swings, 60.0 / $cadenceTicks) * $w.Share * $w.Pattern }
$moves = @{
    # Three blades: the dagger and the spear throw nothing, the sword throws the two fangs.
    'Warrior\QuicksilverFang' = {
        param($c, $damage, $useTime, $w)
        if ($c -notmatch 'CanShoot\(Player player\) => shape == Sword;') { throw "Only the Quicksilver Fang's sword shape throws its fangs." }
        foreach ($s in 'Dagger', 'Sword', 'Spear') {
            $t = Ticks $useTime (HeldNumber $c "$($s)Time" $w.File)
            $d = $damage * (HeldNumber $c "$($s)Damage" $w.File) * 60.0 / $t
            if ($s -eq 'Sword') { $d += Slash $damage (60.0 / $t) $w }
            $d
        }
    }
    # The crack, or the spine held stretched; neither throws a slash.
    'Warrior\BonewardenSabre' = {
        param($c, $damage, $useTime, $w)
        if ($c -notmatch 'CanShoot\(Player player\) => false;') { throw "The Bonewarden Sabre throws no slash: its reach is its own." }
        $damage * (HeldNumber $c 'LashDamage' $w.File) * 60.0 / (Ticks $useTime (HeldNumber $c 'LashTime' $w.File))
        $damage * (HeldNumber $c 'HoldDamage' $w.File) * 60.0 / (HeldNumber $c 'HoldTicks' $w.File)
    }
    # Thrusting alone, or the whole round: a barrel drawn and put back. Spending must beat holding (D-018),
    # by a little: the right click is the point of the weapon, not a second weapon.
    'Warrior\Exsanguinator' = {
        param($c, $damage, $useTime, $w)
        if ($c -notmatch 'CanShoot\(Player player\) => player\.altFunctionUse != 2;') { throw "The Exsanguinator's injection throws no slash." }
        $thirds = HeldNumber $c 'BarrelThirds' $w.File
        $td = HeldNumber $c 'ThrustDamage' $w.File; $tt = Ticks $useTime (HeldNumber $c 'ThrustTime' $w.File)
        $id = (HeldNumber $c 'InjectDamage' $w.File) + $thirds * (HeldNumber $c 'BurstPerThird' $w.File); $it = Ticks $useTime (HeldNumber $c 'InjectTime' $w.File)
        $plain = $td / $tt; $round = ($thirds * $td + $id) / ($thirds * $tt + $it)
        if ($round -le $plain * 1.02 -or $round -gt $plain * 1.25) { throw ("The Exsanguinator's full round deals {0:0.00}x its thrusts alone: injecting must pay (D-018), and by no more than a quarter." -f ($round / $plain)) }
        $damage * $plain * 60.0 + (Slash $damage (60.0 / $tt) $w)
        $damage * $round * 60.0 + (Slash $damage (60.0 / $tt) $w)
    }
}

foreach ($w in $line) {
    $c = Get-Content -Raw (Join-Path $weapons "$($w.File).cs")
    $damage = [int][regex]::Match($c, 'Item\.damage = (\d+);').Groups[1].Value
    $useTime = [int][regex]::Match($c, 'Item\.useTime = (\d+);').Groups[1].Value
    if ($damage -le 0 -or $useTime -le 0) { throw "$($w.File): no damage or use time found." }
    if ($c -match 'class \w+\s*:[^{]*\bIHeldMoves\b') {
        if (-not $moves.ContainsKey($w.File)) { throw "$($w.File) has moves of its own (IHeldMoves): say here how each one is counted." }
        $dps = (& $moves[$w.File] $c $damage $useTime $w | Measure-Object -Maximum).Maximum
    }
    elseif ($c -match 'class \w+\s*:[^{]*\bIHeldSwing\b') {
        $combo = 3
        if ($c -match 'int ComboLength => (\d+);') { $combo = [int]$Matches[1] }
        $fd = HeldNumber $c 'FinisherDamage' $w.File
        $ft = HeldNumber $c 'FinisherTime' $w.File
        $fx = HeldNumber $c 'FinisherExtra' $w.File
        $comboTicks = $useTime * ($combo - 1 + $ft)
        $swings = 60.0 * $combo / $comboTicks
        $slashes = [Math]::Min($swings, 60.0 / $cadenceTicks)
        $dps = $damage * ($combo - 1 + $fd + $fx) * 60.0 / $comboTicks + $damage * $slashes * $w.Share * $w.Pattern
    }
    else {
        $swings = 60.0 / $useTime
        $slashes = [Math]::Min($swings, 60.0 / $cadenceTicks)
        $dps = $damage * ($swings + $slashes * $w.Share * $w.Pattern)
    }
    $ratio = $dps / $w.Ref
    if ($ratio -gt $limit) {
        throw ("{0}: {1:0} damage per second (blade {2}/{3}, with what it throws) is {4:0.00}x {5} (~{6}); the cap is {7}x." -f $w.File, $dps, $damage, $useTime, $ratio, $w.Vs, $w.Ref, $limit)
    }
}

Write-Host "Sword DPS source smoke test passed ($($line.Count) swords within ${limit}x their vanilla tier)."

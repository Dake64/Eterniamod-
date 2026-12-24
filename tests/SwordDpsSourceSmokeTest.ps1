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

# (2026-12-24: the three swords that had no vanilla pair here -- Chlorophyte Hemoblade, Titan's
# Gutcleaver and Crimson Requiem -- are measured too, against the stats of their tier in the dll.)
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
    @{ File = 'Warrior\ChlorophyteHemoblade'; Ref = 219; Vs = 'Chlorophyte Claymore (95 / 26, from tModLoader.dll)'; Share = 1.0; Pattern = 1.0 },
    @{ File = 'Warrior\TitansGutcleaver';     Ref = 300; Vs = 'Influx Waver (100 / 20, from tModLoader.dll)'; Share = 1.0; Pattern = 1.0 },
    @{ File = 'Warrior\CrimsonRequiem';       Ref = 283; Vs = 'Terra Blade (85 / 18, from tModLoader.dll)'; Share = 1.0; Pattern = 1.0 },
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
# A round of strokes: each a pair (share of the damage, ticks), and whether the round throws slashes.
function Round($damage, $strokes, $slashes, $w) {
    $sum = 0.0; $ticks = 0.0
    foreach ($s in $strokes) { $sum += $s[0]; $ticks += $s[1] }
    $d = $damage * $sum * 60.0 / $ticks
    if ($slashes) { $d += Slash $damage (60.0 * $strokes.Count / $ticks) $w }
    return $d
}
$moves = @{
    # Down, up, and the stroke that lifts, shoves or pins, with its Cross Cut.
    'Warrior\TrainingBlade' = {
        param($c, $damage, $useTime, $w)
        $third = (HeldNumber $c 'ThirdDamage' $w.File) + (HeldNumber $c 'CrossShare' $w.File)
        Round $damage @(@(1.0, $useTime), @(1.0, $useTime), @($third, (Ticks $useTime (HeldNumber $c 'ThirdTime' $w.File)))) $true $w
    }
    # Clicking, or the cut, any length of sawing, and the tear. One volley of slashes a use.
    'Warrior\SerratedIronBlade' = {
        param($c, $damage, $useTime, $w)
        $every = HeldNumber $c 'SawTicks' $w.File; $tooth = HeldNumber $c 'SawDamage' $w.File
        $from = HeldNumber $c 'TearFrom' $w.File; $per = HeldNumber $c 'TearPerTick' $w.File; $most = HeldNumber $c 'MostTear' $w.File
        Round $damage @(,@(1.0, $useTime)) $true $w
        for ($sawn = 1; $sawn -le 120; $sawn++) {
            $tear = [Math]::Min($most, [Math]::Max(0.0, ($sawn - $from) * $per))
            Round $damage @(,@((1.0 + [Math]::Floor($sawn / $every) * $tooth + $tear), ($useTime + $sawn))) $true $w
        }
    }
    # Three thrusts and a lunge with its needle; and the pass, as often as it can be done.
    'Warrior\SilverlightRapier' = {
        param($c, $damage, $useTime, $w)
        if ($c -notmatch 'CanShoot\(Player player\) => player\.altFunctionUse != 2;') { throw "The Silverlight Rapier's pass throws no slash." }
        $td = HeldNumber $c 'ThrustDamage' $w.File; $tt = Ticks $useTime (HeldNumber $c 'ThrustTime' $w.File)
        $ld = (HeldNumber $c 'LungeDamage' $w.File) + (HeldNumber $c 'NeedleShare' $w.File); $lt = Ticks $useTime (HeldNumber $c 'LungeTime' $w.File)
        $round = Round $damage @(@($td, $tt), @($td, $tt), @($td, $tt), @($ld, $lt)) $true $w
        $pt = Ticks $useTime (HeldNumber $c 'PassTime' $w.File); $wait = HeldNumber $c 'PassTicks' $w.File
        $round
        ($damage * (HeldNumber $c 'PassDamage' $w.File) * 60.0 + $round * ($wait - $pt)) / $wait
    }
    # Folded (no slash), unfolded, or changing over and over (no slash).
    'Warrior\HuntersWarblade' = {
        param($c, $damage, $useTime, $w)
        if ($c -notmatch 'CanShoot\(Player player\) => player\.altFunctionUse != 2 && unfolded;') { throw "Only the Hunter's Warblade unfolded throws its slash." }
        Round $damage @(,@((HeldNumber $c 'ShortDamage' $w.File), (Ticks $useTime (HeldNumber $c 'ShortTime' $w.File)))) $false $w
        Round $damage @(,@((HeldNumber $c 'LongDamage' $w.File), (Ticks $useTime (HeldNumber $c 'LongTime' $w.File)))) $true $w
        Round $damage @(,@(((HeldNumber $c 'ChangeDamage' $w.File) + (HeldNumber $c 'HookShare' $w.File)), (Ticks $useTime (HeldNumber $c 'ChangeTime' $w.File)))) $false $w
    }
    # Two strokes and the harvest. (A ripe foe takes more from it, but it is about to die: not counted.)
    'Warrior\DreadReaver' = {
        param($c, $damage, $useTime, $w)
        $harvest = (HeldNumber $c 'HarvestDamage' $w.File) + (HeldNumber $c 'ReapShare' $w.File)
        Round $damage @(@(1.0, $useTime), @(1.0, $useTime), @($harvest, (Ticks $useTime (HeldNumber $c 'HarvestTime' $w.File)))) $true $w
    }
    # The cut and the stab with its fire; or maws set under the foe, one after another (no slash).
    'Warrior\CorruptorsRipper' = {
        param($c, $damage, $useTime, $w)
        if ($c -notmatch 'CanShoot\(Player player\) => player\.altFunctionUse != 2;') { throw "Setting the Corruptor's Ripper's maw throws no slash." }
        $stab = (HeldNumber $c 'StabDamage' $w.File) + (HeldNumber $c 'FireShare' $w.File)
        Round $damage @(@((HeldNumber $c 'CutDamage' $w.File), (Ticks $useTime (HeldNumber $c 'CutTime' $w.File))), @($stab, (Ticks $useTime (HeldNumber $c 'StabTime' $w.File)))) $true $w
        Round $damage @(,@((HeldNumber $c 'MawDamage' $w.File), (Ticks $useTime (HeldNumber $c 'MawTime' $w.File)))) $false $w
    }
    # Cutting alone; or every thorn planted, then the bloom. Blooming must pay (D-018).
    'Warrior\Thornrender' = {
        param($c, $damage, $useTime, $w)
        $cut = HeldNumber $c 'CutDamage' $w.File; $most = HeldNumber $c 'MostThorns' $w.File
        $bloom = $most * (HeldNumber $c 'ThornShare' $w.File) + (HeldNumber $c 'BriarShare' $w.File)
        $bt = Ticks $useTime (HeldNumber $c 'BloomTime' $w.File)
        $plain = Round $damage @(,@($cut, $useTime)) $true $w
        $whole = $damage * ($most * $cut + $bloom) * 60.0 / ($most * $useTime + $bt) + (Slash $damage (60.0 * $most / ($most * $useTime + $bt)) $w)
        if ($whole -le $plain * 1.05) { throw "Thornrender's bloom must pay: the round deals $whole a second, cutting alone $plain." }
        $plain; $whole
    }
    # Holding the button, or never missing the beat at each pace. The beat must pay for its trouble.
    'Warrior\ReveniteCleaver' = {
        param($c, $damage, $useTime, $w)
        $plain = Round $damage @(,@((HeldNumber $c 'PlainDamage' $w.File), $useTime)) $true $w
        $top = HeldNumber $c 'TopTier' $w.File
        for ($tier = 0; $tier -le $top; $tier++) {
            $beat = (HeldNumber $c 'SlowBeat' $w.File) - $tier * (HeldNumber $c 'BeatStep' $w.File)
            if ((Ticks $useTime (HeldNumber $c 'BeatTime' $w.File)) -gt $beat - 5) { throw "A Revenite cut on the beat must end well before the next one." }
            $share = (HeldNumber $c 'SlowBeatDamage' $w.File) - $tier * (HeldNumber $c 'BeatDamageStep' $w.File)
            if ($tier -eq $top) { $share += (HeldNumber $c 'PulseShare' $w.File) / 2 }     # every other cut
            $d = Round $damage @(,@($share, $beat)) $true $w
            if ($d -le $plain * 1.05) { throw "On the beat (pace $tier) the Revenite Cleaver deals $d a second, and just holding $($plain): the rhythm must pay." }
            $d
        }
        $plain
    }
    # Clicking, or letting go at the first tick of each heat: white must be the best of them.
    'Warrior\MoltenGutripper' = {
        param($c, $damage, $useTime, $w)
        $plain = Round $damage @(,@(1.0, $useTime)) $true $w
        $orange = Round $damage @(,@((HeldNumber $c 'OrangeDamage' $w.File), ($useTime + (HeldNumber $c 'OrangeAt' $w.File)))) $true $w
        $white = Round $damage @(,@(((HeldNumber $c 'WhiteDamage' $w.File) + 2 * (HeldNumber $c 'FissureShare' $w.File)), ($useTime + (HeldNumber $c 'WhiteAt' $w.File)))) $true $w
        $cold = Round $damage @(,@((HeldNumber $c 'CooledDamage' $w.File), ($useTime + (HeldNumber $c 'ColdAt' $w.File)))) $true $w
        if ($white -le $orange -or $white -le $cold -or $white -le $plain) { throw "The Molten Gutripper is worth the most white-hot (clicking $plain, orange $orange, white $white, cooled $cold)." }
        $plain; $orange; $white; $cold
    }
    # Its cuts. (The chain and the shots sent back need a foe that shoots, one shot at a time.)
    'Boss\SoulforgedSabre' = {
        param($c, $damage, $useTime, $w)
        if ((HeldNumber $c 'ChainShare' $w.File) -gt 0.6 -or (HeldNumber $c 'MostCharges' $w.File) -gt 3) { throw "What the Soulforged Sabre keeps from the shots it turns is a bonus, not a second weapon." }
        Round $damage @(,@(1.0, $useTime)) $true $w
    }
    # Two cuts and the drawing cut with its dash; or the blade in blood, which throws no slash.
    'Promotion\BloodletterBlade' = {
        param($c, $damage, $useTime, $w)
        if ($c -notmatch 'CanShoot\(Player player\) => player\.altFunctionUse != 2 && !Bloody;') { throw "The Bloodletter in blood throws no slash: it is the slash." }
        $draw = (HeldNumber $c 'DrawDamage' $w.File) + (HeldNumber $c 'DashShare' $w.File)
        Round $damage @(@(1.0, $useTime), @(1.0, $useTime), @($draw, (Ticks $useTime (HeldNumber $c 'DrawTime' $w.File)))) $true $w
        Round $damage @(,@((HeldNumber $c 'BloodDamage' $w.File), $useTime)) $false $w
    }
    # The wide cuts, or each of the three steps on the shoulder (no slash).
    'Warrior\SanguineCleaver' = {
        param($c, $damage, $useTime, $w)
        if ($c -notmatch 'CanShoot\(Player player\) => player\.altFunctionUse != 2;') { throw "The Sanguine Cleaver's shoulder throws no slash." }
        $plain = Round $damage @(,@(1.0, $useTime)) $true $w
        $plain
        $last = 0.0
        foreach ($step in 1, 2, 3) {
            $share = (HeldNumber $c "Step$($step)Damage" $w.File) + (HeldNumber $c 'WaveShare' $w.File)
            if ($step -eq 3) { $share += 2 * (HeldNumber $c 'GuillotineShare' $w.File) }
            $d = Round $damage @(,@($share, ($useTime + (HeldNumber $c "Step$step" $w.File)))) $false $w
            if ($d -le $last) { throw "Each step of the Sanguine Cleaver's shoulder must be worth waiting for (step $step deals $d a second, the one before $last)." }
            $last = $d; $d
        }
        if ($last -le $plain) { throw "The Sanguine Cleaver's last step must be worth more than cutting ($last against $plain a second)." }
    }
    # Each soul (only Might throws its slash; Fright strikes twice), and passing over and over.
    'Warrior\HallowedBloodletter' = {
        param($c, $damage, $useTime, $w)
        if ($c -notmatch 'CanShoot\(Player player\) => player\.altFunctionUse != 2 && soul == SoulStance\.Might;') { throw "Only the Hallowed Bloodletter's Might throws its slash." }
        Round $damage @(,@((HeldNumber $c 'MightDamage' $w.File), (Ticks $useTime (HeldNumber $c 'MightTime' $w.File)))) $true $w
        Round $damage @(,@((HeldNumber $c 'SightDamage' $w.File), (Ticks $useTime (HeldNumber $c 'SightTime' $w.File)))) $false $w
        Round $damage @(,@(((HeldNumber $c 'FrightTurns' $w.File) * (HeldNumber $c 'FrightDamage' $w.File)), (Ticks $useTime (HeldNumber $c 'FrightTime' $w.File)))) $false $w
        Round $damage @(,@(((HeldNumber $c 'PassDamage' $w.File) + (HeldNumber $c 'StarShare' $w.File)), (Ticks $useTime (HeldNumber $c 'PassTime' $w.File)))) $false $w
    }
    # The round of three, near (with the slash) or through the tear (without it).
    'Warrior\NullsteelReaver' = {
        param($c, $damage, $useTime, $w)
        if ($c -notmatch 'CanShoot\(Player player\) => !far;') { throw "Through the tear the Nullsteel Reaver throws no slash." }
        $third = (HeldNumber $c 'ThirdDamage' $w.File) + (HeldNumber $c 'RiftShare' $w.File); $tt = HeldNumber $c 'ThirdTime' $w.File; $ft = HeldNumber $c 'FarTime' $w.File
        Round $damage @(@(1.0, $useTime), @(1.0, $useTime), @($third, (Ticks $useTime $tt))) $true $w
        Round $damage @(@(1.0, (Ticks $useTime $ft)), @(1.0, (Ticks $useTime $ft)), @($third, (Ticks $useTime ($tt * $ft)))) $false $w
    }
    # Its cuts with every cell it can fill going off.
    'Boss\SoulforgedGreatsaber' = {
        param($c, $damage, $useTime, $w)
        $share = (HeldNumber $c 'CutDamage' $w.File) + (HeldNumber $c 'CellDamage' $w.File) / (HeldNumber $c 'HitsPerCell' $w.File)
        Round $damage @(,@($share, $useTime)) $true $w
    }
    # Held on a foe, with the petals of every bloom finding it. It throws no slash.
    'Warrior\ChlorophyteHemoblade' = {
        param($c, $damage, $useTime, $w)
        if ($c -notmatch 'CanShoot\(Player player\) => false;') { throw "The Chlorophyte Hemoblade throws itself, not a slash." }
        $share = (HeldNumber $c 'BiteDamage' $w.File) + 5 * (HeldNumber $c 'PetalShare' $w.File) / (HeldNumber $c 'BitesToBloom' $w.File)
        Round $damage @(,@($share, (HeldNumber $c 'BiteTicks' $w.File))) $false $w
    }
    # Chop (with its quake) and heave; or leaping and falling from there again and again. Every hit of the
    # blade also rolls a shockwave of half of it (SwordIdentityGlobalItem).
    'Warrior\TitansGutcleaver' = {
        param($c, $damage, $useTime, $w)
        if ($c -notmatch 'CanShoot\(Player player\) => player\.altFunctionUse != 2;') { throw "The titan's fall throws no slash." }
        $stroke = 1.5 * (HeldNumber $c 'StrokeDamage' $w.File); $quake = HeldNumber $c 'QuakeShare' $w.File
        Round $damage @(@(($stroke + $quake), $useTime), @($stroke, $useTime)) $true $w
        $leap = HeldNumber $c 'LeapSpeed' $w.File; $rise = [Math]::Ceiling(($leap - 1) / 0.4); $tiles = ($leap * $rise - 0.2 * $rise * $rise) / 16.0
        $fall = [Math]::Min((HeldNumber $c 'MostFall' $w.File), (HeldNumber $c 'FallFrom' $w.File) + $tiles * (HeldNumber $c 'FallPerTile' $w.File))
        Round $damage @(,@((1.5 * $fall + $quake), ($rise + $tiles + 0.6 * $useTime))) $false $w
    }
    # The round of three with its bell, or the storm. Every hit lays a mark, and the fifth detonates for
    # twice its strike (SwordIdentityGlobalItem): two fifths more on each.
    'Warrior\CrimsonRequiem' = {
        param($c, $damage, $useTime, $w)
        if ($c -notmatch 'CanShoot\(Player player\) => player\.altFunctionUse != 2;') { throw "The Crimson Requiem's storm throws no slash." }
        $cut = 1.4 * (HeldNumber $c 'CutDamage' $w.File); $toll = 1.4 * (HeldNumber $c 'TollCutDamage' $w.File) + (HeldNumber $c 'TollShare' $w.File)
        Round $damage @(@($cut, $useTime), @($cut, $useTime), @($toll, (Ticks $useTime (HeldNumber $c 'TollTime' $w.File)))) $true $w
        Round $damage @(,@((1.4 * (HeldNumber $c 'StormDamage' $w.File)), (HeldNumber $c 'StormTicks' $w.File))) $false $w
    }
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
        $ways = & $moves[$w.File] $c $damage $useTime $w
        $dps = ($ways | Measure-Object -Maximum).Maximum
        if ($env:ETERNIA_SHOW_DPS) { "{0,-32} {1:0.00}x  {2}" -f $w.File, ($dps / $w.Ref), (($ways | Select-Object -First 6 | % { "{0:0}" -f $_ }) -join ' ') | Out-Host }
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

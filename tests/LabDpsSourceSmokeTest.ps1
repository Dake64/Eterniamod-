$ErrorActionPreference = "Stop"

# THE LAB'S DPS (2026-12-24). The nine tech prototypes are bullet guns any Ranger builds before the Wall, out of what
# Meteor Heads and the Dungeon's own drop: the stage of the Minishark for the three early ones and of the Phoenix
# Blaster for the other six. They had never been measured, and sat from 0.65x to 1.1x. The rule is the
# Gunslinger's (GunDpsSourceSmokeTest, D-025):
#
#   PLAIN, the trigger held and nothing else: 0.85x to 1x the vanilla gun of its stage, with the same bullet (the meteor
#   or silver shot, 9). In it is what comes by itself: the Pulse Launcher's charges go off alone sooner or later.
#   PLAYED, its gesture done well over and over on one foe: more than plain (D-018), at most 1.7x.
#
# Vanilla's numbers are GunDps's own (read from Terraria 1.4.4.9's code): Minishark 6/8, Phoenix Blaster 30/14.

$repoRoot = Split-Path -Parent $PSScriptRoot
$floor = 0.85; $cap = 1.0; $most = 1.7; $bullet = 9
$vanilla = @{ 'Minishark' = @(6, 8); 'Phoenix Blaster' = @(30, 14) }
$stage = [ordered]@{
    CoilPistol = 'Minishark'; SparkCarbine = 'Minishark'; ElectromagneticRifle = 'Minishark'
    TeslaRepeater = 'Phoenix Blaster'; PulseLauncher = 'Phoenix Blaster'; ExperimentalPlasmaShotgun = 'Phoenix Blaster'
    ExperimentalPhotonRifle = 'Phoenix Blaster'; RailgunPrototype = 'Phoenix Blaster'; UnstablePlasmaCannon = 'Phoenix Blaster'
}
$src = @{}; foreach ($g in $stage.Keys) { $src[$g] = Get-Content -Raw (Join-Path $repoRoot "Content\Items\Weapons\Ranger\$g.cs") }
function C($gun, $name) {
    $m = [regex]::Match($src[$gun], "public const (?:float|int) $name = ([0-9.]+)f?;")
    if (-not $m.Success) { throw "$gun has no constant $name (LabDps reads it)." }
    [double]$m.Groups[1].Value
}

# One bullet of the gun a use, in times the vanilla gun; and how long a use is.
$one = @{}; $use = @{}; $report = @(); $plain = @{}
foreach ($g in $stage.Keys) {
    $m = [regex]::Match($src[$g], 'SetGunDefaults\((\d+), (\d+),')
    if (-not $m.Success) { throw "$g must set its damage and use time through SetGunDefaults(damage, useTime, ...)." }
    $use[$g] = [double]$m.Groups[2].Value
    $v = $vanilla[$stage[$g]]
    $one[$g] = (([double]$m.Groups[1].Value + $bullet) / $use[$g]) / (($v[0] + $bullet) / $v[1])
}

# --- the trigger held ---------------------------------------------------------------------------------------------
$shots = @{}; foreach ($g in $stage.Keys) { $b = [regex]::Match($src[$g], 'BulletsPerShot => (\d+);'); $shots[$g] = if ($b.Success) { [double]$b.Groups[1].Value } else { 1.0 } }
$shots.PulseLauncher *= 1 + (C PulseLauncher BlastShare)
foreach ($g in $stage.Keys) {
    $plain[$g] = $one[$g] * $shots[$g]
    $report += "{0} {1:0.00}x {2}" -f $g, $plain[$g], $stage[$g]
    if ($plain[$g] -lt $floor - 0.0001 -or $plain[$g] -gt $cap + 0.0001) { throw ("{0} is {1:0.00}x the {2}: between {3}x and {4}x." -f $g, $plain[$g], $stage[$g], $floor, $cap) }
}

# --- played well: bullets' worth on one foe, over the uses it takes -------------------------------------------------
function Played($gun, $worth, $uses, $how) {
    $r = $one[$gun] * $worth / $uses
    $script:report += "{0}, {1}, {2:0.00}x" -f $gun, $how, $r
    if ($r -gt $most + 0.0001) { throw ("{0}: {1}, it is {2:0.00}x the {3} -- {4}x is the most (D-025)." -f $gun, $how, $r, $stage[$gun], $most) }
    if ($r -lt $plain[$gun] - 0.0001) { throw ("{0}: {1}, it is {2:0.00}x and with the trigger held {3:0.00}x -- its own way must pay (D-018)." -f $gun, $how, $r, $plain[$gun]) }
}
# a coin and a shot; three coins and a shot
Played CoilPistol (C CoilPistol FirstShare) ((C CoilPistol FlipPace) + 1) 'a coin a shot'
$n = C CoilPistol Coins; Played CoilPistol ((C CoilPistol FirstShare) + (C CoilPistol MoreShare) * ($n - 1)) ($n * (C CoilPistol FlipPace) + 1) 'three coins a shot'
# every shot charged; and at the most a body can move (12 pixels a tick), charged shots until it is full, and the thunder
Played SparkCarbine (1 + (C SparkCarbine SparkBonus)) 1 'on the move'
$gain = 12 * $use.SparkCarbine / (C SparkCarbine FullRun) - 1 / (C SparkCarbine SparkShots); $fill = 1 / $gain
Played SparkCarbine ($fill * (1 + (C SparkCarbine SparkBonus)) + (C SparkCarbine ThunderShare)) ($fill + 1) 'faster than anybody, with its thunder'
# four darts of a pole, the magnets turned, and one of the other
$n = C ElectromagneticRifle PoleMost; Played ElectromagneticRifle ($n + 1 + $n * (C ElectromagneticRifle SnapShare)) ($n + 1 + (C ElectromagneticRifle TurnPace)) 'shut on the foe'
# every bead through the three nodes
Played TeslaRepeater (1 + (C TeslaRepeater NodeBonus) * (C TeslaRepeater Nodes)) 1 'through three nodes'
# ten charges on one foe, and the button
$n = C PulseLauncher Mines; Played PulseLauncher ($n + $n * (C PulseLauncher BlastShare) * (1 + (C PulseLauncher TogetherShare) * ($n - 1))) ($n / 2 + (C PulseLauncher ButtonPace)) 'ten at once'
# three pumps and the wall of it, point blank
$n = C ExperimentalPlasmaShotgun Pumps; Played ExperimentalPlasmaShotgun (5 + $n * (C ExperimentalPlasmaShotgun PumpPellets)) ($n * (C ExperimentalPlasmaShotgun PumpPace) + 1) 'pumped whole'
# straight at it and lit; and every bead off three walls into it and lit, which nobody will do
$n = C ExperimentalPhotonRifle Threads; $lit = $n * (C ExperimentalPhotonRifle FlashShare)
Played ExperimentalPhotonRifle ($n + $lit) ($n + 1) 'its threads lit'
Played ExperimentalPhotonRifle ($n * (1 + (C ExperimentalPhotonRifle Bounces) * (C ExperimentalPhotonRifle BounceBonus)) + $lit) ($n + 1) 'every bead off three walls'
# planted, focused, fired, and the time to plant it again
Played RailgunPrototype (C RailgunPrototype SteadyShare) (((C RailgunPrototype FocusTicks) + 6) / $use.RailgunPrototype + 1) 'on its legs'
if ((1 + (C RailgunPrototype HalfShare)) -ge (C RailgunPrototype SteadyShare)) { throw "The Railgun Prototype's whole shot is worth the wait." }
# whole; and let go in its last moment
Played UnstablePlasmaCannon (C UnstablePlasmaCannon FullShare) (C UnstablePlasmaCannon FullUses) 'whole'
Played UnstablePlasmaCannon (C UnstablePlasmaCannon CriticalShare) (C UnstablePlasmaCannon FullUses) 'critical'
if ((C UnstablePlasmaCannon MeltShare) -ge (C UnstablePlasmaCannon FullShare)) { throw "Held too long, the Unstable Plasma Cannon is worth less than let go." }

Write-Host ("Lab DPS source smoke test passed: " + ($report -join "; "))

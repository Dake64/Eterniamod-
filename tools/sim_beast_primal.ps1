# tools/sim_beast_primal.ps1 -- the Beast Tamer's pack against a boss, tick by tick (60 a second), to
# balance FEROCITY and the PRIMAL FORM (D-053 step 9, 2026-12-09; the owner: "haz todo el beast tamer
# ya luego lo pruebo"; docs/beast-tamer-taming.md, sections 2 and 8).
#
# It mirrors PrimalFormRules, BeastTamerPlayer and the tamed creature (TamedCreatureMinion) on ONE boss:
#   * every creature strikes on its own clock: a body blow every ContactHitCooldown ticks (a FRENZY shark
#     every FrenzyHitCooldown), for its damage (quality 50 and half-way to its ceiling: +15%, step 8)
#     x (1 + the summon damage bonus) -- x the form's FormDamage while PRIMAL -- less half the boss's
#     defense; a mythic one adds its plain shot (ShotDamage of its damage every ShotTicks);
#   * the boss bleeds from the beast wound the bites keep open, so Ferocity fills FillPerBleeding a
#     second x the gain (the gear multiplies, the world's tier adds +0.2 a step, Scent of Blood x1.25);
#     a prey that dies bleeding gives FillPerPrey (Feast of Prey 15, the Wildstalker set +5) x the gain;
#     the bar does not fill during the form (only the WILD HUNT's prey feed it);
#   * the PRIMAL FORM (the key, with the bar full): the leader -- two from Plantera, every creature from
#     the Moon Lord, one more with Alpha's Call -- for DurationTicks (+3 s Long Hunt, +2 s the Primeval
#     set, +2 s the Covenant of the Wild); FormDamage = DamageMult x (1 + the gear's and the tier's
#     "the form hits X% harder" + Primal Might's 15%); its family's attack: a POUNCE wave (walkers)
#     every PounceTicks on the ground + the leap, the Griffin's SKYFALL wave every swoop, a mythic
#     creature's fan of PrimalShots every PrimalShotTicks (FAN_HITS: how many of the fan strike one
#     boss), the Hornet's VOLLEY;
#   * then the key rests RestTicks (Swift Return 4 s less, the Wildheart Mantle and the Covenant 2 s
#     less, never under MinRestTicks) -- and the bar must fill again: on a lone boss THAT is the clock.
#   * THE WILD HUNT (the keystone): during the form, prey still fill the bar; full when the form ends,
#     the form begins again at once.
#
# "before": as steps 4 to 8 left it (2026-12-08). The form was x1.6 at every tier and a mythic creature's
# PRIMAL fan fired shots of the form's strength: the key was worth +9/+13/+67/+67/+291% from early
# hardmode to after the Moon Lord -- the leader alone, one creature of seven or nine, barely mattered;
# two primal Hydras were each worth four of themselves (their fan) and a whole primal pack of Star
# Dragons, with the gear's "the form hits X% harder" on top, almost four times the pack. The WILD HUNT,
# unbounded, kept the pack PRIMAL 98-99% of a fight where prey die. A creature pressed against the boss
# of its stage fainted in 8-15 s (3-6 s in Expert). "now": the step 9 pass --
#   * the fewer turn, the stronger each: the leader alone x2.5, two x1.8, the whole pack x1.1 (x1.8 and x1.4 since
#     D-091, 2026-12-26: a great beast fills two or three slots and hits for them, so there are fewer of them);
#   * a PRIMAL fan's shots are plain ones (the fan is the gift; the body carries the form's strength);
#   * the WILD HUNT goes on once (PrimalFormRules.WildHuntChains): 88-89% where prey die, 78-79% without;
#   * a creature cannot be hurt for a second after a blow (TamingRules.HurtImmuneTicks 60, was 40):
#     12-22 s pressed against the boss (5-9 s in Expert), and the tamer whip out-heals it in classic.
# Played well: +20/+16/+51/+49/+111%, beside the siblings. The WILD HUNT adds nothing on a lone boss (no
# prey dies there during the form): it is the keystone of the crowds and the bosses with adds.
#
# Two numbers a build: "never" -- the same pack, never pressing the key -- and "well" -- presses it the
# moment the bar is full. The GAIN is "well" against "never": what the key is worth. The siblings,
# measured the same way: the Advanced Summoner +17/+44/+52/+51/+98% (tools\sim_advanced_ascension.ps1),
# the Gunslinger +11/+16/+44/+50/+94%, the Archer +16/+30/+33/+79/+114%. The target, as theirs:
# +15-20% early in hardmode, near +100% after the Moon Lord.
#
# Left out, the same in both columns: the player's own whip (its hits and its tag), crits, knockback,
# the creatures' burns and poisons, the time a walker cannot reach a flying boss. SWOOP adds nothing
# here (a flyer is counted as touching the boss every ContactHitCooldown anyway). FAN_HITS and the
# POUNCE leap are estimates: in the game, the bigger the boss, the more of a fan strikes it.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\sim_beast_primal.ps1
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\sim_beast_primal.ps1 -Rules now
param([string]$Rules = "both", [int]$Seconds = 180)
$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-Code($relative) { Get-Content -Raw (Join-Path $repoRoot $relative) }
function Const($src, $name) {
    $m = [regex]::Match($src, "(?:const|static readonly) (?:float|int) $name = ([0-9.]+)f?(?: \* (\d+))?;")
    if (-not $m.Success) { throw "No constant $name in the code (the simulation reads it)." }
    [double]$m.Groups[1].Value * $(if ($m.Groups[2].Success) { [double]$m.Groups[2].Value } else { 1.0 })
}

# --- The game's numbers, read off the code ---------------------------------------------------------
$pf = Read-Code "Content\Taming\PrimalFormRules.cs"
$tr = Read-Code "Content\Taming\TamingRules.cs"
$P = @{}
foreach ($n in 'FillPerBleeding', 'BleedingCounted', 'FillPerPrey', 'AwakenedDamageMult', 'DeepenedDamageMult',
               'PerfectedDamageMult', 'WildHuntChains', 'FrenzyHitCooldown', 'VolleyShots',
               'PounceTicks', 'SwoopTicks', 'SwoopDashTicks', 'ScentOfBloodFill', 'PrimalMightDamage', 'FeastFillPerPrey',
               'LongHuntTicks', 'DeepWoundsCounted', 'SwiftReturnCutTicks', 'MantleRestCutTicks', 'MinRestTicks', 'LifeMult',
               'IronhideLifeMult') {
    $P[$n] = Const $pf $n
}
$contact = Const $tr 'ContactHitCooldown'
$sting = Const $tr 'StingTicks'
# The durations and rests by tier (PrimalFormRules.DurationTicks / RestTicks: "16 * 60 : 14 * 60 : 12 * 60").
function Tiers($src, $method) {
    $m = [regex]::Match($src, "$method\(int tier\) =>\s*tier >= MechanicTier\.Perfected \? (\d+) \* 60 :\s*tier >= MechanicTier\.Deepened \? (\d+) \* 60 :\s*(\d+) \* 60;")
    if (-not $m.Success) { throw "PrimalFormRules.$method is not the three-tier shape the simulation reads." }
    @((60 * [int]$m.Groups[3].Value), (60 * [int]$m.Groups[2].Value), (60 * [int]$m.Groups[1].Value))
}
$codeDurations = Tiers $pf 'DurationTicks'
$codeRests = Tiers $pf 'RestTicks'

# A walker's leap in its POUNCE: up at 9.5 px a tick, 0.4 of gravity a tick (TamedCreatureMinion) --
# about 24 ticks up and 24 down, before the next PounceTicks on the ground start.
$leapTicks = 48
# How many shots of a PRIMAL fan strike one boss (estimates; the fan's half-width in the comment).
$fanHits = @{ Manticore = 3 <# 5 over 0.6 rad #>; Phoenix = 2 <# 8 in a ring #>; Hydra = 3 <# 3 over 0.35 #>
              StarDragon = 5 <# 7 over 0.5 #>; Hornet = 3 <# the VOLLEY: 5 over 0.9 #> }

# The species, read off the registry as tests\BeastDpsSourceSmokeTest.ps1 reads them.
$speciesSrc = Read-Code "Content\Taming\TameSpecies.cs"
$defShotTicks = [double][regex]::Match($speciesSrc, 'public int ShotTicks = (\d+);').Groups[1].Value
$defShotDamage = [double][regex]::Match($speciesSrc, 'public float ShotDamage = ([0-9.]+)f;').Groups[1].Value
$defPrimalTicks = [double][regex]::Match($speciesSrc, 'public int PrimalShotTicks = (\d+);').Groups[1].Value
$species = @{}
foreach ($block in ([regex]::Split((Read-Code "Content\Taming\TameSpeciesRegistry.cs"), 'new TameSpecies\s*\{') | Select-Object -Skip 1)) {
    $id = [regex]::Match($block, 'Id = "(\w+)"').Groups[1].Value
    function Num($pattern, $default) { $m = [regex]::Match($block, $pattern); if ($m.Success) { [double]$m.Groups[1].Value } else { $default } }
    $species[$id] = @{
        Id = $id; Damage = (Num 'BaseDamage = (\d+)' 0); Slots = (Num 'Slots = ([0-9.]+)f' 1.0)
        Family = [regex]::Match($block, 'Family = TameFamily\.(\w+)').Groups[1].Value
        MaxLevel = (Num 'MaxLevel = (\d+)' 10); Shoots = ($block -match '\bShot = ModContent')
        ShotTicks = (Num 'ShotTicks = (\d+)' $defShotTicks); ShotDamage = (Num 'ShotDamage = ([0-9.]+)f' $defShotDamage)
        PrimalShots = (Num 'PrimalShots = (\d+)' 1); PrimalShotTicks = (Num 'PrimalShotTicks = (\d+)' $defPrimalTicks)
        Skyfall = ($block -match 'Skyfall = true')
    }
}

# --- One fight ------------------------------------------------------------------------------------------
# $scene: Bleeding (foes bleeding from your wound at once) and PreyTicks (a prey dies bleeding every so
# often; 0 = never -- a lone boss).
function Run($b, [string]$policy, $r, $scene, [bool]$wildHunt) {
    $t = $b.Tree; $g = $b.Gear; $tier = $b.Tier; $steps = $tier - 1

    $gain = ($g.Gain + 0.2 * $steps) * $(if ($t -contains "Scent of Blood") { $P.ScentOfBloodFill } else { 1.0 })
    $counted = if ($t -contains "Deep Wounds") { $P.DeepWoundsCounted } else { $P.BleedingCounted }
    $preyFill = $(if ($t -contains "Feast of Prey") { $P.FeastFillPerPrey } else { $r.FillPerPrey }) + $g.PreyFill
    $formDamage = $r.DamageMult[$tier - 1] * (1 + $g.Frenzy + 0.1 * $steps + $(if ($t -contains "Primal Might") { $P.PrimalMightDamage } else { 0.0 }))
    $duration = $r.Durations[$tier - 1] + $(if ($t -contains "Long Hunt") { $P.LongHuntTicks } else { 0 }) + $g.FormTicks
    $rest = [Math]::Max($P.MinRestTicks, $r.Rests[$tier - 1] - $(if ($t -contains "Swift Return") { $P.SwiftReturnCutTicks } else { 0 }) - $g.RestCut)
    $turned = $r.Turned[$tier - 1] + $(if ($t -contains "Alpha's Call") { 1 } else { 0 })
    $fill = $r.FillPerBleeding * [Math]::Min($scene.Bleeding, $counted) / 60.0 * $gain
    $halfDef = $b.Defense * 0.5

    # The pack, leader first (BeastTamerPlayer.ChooseForm: the leader, then the highest level).
    $pack = @()
    $i = 0
    foreach ($id in $b.Pack) {
        $s = $species[$id]
        $creature = [Math]::Round($s.Damage * 1.15)
        $pack += @{ S = $s; Pd = [Math]::Floor($creature * (1 + $b.Summon)); Off = ($i * 5) % 20; Index = $i }
        $i++
    }

    $fer = 0.0; $form = 0; $cooldown = 0; $dmg = 0.0; $formTicks = 0; $forms = 0; $chains = 0
    $total = 60 * $Seconds
    for ($tick = 0; $tick -lt $total; $tick++) {
        # --- the key (ProcessTriggers, before the hits) ------------------------------------------------
        if ($policy -eq "well" -and $form -eq 0 -and $cooldown -eq 0 -and $fer -ge 100) {
            $fer = 0.0; $form = $duration; $cooldown = $duration + $rest; $forms++
        }

        # --- the blows ------------------------------------------------------------------------------------
        foreach ($c in $pack) {
            $s = $c.S
            $primal = $form -gt 0 -and $c.Index -lt $turned
            $mult = if ($primal) { $formDamage } else { 1.0 }
            $k = $tick + $c.Off
            if ($s.Family -eq 'Shooter') {
                if ($k % $sting -eq 0) {
                    $n = if ($primal) { $fanHits[$s.Id] } else { 1 }
                    $fan = if ($primal -and -not $r.FanForm) { 1.0 } else { $mult }
                    $dmg += $n * [Math]::Max(1.0, [Math]::Floor($c.Pd * $fan) - $halfDef)
                }
            }
            else {
                $every = if ($primal -and $s.Family -eq 'Swimmer') { $P.FrenzyHitCooldown } else { $contact }
                if ($k % $every -eq 0) { $dmg += [Math]::Max(1.0, $c.Pd * $mult - $halfDef) }
            }
            if ($s.Shoots) {
                $every = if ($primal) { $s.PrimalShotTicks } else { $s.ShotTicks }
                if ($every -gt 0 -and $k % $every -eq 0) {
                    $n = if ($primal) { $fanHits[$s.Id] } else { 1 }
                    $fan = if ($primal -and -not $r.FanForm) { 1.0 } else { $mult }
                    $dmg += $n * [Math]::Max(1.0, [Math]::Max(1, [Math]::Floor($c.Pd * $s.ShotDamage * $fan)) - $halfDef)
                }
            }
            if ($primal) {
                $wave = if ($s.Family -eq 'Walker') { $P.PounceTicks + $leapTicks } elseif ($s.Skyfall) { $P.SwoopTicks + $P.SwoopDashTicks } else { 0 }
                if ($wave -gt 0 -and ($form % $wave) -eq 0) { $dmg += [Math]::Max(1.0, [Math]::Floor($c.Pd * $formDamage) - $halfDef) }
            }
        }

        # --- a prey falls (BeastTamerPlayer.FeedOnPrey: during the form only with the WILD HUNT) --------
        if ($scene.PreyTicks -gt 0 -and ($tick % $scene.PreyTicks) -eq ($scene.PreyTicks - 1) -and ($form -eq 0 -or $wildHunt)) {
            $fer = [Math]::Min(100.0, $fer + $preyFill * $gain)
        }

        # --- PostUpdate -------------------------------------------------------------------------------------
        if ($form -gt 0) {
            $form--; $formTicks++
            if ($form -eq 0 -and $wildHunt -and $fer -ge 100 -and ($r.MaxChains -lt 0 -or $chains -lt $r.MaxChains)) {
                $fer = 0.0; $form = $duration; $cooldown = $duration + $rest; $forms++; $chains++
            }
            elseif ($form -eq 0) { $chains = 0 }
        }
        else { $fer = [Math]::Min(100.0, $fer + $fill) }
        if ($cooldown -gt 0) { $cooldown-- }
    }

    @{ DPS = $dmg / $Seconds; Uptime = $formTicks / $total; Forms = $forms; Duration = $duration; Rest = $rest
       FillSeconds = $(if ($fill -gt 0) { 100.0 / ($fill * 60) } else { [double]::PositiveInfinity }); FormDamage = $formDamage; Gain = $gain
       Turned = [Math]::Min($turned, $pack.Count); PreyPerForm = [Math]::Ceiling(100.0 / ($preyFill * $gain)) }
}

# --- The builds -----------------------------------------------------------------------------------------
# The same stages, slots, summon damage and boss defense as the Advanced Summoner's (sim_advanced_ascension),
# so the two Summoners weigh alike. The pack fills the slots with the stage's creatures (step 8), the
# leader first. Gear: the hooks the outfit sets -- Gain (the Fang's share x1.3 in each piece that carries
# it: the Collar and the Totem each, the Mantle once, the Covenant x1.69 with the Crown's; the Wildstalker
# set x1.25), Frenzy (the Totem and the Mantle +0.10, the Crown +0.12, the Covenant +0.22, the Primeval set
# +0.20), FormTicks (the Primeval set and the Covenant +120 each), RestCut (the Mantle and the Covenant 120),
# PreyFill (the Wildstalker set +5).
$early = @("Scent of Blood", "Gentle Hand", "Growing Pack", "Mending Lash", "Thick Hide")
$mid = $early + @("Primal Might", "Patient Hunter", "Den of Many", "Lingering Rage", "Feast of Prey")
$late = $mid + @("Long Hunt", "Deep Wounds", "Great Pack", "Will to Live", "Ironhide Form")
$full = $late + @("Seasoned Pack", "Swift Return", "Boundless Pack", "Alpha's Call")
function Gear($parts) {
    $g = @{ Gain = 1.0; Frenzy = 0.0; FormTicks = 0; RestCut = 0; PreyFill = 0.0; Parts = $parts }
    foreach ($p in $parts) {
        switch ($p) {
            'Wildstalker' { $g.Gain *= 1.25; $g.PreyFill += 5 }
            'Alphahide'   { }
            'Primeval'    { $g.Frenzy += 0.20; $g.FormTicks += 120 }
            'Fang'        { $g.Gain *= 1.30 }
            'Collar'      { $g.Gain *= 1.30 }
            'Totem'       { $g.Gain *= 1.30; $g.Frenzy += 0.10 }
            'Mantle'      { $g.Gain *= 1.30; $g.Frenzy += 0.10; $g.RestCut += $P.MantleRestCutTicks }
            'Crown'       { $g.Gain *= 1.30; $g.Frenzy += 0.12 }
            'Covenant'    { $g.Gain *= 1.69; $g.Frenzy += 0.22; $g.RestCut += $P.MantleRestCutTicks; $g.FormTicks += 120 }
        }
    }
    $g
}
function Build($name, $pack, $summon, $def, $tier, $tree, $parts) {
    @{ Name = $name; Pack = $pack; Summon = $summon; Defense = $def; Tier = $tier; Tree = $tree; Gear = (Gear $parts) }
}
$builds = @(
    (Build "Early HM, 7 slots: 2 Griffins+3, Wildst.+Col+Tot" @('Griffin', 'Basilisk', 'Griffin', 'Unicorn', 'Pigron') 0.50 25 1 $early @('Wildstalker', 'Collar', 'Totem')),
    (Build "Post-mech, 9: 2 Mant.+2 Phoenix+1, Alph.+Col+Tot" @('Manticore', 'Phoenix', 'Manticore', 'Phoenix', 'Unicorn') 0.75 30 1 $mid @('Alphahide', 'Collar', 'Totem')),
    (Build "After Plantera, 10: 3 Hydras+1, Alphahide+Mantle" @('Hydra', 'Hydra', 'Hydra', 'Unicorn') 0.95 26 2 $late @('Alphahide', 'Mantle')),
    (Build "Moon Lord fight, 13: 4 Hydras+1, Primeval+Mntl" @('Hydra', 'Hydra', 'Hydra', 'Hydra', 'Unicorn') 1.15 50 2 $late @('Primeval', 'Mantle')),
    (Build "After Moon Lord, 15: 5 Star Dragons, Pr.+Cov" @('StarDragon', 'StarDragon', 'StarDragon', 'StarDragon', 'StarDragon') 1.35 50 3 $full @('Primeval', 'Covenant'))
)

$ruleSets = [ordered]@{
    # As steps 4 to 8 left it: x1.6 at every tier, a primal fan's every shot at the form's strength, the
    # WILD HUNT unbounded.
    "before" = @{ DamageMult = @(1.6, 1.6, 1.6); Durations = $codeDurations; Rests = $codeRests; FanForm = $true; MaxChains = -1
                  FillPerBleeding = $P.FillPerBleeding; FillPerPrey = $P.FillPerPrey; Turned = @(1, 2, 999) }
    # Step 9, the game's now (read off PrimalFormRules): the fewer turn, the stronger each; a fan's shots
    # are plain ones; the WILD HUNT goes on once.
    "now"    = @{ DamageMult = @($P.AwakenedDamageMult, $P.DeepenedDamageMult, $P.PerfectedDamageMult); Durations = $codeDurations
                  Rests = $codeRests; FanForm = $false; MaxChains = $P.WildHuntChains
                  FillPerBleeding = $P.FillPerBleeding; FillPerPrey = $P.FillPerPrey; Turned = @(1, 2, 999) }
}

$scenes = [ordered]@{
    "a lone boss"                   = @{ Bleeding = 1; PreyTicks = 0 }
    "a boss and adds (a prey / 4 s)" = @{ Bleeding = 3; PreyTicks = 240 }
    "a crowd (a prey every second)" = @{ Bleeding = 4; PreyTicks = 60 }
}

$names = if ($Rules -eq "both") { @($ruleSets.Keys) } else { @($Rules -split ",") }
foreach ($name in $names) {
    $r = $ruleSets[$name]
    ""
    "rules: $name (form x$(($r.DamageMult | % { '{0:0.##}' -f $_ }) -join '/'), $(($r.Durations | % { $_ / 60 }) -join '/') s, rest $(($r.Rests | % { $_ / 60 }) -join '/') s, +$($r.FillPerBleeding) a bleeding foe a second; on a lone boss, without the WILD HUNT)"
    "{0,-50} {1,6} {2,6} {3,6} {4,6} {5,5} {6,5} {7,6} {8,5} {9,6}" -f "build", "never", "well", "gain", "uptime", "forms", "turn", "x form", "fill", "form"
    foreach ($b in $builds) {
        $never = Run $b "never" $r $scenes["a lone boss"] $false
        $well = Run $b "well" $r $scenes["a lone boss"] $false
        "{0,-50} {1,6:0} {2,6:0} {3,5:0}% {4,5:0}% {5,5} {6,5} {7,6:0.00} {8,4:0.0}s {9,5:0}s" -f $b.Name, $never.DPS, $well.DPS, (100 * ($well.DPS / $never.DPS - 1)), (100 * $well.Uptime), $well.Forms, $well.Turned, $well.FormDamage, $well.FillSeconds, ($well.Duration / 60.0)
    }

    # THE WILD HUNT, where prey die: the two last builds, with and without the keystone.
    ""
    "  the WILD HUNT ($name; uptime of the form, without -> with the keystone, and how many prey refill the bar during a form)"
    foreach ($b in $builds[3..4]) {
        foreach ($sceneName in $scenes.Keys) {
            $without = Run $b "well" $r $scenes[$sceneName] $false
            $with = Run $b "well" $r $scenes[$sceneName] $true
            "  {0,-48} {1,-33} {2,4:0}% -> {3,4:0}%  ({4} prey)" -f $b.Name, $sceneName, (100 * $without.Uptime), (100 * $with.Uptime), $with.PreyPerForm
        }
    }
}

# --- 3. THEIR LIFE (section 8: "a boss fight should ask for healing, but they should not all faint in ten
# seconds"). Not ticked: the leader of each build, its life (TamingRules.MaxLife: your life x its size's
# share x +3% a level, x Thick Hide / the Alphahide set / the Collar's line), against the body of a vanilla
# boss of its stage (tools\xnbdump --npcstats, 1.4.4.9: Spazmatism 50, Plantera 50, Golem 72, Duke Fishron
# 100) less half its own defense, a blow every HurtImmuneTicks while it touches the boss. Expert doubles a
# body's damage (the game mode's enemy damage; not re-read from the DLL). The tamer whip of the stage heals
# its share of the creature's life a swing (x Mending Lash, + the Alphahide set), on half the swings
# (estimate: the creature is not always under the lash). Your life: 500.
$lifeShares = @{ Small = (Const $tr 'SmallLifeShare'); Normal = (Const $tr 'NormalLifeShare'); Large = (Const $tr 'LargeLifeShare'); Huge = (Const $tr 'HugeLifeShare') }
$perLevel = Const $tr 'LifePerLevel'
$thick = Const $tr 'ThickHideLife'
$mending = Const $tr 'MendingLashMult'
$defenses = @{ Griffin = 20; Manticore = 32; Hydra = 40; StarDragon = 60 }   # the NPCs tamed (Content\NPCs\Mythic)
$fights = @(
    @{ Build = 0; Boss = 'Spazmatism'; Body = 50; Whip = 'Beastcaller'; Heal = (Const $tr 'BeastcallerHeal'); Use = 26 }
    @{ Build = 1; Boss = 'Plantera'; Body = 50; Whip = 'Beastcaller'; Heal = (Const $tr 'BeastcallerHeal'); Use = 26 }
    @{ Build = 2; Boss = 'Golem'; Body = 72; Whip = 'Wildmend'; Heal = (Const $tr 'WildmendHeal'); Use = 24 }
    @{ Build = 3; Boss = 'Duke Fishron'; Body = 100; Whip = 'Wildmend'; Heal = (Const $tr 'WildmendHeal'); Use = 24 }
)
""
foreach ($immune in 40, (Const $tr 'HurtImmuneTicks')) {
""
"  their life, a blow every $immune ticks$(if ($immune -eq 40) { ' (before step 9)' } else { ' (now)' }) (the leader; seconds to faint while it touches the boss all the time -- classic / Expert -- and the tamer whip's heal)"
"  {0,-48} {1,-13} {2,5} {3,10} {4,13} {5,13} {6,16}" -f "build", "boss", "life", "blow c/E", "faint c/E", "in form c/E", "whip heal a s"
foreach ($fight in $fights) {
    $b = $builds[$fight.Build]; $s = $species[$b.Pack[0]]; $t = $b.Tree
    $share = if ($s.Slots -lt 1) { $lifeShares.Small } elseif ($s.Slots -gt 2) { $lifeShares.Huge } elseif ($s.Slots -gt 1) { $lifeShares.Large } else { $lifeShares.Normal }
    $level = [Math]::Ceiling($s.MaxLevel / 2)
    $lifeMult = $(if ($t -contains "Thick Hide") { 1 + $thick } else { 1.0 }) + $(if ($b.Gear.Parts -contains 'Alphahide') { 0.20 } else { 0.0 }) +
                $(if (@($b.Gear.Parts | ? { $_ -in 'Collar', 'Mantle', 'Covenant' }).Count -gt 0) { 0.10 } else { 0.0 })
    $life = [Math]::Round(500 * $share * (1 + ($level - 1) * $perLevel) * $lifeMult)
    $formLife = if ($t -contains "Ironhide Form") { $P.IronhideLifeMult } else { $P.LifeMult }
    $times = foreach ($mode in 1, 2) {
        $blow = [Math]::Max(1, $fight.Body * $mode - [Math]::Floor($defenses[$s.Id] / 2))
        $hits = [Math]::Ceiling($life / $blow); $formHits = [Math]::Ceiling($life / [Math]::Max(1, [Math]::Ceiling($blow / $formLife)))
        @{ Blow = $blow; Faint = ($hits - 1) * $immune / 60.0; Form = ($formHits - 1) * $immune / 60.0 }
    }
    $healMult = $(if ($t -contains "Mending Lash") { $mending } else { 1.0 }) + $(if ($b.Gear.Parts -contains 'Alphahide') { 0.30 } else { 0.0 })
    $heal = $life * $fight.Heal * $healMult * (60.0 / $fight.Use) * 0.5
    "  {0,-48} {1,-13} {2,5} {3,4}/{4,-5} {5,5:0.0}/{6,4:0.0}s {7,6:0.0}/{8,5:0.0}s {9,6:0} ({10}, vs {11:0}/{12:0} taken)" -f $b.Name, $fight.Boss, $life,
        $times[0].Blow, $times[1].Blow, $times[0].Faint, $times[1].Faint, $times[0].Form, $times[1].Form, $heal, $fight.Whip,
        ($times[0].Blow * 60.0 / $immune), ($times[1].Blow * 60.0 / $immune)
}
}

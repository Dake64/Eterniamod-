$ErrorActionPreference = "Stop"

# A vanilla debuff put on an ENEMY must be one an enemy reacts to (D-043: what a weapon promises, it
# does; an effect on an NPC is an NPC buff). Many of vanilla's debuffs are PLAYER debuffs -- Slow,
# Chilled, Frozen, Electrified, Bleeding... -- and NPC.AddBuff takes them without a word: the icon
# shows over the foe (EnemyDebuffDisplayGlobalNPC) and nothing happens. The Glacial Shield's "slows"
# was one of them until 2026-12-06; it now uses the mod's own chill (ElementalChill).
#
# The buffs an NPC reacts to in Terraria 1.4.4.9: each sets a flag in NPC.UpdateNPC_BuffSetFlags
# (read with `dotnet run --project tools\xnbdump -- --il Terraria.NPC UpdateNPC_BuffSetFlags`,
# 2026-12-06). A vanilla debuff not listed here does nothing to a foe: use the mod's own
# (ElementalChill / ElementalFrozen for cold, Electrified for -8 defense, BleedDebuff for bleeding)
# -- or, if vanilla really does handle it somewhere else (whip tags are read in the hit code),
# check that in tModLoader.dll and add it here with the source.
$npcReacts = @(
    'Poisoned', 'OnFire', 'Confused', 'CursedInferno', 'Frostburn', 'Ichor', 'Venom', 'Midas',
    'Wet', 'Lovestruck', 'Stinky', 'Slimed', 'SoulDrain', 'ShadowFlame', 'DryadsWard',
    'BoneJavelin', 'StardustMinionBleed', 'DryadsWardDebuff', 'Daybreak', 'BetsysCurse', 'Oiled',
    'ScytheWhipEnemyDebuff', 'GelBalloonBuff', 'OnFire3', 'Frostburn2', 'TentacleSpike',
    'BloodButcherer', 'Shimmer'
)

# Known uses still waiting for the owner's word (docs/PENDIENTES_Y_RIESGOS.md, "Efectos de jugador
# puestos a enemigos"). Each leaves this list when it is fixed; a listed one that is already gone
# fails the test, so the list never goes stale.
$pending = @(
    # Archer: the Frostpiercer's chill and its Perfect Shot freeze
    'Content\Items\Weapons\Ranger\Frostpiercer.cs:Chilled'
    'Content\Items\Weapons\Ranger\Frostpiercer.cs:Frozen'
    # Virtuoso: the slow of its skill (it confuses too, and that works)
    'Content\Players\VirtuosoPlayer.cs:Slow'
    # Advanced Summoner: the Construct's slow, the Sentinel's shock (step 5 of D-052)
    'Content\Projectiles\Summoner\ArcaneConstructMinion.cs:Slow'
    'Content\Projectiles\Summoner\ArcSentinelMinion.cs:Electrified'
    # Beast Tamer: the bear's and the boar's slow, the bleeding of three beasts and three whips
    'Content\Projectiles\Summoner\BearMinion.cs:Slow'
    'Content\Projectiles\Summoner\BoarMinion.cs:Slow'
    'Content\Projectiles\Summoner\RaptorMinion.cs:Bleeding'
    'Content\Projectiles\Summoner\SabertoothMinion.cs:Bleeding'
    'Content\Projectiles\Summoner\WyvernMinion.cs:Bleeding'
    'Content\Projectiles\Summoner\BloodfangWhipProjectile.cs:Bleeding'
    'Content\Projectiles\Summoner\FeralWhipProjectile.cs:Bleeding'
    'Content\Projectiles\Summoner\SavageWhipProjectile.cs:Bleeding'
    # Tech Summoner: the Tesla and Omega drones' lasers, and the Omega whip
    'Content\Projectiles\Summoner\TeslaDrone.cs:Electrified'
    'Content\Projectiles\Summoner\OmegaDrone.cs:Electrified'
    'Content\Projectiles\Summoner\OmegaWhipProjectile.cs:Electrified'
)

$repoRoot = Split-Path -Parent $PSScriptRoot
$content = Join-Path $repoRoot "Content"

# Who receives the buff: an NPC or a Player, from the receiver's own declaration before the call.
function Receiver-Kind($text, $at, $receiver) {
    if ($receiver -match '^Main\.npc\[' -or $receiver -eq 'NPC') { return 'NPC' }
    if ($receiver -match '^Main\.player\[' -or $receiver -eq 'Main.LocalPlayer' -or $receiver -eq 'Player') { return 'Player' }
    $before = $text.Substring(0, $at)
    $decl = [regex]::Matches($before, "\b(NPC|Player)\s+$([regex]::Escape($receiver))\b")
    if ($decl.Count -eq 0) { return $null }
    $decl[$decl.Count - 1].Groups[1].Value
}

$found = @()
$checked = 0
foreach ($file in Get-ChildItem $content -Recurse -Filter *.cs) {
    $text = Get-Content -Raw $file.FullName
    $relative = $file.FullName.Substring($repoRoot.Length + 1)

    foreach ($m in [regex]::Matches($text, '([\w\.]+(?:\[[^\]]*\])?)\.AddBuff\(\s*BuffID\.(\w+)')) {
        $kind = Receiver-Kind $text $m.Index $m.Groups[1].Value
        if ($null -eq $kind) {
            throw "$relative gives BuffID.$($m.Groups[2].Value) to '$($m.Groups[1].Value)', and this test cannot tell whether that is an NPC or a Player: teach Receiver-Kind."
        }
        if ($kind -ne 'NPC') { continue }
        $checked++
        if ($npcReacts -notcontains $m.Groups[2].Value) { $found += "${relative}:$($m.Groups[2].Value)" }
    }

    # The drones' lasers hand their debuff to the foe they hit (DroneLaser.OnHitNPC).
    foreach ($m in [regex]::Matches($text, '\bDebuffType\s*=\s*BuffID\.(\w+)')) {
        $checked++
        if ($npcReacts -notcontains $m.Groups[1].Value) { $found += "${relative}:$($m.Groups[1].Value)" }
    }
}

$found = @($found | Sort-Object -Unique)
$new = @($found | Where-Object { $pending -notcontains $_ })
$stale = @($pending | Where-Object { $found -notcontains $_ })

if ($new.Count -gt 0) {
    throw ("A vanilla PLAYER debuff is put on an enemy, where it does nothing: " + ($new -join ', ') +
        ". Use the mod's own NPC debuff (see the list at the top of this test).")
}
if ($stale.Count -gt 0) {
    throw ("Fixed, so take it off the pending list: " + ($stale -join ', '))
}

Write-Host "NPC debuff source smoke test passed ($checked vanilla debuffs on enemies checked; $($pending.Count) pending the owner's word)."

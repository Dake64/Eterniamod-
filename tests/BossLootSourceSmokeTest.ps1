$ErrorActionPreference = "Stop"

# THE PROTOTYPES' LOOT (2026-12-11, D-059). The two bosses drop what a vanilla boss drops, laid out
# the way vanilla lays it out (ExampleMod's MinionBossBody, read on tModLoader's stable branch):
#
#   - a trophy, 1 in 10, in every mode;
#   - outside Expert, the spoils loose (PrototypeBoss.Spoils) and the mask 1 in 7;
#   - in Expert and Master, a Treasure Bag instead, one per player, holding the SAME spoils (it asks
#     the boss for them, so the two can never drift apart), the mask at the same odds and the coins;
#   - in Master, the relic: a gold statue floating over a pedestal.
#
# Before this the Prototypes dropped their spoils loose in every mode and had none of the four.
# The art is tools/gen_bossloot.ps1's, at vanilla's sizes (measured off the game's own textures).

Add-Type -AssemblyName System.Drawing
$repoRoot = Split-Path -Parent $PSScriptRoot
function Read-Source($rel) { Get-Content -Raw (Join-Path $repoRoot $rel) }

$base = Read-Source "Content\NPCs\Bosses\PrototypeBoss.cs"
$loot = [regex]::Match($base, '(?s)public override void ModifyNPCLoot\(NPCLoot npcLoot\)\s*\{(.*?)\n        \}').Groups[1].Value
if (-not $loot) { throw "PrototypeBoss should lay out its loot in ModifyNPCLoot." }

# --- 1. The layout, in vanilla's order ------------------------------------------------------
$order = @(
    'npcLoot.Add(ItemDropRule.Common(TrophyType, TrophyChance));',
    'new LeadingConditionRule(new Conditions.NotExpert())',
    'classic.OnSuccess(ItemDropRule.Common(MaskType, MaskChance));',
    'foreach (IItemDropRule rule in Spoils())',
    'npcLoot.Add(classic);',
    'npcLoot.Add(ItemDropRule.BossBag(BagType));',
    'npcLoot.Add(ItemDropRule.MasterModeCommonDrop(RelicType));')
$at = -1
foreach ($line in $order) {
    $next = $loot.IndexOf($line)
    if ($next -lt 0) { throw "PrototypeBoss.ModifyNPCLoot is missing: $line" }
    if ($next -lt $at) { throw "PrototypeBoss.ModifyNPCLoot is out of vanilla's order at: $line" }
    $at = $next
}
if ($loot -match 'npcLoot\.Add\(rule\)') {
    throw "The spoils must fall loose only outside Expert (inside the NotExpert rule); in Expert they are in the bag."
}
if ($base -notmatch 'public const int TrophyChance = 10;' -or $base -notmatch 'public const int MaskChance = 7;') {
    throw "Vanilla's odds: the trophy 1 in 10, the mask 1 in 7."
}
if ($base -match 'ConfigureLoot') {
    throw "ConfigureLoot is gone: each boss gives its Spoils() and its four loot items instead."
}

# --- 2. Each boss names its own four items and its spoils -----------------------------------
foreach ($n in '01', '02') {
    $boss = Read-Source "Content\NPCs\Bosses\Prototype$n.cs"
    foreach ($kind in 'Bag', 'Mask', 'Trophy', 'Relic') {
        if ($boss -notmatch "public override int ${kind}Type => ModContent\.ItemType<Prototype$n$kind>\(\);") {
            throw "Prototype-$n should name its own $kind (Prototype$n$kind)."
        }
    }
    if ($boss -notmatch 'public override IItemDropRule\[\] Spoils\(\) => new IItemDropRule\[\]') {
        throw "Prototype-$n should give its spoils as fresh rules (a rule belongs to one loot table)."
    }
}

# --- 3. The bag holds the same spoils ---------------------------------------------------------
$bag = Read-Source "Content\Items\Bosses\Loot\PrototypeBag.cs"
foreach ($needle in @(
    'ItemID.Sets.BossBag[Type] = true;',
    'ItemID.Sets.PreHardmodeLikeBossBag[Type] = PreHardmode;',
    'Item.expert = true;',
    'public override bool CanRightClick() => true;',
    'ItemDropRule.NotScalingWithLuck(boss.MaskType, PrototypeBoss.MaskChance)',
    'foreach (IItemDropRule rule in boss.Spoils())',
    'ItemDropRule.CoinsBasedOnNPCValue(ModContent.NPCType<TBoss>())')) {
    if ($bag.IndexOf($needle) -lt 0) { throw "PrototypeBag is missing: $needle" }
}
if ((Read-Source "Content\Items\Bosses\Loot\Prototype01Bag.cs") -notmatch 'PrototypeBag<Prototype01>[\s\S]*PreHardmode => true;') {
    throw "Prototype-01's bag is a pre-Hardmode bag."
}
if ((Read-Source "Content\Items\Bosses\Loot\Prototype02Bag.cs") -notmatch 'PrototypeBag<Prototype02>[\s\S]*PreHardmode => false;') {
    throw "Prototype-02's bag is a Hardmode bag."
}

# --- 4. The masks, the trophies, the relics -------------------------------------------------
$mask = Read-Source "Content\Items\Bosses\Loot\PrototypeMask.cs"
if ($mask -notmatch 'ArmorIDs\.Head\.Sets\.DrawHead\[slot\] = false;' -or $mask -notmatch 'Item\.vanity = true;') {
    throw "A Prototype mask is vanity and hides the wearer's head (a full mask)."
}
foreach ($n in '01', '02') {
    if ((Read-Source "Content\Items\Bosses\Loot\Prototype${n}Mask.cs") -notmatch '\[AutoloadEquip\(EquipType\.Head\)\]\s*public class Prototype\d\dMask : PrototypeMask') {
        throw "Prototype${n}Mask should autoload its head sheet (Prototype${n}Mask_Head.png)."
    }
}
$i = 0
foreach ($n in '01', '02') {
    foreach ($kind in 'Trophy', 'Relic') {
        if ((Read-Source "Content\Items\Bosses\Loot\Prototype$n$kind.cs") -notmatch "protected override int Style => $i;") {
            throw "Prototype$n$kind places style $i of the shared $kind tile."
        }
    }
    $i++
}
$trophy = Read-Source "Content\Tiles\Furniture\PrototypeTrophy.cs"
if ($trophy -notmatch 'TileObjectData\.Style3x3Wall' -or $trophy -notmatch 'StyleHorizontal = true;') {
    throw "The trophy is a 3x3 wall tile, its styles side by side."
}
$relic = Read-Source "Content\Tiles\Furniture\PrototypeRelic.cs"
foreach ($needle in @('TileObjectData.Style3x4', 'AddSpecialPoint(i, j, TileDrawing.TileCounterType.CustomNonSolid)',
                      'public override void SpecialDraw(', '"ETERNIA/Content/Tiles/Furniture/PrototypeRelic_Relic"', 'public const int Statues = 2;')) {
    if ($relic.IndexOf($needle) -lt 0) { throw "PrototypeRelic is missing: $needle" }
}
if ((Read-Source "Content\Items\Bosses\Loot\PrototypeRelicItem.cs") -notmatch 'Item\.master = true;') {
    throw "A relic is a Master Mode item."
}

# --- 5. The art: every piece at vanilla's size ------------------------------------------------
if (-not (Test-Path (Join-Path $repoRoot "tools\gen_bossloot.ps1"))) { throw "tools\gen_bossloot.ps1 draws the loot." }
$sizes = [ordered]@{}
foreach ($n in '01', '02') {
    $sizes["Content\Items\Bosses\Loot\Prototype${n}Bag.png"] = '32x32'
    $sizes["Content\Items\Bosses\Loot\Prototype${n}Mask.png"] = '32x32'
    $sizes["Content\Items\Bosses\Loot\Prototype${n}Mask_Head.png"] = '40x1120'
    $sizes["Content\Items\Bosses\Loot\Prototype${n}Trophy.png"] = '34x32'
    $sizes["Content\Items\Bosses\Loot\Prototype${n}Relic.png"] = '32x50'
}
$sizes["Content\Tiles\Furniture\PrototypeTrophy.png"] = '108x54'
$sizes["Content\Tiles\Furniture\PrototypeRelic.png"] = '54x144'
$sizes["Content\Tiles\Furniture\PrototypeRelic_Relic.png"] = '50x100'
foreach ($entry in $sizes.GetEnumerator()) {
    $path = Join-Path $repoRoot $entry.Key
    if (-not (Test-Path $path)) { throw "$($entry.Key) is missing; run tools\gen_bossloot.ps1." }
    $img = [System.Drawing.Image]::FromFile($path)
    $size = "$($img.Width)x$($img.Height)"; $img.Dispose()
    if ($size -ne $entry.Value) { throw "$($entry.Key) is $size; vanilla's piece is $($entry.Value)." }
}

# --- 6. Their names ---------------------------------------------------------------------------
$hjson = Get-Content -Raw (Join-Path $repoRoot "en-US.hjson")
foreach ($n in '01', '02') {
    foreach ($kind in 'Bag', 'Mask', 'Trophy', 'Relic') {
        $flat = $hjson -match "\bPrototype$n$kind\.DisplayName:"
        $block = $hjson -match "(?ms)\bPrototype$n${kind}:\s*\{[^}]*DisplayName:"
        if (-not ($flat -or $block)) { throw "en-US.hjson should name Prototype$n$kind." }
    }
    if ($hjson -notmatch "(?ms)\bPrototype${n}Bag:\s*\{[^}]*CommonItemTooltip\.RightClickToOpen") {
        throw "Prototype-$n's bag should say 'Right click to open', as vanilla's do."
    }
}

Write-Host "Boss loot source smoke test passed (bag, mask, trophy and relic for both Prototypes)."

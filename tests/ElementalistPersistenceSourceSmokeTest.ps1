$ErrorActionPreference = "Stop"

# The Elementalist's save. Since 2026-10-01 the element is the TREE's (the chain of the Elemental
# branch fed most, ElementalistPlayer.ElementFromTree), so only the mastery of each of the four
# elements is saved. A save from before carries Ice's mastery: it is Water's now. Lightning's
# mastery and the saved CurrentElement are left behind.

$repoRoot = Split-Path -Parent $PSScriptRoot
$elementalistPath = Join-Path $repoRoot "Content\Players\ElementalistPlayer.cs"
$content = Get-Content -Raw $elementalistPath

foreach ($field in @("FireAffinity", "WaterAffinity", "WindAffinity", "EarthAffinity")) {
    if ($content -notmatch "tag\[`"$field`"\]\s*=\s*$field;") {
        throw "ElementalistPlayer.SaveData should persist $field."
    }

    if ($content -notmatch "$field\s*=\s*tag\.ContainsKey\(`"$field`"\)") {
        throw "ElementalistPlayer.LoadData should restore $field with a backwards-compatible default."
    }
}

if ($content -notmatch 'WaterAffinity = tag\.ContainsKey\("WaterAffinity"\) \? tag\.GetInt\("WaterAffinity"\)\s*: tag\.ContainsKey\("IceAffinity"\) \? tag\.GetInt\("IceAffinity"\) : 0;') {
    throw "A save from before 2026-10-01 carries Ice's mastery: LoadData must hand it to Water."
}

if ($content -match 'tag\["(LightningAffinity|IceAffinity|CurrentElement)"\]\s*=') {
    throw "ElementalistPlayer must not save Lightning's mastery, Ice's, or an element: the element is the tree's."
}

if ($content -match "public int CurrentElement") {
    throw "The element is read from the tree every tick (ElementFromTree), not kept in a saved field."
}

if ($content -notmatch "using Terraria\.ModLoader\.IO;") {
    throw "ElementalistPlayer should import Terraria.ModLoader.IO for TagCompound persistence."
}

Write-Host "Elementalist persistence source smoke test passed."

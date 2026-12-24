$ErrorActionPreference = "Stop"

# THE PASSIVE TREE AS A SPIRAL (D-073, 2026-12-23). Owner, on the old tree: "lo siento muy basico y
# hay varios iconos q salen del margen". Its cards were so wide that no zoom showed a whole Soul.
#
# This test does not read the layout, it RUNS it: it compiles Content/Passives/PassiveTreeLayout.cs
# and lays out the real nodes of the four Souls (names, costs, rings), then asks what a player would:
#   - no node or name touches another, in any branch or between branches;
#   - zoomed all the way out, every Soul's whole tree fits the page's canvas (664x534);
#   - every branch finds a place for its ribbon, near and far, over nobody.
# A new node, a longer name or another cost that breaks it fails here, before the owner sees it.
$repoRoot = Split-Path -Parent $PSScriptRoot
$layoutPath = Join-Path $repoRoot "Content\Passives\PassiveTreeLayout.cs"
$registry = [IO.File]::ReadAllText((Join-Path $repoRoot "Content\Passives\PassiveRegistry.cs"))

Add-Type -TypeDefinition ([IO.File]::ReadAllText($layoutPath)) -Language CSharp

$P = [Eternia.Content.Passives.PassiveTreeLayout]
$ns = 'Eternia.Content.Passives.PassiveTreeLayout'

# --- the drawing and the geometry agree on how big each shape is -------------
$generator = [IO.File]::ReadAllText((Join-Path $repoRoot "tools\gen_passive_tree.js"))
foreach ($shape in @('Small', 'Strong', 'Master', 'Keystone', 'Core')) {
    $drawn = [regex]::Match($generator, 'name: "' + $shape + '", inside: \w+, r: (\d+)')
    if (-not $drawn.Success) { throw "tools/gen_passive_tree.js should draw the shape $shape." }
    $laid = $P::RadiusOf([Enum]::Parse(("$ns+Shape" -as [type]), $shape))
    if ($laid -ne 2 * [int]$drawn.Groups[1].Value) { throw "$shape is laid out with radius $laid but drawn with $(2 * [int]$drawn.Groups[1].Value)." }
}

# --- the real nodes ----------------------------------------------------------
$titles = [regex]::Matches([regex]::Match($registry, '(?s)MasteryTitles =\s*\{(.*?)\};').Groups[1].Value, '"([^"]+)"') | ForEach-Object { $_.Groups[1].Value }
$keystones = @{}
foreach ($m in [regex]::Matches([regex]::Match($registry, '(?s)string KeystoneName\(.*?\n        \}').Value, '"(\w+)" => "([^"]+)"')) { $keystones[$m.Groups[1].Value] = $m.Groups[2].Value }
$target = [int][regex]::Match($registry, 'const int BranchTarget = (\d+);').Groups[1].Value

$souls = [ordered]@{
    Warrior = @('Bleed', 'Combo', 'Defense'); Mage = @('Elemental', 'Curse', 'Infinity')
    Ranger = @('Energy', 'Bow', 'Gun'); Summoner = @('Beast', 'Fusion', 'Tech')
}

# PassiveRegistry.TierSize, in the test's words: how many nodes ring t of a branch holds.
function Get-RingSize([int]$style, [int]$t) {
    $phase = $t % 6
    if ($phase -eq 4) { return 3 }
    if ($phase -eq 3 -or $phase -eq 5) { return 1 }
    switch ($style) {
        0 { if ($t % 2 -eq 0) { return 1 } else { return 2 } }
        1 { if ($t -ge 2 -and $t % 2 -eq 0) { return 2 } else { return 1 } }
        2 { if ($t % 3 -eq 1) { return 2 } else { return 1 } }
        default { if ($t % 3 -eq 2) { return 2 } else { return 1 } }
    }
}

# A name under its node, as PassiveUI.SplitName cuts it. 5.9 px a letter is the game's font at 0.62.
function Get-Label([string]$name, [string]$affinity) {
    if ($name.StartsWith("$affinity ")) { $name = $name.Substring($affinity.Length + 1) }
    $wide = $name.Length; $lines = 1
    if ($name.Length -gt 9) {
        for ($i = 0; $i -lt $name.Length; $i++) {
            if ($name[$i] -eq ' ') { $w = [Math]::Max($i, $name.Length - $i - 1); if ($w -lt $wide) { $wide = $w; $lines = 2 } }
        }
    }
    return @([int][Math]::Ceiling($wide * 5.9), ($lines * 14))
}

$spotType = "$ns+Spot" -as [type]
$boxType = "$ns+Box" -as [type]

foreach ($soul in $souls.Keys) {
    $body = [regex]::Match($registry, "(?s)List<PassiveNode> ${soul}Passives =\s*new List<PassiveNode>\(\)\s*\{(.*?)\n\};").Groups[1].Value
    if ([string]::IsNullOrEmpty($body)) { throw "Could not read the ${soul}Passives list." }

    $all = @(); $branch = 0

    foreach ($affinity in $souls[$soul]) {
        $nodes = @(foreach ($m in [regex]::Matches($body, 'new PassiveNode\(\s*"([^"]+)",\s*"(?:[^"\\]|\\.)*"(?:\s*\+\s*"(?:[^"\\]|\\.)*")*,\s*(\d+),\s*"([^"]+)",[^)]*\)(?:\s*\{\s*Tier = (\d+))?')) {
            if ($m.Groups[3].Value -eq $affinity) {
                @{ Name = $m.Groups[1].Value; Cost = [int]$m.Groups[2].Value; Minor = $false; Key = $false; Tier = $(if ($m.Groups[4].Success) { [int]$m.Groups[4].Value } else { -1 }) }
            }
        })
        if ($nodes.Count -lt 5) { throw "Only $($nodes.Count) nodes read for ${affinity}: the test no longer understands the registry." }

        $explicit = $nodes[0].Tier -ge 0
        $step = 0
        while ($nodes.Count -lt $target - 1) {
            $nodes += @{ Name = "$affinity $($titles[$step % $titles.Count])"; Cost = 1; Minor = $true; Key = $false; Tier = $(if ($explicit) { $nodes[-1].Tier + 1 } else { -1 }) }; $step++
        }
        $nodes += @{ Name = $keystones[$affinity]; Cost = 8; Minor = $false; Key = $true; Tier = $(if ($explicit) { $nodes[-1].Tier + 1 } else { -1 }) }

        $rings = New-Object "System.Collections.Generic.List[System.Collections.Generic.List[$ns+Spot]]"
        $steps = New-Object 'System.Collections.Generic.List[float]'
        $style = 0; foreach ($c in $affinity.ToCharArray()) { $style += [int]$c }; $style = $style % 4
        $at = 0; $t = 0

        while ($at -lt $nodes.Count) {
            $count = if ($explicit) { @($nodes | Where-Object { $_.Tier -eq $nodes[$at].Tier }).Count } else { Get-RingSize $style $t }
            $ring = New-Object "System.Collections.Generic.List[$ns+Spot]"
            $steps.Add($(if ($nodes[$at].Key) { 66 } else { 50 }))
            for ($j = 0; $j -lt $count -and $at -lt $nodes.Count; $j++, $at++) {
                $n = $nodes[$at]; $label = Get-Label $n.Name $affinity
                $spot = $spotType::new($P::ShapeOf($n.Cost, $n.Minor, $n.Key), $label[0], $label[1])
                $ring.Add($spot)
                $all += @{ Name = $n.Name; Spot = $spot; Branch = $affinity }
            }
            $rings.Add($ring); $t++
        }

        $P::PlaceBranch($rings, $steps, $P::AngleOf($branch, 3), $P::HubRadius, $P::LaneSpacing)
        $branch++
    }

    if ($all.Count -ne 3 * $target) { throw "$soul should lay out $(3 * $target) nodes, not $($all.Count)." }

    # --- nothing touches anything ---
    $near = New-Object "System.Collections.Generic.List[$ns+Box]"
    $far = New-Object "System.Collections.Generic.List[$ns+Box]"
    $keep = $P::CoreKeepOut
    $core = $boxType::new(-$keep, -$keep, $keep, $keep)
    $near.Add($core); $far.Add($core)

    for ($i = 0; $i -lt $all.Count; $i++) {
        $a = $all[$i].Spot; $aBody = $a.Body; $aLabel = $a.Label
        if ($a.X % 2 -ne 0 -or $a.Y % 2 -ne 0) { throw "$($all[$i].Name) sits off the 2-pixel grid of the art." }
        if ($core.Hits($aBody, 0)) { throw "${soul}: $($all[$i].Name) lies on the core." }
        for ($j = $i + 1; $j -lt $all.Count; $j++) {
            $b = $all[$j].Spot
            if ([Math]::Abs($a.X - $b.X) -gt 160 -or [Math]::Abs($a.Y - $b.Y) -gt 140) { continue }
            $bBody = $b.Body; $bLabel = $b.Label
            if ($aBody.Hits($bBody, 0) -or $aBody.Hits($bLabel, 0) -or $aLabel.Hits($bBody, 0) -or $aLabel.Hits($bLabel, 0)) {
                throw "${soul}: $($all[$i].Name) and $($all[$j].Name) overlap."
            }
        }
        $near.Add($aBody); $near.Add($aLabel); $far.Add($aBody)
    }

    # --- the far view holds the whole tree ---
    $spots = New-Object "System.Collections.Generic.List[$ns+Spot]"
    foreach ($n in $all) { $spots.Add($n.Spot) }
    $bounds = $P::BoundsOf($spots)
    $wide = ($bounds.Right - $bounds.Left) * 0.5; $tall = ($bounds.Bottom - $bounds.Top) * 0.5
    if ($wide -gt 652 -or $tall -gt 522) { throw "${soul}: zoomed out the tree is ${wide}x${tall}, and the page shows 664x534." }

    # --- every ribbon has a place ---
    $midX = ($bounds.Left + $bounds.Right) / 2; $midY = ($bounds.Top + $bounds.Bottom) / 2
    $farLimits = $boxType::new($midX - 652, $midY - 522, $midX + 652, $midY + 450)
    $nearLimits = $boxType::new($bounds.Left - 200, $bounds.Top - 60, $bounds.Right + 200, $bounds.Bottom + 60)
    foreach ($affinity in $souls[$soul]) {
        $own = @($all | Where-Object { $_.Branch -eq $affinity })
        foreach ($view in @(@('near', $near, 190, 28, $own[0].Spot, $nearLimits), @('far', $far, 184, 52, $own[16].Spot, $farLimits))) {
            $x = 0; $y = 0
            if (-not $P::FindFree($view[1], $view[2], $view[3], $view[4].X, $view[4].Y, $view[5], [ref]$x, [ref]$y)) { throw "${soul}: the $affinity ribbon finds no place in the $($view[0]) view." }
            $view[1].Add($boxType::new($x, $y, $x + $view[2], $y + $view[3]))
        }
    }

    Write-Host "  ${soul}: $($all.Count) nodes, ${wide}x${tall} from afar."
}

Write-Host "Passive tree layout smoke test passed."

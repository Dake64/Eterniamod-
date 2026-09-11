$ErrorActionPreference = "Stop"

# 18 of the 22 buffs had no icon of their own: the 14 potion buffs showed the Empty Soul, the
# three minion buffs the Summoner Soul, Soul Violation reused Soul Less. tools/gen_buffs.ps1
# draws them at vanilla's buff format (32x32, 2x2 blocks, measured off Buff_1..25). This pins:
# every concrete buff has its own PNG, the generated ones are 32x32 and 2x2-pure, and no two
# buffs share an image (the buff bar has to tell them apart).

Add-Type -AssemblyName System.Drawing
$repoRoot = Split-Path -Parent $PSScriptRoot
$buffs = Join-Path $repoRoot "Content\Buffs"

$generated = @('BleedDebuff','SoulLessDebuff','WarriorsBrewBuff','ArcanistsBrewBuff','HuntersBrewBuff','PackleadersBrewBuff','BattleTonicBuff','GrandBattleTonicBuff',
  'WardingTonicBuff','CoolantDraughtBuff','AdrenalineDraughtBuff','FocusDraughtBuff','WarcryDraughtBuff','BloodlustDraughtBuff',
  'OverdriveDraughtBuff','EternalFeastBuff','BeastMinionBuff','LegionMinionBuff','DroneMinionBuff','SoulViolationDebuff')

$signatures = @{}
Get-ChildItem $buffs -Filter *.cs | ForEach-Object {
    $src = Get-Content -Raw $_.FullName
    if ($src -match 'abstract class') { return }
    $n = $_.BaseName
    $png = Join-Path $buffs ($n + ".png")
    if (-not (Test-Path $png)) { throw "$n has no icon ($n.png)." }
    if ($src -match 'override\s+string\s+Texture') { throw "$n overrides Texture instead of drawing its own icon." }
    $img = [System.Drawing.Image]::FromFile($png); $bmp = New-Object System.Drawing.Bitmap $img; $img.Dispose()
    try {
        $sb = New-Object System.Text.StringBuilder
        for ($y = 0; $y -lt $bmp.Height; $y++) { for ($x = 0; $x -lt $bmp.Width; $x++) { [void]$sb.Append($bmp.GetPixel($x, $y).ToArgb()) } }
        $sig = $sb.ToString()
        if ($signatures.ContainsKey($sig)) { throw "$n and $($signatures[$sig]) are the same image; the buff bar could not tell them apart." }
        $signatures[$sig] = $n
        if ($generated -contains $n) {
            if ($bmp.Width -ne 32 -or $bmp.Height -ne 32) { throw "$n icon is $($bmp.Width)x$($bmp.Height); vanilla buff icons are 32x32." }
            for ($y = 0; $y -lt 32; $y += 2) { for ($x = 0; $x -lt 32; $x += 2) {
                $a = $bmp.GetPixel($x, $y); $b = $bmp.GetPixel($x + 1, $y); $c = $bmp.GetPixel($x, $y + 1); $d = $bmp.GetPixel($x + 1, $y + 1)
                if ($a.A -eq 0 -and $b.A -eq 0 -and $c.A -eq 0 -and $d.A -eq 0) { continue }
                if ($a.ToArgb() -ne $b.ToArgb() -or $a.ToArgb() -ne $c.ToArgb() -or $a.ToArgb() -ne $d.ToArgb()) { throw "$n icon is not 2x2-pure at ($x,$y)." }
            } }
        }
    } finally { $bmp.Dispose() }
}
if ($signatures.Count -lt 20) { throw "Expected at least 20 concrete buffs with icons; found $($signatures.Count)." }

Write-Host "Buff icon source smoke test passed."

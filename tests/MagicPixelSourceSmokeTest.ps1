$ErrorActionPreference = "Stop"

# ONE PIXEL IS ONE PIXEL (2026-12-26). The owner's screenshot: under the whip hung a brown curtain down
# to the bottom of the screen. TextureAssets.MagicPixel is not 1x1: it is 1 wide and 1000 TALL (read out
# of Terraria's own MagicPixel.xnb with tools/xnbdump), so drawn whole at a scale of 3 it is 3000 pixels
# high. Every whip's cord did it since July, and the Prototypes' shockwave too. What has to stay true:
#   - a draw of MagicPixel at a position and a scale names the piece it takes (new Rectangle(0, 0, 1, 1)),
#     or divides the scale by the texture's own Height;
#   - (a draw into a destination Rectangle is always right: the whole texture is squeezed into it.)

$repoRoot = Split-Path -Parent $PSScriptRoot
$checked = 0
foreach ($file in Get-ChildItem (Join-Path $repoRoot "Content") -Recurse -Filter *.cs) {
    $src = [IO.File]::ReadAllText($file.FullName)
    if ($src.IndexOf("MagicPixel") -lt 0) { continue }
    $names = @([regex]::Matches($src, '(\w+)\s*=\s*(?:Terraria\.GameContent\.)?TextureAssets\.MagicPixel\.Value') | ForEach-Object { [regex]::Escape($_.Groups[1].Value) })
    $names += '(?:Terraria\.GameContent\.)?TextureAssets\.MagicPixel\.Value'
    $which = '(?:' + (($names | Select-Object -Unique) -join '|') + ')'
    foreach ($m in [regex]::Matches($src, "(?:EntitySpriteDraw|\.Draw|DrawData)\s*\(\s*$which\s*,")) {
        # the call to its closing parenthesis, and its arguments
        $i = $src.IndexOf('(', $m.Index) + 1; $depth = 1; $from = $i; $call = New-Object System.Collections.Generic.List[string]
        while ($depth -gt 0 -and $i -lt $src.Length) {
            $c = $src[$i]
            if ($c -eq '(' -or $c -eq '[' -or $c -eq '{') { $depth++ }
            elseif ($c -eq ')' -or $c -eq ']' -or $c -eq '}') { $depth--; if ($depth -eq 0) { $call.Add($src.Substring($from, $i - $from).Trim()) } }
            elseif ($c -eq ',' -and $depth -eq 1) { $call.Add($src.Substring($from, $i - $from).Trim()); $from = $i + 1 }
            $i++
        }
        $checked++
        if ($call.Count -lt 8 -or $call[2] -ne 'null') { continue }
        if (($call -join ' ') -match '/\s*\w+\.Height') { continue }
        $line = ($src.Substring(0, $m.Index) -split "`n").Count
        throw "$($file.Name):$line draws the whole MagicPixel, which is 1x1000: give it new Rectangle(0, 0, 1, 1) as its source, or it hangs down as a curtain."
    }
}
if ($checked -lt 100) { throw "Only $checked draws of MagicPixel were read: this test no longer finds them." }

Write-Host "MagicPixel source smoke test passed ($checked draws)."

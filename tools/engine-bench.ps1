# THE BENCH: a weapon used in the REAL engine, without opening the game (2026-12-26).
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\engine-bench.ps1 "WispLantern|Advanced Summoner|12|400|call"
#   ... "MoltenLash|None|6|400|L" "MoltenLash|None|12|400|L"      several, or -File cases.txt, one a line
#
# It says, for each case: how often it was used, what it dealt to a foe that stands still, when it first hit, how far a whip
# reaches, what it called and whether it is still there. What a case is made of: tools\engine-bench\EngineBench.cs.
#
# WHY: the tests read the code and the compiler checks it, but neither uses a weapon. Three subclasses' summons had been
# vanishing one tick after being called for five months, with every test green. It does not replace the owner's playing: it
# has no screen, no sound, one foe, one player.
#
#   ... -Dump <file.json>      no case: every item as the game tells it (numbers, words, recipes, drops), for the guides
#   ... -Vanilla <file.json>   no case: every weapon, accessory and pair of wings of Terraria itself (numbers, recipe, drops, shops)
#
# A subclass that is not finished cannot be reached (D-061), so its weapons are never used here either: "uses 0".
#
# A private copy of the mod is built in %TEMP%\eternia_bench with its own Mods folder and its own world: the owner's Mods,
# worlds and players are never touched, and the game may be open. About 40 seconds the first time, 20 after.
[CmdletBinding(PositionalBinding = $false)]
param([Parameter(ValueFromRemainingArguments = $true)][string[]]$Cases = @(), [string]$File = "", [string]$Dump = "", [string]$Vanilla = "", [int]$Seconds = 80)

$ErrorActionPreference = "Stop"
$repo = Split-Path -Parent $PSScriptRoot
$tml = "D:\Steam\steamapps\common\tModLoader"
$work = Join-Path $env:TEMP "eternia_bench"
$copy = Join-Path $work "ModSources\ETERNIA"
if ($File) { $Cases += Get-Content $File }
if ($Dump) { $Cases = @("DUMP") }
if ($Vanilla) { $Cases += "VANILLA" }
if (-not $Cases) { throw 'Give at least one case, such as "WispLantern|Advanced Summoner|12|400|call".' }
New-Item -ItemType Directory -Force $copy, "$work\Mods", "$work\Worlds" | Out-Null

# data only (/COPY:D): with the files' own old dates, a cleaner of the temporary folder takes them away
robocopy $repo $copy /MIR /COPY:D /DCOPY:D /XD .git .claude bin obj docs tools tests /XF *.md EngineBench.cs ItemDump.cs /NFL /NDL /NJH /NJS /NP | Out-Null
if ($LASTEXITCODE -ge 8) { throw "The mod could not be copied to $copy." }
Copy-Item (Join-Path $repo "..\tModLoader.targets") (Join-Path $work "ModSources") -Force
Copy-Item (Join-Path $PSScriptRoot "engine-bench\*.cs") $copy -Force
New-Item -ItemType Directory -Force "$copy\tools" | Out-Null
Copy-Item (Join-Path $PSScriptRoot "kits.txt") "$copy\tools" -Force

Push-Location $copy
$built = & dotnet build ETERNIA.csproj -nologo -v:q "-p:ExtraBuildModFlags=-tmlsavedirectory $work"
Pop-Location
if ($LASTEXITCODE -ne 0) { $built | Where-Object { $_ -match "error" } | Select-Object -Unique -First 10; throw "The bench does not compile." }

'["ETERNIA"]' | Set-Content -Encoding ASCII "$work\Mods\enabled.json"
[IO.File]::WriteAllLines("$work\bench.in", $Cases)
$result = "$work\bench.txt"
if (Test-Path $result) { Remove-Item $result }

$arguments = @("tModLoader.dll", "-server", "-nosteam", "-noupnp", "-tmlsavedirectory", "`"$work`"", "-world", "`"$work\Worlds\bench.wld`"",
    "-autocreate", "1", "-worldname", "bench", "-seed", "eternia", "-port", "7793", "-maxplayers", "2")
$server = Start-Process "$tml\dotnet\dotnet.exe" -ArgumentList $arguments -WorkingDirectory $tml -PassThru -NoNewWindow `
    -RedirectStandardOutput "$work\out.txt" -RedirectStandardError "$work\err.txt"
try {
    $until = (Get-Date).AddSeconds($Seconds)
    while ((Get-Date) -lt $until -and -not $server.HasExited) {
        Start-Sleep -Milliseconds 500
        if ((Test-Path $result) -and (Get-Content $result -Tail 1) -eq "END") { break }
    }
} finally {
    if (-not $server.HasExited) { Stop-Process -Id $server.Id -Force -Confirm:$false }
}

if (-not (Test-Path $result)) { Get-Content "$work\out.txt" -Tail 15; throw "The server never ran the bench (see $work\out.txt)." }
$said = @(Get-Content $result)
$said | Where-Object { $_ -ne "END" }
if ($Dump) { Copy-Item "$work\items.json" $Dump -Force }
if ($Vanilla) { Copy-Item "$work\vanilla.json" $Vanilla -Force }
if ($said[-1] -ne "END") { throw "It did not finish in $Seconds seconds: fewer cases, or a larger -Seconds." }

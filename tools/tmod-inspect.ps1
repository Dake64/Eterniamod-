# tools/tmod-inspect.ps1 -- reads a .tmod's header and file table WITHOUT tModLoader: the mod's
# name and version, the file list, and any packed text file (description.txt) on request.
#
# Why: a version is closed by the .tmod that was UPLOADED to Steam, not by what was committed
# (docs/decision-log.md, 2026-09-17). The published 0.2 turned out to be commit eeb8876, hours
# before the day's work, and the CHANGELOG had credited that work to it. The packed
# description.txt identifies the commit a build came from (git log -p -- description.txt), so
# the question "which build is on the Workshop?" has a mechanical answer:
#
#   .\tools\tmod-inspect.ps1 "D:\Steam\steamapps\workshop\content\1281930\3801748753\2026.7\Eternia.tmod"
#   .\tools\tmod-inspect.ps1 <tmod> -List                       # every packed file
#   .\tools\tmod-inspect.ps1 <tmod> -Extract description.txt    # print a packed file
#   .\tools\tmod-inspect.ps1 <tmod> -Extract Info -OutFile info.bin
#
# Mods\ETERNIA.tmod is what the game last BUILT (Build + Reload); the Workshop folder holds what
# Steam has (it syncs after a publish, so its timestamp is the download, not the upload -- the
# upload time is on the page's change notes).
#
# Format (tML 1.4.4): "TMOD", string tmlVersion, 20-byte hash, 256-byte signature, int dataLength,
# then string name, string version, int fileCount, fileCount x (string path, int length,
# int compressedLength), then the file blobs in table order. Strings carry a 7-bit-encoded length
# prefix (BinaryWriter). A file whose compressedLength differs from its length is raw DEFLATE.

param(
    [Parameter(Mandatory = $true, Position = 0)] [string] $Path,
    [switch] $List,
    [string] $Extract,
    [string] $OutFile
)
$ErrorActionPreference = "Stop"

$bytes = [System.IO.File]::ReadAllBytes((Resolve-Path $Path).Path)
$ms = New-Object System.IO.MemoryStream(, $bytes)
$r = New-Object System.IO.BinaryReader($ms)
$magic = [System.Text.Encoding]::ASCII.GetString($r.ReadBytes(4))
if ($magic -ne "TMOD") { throw "$Path is not a .tmod (magic '$magic')." }
$tml = $r.ReadString()
[void] $r.ReadBytes(20)   # hash
[void] $r.ReadBytes(256)  # signature
[void] $r.ReadInt32()     # data length
$name = $r.ReadString()
$version = $r.ReadString()
$count = $r.ReadInt32()
$entries = New-Object System.Collections.Generic.List[object]
$offset = 0
for ($i = 0; $i -lt $count; $i++) {
    $entryPath = $r.ReadString(); $length = $r.ReadInt32(); $compressed = $r.ReadInt32()
    $entries.Add([pscustomobject]@{ Path = $entryPath; Offset = $offset; Length = $length; Compressed = $compressed })
    $offset += $compressed
}
$dataStart = $ms.Position

Write-Host "$name $version (tModLoader $tml), $count files, $($bytes.Length) bytes"

if ($List) { $entries | ForEach-Object { Write-Host $_.Path } }

if ($Extract) {
    $entry = $entries | Where-Object { $_.Path -eq $Extract } | Select-Object -First 1
    if ($null -eq $entry) { throw "$Extract is not packed in $Path (use -List)." }
    $blob = New-Object byte[] $entry.Compressed
    [Array]::Copy($bytes, $dataStart + $entry.Offset, $blob, 0, $entry.Compressed)
    if ($entry.Compressed -ne $entry.Length) {
        $inflater = New-Object System.IO.Compression.DeflateStream((New-Object System.IO.MemoryStream(, $blob)), [System.IO.Compression.CompressionMode]::Decompress)
        $out = New-Object System.IO.MemoryStream
        $inflater.CopyTo($out); $inflater.Dispose()
        $blob = $out.ToArray()
    }
    if ($OutFile) { [System.IO.File]::WriteAllBytes($OutFile, $blob); Write-Host "wrote $($blob.Length) bytes to $OutFile" }
    else { Write-Output ([System.Text.Encoding]::UTF8.GetString($blob)) }
}

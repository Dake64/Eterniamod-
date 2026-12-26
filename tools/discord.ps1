<#
tools/discord.ps1 -- the Eternia Discord, managed from the repo (2026-09-23).

Owner: "quiero que tu puedas manejarlo y me lo dejes mas facil a mi". There is no Discord
connector, so the server is driven through Discord's REST API with a BOT the owner creates once:
from here Claude reads the bug-report forum, posts release announcements, answers reports and
tags them Fixed -- the owner only reads.

ONE-TIME SETUP (the owner, in this order; nothing here creates accounts or handles passwords):
  1. https://discord.com/developers/applications -> New Application ("Eternia") -> Bot ->
     Reset Token -> copy it. On the same page turn ON "Message Content Intent" (without it the
     bot reads every report as empty).
  2. Save ONLY the token in  %USERPROFILE%\.eternia\discord-token.txt  (or in the environment
     variable ETERNIA_DISCORD_TOKEN). Never in the repo, never in a chat.
  3. .\tools\discord.ps1 invite    -> open the printed link, pick the server, Authorize.
  4. In the server: Server Settings -> Enable Community (forums and announcement channels need it).
  5. .\tools\discord.ps1 setup     (a dry run: it prints what it would create)
     .\tools\discord.ps1 setup -Yes

COMMANDS
  status [-All]                    the bot, its server, the channels this tool manages; -All: every
                                   channel and role on the server, the members, the welcome
  invite                           the link that adds the bot to a server (or, opened again, gives
                                   it the permissions this table asks for now)
  setup [-Yes]                     category ETERNIA: #announcements (read-only), #bug-reports (a
                                   forum with tags and a pinned READ FIRST post), #guides (a read-only
                                   forum, one post per guide), #dev-log (read-only, with a webhook for
                                   GitHub pushes, copied to the clipboard)
  guides [-Yes]                    the player guides, in English, posted to #guides, one post each of
                                   A PICTURE A MESSAGE (D-085): the short text
                                   (docs\discord-guides\<card>.md) with HOW IT PLAYS, the road before
                                   the Wall and in hardmode, every weapon, armour and accessory, and
                                   last the full guide (docs\progression-guide.md, docs\en\*-guide.md)
                                   as a file. The pictures come from tools\gen_guide_cards.ps1 and
                                   tools\gen_guides.js. A guide posted before is EDITED in place; old
                                   messages it no longer needs are emptied (the tool never deletes). The forum's text and READ FIRST's guides line are kept in step. The dry
                                   run writes each post to %USERPROFILE%\.eternia\guides-preview\
  community [-Yes]                 the COMMUNITY category: #general (with a pinned welcome), #showcase,
                                   #builds and #suggestions (forums), #multiplayer, a hidden
                                   #patron-lounge; the roles -- the four classes, two opt-in pings, the
                                   Patreon tiers -- granting nothing; #rules made read-only. With Manage
                                   Server also Channels & Roles (the role picker), the welcome screen
                                   and join messages; with Create Expressions the mod's sprites as emojis
  post -To <channel> -File <text> [-Attach a.png,b.png] [-Yes]
                                   one message (a UTF-8 text file; "{#name}" links a channel) with
                                   images, to any channel -- news, sneak peeks
  reports [-All] [-Limit n]        the bug reports and suggestions, newest first; [NEW] since the last check
  read -Thread <id>                one report in full, with its replies
  announce [-File <path>] [-Yes]   post the release notes (changelog.txt) to #announcements
  reply -Thread <id> -Text "" [-Yes]  answer a report
  tag -Thread <id> -Tag Fixed [-Yes]  add a tag to a post, with its own forum's tags (#bug-reports:
                                   Bug, Crash, Balance, Fixed; #suggestions: Planned, Added...)
  archive -Thread <id> [-Yes]      closes a post: it leaves the active list and loses nothing; a new
                                   reply opens it again

Every command that changes the server is a DRY RUN unless -Yes is given: it prints exactly what
it would do. Claude runs the dry run, shows it to the owner, and passes -Yes only after the owner
says so. The token is never printed. State (the server and channel ids, the last check of the
reports) lives in %USERPROFILE%\.eternia\discord.json, outside the repo.
#>
param(
    [Parameter(Position = 0)]
    [ValidateSet('status', 'invite', 'setup', 'reports', 'read', 'announce', 'reply', 'tag', 'archive', 'guides', 'community', 'post')]
    [string] $Command = 'status',
    [string] $Guild,
    [string] $Thread,
    [string] $Text,
    [string] $Tag,
    [string] $File,
    [string] $To,
    [string[]] $Attach,
    [int] $Limit = 25,
    [switch] $All,
    [switch] $Yes
)
$ErrorActionPreference = "Stop"
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
try { [Console]::OutputEncoding = [Text.Encoding]::UTF8 } catch {}

$Api = "https://discord.com/api/v10"
$UserAgent = "DiscordBot (https://github.com/Dake64/Eterniamod-, 1.0) Eternia"
$StateDir = Join-Path $env:USERPROFILE ".eternia"
$TokenFile = Join-Path $StateDir "discord-token.txt"
$ConfigFile = Join-Path $StateDir "discord.json"
$RepoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)
$WorkshopUrl = "https://steamcommunity.com/sharedfiles/filedetails/?id=3801748753"

# The channel types and flags this tool uses (Discord API v10).
$TypeText = 0
$TypeCategory = 4
$TypeAnnouncement = 5
$TypeForum = 15
$ThreadPinned = 2          # a forum post's PINNED flag
$ForumRequireTag = 16      # a forum's REQUIRE_TAG flag

# The permissions the bot asks for -- never Administrator: exactly what the commands use.
# (Manage Roles is what lets a new channel be created read-only for everyone else. Manage Server is
# the role picker, the welcome screen and the join messages -- server settings. Mention Everyone
# only ever pings the opt-in @Release Pings role in an announcement: allowed_mentions names that
# one role. Create Expressions uploads the mod's sprites as emojis and can touch no other emoji.)
$Permission = [ordered]@{
    ManageChannels         = [long]1 -shl 4
    ManageGuild            = [long]1 -shl 5
    AddReactions           = [long]1 -shl 6
    ViewChannel            = [long]1 -shl 10
    SendMessages           = [long]1 -shl 11
    ManageMessages         = [long]1 -shl 13
    EmbedLinks             = [long]1 -shl 14
    AttachFiles            = [long]1 -shl 15
    ReadMessageHistory     = [long]1 -shl 16
    MentionEveryone        = [long]1 -shl 17
    ManageRoles            = [long]1 -shl 28
    ManageWebhooks         = [long]1 -shl 29
    ManageThreads          = [long]1 -shl 34
    SendMessagesInThreads  = [long]1 -shl 38
    CreateGuildExpressions = [long]1 -shl 43
    PinMessages            = [long]1 -shl 51
}

# ================================================================================================
# The token, the calls, the local state
# ================================================================================================

function Get-Token {
    if ($env:ETERNIA_DISCORD_TOKEN) { return $env:ETERNIA_DISCORD_TOKEN.Trim() }
    if (Test-Path $TokenFile) { return (Get-Content -Raw $TokenFile).Trim() }
    throw "No bot token yet. Save ONLY the token in $TokenFile (see the one-time setup at the top of tools\discord.ps1)."
}

# A message with files, as Discord takes it: the JSON as payload_json, then files[0], files[1]...
# (multipart/form-data; Windows PowerShell 5.1 has no -Form, so the body is built by hand).
function New-MultipartBody([string] $boundary, [string] $json, [string[]] $files) {
    $stream = New-Object IO.MemoryStream
    $write = { param($text) $bytes = [Text.Encoding]::UTF8.GetBytes($text); $stream.Write($bytes, 0, $bytes.Length) }
    & $write "--$boundary`r`nContent-Disposition: form-data; name=`"payload_json`"`r`nContent-Type: application/json`r`n`r`n$json`r`n"
    for ($k = 0; $k -lt $files.Count; $k++) {
        $name = [IO.Path]::GetFileName($files[$k])
        $type = switch ([IO.Path]::GetExtension($name).ToLowerInvariant()) { '.png' { 'image/png' } '.jpg' { 'image/jpeg' } '.jpeg' { 'image/jpeg' } '.gif' { 'image/gif' } '.webp' { 'image/webp' } default { 'application/octet-stream' } }
        & $write "--$boundary`r`nContent-Disposition: form-data; name=`"files[$k]`"; filename=`"$name`"`r`nContent-Type: $type`r`n`r`n"
        $bytes = [IO.File]::ReadAllBytes($files[$k]); $stream.Write($bytes, 0, $bytes.Length)
        & $write "`r`n"
    }
    & $write "--$boundary--`r`n"
    return ,$stream.ToArray()
}

# One REST call. The body goes out as UTF-8 JSON (or, with files, as multipart); the answer is
# decoded as UTF-8 by hand (Windows PowerShell 5.1 guesses Latin-1 when the charset is missing and
# mangles every accent). A 429 waits what Discord asks and tries again.
function Invoke-Discord([string] $Method, [string] $Path, $Body = $null, [string[]] $Files = @()) {
    $headers = @{ Authorization = "Bot $script:Token" }
    for ($attempt = 0; $attempt -lt 8; $attempt++) {
        try {
            $request = @{ Method = $Method; Uri = "$Api$Path"; Headers = $headers; UserAgent = $UserAgent; UseBasicParsing = $true }
            if ($Files.Count -gt 0) {
                $boundary = "EterniaBoundary" + [Guid]::NewGuid().ToString("N")
                $request.Body = New-MultipartBody $boundary (ConvertTo-Json -InputObject $Body -Depth 12 -Compress) $Files
                $request.ContentType = "multipart/form-data; boundary=$boundary"
            } elseif ($null -ne $Body) {
                $json = ConvertTo-Json -InputObject $Body -Depth 12 -Compress
                $request.Body = [Text.Encoding]::UTF8.GetBytes($json)
                $request.ContentType = "application/json; charset=utf-8"
            }
            $response = Invoke-WebRequest @request
            $bytes = $response.RawContentStream.ToArray()
            if ($bytes.Length -eq 0) { return $null }
            $parsed = ConvertFrom-Json -InputObject ([Text.Encoding]::UTF8.GetString($bytes))
            return $parsed
        } catch [System.Net.WebException] {
            $resp = $_.Exception.Response
            if ($resp -and [int]$resp.StatusCode -eq 429) {
                $wait = 1.0
                try { $wait = [double]$resp.Headers["Retry-After"] } catch {}
                Start-Sleep -Milliseconds ([int]([Math]::Max(0.5, $wait) * 1000))
                continue
            }
            $detail = ""
            if ($resp) { try { $detail = (New-Object IO.StreamReader($resp.GetResponseStream())).ReadToEnd() } catch {} }
            throw "Discord $Method $Path failed: $($_.Exception.Message) $detail"
        }
    }
    throw "Discord $Method $Path was rate-limited eight times in a row."
}

function Get-Config {
    if (Test-Path $ConfigFile) { return (Get-Content -Raw -Encoding UTF8 $ConfigFile | ConvertFrom-Json) }
    return [pscustomobject]@{}
}

function Set-ConfigValue($cfg, [string] $name, $value) {
    $cfg | Add-Member -NotePropertyName $name -NotePropertyValue $value -Force
}

# A message that sends files names them in "attachments", one entry per files[n], by its index. On
# an edit the list is every file the message keeps: the old ones not named are removed.
function Get-AttachmentList([string[]] $files) {
    $list = @()
    for ($k = 0; $k -lt $files.Count; $k++) { $list += @{ id = $k; filename = [IO.Path]::GetFileName($files[$k]) } }
    return ,$list
}

# Does a posted message already carry exactly these files (the same names and sizes)?
function Test-SameFiles($message, [string[]] $files) {
    $have = @($message.attachments)
    if ($have.Count -ne $files.Count) { return $false }
    foreach ($f in $files) {
        $name = [IO.Path]::GetFileName($f)
        $size = (Get-Item $f).Length
        if (-not @($have | Where-Object { $_.filename -eq $name -and [long]$_.size -eq $size }).Count) { return $false }
    }
    return $true
}

function Save-Config($cfg) {
    New-Item -ItemType Directory -Force $StateDir | Out-Null
    ConvertTo-Json -InputObject $cfg -Depth 6 | Set-Content -Encoding UTF8 $ConfigFile
}

# The server: -Guild, or the one in the state, or the only one the bot is in.
function Resolve-Guild($cfg) {
    if ($Guild) { return $Guild }
    if ($cfg.guildId) { return $cfg.guildId }
    $guilds = @(Invoke-Discord GET "/users/@me/guilds")
    if ($guilds.Count -eq 0) { throw "The bot is in no server yet: run .\tools\discord.ps1 invite and authorize it." }
    if ($guilds.Count -gt 1) { throw "The bot is in $($guilds.Count) servers; pass -Guild <id>: " + (($guilds | ForEach-Object { "$($_.name) ($($_.id))" }) -join ', ') }
    return $guilds[0].id
}

function Get-Emoji([int] $codepoint) { return [char]::ConvertFromUtf32($codepoint) }

# A snowflake's creation time (Discord ids carry their own timestamp).
function Get-SnowflakeTime([string] $id) {
    $ms = ([uint64]$id -shr 22) + 1420070400000
    return [DateTimeOffset]::FromUnixTimeMilliseconds([long]$ms).LocalDateTime
}

function Get-OneLine([string] $text, [int] $max) {
    if (-not $text) { return "" }
    $flat = ($text -replace '\s+', ' ').Trim()
    if ($flat.Length -le $max) { return $flat }
    return $flat.Substring(0, $max) + "..."
}

function Assert-Channels($cfg) {
    if (-not $cfg.forumId -or -not $cfg.announcementsId) { throw "The channels are not set up yet: run .\tools\discord.ps1 setup (then setup -Yes)." }
}

# ================================================================================================
# The guides: the repo's markdown, made into Discord posts
# ================================================================================================

$MaxChunk = 1900                    # a message holds 2000; the rest is headroom
$Dot = [string][char]0x00B7
$Dash = [string][char]0x2014

# One forum post per guide, all in English (owner, 2026-09-23: "mejor haz que las guias sean en
# ingles"): the subclass guides are translated in docs/en/, the Spanish originals stay in docs/.
# A post is known by its file's bare name, so a guide that moved to docs/en/ edits its old post.
$Guides = @(
    @{ Card = 'start'; File = 'docs/progression-guide.md';      Title = 'Start here: first steps and progression'; Tags = @('Getting started');   Pin = $true },
    @{ Card = 'swordsman'; File = 'docs/en/swordsman-guide.md';     Title = 'Swordsman guide';                         Tags = @('Warrior') },
    @{ Card = 'fighter'; File = 'docs/en/fighter-guide.md';       Title = 'Fighter guide';                           Tags = @('Warrior') },
    @{ Card = 'guardian'; File = 'docs/en/guardian-guide.md';      Title = 'Guardian guide';                          Tags = @('Warrior') },
    @{ Card = 'infinity'; File = 'docs/en/infinity-mage-guide.md'; Title = 'Infinity Mage guide';                     Tags = @('Mage') },
    @{ Card = 'cursed'; File = 'docs/en/cursed-mage-guide.md';   Title = 'Cursed Mage guide';                       Tags = @('Mage') },
    @{ Card = 'elementalist'; File = 'docs/en/elementalist-guide.md';  Title = 'Elementalist guide';                      Tags = @('Mage') },
    @{ Card = 'archer'; File = 'docs/en/archer-guide.md';        Title = 'Archer guide';                            Tags = @('Ranger') },
    @{ Card = 'gunslinger'; File = 'docs/en/gunslinger-guide.md';    Title = 'Gunslinger guide';                        Tags = @('Ranger') },
    @{ Card = 'energy'; File = 'docs/en/energy-gunner-guide.md'; Title = 'Energy Gunner guide';                     Tags = @('Ranger') },
    @{ Card = 'advanced'; File = 'docs/en/advanced-summoner-guide.md'; Title = 'Advanced Summoner guide';             Tags = @('Summoner') },
    @{ Card = 'beast'; File = 'docs/en/beast-tamer-guide.md';   Title = 'Beast Tamer guide';                       Tags = @('Summoner') },
    @{ Card = 'tech'; File = 'docs/en/tech-summoner-guide.md'; Title = 'Tech Summoner guide';                     Tags = @('Summoner') }
)

# A text as Discord keeps it: one kind of line break, nothing around it (to compare, not to send).
function Get-Plain([string] $text) {
    return ("$text" -replace "`r`n", "`n").Trim()
}

function Split-TableRow([string] $row) {
    $cells = $row.Trim().Trim('|') -split '\|'
    return @($cells | ForEach-Object { $_.Trim() })
}

# Discord draws no tables: a row becomes one bullet, the first cell bold, the rest after a dash and
# split by " | " (some cells already use a middle dot) -- named by their column when the table has
# three columns or more.
function Format-TableRow($cells, $headers) {
    $first = $cells[0]
    # (A first cell with bold inside goes bold as a whole: "**a **b****" would show its asterisks.)
    if ($first -and $first -notmatch '^\*\*') { $first = "**$($first -replace '\*\*', '')**" }
    $rest = @()
    for ($c = 1; $c -lt $cells.Count; $c++) {
        if (-not $cells[$c]) { continue }
        if ($headers.Count -ge 3 -and $headers[$c]) { $rest += "$($headers[$c]): $($cells[$c])" } else { $rest += $cells[$c] }
    }
    if ($rest.Count -eq 0) { return "- $first" }
    return "- $first $Dash " + ($rest -join " | ")
}

# The markdown as units that are never split: a fenced code block, one table row (as a bullet), or
# one paragraph, list item or quote. The guides are hard-wrapped at ~100 columns and Discord keeps
# every line break, so a paragraph's lines are joined back into one (as a markdown viewer shows
# them). Rules become blank lines, level-4 headings bold (Discord draws three levels), and a link
# to another guide goes to that guide's post in #guides ($links: file name -> post URL) or, when it
# has none yet, becomes its plain words. Never a link to GitHub: since 2026-10-06 the players'
# door is the Discord (owner: "puedes quitar el link de github de todas partes").
function ConvertTo-DiscordUnits([string] $markdown, [hashtable] $links = @{}) {
    $lines = $markdown.TrimStart([char]0xFEFF) -split "`r?`n"
    $units = New-Object System.Collections.Generic.List[string]
    $open = $false          # the last unit is a paragraph, item or quote a next line may continue
    $i = 0
    while ($i -lt $lines.Count) {
        $line = $lines[$i]
        if ($line -match '^\s*```') {
            $block = New-Object System.Collections.Generic.List[string]
            $block.Add($line); $i++
            while ($i -lt $lines.Count -and $lines[$i] -notmatch '^\s*```') { $block.Add($lines[$i]); $i++ }
            if ($i -lt $lines.Count) { $block.Add($lines[$i]); $i++ }
            $units.Add(($block -join "`n"))
            $open = $false
            continue
        }
        if ($line -match '^\s*\|' -and ($i + 1) -lt $lines.Count -and $lines[$i + 1] -match '^\s*\|[\s:|-]+\|\s*$') {
            $headers = Split-TableRow $line
            $i += 2
            while ($i -lt $lines.Count -and $lines[$i] -match '^\s*\|') {
                $units.Add((Format-TableRow (Split-TableRow $lines[$i]) $headers))
                $i++
            }
            $open = $false
            continue
        }
        if ($line -match '^\s*---+\s*$') { $units.Add(''); $open = $false; $i++; continue }
        if ($line -match '^#{4,}\s+(.*)$') { $line = "**$($Matches[1])**" }
        $line = [regex]::Replace($line, '\[([^\]]+)\]\((?:\.\./|docs/|en/)*([A-Za-z0-9-]+)\.md\)', {
            param($m)
            $url = $links[$m.Groups[2].Value]
            if ($url) { "[$($m.Groups[1].Value)]($url)" } else { $m.Groups[1].Value }
        }.GetNewClosure())

        if (-not $line.Trim()) { $units.Add(''); $open = $false; $i++; continue }

        $last = $units.Count - 1
        $startsBlock = $line -match '^\s*(#{1,6}\s|[-*+]\s|\d+\.\s|>|\||-#\s)'
        if ($open -and $last -ge 0) {
            # A quote goes on as a quote; anything that is not a new block goes on the line before.
            # (The quoted text is taken before the second -match, which would overwrite $Matches.)
            if ($line -match '^\s*>\s?(.*)$') {
                $quoted = "$($Matches[1])".Trim()
                if ($units[$last] -match '^\s*>') {
                    $units[$last] = $units[$last].TrimEnd() + ' ' + $quoted
                    $i++
                    continue
                }
            }
            if (-not $startsBlock) {
                $units[$last] = $units[$last].TrimEnd() + ' ' + $line.Trim()
                $i++
                continue
            }
        }

        $units.Add($line)
        $open = $line -notmatch '^\s*(#{1,6}\s|-#\s)'
        $i++
    }
    return ,$units
}

# A unit longer than a message on its own (none of today's guides has one), cut at line ends or spaces.
function Split-LongUnit([string] $unit) {
    if ($unit.Length -le $MaxChunk) { return @($unit) }
    $pieces = @()
    $rest = $unit
    while ($rest.Length -gt $MaxChunk) {
        $cut = $rest.LastIndexOf("`n", $MaxChunk)
        if ($cut -lt ($MaxChunk / 2)) { $cut = $rest.LastIndexOf(' ', $MaxChunk) }
        if ($cut -lt 1) { $cut = $MaxChunk }
        $pieces += $rest.Substring(0, $cut)
        $rest = $rest.Substring($cut).TrimStart()
    }
    if ($rest) { $pieces += $rest }
    return $pieces
}

# The units packed into messages: every "## " section starts a new one, and none passes $MaxChunk.
function Join-DiscordChunks($units) {
    $chunks = New-Object System.Collections.Generic.List[string]
    $current = ''
    foreach ($unit in $units) {
        if ($unit -match '^## ' -and $current.Trim()) { $chunks.Add($current.TrimEnd()); $current = '' }
        foreach ($piece in (Split-LongUnit $unit)) {
            $candidate = if ($current) { $current + "`n" + $piece } else { $piece }
            if ($candidate.Length -le $MaxChunk) { $current = $candidate; continue }
            if ($current.Trim()) { $chunks.Add($current.TrimEnd()) }
            $current = $piece
        }
    }
    if ($current.Trim()) { $chunks.Add($current.TrimEnd()) }
    return ,$chunks
}

# ================================================================================================
# What the server says to players
# ================================================================================================

$ReportGuidelines = @"
One report per post, in any language. Tell us:
- the mod version (on the mod's in-game page) and your class and subclass;
- what happened, what you expected, and how to make it happen again;
- screenshots or a short clip if you can.
For a crash, an empty panel or a missing mouse cursor, attach your client.log:
Documents/My Games/Terraria/tModLoader/Logs/client.log
Pick a tag: Bug, Crash or Balance (ideas have their own forum: #suggestions). We tag it Fixed when the fix ships.
"@

$ReadFirst = @"
**How to report**

Thanks for playing Eternia! One report per post, so each one can be answered and closed on its own.

**Please include**
- the mod version (shown on the mod's in-game page) and your class and subclass;
- what happened, what you expected, and the steps to make it happen again;
- screenshots or a short clip if you can;
- for a crash, an empty panel or a missing cursor: your **client.log** from
  ``Documents/My Games/Terraria/tModLoader/Logs/client.log``

**Tags:** Bug, Crash or Balance $Dash ideas have their own forum, #suggestions. When a fix ships we tag the post **Fixed** and say in which version.

Guides: in #guides, one post per guide.
"@

$GuidesGuidelines = @"
The player guides, in English, one post per guide. Read-only: questions and reports go to #bug-reports.
"@

# ================================================================================================
# The community (owner, 2026-09-23: "en community agregale cosas para que el server se sienta mas
# vivo y tambien agrega roles para luego en un futuro meter patreon")
# ================================================================================================

# The COMMUNITY category: few channels, each with a clear use -- on a young server, a dozen empty
# rooms read as a dead one. "{#name}" in a text becomes a link to that channel.
$CommunityChannels = @(
    @{ Key = 'generalId'; Name = 'general'; Type = $TypeText
       Topic = "Eternia, Terraria and everything else. Questions are welcome $Dash the guides are in {#guides}."
       Plan = "the main chat, with a pinned welcome; join messages land here" },
    @{ Key = 'showcaseId'; Name = 'showcase'; Type = $TypeText
       Topic = "Boss kills, builds, your subclass in action: screenshots and clips. Talk about a post in its thread."
       Plan = "screenshots and clips" },
    @{ Key = 'buildsId'; Name = 'builds'; Type = $TypeForum; Reaction = (Get-Emoji 0x1F525)
       Topic = "One build per post: class and subclass, weapon, armour, accessories and passive tree $Dash and what it's good against. Tag the class and the stage; the pinned post has a template."
       Tags = @(
           @{ name = 'Warrior';        moderated = $false; emoji_name = ((Get-Emoji 0x2694) + [char]0xFE0F) },
           @{ name = 'Mage';           moderated = $false; emoji_name = (Get-Emoji 0x2728) },
           @{ name = 'Ranger';         moderated = $false; emoji_name = (Get-Emoji 0x1F3F9) },
           @{ name = 'Summoner';       moderated = $false; emoji_name = (Get-Emoji 0x1F409) },
           @{ name = 'Pre-Hardmode';   moderated = $false; emoji_name = (Get-Emoji 0x1F331) },
           @{ name = 'Hardmode';       moderated = $false; emoji_name = (Get-Emoji 0x1F525) },
           @{ name = 'Post-Moon Lord'; moderated = $false; emoji_name = (Get-Emoji 0x1F319) }
       )
       Plan = "a forum, one build per post, tags by class and stage, a pinned template" },
    @{ Key = 'suggestionsId'; Name = 'suggestions'; Type = $TypeForum; Reaction = (Get-Emoji 0x1F44D)
       Topic = "One idea per post: what you'd add or change, and why. Search first $Dash if it's already here, add to that post. Vote with a thumbs up; we tag what's Planned and what's Added."
       Tags = @(
           @{ name = 'Classes';         moderated = $false; emoji_name = (Get-Emoji 0x1F9D9) },
           @{ name = 'Items';           moderated = $false; emoji_name = ((Get-Emoji 0x1F5E1) + [char]0xFE0F) },
           @{ name = 'Bosses';          moderated = $false; emoji_name = (Get-Emoji 0x1F480) },
           @{ name = 'Balance';         moderated = $false; emoji_name = ((Get-Emoji 0x2696) + [char]0xFE0F) },
           @{ name = 'Quality of life'; moderated = $false; emoji_name = ((Get-Emoji 0x1F6E0) + [char]0xFE0F) },
           @{ name = 'Planned';         moderated = $true;  emoji_name = (Get-Emoji 0x1F4CC) },
           @{ name = 'Added';           moderated = $true;  emoji_name = (Get-Emoji 0x2705) }
       )
       Plan = "a forum for ideas, voted with a thumbs up; only mods tag Planned and Added" },
    @{ Key = 'multiplayerId'; Name = 'multiplayer'; Type = $TypeText
       Topic = "Find people to play Eternia with. Multiplayer is experimental: if something goes out of sync, report it in {#bug-reports}."
       Plan = "find people to play with (and test the experimental multiplayer)" },
    @{ Key = 'patronLoungeId'; Name = 'patron-lounge'; Type = $TypeText; PatronsOnly = $true
       Topic = "The supporters' corner. Thank you for keeping Eternia going!"
       Plan = "HIDDEN: only the Patron role (and admins) see it -- ready for Patreon" }
)

# The roles, top to bottom, all under the bot's own role (a bot can only place roles below its
# own). None grants a permission: @everyone's are enough. The Patreon tiers wait for Patreon: in
# Patreon each tier then gets its tier role plus Patron, and the Patreon bot's role must sit above
# them. The class colours are the mod's own (SoulUI.GetSoulColor). The tiers and the classes are
# listed apart in the member list (owner, 2026-09-24: "los roles que tengo los puedes hacer q se
# dividan"): a member sits under the highest of them, so the list reads who plays what.
$CommunityRoles = @(
    @{ Key = 'eternalSoul';  Name = 'Eternal Soul';  Color = 0xFFD700; Hoist = $true;  Note = 'Patreon, third tier (gold)' },
    @{ Key = 'ascendedSoul'; Name = 'Ascended Soul'; Color = 0xC0C0C0; Hoist = $true;  Note = 'Patreon, second tier (silver)' },
    @{ Key = 'awakenedSoul'; Name = 'Awakened Soul'; Color = 0xCD7F32; Hoist = $true;  Note = 'Patreon, first tier (bronze)' },
    @{ Key = 'patron';       Name = 'Patron';        Color = 0;        Hoist = $true;  Note = 'every patron: listed apart, sees #patron-lounge' },
    @{ Key = 'warrior';      Name = 'Warrior';       Color = 0xFF4500; Hoist = $true;  Note = 'picked in Channels & Roles (in-game OrangeRed)' },
    @{ Key = 'mage';         Name = 'Mage';          Color = 0x00BFFF; Hoist = $true;  Note = 'picked in Channels & Roles (DeepSkyBlue)' },
    @{ Key = 'ranger';       Name = 'Ranger';        Color = 0x32CD32; Hoist = $true;  Note = 'picked in Channels & Roles (LimeGreen)' },
    @{ Key = 'summoner';     Name = 'Summoner';      Color = 0x9370DB; Hoist = $true;  Note = 'picked in Channels & Roles (MediumPurple)' },
    @{ Key = 'playtester';   Name = 'Playtester';    Color = 0;        Hoist = $false; Note = 'opt-in: pinged when there is a build to test' },
    @{ Key = 'releasePings'; Name = 'Release Pings'; Color = 0;        Hoist = $false; Note = 'opt-in: pinged by announce when a version ships' }
)

# The mod's sprites as emojis: blown up by whole steps (nearest neighbour) onto 128x128.
$CommunityEmojis = @(
    @{ Name = 'warrior';   File = 'Content/Items/Souls/WarriorSoul.png' },
    @{ Name = 'mage';      File = 'Content/Items/Souls/MageSoul.png' },
    @{ Name = 'ranger';    File = 'Content/Items/Souls/RangerSoul.png' },
    @{ Name = 'summoner';  File = 'Content/Items/Souls/SummonerSoul.png' },
    @{ Name = 'soul';      File = 'Content/Items/Souls/EmptySoul.png' },
    @{ Name = 'eternal';   File = 'Content/NPCs/EternalNPC_Head.png' },
    @{ Name = 'prototype'; File = 'Content/NPCs/Bosses/Prototype01_Head_Boss.png' }
)

# Channels & Roles (Discord's onboarding): two questions, both optional.
$ClassOptions = @(
    @{ Role = 'warrior';  Title = 'Warrior';  Text = 'Swords, fists and shields'; Unicode = ((Get-Emoji 0x2694) + [char]0xFE0F) },
    @{ Role = 'mage';     Title = 'Mage';     Text = 'Spells and mana';           Unicode = (Get-Emoji 0x2728) },
    @{ Role = 'ranger';   Title = 'Ranger';   Text = 'Bows and guns';             Unicode = (Get-Emoji 0x1F3F9) },
    @{ Role = 'summoner'; Title = 'Summoner'; Text = 'Minions and whips';         Unicode = (Get-Emoji 0x1F409) }
)
$PingOptions = @(
    @{ Role = 'releasePings'; Title = 'New versions'; Text = 'When a new version of Eternia is out'; Unicode = (Get-Emoji 0x1F4E3) },
    @{ Role = 'playtester';   Title = 'Test builds';  Text = "When there's something new to test";  Unicode = (Get-Emoji 0x1F9EA) }
)

# The welcome screen (what a new member sees first): five channels at most, text or announcement
# ones only -- Discord refuses a forum there ("Invalid channel for welcome channel"), so the guides,
# the ideas and the reports are pointed at by the pinned welcome instead.
$WelcomeScreenText = "An RPG overhaul for Terraria: bind a Soul, grow your class, earn your subclass."
$WelcomeChannels = @(
    @{ Name = 'rules';         Text = 'Read the rules first';     Emoji = (Get-Emoji 0x1F4DC) },
    @{ Name = 'general';       Text = 'Say hi, ask anything';     Emoji = (Get-Emoji 0x1F44B) },
    @{ Name = 'showcase';      Text = 'Show off your runs';       Emoji = (Get-Emoji 0x1F4F8) },
    @{ Name = 'multiplayer';   Text = 'Find people to play with'; Emoji = (Get-Emoji 0x1F91D) },
    @{ Name = 'announcements'; Text = 'New versions of Eternia';  Emoji = (Get-Emoji 0x1F4E3) }
)
$JoinMessageFlags = 4      # join messages on (with the wave reply), boosts on, Discord's setup tips off

# AutoMod, Discord's own filter, from day one on a public server: it only BLOCKS the message (with
# a word to its author) -- nobody is timed out or kicked by a rule. A kind already there is kept
# (Community brought "Block Mention Spam"); only a missing one is added.
$AutoModRules = @(
    @{ Name = 'Block suspected spam'; Trigger = 3; Metadata = @{}
       Message = 'Blocked: this looks like spam. If it is not, ask the staff.' },
    @{ Name = 'Block mention spam'; Trigger = 5; Metadata = @{ mention_total_limit = 5; mention_raid_protection_enabled = $true }
       Message = 'Blocked: too many mentions in one message.' },
    @{ Name = 'Block slurs and sexual content'; Trigger = 4; Metadata = @{ presets = @(2, 3) }
       Message = 'Blocked by the server rules: keep it friendly and safe for work.' }
)

# The categories in English with an emoji, like the owner's own (INFORMATION, COMMUNITY); voice last.
$VoiceCategoryName = "$(Get-Emoji 0x1F50A) VOICE"
$EterniaCategoryName = "$((Get-Emoji 0x2694) + [char]0xFE0F) ETERNIA"

# The pinned post in #builds. (Single quotes: a code fence is three backticks, PowerShell's escape.)
$BuildTemplate = @'
**One build per post**, so each one can be found, copied and talked about on its own. Tag its class and its stage.

Copy this and fill it in:
```
Class / subclass:
Stage:
Weapon:
Armour:
Accessories:
Passive tree: (a screenshot)
Stats:
Good against:
```
Screenshots of your gear and your tree help others copy it. Questions about a build go in its post.
'@

# The pinned welcome in #general. $refs: channel name -> mention; $rolePicker: Channels & Roles is on.
function Get-WelcomeText($refs, [bool] $rolePicker) {
    $lines = @(
        "**Welcome to the Eternia Discord!** $(Get-Emoji 0x1F44B)",
        "Eternia is an RPG overhaul for Terraria: bind a Soul to your class, level up, grow your passive tree and earn your subclass at the Wall of Flesh.",
        "",
        "$(Get-Emoji 0x1F4D6) New here? The guides start in $($refs['guides'])",
        "$(Get-Emoji 0x1F4AC) Chat, questions, anything: right here",
        "$(Get-Emoji 0x1F4F8) Show off your runs in $($refs['showcase']) and your builds in $($refs['builds'])",
        "$(Get-Emoji 0x1F4A1) Ideas for the mod: $($refs['suggestions'])",
        "$(Get-Emoji 0x1F41E) Found a bug or a crash? $($refs['bug-reports'])",
        "$(Get-Emoji 0x1F91D) Looking for co-op? $($refs['multiplayer'])",
        "$(Get-Emoji 0x1F4E3) New versions land in $($refs['announcements'])"
    )
    if ($rolePicker) { $lines += @("", "Pick your class and your pings in **Channels & Roles**, at the top of the channel list.") }
    $lines += @("", "Eternia on the Steam Workshop: $WorkshopUrl")
    return ($lines -join "`n")
}

# A sprite as an emoji: the largest whole-number blow-up that fits 128x128, centred, crisp.
function Get-EmojiImage([string] $path) {
    Add-Type -AssemblyName System.Drawing
    $source = [System.Drawing.Image]::FromFile($path)
    try {
        $scale = [Math]::Max(1, [Math]::Floor(128 / [Math]::Max($source.Width, $source.Height)))
        $w = [int]($source.Width * $scale); $h = [int]($source.Height * $scale)
        $canvas = New-Object System.Drawing.Bitmap 128, 128, ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
        $g = [System.Drawing.Graphics]::FromImage($canvas)
        $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::NearestNeighbor
        $g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::Half
        $g.Clear([System.Drawing.Color]::Transparent)
        $g.DrawImage($source, [int]((128 - $w) / 2), [int]((128 - $h) / 2), $w, $h)
        $g.Dispose()
        $stream = New-Object IO.MemoryStream
        $canvas.Save($stream, [System.Drawing.Imaging.ImageFormat]::Png)
        $canvas.Dispose()
        return "data:image/png;base64," + [Convert]::ToBase64String($stream.ToArray())
    } finally { $source.Dispose() }
}

# "{#name}" in a text becomes a link to that channel ("#name" while the server has no such channel).
function Expand-ChannelMentions([string] $source, $channels) {
    $expanded = $source
    foreach ($m in [regex]::Matches($source, '\{#([a-z0-9-]+)\}')) {
        $c = @($channels) | Where-Object { $_.name -eq $m.Groups[1].Value } | Select-Object -First 1
        $expanded = $expanded.Replace($m.Value, $(if ($c) { "<#$($c.id)>" } else { "#" + $m.Groups[1].Value }))
    }
    return $expanded
}

# A fresh id for a new onboarding question or answer (Discord takes any snowflake for new ones).
$script:SnowflakeStep = 0
function New-Snowflake {
    $script:SnowflakeStep++
    $ms = [DateTimeOffset]::UtcNow.ToUnixTimeMilliseconds() - 1420070400000
    return "$(([long]$ms * 4194304) + $script:SnowflakeStep)"
}

# One Channels & Roles question. A question or answer that is already there keeps its id, so the
# members keep what they picked; a class answer wears the class emoji once it exists.
function New-OnboardingPrompt($onboarding, [string] $title, $options, $roleIds, $emojis) {
    $old = @($onboarding.prompts) | Where-Object { $_ -and $_.title -eq $title } | Select-Object -First 1
    $answers = @(foreach ($o in $options) {
        $oldAnswer = if ($old) { @($old.options) | Where-Object { $_.title -eq $o.Title } | Select-Object -First 1 }
        $answer = @{
            id = $(if ($oldAnswer) { "$($oldAnswer.id)" } else { New-Snowflake })
            title = $o.Title; description = $o.Text
            role_ids = @("$($roleIds[$o.Role])"); channel_ids = @()
        }
        $custom = @($emojis) | Where-Object { $_ -and $_.name -eq $o.Role } | Select-Object -First 1
        if ($custom) { $answer.emoji_id = "$($custom.id)" } else { $answer.emoji_name = $o.Unicode }
        $answer
    })
    return @{
        id = $(if ($old) { "$($old.id)" } else { New-Snowflake })
        type = 0; title = $title; single_select = $false; required = $false; in_onboarding = $true
        options = $answers
    }
}

# ================================================================================================
# The commands
# ================================================================================================

$script:Token = Get-Token
$cfg = Get-Config

switch ($Command) {

    'status' {
        $me = Invoke-Discord GET "/users/@me"
        "Bot: $($me.username) (id $($me.id))"
        $guilds = @(Invoke-Discord GET "/users/@me/guilds")
        if ($guilds.Count -eq 0) { "The bot is in no server yet: run .\tools\discord.ps1 invite"; break }
        foreach ($g in $guilds) { "Server: $($g.name) (id $($g.id))" }
        $guildId = Resolve-Guild $cfg
        $info = Invoke-Discord GET "/guilds/$guildId"
        "Community enabled: " + (@($info.features) -contains 'COMMUNITY')
        foreach ($name in @('categoryId', 'announcementsId', 'forumId', 'guidesForumId', 'devlogId', 'generalId', 'showcaseId', 'buildsId', 'suggestionsId', 'multiplayerId', 'patronLoungeId')) {
            if ($cfg.$name) { "  $name = $($cfg.$name)" }
        }
        if ($cfg.lastReportsCheck) { "Last check of the reports: $($cfg.lastReportsCheck)" }
        if (-not $All) { break }

        # status -All: the whole server as it is -- every channel and role, the welcome, the members.
        $counted = Invoke-Discord GET "/guilds/$($guildId)?with_counts=true"
        $channels = @(Invoke-Discord GET "/guilds/$guildId/channels")
        $roles = @(Invoke-Discord GET "/guilds/$guildId/roles")
        $typeNames = @{ 0 = 'text'; 2 = 'voice'; 4 = 'category'; 5 = 'announcement'; 13 = 'stage'; 15 = 'forum'; 16 = 'media' }
        function Get-ChannelName([string] $id) {
            if (-not $id) { return "(none)" }
            $c = $channels | Where-Object { $_.id -eq $id } | Select-Object -First 1
            if ($c) { return "#$($c.name)" } else { return "($id)" }
        }
        function Format-Channel($c) {
            $hidden = @($c.permission_overwrites) | Where-Object { $_.id -eq "$guildId" -and ([long]$_.deny -band $Permission.ViewChannel) }
            $mute = @($c.permission_overwrites) | Where-Object { $_.id -eq "$guildId" -and ([long]$_.deny -band $Permission.SendMessages) }
            return "#$($c.name) [$($typeNames[[int]$c.type])] $($c.id)" + $(if ($hidden) { " (private)" } elseif ($mute) { " (read-only)" } else { "" })
        }
        ""
        "Members: about $($counted.approximate_member_count) ($($counted.approximate_presence_count) online)"
        "Join messages go to: $(Get-ChannelName $counted.system_channel_id) (flags $($counted.system_channel_flags)); rules: $(Get-ChannelName $counted.rules_channel_id); Discord's updates: $(Get-ChannelName $counted.public_updates_channel_id)"
        "Description: $(if ($counted.description) { $counted.description } else { '(none)' }); icon: $(if ($counted.icon) { 'yes' } else { 'none' }); features: $(@($counted.features) -join ', ')"
        ""
        "Channels:"
        foreach ($c in @($channels | Where-Object { -not $_.parent_id -and $_.type -ne $TypeCategory } | Sort-Object position)) { "  " + (Format-Channel $c) }
        foreach ($category in @($channels | Where-Object { $_.type -eq $TypeCategory } | Sort-Object position)) {
            "  $($category.name) [category] $($category.id)"
            foreach ($c in @($channels | Where-Object { $_.parent_id -eq $category.id } | Sort-Object position)) { "    " + (Format-Channel $c) }
        }
        ""
        "Roles (top first):"
        foreach ($r in @($roles | Sort-Object position -Descending)) {
            "  $($r.name) $($r.id) color #$('{0:X6}' -f [int]$r.color)" + $(if ($r.hoist) { ", shown apart" } else { "" }) + $(if ($r.managed) { ", managed" } else { "" })
        }
        ""
        try {
            $onboarding = Invoke-Discord GET "/guilds/$guildId/onboarding"
            "Onboarding: enabled $($onboarding.enabled), $(@($onboarding.prompts).Count) questions, $(@($onboarding.default_channel_ids).Count) default channels"
        } catch { "Onboarding: not readable ($($_.Exception.Message))" }
        "Custom emojis: $(@(Invoke-Discord GET "/guilds/$guildId/emojis").Count)"
    }

    'invite' {
        $app = Invoke-Discord GET "/oauth2/applications/@me"
        $bits = [long]0
        foreach ($value in $Permission.Values) { $bits = $bits -bor $value }
        "Open this link, pick the Eternia server and press Authorize:"
        "https://discord.com/oauth2/authorize?client_id=$($app.id)&scope=bot&permissions=$bits"
        "(It asks for: " + ($Permission.Keys -join ', ') + ". Never Administrator.)"
    }

    'setup' {
        $guildId = Resolve-Guild $cfg
        $info = Invoke-Discord GET "/guilds/$guildId"
        $community = @($info.features) -contains 'COMMUNITY'
        if (-not $community) {
            throw "Enable Community first (Server Settings -> Enable Community): forums and announcement channels need it."
        }

        $me = Invoke-Discord GET "/users/@me"
        $channels = @(Invoke-Discord GET "/guilds/$guildId/channels")
        function Find-Channel([string] $name, [int] $type) { return $channels | Where-Object { $_.name -eq $name -and $_.type -eq $type } | Select-Object -First 1 }

        # (By its saved id first: community renames it with an emoji.)
        $category = $channels | Where-Object { $cfg.categoryId -and "$($_.id)" -eq "$($cfg.categoryId)" } | Select-Object -First 1
        if (-not $category) { $category = $channels | Where-Object { $_.type -eq $TypeCategory -and $_.name -match 'ETERNIA' } | Select-Object -First 1 }
        $announcements = Find-Channel 'announcements' $TypeAnnouncement
        $forum = Find-Channel 'bug-reports' $TypeForum
        $guidesForum = Find-Channel 'guides' $TypeForum
        $devlog = Find-Channel 'dev-log' $TypeText

        # Read-only for everyone: @everyone may not send; the bot may (a webhook always may).
        $readOnly = @(
            @{ id = "$guildId"; type = 0; allow = "0"; deny = "$($Permission.SendMessages)" },
            @{ id = "$($me.id)"; type = 1; allow = "$($Permission.SendMessages -bor $Permission.EmbedLinks)"; deny = "0" }
        )

        # A read-only forum: nobody else opens posts or answers in them; the bot does both.
        $readOnlyForum = @(
            @{ id = "$guildId"; type = 0; allow = "0"; deny = "$($Permission.SendMessages -bor $Permission.SendMessagesInThreads)" },
            @{ id = "$($me.id)"; type = 1; allow = "$($Permission.SendMessages -bor $Permission.SendMessagesInThreads -bor $Permission.EmbedLinks)"; deny = "0" }
        )

        "Server: $($info.name)"
        "  category ETERNIA .............. " + $(if ($category) { "exists ($($category.id))" } else { "will be created" })
        "  #announcements (read-only) .... " + $(if ($announcements) { "exists ($($announcements.id)) -- the bot gets permission to post in it (a read-only channel denies everyone, the bot included)" } else { "will be created" })
        "  #bug-reports (forum) .......... " + $(if ($forum) { "exists ($($forum.id))" } else { "will be created, with tags Bug, Crash, Balance, Suggestion, Fixed (only mods apply Fixed), the posting guidelines, a pinned READ FIRST post, and a tag required on every post" })
        "  #guides (forum, read-only) .... " + $(if ($guidesForum) { "exists ($($guidesForum.id))" } else { "will be created, tags Getting started, Warrior, Mage, In progress; the guides themselves go in with the guides command" })
        "  #dev-log (read-only) .......... " + $(if ($devlog) { "exists ($($devlog.id))" } else { "will be created, with a webhook for GitHub pushes (its URL goes to the clipboard, never to the screen)" })

        if (-not $Yes) { "DRY RUN -- nothing was changed. Run again with -Yes to do it."; break }

        if (-not $category) {
            $category = Invoke-Discord POST "/guilds/$guildId/channels" @{ name = 'ETERNIA'; type = $TypeCategory }
        }

        if (-not $announcements) {
            $announcements = Invoke-Discord POST "/guilds/$guildId/channels" @{
                name = 'announcements'; type = $TypeAnnouncement; parent_id = $category.id
                topic = "New versions of Eternia and what changed. Follow it to get them in your own server."
                permission_overwrites = $readOnly
            }
        } else {
            # The owner's own channel: left where it is, as it is -- only the bot is let in to post.
            Invoke-Discord PUT "/channels/$($announcements.id)/permissions/$($me.id)" @{
                type = 1; allow = "$($Permission.SendMessages -bor $Permission.EmbedLinks)"; deny = "0"
            } | Out-Null
        }

        if (-not $forum) {
            $forum = Invoke-Discord POST "/guilds/$guildId/channels" @{
                name = 'bug-reports'; type = $TypeForum; parent_id = $category.id
                topic = $ReportGuidelines
                available_tags = @(
                    @{ name = 'Bug';        moderated = $false; emoji_name = (Get-Emoji 0x1F41E) },
                    @{ name = 'Crash';      moderated = $false; emoji_name = (Get-Emoji 0x1F4A5) },
                    @{ name = 'Balance';    moderated = $false; emoji_name = ((Get-Emoji 0x2696) + [char]0xFE0F) },
                    @{ name = 'Suggestion'; moderated = $false; emoji_name = (Get-Emoji 0x1F4A1) },
                    @{ name = 'Fixed';      moderated = $true;  emoji_name = (Get-Emoji 0x2705) }
                )
            }

            $post = Invoke-Discord POST "/channels/$($forum.id)/threads" @{ name = 'READ FIRST: how to report'; message = @{ content = $ReadFirst } }
            Invoke-Discord PATCH "/channels/$($post.id)" @{ flags = $ThreadPinned } | Out-Null
            Invoke-Discord PATCH "/channels/$($forum.id)" @{ flags = $ForumRequireTag } | Out-Null
            Set-ConfigValue $cfg 'readFirstId' "$($post.id)"
        }

        if (-not $guidesForum) {
            $guidesForum = Invoke-Discord POST "/guilds/$guildId/channels" @{
                name = 'guides'; type = $TypeForum; parent_id = $category.id
                topic = $GuidesGuidelines
                permission_overwrites = $readOnlyForum
                available_tags = @(
                    @{ name = 'Getting started'; moderated = $true; emoji_name = (Get-Emoji 0x1F4D6) },
                    @{ name = 'Warrior';         moderated = $true; emoji_name = ((Get-Emoji 0x2694) + [char]0xFE0F) },
                    @{ name = 'Mage';            moderated = $true; emoji_name = (Get-Emoji 0x2728) },
                    @{ name = 'In progress';     moderated = $true; emoji_name = (Get-Emoji 0x1F6A7) }
                )
            }
        }

        if (-not $devlog) {
            $devlog = Invoke-Discord POST "/guilds/$guildId/channels" @{
                name = 'dev-log'; type = $TypeText; parent_id = $category.id
                topic = "Every change pushed to the Eternia repository, as it lands."
                permission_overwrites = $readOnly
            }

            $hook = Invoke-Discord POST "/channels/$($devlog.id)/webhooks" @{ name = 'GitHub' }
            Set-Clipboard -Value "https://discord.com/api/webhooks/$($hook.id)/$($hook.token)/github"
            "The GitHub webhook URL is on the clipboard. In GitHub: Dake64/Eterniamod- -> Settings -> Webhooks -> Add webhook ->"
            "  Payload URL: paste it   Content type: application/json   Which events: Just the push event   -> Add webhook"
        }

        Set-ConfigValue $cfg 'guildId' "$guildId"
        Set-ConfigValue $cfg 'categoryId' "$($category.id)"
        Set-ConfigValue $cfg 'announcementsId' "$($announcements.id)"
        Set-ConfigValue $cfg 'forumId' "$($forum.id)"
        Set-ConfigValue $cfg 'guidesForumId' "$($guidesForum.id)"
        Set-ConfigValue $cfg 'devlogId' "$($devlog.id)"
        Save-Config $cfg
        "Done. The channels are saved in $ConfigFile."
    }

    'reports' {
        Assert-Channels $cfg
        $active = Invoke-Discord GET "/guilds/$($cfg.guildId)/threads/active"
        $since = if ($cfg.lastReportsCheck) { [DateTime]::Parse($cfg.lastReportsCheck) } else { [DateTime]::MinValue }
        $newCount = 0

        # The bug reports, and the ideas once #suggestions exists; pinned posts (READ FIRST) are skipped.
        $forums = @(@{ Id = "$($cfg.forumId)"; Label = 'Bug reports' })
        if ($cfg.suggestionsId) { $forums += @{ Id = "$($cfg.suggestionsId)"; Label = 'Suggestions' } }
        foreach ($f in $forums) {
            $forum = Invoke-Discord GET "/channels/$($f.Id)"
            $tagNames = @{}
            foreach ($t in @($forum.available_tags)) { $tagNames["$($t.id)"] = $t.name }

            $threads = @(@($active.threads) | Where-Object { $_.parent_id -eq $f.Id })
            if ($All) {
                $archived = Invoke-Discord GET "/channels/$($f.Id)/threads/archived/public?limit=50"
                $threads += @($archived.threads)
            }
            $threads = @($threads | Where-Object { $_.id -ne $cfg.readFirstId -and -not ([int]$_.flags -band $ThreadPinned) } | Sort-Object { [uint64]$_.id } -Descending | Select-Object -First $Limit)

            ""
            "$($f.Label): $($threads.Count) shown" + $(if ($All) { " (open and archived)" } else { " (open)" })

            foreach ($t in $threads) {
                $created = Get-SnowflakeTime $t.id
                $isNew = $created -gt $since
                if ($isNew) { $newCount++ }
                $tags = @(@($t.applied_tags) | ForEach-Object { $tagNames["$_"] }) -join ', '
                $starter = $null
                try { $starter = Invoke-Discord GET "/channels/$($t.id)/messages/$($t.id)" } catch {}
                $author = if ($starter) { if ($starter.author.global_name) { $starter.author.global_name } else { $starter.author.username } } else { "?" }
                ""
                ($(if ($isNew) { "[NEW] " } else { "      " }) + "$($t.id)  `"$($t.name)`"  [$tags]  by $author, $($created.ToString('yyyy-MM-dd HH:mm')), $($t.message_count) replies")
                if ($starter) {
                    "      " + (Get-OneLine $starter.content 500)
                    $files = @(@($starter.attachments) | ForEach-Object { $_.filename })
                    if ($files.Count -gt 0) { "      attachments: " + ($files -join ', ') }
                    if (-not $starter.content -and $files.Count -eq 0) { "      (empty -- if every report reads empty, turn on Message Content Intent for the bot)" }
                }
            }
        }

        ""
        "$newCount new since the last check."
        Set-ConfigValue $cfg 'lastReportsCheck' ((Get-Date).ToString('o'))
        Save-Config $cfg
    }

    'read' {
        if (-not $Thread) { throw "read needs -Thread <id> (the id reports prints)." }
        $channel = Invoke-Discord GET "/channels/$Thread"
        $messages = @(Invoke-Discord GET "/channels/$Thread/messages?limit=100")
        [array]::Reverse($messages)
        "`"$($channel.name)`" -- $($messages.Count) messages"
        foreach ($m in $messages) {
            $who = if ($m.author.global_name) { $m.author.global_name } else { $m.author.username }
            ""
            "--- $who, $((Get-SnowflakeTime $m.id).ToString('yyyy-MM-dd HH:mm'))"
            $m.content
            foreach ($a in @($m.attachments)) { "[attachment] $($a.filename): $($a.url)" }
        }
    }

    'announce' {
        Assert-Channels $cfg
        $path = if ($File) { $File } else { Join-Path $RepoRoot "changelog.txt" }
        $notes = (Get-Content -Raw -Encoding UTF8 $path).Trim()
        $lines = $notes -split "`r?`n"
        $title = $lines[0].Trim()
        $body = (($lines | Select-Object -Skip 1) -join "`n").Trim()
        if ($body.Length -gt 4000) { throw "The notes are $($body.Length) characters; an announcement holds 4000. Tighten changelog.txt." }
        $version = [regex]::Match((Get-Content -Raw (Join-Path $RepoRoot "build.txt")), '(?m)^version = (\S+)').Groups[1].Value
        $content = "**Eternia $version is out on the Steam Workshop!** $WorkshopUrl"
        # The opt-in @Release Pings role (community) hears about it; nobody else is pinged.
        $pingRole = if ($cfg.roles -and $cfg.roles.releasePings) { "$($cfg.roles.releasePings)" } else { "" }
        if ($pingRole) { $content = "<@&$pingRole> $content" }

        "#announcements will get:"
        $content
        "[embed] $title"
        $body
        if ($pingRole) { ""; "(It pings @Release Pings: only the members who asked for it.)" }
        if (-not $Yes) { ""; "DRY RUN -- nothing was posted. Run again with -Yes to post it."; break }

        $message = Invoke-Discord POST "/channels/$($cfg.announcementsId)/messages" @{
            content = $content
            allowed_mentions = @{ parse = @(); roles = @($pingRole | Where-Object { $_ }) }
            embeds = @(@{ title = $title; description = $body; url = $WorkshopUrl; color = 0xB01E2D })
        }
        try { Invoke-Discord POST "/channels/$($cfg.announcementsId)/messages/$($message.id)/crosspost" | Out-Null } catch {}
        "Posted (message $($message.id))."
    }

    'reply' {
        if (-not $Thread -or -not $Text) { throw "reply needs -Thread <id> and -Text `"...`"." }
        if ($Text.Length -gt 2000) { throw "A Discord message holds 2000 characters; this is $($Text.Length)." }
        $channel = Invoke-Discord GET "/channels/$Thread"
        "Reply to `"$($channel.name)`":"
        $Text
        if (-not $Yes) { ""; "DRY RUN -- nothing was posted. Run again with -Yes to post it."; break }
        $message = Invoke-Discord POST "/channels/$Thread/messages" @{ content = $Text; allowed_mentions = @{ parse = @() } }
        "Posted (message $($message.id))."
    }

    'tag' {
        Assert-Channels $cfg
        if (-not $Thread -or -not $Tag) { throw "tag needs -Thread <id> and -Tag <name>." }
        # The post's own forum: #bug-reports (Fixed...) or #suggestions (Planned, Added...).
        $channel = Invoke-Discord GET "/channels/$Thread"
        $forum = Invoke-Discord GET "/channels/$($channel.parent_id)"
        $wanted = @($forum.available_tags) | Where-Object { $_.name -ieq $Tag } | Select-Object -First 1
        if (-not $wanted) { throw "#$($forum.name) has no tag '$Tag': " + ((@($forum.available_tags) | ForEach-Object { $_.name }) -join ', ') }
        $tags = @(@($channel.applied_tags) | ForEach-Object { "$_" })
        if ($tags -contains "$($wanted.id)") { "`"$($channel.name)`" already carries $($wanted.name)."; break }
        $tags = @($tags + "$($wanted.id)" | Select-Object -Last 5)
        "`"$($channel.name)`" gets the tag $($wanted.name)."
        if (-not $Yes) { "DRY RUN -- nothing was changed. Run again with -Yes to do it."; break }
        Invoke-Discord PATCH "/channels/$Thread" @{ applied_tags = $tags } | Out-Null
        "Tagged."
    }

    'archive' {
        if (-not $Thread) { throw "archive needs -Thread <id>." }
        $channel = Invoke-Discord GET "/channels/$Thread"
        if (-not $channel.thread_metadata) { throw "$Thread is not a post." }
        if ($channel.thread_metadata.archived) { "`"$($channel.name)`" is archived already."; break }
        "`"$($channel.name)`" gets archived (nothing is deleted)."
        if (-not $Yes) { "DRY RUN -- nothing was changed. Run again with -Yes to do it."; break }
        Invoke-Discord PATCH "/channels/$Thread" @{ archived = $true } | Out-Null
        "Archived."
    }

    'guides' {
        if (-not $cfg.guidesForumId) { throw "The #guides forum is not set up yet: run .\tools\discord.ps1 setup (then setup -Yes)." }
        $forum = Invoke-Discord GET "/channels/$($cfg.guidesForumId)"
        $tagIds = @{}
        foreach ($t in @($forum.available_tags)) { $tagIds[$t.name] = "$($t.id)" }
        $posted = if ($cfg.guides) { $cfg.guides } else { [pscustomobject]@{} }
        $previewDir = Join-Path $StateDir "guides-preview"
        New-Item -ItemType Directory -Force $previewDir | Out-Null

        # A guide that names another links to that guide's post here, once it has one.
        $guildId = Resolve-Guild $cfg
        $links = @{}
        foreach ($g in $Guides) {
            $other = $posted.([IO.Path]::GetFileNameWithoutExtension($g.File))
            if ($other -and $other.threadId) { $links[[IO.Path]::GetFileNameWithoutExtension($g.File)] = "https://discord.com/channels/$guildId/$($other.threadId)" }
        }

        # The plan (D-085; owner, 2026-12-26: "muestra todas las armas, accesorios, armaduras de cada subclase ... que todo se vea
        # visual"): a guide is its short text with the HOW IT PLAYS picture, then ONE PICTURE A MESSAGE -- Discord crops and shrinks
        # two that share one -- and last the full guide as a file. docs/discord-guides/<card>.md is the short text;
        # tools/gen_guide_cards.ps1 draws HOW IT PLAYS and tools/gen_guides.js the rest. Signed with its date only: no link to
        # GitHub (2026-10-06, the players' door is the Discord).
        $views = @(
            @{ Name = 'pre';          Icon = 0x1F332; Title = 'The road, before the Wall';        Text = 'What to carry against each boss, and how to fight it.' }
            @{ Name = 'hard';         Icon = 0x1F525; Title = 'The road, in hardmode';            Text = 'What to carry against each boss, and what your mechanic gains on the way.' }
            @{ Name = 'weapons-pre';  Icon = 0x1F5E1; Title = 'Every weapon, before the Wall';    Text = 'The number is the damage; the mouse says what each click does.' }
            @{ Name = 'weapons-hard'; Icon = 0x1F5E1; Title = 'Every weapon, in hardmode';        Text = 'Most are made from an earlier one: look at what it can become before you sell it.' }
            @{ Name = 'armour';       Icon = 0x1F6E1; Title = 'Every armour';                     Text = 'Your sets grow one from another. The soul metals below are for any class.' }
            @{ Name = 'accessories';  Icon = 0x1F48D; Title = 'Every accessory';                  Text = 'They fuse until the whole family fits in one slot.' }
        )
        $startViews = @(
            @{ Name = 'pre';          Icon = 0x1F332; Title = 'The road, before the Wall';        Text = 'How to call each boss, how far it raises your level cap and what it opens.' }
            @{ Name = 'hard';         Icon = 0x1F525; Title = 'The road, in hardmode';            Text = 'From the Wall of Flesh to the Moon Lord.' }
        )
        $cardsDir = Join-Path $RepoRoot "docs\discord-guides"
        $signed = "-# Updated $((Get-Date).ToString('yyyy-MM-dd'))"
        $plan = @()
        foreach ($guide in $Guides) {
            $key = [IO.Path]::GetFileNameWithoutExtension($guide.File)
            $shortFile = Join-Path $cardsDir "$($guide.Card).md"
            $playPng = Join-Path $cardsDir "$($guide.Card)-play.png"
            $fullGuide = Join-Path $RepoRoot $guide.File
            $isStart = $guide.Card -eq 'start'
            $mine = if ($isStart) { $startViews } else { $views }
            $pictures = @($mine | ForEach-Object { Join-Path $cardsDir "$($guide.Card)-$($_.Name).png" })
            foreach ($f in @($shortFile, $playPng, $fullGuide) + $pictures) {
                if (-not (Test-Path $f)) { throw "$f is missing (the pictures: tools\gen_guide_cards.ps1 -Name all, and node tools\gen_guides.js)." }
            }
            $messages = @([pscustomobject]@{ Content = (Get-Plain (Get-Content -Raw -Encoding UTF8 $shortFile)); Files = @($playPng) })
            for ($k = 0; $k -lt $mine.Count; $k++) {
                $messages += [pscustomobject]@{ Content = "## $(Get-Emoji $mine[$k].Icon) $($mine[$k].Title)`n$($mine[$k].Text)"; Files = @($pictures[$k]) }
            }
            if ($isStart) {
                # "Start here" points at every subclass guide's post, class by class.
                $last = "## $(Get-Emoji 0x2728) The twelve subclasses`nEach has its own post here, with its road, its weapons, its armour and its accessories in pictures. **The full guide** to all of this is the file below."
                $byClass = [ordered]@{}
                foreach ($g in $Guides) {
                    $other = [IO.Path]::GetFileNameWithoutExtension($g.File)
                    if ($g.Card -eq 'start' -or -not $links[$other]) { continue }
                    $cls = @($g.Tags)[0]
                    if (-not $byClass.Contains($cls)) { $byClass[$cls] = @() }
                    $byClass[$cls] += "[$($g.Title -replace ' guide$', '')]($($links[$other]))"
                }
                foreach ($cls in $byClass.Keys) { $last += "`n**$cls**: " + ($byClass[$cls] -join ' | ') }
                $lastFiles = @((Join-Path $cardsDir "start-gear.png"), $fullGuide)
            } else {
                $last = "## $(Get-Emoji 0x1F4D6) The full guide`nEvery number, the passive tree, the combat loop and the mistakes to avoid: open the file below to read it all."
                $lastFiles = @($fullGuide)
            }
            $messages += [pscustomobject]@{ Content = "$last`n$signed"; Files = $lastFiles }
            foreach ($m in $messages) { if ($m.Content.Length -gt 2000) { throw "$($guide.Title): a message is $($m.Content.Length) characters; Discord takes 2000." } }
            $previewFile = Join-Path $previewDir "$key.txt"
            (@($messages | ForEach-Object { $_.Content + "`n[files: " + ((@($_.Files) | ForEach-Object { [IO.Path]::GetFileName($_) }) -join ', ') + "]" }) -join "`n`n=============== [next message] ===============`n`n") | Set-Content -Encoding UTF8 $previewFile
            $tagList = @(@($guide.Tags) | ForEach-Object { $tagIds[$_] } | Where-Object { $_ })
            $entry = $posted.$key
            $leftover = if ($entry) { [Math]::Max(0, @($entry.messageIds).Count - $messages.Count) } else { 0 }
            $what = if (-not $entry) { "a new post" } elseif ($leftover) { "EDITED in place (post $($entry.threadId)); its other $leftover messages are emptied" } else { "EDITED in place (post $($entry.threadId))" }
            "$($guide.Title): $($messages.Count) messages, a picture each, the full guide as a file; tags $(@($guide.Tags) -join ', ') -- $what (preview: $previewFile)"
            $plan += [pscustomobject]@{ Guide = $guide; Key = $key; Messages = $messages; TagIds = $tagList }
        }
        # What else speaks of the guides: the forum's own text and READ FIRST's guides line (both
        # called the subclass guides Spanish). Compared as Discord keeps them; only a change is written.
        $topicStale = (Get-Plain $forum.topic) -ne (Get-Plain $GuidesGuidelines)
        if ($topicStale) { "#guides description: updated to the current text." }
        $readFirstStale = $false
        if ($cfg.readFirstId) {
            $readFirstMessage = Invoke-Discord GET "/channels/$($cfg.readFirstId)/messages/$($cfg.readFirstId)"
            $readFirstStale = (Get-Plain $readFirstMessage.content) -ne (Get-Plain $ReadFirst)
            if ($readFirstStale) { "READ FIRST (in #bug-reports): EDITED in place to the current text (its guides line)." }
        }

        if (-not $Yes) { "DRY RUN -- nothing was posted. Run again with -Yes to post them."; break }

        if ($topicStale) {
            Invoke-Discord PATCH "/channels/$($cfg.guidesForumId)" @{ topic = $GuidesGuidelines } | Out-Null
            "Updated: the #guides description."
        }
        if ($readFirstStale) {
            # A forum post goes to sleep after a while; a sleeping post takes no edits.
            Invoke-Discord PATCH "/channels/$($cfg.readFirstId)" @{ archived = $false } | Out-Null
            Invoke-Discord PATCH "/channels/$($cfg.readFirstId)/messages/$($cfg.readFirstId)" @{ content = $ReadFirst; allowed_mentions = @{ parse = @() } } | Out-Null
            "Updated: READ FIRST."
        }

        foreach ($item in $plan) {
            $guide = $item.Guide
            $messages = $item.Messages
            $entry = $posted.($item.Key)
            $ids = New-Object System.Collections.Generic.List[string]

            if (-not $entry) {
                # (Not $thread: PowerShell names are case-blind, and -Thread is a [string] parameter --
                # the new post would be turned into text and lose its id.)
                $m0 = $messages[0]
                $newPost = Invoke-Discord POST "/channels/$($cfg.guidesForumId)/threads" @{
                    name = $guide.Title; applied_tags = $item.TagIds
                    message = @{ content = $m0.Content; allowed_mentions = @{ parse = @() }; attachments = (Get-AttachmentList $m0.Files) }
                } $m0.Files
                $threadId = "$($newPost.id)"
                if (-not $threadId) { throw "Discord created the post for $($guide.Title) but sent no id back." }
                $ids.Add($threadId)       # a forum post's first message carries the post's own id
                for ($k = 1; $k -lt $messages.Count; $k++) {
                    $m = Invoke-Discord POST "/channels/$threadId/messages" @{ content = $messages[$k].Content; allowed_mentions = @{ parse = @() }; attachments = (Get-AttachmentList $messages[$k].Files) } $messages[$k].Files
                    $ids.Add("$($m.id)")
                }
                if ($guide.Pin) { Invoke-Discord PATCH "/channels/$threadId" @{ flags = $ThreadPinned } | Out-Null }
                "Posted: $($guide.Title) ($($messages.Count) messages)"
            } else {
                $threadId = "$($entry.threadId)"
                $edit = @{ name = $guide.Title; applied_tags = $item.TagIds; archived = $false }
                if ($guide.Pin) { $edit.flags = $ThreadPinned }
                Invoke-Discord PATCH "/channels/$threadId" $edit | Out-Null
                foreach ($id in @($entry.messageIds)) { $ids.Add("$id") }
                # What each message holds now (the whole post in one read): only what changed is sent.
                # Discord rate-limits edits (2026-09-24), and a picture is only uploaded again when its
                # file changed (same name and size = the same picture).
                $current = @{}
                foreach ($m in @(Invoke-Discord GET "/channels/$threadId/messages?limit=100")) { $current["$($m.id)"] = $m }
                $edited = 0
                $count = [Math]::Max($messages.Count, $ids.Count)
                for ($k = 0; $k -lt $count; $k++) {
                    if ($k -lt $messages.Count -and $k -lt $ids.Count) {
                        $want = $messages[$k]
                        $have = $current[$ids[$k]]
                        if (-not $have) { throw "$($guide.Title): its message $($ids[$k]) is gone from the post (discord.json's guides entry is out of date)." }
                        if (-not (Test-SameFiles $have $want.Files)) {
                            # attachments lists every file the message keeps: only the new ones, so the old go.
                            Invoke-Discord PATCH "/channels/$threadId/messages/$($ids[$k])" @{ content = $want.Content; attachments = (Get-AttachmentList $want.Files) } $want.Files | Out-Null
                            $edited++
                        } elseif ((Get-Plain $have.content) -ne (Get-Plain $want.Content)) {
                            Invoke-Discord PATCH "/channels/$threadId/messages/$($ids[$k])" @{ content = $want.Content } | Out-Null
                            $edited++
                        }
                    } elseif ($k -lt $messages.Count) {
                        $m = Invoke-Discord POST "/channels/$threadId/messages" @{ content = $messages[$k].Content; allowed_mentions = @{ parse = @() }; attachments = (Get-AttachmentList $messages[$k].Files) } $messages[$k].Files
                        $ids.Add("$($m.id)")
                        $edited++
                    } elseif ($current[$ids[$k]] -and (Get-Plain $current[$ids[$k]].content) -ne "-# (end of the guide)") {
                        # A guide that got shorter: its leftover message is emptied, never deleted.
                        Invoke-Discord PATCH "/channels/$threadId/messages/$($ids[$k])" @{ content = "-# (end of the guide)" } | Out-Null
                        $edited++
                    }
                }
                "Updated: $($guide.Title) ($edited of $count messages changed)"
            }

            # Saved after every guide: a failure halfway keeps what was already posted.
            $posted | Add-Member -NotePropertyName $item.Key -NotePropertyValue ([pscustomobject]@{ threadId = $threadId; messageIds = @($ids) }) -Force
            Set-ConfigValue $cfg 'guides' $posted
            Save-Config $cfg
        }
    }
    'community' {
        $guildId = Resolve-Guild $cfg
        $info = Invoke-Discord GET "/guilds/$guildId"
        if (-not (@($info.features) -contains 'COMMUNITY')) { throw "Enable Community first (Server Settings -> Enable Community)." }
        $me = Invoke-Discord GET "/users/@me"
        $channels = @(Invoke-Discord GET "/guilds/$guildId/channels")
        $roles = @(Invoke-Discord GET "/guilds/$guildId/roles")
        $emojis = @(Invoke-Discord GET "/guilds/$guildId/emojis")
        $onboarding = $null
        try { $onboarding = Invoke-Discord GET "/guilds/$guildId/onboarding" } catch {}

        # What the bot may do here: its own role and @everyone. The server settings need Manage Server
        # and the emojis Create Expressions -- both come from authorizing the bot again (invite).
        $botRole = $roles | Where-Object { $_.managed -and "$($_.tags.bot_id)" -eq "$($me.id)" } | Select-Object -First 1
        $everyoneRole = $roles | Where-Object { "$($_.id)" -eq "$guildId" } | Select-Object -First 1
        $granted = [long]$everyoneRole.permissions
        if ($botRole) { $granted = $granted -bor [long]$botRole.permissions }
        $canSettings = ($granted -band $Permission.ManageGuild) -ne 0
        $canEmojis = ($granted -band $Permission.CreateGuildExpressions) -ne 0

        function Find-Channel([string] $name, [int] $type) { return $channels | Where-Object { $_.name -eq $name -and $_.type -eq $type } | Select-Object -First 1 }
        function Find-Role([string] $name) { return $roles | Where-Object { $_.name -eq $name } | Select-Object -First 1 }
        function Get-ChannelRef([string] $name) { return Expand-ChannelMentions "{#$name}" $channels }

        $category = $channels | Where-Object { $_.type -eq $TypeCategory -and $_.name -match 'COMMUNITY' } | Select-Object -First 1
        $rules = $channels | Where-Object { "$($_.id)" -eq "$($info.rules_channel_id)" } | Select-Object -First 1
        $rulesEveryone = if ($rules) { @($rules.permission_overwrites) | Where-Object { $_.id -eq "$guildId" } | Select-Object -First 1 }
        $mute = $Permission.SendMessages -bor $Permission.SendMessagesInThreads
        $rulesOpen = $rules -and -not ($rulesEveryone -and ([long]$rulesEveryone.deny -band $Permission.SendMessages))
        # #bug-reports sends ideas to #suggestions now: its description and READ FIRST follow.
        $bugForum = $channels | Where-Object { "$($_.id)" -eq "$($cfg.forumId)" } | Select-Object -First 1
        $readFirstMessage = $null
        if ($cfg.readFirstId) { try { $readFirstMessage = Invoke-Discord GET "/channels/$($cfg.readFirstId)/messages/$($cfg.readFirstId)" } catch {} }
        $topicStale = [bool]($bugForum -and ((Get-Plain $bugForum.topic) -ne (Get-Plain $ReportGuidelines)))
        $readFirstStale = [bool]($readFirstMessage -and ((Get-Plain $readFirstMessage.content) -ne (Get-Plain $ReadFirst)))
        $missingEmojis = @($CommunityEmojis | Where-Object { $wanted = $_.Name; -not ($emojis | Where-Object { $_.name -eq $wanted }) })

        "Server: $($info.name). The bot " + $(if ($canSettings) { "may change the server settings" } else { "may NOT change the server settings yet (no Manage Server)" }) + " and " + $(if ($canEmojis) { "may add emojis." } else { "may NOT add emojis yet (no Create Expressions)." })
        ""
        "Channels, in " + $(if ($category) { "$($category.name) ($($category.id))" } else { "a new COMMUNITY category" }) + ":"
        foreach ($spec in $CommunityChannels) {
            $existing = Find-Channel $spec.Name $spec.Type
            "  #$($spec.Name) $(if ($spec.Type -eq $TypeForum) { '[forum]' } else { '[text]' }) -- " + $(if ($existing) { "exists ($($existing.id))" } else { "will be created: $($spec.Plan)" })
        }
        ""
        "Roles, top to bottom under the bot's own role; none grants a permission:"
        foreach ($spec in $CommunityRoles) {
            "  $($spec.Name)" + $(if ($spec.Color) { " #$('{0:X6}' -f $spec.Color)" } else { "" }) + $(if ($spec.Hoist) { " (listed apart)" } else { "" }) + " -- $($spec.Note) -- " + $(if (-not (Find-Role $spec.Name)) { "will be created" } elseif ([bool](Find-Role $spec.Name).hoist -ne [bool]$spec.Hoist) { "exists -- will be " + $(if ($spec.Hoist) { "listed apart" } else { "no longer listed apart" }) } else { "exists" })
        }
        ""
        if ($rulesOpen) { "#rules: anyone can still write in it -- it becomes read-only (your rules stay as they are)." }
        "#general: a pinned welcome (what Eternia is, where everything is)" + $(if ($cfg.welcomeMessageId) { " -- posted before: kept in step, edited in place" } else { "" })
        "#builds: a pinned READ FIRST post with a build template" + $(if ($cfg.buildsReadFirstId) { " -- posted before" } else { "" })
        if ($topicStale) { "#bug-reports description: ideas point to #suggestions." }
        if ($readFirstStale) { "READ FIRST (in #bug-reports): EDITED in place -- ideas point to #suggestions." }
        ""
        if ($canSettings) {
            "Join messages: in #general, with the wave reply."
            "Welcome screen: `"$WelcomeScreenText`" + " + (($WelcomeChannels | ForEach-Object { "#$($_.Name)" }) -join ', ')
            "Channels & Roles: `"Which class do you play?`" (Warrior, Mage, Ranger, Summoner) and `"What should we ping you about?`" (new versions, test builds); every public channel shown by default."
        } else {
            "WAITING FOR MANAGE SERVER: join messages in #general, the welcome screen, and Channels & Roles -- the picker that hands out the class and ping roles. Run .\tools\discord.ps1 invite, open the link and Authorize again: the bot stays, it gets the new permissions."
        }
        $emojiList = ($missingEmojis | ForEach-Object { ":$($_.Name):" }) -join ' '
        if ($missingEmojis.Count -eq 0) { "Emojis: all there." } elseif ($canEmojis) { "Emojis from the mod's sprites: $emojiList" } else { "WAITING FOR CREATE EXPRESSIONS: the emojis $emojiList from the mod's sprites (the same invite)." }

        # The polish: AutoMod, the server's description, the categories in English and in order.
        $autoMod = @()
        if ($canSettings) { try { $autoMod = @(Invoke-Discord GET "/guilds/$guildId/auto-moderation/rules") } catch {} }
        $missingAutoMod = @($AutoModRules | Where-Object { $kind = $_.Trigger; -not ($autoMod | Where-Object { $_.trigger_type -eq $kind }) })
        if ($canSettings) {
            if ($missingAutoMod.Count -gt 0) { "AutoMod (blocks the message, nothing more): " + (($missingAutoMod | ForEach-Object { $_.Name }) -join ', ') + $(if ($autoMod.Count) { "; kept: " + ((@($autoMod) | ForEach-Object { $_.name }) -join ', ') } else { "" }) } else { "AutoMod: all there." }
            if ($info.description -ne $WelcomeScreenText) { "Server description: `"$WelcomeScreenText`"" }
        }
        $voiceCategory = $channels | Where-Object { $_.type -eq $TypeCategory -and $_.name -in @('Canales de voz', 'Voice Channels') } | Select-Object -First 1
        $eterniaCategory = $channels | Where-Object { "$($_.id)" -eq "$($cfg.categoryId)" -and $_.name -eq 'ETERNIA' } | Select-Object -First 1
        if ($voiceCategory) { "Category `"$($voiceCategory.name)`" -> `"$VoiceCategoryName`" (English, like the others), moved to the bottom." }
        if ($eterniaCategory) { "Category `"ETERNIA`" -> `"$EterniaCategoryName`" (an emoji, like the others)." }

        if (-not $Yes) { "DRY RUN -- nothing was changed. Run again with -Yes to do it."; break }

        # 1. The roles first (the hidden lounge needs the Patron role), then in order under the bot's.
        $roleIds = [ordered]@{}
        foreach ($spec in $CommunityRoles) {
            $role = Find-Role $spec.Name
            if (-not $role) {
                $role = Invoke-Discord POST "/guilds/$guildId/roles" @{ name = $spec.Name; color = $spec.Color; hoist = [bool]$spec.Hoist; mentionable = $false; permissions = "0" }
                "Created the role $($spec.Name)."
            } elseif ([bool]$role.hoist -ne [bool]$spec.Hoist) {
                # Only whether it is listed apart is kept in step: its name and colour are the owner's.
                Invoke-Discord PATCH "/guilds/$guildId/roles/$($role.id)" @{ hoist = [bool]$spec.Hoist } | Out-Null
                "The role $($spec.Name) is " + $(if ($spec.Hoist) { "listed apart now." } else { "no longer listed apart." })
            }
            $roleIds[$spec.Key] = "$($role.id)"
        }
        Set-ConfigValue $cfg 'roles' ([pscustomobject]$roleIds)
        Save-Config $cfg
        try {
            $roles = @(Invoke-Discord GET "/guilds/$guildId/roles")
            $botRole = $roles | Where-Object { $_.managed -and "$($_.tags.bot_id)" -eq "$($me.id)" } | Select-Object -First 1
            $slot = [int]$botRole.position - 1
            $moves = @()
            foreach ($spec in $CommunityRoles) { $moves += @{ id = $roleIds[$spec.Key]; position = $slot }; $slot-- }
            Invoke-Discord PATCH "/guilds/$guildId/roles" $moves | Out-Null
            "The roles are in order."
        } catch { "The roles could not be put in order (drag them under the bot's role in Server Settings -> Roles): $($_.Exception.Message)" }

        # 2. The category and its channels.
        if (-not $category) {
            $category = Invoke-Discord POST "/guilds/$guildId/channels" @{ name = "$(Get-Emoji 0x1F4AC) COMMUNITY"; type = $TypeCategory }
            "Created the COMMUNITY category."
        }
        foreach ($spec in $CommunityChannels) {
            $channel = Find-Channel $spec.Name $spec.Type
            if (-not $channel) {
                $body = @{ name = $spec.Name; type = $spec.Type; parent_id = "$($category.id)"; topic = (Expand-ChannelMentions $spec.Topic $channels) }
                if ($spec.Tags) { $body.available_tags = $spec.Tags }
                if ($spec.Reaction) { $body.default_reaction_emoji = @{ emoji_name = $spec.Reaction } }
                if ($spec.PatronsOnly) {
                    # Hidden: @everyone may not see it; the Patron role and the bot may (admins see all).
                    $body.permission_overwrites = @(
                        @{ id = "$guildId"; type = 0; allow = "0"; deny = "$($Permission.ViewChannel)" },
                        @{ id = $roleIds['patron']; type = 0; allow = "$($Permission.ViewChannel)"; deny = "0" },
                        @{ id = "$($me.id)"; type = 1; allow = "$($Permission.ViewChannel -bor $Permission.SendMessages)"; deny = "0" }
                    )
                }
                $channel = Invoke-Discord POST "/guilds/$guildId/channels" $body
                "Created #$($spec.Name)."
            }
            Set-ConfigValue $cfg $spec.Key "$($channel.id)"
        }
        Save-Config $cfg
        # In the order of the list, #general on top (new channels do not land where they read best).
        try {
            $slots = @()
            for ($k = 0; $k -lt $CommunityChannels.Count; $k++) { $slots += @{ id = "$($cfg.($CommunityChannels[$k].Key))"; position = $k } }
            Invoke-Discord PATCH "/guilds/$guildId/channels" $slots | Out-Null
        } catch { "The COMMUNITY channels could not be put in order: $($_.Exception.Message)" }
        $channels = @(Invoke-Discord GET "/guilds/$guildId/channels")

        # 3. #rules read-only (the rules themselves untouched); #bug-reports sends ideas to #suggestions.
        if ($rulesOpen) {
            $allow = if ($rulesEveryone) { [long]$rulesEveryone.allow } else { [long]0 }
            $deny = if ($rulesEveryone) { [long]$rulesEveryone.deny } else { [long]0 }
            Invoke-Discord PUT "/channels/$($rules.id)/permissions/$guildId" @{ type = 0; allow = "$($allow -band -bnot $mute)"; deny = "$($deny -bor $mute)" } | Out-Null
            "#rules is read-only now."
        }
        if ($topicStale) {
            Invoke-Discord PATCH "/channels/$($cfg.forumId)" @{ topic = $ReportGuidelines } | Out-Null
            "Updated: the #bug-reports description."
        }
        if ($readFirstStale) {
            Invoke-Discord PATCH "/channels/$($cfg.readFirstId)" @{ archived = $false } | Out-Null
            Invoke-Discord PATCH "/channels/$($cfg.readFirstId)/messages/$($cfg.readFirstId)" @{ content = $ReadFirst; allowed_mentions = @{ parse = @() } } | Out-Null
            "Updated: READ FIRST."
        }

        # 4. The emojis (the class ones also mark the answers in Channels & Roles).
        if ($canEmojis) {
            foreach ($spec in $missingEmojis) {
                try {
                    $emojis += Invoke-Discord POST "/guilds/$guildId/emojis" @{ name = $spec.Name; image = (Get-EmojiImage (Join-Path $RepoRoot $spec.File)) }
                    "Added the emoji :$($spec.Name):."
                } catch { "The emoji :$($spec.Name): failed: $($_.Exception.Message)" }
            }
        }

        # 5. The server settings: join messages, the welcome screen, Channels & Roles.
        $rolePicker = [bool]($onboarding -and $onboarding.enabled)
        if ($canSettings) {
            try {
                Invoke-Discord PATCH "/guilds/$guildId" @{ system_channel_id = "$($cfg.generalId)"; system_channel_flags = $JoinMessageFlags } | Out-Null
                "Join messages go to #general."
            } catch { "Join messages failed: $($_.Exception.Message)" }
            try {
                $shown = @(foreach ($w in $WelcomeChannels) {
                    $c = $channels | Where-Object { $_.name -eq $w.Name -and $_.type -in @($TypeText, $TypeAnnouncement) } | Select-Object -First 1
                    if ($c) { @{ channel_id = "$($c.id)"; description = $w.Text; emoji_name = $w.Emoji } }
                })
                Invoke-Discord PATCH "/guilds/$guildId/welcome-screen" @{ enabled = $true; description = $WelcomeScreenText; welcome_channels = $shown } | Out-Null
                "The welcome screen is on."
            } catch { "The welcome screen failed: $($_.Exception.Message)" }
            try {
                $prompts = @(
                    (New-OnboardingPrompt $onboarding 'Which class do you play?' $ClassOptions $roleIds $emojis),
                    (New-OnboardingPrompt $onboarding 'What should we ping you about?' $PingOptions $roleIds $emojis)
                )
                $public = @($channels | Where-Object {
                    $c = $_
                    ($c.type -in @($TypeText, $TypeAnnouncement, $TypeForum)) -and -not (@($c.permission_overwrites) | Where-Object { $_.id -eq "$guildId" -and ([long]$_.deny -band $Permission.ViewChannel) })
                } | ForEach-Object { "$($_.id)" })
                Invoke-Discord PUT "/guilds/$guildId/onboarding" @{ prompts = $prompts; default_channel_ids = $public; enabled = $true; mode = 0 } | Out-Null
                $rolePicker = $true
                "Channels & Roles is on: $($prompts.Count) questions, $($public.Count) channels shown by default."
            } catch { "Channels & Roles failed: $($_.Exception.Message)" }
            foreach ($rule in $missingAutoMod) {
                try {
                    Invoke-Discord POST "/guilds/$guildId/auto-moderation/rules" @{
                        name = $rule.Name; event_type = 1; trigger_type = $rule.Trigger; trigger_metadata = $rule.Metadata
                        actions = @(@{ type = 1; metadata = @{ custom_message = $rule.Message } }); enabled = $true
                    } | Out-Null
                    "AutoMod: $($rule.Name) is on."
                } catch { "AutoMod `"$($rule.Name)`" failed: $($_.Exception.Message)" }
            }
            if ($info.description -ne $WelcomeScreenText) {
                try { Invoke-Discord PATCH "/guilds/$guildId" @{ description = $WelcomeScreenText } | Out-Null; "The server description is set." }
                catch { "The server description failed: $($_.Exception.Message)" }
            }
        }

        # The categories: English names with an emoji, and voice at the bottom.
        if ($voiceCategory) { Invoke-Discord PATCH "/channels/$($voiceCategory.id)" @{ name = $VoiceCategoryName } | Out-Null; "Renamed `"$($voiceCategory.name)`" to $VoiceCategoryName." }
        if ($eterniaCategory) { Invoke-Discord PATCH "/channels/$($eterniaCategory.id)" @{ name = $EterniaCategoryName } | Out-Null; "Renamed ETERNIA to $EterniaCategoryName." }
        if ($voiceCategory) {
            try {
                $categories = @(@(Invoke-Discord GET "/guilds/$guildId/channels") | Where-Object { $_.type -eq $TypeCategory } | Sort-Object position)
                $ordered = @($categories | Where-Object { "$($_.id)" -ne "$($voiceCategory.id)" }) + @($categories | Where-Object { "$($_.id)" -eq "$($voiceCategory.id)" })
                $slots = @()
                for ($k = 0; $k -lt $ordered.Count; $k++) { $slots += @{ id = "$($ordered[$k].id)"; position = $k } }
                Invoke-Discord PATCH "/guilds/$guildId/channels" $slots | Out-Null
                "The voice category is at the bottom."
            } catch { "The categories could not be reordered: $($_.Exception.Message)" }
        }

        # 6. The pinned welcome in #general, kept in step with the text here.
        $refs = @{}
        foreach ($n in @('guides', 'showcase', 'builds', 'suggestions', 'bug-reports', 'multiplayer', 'announcements')) { $refs[$n] = Get-ChannelRef $n }
        $welcome = Get-WelcomeText $refs $rolePicker
        $welcomeMessage = $null
        if ($cfg.welcomeMessageId) { try { $welcomeMessage = Invoke-Discord GET "/channels/$($cfg.generalId)/messages/$($cfg.welcomeMessageId)" } catch {} }
        if ($welcomeMessage) {
            if ((Get-Plain $welcomeMessage.content) -ne (Get-Plain $welcome)) {
                Invoke-Discord PATCH "/channels/$($cfg.generalId)/messages/$($cfg.welcomeMessageId)" @{ content = $welcome; allowed_mentions = @{ parse = @() } } | Out-Null
                "Updated: the welcome in #general."
            }
        } else {
            $message = Invoke-Discord POST "/channels/$($cfg.generalId)/messages" @{ content = $welcome; allowed_mentions = @{ parse = @() } }
            Set-ConfigValue $cfg 'welcomeMessageId' "$($message.id)"
            Save-Config $cfg
            "Posted the welcome in #general."
            try { Invoke-Discord PUT "/channels/$($cfg.generalId)/messages/pins/$($message.id)" @{} | Out-Null; "Pinned it." }
            catch {
                try { Invoke-Discord PUT "/channels/$($cfg.generalId)/pins/$($message.id)" @{} | Out-Null; "Pinned it." }
                catch { "(It could not be pinned: $($_.Exception.Message))" }
            }
        }

        # 7. The pinned template in #builds.
        if (-not $cfg.buildsReadFirstId) {
            $post = Invoke-Discord POST "/channels/$($cfg.buildsId)/threads" @{ name = 'READ FIRST: how to post a build'; message = @{ content = $BuildTemplate; allowed_mentions = @{ parse = @() } } }
            Invoke-Discord PATCH "/channels/$($post.id)" @{ flags = $ThreadPinned } | Out-Null
            Set-ConfigValue $cfg 'buildsReadFirstId' "$($post.id)"
            Save-Config $cfg
            "Posted the build template in #builds (pinned)."
        }
        Save-Config $cfg
        "Done. The ids are saved in $ConfigFile."
    }

    'post' {
        if (-not $To -or -not $File) { throw "post needs -To <channel name or id> and -File <the message, a UTF-8 text file>; -Attach <images> is optional." }
        $guildId = Resolve-Guild $cfg
        $channels = @(Invoke-Discord GET "/guilds/$guildId/channels")
        $target = $channels | Where-Object { "$($_.id)" -eq $To -or $_.name -eq $To.TrimStart('#') } | Select-Object -First 1
        if (-not $target) { throw "The server has no channel '$To'." }
        $content = Expand-ChannelMentions ((Get-Content -Raw -Encoding UTF8 $File).Trim()) $channels
        if ($content.Length -gt 2000) { throw "A Discord message holds 2000 characters; this one is $($content.Length)." }
        $files = @($Attach | Where-Object { $_ })
        foreach ($f in $files) { if (-not (Test-Path $f)) { throw "No file at $f." } }
        # A read-only channel (the owner's #mod-news) denies everyone, the bot included (Discord: 403):
        # the bot gets an allow of its own there, the way setup lets it into #announcements.
        $meId = "$((Invoke-Discord GET "/users/@me").id)"
        $mine = @($target.permission_overwrites) | Where-Object { "$($_.id)" -eq $meId } | Select-Object -First 1
        $mutedForAll = @($target.permission_overwrites) | Where-Object { "$($_.id)" -eq "$guildId" -and ([long]$_.deny -band $Permission.SendMessages) }
        $letIn = [bool]($mutedForAll -and -not ($mine -and ([long]$mine.allow -band $Permission.SendMessages)))

        "#$($target.name) will get:"
        $content
        foreach ($f in $files) { "[image] $([IO.Path]::GetFileName($f)) ($([Math]::Round((Get-Item $f).Length / 1KB)) KB)" }
        if ($letIn) { ""; "#$($target.name) is read-only for everyone: the bot gets permission to post there (nothing else changes)." }
        if (-not $Yes) { ""; "DRY RUN -- nothing was posted. Run again with -Yes to post it."; break }

        if ($letIn) {
            $allow = $Permission.SendMessages -bor $Permission.EmbedLinks -bor $Permission.AttachFiles
            if ($mine) { $allow = $allow -bor [long]$mine.allow }
            $deny = if ($mine) { [long]$mine.deny -band -bnot $allow } else { [long]0 }
            Invoke-Discord PUT "/channels/$($target.id)/permissions/$meId" @{ type = 1; allow = "$allow"; deny = "$deny" } | Out-Null
            "The bot may post in #$($target.name) now."
        }
        $posted = Invoke-Discord POST "/channels/$($target.id)/messages" @{ content = $content; allowed_mentions = @{ parse = @() } } $files
        # In an announcement channel the post also goes out to the servers that follow it.
        if ($target.type -eq $TypeAnnouncement) { try { Invoke-Discord POST "/channels/$($target.id)/messages/$($posted.id)/crosspost" @{} | Out-Null } catch {} }
        "Posted (message $($posted.id))."
    }
}

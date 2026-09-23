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
  status                           the bot, its server, the channels this tool manages
  invite                           the link that adds the bot to a server
  setup [-Yes]                     category ETERNIA: #announcements (read-only), #bug-reports (a
                                   forum with tags and a pinned READ FIRST post), #guides (a read-only
                                   forum, one post per guide), #dev-log (read-only, with a webhook for
                                   GitHub pushes, copied to the clipboard)
  guides [-Yes]                    the player guides, in English (docs\progression-guide.md and
                                   docs\en\*-guide.md), posted to #guides, one post each: tables
                                   become lists, every "## " section its own message; a guide posted
                                   before is EDITED in place (never deleted), and the forum's text and
                                   READ FIRST's guides line are kept in step. The dry run writes each
                                   post to %USERPROFILE%\.eternia\guides-preview\
  reports [-All] [-Limit n]        the bug-report forum, newest first; [NEW] since the last check
  read -Thread <id>                one report in full, with its replies
  announce [-File <path>] [-Yes]   post the release notes (changelog.txt) to #announcements
  reply -Thread <id> -Text "" [-Yes]  answer a report
  tag -Thread <id> -Tag Fixed [-Yes]  add a tag to a report (Bug, Crash, Balance, Suggestion, Fixed)

Every command that changes the server is a DRY RUN unless -Yes is given: it prints exactly what
it would do. Claude runs the dry run, shows it to the owner, and passes -Yes only after the owner
says so. The token is never printed. State (the server and channel ids, the last check of the
reports) lives in %USERPROFILE%\.eternia\discord.json, outside the repo.
#>
param(
    [Parameter(Position = 0)]
    [ValidateSet('status', 'invite', 'setup', 'reports', 'read', 'announce', 'reply', 'tag', 'guides')]
    [string] $Command = 'status',
    [string] $Guild,
    [string] $Thread,
    [string] $Text,
    [string] $Tag,
    [string] $File,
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
# (Manage Roles is what lets a new channel be created read-only for everyone else.)
$Permission = [ordered]@{
    ManageChannels        = [long]1 -shl 4
    AddReactions          = [long]1 -shl 6
    ViewChannel           = [long]1 -shl 10
    SendMessages          = [long]1 -shl 11
    ManageMessages        = [long]1 -shl 13
    EmbedLinks            = [long]1 -shl 14
    AttachFiles           = [long]1 -shl 15
    ReadMessageHistory    = [long]1 -shl 16
    ManageRoles           = [long]1 -shl 28
    ManageWebhooks        = [long]1 -shl 29
    ManageThreads         = [long]1 -shl 34
    SendMessagesInThreads = [long]1 -shl 38
}

# ================================================================================================
# The token, the calls, the local state
# ================================================================================================

function Get-Token {
    if ($env:ETERNIA_DISCORD_TOKEN) { return $env:ETERNIA_DISCORD_TOKEN.Trim() }
    if (Test-Path $TokenFile) { return (Get-Content -Raw $TokenFile).Trim() }
    throw "No bot token yet. Save ONLY the token in $TokenFile (see the one-time setup at the top of tools\discord.ps1)."
}

# One REST call. The body goes out as UTF-8 JSON; the answer is decoded as UTF-8 by hand (Windows
# PowerShell 5.1 guesses Latin-1 when the charset is missing and mangles every accent). A 429
# waits what Discord asks and tries again.
function Invoke-Discord([string] $Method, [string] $Path, $Body = $null) {
    $headers = @{ Authorization = "Bot $script:Token" }
    for ($attempt = 0; $attempt -lt 5; $attempt++) {
        try {
            $request = @{ Method = $Method; Uri = "$Api$Path"; Headers = $headers; UserAgent = $UserAgent; UseBasicParsing = $true }
            if ($null -ne $Body) {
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
    throw "Discord $Method $Path was rate-limited five times in a row."
}

function Get-Config {
    if (Test-Path $ConfigFile) { return (Get-Content -Raw -Encoding UTF8 $ConfigFile | ConvertFrom-Json) }
    return [pscustomobject]@{}
}

function Set-ConfigValue($cfg, [string] $name, $value) {
    $cfg | Add-Member -NotePropertyName $name -NotePropertyValue $value -Force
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

$GitHubBlob = "https://github.com/Dake64/Eterniamod-/blob/soul-penalty-english-townnpc/"
$GitHubDocs = $GitHubBlob + "docs/"
$MaxChunk = 1900                    # a message holds 2000; the rest is headroom
$Dot = [string][char]0x00B7
$Dash = [string][char]0x2014

# One forum post per guide, all in English (owner, 2026-09-23: "mejor haz que las guias sean en
# ingles"): the subclass guides are translated in docs/en/, the Spanish originals stay in docs/.
# A post is known by its file's bare name, so a guide that moved to docs/en/ edits its old post.
$Guides = @(
    @{ File = 'docs/progression-guide.md';      Title = 'Start here: first steps and progression'; Tags = @('Getting started');   Pin = $true },
    @{ File = 'docs/en/swordsman-guide.md';     Title = 'Swordsman guide';                         Tags = @('Warrior') },
    @{ File = 'docs/en/fighter-guide.md';       Title = 'Fighter guide';                           Tags = @('Warrior') },
    @{ File = 'docs/en/guardian-guide.md';      Title = 'Guardian guide';                          Tags = @('Warrior') },
    @{ File = 'docs/en/infinity-mage-guide.md'; Title = 'Infinity Mage guide (in progress)';       Tags = @('Mage', 'In progress') }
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
# every line break, so a paragraph's lines are joined back into one (as GitHub shows them). Rules
# become blank lines, level-4 headings bold (Discord draws three levels), links to other docs point
# at GitHub, next to the guide ($linkBase: its folder there).
function ConvertTo-DiscordUnits([string] $markdown, [string] $linkBase = $GitHubDocs) {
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
        $line = $line -replace '\]\((?:docs/)?([A-Za-z0-9-]+\.md)\)', ('](' + $linkBase + '$1)')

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
Pick a tag: Bug, Crash, Balance or Suggestion. We tag it Fixed when the fix ships.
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

**Tags:** Bug, Crash, Balance or Suggestion. When a fix ships we tag the post **Fixed** and say in which version.

Guides: in #guides, one post per guide, and on GitHub: https://github.com/Dake64/Eterniamod-/tree/soul-penalty-english-townnpc
"@

$GuidesGuidelines = @"
The player guides, in English, one post per guide. Read-only: questions and reports go to #bug-reports.
"@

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
        foreach ($name in @('categoryId', 'announcementsId', 'forumId', 'guidesForumId', 'devlogId')) {
            if ($cfg.$name) { "  $name = $($cfg.$name)" }
        }
        if ($cfg.lastReportsCheck) { "Last check of the reports: $($cfg.lastReportsCheck)" }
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

        $category = Find-Channel 'ETERNIA' $TypeCategory
        if (-not $category) { $category = Find-Channel 'eternia' $TypeCategory }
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
        $forum = Invoke-Discord GET "/channels/$($cfg.forumId)"
        $tagNames = @{}
        foreach ($t in @($forum.available_tags)) { $tagNames["$($t.id)"] = $t.name }

        $active = Invoke-Discord GET "/guilds/$($cfg.guildId)/threads/active"
        $threads = @(@($active.threads) | Where-Object { $_.parent_id -eq $cfg.forumId })
        if ($All) {
            $archived = Invoke-Discord GET "/channels/$($cfg.forumId)/threads/archived/public?limit=50"
            $threads += @($archived.threads)
        }
        $threads = @($threads | Where-Object { $_.id -ne $cfg.readFirstId } | Sort-Object { [uint64]$_.id } -Descending | Select-Object -First $Limit)

        $since = if ($cfg.lastReportsCheck) { [DateTime]::Parse($cfg.lastReportsCheck) } else { [DateTime]::MinValue }
        $newCount = 0
        "Bug reports: $($threads.Count) shown" + $(if ($All) { " (open and archived)" } else { " (open)" })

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

        "#announcements will get:"
        $content
        "[embed] $title"
        $body
        if (-not $Yes) { ""; "DRY RUN -- nothing was posted. Run again with -Yes to post it."; break }

        $message = Invoke-Discord POST "/channels/$($cfg.announcementsId)/messages" @{
            content = $content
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
        $forum = Invoke-Discord GET "/channels/$($cfg.forumId)"
        $wanted = @($forum.available_tags) | Where-Object { $_.name -ieq $Tag } | Select-Object -First 1
        if (-not $wanted) { throw "The forum has no tag '$Tag': " + ((@($forum.available_tags) | ForEach-Object { $_.name }) -join ', ') }
        $channel = Invoke-Discord GET "/channels/$Thread"
        $tags = @(@($channel.applied_tags) | ForEach-Object { "$_" })
        if ($tags -contains "$($wanted.id)") { "`"$($channel.name)`" already carries $($wanted.name)."; break }
        $tags = @($tags + "$($wanted.id)" | Select-Object -Last 5)
        "`"$($channel.name)`" gets the tag $($wanted.name)."
        if (-not $Yes) { "DRY RUN -- nothing was changed. Run again with -Yes to do it."; break }
        Invoke-Discord PATCH "/channels/$Thread" @{ applied_tags = $tags } | Out-Null
        "Tagged."
    }

    'guides' {
        if (-not $cfg.guidesForumId) { throw "The #guides forum is not set up yet: run .\tools\discord.ps1 setup (then setup -Yes)." }
        $forum = Invoke-Discord GET "/channels/$($cfg.guidesForumId)"
        $tagIds = @{}
        foreach ($t in @($forum.available_tags)) { $tagIds[$t.name] = "$($t.id)" }
        $posted = if ($cfg.guides) { $cfg.guides } else { [pscustomobject]@{} }
        $previewDir = Join-Path $StateDir "guides-preview"
        New-Item -ItemType Directory -Force $previewDir | Out-Null

        # The plan: every guide converted, with what happens to it.
        $plan = @()
        foreach ($guide in $Guides) {
            $key = [IO.Path]::GetFileNameWithoutExtension($guide.File)
            $folder = $guide.File.Substring(0, $guide.File.LastIndexOf('/') + 1)      # docs/ or docs/en/
            $units = ConvertTo-DiscordUnits (Get-Content -Raw -Encoding UTF8 (Join-Path $RepoRoot $guide.File)) ($GitHubBlob + $folder)
            $units.Add('')
            $units.Add("-# Source: $GitHubBlob$($guide.File) $Dot updated $((Get-Date).ToString('yyyy-MM-dd'))")
            $chunks = Join-DiscordChunks $units
            $previewFile = Join-Path $previewDir "$key.txt"
            (@($chunks) -join "`n`n=============== [next message] ===============`n`n") | Set-Content -Encoding UTF8 $previewFile
            $tagList = @(@($guide.Tags) | ForEach-Object { $tagIds[$_] } | Where-Object { $_ })
            $entry = $posted.$key
            "$($guide.Title): $($chunks.Count) messages, tags $(@($guide.Tags) -join ', ') -- " + $(if ($entry) { "EDITED in place (post $($entry.threadId))" } else { "a new post" }) + " (preview: $previewFile)"
            $plan += [pscustomobject]@{ Guide = $guide; Key = $key; Chunks = $chunks; TagIds = $tagList }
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
            $chunks = $item.Chunks
            $entry = $posted.($item.Key)
            $ids = New-Object System.Collections.Generic.List[string]

            if (-not $entry) {
                # (Not $thread: PowerShell names are case-blind, and -Thread is a [string] parameter --
                # the new post would be turned into text and lose its id.)
                $newPost = Invoke-Discord POST "/channels/$($cfg.guidesForumId)/threads" @{
                    name = $guide.Title; applied_tags = $item.TagIds
                    message = @{ content = $chunks[0]; allowed_mentions = @{ parse = @() } }
                }
                $threadId = "$($newPost.id)"
                if (-not $threadId) { throw "Discord created the post for $($guide.Title) but sent no id back." }
                $ids.Add($threadId)       # a forum post's first message carries the post's own id
                for ($k = 1; $k -lt $chunks.Count; $k++) {
                    $m = Invoke-Discord POST "/channels/$threadId/messages" @{ content = $chunks[$k]; allowed_mentions = @{ parse = @() } }
                    $ids.Add("$($m.id)")
                }
                if ($guide.Pin) { Invoke-Discord PATCH "/channels/$threadId" @{ flags = $ThreadPinned } | Out-Null }
                "Posted: $($guide.Title) ($($chunks.Count) messages)"
            } else {
                $threadId = "$($entry.threadId)"
                $edit = @{ name = $guide.Title; applied_tags = $item.TagIds; archived = $false }
                if ($guide.Pin) { $edit.flags = $ThreadPinned }
                Invoke-Discord PATCH "/channels/$threadId" $edit | Out-Null
                foreach ($id in @($entry.messageIds)) { $ids.Add("$id") }
                $count = [Math]::Max($chunks.Count, $ids.Count)
                for ($k = 0; $k -lt $count; $k++) {
                    if ($k -lt $chunks.Count -and $k -lt $ids.Count) {
                        Invoke-Discord PATCH "/channels/$threadId/messages/$($ids[$k])" @{ content = $chunks[$k] } | Out-Null
                    } elseif ($k -lt $chunks.Count) {
                        $m = Invoke-Discord POST "/channels/$threadId/messages" @{ content = $chunks[$k]; allowed_mentions = @{ parse = @() } }
                        $ids.Add("$($m.id)")
                    } else {
                        # A guide that got shorter: its leftover message is emptied, never deleted.
                        Invoke-Discord PATCH "/channels/$threadId/messages/$($ids[$k])" @{ content = "-# (end of the guide)" } | Out-Null
                    }
                }
                "Updated: $($guide.Title) ($($chunks.Count) messages)"
            }

            # Saved after every guide: a failure halfway keeps what was already posted.
            $posted | Add-Member -NotePropertyName $item.Key -NotePropertyValue ([pscustomobject]@{ threadId = $threadId; messageIds = @($ids) }) -Force
            Set-ConfigValue $cfg 'guides' $posted
            Save-Config $cfg
        }
    }
}

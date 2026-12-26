$ErrorActionPreference = "Stop"

# THE DISCORD TOOL (2026-09-23). Owner: "quiero que tu puedas manejarlo y me lo dejes mas facil a
# mi". tools/discord.ps1 drives the Eternia server through Discord's REST API with the owner's
# bot. It holds a secret (the bot token) and it changes a public space, so what has to stay true:
#   - it parses (nobody finds out it is broken on the day of a release);
#   - the token is only READ -- from %USERPROFILE%\.eternia or ETERNIA_DISCORD_TOKEN, never from the
#     repo -- and only goes into the Authorization header;
#   - every command that changes the server is a dry run until -Yes: the owner sees it first;
#   - the invite never asks for Administrator;
#   - the GitHub webhook's URL (a secret too) goes to the clipboard, never to the screen;
#   - it lives in tools\, which the build never packs into the .tmod.

$repoRoot = Split-Path -Parent $PSScriptRoot
$path = Join-Path $repoRoot "tools\discord.ps1"
if (-not (Test-Path $path)) { throw "tools\discord.ps1 is missing." }
$src = (Get-Content -Raw $path) -replace "`r`n", "`n"   # a git checkout brings CRLF; the blocks are matched on LF

# --- 1. It parses ----------------------------------------------------------------------------------
$parseErrors = $null
[void][System.Management.Automation.Language.Parser]::ParseFile($path, [ref]$null, [ref]$parseErrors)
if ($parseErrors.Count -gt 0) { throw "tools\discord.ps1 does not parse: $($parseErrors[0].Message) (line $($parseErrors[0].Extent.StartLineNumber))." }
if ($src -match '[^\x00-\x7F]') { throw "tools\discord.ps1 must stay ASCII: Windows PowerShell 5.1 reads a script without a BOM as ANSI (emoji are built with ConvertFromUtf32)." }

# --- 2. The token: read from outside the repo, only sent in the header -------------------------------
if ($src -notmatch '\$StateDir = Join-Path \$env:USERPROFILE "\.eternia"' -or $src -notmatch '\$TokenFile = Join-Path \$StateDir "discord-token\.txt"') {
    throw "The token lives in %USERPROFILE%\.eternia\discord-token.txt, outside the repo."
}
if ($src -notmatch 'if \(\$env:ETERNIA_DISCORD_TOKEN\)') { throw "The token may also come from ETERNIA_DISCORD_TOKEN." }
$tokenUses = [regex]::Matches($src, '\$script:Token')
if ($tokenUses.Count -ne 2 -or $src -notmatch '\$script:Token = Get-Token' -or $src -notmatch '\$headers = @\{ Authorization = "Bot \$script:Token" \}') {
    throw "The token is read once (Get-Token) and used once (the Authorization header); found $($tokenUses.Count) uses."
}
if ($src -match 'Set-Content[^\n]*\$TokenFile|Out-File[^\n]*\$TokenFile|Add-Content[^\n]*\$TokenFile') { throw "The tool never writes the token file: the owner does, once." }

# --- 3. Every change to the server is a dry run until -Yes -------------------------------------------
function Get-CommandBlock([string] $name) {
    return [regex]::Match($src, "(?s)\n    '$name' \{\n(.*?)\n    \}\n").Groups[1].Value
}
foreach ($command in @('setup', 'announce', 'reply', 'tag', 'archive', 'guides', 'community', 'post')) {
    $block = Get-CommandBlock $command
    if (-not $block) { throw "tools\discord.ps1 has no '$command' command." }
    $gate = $block.IndexOf('if (-not $Yes)')
    $firstWrite = [regex]::Match($block, 'Invoke-Discord (POST|PATCH|PUT|DELETE)')
    if ($gate -lt 0) { throw "'$command' changes the server: it must stop at a dry run unless -Yes." }
    if ($firstWrite.Success -and $firstWrite.Index -lt $gate) { throw "'$command' writes to the server before its -Yes gate." }
    if ($block.Substring($gate, [Math]::Min(200, $block.Length - $gate)) -notmatch 'DRY RUN') { throw "'$command''s dry run must say so." }
}
foreach ($command in @('status', 'invite', 'reports', 'read')) {
    $block = Get-CommandBlock $command
    if (-not $block) { throw "tools\discord.ps1 has no '$command' command." }
    if ($block -match 'Invoke-Discord (POST|PATCH|PUT|DELETE)') { throw "'$command' only reads; it must not change the server." }
}

# --- 3b. No local variable wears a parameter's name ----------------------------------------------------------
# PowerShell names are case-blind: `$thread = <the new post>` assigned to the [string] -Thread
# parameter, the post became text and lost its id, and the first guide was left half-posted.
foreach ($param in @('Command', 'Guild', 'Thread', 'Text', 'Tag', 'File', 'To', 'Attach', 'Limit', 'All', 'Yes')) {
    if ($src -match "(?m)^\s*\`$$param\s*=[^=]") { throw "A variable named `$$param would overwrite the -$param parameter (and its type): rename it." }
}

# --- 3c. #guides gets the guides in English --------------------------------------------------------------
# Owner, 2026-09-23: "mejor haz que las guias sean en ingles". Every guide the tool posts exists and
# none is a Spanish original (a docs\ guide with a docs\en\ translation); no title or text still says
# Spanish; and 'guides' keeps the other texts about the guides in step (they said "Spanish for now").
$guideFiles = @([regex]::Matches($src, "File = '([^']+)'") | ForEach-Object { $_.Groups[1].Value })
if ($guideFiles.Count -lt 5) { throw "The guides table lists the five guides; found $($guideFiles.Count)." }
foreach ($guideFile in $guideFiles) {
    if (-not (Test-Path (Join-Path $repoRoot $guideFile))) { throw "The guides table posts $guideFile, which does not exist." }
    $leaf = Split-Path -Leaf $guideFile
    if ($guideFile -notmatch '^docs/en/' -and (Test-Path (Join-Path $repoRoot "docs\en\$leaf"))) { throw "$guideFile is a Spanish original: #guides posts docs/en/$leaf." }
}
if ($src -match "Title = '[^']*Spanish" -or $src -match 'Spanish for now') { throw "The guides are in English now: no title or text may still say Spanish." }
$guidesBlock = Get-CommandBlock 'guides'
if ($guidesBlock -notmatch 'topic = \$GuidesGuidelines' -or $guidesBlock -notmatch 'content = \$ReadFirst') { throw "'guides' keeps the #guides description and READ FIRST's guides line in step." }

# --- 3d. The community: nothing removed, no role grants power, the patrons' room hidden -----------------------
# Owner, 2026-09-23: "en community agregale cosas para que el server se sienta mas vivo y tambien agrega
# roles para luego en un futuro meter patreon". What 'community' makes must stay harmless: the tool
# never deletes anything (a message, a post, a channel, a role); every role it creates grants no
# permission ("0": @everyone's are enough, so a class or Patreon role can never be a back door);
# #patron-lounge is denied to @everyone; and an announcement pings the opt-in @Release Pings role and
# nobody else (allowed_mentions names that one role; everyone and here are never parsed).
if ($src -match 'Invoke-Discord DELETE') { throw "The tool never deletes: messages, posts, channels and roles are edited or left alone." }
$communityBlock = Get-CommandBlock 'community'
if ($communityBlock -notmatch 'Invoke-Discord POST "/guilds/\$guildId/roles" @\{[^\n]*permissions = "0"') { throw "'community' creates every role with permissions `"0`"." }
if ($communityBlock -notmatch 'PatronsOnly[\s\S]*?@\{ id = "\$guildId"; type = 0; allow = "0"; deny = "\$\(\$Permission\.ViewChannel\)" \}') { throw "#patron-lounge denies @everyone the view." }
# An existing role is kept in step only in whether it is listed apart (owner, 2026-09-24: "que se
# dividan"): never its permissions, and its name and colour stay the owner's.
if ($communityBlock -notmatch 'Invoke-Discord PATCH "/guilds/\$guildId/roles/\$\(\$role\.id\)" @\{ hoist = \[bool\]\$spec\.Hoist \}') { throw "An existing role is only updated in whether it is listed apart (hoist)." }
if ($communityBlock -match 'PATCH "/guilds/\$guildId/roles/[^\n]*(permissions|color|name) =') { throw "An existing role's permissions, colour and name are never changed by the tool." }
$announceBlock = Get-CommandBlock 'announce'
if ($announceBlock -notmatch 'allowed_mentions = @\{ parse = @\(\); roles = @\(\$pingRole') { throw "An announcement may ping only the opt-in @Release Pings role (allowed_mentions: parse nothing, that one role)." }
if ($src -match "parse = @\([^)]*'(everyone|here)'") { throw "The bot never parses @everyone or @here mentions." }
# AutoMod only blocks the message (action 1): no rule of ours times anyone out or sends them away.
if ($communityBlock -notmatch 'auto-moderation/rules" @\{[^}]*\}?[\s\S]{0,200}?actions = @\(@\{ type = 1; metadata = @\{ custom_message') { throw "AutoMod rules only block the message (action type 1)." }

# --- 4. The invite never asks for Administrator ------------------------------------------------------------
$table = [regex]::Match($src, '(?s)\$Permission = \[ordered\]@\{(.*?)\n\}').Groups[1].Value
if (-not $table) { throw "The bot's permissions are one table (`$Permission)." }
if ($table -match 'Administrator' -or $table -match '-shl 3\b') { throw "The bot never asks for Administrator (bit 3)." }
if ((Get-CommandBlock 'invite') -notmatch 'scope=bot&permissions=\$bits') { throw "The invite asks for exactly the table's permissions." }

# --- 5. The webhook URL goes to the clipboard only ------------------------------------------------------------
$setup = Get-CommandBlock 'setup'
if ($setup -notmatch 'Set-Clipboard -Value "https://discord\.com/api/webhooks/\$\(\$hook\.id\)/\$\(\$hook\.token\)/github"') { throw "The GitHub webhook URL (with /github) goes to the clipboard." }
if (([regex]::Matches($src, '\$hook\.token')).Count -ne 1) { throw "The webhook's token appears once: in the clipboard, never on the screen." }

# --- 5b. The players' door is the Discord, not GitHub (owner, 2026-10-06: "puedes quitar el link de github
# de todas partes para que no salga y se metan mejor al discord") ---------------------------------------------
if ($src -match '\$GitHubBlob|\$GitHubDocs' -or $src -match '-# Source:') { throw "The #guides posts no longer link or sign with GitHub: a guide is signed with its date." }
if ($src -notmatch 'function ConvertTo-DiscordUnits\(\[string\] \$markdown, \[hashtable\] \$links = @\{\}\)' -or $src -notmatch '"https://discord\.com/channels/\$guildId/\$\(\$other\.threadId\)"') { throw "A link between guides goes to the other guide's post in #guides (or becomes plain words)." }
foreach ($text in @('ReportGuidelines', 'ReadFirst', 'GuidesGuidelines')) {
    $body = [regex]::Match($src, '\$' + $text + ' = @"([\s\S]*?)"@').Groups[1].Value
    if ([string]::IsNullOrEmpty($body)) { throw "Could not find `$$text in tools\discord.ps1." }
    if ($body -match '(?i)github') { throw "`$$text is posted in the Discord: it sends players to #guides, not to GitHub." }
}

# --- 6. It is a tool, not part of the mod -----------------------------------------------------------------------
$build = Get-Content -Raw (Join-Path $repoRoot "build.txt")
if ($build -notmatch '(?m)^buildIgnore = [^\n]*tools\\\*') { throw "build.txt must keep tools\* out of the .tmod." }

Write-Host "Discord tool source smoke test passed."

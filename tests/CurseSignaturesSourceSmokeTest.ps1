$ErrorActionPreference = "Stop"

# EVERY CURSE WEAPON CURSES ITS OWN WAY (2026-09-30). The owner: "hiciste que cada arma sea unica?"
# -- eleven of the twelve fired the same purple ball and only their numbers told them apart (the
# Doom Orb had its orb). Then "checa todo en cuestion de numero y que no este muy roto comparado a
# las demas armas y que el arbol de pasivas si le sirva". This pins:
#   1. each weapon names a signature of its own (CurseSignatures), printed on its tooltip;
#   2. CurseBolt tags the signature in ai[0] and draws each with a look of its own
#      (CurseBolt_<Look>.png, tools/gen_bolts.ps1), shaped on the first tick of every client;
#   3. what each signature does, and that what they leave behind are the bolt's own children (a
#      Parent source: curse spells too, so the Corruption, the tree and the Ritualist reach them);
#   4. the bolt no longer sets Shadowflame (every weapon has its own curse; Shadowflame is the
#      Ritualist's), and the Doom Orb's orb strikes three times at most (it struck ten).
# The numbers are MagicDps's: what a signature adds on one foe counts as hits there.
#
# 2026-12-24 (D-077): eleven of the twelve no longer fire the bolt: each fights in its own way, with spells of its
# own (Projectiles/Curses), and the tooltip has a line for each button. What they do is pinned by
# CurseMovesSourceSmokeTest; here, the words, CurseBolt (Sin's, and what the others left in it) and the marks.

$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-File($relative) {
    $path = Join-Path $repoRoot $relative
    if (-not (Test-Path $path)) { throw "Missing expected file: $relative" }
    return Get-Content -Raw $path
}

$sig    = Read-File "Content\Progression\CurseSignatures.cs"
$bolt   = Read-File "Content\Projectiles\CurseBolt.cs"
$orb    = Read-File "Content\Projectiles\CurseOrb.cs"
$base   = Read-File "Content\Items\Weapons\Magic\CurseWeapon.cs"
$marks  = Read-File "Content\Globals\CurseMarkGlobalNPC.cs"
$tag    = Read-File "Content\Globals\CurseSpellGlobalProjectile.cs"

# --- 1. One signature a weapon, named on the tooltip ------------------------------------------------
$weapons = [ordered]@{
    "InitiatesGrimoire" = "Hex";      "VoidRod" = "Void";         "EclipseStaff" = "Eclipse"
    "ForbiddenTome" = "Forbidden";    "AbyssalCodex" = "Abyss";   "GrimoireOfSin" = "Sin"
    "CursedStaff" = "Blaze";          "TomeOfTheAbyss" = "Rift";  "DoomOrb" = "Doom"
    "BookOfCollapse" = "Collapse";    "NecronomiconOfEternia" = "Necro"; "ScepterOfTheEnd" = "Sentence"
}
$seen = @{}
foreach ($name in $weapons.Keys) {
    $src = Read-File "Content\Items\Weapons\Magic\$name.cs"
    $s = $weapons[$name]
    if ($src -notmatch "public override int Signature => CurseSignatures\.$s;") { throw "$name curses its own way: Signature => CurseSignatures.$s." }
    if ($seen.ContainsKey($s)) { throw "$name and $($seen[$s]) share the signature $s." }
    $seen[$s] = $name
    if ($sig -notmatch "public const int $s = \d+;") { throw "CurseSignatures has no $s." }
    if ($sig -notmatch "$s => `"[^`"]+`",") { throw "CurseSignatures.NameOf has no name for $s." }
    if ($sig -notmatch "$s => \`$?`"[^`"]{20,}`",") { throw "CurseSignatures.TextOf does not say what $s does." }
    if ($src -match "AoEOnHit|override int Pierce") { throw "$name still sets its blast or its pierce by hand: the signature decides both." }
}
if ($base -notmatch 'public abstract int Signature \{ get; \}' -or
    $base -notmatch 'new TooltipLine\(Mod, "CurseSignature", \$"SIGNATURE - \{CurseSignatures\.NameOf\(Signature\)\}: \{CurseSignatures\.TextOf\(Signature\)\}"\)') {
    throw "CurseWeapon names its signature on the tooltip, the arsenals' way."
}
if ($base -notmatch 'player\.whoAmI,\s*Signature,\s*RefundOnHit,\s*param\);') { throw "A curse weapon's bolt carries its signature (ai[0]), its refund (ai[1]) and the signature's number (ai[2])." }

# (the right button says what it does, on a line of its own)
if ($base -notmatch 'string second = CurseSignatures\.SecondOf\(Signature\);' -or $base -notmatch 'new TooltipLine\(Mod, "CurseSecond", \$"RIGHT CLICK - \{second\}"\)') { throw "CurseWeapon says what its right click does (CurseSignatures.SecondOf)." }
$seconds = [regex]::Match($sig, 'string SecondOf\(int signature\) => signature switch\s*\{([\s\S]*?)\n        \};').Groups[1].Value
foreach ($name in $weapons.Keys) {
    $has = (Read-File "Content\Items\Weapons\Magic\$name.cs") -match 'override bool SecondUse\('
    $says = $seconds -match "$($weapons[$name]) => \`$?`"[^`"]{20,}`","
    if ($has -ne $says) { throw "$($name): what the right click does and what the tooltip says of it (SecondOf) go together." }
}

# --- 2. A look of its own, shaped on every client -----------------------------------------------------
foreach ($look in @("Hex", "Void", "Eclipse", "Forbidden", "Abyss", "Sin", "Blaze", "Rift", "Collapse", "Necro", "Sentence", "Pool", "Flame", "Shard", "Wraith", "BlackSun")) {
    if ($bolt -notmatch [regex]::Escape("`"ETERNIA/Content/Projectiles/CurseBolt_$look`"")) { throw "CurseBolt draws no look for $look." }
    if (-not (Test-Path (Join-Path $repoRoot "Content\Projectiles\CurseBolt_$look.png"))) { throw "CurseBolt_$look.png is missing; run tools\gen_bolts.ps1." }
}
if ($bolt -match 'public override void OnSpawn' -or $bolt -notmatch 'if \(Projectile\.localAI\[0\] == 0f\)\s*\{\s*Projectile\.localAI\[0\] = 1f;\s*Setup\(\);') {
    throw "The bolt's signature shape is set on the first tick of every client, not in OnSpawn."
}
if ($bolt -notmatch 'Projectile\.penetrate = CurseSignatures\.PierceOf\(Signature, IsBlackSun\);') { throw "How far a bolt pierces is its signature's (PierceOf)." }
if ($bolt -notmatch 'if \(Projectile\.owner != Main\.myPlayer\)\s*\{\s*return;\s*\}') { throw "The bolt's economy and its children move on the owner's client only." }

# --- 3. What each signature does ----------------------------------------------------------------------
$does = @(
    @('case CurseSignatures\.Hex:\s*CurseMarkGlobalNPC\.AddHex\(target, Projectile\.owner\);', "HEX: a hit hexes the foe"),
    @('case CurseSignatures\.Void:\s*// The void drags them along its way\.\s*modifiers\.Knockback\.Base \+= CurseSignatures\.VoidKnockback;', "VOID: drags them along its way"),
    @('case CurseSignatures\.Forbidden:\s*Blast\(target, damageDone, cursed, 0f\);\s*Spawn\(CurseSignatures\.Pool,', "FORBIDDEN: bursts and leaves a pool"),
    @('modifiers\.SourceDamage \*= 1f \+ CurseSignatures\.AbyssBonus \* AbyssReached;', "ABYSS: harder the further it flew"),
    @('case CurseSignatures\.Sin when Projectile\.ai\[2\] > 0f:\s*Leap\(target\);', "SIN: leaps while it has leaps left"),
    @('Spawn\(CurseSignatures\.Sin, from\.Center, [^;]*CurseSignatures\.SinShare, Projectile\.ai\[2\] - 1f\);', "SIN: each leap weaker, one leap fewer"),
    @('Main\.projectile\[p\]\.localAI\[1\] = from\.whoAmI \+ 1;', "SIN: a leap never strikes back the foe it left"),
    @('target\.AddBuff\(BuffID\.CursedInferno, CurseSignatures\.InfernoTicks\);', "CURSED BLAZE: Cursed Inferno"),
    @('Spawn\(CurseSignatures\.Flame, Projectile\.Center,', "CURSED BLAZE: a trail of flames"),
    @('Spawn\(CurseSignatures\.Shard, target\.Center,', "RIFT: the blast breaks into shards"),
    @('case CurseSignatures\.Collapse:\s*// It implodes[^\n]*\s*Blast\(target, damageDone, cursed, CurseSignatures\.CollapseKnockback\);', "COLLAPSE: struck and pulled in"),
    @('case CurseSignatures\.Necro when killed:\s*Spawn\(CurseSignatures\.Wraith,', "NECROMANCY: what it kills rises"),
    @('case CurseSignatures\.Sentence:\s*CurseMarkGlobalNPC\.AddSentence\(target, Projectile\.owner, damageDone \* CurseSignatures\.SentenceShare\);', "SENTENCE: a share of every blow, stored")
)
foreach ($d in $does) { if ($bolt -notmatch $d[0]) { throw "$($d[1]) (CurseBolt)." } }
if ($bolt -notmatch 'Projectile\.GetSource_FromThis\(\),') { throw "What a signature leaves behind is the bolt's child (a Parent source), so it is a curse spell too." }
if ($bolt -notmatch 'System\.Math\.Max\(1, \(int\)\(Projectile\.damage \* share\)\),[\s\S]*?signature,\s*0f,\s*param\);') { throw "A child strikes for a share of the bolt and hands back no Energy." }

$sin = Read-File "Content\Items\Weapons\Magic\GrimoireOfSin.cs"
if ($sin -notmatch 'protected override float SignatureParam => CurseSignatures\.SinLeaps;') { throw "SIN: the Grimoire's bolt starts with its leaps." }

# The marks: hexes (only the hexer's spells gain), the sentence (struck on the owner's client).
if ($marks -notmatch 'mark\.HexStacks = System\.Math\.Min\(CurseSignatures\.HexMax, mark\.HexStacks \+ 1\);' -or $marks -notmatch 'mark\.HexTicks = CurseSignatures\.HexTicks;' -or
    $marks -notmatch 'return HexStacks > 0 && HexOwner == owner \? HexStacks \* CurseSignatures\.HexShare : 0f;') {
    throw "HEX: up to five hexes, five seconds from the last, worth 3% each -- to the hexer alone."
}
if ($tag -notmatch 'float hex = mark\.HexBonusFor\(projectile\.owner\);' -or $tag -notmatch 'modifiers\.SourceDamage \*= 1f \+ hex;' -or $tag -notmatch 'if \(!FromCurseSpell') {
    throw "HEX: every curse spell strikes a hexed foe harder -- the vanilla ones and the signatures' children too."
}
if ($marks -notmatch 'mark\.SentenceTicks = CurseSignatures\.SentenceTicks;' -or $marks -notmatch 'owner != Main\.myPlayer' -or $marks -notmatch 'npc\.SimpleStrikeNPC\(damage, [^;]*DamageClass\.Magic\);') {
    throw "SENTENCE: three seconds from the first blow, the stored share strikes -- from the owner's client."
}

# The tree serves them: a blast, a collapse or a sentence strikes with a blow of its own
# (SimpleStrikeNPC calls no hit hook), and Grave Tithe counts the foes those blows kill.
$player = Read-File "Content\Players\CursedMagePlayer.cs"
if ($bolt -notmatch 'DamageClass\.Magic\);\s*cursed\.TitheFor\(npc\);' -or $marks -notmatch 'GetModPlayer<CursedMagePlayer>\(\)\.TitheFor\(npc\);' -or
    $player -notmatch 'public void TitheFor\(NPC target\)') {
    throw "Grave Tithe counts the foes a signature's own blow kills -- a blast, a collapse, a sentence."
}

# --- 4. No Shadowflame of its own; the Doom Orb's beast bites three times a cast ---------------------------
if ($bolt -match 'BuffID\.ShadowFlame' -or $orb -match 'AddBuff\(BuffID\.ShadowFlame') { throw "The curse bolt and the orb set no Shadowflame of their own: it is the Ritualist's." }
foreach ($f in Get-ChildItem (Join-Path $repoRoot "Content\Projectiles\Curses") -Filter *.cs) { if ($f.BaseName -ne 'SpokenWord' -and (Get-Content -Raw $f.FullName) -match 'BuffID\.ShadowFlame') { throw "$($f.BaseName) sets Shadowflame: it is the Ritualist's." } }      # (the promotion's tome always did)
if ((Read-File "Content\Items\Weapons\Magic\DoomOrb.cs") -notmatch 'const int Bites = CurseSignatures\.DoomStrikes;' -or $sig -notmatch 'public const int DoomStrikes = 3;') { throw "What lives in the Doom Orb bites three times a cast (its orb once struck ten)." }

Write-Host "Curse signatures source smoke test passed ($($weapons.Count) weapons, $($seen.Count) signatures)."

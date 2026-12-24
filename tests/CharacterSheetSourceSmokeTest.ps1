$ErrorActionPreference = "Stop"

# THE CHARACTER SHEET (2026-09-17). Owner, on the old Soul page of seven two-number cards:
# "esta bien pero le falta algo para que sea mas notable... esta como de relleno... se supone
# que ahi te dice tus stats como si fuera un personaje de MMORPG". The page is a sheet now:
#   LEFT  who you are -- Soul, subclass, mechanic tier and what deepens it next, level and EXP,
#         the mechanic's resource as a gauge, the skill's cooldown, the Soul's affinities as
#         bars with the dominant one pointing at the promotion, the points spent;
#   RIGHT what you are -- OFFENSE / DEFENSE / MOBILITY rows of the totals the game really uses,
#         each with a tooltip of WHERE IT COMES FROM (stat points, affinity mastery, subclass,
#         milestones, the Combo and the gates for a Fighter) and an honest "the rest".
# The sources MIRROR the maths in EterniaStatsPlayer / SubclassEffectsPlayer / MilestonePlayer,
# so this test pins both sides of every mirror it can.

$repoRoot = Split-Path -Parent $PSScriptRoot
$soul = Get-Content -Raw (Join-Path $repoRoot "Content\UI\SoulUI.cs")
$stats = Get-Content -Raw (Join-Path $repoRoot "Content\Players\EterniaStatsPlayer.cs")
$effects = Get-Content -Raw (Join-Path $repoRoot "Content\Players\SubclassEffectsPlayer.cs")
$milestones = Get-Content -Raw (Join-Path $repoRoot "Content\Players\MilestonePlayer.cs")
$toolkit = Get-Content -Raw (Join-Path $repoRoot "Content\UI\EterniaUI.cs")

# --- The shape --------------------------------------------------------------------------------
if ($soul -notmatch 'EterniaUI\.GetCenteredPanel\(EterniaUI\.HubPageWidth, EterniaUI\.HubPageHeight, 32\)') { throw "The sheet is a page of the size every hub page shares (EterniaUI.HubPageWidth x HubPageHeight; it was 760 wide until 2026-12-20)." }
# 2026-12-23 (D-075, the sky): the left half took the room it needed (400 -> 508, never more than 55%
# of a small window's page).
if ($soul -notmatch 'private const int LeftWidth = 508;' -or $soul -notmatch 'System\.Math\.Min\(LeftWidth, \(int\)\(content\.Width \* 0\.55f\)\)' -or $soul -notmatch 'DrawIdentity\(spriteBatch, left, player, sheet, accent\)' -or $soul -notmatch 'DrawStatSheet\(spriteBatch, right, sheet, accent\);') { throw "Two columns: who you are on the left, what you are on the right." }
foreach ($group in @('"OFFENSE"', '"DEFENSE"', '"MOBILITY"')) {
    if ($soul -notmatch [regex]::Escape($group)) { throw "The sheet groups its rows under $group." }
}
# (The word MECHANIC left with D-075: the plate wears the subclass's stone, which says it.)
foreach ($label in @('"AFFINITY"', 'Hover a row to see where the number comes from\.')) {
    if ($soul -notmatch $label) { throw "The sheet is missing '$label'." }
}

# --- Real totals, not partial modifiers ----------------------------------------------------------
foreach ($total in @('player\.GetTotalDamage\(dc\)\.ApplyTo\(100f\) - 100f', 'player\.GetTotalCritChance\(dc\)', 'player\.GetTotalAttackSpeed\(dc\) - 1f', 'player\.GetTotalArmorPenetration\(dc\)', 'player\.endurance \* 100f', 'player\.statLifeMax2', 'player\.statDefense', 'player\.moveSpeed - 1f')) {
    if ($soul -notmatch $total) { throw "The sheet must show the total the game uses: $total" }
}

# --- Every row says where it comes from -------------------------------------------------------------
if ($soul -notmatch 'private sealed class Parts' -or $soul -notmatch 'The rest \(\{restLabel\}\)' -or $soul -notmatch 'EterniaUI\.QueueTooltip\(row\.Label, row\.Sources, row\.Color\);') { throw "Each row's tooltip lists its known sources and an honest remainder (Parts)." }
foreach ($source in @('stats\.Power \* StatCatalog\.PowerDamagePerPoint \* 100f', 'stats\.Precision \* StatCatalog\.PrecisionCritPerPoint', 'stats\.Vitality \* StatCatalog\.VitalityHpPerPoint', 'stats\.Vitality \* StatCatalog\.VitalityEndurancePerPoint \* 100f', 'stats\.Agility \* StatCatalog\.AgilityMoveSpeedPerPoint \* 100f', 'stats\.Focus \* StatCatalog\.FocusManaPerPoint')) {
    if ($soul -notmatch $source) { throw "The stat points' share of a row comes from StatCatalog: $source" }
}
foreach ($fighterPart in @('parts\.Add\("Combo \(held\)", \(fighter\.GetComboMultiplier\(\) - 1f\) \* 100f\);', 'parts\.Add\("Gates \(open\)", gates\.GateDamageBonus \* 100f\);', 'parts\.Add\("Gates \(open\)", gates\.GateAttackSpeedBonus \* 100f\);', 'parts\.Add\("Gates \(open\)", gates\.GateMoveSpeedBonus \* 100f\);', 'parts\.Add\("Flow State \(Combo\)", fighter\.Combo \* 0\.6f\);', 'parts\.Add\("Perfect Rhythm \(Combo\)", fighter\.Combo \* 0\.5f\);')) {
    if ($soul -notmatch $fighterPart) { throw "A Fighter's rows show the Combo and the gates as sources: $fighterPart" }
}

# --- The mirrors, both sides -------------------------------------------------------------------------
# Affinity mastery (EterniaStatsPlayer.ApplyAffinityMastery).
foreach ($pair in @(
    @{ Player = 'AffinityCap\(BleedAffinity\) \* 0\.0018f'; Sheet = 'Cap\(s\.BleedAffinity\) \+ Cap\(s\.RageAffinity\)\) \* 0\.0018f' },
    @{ Player = 'AffinityCap\(PrecisionAffinity\) \* 0\.12f'; Sheet = 'Cap\(s\.PrecisionAffinity\) \* 0\.12f' },
    @{ Player = 'AffinityCap\(ComboAffinity\) \* 0\.0012f'; Sheet = 'Cap\(s\.ComboAffinity\) \* 0\.0012f' },
    @{ Player = 'AffinityCap\(DefenseAffinity\) / 12'; Sheet = 'Cap\(s\.DefenseAffinity\) / 12' },
    @{ Player = 'AffinityCap\(MusicAffinity\) \* 0\.0015f'; Sheet = 'Cap\(s\.MusicAffinity\) \* 0\.0015f' },
    @{ Player = 'AffinityCap\(InfinityAffinity\) / 4'; Sheet = 'Cap\(s\.InfinityAffinity\) / 4' })) {
    if ($stats -notmatch $pair.Player) { throw "EterniaStatsPlayer changed its affinity mastery ('$($pair.Player)'); update the sheet's mirror." }
    if ($soul -notmatch $pair.Sheet) { throw "The sheet's affinity mastery mirror is missing '$($pair.Sheet)'." }
}
# Subclass flat bonuses (SubclassEffectsPlayer) for the two subclasses with guides.
if ($effects -notmatch 'IsActiveSubclass\(SoulId\.Warrior, "Swordsman"\)[\s\S]{0,120}\+= 0\.10f;[\s\S]{0,120}\+= 5;' -or $soul -notmatch '"Swordsman" => 0\.10f' -or $soul -notmatch 'sub == "Swordsman" \? 5f : 0f') { throw "The Swordsman's +10% melee / +5 armor pen must read the same in SubclassEffectsPlayer and on the sheet." }
if ($effects -notmatch 'IsActiveSubclass\(SoulId\.Warrior, "Fighter"\)[\s\S]{0,120}\+= 0\.12f;[\s\S]{0,60}moveSpeed \+= 0\.10f;' -or $soul -notmatch '"Fighter" => 0\.12f' -or $soul -notmatch '"Fighter" => 0\.10f') { throw "The Fighter's +12% melee speed / +10% move must read the same in SubclassEffectsPlayer and on the sheet." }
# Milestones (MilestonePlayer.ApplyMilestoneBonus).
if ($milestones -notmatch 'case "Fighter":\s*Player\.GetAttackSpeed\(DamageClass\.Melee\) \+= m \* 0\.03f;\s*Player\.GetDamage\(DamageClass\.Melee\) \+= m \* 0\.02f;' -or $soul -notmatch '"Fighter" => 0\.03f' -or $soul -notmatch '"Fighter" => 0\.02f') { throw "The Fighter's milestone bonus (+3% attack speed, +2% melee per milestone) must read the same in MilestonePlayer and on the sheet." }
if ($milestones -notmatch 'case "Swordsman":\s*Player\.GetDamage\(DamageClass\.Melee\) \+= m \* 0\.04f;\s*Player\.GetArmorPenetration\(DamageClass\.Melee\) \+= m \* 2;' -or $soul -notmatch '"Swordsman" => 0\.04f' -or $soul -notmatch '"Swordsman" => 2f') { throw "The Swordsman's milestone bonus (+4% melee, +2 armor pen per milestone) must read the same in MilestonePlayer and on the sheet." }

# --- Who you are ----------------------------------------------------------------------------------------
foreach ($identity in @('MechanicTier\.Name\(tier\)', 'Next: Plantera deepens your mechanic\.', 'Next: the Moon Lord perfects your mechanic\.', 'subclassPlayer\.PredictedSubclass\(\)', 'private static float SubclassResourceFraction\(Player player, string subclass\)', 'skill\.SkillCooldown / 60f', 'Affinities\.Sort\(', 'StatPointsLine =', 'PassivePointsLine =')) {
    if ($soul -notmatch $identity) { throw "The left column must carry '$identity'." }
}
if ($soul -notmatch 'FighterGates\.NameOf\(gates\.GateTier\)\} open, \{gates\.GateTicksLeft / 60f:0\.0\} s') { throw "A Fighter's sheet shows the open gate and its time under the skill." }

# The EXP bar is tall enough for its label (owner: "lo del EXP se ve encimado de la barra").
if ($soul -notmatch 'private const int ExpHeight = 22;' -or $soul -notmatch 'new Rectangle\(column\.X, column\.Y, column\.Width, ExpHeight\),') { throw "The left column's EXP bar is 22 px tall so its label sits inside it, not on top of the notches." }
# Owner, on the first sheet: "podrias hacer la fuente un poco mas grande" -- rows of 26 px, labels
# at 0.64, values at 0.68, the class name at 1.0, the section labels at 0.56. Since 2026-12-20
# (D-072) the class name is drawn by EterniaUI.DrawPageTitle, the title every menu page shares.
# Since 2026-12-23 (D-075) the rows share the height there is: 27 px or more on the full page (a
# Summoner's fifteen), up to 36 (a Warrior's eleven), and 21 only on a small window.
if ($soul -notmatch 'EterniaUI\.DrawPageTitle\(' -or $toolkit -notmatch 'accent,\s*1\.0f\);') { throw "The Soul page's title is EterniaUI.DrawPageTitle, the class name in the Soul's colour at 1.0." }
if ($soul -notmatch 'private const int SmallRow = 21;' -or $soul -notmatch 'private const int TallRow = 36;' -or $soul -notmatch 'System\.Math\.Clamp\(room / System\.Math\.Max\(1, count\), SmallRow, TallRow\)' -or $soul -notmatch 'MeasureString\(row\.Value\)\.X \* 0\.68f;' -or $soul -notmatch 'Color\.Lerp\(EterniaUI\.MutedText, Color\.White, 0\.45f\),\s*0\.64f\);' -or $soul -notmatch 'accent \* 0\.95f, 0\.56f\);') { throw "The sheet keeps its larger text: rows that share the height (21 to 36 px), labels 0.64, values 0.68, the class name 1.0, section labels 0.56." }

# --- The page with icons (2026-12-20) ---------------------------------------------------------------
# Owner: "quiero que nos enfoquemos en todas estas interfaces... te puedes apoyar con pixel art". Every
# row wears its icon and a row at zero goes quiet; the affinities name the subclass each one leads to
# and the sealed ones say so (D-061); the path replaces the cryptic "AWAKENS: WALL + LV 20"; and
# points waiting to be spent are a gold key that opens their page, not grey text at the bottom.
foreach ($look in @('EterniaIcons\.Draw\(spriteBatch, RowIcon\(row\.Label, sheet\.Soul\)', 'bool quiet = IsZero\(row\.Value\);', 'if \(!quiet && row\.BarFraction > 0f',
                    'Open = ClassPromotionRules\.IsAffinityOpen\(name\),', 'Sealed: it counts for nothing', 'private static SoulConstellation\.Step\[\] PathOf\(', 'EterniaIcons\.Icon\.WallOfFlesh', 'EterniaIcons\.Icon\.Plantera', 'EterniaIcons\.Icon\.MoonLord',
                    'EterniaUI\.DrawGoldButton\(', 'StatsUI\.OpenPanel\(\);', 'PassiveUI\.OpenPanel\(\);')) {
    if ($soul -notmatch $look) { throw "The Soul page with icons is missing '$look'." }
}
if ($soul -match '"Character sheet: what you are') { throw "The developer's subtitle is gone: the title band says your level and where you stand." }

Write-Host "Character sheet source smoke test passed."

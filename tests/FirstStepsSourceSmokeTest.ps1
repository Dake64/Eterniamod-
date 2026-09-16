$ErrorActionPreference = "Stop"

# A new character is told what to do first. Owner, 2026-09-16: "cuando los jugadores inician su
# mundo con el mod no hay algo que les diga que tiene q hablar con el npc y les avise de la tecla
# que tiene q asignar". FirstSteps knows the order (talk to the Eternal -> craft the Soul -> equip
# it -> keys bound), FirstStepsPlayer says it in chat on entering the world with the REAL
# bindings, FirstStepsUI keeps the checklist on screen until a class Soul is active and floats a
# "talk to me" over the Eternal, the Eternal's gift says to EQUIP the Soul, and the EXP bar's
# "points to spend" names the hub key.

$repoRoot = Split-Path -Parent $PSScriptRoot
$steps = Get-Content -Raw (Join-Path $repoRoot "Content\Systems\FirstSteps.cs")
$player = Get-Content -Raw (Join-Path $repoRoot "Content\Players\FirstStepsPlayer.cs")
$ui = Get-Content -Raw (Join-Path $repoRoot "Content\UI\FirstStepsUI.cs")
$eternal = Get-Content -Raw (Join-Path $repoRoot "Content\NPCs\EternalNPC.cs")
$exp = Get-Content -Raw (Join-Path $repoRoot "Content\UI\ExpBarUI.cs")

# --- 1. The steps, in the order they have to happen ---------------------------------------------

$current = [regex]::Match($steps, 'public static Step Current\(Player player\)(.*?)\n        \}', 'Singleline').Groups[1].Value
if ([string]::IsNullOrEmpty($current)) { throw "FirstSteps.Current(player) is missing." }
$order = @(
    'SoulInventory\.HasAnySoulItem\(player\)[\s\S]*?return Step\.TalkToEternal;',
    'SoulInventory\.HasAnyClassSoulItem\(player\)[\s\S]*?return Step\.CraftSoul;',
    'HasClassSoulNow[\s\S]*?return Step\.EquipSoul;',
    '!MenuKeyBound \|\| !SkillKeyBound[\s\S]*?return Step\.BindKeys;',
    'return Step\.Done;'
)
$pos = -1
foreach ($pattern in $order) {
    $m = [regex]::Match($current, $pattern)
    if (-not $m.Success -or $m.Index -le $pos) { throw "FirstSteps.Current must go talk -> craft -> equip -> keys -> done; '$pattern' is missing or out of order." }
    $pos = $m.Index
}
if ($steps -notmatch 'return !player\.GetModPlayer<EterniaPlayer>\(\)\.HasClassSoulNow;') { throw "InFirstSteps ends when a class Soul is ACTIVE (HasClassSoulNow), so a veteran never sees the checklist." }

# --- 2. Keys are read from the real bindings and said outright when unbound ---------------------

if ($steps -notmatch 'key\?\.GetAssignedKeys\(\)') { throw "FirstSteps must read the keys the player really has (ModKeybind.GetAssignedKeys)." }
if ($steps -notmatch 'keys\[0\] : "UNBOUND"') { throw "An unbound key must be labelled UNBOUND, not left blank." }
if ($steps -notmatch 'KeybindsPath = "Settings > Controls > Keybindings > Mod Controls"') { throw "FirstSteps must spell out where keys are bound." }
if ($steps -notmatch 'IsBound\(EterniaKeybinds\.ToggleEterniaMenu\)' -or $steps -notmatch 'IsBound\(EterniaKeybinds\.SkillKey\)') { throw "Both the hub key and the skill key are checked." }

# --- 3. The chat on entering the world: the Eternal, and every unbound key --------------------

$lines = [regex]::Match($steps, 'EntryLines\(Player player\)(.*?)\n        \}', 'Singleline').Groups[1].Value
if ($lines -notmatch 'if \(InFirstSteps\(player\)\)[\s\S]*?holds your Empty Soul\. Talk to him, craft the Soul into your class and equip it\.') { throw "A soulless player is told to talk to the Eternal, craft the Soul and equip it." }
if ($lines -notmatch 'if \(!MenuKeyBound\)[\s\S]*?has no key, so the Eternia menu cannot open\. Bind it: \{KeybindsPath\}') { throw "An unbound hub key is reported with the path to bind it." }
if ($lines -notmatch 'if \(!SkillKeyBound\)[\s\S]*?has no key;[\s\S]*?Bind it: \{KeybindsPath\}') { throw "An unbound skill key is reported with the path to bind it." }
if ($lines -notmatch '\{MenuKeyLabel\} opens the Eternia menu') { throw "With everything bound, the entry chat names the hub key." }

if ($player -notmatch 'public override void OnEnterWorld\(\)') { throw "FirstStepsPlayer speaks on entering the world." }
if ($player -notmatch 'Player\.whoAmI == Main\.myPlayer' -or $player -notmatch 'Player\.whoAmI != Main\.myPlayer') { throw "Only the local player's own arrival is announced on their screen." }
if ($player -notmatch 'sayIn = SayAfterTicks;' -or $player -notmatch 'public override void PostUpdate\(\)' -or $player -notmatch 'FirstSteps\.EntryLines\(Player\)') {
    throw "The chat is deferred to PostUpdate: at OnEnterWorld the Soul accessory has not applied yet and every veteran looks soulless."
}

# --- 4. The checklist on screen and the tag over the Eternal ------------------------------------

if ($ui -notmatch '"Eternia: First Steps"') { throw "FirstStepsUI must register its interface layer." }
if ($ui -notmatch '!EterniaUI\.ShouldDrawWorldOverlay\(player\) \|\| !FirstSteps\.InFirstSteps\(player\)') { throw "The checklist hides while a panel is open and once a class Soul is active." }
if ($ui -notmatch 'FirstSteps\.Current\(player\)') { throw "The checklist lights the current step." }
if ($ui -notmatch 'EterniaUI\.GetTopCenterPanel\(PanelWidth, height, 104\)') { throw "The checklist sits under the EXP bar row (top-center, below 96 px)." }
if ($ui -notmatch 'if \(current == FirstSteps\.Step\.TalkToEternal\)\s*\{\s*DrawEternalTag\(spriteBatch\);') { throw "While the first step is pending, a tag floats over the Eternal." }
if ($ui -notmatch 'NPC\.FindFirstNPC\(ModContent\.NPCType<EternalNPC>\(\)\)') { throw "The tag finds the Eternal by type." }
if ($ui -notmatch 'EterniaUI\.ClampWorldAnchored\(anchor') { throw "The tag clamps to the screen edge when the Eternal is off screen, so it points the way." }
if ($ui -notmatch 'TALK TO ME') { throw "The tag says to talk to him." }
if ($ui -notmatch 'FirstSteps\.KeybindsPath') { throw "With a key unbound, the checklist spells out where keys are bound." }

# Owner, 2026-09-16, after seeing it: "mas grande la fuente de todo first steps". Read once, by
# someone new, from across the room -- so the steps draw at 0.8, not the UI's usual 0.55-0.62.
if ($ui -notmatch 'private const float StepScale = 0\.8f;' -or $ui -notmatch 'private const int PanelWidth = 600;' -or $ui -notmatch '"THE ETERNAL - TALK TO ME", Color\.Gold, 0\.7f\)') {
    throw "First Steps text must stay big: steps at 0.8 in a 600 px panel, the tag at 0.7."
}

# --- 5. The gift says to equip; the EXP bar names the hub key ----------------------------------

if ($eternal -notmatch 'then EQUIP it in an accessory slot') { throw "The Eternal's gift message must say to EQUIP the Soul: an unequipped Soul does nothing." }
if ($exp -notmatch 'hint \+= FirstSteps\.MenuKeyBound\s*\?\s*\$" - press \{FirstSteps\.MenuKeyLabel\}"\s*:\s*\$" - bind') { throw "The EXP bar's 'points to spend' hint must name the hub key, or say it is unbound." }

Write-Host "First steps source smoke test passed."

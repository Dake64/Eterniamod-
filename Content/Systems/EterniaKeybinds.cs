using Terraria.ModLoader;

namespace Eternia
{
    public class EterniaKeybinds : ModSystem
    {
        // DEFAULTS MUST BE KEYS VANILLA LEAVES FREE. A mod keybind never takes a key away from
        // the game: both fire. The menu was M -- vanilla's "Toggle Full Map" -- so on a fresh
        // install pressing M opened the full-screen map AND the Eternia menu on top of it, with
        // the cursor drawn by the map, under our panel: "i cannot spend passive points, the
        // mouse disappears when i try" (elitehunter912, Workshop, 2026-09-18). And "Change
        // Note" was R, vanilla's Quick Mount. Vanilla's 1.4 defaults, for the record: M full
        // map, Tab map style, R mount, H heal, J mana, B buff, E grapple, Esc inventory, Space,
        // WASD, Shift auto-select, Ctrl smart cursor, F1-F3 loadouts, F4 camera, F11 hide UI,
        // +/- zoom. Q (Throw) is unbound in 1.4, so the skill keeps it.
        //
        // The ONE door into every panel. There used to be a separate key per panel (Soul,
        // Stats, Passives, Codex); they were kept for a while as shortcuts, but four bindings
        // to maintain is the very thing the hub exists to remove. Pages are chosen by clicking
        // a tab now. P: free in vanilla, the key ExampleMod itself reaches for.
        //
        // The Cursed Burst (V) and the Elemental Ultimate (Z) had keys of their own until
        // 2026-09-24, the two subclass skills off the Class Skill key -- both read in PostUpdate,
        // for every copy of every such player on your client. They are those subclasses' skills
        // now, on the key every other subclass uses. The note key cycles a subclass's MODE: the
        // Virtuoso's note, the Elementalist's element.
        public static ModKeybind ToggleEterniaMenu;

        public static ModKeybind SkillKey;
        public static ModKeybind ChangeNote;
        public override void Load()
        {
            ToggleEterniaMenu =
                KeybindLoader.RegisterKeybind(
                    Mod,
                    "Open Eternia Menu",
                    "P"
                );

            SkillKey = KeybindLoader.RegisterKeybind(
                Mod,
                "Class Skill",
                "Q"
            );
            // N for the note: R is vanilla's Quick Mount.
            ChangeNote =
                KeybindLoader.RegisterKeybind(
                    Mod,
                    "Change Note",
                    "N"
                );
        }

        public override void Unload()
        {
            ToggleEterniaMenu = null;
            SkillKey = null;
            ChangeNote = null;
        }
    }
}

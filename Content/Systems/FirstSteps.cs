using System.Collections.Generic;
using Eternia.Content.Players;
using Eternia.Content.Souls;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace Eternia.Content.Systems
{
    // The first things a new character has to do, and the ONLY things nothing else in the game
    // tells them. Owner, 2026-09-16: "cuando los jugadores inician su mundo con el mod no hay
    // algo que les diga que tiene q hablar con el npc y les avise de la tecla que tiene q
    // asignar". The Eternal spawns beside a soulless player (EternalNPCSystem) -- but a robed
    // stranger standing there is not an instruction, and an unbound hub key means no menu at
    // all, with nothing on screen saying why.
    //
    //   1. talk to the Eternal and take the Empty Soul,
    //   2. craft it into a class Soul (by hand, in the inventory),
    //   3. EQUIP it -- a Soul is an accessory, and an unequipped one does nothing,
    //   4. have the mod's keys bound: the hub key from level 1, the skill key from the promotion.
    //
    // FirstStepsUI keeps the checklist on screen (and a "talk to me" over the Eternal) while a
    // class Soul is not yet active; FirstStepsPlayer says it in chat on entering the world, with
    // the REAL bindings. After that the keys are reminded where they matter: the EXP bar's
    // "points to spend" names the hub key, and the Awakening names the skill key.
    public static class FirstSteps
    {
        public enum Step
        {
            TalkToEternal,
            CraftSoul,
            EquipSoul,
            BindKeys,
            Done
        }

        // Where the keys live, spelled the way the menus are.
        public const string KeybindsPath = "Settings > Controls > Keybindings > Mod Controls";

        public const string MenuKeyName = "Open Eternia Menu";
        public const string SkillKeyName = "Class Skill";

        public static bool IsBound(ModKeybind key)
        {
            List<string> keys = key?.GetAssignedKeys();

            return keys != null && keys.Count > 0;
        }

        // The key as the player will find it on the keyboard, or UNBOUND -- said outright,
        // because an unbound key is exactly the case the player needs to be told about.
        public static string KeyLabel(ModKeybind key)
        {
            List<string> keys = key?.GetAssignedKeys();

            return keys != null && keys.Count > 0 ? keys[0] : "UNBOUND";
        }

        public static bool MenuKeyBound => IsBound(EterniaKeybinds.ToggleEterniaMenu);
        public static bool SkillKeyBound => IsBound(EterniaKeybinds.SkillKey);
        public static string MenuKeyLabel => KeyLabel(EterniaKeybinds.ToggleEterniaMenu);
        public static string SkillKeyLabel => KeyLabel(EterniaKeybinds.SkillKey);

        // The phase the checklist covers: until a class Soul is ACTIVE. A veteran never sees it.
        public static bool InFirstSteps(Player player)
        {
            return !player.GetModPlayer<EterniaPlayer>().HasClassSoulNow;
        }

        // The first thing still to do, in the order it has to happen.
        public static Step Current(Player player)
        {
            if (!SoulInventory.HasAnySoulItem(player))
            {
                return Step.TalkToEternal;
            }

            if (!SoulInventory.HasAnyClassSoulItem(player))
            {
                return Step.CraftSoul;
            }

            if (!player.GetModPlayer<EterniaPlayer>().HasClassSoulNow)
            {
                return Step.EquipSoul;
            }

            if (!MenuKeyBound || !SkillKeyBound)
            {
                return Step.BindKeys;
            }

            return Step.Done;
        }

        // What a step asks for, in one line.
        public static string Label(Step step)
        {
            return step switch
            {
                Step.TalkToEternal => "Talk to the Eternal and take your Empty Soul",
                Step.CraftSoul => "Craft the Empty Soul into your class Soul (in your inventory)",
                Step.EquipSoul => "Equip the class Soul in an accessory slot",
                Step.BindKeys => $"Keys: Eternia Menu [{MenuKeyLabel}] - Class Skill [{SkillKeyLabel}]",
                _ => string.Empty
            };
        }

        // The mod's colour in chat, and the one for a warning.
        public static readonly Color ChatColor = new Color(150, 100, 255);
        public static readonly Color WarnColor = new Color(255, 170, 80);

        // The chat lines for a player who just entered the world: the Eternal, if a class Soul
        // is not active yet, and every key that has no binding -- for anyone, every time,
        // because "the Q does nothing" is the bug report this prevents.
        public static IEnumerable<(string text, Color color)> EntryLines(Player player)
        {
            if (InFirstSteps(player))
            {
                yield return (
                    "[Eternia] The Eternal -- the robed man who appears beside you -- holds your Empty Soul. Talk to him, craft the Soul into your class and equip it.",
                    ChatColor);
            }

            if (!MenuKeyBound)
            {
                yield return ($"[Eternia] '{MenuKeyName}' has no key, so the Eternia menu cannot open. Bind it: {KeybindsPath}.", WarnColor);
            }

            if (!SkillKeyBound)
            {
                yield return ($"[Eternia] '{SkillKeyName}' has no key; your subclass ability will need one from the Wall of Flesh on. Bind it: {KeybindsPath}.", WarnColor);
            }

            if (MenuKeyBound && SkillKeyBound && InFirstSteps(player))
            {
                yield return ($"[Eternia] Keys: {MenuKeyLabel} opens the Eternia menu (stats, passives, codex); {SkillKeyLabel} is your Class Skill once you are promoted.", ChatColor);
            }
        }
    }
}

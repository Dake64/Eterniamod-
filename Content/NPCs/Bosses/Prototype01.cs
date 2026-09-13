using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;

using Eternia.Content.Items.Consumables;
using Eternia.Content.Items.Materials;
using Eternia.Content.Items.Weapons.Boss;

namespace Eternia.Content.NPCs.Bosses
{
    // PROTOTYPE-01. The first Eternia boss (Pre-Hardmode): an ancient civilisation's failed attempt
    // at a vessel for an artificial Soul. The whole fight lives in PrototypeBoss; this version
    // keeps the base life and damage, slows the whole machine down, and drops the pre-Hardmode
    // salvage.
    // [AutoloadBossHead] is what makes tModLoader load "<Texture>_Head_Boss" and hand its index to
    // the game. Without it the head is never registered, and the vanilla boss bar refuses to draw
    // for a boss with no head (the owner: "no muestra barra de vida como los demas bosses"); the
    // map marker was missing for the same reason. The PNG was there all along.
    [AutoloadBossHead]
    public class Prototype01 : PrototypeBoss
    {
        // A crude first build should MOVE like one. At the shared speed it repositioned at 9-13
        // px/tick, dashed at 21 and lance-charged at 27 -- faster than a player in Hermes Boots
        // can react to with pre-Hardmode gear (the owner: "se mueve demasiado para ser
        // pre-hardmode"). At 0.75: hover 6.8 / 8.3 / 9.8, dash 13.5 / 15.8 / 19.5, lance
        // 16.5 / 20 / 25 by phase -- Eye of Cthulhu pace early, a real threat by phase 3.
        // Prototype-02 keeps its 1.15: it is the Hardmode rebuild.
        protected override float SpeedScale => 0.75f;

        // And hit like one. The shared numbers (42 contact, 64 in phase 3, bolts 18-28) sit at
        // or above the Wall of Flesh (50 contact, 22 lasers) while every other pre-Hardmode boss
        // lands 15-40 -- the owner: "tiene mucho daño a comparación de los demás". 01 is fought
        // between Skeletron and the Wall, so it hits like them: 34 contact, 48 in its last
        // phase, and three quarters of the shared bolt damage (slash 16, plasma 15, lance 13,
        // drone 18, vent 21). Life and defence are untouched: it is a long fight, not a lethal one.
        protected override int BaseContactDamage => 34;
        protected override int Phase3ContactDamage => 48;
        protected override float ProjectileDamageScale => 0.75f;

        protected override void ConfigureLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<PrototypeCore>(), 1, 8, 15));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SoulAlloy>(), 1, 2, 4));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SoulforgedSabre>()));

            // Every kill drops the module; only the FIRST one a character absorbs does anything
            // (once per character, see the item). Extra copies are for other players, or coin.
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<PrototypeLearningModule>()));
        }
    }
}

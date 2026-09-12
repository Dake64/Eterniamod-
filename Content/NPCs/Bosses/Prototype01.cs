using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Items.Weapons.Boss;

namespace Eternia.Content.NPCs.Bosses
{
    // PROTOTYPE-01. The first Eternia boss (Pre-Hardmode): an ancient civilisation's failed attempt
    // at a vessel for an artificial Soul. The whole fight lives in PrototypeBoss; this version
    // keeps the base life and damage, slows the whole machine down, and drops the pre-Hardmode
    // salvage.
    public class Prototype01 : PrototypeBoss
    {
        // A crude first build should MOVE like one. At the shared speed it repositioned at 9-13
        // px/tick, dashed at 21 and lance-charged at 27 -- faster than a player in Hermes Boots
        // can react to with pre-Hardmode gear (the owner: "se mueve demasiado para ser
        // pre-hardmode"). At 0.75: hover 6.8 / 8.3 / 9.8, dash 13.5 / 15.8 / 19.5, lance
        // 16.5 / 20 / 25 by phase -- Eye of Cthulhu pace early, a real threat by phase 3.
        // Prototype-02 keeps its 1.15: it is the Hardmode rebuild.
        protected override float SpeedScale => 0.75f;

        protected override void ConfigureLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<PrototypeCore>(), 1, 8, 15));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SoulAlloy>(), 1, 2, 4));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SoulforgedSabre>()));
        }
    }
}

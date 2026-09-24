using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Globals;

namespace Eternia.Content.Buffs
{
    // The Elementalist's Ice, on an NPC: it moves less (ElementalStatusGlobalNPC.PostAI). NPCs
    // have no chill, slow or freeze of their own -- vanilla's Chilled and Frozen are PLAYER
    // debuffs, and put on an NPC they did nothing (until 2026-09-24 that was all Ice's "slow"
    // was). A buff carries it so the server and every client see the same state: NPC.AddBuff
    // syncs on its own. Deep Freeze's harder chill is ElementalDeepChill; the freeze is
    // ElementalFrozen.
    public class ElementalChill : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.GetGlobalNPC<ElementalStatusGlobalNPC>().Chilled = true;
        }
    }
}

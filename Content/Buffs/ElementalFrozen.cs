using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Globals;

namespace Eternia.Content.Buffs
{
    // Frozen solid: a lesser foe stops where it stands (Absolute Zero's proc, the Blizzard).
    // Bosses never freeze: ElementalStatusGlobalNPC.Freeze chills them deep instead.
    public class ElementalFrozen : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.GetGlobalNPC<ElementalStatusGlobalNPC>().Frozen = true;
        }
    }
}

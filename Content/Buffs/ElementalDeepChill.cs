using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Globals;

namespace Eternia.Content.Buffs
{
    // Deep Freeze's chill: ElementalChill, harder. What a freeze becomes on a boss.
    public class ElementalDeepChill : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.GetGlobalNPC<ElementalStatusGlobalNPC>().DeepChilled = true;
        }
    }
}

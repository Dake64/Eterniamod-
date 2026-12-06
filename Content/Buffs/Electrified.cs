using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Globals;

namespace Eternia.Content.Buffs
{
    // The Arc Cannon's signature, on an NPC: its arcs take 8 defense off for 4 s
    // (EnergySignatureGlobalNPC.ModifyIncomingHit). A buff carries it so the server and every client
    // see the same state: NPC.AddBuff syncs on its own (D-043).
    public class Electrified : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.GetGlobalNPC<EnergySignatureGlobalNPC>().Electrified = true;

            if (!Main.dedServ && Main.rand.NextBool(8))
            {
                Dust d = Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.Electric, 0f, 0f, 100, default, 0.7f);
                d.noGravity = true;
            }
        }
    }
}

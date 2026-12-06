using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Buffs
{
    // The Ion Rifle's signature, on an NPC: charged foes take 3% more from the gunner's energy bolts
    // a charge, five at most, for 4 s after the last hit. The buff shows it and times it (D-043);
    // the count is EnergySignatureGlobalNPC's, read by the owner's bolts.
    public class IonCharge : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            if (!Main.dedServ && Main.rand.NextBool(10))
            {
                Dust d = Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.BlueTorch, 0f, -1f, 100, default, 0.8f);
                d.noGravity = true;
            }
        }
    }
}

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Progression;

namespace Eternia.Content.Globals
{
    // What two energy signatures leave on a foe (D-051, step 5; EnergySignatureRules):
    //   Electrified (the Arc Cannon): 8 defense off for 4 s -- every hit, anyone's, like Ichor. The
    //     buff carries it, so the server and every client agree (NPC.AddBuff syncs on its own).
    //   Ion charge (the Ion Rifle): your energy bolts strike it 3% harder a charge, five at most.
    //     The IonCharge buff shows it and times it; the COUNT lives here, on the owner's client --
    //     only that client's energy bolts read it, as they strike (EnergyBoltSignatures.ModifyHit).
    public class EnergySignatureGlobalNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        public bool Electrified;
        public int IonStacks;

        public override void ResetEffects(NPC npc)
        {
            Electrified = false;
        }

        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            if (Electrified)
            {
                modifiers.Defense.Flat -= EnergySignatureRules.ElectrifyDefense;
            }
        }
    }
}

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ModLoader;

namespace Eternia.Content.NPCs
{
    // A FOE IN SOMEBODY'S HANDS (D-077, the Bloodfeast Gauntlets): while it is held or flying through
    // the air it does not act and its body hurts nobody. Whoever holds it (BeastGrip, ThrownBody) says so
    // every tick, on every client and on the server; the tick nobody does, it is itself again.
    public class GrippedNPC : GlobalNPC
    {
        private uint until;
        private Vector2 way;

        public override bool InstancePerEntity => true;

        // way: how it moves meanwhile (nothing, held; the throw, thrown).
        public static void Hold(NPC npc, Vector2 way = default)
        {
            GrippedNPC held = npc.GetGlobalNPC<GrippedNPC>();
            held.until = Main.GameUpdateCount + 2;
            held.way = way;
        }

        // Can it be picked up? Not a boss, nor a piece of something longer, nor what will not be moved,
        // nor what is bigger than the arms, nor what is already in somebody's.
        public static bool Fits(NPC npc) => !npc.boss && npc.realLife < 0 && npc.knockBackResist > 0f && !npc.dontTakeDamage &&
            npc.width <= 60 && npc.height <= 72 && !npc.GetGlobalNPC<GrippedNPC>().Held;

        private bool Held => Main.GameUpdateCount <= until;

        public override bool PreAI(NPC npc)
        {
            if (!Held)
            {
                return true;
            }

            npc.velocity = way;
            return false;
        }

        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot) => !Held;
    }
}

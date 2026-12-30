using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Taming;

namespace Eternia.Content.Globals
{
    // Makes a tameable creature sparkle once it is weak enough to subdue (D-053), so a Summoner sees
    // at a glance "lash this now". Purely a client-side visual cue; a subdued one has its own bar.
    public class TameableGlobalNPC : GlobalNPC
    {
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation) =>
            lateInstantiation && TameSpeciesRegistry.IndexOfType(entity.type) >= 0;

        public override void AI(NPC npc)
        {
            if (Main.dedServ)
            {
                return;
            }

            Player player = Main.LocalPlayer;

            if (player == null || !player.active)
            {
                return;
            }

            TameSpecies species = TameSpeciesRegistry.ByType(npc.type);

            if (species == null || !TamingGlobalNPC.CanTame(player, species))
            {
                return;
            }

            TamingGlobalNPC taming = TamingGlobalNPC.Of(npc);

            // Only once weakened into the taming window, not yet down, and near the player.
            if (taming == null || taming.Subdued || npc.life <= 0 ||
                npc.life > npc.lifeMax * player.GetModPlayer<BeastTamerPlayer>().SubdueLife)
            {
                return;
            }

            if (Vector2.DistanceSquared(player.Center, npc.Center) > 1000f * 1000f)
            {
                return;
            }

            // Nor is it told "lash this now" to who has not been taught to tame it (D-104).
            if (!player.GetModPlayer<BeastTamingPlayer>().Knows(species))
            {
                return;
            }

            if (Main.rand.NextBool(4))
            {
                Dust d = Dust.NewDustDirect(
                    npc.position, npc.width, npc.height, DustID.GoldFlame,
                    0f, -1.5f, 100, default, 1.2f);

                d.noGravity = true;
                d.velocity *= 0.4f;
            }
        }
    }
}

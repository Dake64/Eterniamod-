using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Globals
{
    // What the ASCENSION looks like on the summons themselves (D-052): while their owner is ascended,
    // every minion -- vanilla's too -- glows in the subclass's violet, a soft halo drawn behind it.
    // The mod's own summons (the legion, the tamed creatures, the drones) also GROW a quarter: their AI never
    // reads their scale, so the drawing is all it changes. Vanilla's are left their size -- some of
    // their AIs and drawings do read it, and a glow is safe on all of them.
    //
    // Only visual, on every client: the owner's Ascension reaches the others by packet
    // (AdvancedSummonerPlayer.SendAscension), so the glow shows on every screen.
    public class AscensionGlobalProjectile : GlobalProjectile
    {
        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) =>
            lateInstantiation && entity.minion;

        private static bool OwnerAscended(Projectile projectile)
        {
            if (projectile.owner < 0 || projectile.owner >= Main.maxPlayers)
            {
                return false;
            }

            Player owner = Main.player[projectile.owner];

            return owner.active && owner.GetModPlayer<AdvancedSummonerPlayer>().Ascended;
        }

        private static bool IsOwnSummon(Projectile projectile) =>
            projectile.ModProjectile is LegionMinion || projectile.ModProjectile is TamedCreatureMinion ||
            projectile.ModProjectile is DroneMinion;

        public override void PostAI(Projectile projectile)
        {
            if (IsOwnSummon(projectile))
            {
                projectile.scale = OwnerAscended(projectile) ? AscensionRules.GrownScale : 1f;
            }
        }

        public override bool PreDraw(Projectile projectile, ref Color lightColor)
        {
            if (!OwnerAscended(projectile))
            {
                return true;
            }

            Texture2D glow = ParticleSystem.GlowTexture?.Value;

            if (glow == null)
            {
                return true;
            }

            // A halo a little more than twice the summon's size, breathing; alpha 0 = drawn additive.
            float pulse = 1f + 0.08f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 6f + projectile.whoAmI);
            float size = System.Math.Max(projectile.width, projectile.height) * 2.4f * pulse / glow.Width;
            Color color = AdvancedSummonerPlayer.AscensionColor * 0.6f;
            color.A = 0;

            Main.EntitySpriteDraw(
                glow,
                projectile.Center - Main.screenPosition,
                null,
                color,
                0f,
                glow.Size() / 2f,
                size,
                SpriteEffects.None,
                0);

            return true;
        }
    }
}

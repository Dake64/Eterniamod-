using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Globals;
using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles
{
    public class IceBoltProjectile : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.DamageType = DamageClass.Magic;

            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;

            Projectile.ignoreWater = true;
        }

        public override void AI()
        {
            // The sprite points up on its sheet (tools/gen_bolts.ps1); turn it along the flight.
            Projectile.rotation =
                Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            Dust.NewDust(
                Projectile.position,
                Projectile.width,
                Projectile.height,
                DustID.Ice);
        }

        public override void OnHitNPC(
            NPC target,
            NPC.HitInfo hit,
            int damageDone)
        {
            Player player =
                Main.player[Projectile.owner];

            var elementalist =
                player.GetModPlayer<ElementalistPlayer>();

            if (!elementalist.IsActiveElementalist())
            {
                return;
            }

            int frostTime = 180;

            if (elementalist.LevelOf(ElementalAttunement.Water) >= 3)
            {
                frostTime += 60;
            }

            target.AddBuff(
                BuffID.Frostburn,
                frostTime);

            // The chill, deeper from Water mastery 2 (Ice's until 2026-10-01). It was a one-time cut of the target's velocity,
            // which its AI set back on the next tick: no slow at all.
            ElementalStatusGlobalNPC.Chill(target, deep: elementalist.LevelOf(ElementalAttunement.Water) >= 2, ElementalAttunement.ChillTicks);

            // (The charge and the mastery come from casting now -- ElementalistPlayer.OnConsumeMana.)
        }
    }
}

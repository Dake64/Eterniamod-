using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles
{
    public class FireBoltProjectile : ModProjectile
    {
        // Four frames of a flickering flame (tools/gen_bolts.ps1) and a trail of fading copies
        // (ProjectileFx, 2026-12-05).
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileFx.KeepTrail(Type, 6);
        }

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

            ProjectileFx.Animate(Projectile, 4);
            Lighting.AddLight(Projectile.Center, 0.6f, 0.3f, 0.08f);

            Dust.NewDust(
                Projectile.position,
                Projectile.width,
                Projectile.height,
                DustID.Torch);
        }

        // Fire shines by itself, even in a cave.
        public override bool PreDraw(ref Color lightColor)
        {
            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(Color.White), 0.4f, headFirst: true);
            return false;
        }

        // A puff of sparks where it ends (every client; nothing on a server).
        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Sparks(Projectile.Center, new Color(255, 150, 50), 6, 3f, 18);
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

            int burnTime = 180;

            if (elementalist.LevelOf(ElementalAttunement.Fire) >= 2)
            {
                burnTime += 60;
            }

            target.AddBuff(
                BuffID.OnFire,
                burnTime);

            int dustAmount =
                elementalist.LevelOf(ElementalAttunement.Fire) >= 3
                    ? 30
                    : 15;

            for (int i = 0; i < dustAmount; i++)
            {
                Dust.NewDust(
                    target.position,
                    target.width,
                    target.height,
                    DustID.Torch);
            }

            // (The charge and the mastery come from casting now -- ElementalistPlayer.OnConsumeMana
            // -- for every magic weapon; a hit no longer adds them.)
        }
    }
}

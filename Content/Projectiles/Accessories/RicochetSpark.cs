using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Players;

namespace Eternia.Content.Projectiles.Accessories
{
    // The Ricochet Compass's leap (ClassLinePlayer.Ricochet): what killed a foe goes on to the next one, ai[0]. It strikes once
    // and does not leap again.
    public class RicochetSpark : ModProjectile
    {
        public override string Texture => "ETERNIA/Content/Projectiles/Accessories/RicochetSpark";

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileFx.KeepTrail(Type, 8);
        }

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60;
            Projectile.extraUpdates = 1;
        }

        // Never on what is not its foe: it is a leap, not a second shot.
        public override bool? CanHitNPC(NPC target) => target.whoAmI == (int)Projectile.ai[0] ? null : false;

        public override void AI()
        {
            NPC next = Main.npc[(int)MathHelper.Clamp(Projectile.ai[0], 0, Main.maxNPCs - 1)];

            if (!next.CanBeChasedBy(Projectile))
            {
                Projectile.Kill();
                return;
            }

            Projectile.velocity = Projectile.DirectionTo(next.Center) * 15f;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            ProjectileFx.Animate(Projectile, 6);
            Lighting.AddLight(Projectile.Center, 0.25f, 0.5f, 0.15f);
        }

        public override void OnKill(int timeLeft) => ParticleBursts.Sparks(Projectile.Center, ClassLinePlayer.Leaf, 8, 5f, 18);

        public override bool PreDraw(ref Color lightColor)
        {
            ProjectileFx.Draw(Projectile, Color.White, 0.5f, ClassLinePlayer.Leaf);
            return false;
        }
    }
}

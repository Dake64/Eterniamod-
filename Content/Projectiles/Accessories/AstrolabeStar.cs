using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Players;

namespace Eternia.Content.Projectiles.Accessories
{
    // The Starfall Astrolabe's star (ClassLinePlayer.Feed): it falls on the foe it was called for, through the ground if it must,
    // and strikes once. ai[0] is that foe; if it dies on the way the star falls on where it was going.
    public class AstrolabeStar : ModProjectile
    {
        public override string Texture => "ETERNIA/Content/Projectiles/Accessories/AstrolabeStar";

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileFx.KeepTrail(Type, 9);
        }

        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 26;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 70;
        }

        public override void AI()
        {
            int who = (int)Projectile.ai[0];

            if (who >= 0 && who < Main.maxNPCs && Main.npc[who].CanBeChasedBy(Projectile))
            {
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(Main.npc[who].Center) * 19f, 0.22f);
            }

            Projectile.rotation += 0.16f;
            ProjectileFx.Animate(Projectile, 4);
            Lighting.AddLight(Projectile.Center, 0.2f, 0.45f, 0.65f);
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Flash(Projectile.Center, ClassLinePlayer.Star, 1, 4, 12);
            ParticleBursts.Sparks(Projectile.Center, ClassLinePlayer.Star, 12, 6f, 24);
            SoundEngine.PlaySound(SoundID.Item9 with { Volume = 0.5f, Pitch = 0.3f }, Projectile.Center);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            ProjectileFx.Draw(Projectile, Color.White, 0.5f, ClassLinePlayer.Star);
            return false;
        }
    }
}

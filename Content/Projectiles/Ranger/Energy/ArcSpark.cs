using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Energy
{
    // The Arc Cannon's own shot (D-065): a yellow spark with a zigzag tail -- a bolt of lightning in
    // small, never twice the same -- on a jagged yellow trail. Its signature electrifies (8 defense off
    // a foe for 4 s): every foe it strikes crackles yellow. It ends in yellow arcs and sparks. Flight,
    // leaps and signature: EnergyChainBolt.
    public class ArcSpark : EnergyChainBolt
    {
        private static readonly Color Yellow = new(255, 216, 40);
        private static readonly Color Pale = new(255, 244, 160);

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileFx.KeepTrail(Type, 10);
        }

        protected override void FlightFx()
        {
            int age = ShotFx.Tick(Projectile);

            if (age == 0)
            {
                ShotFx.Muzzle(Projectile, Yellow);
            }

            if (age % 8 == 5)
            {
                ShotFx.Crackle(Projectile.Center, Pale, 1, 16f, 5, 4f);
            }

            Lighting.AddLight(Projectile.Center, 0.7f, 0.6f, 0.15f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override bool PreDraw(ref Color lightColor)
        {
            ShotFx.Ribbon(Projectile, Yellow, Yellow * 0.5f, 2, 0.6f, 120f, jag: 4f);
            ShotFx.Ribbon(Projectile, Color.White, Yellow, 1, 0.9f, 120f, jag: 4f);
            ShotFx.Halo(Projectile.Center, Yellow, 1, 0.4f);
            ProjectileFx.Draw(Projectile, Color.White, 0f, headFirst: true);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            ShotFx.Crackle(target.Center, Yellow, 2, 20f, 8, 5f);
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Flash(Projectile.Center, Yellow, 1, 2, 8);
            ShotFx.Crackle(Projectile.Center, Pale, 3, 26f, 10, 5f);
            ParticleBursts.Sparks(Projectile.Center, Yellow, 5, 3f, 14);
        }
    }
}

using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Energy
{
    // The Beam Pistol's own shot (D-065): a spearhead of cyan light on a long thin beam. Its signature
    // is the spearhead -- every foe it pierces feeds the heat -- so every foe it goes through flashes
    // a ring, and at the end it shatters forward in shards. Flight and signature: EnergyBolt.
    public class BeamSpearhead : EnergyBolt
    {
        private static readonly Color Cyan = new(60, 220, 240);

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileFx.KeepTrail(Type, 12);
        }

        protected override void FlightFx()
        {
            if (ShotFx.Tick(Projectile) == 0)
            {
                ShotFx.Muzzle(Projectile, Cyan);
            }

            Lighting.AddLight(Projectile.Center, 0.15f, 0.55f, 0.65f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override bool PreDraw(ref Color lightColor)
        {
            ShotFx.Ribbon(Projectile, Cyan, Cyan * 0.5f, 2, 0.5f, 140f);
            ShotFx.Ribbon(Projectile, Color.White, Cyan, 1, 0.8f, 80f);
            ShotFx.Halo(Projectile.Center, Cyan, 1, 0.3f);
            ProjectileFx.Draw(Projectile, Color.White, 0f, headFirst: true);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            ParticleBursts.Ring(target.Center, Cyan, 2f, 12f, 12, 1);
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Flash(Projectile.Center, Cyan, 1, 2, 6);
            ShotFx.Cone(Projectile.Center, Projectile.velocity, Cyan, 6, 4f, 0.35f);
        }
    }
}

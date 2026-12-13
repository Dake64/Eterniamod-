using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

using S = Eternia.Content.Progression.EnergySignatureRules;

namespace Eternia.Content.Projectiles.Ranger.Energy
{
    // The Singularity Rifle's own shot (D-065): a black round in a violet accretion glow, a hot spot
    // running round it, motes falling into it, on a violet trail with a black thread down its middle.
    // Its signature: every fifth shot opens a well where it strikes (SingularityWell) -- that round is
    // drawn bigger and pulls its motes in faster. It ends in a ring that closes. Flight and signature:
    // EnergyBolt.
    public class SingularityRound : EnergyBolt
    {
        private static readonly Color Violet = new(160, 80, 240);
        private static readonly Color Dark = new(18, 6, 30);

        private bool Opener => EnergyBoltSignatures.Of(Projectile) == S.WellOpener;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileFx.KeepTrail(Type, 12);
        }

        protected override void FlightFx()
        {
            int age = ShotFx.Tick(Projectile);

            if (age == 0)
            {
                ShotFx.Muzzle(Projectile, Violet, 5);
            }

            if (!Main.dedServ && age % (Opener ? 1 : 3) == 0)
            {
                Vector2 from = Projectile.Center + Main.rand.NextVector2CircularEdge(18f, 18f);
                ParticleSystem.Spawn(new PixelParticle(from, (Projectile.Center - from) * 0.15f + Projectile.velocity * (1 + Projectile.extraUpdates), Violet, 8) { Drag = 1f });
            }

            Lighting.AddLight(Projectile.Center, 0.45f, 0.2f, 0.7f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override bool PreDraw(ref Color lightColor)
        {
            ShotFx.Ribbon(Projectile, Violet, Violet * 0.4f, 3, 0.45f, 160f);
            ShotFx.Ribbon(Projectile, Dark, Dark, 1, 0.9f, 120f, light: false);
            ShotFx.Halo(Projectile.Center, Violet, Opener ? 2 : 1, 0.4f);
            ProjectileFx.Draw(Projectile, Color.White, 0f, grow: Opener ? 1.3f : 1f, headFirst: true);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Ring(Projectile.Center, Violet, 18f, 2f, 12, 1);
            ParticleBursts.Flash(Projectile.Center, Violet, 1, 2, 8);
        }
    }
}

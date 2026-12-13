using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

using S = Eternia.Content.Progression.EnergySignatureRules;

namespace Eternia.Content.Projectiles.Ranger.Energy
{
    // The Tesla Cannon's own shot (D-065): a ball of lightning with arcs leaping off it, on a trail
    // that is itself lightning -- so a leap from one foe to the next draws a bolt between them. Its
    // signature is the extra arc (fired at 70% heat and over, it leaps to one more foe): then it
    // crackles twice as often. It ends in a burst of arcs. Flight, leaps and signature: EnergyChainBolt.
    public class TeslaOrb : EnergyChainBolt
    {
        private static readonly Color Electric = new(150, 210, 255);
        private static readonly Color Blue = new(70, 130, 255);

        private bool Charged => EnergyBoltSignatures.HeatOf(Projectile) >= S.TeslaExtraArcFrom;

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
                ShotFx.Muzzle(Projectile, Electric, 5);
            }

            if (age % (Charged ? 3 : 6) == 1)
            {
                ShotFx.Crackle(Projectile.Center, Electric, 1, 22f, 6, 5f);
            }

            Lighting.AddLight(Projectile.Center, 0.3f, 0.5f, 0.9f);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override bool PreDraw(ref Color lightColor)
        {
            ShotFx.Ribbon(Projectile, Electric, Blue, 2, 0.7f, 160f, jag: 6f);
            ShotFx.Ribbon(Projectile, Color.White, Electric, 1, 0.9f, 160f, jag: 6f);
            ShotFx.Halo(Projectile.Center, Electric, 1, 0.5f);
            ProjectileFx.Draw(Projectile, Color.White, 0f);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Flash(Projectile.Center, Electric, 1, 3, 8);
            ShotFx.Crackle(Projectile.Center, Electric, 4, 34f, 10, 7f);
        }
    }
}

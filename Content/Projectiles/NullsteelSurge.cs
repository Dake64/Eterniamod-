using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles
{
    // The Nullsteel Scepter's own bolt (D-065, 2026-12-13): a heavy fork of void lightning, violet
    // round a black core, that leaves a black seam inside its violet ribbon and ends in a ring of
    // void. Until 2026-12-13 the scepter fired the Revenite Scepter's yellow bolt; this one strikes
    // the same (it inherits the flight, the hit and the Elementalist's arc) and only looks its own.
    public class NullsteelSurge : LightningBoltProjectile
    {
        private static readonly Color Seam = new(24, 12, 44);

        protected override Color Bolt => new(176, 96, 255);
        protected override Color Spark => new(235, 205, 255);
        protected override Vector3 Glow => new(0.4f, 0.2f, 0.6f);

        protected override void Trail()
        {
            ShotFx.Ribbon(Projectile, Bolt, Bolt * 0.2f, 3, 0.75f, 110f, jag: 7f);
            ShotFx.Ribbon(Projectile, Seam, Color.Transparent, 1, 0.9f, 80f, jag: 7f, light: false);
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Ring(Projectile.Center, Bolt, 3f, 24f, 14, 1);
            ShotFx.Crackle(Projectile.Center, Bolt, 4, 26f, 9);
            ParticleBursts.Puff(Projectile.Center, new Color(58, 42, 88), 3, 26);
        }
    }
}

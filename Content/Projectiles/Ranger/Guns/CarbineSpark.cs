using Microsoft.Xna.Framework;

using Terraria;

namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // The Spark Carbine's own round (D-065): a little yellow spark on a flickering, jagged thread. It
    // ends in a crackle. Converts its ammo.
    public class CarbineSpark : GunRound
    {
        private static readonly Color Spark = new(255, 230, 90);

        protected override Color Hue => Spark;
        protected override float Length => 50f;
        protected override int TicksPerFrame => 2;

        public override void Paint(Projectile p, int age, bool heavy, Color ammo)
        {
            ShotFx.Ribbon(p, Spark, Spark * 0.2f, 1, 0.9f, Length, jag: 2f);
            ShotFx.Halo(p.Center, Spark, 1, 0.2f);
            Body(p, age, Color.White);
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ShotFx.Crackle(p.Center, Spark, 2, 12f);
        }
    }
}

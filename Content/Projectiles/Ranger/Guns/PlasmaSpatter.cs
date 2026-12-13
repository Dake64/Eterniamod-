using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // The Experimental Plasma Shotgun's own round (D-065): a wobbling pink blob of plasma on a
    // wavering ribbon. It ends in a splat. Converts its ammo.
    public class PlasmaSpatter : GunRound
    {
        private static readonly Color Plasma = new(255, 90, 200);

        protected override Color Hue => Plasma;
        protected override float Length => 44f;
        protected override int TicksPerFrame => 3;

        public override void Paint(Projectile p, int age, bool heavy, Color ammo)
        {
            ShotFx.Ribbon(p, Plasma, Plasma * 0.2f, 2, 0.8f, Length, wave: 1.5f, waveLength: 14f);
            ShotFx.Halo(p.Center, Plasma, 1, 0.25f);
            Body(p, age, Color.White);
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ParticleBursts.Flash(p.Center, Plasma, 1, 2, 6);
            ShotFx.Shards(p.Center, Plasma, 3, 2f, 0.15f, 20);
        }
    }
}

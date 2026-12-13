using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // The Twin Vortex SMG's own round (D-065): a spinning teal dart wound in two strands of vortex
    // light. It ends in a small turning ring. Converts its ammo.
    public class VortexTwin : GunRound
    {
        private static readonly Color Vortex = new(60, 230, 190);

        protected override Color Hue => Vortex;
        protected override float Length => 70f;
        protected override int TicksPerFrame => 2;

        public override void Paint(Projectile p, int age, bool heavy, Color ammo)
        {
            ShotFx.Ribbon(p, Vortex, Vortex * 0.2f, 1, 0.9f, Length, wave: 3f, waveLength: 20f);
            ShotFx.Ribbon(p, Color.White, Vortex * 0.3f, 1, 0.8f, Length, wave: 3f, waveLength: 20f, phase: MathHelper.Pi);
            ShotFx.Halo(p.Center, Vortex, 1, 0.25f);
            Body(p, age, Color.White);
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ParticleBursts.Ring(p.Center, Vortex, 4f, 18f, 12, 1);
        }
    }
}

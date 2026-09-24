using Microsoft.Xna.Framework;

using Terraria;

namespace Eternia.Content.Particles
{
    // Ready-made effects from the core particles: one call where an effect is needed. Visual only
    // and local (see ParticleSystem); on a dedicated server each call does nothing.
    //
    //   ParticleBursts.Flash(center, color);                 a flash of light
    //   ParticleBursts.Ring(center, color, 12f, 180f);       a ring thrown outward
    //   ParticleBursts.Sparks(center, color, 24, 9f);        sparks flying out
    //   ParticleBursts.Motes(center, color, 12, 16f);        motes of light drifting up
    //   ParticleBursts.Puff(center, Color.Gray);             a puff of smoke
    public static class ParticleBursts
    {
        public static void Flash(Vector2 at, Color color, int fromScale = 1, int toScale = 3, int life = 12)
        {
            if (Main.dedServ)
            {
                return;
            }

            ParticleSystem.Spawn(new GlowParticle(at, color, life, fromScale, toScale));
        }

        public static void Ring(Vector2 at, Color color, float fromRadius, float toRadius, int life = 24, int thickness = 2)
        {
            if (Main.dedServ)
            {
                return;
            }

            ParticleSystem.Spawn(new RingParticle(at, color, fromRadius, toRadius, life, thickness));
        }

        public static void Sparks(Vector2 at, Color color, int count, float speed, int life = 24)
        {
            if (Main.dedServ)
            {
                return;
            }

            for (int i = 0; i < count; i++)
            {
                Vector2 velocity = Main.rand.NextVector2Unit() * speed * Main.rand.NextFloat(0.45f, 1f);
                int lived = life + Main.rand.Next(-life / 4, life / 4 + 1);
                ParticleSystem.Spawn(new SparkParticle(at, velocity, color, lived));
            }
        }

        public static void Motes(Vector2 at, Color color, int count, float spread, int life = 40)
        {
            if (Main.dedServ)
            {
                return;
            }

            for (int i = 0; i < count; i++)
            {
                Vector2 velocity = new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), Main.rand.NextFloat(-1.6f, -0.5f));
                int lived = life + Main.rand.Next(-life / 4, life / 4 + 1);
                ParticleSystem.Spawn(new PixelParticle(at + Main.rand.NextVector2Circular(spread, spread), velocity, color, lived) { Drag = 0.98f });
            }
        }

        public static void Puff(Vector2 at, Color color, int count = 6, int life = 45)
        {
            if (Main.dedServ)
            {
                return;
            }

            for (int i = 0; i < count; i++)
            {
                Vector2 velocity = Main.rand.NextVector2Circular(1.2f, 0.8f);
                int lived = life + Main.rand.Next(-life / 4, life / 4 + 1);
                ParticleSystem.Spawn(new SmokeParticle(at + Main.rand.NextVector2Circular(8f, 6f), velocity, color, lived));
            }
        }
    }
}

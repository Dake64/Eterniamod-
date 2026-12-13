using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles
{
    // THE INFINITY ARSENAL IN FLIGHT (D-065, 2026-12-13; the owner: "quiero q cada proyectil se sienta
    // unico como en calamity"). Each of the arsenal's bolts already wore a sprite and a motion of its
    // own (ManaBolt: a spark that spins, a droplet that wobbles, a page that flutters); they all left
    // the same trail of fading copies and ended in a puff of vanilla dust. Here each signature gets
    // what it sheds in flight, the ribbon it leaves and how it ends -- the ShotFx kit, on the 2x2 grid.
    // ManaBolt keeps the numbers and the economy (one class, because a signature and its pay live
    // together); this is only the look, on every client, never on a server.
    //
    //   Spark      a jagged blue thread; little arcs jump off it; ends in a crackle
    //   Star       a gold ribbon that leaves stars winking behind it; ends in a big twinkle
    //   Well       a rippling ribbon that drips mana; ends in a splash
    //   Siphon     a violet helix; motes trail back off it toward you; ends in a swirl of motes
    //   Recursion  a split wake, one thread either side (it splits); glints; ends in crystal bits
    //   Shard      a short thin thread; ends in two or three bits
    //   Loop       a long ribbon, so the loop it flies is drawn in the air; ends in a ring
    //   Infinite   a faint wavering thread; motes rise off the runes; ends in a ring of light
    //   Page       a slow-waving lilac ribbon; ink motes drift down; ends in a puff of paper
    //   Orb        a wide ribbon and a halo, motes orbiting it; ends in a ring and a flash
    //
    // big: a KINDLED spark or an OVERFILLED drop, drawn bigger. A bolt's age is read from its
    // timeLeft, so nothing new is stored on it.
    public static class ManaBoltLook
    {
        private static readonly Color White = new(235, 245, 255);

        public static void Fly(Projectile p, int signature, bool big)
        {
            if (Main.dedServ)
            {
                return;
            }

            Color tint = ManaBolt.TintFor(signature);
            int t = p.timeLeft;

            switch (signature)
            {
                case ManaBolt.Spark:
                    if (t % (big ? 6 : 8) == 0)
                    {
                        ShotFx.Crackle(p.Center, tint, 1, big ? 18f : 12f, 6, 3f);
                    }
                    break;

                case ManaBolt.Star:
                    if (t % 10 == 0)
                    {
                        ShotFx.Twinkle(p.Center - p.velocity * 2f, tint, 2, 18);
                    }
                    break;

                case ManaBolt.Well:
                    if (t % 9 == 0)
                    {
                        ShotFx.Shards(p.Center, tint, 1, 0.3f, 0.15f, 24);
                    }
                    break;

                case ManaBolt.Siphon:
                    if (t % 6 == 0)
                    {
                        ParticleSystem.Spawn(new PixelParticle(p.Center + Main.rand.NextVector2Circular(4f, 4f), -p.velocity * 0.12f, tint, 20));
                    }
                    break;

                case ManaBolt.Recursion:
                    if (t % 12 == 0)
                    {
                        ShotFx.Twinkle(p.Center, tint, 2, 12, diagonal: true);
                    }
                    break;

                case ManaBolt.Infinite:
                    if (t % 10 == 0)
                    {
                        ParticleSystem.Spawn(new PixelParticle(p.Center + Main.rand.NextVector2Circular(5f, 5f), new Vector2(0f, -0.6f), tint, 30));
                    }
                    break;

                case ManaBolt.Page:
                    if (t % 14 == 0)
                    {
                        ParticleSystem.Spawn(new PixelParticle(p.Center, new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), 0.35f), new Color(120, 90, 200), 36));
                    }
                    break;

                case ManaBolt.Orb:
                    if (t % 4 == 0)
                    {
                        Vector2 round = (t * 0.35f).ToRotationVector2() * 10f;
                        ParticleSystem.Spawn(new PixelParticle(p.Center + round, round.RotatedBy(MathHelper.PiOver2) * 0.08f, tint, 14));
                    }
                    break;
            }
        }

        public static void Paint(Projectile p, int signature, bool big)
        {
            Color tint = ManaBolt.TintFor(signature);
            float o = p.Opacity;

            switch (signature)
            {
                case ManaBolt.Spark:
                    ShotFx.Ribbon(p, big ? White : tint, tint * 0.2f, big ? 2 : 1, 0.8f * o, 70f, jag: 3f);
                    break;

                case ManaBolt.Star:
                    ShotFx.Ribbon(p, tint, new Color(255, 150, 60) * 0.3f, 2, 0.6f * o, 80f);
                    break;

                case ManaBolt.Well:
                    ShotFx.Ribbon(p, tint, tint * 0.2f, big ? 3 : 2, 0.6f * o, 70f, wave: 2f, waveLength: 20f);
                    break;

                case ManaBolt.Siphon:
                    ShotFx.Ribbon(p, tint, tint * 0.1f, 1, 0.7f * o, 80f, wave: 3f, waveLength: 22f);
                    ShotFx.Ribbon(p, tint, tint * 0.1f, 1, 0.7f * o, 80f, wave: 3f, waveLength: 22f, phase: MathHelper.Pi);
                    break;

                case ManaBolt.Recursion:
                    ShotFx.Ribbon(p, tint, tint * 0.1f, 1, 0.7f * o, 70f);
                    ShotFx.Ribbon(p, tint, Color.Transparent, 1, 0.4f * o, 50f, offset: 4f);
                    ShotFx.Ribbon(p, tint, Color.Transparent, 1, 0.4f * o, 50f, offset: -4f);
                    break;

                case ManaBolt.Shard:
                    ShotFx.Ribbon(p, tint, tint * 0.1f, 1, 0.6f * o, 40f);
                    break;

                case ManaBolt.Loop:
                    ShotFx.Ribbon(p, tint, tint * 0.2f, 2, 0.7f * o, 160f);
                    break;

                case ManaBolt.Infinite:
                    ShotFx.Ribbon(p, tint, tint * 0.1f, 1, 0.5f * o, 60f, wave: 1.5f, waveLength: 16f);
                    break;

                case ManaBolt.Page:
                    ShotFx.Ribbon(p, tint, tint * 0.1f, 2, 0.5f * o, 80f, wave: 3f, waveLength: 40f);
                    break;

                case ManaBolt.Orb:
                    ShotFx.Halo(p.Center, tint, 2, 0.35f * o);
                    ShotFx.Ribbon(p, tint, new Color(60, 40, 200) * 0.3f, 3, 0.6f * o, 100f);
                    break;

                default:
                    ShotFx.Ribbon(p, tint, tint * 0.1f, 1, 0.6f * o, 60f);
                    break;
            }
        }

        public static void Burst(Projectile p, int signature, bool big)
        {
            Color tint = ManaBolt.TintFor(signature);
            Vector2 at = p.Center;

            switch (signature)
            {
                case ManaBolt.Spark:
                    ShotFx.Crackle(at, tint, big ? 5 : 3, big ? 28f : 20f, 8);
                    ParticleBursts.Flash(at, White, 1, big ? 3 : 2, 6);
                    break;

                case ManaBolt.Star:
                    ShotFx.Twinkle(at, tint, 5, 20);
                    ParticleBursts.Sparks(at, tint, 5, 3f, 16);
                    break;

                case ManaBolt.Well:
                    ShotFx.Shards(at, tint, big ? 10 : 6, 2.5f, 0.2f, 28);
                    ParticleBursts.Ring(at, tint, 2f, big ? 20f : 14f, 10, 1);
                    break;

                case ManaBolt.Siphon:
                    ParticleBursts.Motes(at, tint, 6, 10f, 26);
                    ParticleBursts.Flash(at, tint, 1, 2, 6);
                    break;

                case ManaBolt.Recursion:
                    ShotFx.Shards(at, tint, 6, 2.5f, 0.1f, 24);
                    ShotFx.Twinkle(at, White, 3, 14, diagonal: true);
                    break;

                case ManaBolt.Shard:
                    ShotFx.Shards(at, tint, 3, 2f, 0.1f, 18);
                    break;

                case ManaBolt.Loop:
                    ParticleBursts.Ring(at, tint, 2f, 18f, 12, 1);
                    ShotFx.Twinkle(at, tint, 3, 14);
                    break;

                case ManaBolt.Infinite:
                    ParticleBursts.Ring(at, tint, 2f, 16f, 12, 1);
                    ShotFx.Twinkle(at, White, 3, 16);
                    break;

                case ManaBolt.Page:
                    ParticleBursts.Puff(at, new Color(225, 215, 255), 3, 26);
                    ParticleBursts.Motes(at, tint, 5, 8f, 30);
                    break;

                case ManaBolt.Orb:
                    ParticleBursts.Ring(at, tint, 2f, 26f, 14, 2);
                    ParticleBursts.Flash(at, tint, 1, 4, 10);
                    ParticleBursts.Sparks(at, tint, 6, 3f, 16);
                    break;

                default:
                    ParticleBursts.Sparks(at, tint, 5, 2.5f, 14);
                    break;
            }
        }
    }
}

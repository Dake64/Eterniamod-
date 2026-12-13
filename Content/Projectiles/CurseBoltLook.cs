using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;
using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles
{
    // THE CURSE ARSENAL IN FLIGHT (D-065, 2026-12-13; the owner: "quiero q cada proyectil se sienta
    // unico como en calamity"). Each curse already had a sprite and a motion of its own (CurseBolt: a
    // hex that bobs, a skull that grows, a black sun); they all left the same fading copies and ended
    // in a puff of vanilla dust. Here each signature gets what it sheds in flight, the ribbon it
    // leaves and how it ends -- the ShotFx kit on the 2x2 grid. CurseBolt keeps the numbers and the
    // Cursed Energy (one class: a signature and what it leaves behind are spawned as its own type);
    // this is only the look, on every client, never on a server.
    //
    //   Hex        a wavering violet thread; hex marks glint off it; ends in a crossed glint
    //   Void       a black ribbon edged in violet; motes are pulled into it; ends imploding
    //   Eclipse    a pale ribbon; the BLACK SUN a black ribbon in a corona, sparks round it, ending
    //              in a wide ring and a small kick of the camera
    //   Forbidden  a green ribbon dripping venom; ends in a splash
    //   Abyss      a ghostly purple ribbon that widens as the skull grows; smoke off it
    //   Sin        a crimson thread that jitters, shedding drops of blood
    //   Blaze      a licking green flame ribbon, embers rising off it
    //   Rift       a tear: one thread and its two edges; sparks crackle off it; ends in a crossed glint
    //   Collapse   a black core in a violet helix; motes pulled in; ends imploding
    //   Necro      a ghostly green wave; motes rise off it; ends in a puff of grave mist
    //   Sentence   a straight crimson line; glints; ends in a ring like a seal
    //   Pool, Flame, Shard, Wraith (what the curses leave behind): bubbles, embers, a thin thread, a
    //              ghostly wave
    //
    // A curse's age is read from its timeLeft, so nothing new is stored on it.
    public static class CurseBoltLook
    {
        private static readonly Color Black = new(20, 10, 34);

        public static void Fly(Projectile p, int signature, bool blackSun)
        {
            if (Main.dedServ)
            {
                return;
            }

            Color tint = CurseSignatures.TintOf(signature);
            int t = p.timeLeft;

            switch (signature)
            {
                case CurseSignatures.Hex:
                    if (t % 14 == 0)
                    {
                        ShotFx.Twinkle(p.Center, tint, 2, 14, diagonal: true);
                    }
                    break;

                case CurseSignatures.Void:
                case CurseSignatures.Collapse:
                    if (t % 4 == 0)
                    {
                        Vector2 from = Main.rand.NextVector2Unit() * (signature == CurseSignatures.Collapse ? 14f : 18f);
                        ParticleSystem.Spawn(new PixelParticle(p.Center + from, -from * 0.08f + p.velocity * 0.8f, tint, 12));
                    }
                    break;

                case CurseSignatures.Eclipse:
                    if (blackSun && t % 3 == 0)
                    {
                        Vector2 round = Main.rand.NextVector2Unit() * 14f;
                        ParticleSystem.Spawn(new PixelParticle(p.Center + round, round * 0.05f, new Color(255, 200, 255), 14));
                    }
                    break;

                case CurseSignatures.Forbidden:
                    if (t % 8 == 0)
                    {
                        ShotFx.Shards(p.Center, tint, 1, 0.3f, 0.15f, 24);
                    }
                    break;

                case CurseSignatures.Abyss:
                    if (t % 6 == 0)
                    {
                        ParticleSystem.Spawn(new SmokeParticle(p.Center, -p.velocity * 0.1f, new Color(70, 30, 100), 30));
                    }
                    break;

                case CurseSignatures.Sin:
                    if (t % 10 == 0)
                    {
                        ShotFx.Shards(p.Center, tint, 1, 0.3f, 0.16f, 24, glowing: false);
                    }
                    break;

                case CurseSignatures.Blaze:
                case CurseSignatures.Flame:
                    if (t % (signature == CurseSignatures.Flame ? 6 : 3) == 0)
                    {
                        ParticleSystem.Spawn(new PixelParticle(p.Center + Main.rand.NextVector2Circular(4f, 4f),
                            new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), -Main.rand.NextFloat(0.6f, 1.2f)), new Color(200, 255, 120), 22));
                    }
                    break;

                case CurseSignatures.Rift:
                    if (t % 12 == 0)
                    {
                        ShotFx.Crackle(p.Center, tint, 1, 14f, 6, 3f);
                    }
                    break;

                case CurseSignatures.Necro:
                case CurseSignatures.Wraith:
                    if (t % 8 == 0)
                    {
                        ParticleSystem.Spawn(new PixelParticle(p.Center + Main.rand.NextVector2Circular(5f, 5f), new Vector2(0f, -0.5f), tint, 28));
                    }
                    break;

                case CurseSignatures.Sentence:
                    if (t % 12 == 0)
                    {
                        ShotFx.Twinkle(p.Center, tint, 2, 14);
                    }
                    break;

                case CurseSignatures.Pool:
                    if (t % 5 == 0)
                    {
                        Vector2 at = new(p.position.X + Main.rand.NextFloat(p.width), p.Bottom.Y - 4f);
                        ParticleSystem.Spawn(new PixelParticle(at, new Vector2(0f, -Main.rand.NextFloat(0.5f, 1.1f)), tint, 22));
                    }
                    break;
            }
        }

        public static void Paint(Projectile p, int signature, bool blackSun)
        {
            Color tint = CurseSignatures.TintOf(signature);
            float o = p.Opacity;

            switch (signature)
            {
                case CurseSignatures.Hex:
                    ShotFx.Ribbon(p, tint, tint * 0.1f, 1, 0.6f * o, 70f, wave: 2f, waveLength: 18f);
                    break;

                case CurseSignatures.Void:
                    ShotFx.Ribbon(p, tint, tint * 0.1f, 3, 0.5f * o, 90f);
                    ShotFx.Ribbon(p, Black, Color.Transparent, 2, 0.9f * o, 80f, light: false);
                    break;

                case CurseSignatures.Eclipse when blackSun:
                    ShotFx.Halo(p.Center, new Color(230, 160, 255), 2, 0.4f * o);
                    ShotFx.Ribbon(p, tint, tint * 0.1f, 5, 0.5f * o, 110f);
                    ShotFx.Ribbon(p, Black, Color.Transparent, 3, 0.9f * o, 100f, light: false);
                    break;

                case CurseSignatures.Eclipse:
                    ShotFx.Ribbon(p, tint, tint * 0.1f, 2, 0.6f * o, 80f);
                    break;

                case CurseSignatures.Forbidden:
                    ShotFx.Ribbon(p, tint, tint * 0.2f, 2, 0.6f * o, 70f);
                    break;

                case CurseSignatures.Abyss:
                    ShotFx.Ribbon(p, tint, new Color(40, 10, 60) * 0.3f, 2 + (int)((p.scale - 1f) * 4f), 0.5f * o, 100f, wave: 1.5f, waveLength: 30f);
                    break;

                case CurseSignatures.Sin:
                    ShotFx.Ribbon(p, tint, tint * 0.2f, 2, 0.7f * o, 80f, jag: 2f);
                    break;

                case CurseSignatures.Blaze:
                    ShotFx.Ribbon(p, new Color(200, 255, 120), tint * 0.2f, 2, 0.7f * o, 70f, wave: 2f, waveLength: 14f);
                    break;

                case CurseSignatures.Rift:
                    ShotFx.Ribbon(p, tint, tint * 0.1f, 1, 0.7f * o, 70f);
                    ShotFx.Ribbon(p, tint, Color.Transparent, 1, 0.4f * o, 50f, offset: 3f, jag: 1.5f);
                    ShotFx.Ribbon(p, tint, Color.Transparent, 1, 0.4f * o, 50f, offset: -3f, jag: 1.5f);
                    break;

                case CurseSignatures.Collapse:
                    ShotFx.Ribbon(p, Black, Color.Transparent, 2, 0.8f * o, 70f, light: false);
                    ShotFx.Ribbon(p, tint, tint * 0.1f, 1, 0.7f * o, 80f, wave: 3f, waveLength: 20f);
                    ShotFx.Ribbon(p, tint, tint * 0.1f, 1, 0.7f * o, 80f, wave: 3f, waveLength: 20f, phase: MathHelper.Pi);
                    break;

                case CurseSignatures.Necro:
                case CurseSignatures.Wraith:
                    ShotFx.Ribbon(p, tint, tint * 0.1f, 2, 0.45f * o, 90f, wave: 3f, waveLength: 34f);
                    break;

                case CurseSignatures.Sentence:
                    ShotFx.Ribbon(p, tint, new Color(90, 10, 30) * 0.3f, 2, 0.7f * o, 100f);
                    break;

                case CurseSignatures.Shard:
                    ShotFx.Ribbon(p, tint, tint * 0.1f, 1, 0.6f * o, 40f);
                    break;
            }
        }

        public static void Burst(Projectile p, int signature, bool blackSun)
        {
            Color tint = CurseSignatures.TintOf(signature);
            Vector2 at = p.Center;

            switch (signature)
            {
                case CurseSignatures.Hex:
                    ShotFx.Twinkle(at, tint, 4, 18, diagonal: true);
                    ParticleBursts.Ring(at, tint, 2f, 12f, 10, 1);
                    break;

                case CurseSignatures.Void:
                case CurseSignatures.Collapse:
                    ParticleBursts.Ring(at, tint, signature == CurseSignatures.Collapse ? 30f : 22f, 2f, 12, 1);
                    ParticleBursts.Flash(at, tint, 1, 2, 8);
                    break;

                case CurseSignatures.Eclipse when blackSun:
                    ParticleBursts.Ring(at, new Color(230, 160, 255), 4f, 34f, 16, 2);
                    ParticleBursts.Flash(at, new Color(255, 220, 255), 1, 4, 10);
                    ParticleBursts.Sparks(at, tint, 10, 4f, 18);
                    ShotFx.Punch(at, 2f);
                    break;

                case CurseSignatures.Eclipse:
                    ParticleBursts.Flash(at, tint, 1, 2, 8);
                    ParticleBursts.Ring(at, tint, 2f, 14f, 10, 1);
                    break;

                case CurseSignatures.Forbidden:
                    ShotFx.Shards(at, tint, 6, 2.2f, 0.2f, 26);
                    ParticleBursts.Flash(at, tint, 1, 2, 6);
                    break;

                case CurseSignatures.Abyss:
                    ParticleBursts.Puff(at, new Color(70, 30, 100), 4, 30);
                    ParticleBursts.Ring(at, tint, 2f, 12f + 10f * (p.scale - 1f), 12, 1);
                    break;

                case CurseSignatures.Sin:
                    ShotFx.Shards(at, tint, 5, 2.2f, 0.2f, 24, glowing: false);
                    ParticleBursts.Flash(at, tint, 1, 2, 6);
                    break;

                case CurseSignatures.Blaze:
                    ParticleBursts.Flash(at, tint, 1, 3, 8);
                    ShotFx.Shards(at, new Color(200, 255, 120), 5, 2f, -0.04f, 26);
                    break;

                case CurseSignatures.Flame:
                    ShotFx.Shards(at, new Color(200, 255, 120), 2, 1f, -0.04f, 18);
                    break;

                case CurseSignatures.Rift:
                    ShotFx.Twinkle(at, tint, 4, 16, diagonal: true);
                    ShotFx.Crackle(at, tint, 2, 18f, 8);
                    break;

                case CurseSignatures.Necro:
                case CurseSignatures.Wraith:
                    ParticleBursts.Puff(at, new Color(110, 140, 120), 3, 26);
                    ParticleBursts.Motes(at, tint, 5, 8f, 28);
                    break;

                case CurseSignatures.Sentence:
                    ParticleBursts.Ring(at, tint, 3f, 20f, 14, 2);
                    ParticleBursts.Sparks(at, tint, 5, 3f, 14);
                    break;

                case CurseSignatures.Pool:
                    ParticleBursts.Puff(at, tint, 2, 20);
                    break;

                case CurseSignatures.Shard:
                    ShotFx.Shards(at, tint, 3, 2f, 0.1f, 18);
                    break;

                default:
                    ParticleBursts.Sparks(at, tint, 5, 2.5f, 14);
                    break;
            }
        }
    }
}

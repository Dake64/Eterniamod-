using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles
{
    // THE ELEMENTAL ARSENAL IN FLIGHT (D-065, 2026-12-13; the owner: "quiero q cada proyectil se
    // sienta unico como en calamity"). Each staff's missile already had a sprite of its own
    // (ElementalArsenalBolt: an ember, a glob of magma, a firebird, a glacier, an air blade, a
    // boulder...), but they all shed the same vanilla dust of their element, the quick ones left the
    // same fading copies, and none had a death of its own. Here each signature gets what it sheds in
    // flight, the ribbon it leaves and how it ends -- the ShotFx kit on the 2x2 grid. The staves of
    // many elements take your element's style and add their own (a halo, glints, a comet's tail, the
    // four colours). ElementalArsenalBolt keeps the numbers; this is only the look, on every client,
    // never on a server.
    //
    //   Cinders    Ember Spark       a thin licking flame; embers rise off it
    //   Flashpoint Spark Rod         an orange jag; it crackles; ends in a snap
    //   Hellfire   Magma Tome        a wide ribbon of magma that drips; ends in a splash of it
    //   Phoenix    Phoenix Staff     two flame wings beating behind it; feathers of fire
    //   Shards     Boreal Staff      a straight ice thread with glints; ends in falling ice
    //   Glacier    Glacial Scepter   a wide frost ribbon in a cold mist; ends in a ring of ice
    //   Carom      Gale Scepter      the blade's wake, two thin threads; ends in a gust
    //   Ricochet   Storm Orb         a storm's jagged ribbon that crackles
    //   Squall     Hurricane Staff   a whirl of two wind threads; puffs; ends in a ring of wind
    //   Boulder    Granite Core      no light: a dusty wake, chips falling off; ends in rubble
    //   Aftershock Seismic Scepter   a dark stone wake, chips; ends in rubble and a ring
    //   Apprentice, Lore, Fourfold, Attuned, Worldheart: the element's ribbon (fire licks, water
    //              ripples, wind doubles, earth is dust), plus the Sage's halo, the Grimoire's
    //              glints, the Cataclysm's long comet tail and the Heart's four colours
    //   Cinder, Icicle (what they leave behind): an ember, a thin thread
    //
    // Awakened (the Elementalist's infusion), every one is a size bigger and sheds its element more.
    // A bolt's age is read from its timeLeft, so nothing new is stored on it.
    public static class ElementalBoltLook
    {
        private static readonly Color Ember = new(255, 200, 90);
        private static readonly Color Magma = new(220, 70, 20);
        private static readonly Color Frost = new(210, 245, 255);
        private static readonly Color Grit = new(120, 95, 70);   // a stone's dust and chips

        public static void Fly(Projectile p, int signature, int element, bool awakened)
        {
            if (Main.dedServ)
            {
                return;
            }

            Color tint = ElementalAttunement.ColorOf(element);
            int t = p.timeLeft;

            switch (signature)
            {
                case ElementalSignature.Cinders:
                case ElementalSignature.Cinder:
                    if (t % (signature == ElementalSignature.Cinder ? 8 : 4) == 0)
                    {
                        Rise(p.Center, Ember, 22);
                    }
                    break;

                case ElementalSignature.Flashpoint:
                    if (t % 7 == 0)
                    {
                        ShotFx.Crackle(p.Center, Ember, 1, 12f, 6, 3f);
                    }
                    break;

                case ElementalSignature.Hellfire:
                    if (t % 6 == 0)
                    {
                        ShotFx.Shards(p.Center, Magma, 1, 0.3f, 0.2f, 26);
                    }
                    break;

                case ElementalSignature.Phoenix:
                    if (t % 4 == 0)
                    {
                        ParticleSystem.Spawn(new PixelParticle(p.Center, -p.velocity * 0.1f + Main.rand.NextVector2Circular(0.8f, 0.8f), Ember, 20));
                    }
                    break;

                case ElementalSignature.Glacier:
                    if (t % 3 == 0)
                    {
                        ParticleSystem.Spawn(new PixelParticle(p.Center + Main.rand.NextVector2Circular(8f, 8f), Main.rand.NextVector2Circular(0.3f, 0.3f), Frost, 26));
                    }
                    break;

                case ElementalSignature.Shards:
                    if (t % 10 == 0)
                    {
                        ShotFx.Twinkle(p.Center, Frost, 2, 12);
                    }
                    break;

                case ElementalSignature.Ricochet:
                    if (t % 8 == 0)
                    {
                        ShotFx.Crackle(p.Center, tint, 1, 14f, 6, 3f);
                    }
                    break;

                case ElementalSignature.Squall:
                    if (t % 6 == 0)
                    {
                        ParticleSystem.Spawn(new SmokeParticle(p.Center, -p.velocity * 0.15f, new Color(200, 240, 215), 20));
                    }
                    break;

                case ElementalSignature.Boulder:
                case ElementalSignature.Aftershock:
                    if (t % 5 == 0)
                    {
                        ShotFx.Shards(p.Center, Grit, 1, 0.5f, 0.2f, 24, glowing: false);
                    }
                    break;

                case ElementalSignature.Worldheart:
                    if (t % 4 == 0)
                    {
                        // the four colours circle the seed
                        int k = t / 4 % ElementalAttunement.Count;
                        Vector2 round = (t * 0.3f).ToRotationVector2() * 10f;
                        ParticleSystem.Spawn(new PixelParticle(p.Center + round, round.RotatedBy(MathHelper.PiOver2) * 0.08f, ElementalAttunement.ColorOf(k), 14));
                    }
                    break;

                case ElementalSignature.Fourfold:
                    if (t % 12 == 0)
                    {
                        ShotFx.Twinkle(p.Center, tint, 2, 14, diagonal: true);
                    }
                    break;

                case ElementalSignature.Attuned:
                    if (t % 5 == 0)
                    {
                        ParticleSystem.Spawn(new SparkParticle(p.Center, -p.velocity * 0.2f + Main.rand.NextVector2Circular(0.6f, 0.6f), tint, 14));
                    }
                    break;
            }

            // Awakened, every missile sheds its element.
            if (awakened && t % 3 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(p.Center + Main.rand.NextVector2Circular(6f, 6f), Main.rand.NextVector2Circular(0.4f, 0.4f), tint, 22));
            }
        }

        public static void Paint(Projectile p, int signature, int element, bool awakened)
        {
            Color tint = ElementalAttunement.ColorOf(element);
            float o = p.Opacity;
            int up = awakened ? 1 : 0;

            switch (signature)
            {
                case ElementalSignature.Cinders:
                    ShotFx.Ribbon(p, Ember, tint * 0.2f, 1 + up, 0.7f * o, 60f, wave: 1.5f, waveLength: 12f);
                    break;

                case ElementalSignature.Flashpoint:
                    ShotFx.Ribbon(p, Ember, tint * 0.2f, 1 + up, 0.8f * o, 60f, jag: 3f);
                    break;

                case ElementalSignature.Hellfire:
                    ShotFx.Ribbon(p, new Color(255, 150, 50), Magma * 0.4f, 3 + up, 0.7f * o, 70f, wave: 1f, waveLength: 20f);
                    break;

                case ElementalSignature.Phoenix:
                    ShotFx.Ribbon(p, Ember, tint * 0.2f, 2 + up, 0.6f * o, 70f, wave: 5f, waveLength: 26f);
                    ShotFx.Ribbon(p, Ember, tint * 0.2f, 2 + up, 0.6f * o, 70f, wave: 5f, waveLength: 26f, phase: MathHelper.Pi);
                    break;

                case ElementalSignature.Shards:
                case ElementalSignature.Icicle:
                    ShotFx.Ribbon(p, Frost, tint * 0.2f, (signature == ElementalSignature.Icicle ? 1 : 2) + up, 0.7f * o, signature == ElementalSignature.Icicle ? 40f : 70f);
                    break;

                case ElementalSignature.Glacier:
                    ShotFx.Ribbon(p, Frost, tint * 0.2f, 4 + up, 0.5f * o, 90f);
                    break;

                case ElementalSignature.Carom:
                    ShotFx.Ribbon(p, tint, Color.Transparent, 1 + up, 0.6f * o, 60f, offset: 4f);
                    ShotFx.Ribbon(p, tint, Color.Transparent, 1 + up, 0.6f * o, 60f, offset: -4f);
                    break;

                case ElementalSignature.Ricochet:
                    ShotFx.Ribbon(p, tint, tint * 0.2f, 2 + up, 0.7f * o, 80f, jag: 4f);
                    break;

                case ElementalSignature.Squall:
                    ShotFx.Ribbon(p, tint, tint * 0.1f, 1 + up, 0.7f * o, 80f, wave: 5f, waveLength: 18f);
                    ShotFx.Ribbon(p, tint, tint * 0.1f, 1 + up, 0.7f * o, 80f, wave: 5f, waveLength: 18f, phase: MathHelper.Pi);
                    break;

                case ElementalSignature.Boulder:
                    ShotFx.Ribbon(p, Grit, Color.Transparent, 3 + up, 0.35f * o, 60f, light: false);
                    break;

                case ElementalSignature.Aftershock:
                    ShotFx.Ribbon(p, new Color(80, 60, 45), Color.Transparent, 2 + up, 0.5f * o, 80f, light: false);
                    break;

                case ElementalSignature.Apprentice:
                    ElementRibbon(p, element, 1 + up, 0.6f * o, 60f);
                    break;

                case ElementalSignature.Lore:
                    ShotFx.Halo(p.Center, tint, 1 + up, 0.35f * o);
                    ElementRibbon(p, element, 2 + up, 0.6f * o, 70f);
                    break;

                case ElementalSignature.Fourfold:
                    ElementRibbon(p, element, 1 + up, 0.6f * o, 60f);
                    break;

                case ElementalSignature.Attuned:
                    ElementRibbon(p, element, 3 + up, 0.6f * o, 140f);
                    break;

                case ElementalSignature.Worldheart:
                    ShotFx.Halo(p.Center, tint, 1 + up, 0.3f * o);
                    ElementRibbon(p, element, 2 + up, 0.6f * o, 90f);
                    break;

                case ElementalSignature.Cinder:
                    break;

                default:
                    ElementRibbon(p, element, 1 + up, 0.6f * o, 60f);
                    break;
            }
        }

        // An element's own ribbon, for the staves of many elements: fire licks, water ripples, wind
        // runs in two threads, earth is a wake of dust.
        private static void ElementRibbon(Projectile p, int element, int width, float opacity, float length)
        {
            Color tint = ElementalAttunement.ColorOf(element);

            switch (element)
            {
                case ElementalAttunement.Fire:
                    ShotFx.Ribbon(p, Ember, tint * 0.2f, width, opacity, length, wave: 1.5f, waveLength: 12f);
                    break;

                case ElementalAttunement.Water:
                    ShotFx.Ribbon(p, tint, tint * 0.2f, width, opacity, length, wave: 2f, waveLength: 22f);
                    break;

                case ElementalAttunement.Wind:
                    ShotFx.Ribbon(p, tint, Color.Transparent, System.Math.Max(1, width - 1), opacity, length, offset: 3f);
                    ShotFx.Ribbon(p, tint, Color.Transparent, System.Math.Max(1, width - 1), opacity, length, offset: -3f);
                    break;

                default:
                    ShotFx.Ribbon(p, tint, tint * 0.2f, width, opacity * 0.8f, length);
                    break;
            }
        }

        public static void Burst(Projectile p, int signature, int element, bool awakened)
        {
            if (Main.dedServ)
            {
                return;
            }

            Color tint = ElementalAttunement.ColorOf(element);
            Vector2 at = p.Center;
            int more = awakened ? 2 : 0;

            switch (signature)
            {
                case ElementalSignature.Cinders:
                    ParticleBursts.Flash(at, Ember, 1, 2, 6);
                    ShotFx.Shards(at, Ember, 3 + more, 1.5f, -0.04f, 22);
                    break;

                case ElementalSignature.Cinder:
                    ShotFx.Shards(at, Ember, 2, 1f, -0.04f, 16);
                    break;

                case ElementalSignature.Flashpoint:
                    ShotFx.Crackle(at, Ember, 2 + more / 2, 16f, 8);
                    ParticleBursts.Flash(at, Ember, 1, 2, 6);
                    break;

                case ElementalSignature.Hellfire:
                    ShotFx.Shards(at, Magma, 6 + more, 2.2f, 0.2f, 28);
                    ParticleBursts.Flash(at, new Color(255, 150, 50), 1, 3, 8);
                    break;

                case ElementalSignature.Phoenix:
                    ParticleBursts.Flash(at, Ember, 1, 3, 8);
                    ParticleBursts.Sparks(at, tint, 6 + more, 3f, 16);
                    break;

                case ElementalSignature.Shards:
                case ElementalSignature.Icicle:
                    ShotFx.Shards(at, Frost, (signature == ElementalSignature.Icicle ? 2 : 5) + more, 2f, 0.2f, 24);
                    break;

                case ElementalSignature.Glacier:
                    ParticleBursts.Ring(at, Frost, 3f, 22f, 14, 2);
                    ShotFx.Shards(at, Frost, 8 + more, 2.5f, 0.2f, 28);
                    break;

                case ElementalSignature.Carom:
                    ParticleBursts.Puff(at, new Color(210, 245, 225), 3, 22);
                    break;

                case ElementalSignature.Ricochet:
                    ShotFx.Crackle(at, tint, 3 + more / 2, 20f, 8);
                    break;

                case ElementalSignature.Squall:
                    ParticleBursts.Ring(at, tint, 2f, 20f, 12, 1);
                    ParticleBursts.Puff(at, new Color(210, 245, 225), 3, 22);
                    break;

                case ElementalSignature.Boulder:
                case ElementalSignature.Aftershock:
                    ShotFx.Shards(at, Grit, 7 + more, 2.5f, 0.25f, 30, glowing: false);
                    ParticleBursts.Puff(at, new Color(150, 130, 110), 3, 26);

                    if (signature == ElementalSignature.Aftershock)
                    {
                        ParticleBursts.Ring(at, tint, 2f, 18f, 12, 1);
                    }
                    break;

                case ElementalSignature.Worldheart:
                    for (int k = 0; k < ElementalAttunement.Count; k++)
                    {
                        ParticleBursts.Sparks(at, ElementalAttunement.ColorOf(k), 2 + more / 2, 2.5f, 16);
                    }
                    break;

                case ElementalSignature.Fourfold:
                    ShotFx.Twinkle(at, tint, 4, 16, diagonal: true);
                    ParticleBursts.Sparks(at, tint, 3 + more, 2.5f, 14);
                    break;

                case ElementalSignature.Attuned:
                    ParticleBursts.Flash(at, tint, 1, 3, 8);
                    ParticleBursts.Sparks(at, tint, 6 + more, 3.5f, 16);
                    break;

                case ElementalSignature.Lore:
                    ParticleBursts.Ring(at, tint, 2f, 16f, 12, 1);
                    ParticleBursts.Sparks(at, tint, 4 + more, 2.5f, 14);
                    break;

                case ElementalSignature.Apprentice:
                    ParticleBursts.Flash(at, tint, 1, 2, 6);
                    ParticleBursts.Sparks(at, tint, 3 + more, 2f, 12);
                    break;

                default:
                    ParticleBursts.Sparks(at, tint, 4 + more, 2.5f, 14);
                    break;
            }
        }

        private static void Rise(Vector2 at, Color color, int life)
        {
            ParticleSystem.Spawn(new PixelParticle(at + Main.rand.NextVector2Circular(3f, 3f),
                new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), -Main.rand.NextFloat(0.5f, 1.1f)), color, life));
        }
    }
}

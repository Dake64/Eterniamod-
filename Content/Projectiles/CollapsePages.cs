using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles
{
    // THE BOOK OF COLLAPSE CLOSES ON ITS FOE (D-077, 2026-12-23). Its curse is still a CurseBolt of the
    // COLLAPSE signature -- the same cost, blow, blast and pull, a curse spell to all that asks -- but it
    // no longer flies: two giant pages rise at the foe's sides, written over in runes, and clap shut on
    // it. This is the pages' timing and their look; CurseBolt keeps the blow.
    //
    // Read from the bolt: ai[2] is the foe + 1 (0: the empty air at the cursor), localAI[1] the ticks
    // since the pages began to rise -- counted on every client, so all see the same clap.
    public static class CollapsePages
    {
        public const int Clap = 26;                 // the tick they meet
        public const int Life = Clap + 18;
        private const int Follows = Clap - 3;       // until then they go with the foe

        private const int Pixel = Particle.ArtPixel;

        private static readonly Color Paper = new Color(233, 223, 198);
        private static readonly Color PaperShade = new Color(196, 180, 150);
        private static readonly Color Cover = new Color(36, 26, 60);
        private static readonly Color Spine = new Color(125, 95, 208);
        private static readonly Color Ink = new Color(143, 131, 160);
        private static readonly Color Rune = new Color(165, 107, 255);

        public static int Age(Projectile p) => (int)p.localAI[1];

        public static NPC Foe(Projectile p)
        {
            int i = (int)p.ai[2] - 1;
            return i >= 0 && i < Main.maxNPCs && Main.npc[i].active ? Main.npc[i] : null;
        }

        // Do the pages meet now, on this foe? The one they rose for, or whoever stands between them.
        public static bool Strikes(Projectile p) => Age(p) >= Clap && Age(p) <= Clap + 2;

        public static void Tick(Projectile p, Color tint)
        {
            NPC foe = Foe(p);
            int age = Age(p);

            if (foe != null && age < Follows)
            {
                p.Center = foe.Center;
            }

            if (!Main.dedServ)
            {
                Effects(p, foe, age, tint);
            }

            p.localAI[1]++;
        }

        private static void Effects(Projectile p, NPC foe, int age, Color tint)
        {
            if (age == 0)
            {
                SoundEngine.PlaySound(SoundID.DD2_BookStaffCast with { Pitch = -0.35f, Volume = 0.8f }, p.Center);
            }

            int tall = Height(foe) * Pixel;

            // the air between the pages goes in
            if (age > 6 && age < Clap)
            {
                float side = Main.rand.NextBool() ? -1f : 1f;
                Vector2 from = p.Center + new Vector2(side * Gap(foe, age) * Pixel, Main.rand.NextFloat(-0.45f, 0.45f) * tall);
                ParticleSystem.Spawn(new SparkParticle(from, new Vector2(-side * 3.5f, 0f), Rune, 10));
            }

            if (age == Clap)
            {
                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Pitch = -0.1f, Volume = 0.85f }, p.Center);
                SoundEngine.PlaySound(SoundID.Item14 with { Pitch = 0.4f, Volume = 0.35f }, p.Center);
                ParticleBursts.Flash(p.Center, tint, 1, 4, 10);
                ParticleBursts.Ring(p.Center, tint, 6f, 70f, 18, 2);
                ParticleBursts.Ring(p.Center, tint, 90f, 10f, 14, 1);
                ShotFx.Punch(p.Center, 3f, 10);

                // dust of old paper out of both ends, and scraps
                for (int i = 0; i < 16; i++)
                {
                    float way = i % 2 == 0 ? -1f : 1f;
                    Vector2 at = p.Center + new Vector2(Main.rand.NextFloat(-6f, 6f), way * tall * 0.5f);
                    ParticleSystem.Spawn(new PixelParticle(at, new Vector2(Main.rand.NextFloat(-3f, 3f), way * Main.rand.NextFloat(0.5f, 2.6f)), i % 3 == 0 ? Rune : Paper, 34) { Gravity = 0.06f, Glowing = i % 3 == 0 });
                }
            }

            Lighting.AddLight(p.Center, tint.ToVector3() * 0.5f);
        }

        // In art pixels: as tall as the foe and more, and starting clear of its sides.
        private static int Height(NPC foe) => (int)MathHelper.Clamp((foe?.height ?? 40) / 2f + 30f, 46f, 96f);

        private static float Open(NPC foe) => MathHelper.Clamp((foe?.width ?? 40) / 4f + 24f, 32f, 90f);

        private static float Shut(int age)
        {
            float t = MathHelper.Clamp((age - (Clap - 8)) / 8f, 0f, 1f);
            return t * t * t;
        }

        // How far each page is from the middle.
        private static float Gap(NPC foe, int age)
        {
            float open = Open(foe);
            float back = 5f * (float)Math.Sin(MathHelper.Clamp((age - 8) / (float)(Clap - 16), 0f, 1f) * MathHelper.Pi);   // drawn back before they fall
            return MathHelper.Lerp(open + back, 1f, Shut(age));
        }

        public static void Draw(Projectile p)
        {
            int age = Age(p);
            NPC foe = Foe(p);
            float rise = 1f - (float)Math.Pow(1f - MathHelper.Clamp(age / 10f, 0f, 1f), 3);
            float seen = rise * (1f - MathHelper.Clamp((age - Clap - 6) / 11f, 0f, 1f));

            if (seen <= 0f)
            {
                return;
            }

            int tall = Height(foe);
            int wide = (int)Math.Round(MathHelper.Lerp(15f, 7f, Shut(age)));
            float gap = Gap(foe, age);
            int cx = (int)Math.Floor((p.Center.X - Main.screenPosition.X) / Pixel);
            int top = (int)Math.Floor((p.Center.Y - Main.screenPosition.Y) / Pixel) - tall / 2 + (int)((1f - rise) * 16f);

            Color world = Lighting.GetColor(p.Center.ToTileCoordinates());
            Color light = new Color(Math.Max(world.R, (byte)120), Math.Max(world.G, (byte)110), Math.Max(world.B, (byte)140));

            for (int side = -1; side <= 1; side += 2)
            {
                int inner = cx + (int)Math.Round(side * gap);
                int left = side < 0 ? inner - wide : inner;

                Slab(left - 1, top - 1, wide + 2, tall + 2, Lit(Cover, light) * seen);
                Slab(left, top, wide, tall, Lit(Paper, light) * seen);
                Slab(side < 0 ? left + wide - 2 : left, top, 2, tall, Lit(PaperShade, light) * seen);      // the shade by the fold
                Slab(side < 0 ? left : left + wide - 2, top, 2, tall, Lit(Spine, light) * seen);
                Slab(left, top + tall - 1, wide, 1, Lit(PaperShade, light) * seen);

                // its lines; the light reads down them
                int lines = (tall - 8) / 5;

                for (int i = 0; i < lines; i++)
                {
                    int length = Math.Max(1, wide - 6 - i * 7 % 4);
                    bool read = (age / 2 + i) % 7 < 2;
                    Color ink = read ? new Color(Rune.R, Rune.G, Rune.B, (byte)0) : Lit(Ink, light);
                    Slab(left + 3, top + 4 + i * 5, length, 1, ink * seen);
                }

                // the seal at the middle of each
                if (wide > 9)
                {
                    int mx = left + wide / 2, my = top + tall / 2;
                    Color seal = new Color(Rune.R, Rune.G, Rune.B, (byte)0) * seen;
                    Slab(mx - 2, my - 3, 5, 7, Lit(Paper, light) * seen);
                    Slab(mx - 1, my - 2, 3, 1, seal);
                    Slab(mx - 2, my - 1, 1, 3, seal);
                    Slab(mx + 2, my - 1, 1, 3, seal);
                    Slab(mx, my, 1, 1, seal);
                    Slab(mx - 1, my + 2, 3, 1, seal);
                }
            }

            // the line of light where they meet
            if (age >= Clap && age < Clap + 7)
            {
                float flash = 1f - (age - Clap) / 7f;
                Slab(cx - 1, top - 4, 3, tall + 8, new Color(255, 255, 255, 0) * flash);
            }
        }

        private static Color Lit(Color color, Color light) =>
            new Color(color.R * light.R / 255, color.G * light.G / 255, color.B * light.B / 255, color.A);

        // A box of the art grid, in one piece.
        private static void Slab(int x, int y, int w, int h, Color color) =>
            Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Vector2(x * Pixel, y * Pixel), new Rectangle(0, 0, 1, 1), color,
                0f, Vector2.Zero, new Vector2(w * Pixel, h * Pixel), Microsoft.Xna.Framework.Graphics.SpriteEffects.None, 0f);
    }
}

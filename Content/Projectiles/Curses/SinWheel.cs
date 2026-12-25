using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Curses
{
    // THE WHEEL OF THE SEVEN (D-077, 2026-12-24): over the head of whoever holds the Grimoire of Sin. Each hit of its bolt
    // turns it to the next sin; the right click commits the one on top (SinDeed), and it takes a hit more
    // before another can be. ai[1] the sin on top, ai[2] 1 when it may be committed.
    public class SinWheel : CurseSpell
    {
        public const int Gluttony = 0;
        public const int Wrath = 1;
        public const int Sloth = 2;
        public const int Greed = 3;
        public const int Envy = 4;
        public const int Lust = 5;
        public const int Pride = 6;
        public const int Sins = 7;

        private static readonly string[][] Signs =
        {
            new[] { "#####", "#.#.#", "#...#", "#.#.#", "#####" },       // a mouth
            new[] { "..#..", ".##..", ".####", "#####", ".###." },       // a flame
            new[] { "###..", "..#..", ".#...", "#.###", "###.#" },       // sleep
            new[] { ".###.", "#.#.#", "###.#", "#.#.#", ".###." },       // a coin
            new[] { ".....", ".###.", "##.##", ".###.", "....." },       // an eye
            new[] { ".#.#.", "#####", "#####", ".###.", "..#.." },       // a heart
            new[] { "#.#.#", "#.#.#", "#####", "#####", "....." },       // a crown
        };

        private static readonly Color[] Tints =
        {
            new Color(255, 150, 70), new Color(255, 70, 70), new Color(120, 150, 255), new Color(255, 214, 84),
            new Color(110, 240, 120), new Color(255, 120, 200), new Color(214, 150, 255),
        };

        private float turn;

        protected override int Lasts => 60;

        protected override int Size => 10;

        public int Sin => Math.Clamp((int)State, 0, Sins - 1);

        public bool Ready => Third > 0f;

        public static Color TintOf(int sin) => Tints[Math.Clamp(sin, 0, Sins - 1)];

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => false;

        // A bolt has struck: the next sin comes to the top. On its caster's client.
        public static void Struck(Player player)
        {
            if (Find<SinWheel>(player) is Projectile wheel)
            {
                wheel.ai[1] = (wheel.ai[1] + 1f) % Sins;
                wheel.ai[2] = 1f;
                wheel.netUpdate = true;
                SoundEngine.PlaySound(SoundID.MenuTick with { Volume = 0.5f, Pitch = -0.4f }, player.Center);
            }
        }

        protected override void Begins()
        {
            turn = State;
        }

        protected override void Lives()
        {
            Player owner = Owner;

            if (owner.active && !owner.dead && owner.HeldItem.ModItem is GrimoireOfSin)
            {
                Projectile.timeLeft = 60;
            }
            else
            {
                Projectile.timeLeft = Math.Min(Projectile.timeLeft, 14);
            }

            Projectile.Center = owner.MountedCenter - new Vector2(0f, 62f);
            float gap = State - turn;
            gap -= (float)Math.Round(gap / Sins) * Sins;
            turn += gap * 0.2f;
            Lighting.AddLight(Projectile.Center, TintOf(Sin).ToVector3() * (Ready ? 0.5f : 0.25f));
        }

        // Its sign, in dots.
        public static void Sign(Vector2 centre, int sin, int dot, Color color)
        {
            string[] rows = Signs[Math.Clamp(sin, 0, Sins - 1)];

            for (int y = 0; y < 5; y++)
            {
                for (int x = 0; x < 5; x++)
                {
                    if (rows[y][x] == '#')
                    {
                        ArtCells.Dot(centre + new Vector2((x - 2) * dot * Particle.ArtPixel, (y - 2) * dot * Particle.ArtPixel), color, dot);
                    }
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float seen = Math.Min(MathHelper.Clamp(Age / 10f, 0f, 1f), MathHelper.Clamp(Projectile.timeLeft / 14f, 0f, 1f));
            ArtCells.Begin();
            ArtCells.Band(Projectile.Center, 25f, 28f, 0f, MathHelper.TwoPi, (t, _) => (t * 28f - turn * 4f + 28f) % 2f < 1f ? CurseArt.Blood[2] : CurseArt.Blood[3]);

            for (int i = 0; i < Sins; i++)
            {
                float angle = (i - turn) / Sins * MathHelper.TwoPi - MathHelper.PiOver2;
                bool top = i == Sin;

                if (!top)
                {
                    Sign(Projectile.Center + angle.ToRotationVector2() * 26f, i, 1, Color.Lerp(TintOf(i), CurseArt.Blood[3], 0.45f));
                }
            }

            ArtCells.End(Color.White, CurseArt.Black, 0.85f * seen);

            // the one on top, twice the size: lit when it may be committed
            ArtCells.Begin();
            float hop = Ready ? (float)Math.Sin(Age * 0.15f) * 1.5f : 0f;
            Sign(Projectile.Center - new Vector2(0f, 30f + hop), Sin, 2, Ready ? TintOf(Sin) : Color.Lerp(TintOf(Sin), CurseArt.Blood[3], 0.6f));
            ArtCells.End(Color.White, Ready ? new Color(40, 6, 24) : CurseArt.Black, seen);
            return false;
        }
    }
}

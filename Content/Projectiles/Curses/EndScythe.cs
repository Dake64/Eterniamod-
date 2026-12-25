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
    // THE SCEPTER OF THE END'S BLADE (D-077, 2026-12-24): a crimson crescent that turns as it flies, through two foes. Over
    // each it strikes, an hourglass (EndGlass): every blow lets a grain through.
    public class EndScythe : CurseSpell
    {
        protected override int Lasts => 100;

        protected override int Size => 26;

        protected override int MostFoes => 2;

        public override void SetStaticDefaults()
        {
            ProjectileFx.KeepTrail(Type, 9);
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = true;
        }

        protected override void Lives()
        {
            Projectile.rotation += 0.36f * (Projectile.velocity.X < 0f ? -1f : 1f);
            Lighting.AddLight(Projectile.Center, 0.65f, 0.14f, 0.16f);
        }

        protected override void Curses(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ParticleBursts.Sparks(target.Center, CurseArt.Blood[1], 6, 5f, 18);

            if (Mine && target.life > 0)
            {
                EndGlass.Turn(Projectile, target);
            }

            if (StruckFoes >= MostFoes)
            {
                Projectile.timeLeft = Math.Min(Projectile.timeLeft, 5);
            }
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Sparks(Projectile.Center, CurseArt.Blood[1], 6, 4f, 18);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float fade = MathHelper.Clamp(Projectile.timeLeft / 5f, 0f, 1f);

            // where it has just been, twice
            for (int i = 7; i > 0; i -= 3)
            {
                if (Projectile.oldPos[i] != Vector2.Zero)
                {
                    Crescent(Projectile.oldPos[i] + Projectile.Size * 0.5f, Projectile.oldRot[i], fade * (0.42f - i * 0.045f), true);
                }
            }

            Crescent(Projectile.Center, Projectile.rotation, fade, false);
            return false;
        }

        // A disc with another cut out of it: thick at its back, a point at each end.
        private static void Crescent(Vector2 centre, float turned, float seen, bool ghost)
        {
            Color[] b = CurseArt.Blood;
            Vector2 way = turned.ToRotationVector2();
            const float r = 21f;
            SpellArt.Fill(centre, r + 4f, r + 4f, (dx, dy) =>
            {
                float x = dx * way.X + dy * way.Y, y = dy * way.X - dx * way.Y;
                float outer = (float)Math.Sqrt(x * x + y * y), inner = (float)Math.Sqrt((x - 9f) * (x - 9f) + y * y);

                if (outer > r || inner < r * 0.84f)
                {
                    return Color.Transparent;
                }

                if (ghost)
                {
                    return b[1];
                }

                float edge = inner - r * 0.84f;
                return edge < 2.4f ? b[0] : edge < 5f ? b[1] : outer > r - 2f ? b[3] : b[2];
            }, seen);
        }
    }
}

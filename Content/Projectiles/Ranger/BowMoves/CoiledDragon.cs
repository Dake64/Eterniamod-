using System;
using Microsoft.Xna.Framework;
using Terraria;
using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.BowMoves
{
    // ONE OF THE TWO DRAGONS (D-077, 2026-12-24): it winds round the line of the shot, always across from the other, its
    // ribs behind it. Walls are nothing to it. Each foe once. ai[0] which of the two.
    public class CoiledDragon : BowSpell
    {
        private const int Bones = 20;
        private const float Between = 11f;

        private static readonly Color[] Sea = { new Color(236, 255, 246), new Color(130, 246, 216), new Color(44, 168, 160), new Color(14, 62, 84) };
        private static readonly Color[] Sky = { new Color(240, 248, 255), new Color(150, 190, 255), new Color(70, 102, 214), new Color(28, 32, 98) };

        private readonly Vector2[] path = new Vector2[72];
        private Vector2 line;

        protected override int Lasts => DragonboneBow.CoilTicks;

        protected override int Size => 34;

        private Color[] Tones => Projectile.ai[0] == 0f ? Sea : Sky;

        protected override void Begins()
        {
            line = Projectile.Center;
        }

        public override bool ShouldUpdatePosition() => false;

        protected override void Lives()
        {
            // (two steps a tick, so the ribs lie smooth)
            for (int i = 0; i < 2; i++)
            {
                float t = Age + i * 0.5f;
                line += Projectile.velocity * 0.5f;
                Vector2 way = Projectile.velocity.SafeNormalize(Vector2.UnitX), side = new Vector2(-way.Y, way.X);
                float swing = Math.Min(1f, t / 16f) * DragonboneBow.CoilWide;
                Vector2 at = line + side * ((float)Math.Sin(t * 0.17f + Projectile.ai[0] * MathHelper.Pi) * swing);

                for (int k = path.Length - 1; k > 0; k--)
                {
                    path[k] = path[k - 1];
                }

                path[0] = at;
            }

            Projectile.rotation = (path[0] - (path[3] == Vector2.Zero ? path[0] - Projectile.velocity : path[3])).ToRotation();
            Projectile.Center = path[0];
            Lighting.AddLight(Projectile.Center, Tones[1].ToVector3() * 0.6f);
        }

        // Its neck strikes as well as its head.
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            for (int i = 0; i < 24; i += 4)
            {
                if (path[i] != Vector2.Zero && CircleHits(targetHitbox, path[i], 17f))
                {
                    return true;
                }
            }

            return false;
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ParticleBursts.Sparks(target.Center, Tones[1], 9, 5f, 18);
            ParticleBursts.Ring(target.Center, Tones[1], 6f, 38f, 12, 2);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Color[] tones = Tones;
            float fade = Math.Min(1f, Projectile.timeLeft / 14f);
            ArtCells.Begin();

            // the ghost of its body, then the bones: a spine, and a rib to each side
            float walked = 0f, next = 24f;
            int bone = 0;

            for (int i = 1; i < path.Length && path[i] != Vector2.Zero; i++)
            {
                Vector2 step = path[i] - path[i - 1];
                float length = step.Length();

                if (length < 0.1f)
                {
                    continue;
                }

                Vector2 back = step / length, side = new Vector2(-back.Y, back.X);

                for (float s = 0f; s < length; s += 2f, walked += 2f)
                {
                    Vector2 at = path[i - 1] + back * s;
                    float thin = 1f - walked / (Bones * Between + 24f);

                    if (thin <= 0f)
                    {
                        break;
                    }

                    ArtCells.Dot(at, Glow(tones[2], 0.55f * thin), 1 + (int)(6f * thin));

                    if (walked >= next)
                    {
                        next += Between;
                        bone++;
                        float reach = (bone < 3 ? 7f : 15f) * thin + 2f;

                        for (float r = 0f; r < reach; r += 2f)
                        {
                            Color tone = r < 3f ? tones[0] : r < reach - 3f ? tones[1] : tones[2];
                            Vector2 curl = back * (r * r * 0.05f);
                            ArtCells.Dot(at + side * r + curl, tone);
                            ArtCells.Dot(at - side * r + curl, tone);
                        }

                        ArtCells.Dot(at, tones[0], 2);
                    }
                }
            }

            // the skull: a long jaw, horns swept back, an eye with nobody behind it
            Vector2 way = Projectile.rotation.ToRotationVector2(), down = new Vector2(-way.Y, way.X) * (way.X < 0f ? -1f : 1f);
            float open = 3f + 3f * (float)Math.Abs(Math.Sin(Age * 0.2f));
            ArtCells.Strip(Projectile.Center - way * 14f, way, 1f, 0.1f, (s, b) => Color.Transparent);

            for (float x = -12f; x <= 26f; x += 2f)
            {
                float top = x < 4f ? 9f - (x - 2f) * (x - 2f) * 0.03f : 8f - (x - 4f) * 0.24f;

                for (float y = -top; y <= 2f; y += 2f)
                {
                    bool eye = x >= -2f && x <= 2f && y >= -5f && y <= -2f, nose = x > 20f && y < -2f && y > -4.1f;
                    ArtCells.Dot(Projectile.Center + way * x + down * y, eye ? Color.White : nose ? tones[3] : y < -top + 3f ? tones[0] : tones[1]);
                }

                if (x > 0f && x < 23f)
                {
                    ArtCells.Dot(Projectile.Center + way * x + down * (open + 3f), tones[1], 2);

                    if ((int)(x / 2f) % 3 == 0)
                    {
                        ArtCells.Dot(Projectile.Center + way * x + down * 4f, tones[0]);
                        ArtCells.Dot(Projectile.Center + way * x + down * (open + 1f), tones[0]);
                    }
                }
            }

            for (float s = 0f; s < 20f; s += 2f)
            {
                ArtCells.Dot(Projectile.Center - way * (6f + s) - down * (7f + s * 0.45f - s * s * 0.012f), s > 14f ? tones[0] : tones[1], s < 10f ? 2 : 1);
            }

            ArtCells.End(Color.White, tones[3], fade);
            return false;
        }
    }
}

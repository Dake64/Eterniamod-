using System;
using System.IO;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Mage
{
    // THE APPRENTICE WAND'S STROKE (D-077, 2026-12-24): hold and draw a line in the air with the cursor; let go,
    // and the spell runs along it -- round a corner, through a crowd, back on itself -- and on from its end.
    // A click with no line is a plain bolt at the cursor. A stroke takes the time of two casts at most and
    // is worth them.
    public class InkStroke : HeldSpell
    {
        private const int Most = 64;
        private const float Gap = 10f;              // between two points of the line
        private const float Longest = 600f;
        private const float Reach = 520f;           // the hand draws no further off
        private const float Range = 720f;           // the whole way it goes
        private const float Speed = 15f;

        private static readonly Color White = new Color(240, 250, 255);
        private static readonly Color Pale = new Color(158, 214, 255);
        private static readonly Color Blue = new Color(74, 138, 236);
        private static readonly Color Ink = new Color(44, 60, 150);

        private readonly Vector2[] line = new Vector2[Most];
        private int points;
        private float length;
        private float run;

        protected override int Lasts => 180;

        protected override bool HasElement => false;

        protected override int AtMost => ApprenticeWand.StrokeUses * Beat;

        protected override bool Holds(Item item) => item.ModItem is ApprenticeWand;

        protected override void Goes()
        {
            if (Held)
            {
                Projectile.Center = Head(30f);

                if (Mine)
                {
                    Draws();
                }

                return;
            }

            if (run == 0f)
            {
                Launches();
            }

            run += Speed;
            Vector2 last = Projectile.Center;
            Projectile.Center = At(run);
            Projectile.rotation = (Projectile.Center - last).ToRotation();

            if (run > Math.Max(length + 180f, Range) || Collision.SolidCollision(Projectile.Center - new Vector2(4f), 8, 8))
            {
                Projectile.Kill();
                return;
            }

            Lighting.AddLight(Projectile.Center, 0.2f, 0.35f, 0.6f);

            if (!Main.dedServ && Age % 3 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center, Main.rand.NextVector2Circular(0.6f, 0.6f), Main.rand.NextBool() ? Pale : Blue, 22));
            }
        }

        // The next points of the line: where the cursor has gone (its caster's client).
        private void Draws()
        {
            Vector2 to = Main.MouseWorld - Owner.MountedCenter;
            Vector2 at = Owner.MountedCenter + (to.Length() > Reach ? Vector2.Normalize(to) * Reach : to);

            if (points == 0)
            {
                line[points++] = at;
                return;
            }

            for (Vector2 last = line[points - 1]; points < Most && length < Longest && Vector2.Distance(last, at) >= Gap; last = line[points - 1])
            {
                line[points++] = last + Vector2.Normalize(at - last) * Gap;
                length += Gap;

                if (points % 4 == 0)
                {
                    SoundEngine.PlaySound(SoundID.MenuTick with { Volume = 0.25f, Pitch = 0.2f + points * 0.012f }, line[points - 1]);
                    ShotFx.Twinkle(line[points - 1], Pale, 2, 14);
                }
            }
        }

        // The way it goes is the hand, then the line: its whole length, measured where it starts.
        private void Launches()
        {
            Vector2 hand = Projectile.Center;
            length = points > 0 ? Vector2.Distance(hand, line[0]) + (points - 1) * Gap : 0f;
            start = hand;

            if (Mine)
            {
                Projectile.damage = (int)(Projectile.damage * MathHelper.Clamp(Uses, 1f, ApprenticeWand.StrokeUses) + 0.5f);
            }

            SoundEngine.PlaySound(SoundID.Item9 with { Volume = 0.6f, Pitch = 0.3f }, hand);
            ParticleBursts.Sparks(hand, Pale, 6, 3f, 14);
        }

        private Vector2 start;

        private Vector2 At(float along)
        {
            if (points == 0)
            {
                return start + Aim * along;
            }

            float first = Vector2.Distance(start, line[0]);

            if (along < first)
            {
                return Vector2.Lerp(start, line[0], along / first);
            }

            float on = (along - first) / Gap;
            int i = (int)on;

            if (i < points - 1)
            {
                return Vector2.Lerp(line[i], line[i + 1], on - i);
            }

            Vector2 end = line[points - 1];
            Vector2 before = points > 1 ? line[Math.Max(0, points - 4)] : start;
            return end + (end - before).SafeNormalize(Aim) * (along - first - (points - 1) * Gap);
        }

        public override bool? CanDamage() => Held ? false : null;

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ShotFx.Shards(target.Center, Pale, 7, 3f, 0.05f, 22);
            SoundEngine.PlaySound(SoundID.Item10 with { Volume = 0.35f, Pitch = 0.5f }, target.Center);
        }

        public override void OnKill(int timeLeft)
        {
            if (!Held)
            {
                ParticleBursts.Sparks(Projectile.Center, Pale, 8, 4f, 18);
            }
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);
            writer.Write((byte)(Held ? 0 : points));

            for (int i = 0; !Held && i < points; i++)
            {
                writer.WriteVector2(line[i]);
            }
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);
            int sent = reader.ReadByte();

            for (int i = 0; i < sent; i++)
            {
                Vector2 point = reader.ReadVector2();

                if (i < Most)
                {
                    line[i] = point;
                }
            }

            points = Math.Max(points, Math.Min(sent, Most));
        }

        public override bool PreDraw(ref Color lightColor)
        {
            ArtCells.Begin();
            float from = Held ? 0f : run;
            float first = points > 0 && !Held ? Vector2.Distance(start, line[0]) : 0f;

            // the line, what is left of it: wet ink with a light running in it
            for (int i = 0; i < points; i++)
            {
                if (first + i * Gap < from)
                {
                    continue;
                }

                Vector2 next = i < points - 1 ? line[i + 1] : line[i];

                for (int k = 0; k < 5; k++)
                {
                    Vector2 at = Vector2.Lerp(line[i], next, k / 5f);
                    int cell = i * 5 + k;
                    bool lit = (cell - Age * 2) % 26 is 0 or 1 or 2 or -24 or -25 or -1;
                    ArtCells.Dot(at, lit ? White : cell % 5 == 0 ? Pale : Blue);
                }

                // a mark across it now and then, like a ruled line's
                if (i % 5 == 2)
                {
                    Vector2 side = (next - line[i]).SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2) * 3f;
                    ArtCells.Dot(line[i] + side, Pale);
                    ArtCells.Dot(line[i] - side, Pale);
                }
            }

            ArtCells.End(Color.White, Ink, 0.95f);

            if (Held)
            {
                if (points > 0)
                {
                    ShotFx.Flare(line[points - 1], Pale, 3 + Age / 5 % 2);
                }

                return false;
            }

            // the spell: a quill of light, its tail the way it came
            Vector2 way = Projectile.rotation.ToRotationVector2();
            ArtCells.Begin();

            for (int k = 14; k >= 0; k--)
            {
                float t = k / 14f;
                Vector2 at = At(Math.Max(0f, run - k * 3.2f));
                ArtCells.Dot(at, t < 0.2f ? White : t < 0.55f ? Pale : Blue, t < 0.25f ? 3 : t < 0.7f ? 2 : 1);
            }

            ArtCells.Dot(Projectile.Center + way * 6f, White, 2);
            ArtCells.Dot(Projectile.Center + way * 9f, White);
            ArtCells.End(Color.White, Ink);
            ShotFx.Halo(Projectile.Center, Blue, 1, 0.6f);
            return false;
        }
    }
}

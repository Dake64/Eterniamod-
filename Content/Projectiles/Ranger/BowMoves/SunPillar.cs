using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.BowMoves
{
    // THE TEMPLE JUDGEMENT'S PILLARS (D-077, 2026-12-24): an arrow in the ground stands up as a pillar of the temple;
    // the right click sends one to stand in the air, where you point. Between every two of them runs a
    // beam of the sun, and it burns whoever is across it. Three at most: then they close a court.
    //
    // ai[0], ai[1] where it stands; ai[2] 1 in the air (it flies there first).
    public class SunPillar : BowSpell
    {
        private const float Tall = 58f;

        private static readonly Color[] Stone = { new Color(250, 214, 140), new Color(206, 142, 74), new Color(140, 82, 52), new Color(58, 28, 32) };
        private static readonly Color[] Sun = { new Color(255, 252, 214), new Color(255, 212, 92), new Color(250, 138, 36) };

        private int stood;

        protected override int Lasts => TempleJudgement.PillarTicks;

        protected override int Every => TempleJudgement.BeamEvery;

        protected override int Size => 16;

        private Vector2 Place => new Vector2(Projectile.ai[0], Projectile.ai[1]);

        private bool Aloft => Projectile.ai[2] == 1f;

        private bool Stands => stood > 0;

        // Where its beams meet it: its eye.
        private Vector2 Eye => Projectile.Center - new Vector2(0f, Aloft ? 0f : Tall - 12f);

        protected override void Lives()
        {
            if (!Stands)
            {
                Vector2 to = Place - Projectile.Center;

                if (Aloft && to.Length() > 24f && Age < 90)
                {
                    Projectile.velocity = to.SafeNormalize(Vector2.UnitX) * TempleJudgement.PillarSpeed;
                    Projectile.rotation = Projectile.velocity.ToRotation();
                    return;
                }

                Projectile.Center = Place;
                Projectile.velocity = Vector2.Zero;
                Stand();
            }

            stood++;
            Lighting.AddLight(Eye, 0.7f, 0.5f, 0.16f);

            if (!Main.dedServ && Beam() is Projectile other && Age % 5 == 0)
            {
                Vector2 end = ((SunPillar)other.ModProjectile).Eye;
                ParticleBursts.Motes(Vector2.Lerp(Eye, end, Main.rand.NextFloat()), Sun[1], 1, 3f, 22);
            }
        }

        private void Stand()
        {
            SoundEngine.PlaySound(SoundID.Item37 with { Volume = 0.5f, Pitch = -0.6f }, Projectile.Center);
            ParticleBursts.Ring(Eye, Sun[1], 4f, 30f, 14, 2);
            ParticleBursts.Puff(Projectile.Center, new Color(150, 110, 76), 4, 28);

            // no more than three: the oldest goes back to sand
            Projectile oldest = null;
            int count = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == Projectile.owner && p.type == Type && p.timeLeft > 16)
                {
                    count++;
                    oldest = oldest == null || p.timeLeft < oldest.timeLeft ? p : oldest;
                }
            }

            if (count > TempleJudgement.Pillars && oldest != null)
            {
                oldest.timeLeft = 16;
            }
        }

        // The pillar this one's beam goes to: the one planted before it; and the first closes with the last, if
        // they are three.
        private Projectile Beam()
        {
            if (!Stands)
            {
                return null;
            }

            Projectile before = null, last = null;
            int count = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (!p.active || p.owner != Projectile.owner || p.type != Type || p.ModProjectile is not SunPillar { Stands: true })
                {
                    continue;
                }

                count++;
                before = p.timeLeft < Projectile.timeLeft && (before == null || p.timeLeft > before.timeLeft) ? p : before;
                last = last == null || p.timeLeft > last.timeLeft ? p : last;
            }

            Projectile other = before ?? (count >= 3 && last != Projectile ? last : null);
            return other != null && Vector2.Distance(other.Center, Projectile.Center) <= TempleJudgement.BeamReach ? other : null;
        }

        public override bool? CanDamage() => Stands ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float at = 0f;
            return Beam() is Projectile other && Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Eye, ((SunPillar)other.ModProjectile).Eye, 12f, ref at);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.Knockback *= 0f;

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone) => ParticleBursts.Sparks(target.Center, Sun[1], 4, 3f, 14);

        public override void OnKill(int timeLeft)
        {
            ShotFx.Shards(Projectile.Center - new Vector2(0f, 20f), Stone[1], 10, 2.6f, 0.24f, 34, glowing: false);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float fade = Math.Min(1f, Projectile.timeLeft / 16f);

            if (!Stands)
            {
                Vector2 way = Projectile.rotation.ToRotationVector2();
                ArtCells.Begin();
                ArtCells.Strip(Projectile.Center + way * 14f, -way, 70f, 7f, (s, b) =>
                {
                    float half = s < 12f ? s * 0.55f : 6f * (1f - (s - 12f) / 58f), a = Math.Abs(b);
                    return a > half ? Color.Transparent : s < 16f ? (a < 2f ? Sun[0] : Sun[1]) : Glow(a < half * 0.4f ? Sun[0] : Sun[2], 0.9f - s / 90f);
                });
                ArtCells.End(Color.White, Color.Transparent);
                return false;
            }

            if (Beam() is Projectile other)
            {
                Vector2 to = ((SunPillar)other.ModProjectile).Eye - Eye;
                float far = Math.Max(1f, to.Length()), grown = Math.Min(1f, stood / 10f);
                ArtCells.Begin();
                ArtCells.Strip(Eye, to / far, far * grown, 6f, (s, b) =>
                {
                    float half = 3.2f + 1.4f * (float)Math.Sin(s * 0.07f - Age * 0.35f), a = Math.Abs(b);
                    return a > half ? Color.Transparent : a < 1.2f ? Glow(Sun[0], 1f) : a < 2.6f ? Glow(Sun[1], 0.8f) : Glow(Sun[2], 0.6f);
                });
                ArtCells.End(Color.White, Color.Transparent, fade);
            }

            // the stone: a stepped foot, a shaft cut with signs, the serpent's eye on top; in the air, the eye alone
            float up = Math.Min(1f, stood / 10f);
            Vector2 foot = Projectile.Center;
            ArtCells.Begin();

            if (!Aloft)
            {
                int rows = (int)(Tall * up / 2f);

                for (int r = 0; r < rows; r++)
                {
                    int half = r < 3 ? 7 - r : r > 21 ? 4 + (r - 21) / 2 : 4;

                    for (int x = -half; x <= half; x++)
                    {
                        bool sign = r > 4 && r < 20 && Math.Abs(x) < 3 && ((r / 4 + Projectile.identity) % 3 == 0 ? Math.Abs(x) == 1 : (r / 4 + Projectile.identity) % 3 == 1 ? r % 4 == 1 : x == 0 || r % 4 == 2);
                        ArtCells.Dot(foot - new Vector2(-x * 2f, r * 2f), sign ? (Age / 12 + r) % 9 < 3 ? Sun[0] : Sun[2] : r % 4 == 0 && r > 3 ? Stone[2] : x < -half / 2 ? Stone[0] : x < half / 2 + 1 ? Stone[1] : Stone[2]);
                    }
                }
            }

            if (up >= 1f)
            {
                Vector2 eye = Eye;

                for (int y = -5; y <= 5; y++)
                {
                    int half = Aloft ? 7 - Math.Abs(y) : 5 - Math.Abs(y);

                    for (int x = -half; x <= half; x++)
                    {
                        bool pupil = Math.Abs(x) == 0 && Math.Abs(y) < 3;
                        ArtCells.Dot(eye + new Vector2(x * 2f, y * 2f), pupil ? Stone[3] : Math.Abs(x) + Math.Abs(y) < 4 ? (x + y < 0 ? Sun[0] : Sun[1]) : x + y < 0 ? Stone[0] : Stone[2]);
                    }
                }
            }

            ArtCells.End(LitAt(foot, 0.45f), Stone[3], fade);
            ShotFx.Flare(Eye, Sun[1], 4 + Age / 8 % 2, 0.5f * fade);
            return false;
        }
    }
}

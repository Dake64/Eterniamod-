using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.BowMoves
{
    // THE ONE SHOT (D-077, 2026-12-24): the whole screen, side to side, opens along the way the bow pointed. Everybody on
    // the line is struck once, through any wall and half their armour. A thread of light first, then the cut
    // opens and closes, and stars fall out of it. Its velocity is only the way it points.
    public class HorizonCut : BowSpell
    {
        private static readonly Color Gold = new Color(255, 226, 140);
        private static readonly Color Amber = new Color(240, 158, 70);
        private static readonly Color[] Classes = { new Color(236, 74, 74), new Color(94, 226, 124), new Color(104, 160, 255), new Color(206, 122, 255) };

        protected override int Lasts => 34;

        protected override int Size => 20;

        private Vector2 Way => Projectile.velocity.SafeNormalize(Vector2.UnitX);

        // Both ways from the archer: the short end is the light that goes back.
        private Vector2 Start => Projectile.Center - Way * EternalHorizon.CutReach * 0.5f;

        private Vector2 End => Projectile.Center + Way * EternalHorizon.CutReach;

        private float Open => Age < 4 ? 0.12f : Age < 9 ? 0.12f + 0.88f * (Age - 4) / 5f : Math.Max(0f, Projectile.timeLeft / 25f);

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanDamage() => Age >= 4 && Age < 12 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float at = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Start, End, EternalHorizon.CutWide, ref at);
        }

        protected override void Lives()
        {
            if (Age == 4)
            {
                SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.8f, Pitch = 0.1f }, Projectile.Center);
                SoundEngine.PlaySound(SoundID.Item71 with { Volume = 0.8f, Pitch = -0.4f }, Projectile.Center);
                ShotFx.Punch(Projectile.Center, 7f, 16);

                for (int i = 0; i < 40 && !Main.dedServ; i++)
                {
                    Vector2 at = Projectile.Center + Way * Main.rand.NextFloat(-500f, 1100f);
                    ParticleSystem.Spawn(new PixelParticle(at, new Vector2(Main.rand.NextFloat(-0.6f, 0.6f), Main.rand.NextFloat(-1.4f, 1.4f)), Classes[i % 4], Main.rand.Next(26, 50)));
                }
            }

            for (int s = -400; s <= 1000; s += 200)
            {
                Lighting.AddLight(Projectile.Center + Way * s, Gold.ToVector3() * Open);
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.DefenseEffectiveness *= 0.5f;

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ShotFx.Twinkle(target.Center, Gold, 7, 20);

            for (int i = 0; i < 4; i++)
            {
                ParticleBursts.Sparks(target.Center, Classes[i], 4, 5f, 22);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float open = Open, wide = EternalHorizon.CutWide * 0.5f * open + 1f;
            Vector2 way = Way;

            // (only what the screen shows of the line)
            Vector2 middle = Main.screenPosition + new Vector2(Main.screenWidth, Main.screenHeight) * 0.5f;
            float seen = (Main.screenWidth + Main.screenHeight) * 0.6f, off = Vector2.Dot(middle - Projectile.Center, way);
            float from = Math.Max(-EternalHorizon.CutReach * 0.5f, off - seen), to = Math.Min(EternalHorizon.CutReach, off + seen);

            if (to <= from)
            {
                return false;
            }

            ArtCells.Begin();
            ArtCells.Strip(Projectile.Center + way * from, way, to - from, wide + 6f, (s, b) =>
            {
                float along = s + from, a = Math.Abs(b);
                float edge = wide * (0.82f + 0.18f * (float)Math.Sin(along * 0.045f + Age * 0.5f + (b > 0f ? 2f : 0f)));

                if (a < edge * 0.55f)
                {
                    // inside the cut there is sky, and there are stars in it
                    int cell = (int)Math.Floor(along / 14f) * 31 + (int)Math.Floor(b / 6f + 50f) * 7;
                    return a < edge * 0.16f ? Glow(Color.White, 1f) : Hash(cell) > 0.9f ? Glow(Classes[Math.Abs(cell) % 4], 1f) : Glow(Color.White, 0.72f);
                }

                return a < edge * 0.8f ? Glow(Gold, 0.95f) : a < edge ? Glow(Amber, 0.8f) : Color.Transparent;
            });
            ArtCells.End(Color.White, Color.Transparent);
            return false;
        }
    }
}

using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.GunMoves;

namespace Eternia.Content.Projectiles.Ranger.EnergyMoves
{
    // THE LASER RIFLE'S THIRD SHOT (D-077, 2026-12-25): the ray is dragged along the floor, and for a moment nothing
    // happens. Then the line it drew goes up, from one end to the other.
    //
    // Its place is the middle of the line; ai[0] which way it is drawn (1, -1). Every client finds the floor under
    // it for itself: the world is the same for all.
    public class ScorchLine : EnergyMove
    {
        private const int Steps = 16;
        private const int DrawTicks = 9;
        private const int RunTicks = 12;
        private const float Tall = 74f;

        private static readonly Color White = new Color(255, 246, 224);
        private static readonly Color Gold = new Color(255, 192, 96);
        private static readonly Color Red = new Color(244, 58, 44);
        private static readonly Color Dark = new Color(112, 16, 34);

        private readonly Vector2[] line = new Vector2[Steps + 1];

        protected override int Lasts => LaserRifle.LineDelay + RunTicks + 22;

        protected override int MostFoes => 8;

        private int Way => Projectile.ai[0] < 0f ? -1 : 1;

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanDamage() => Age > LaserRifle.LineDelay && Age < LaserRifle.LineDelay + RunTicks + 6 ? null : false;

        // How long ago the line went up here (below 0: not yet).
        private float Since(int step) => Age - LaserRifle.LineDelay - step * RunTicks / (float)Steps;

        protected override void Begins()
        {
            float near = Projectile.Center.Y;

            for (int i = 0; i <= Steps; i++)
            {
                float x = Projectile.Center.X + Way * LaserRifle.LineLength * (i / (float)Steps - 0.5f);
                near = Guardian.ShieldGround.Floor(x, near, 3, 9) ?? near;
                line[i] = new Vector2(x, near);
            }

            SoundEngine.PlaySound(SoundID.Item33 with { Volume = 0.5f, Pitch = 0.3f }, Projectile.Center);
        }

        protected override void Lives()
        {
            int drawn = Math.Min(Steps, Age * Steps / DrawTicks);
            Lighting.AddLight(line[drawn], 0.9f, 0.25f, 0.2f);

            if (!Main.dedServ && Age <= DrawTicks)
            {
                ShotFx.Cone(line[drawn], new Vector2(-Way, -1.4f), Gold, 2, 4f, 0.5f, 14);
            }

            for (int i = 0; i <= Steps; i += 2)
            {
                float since = Since(i);

                if (since >= 0f && since < 1f)
                {
                    ParticleBursts.Sparks(line[i], Gold, 2, 6f, 20);
                    ShotFx.Shards(line[i], Red, 2, 5f, 0.25f, 30);
                }

                if (since >= 0f && since < 14f)
                {
                    Lighting.AddLight(line[i] - new Vector2(0f, 30f), 1f, 0.45f, 0.2f);
                }
            }

            if (Age == LaserRifle.LineDelay)
            {
                SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.6f, Pitch = 0.1f }, Projectile.Center);
                ShotFx.Punch(Projectile.Center, 2f, 10);
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            for (int i = 0; i <= Steps; i++)
            {
                float since = Since(i);

                if (since >= 0f && since < 6f && targetHitbox.Intersects(new Rectangle((int)line[i].X - 12, (int)(line[i].Y - Tall), 24, (int)Tall + 6)))
                {
                    return true;
                }
            }

            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // the ray, while it draws; the line, white-hot and then a glow that waits
            int drawn = Math.Min(Steps, Age * Steps / DrawTicks);

            if (Age <= DrawTicks)
            {
                Vector2 from = Muzzle((line[drawn] - Shoulder).SafeNormalize(Vector2.UnitX)), way = line[drawn] - from;
                float long1 = way.Length();
                ArtCells.Begin();
                ArtCells.Strip(from, way / Math.Max(1f, long1), long1, 3.4f, (s, b) => Math.Abs(b) < 1.4f ? White : Glow(Red, 0.9f));
                ArtCells.End(Color.White, Color.Transparent);
                ShotFx.Flare(line[drawn], Gold, 6, 0.9f);
            }

            if (Age < LaserRifle.LineDelay + RunTicks)
            {
                bool about = Age > LaserRifle.LineDelay - 8;
                ArtCells.Begin();

                for (int i = 1; i <= drawn; i++)
                {
                    if (Since(i) < 0f)
                    {
                        float hot = 1f - Math.Min(1f, (Age - i * DrawTicks / (float)Steps) / 12f);
                        ArtCells.Line(line[i - 1], line[i], about || hot > 0.5f ? White : hot > 0f ? Gold : Red, about ? 2 : 1);
                    }
                }

                ArtCells.End(Color.White, Dark);
            }

            // the wall of fire it becomes, a tongue at a time
            if (Age >= LaserRifle.LineDelay)
            {
                float wide = LaserRifle.LineLength / 2f + 14f, step = LaserRifle.LineLength / Steps;
                float foot = line[Steps / 2].Y;
                SpellArt.Fill(new Vector2(Projectile.Center.X, foot - Tall / 2f), wide, Tall / 2f + 40f, (dx, dy) =>
                {
                    float along = (dx * Way + LaserRifle.LineLength / 2f) / step;
                    int i = (int)Math.Round(along);

                    if (i < 0 || i > Steps)
                    {
                        return Color.Transparent;
                    }

                    float since = Since(i), t = since / 20f;

                    if (t < 0f || t > 1f)
                    {
                        return Color.Transparent;
                    }

                    float up = line[i].Y - (foot - Tall / 2f + dy);
                    float lick = 0.72f + 0.28f * (float)Math.Sin(dx * 0.23f + Projectile.identity + since * 0.3f) * (float)Math.Sin(dx * 0.09f);
                    float top = Tall * lick * (1f - (float)Math.Pow(1f - Math.Min(1f, t * 2.4f), 2));
                    float bottom = Tall * Math.Max(0f, t - 0.45f) * 1.7f;

                    if (up < bottom - 2f || up > top)
                    {
                        return Color.Transparent;
                    }

                    float deep = up / Math.Max(1f, top) + t * 0.9f;
                    return deep < 0.42f ? White : deep < 0.8f ? Gold : deep < 1.2f ? Red : Dark;
                });
            }

            return false;
        }
    }
}

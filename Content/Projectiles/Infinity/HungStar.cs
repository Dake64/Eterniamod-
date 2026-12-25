using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Infinity
{
    // THE STARLIT WAND'S STARS (D-077, 2026-12-24): each flies to where the cursor was, through whoever is in its
    // way, and stays there. A line of light joins it to the one before, and cuts who crosses it. The fifth
    // closes the figure: the whole of it flares, sides and inside, and the sky is empty again.
    //
    // ai[0]: its number. ai[1]: over 0, the ticks it still flies; 0 hung; -1 flaring, the one that strikes for
    // the figure; -2 flaring with it. ai[2]: the star before it (identity plus one).
    public class HungStar : InfinitySpell
    {
        private const int FlareTicks = 26;

        protected override int Lasts => StarlitWand.StarTicks;

        protected override int Every => State > 0f || State < 0f ? -1 : StarlitWand.LineEvery;

        protected override int Size => 16;

        protected override int MostFoes => State > 0f ? 3 : 0;

        public override bool Steered => true;

        private int Flared => (int)Projectile.localAI[1];

        private static readonly List<Projectile> sky = new();
        private static readonly List<Vector2> figure = new();

        // A player's stars not yet flared, in their order.
        public static List<Projectile> Of(Player player) => Gather(player.whoAmI, p => p.ai[1] >= 0f);

        private static List<Projectile> Gather(int owner, Predicate<Projectile> which)
        {
            sky.Clear();
            int type = ModContent.ProjectileType<HungStar>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == owner && p.type == type && which(p))
                {
                    sky.Add(p);
                }
            }

            sky.Sort((a, b) => a.ai[0].CompareTo(b.ai[0]));
            return sky;
        }

        // The star before this one, if it still stands and there is a line between them.
        private Projectile Before()
        {
            if (Projectile.ai[2] <= 0f)
            {
                return null;
            }

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == Projectile.owner && p.type == Type && p.identity == (int)Projectile.ai[2] - 1)
                {
                    return p.ai[1] <= 0f && Joined(p.Center, Projectile.Center) ? p : null;
                }
            }

            return null;
        }

        private static bool Joined(Vector2 a, Vector2 b)
        {
            float apart = Vector2.Distance(a, b);
            return apart >= StarlitWand.LineLeast && apart <= StarlitWand.LineReach;
        }

        // The corners of the figure that is flaring, in order.
        private List<Vector2> Figure()
        {
            figure.Clear();

            foreach (Projectile p in Gather(Projectile.owner, p => p.ai[1] < 0f))
            {
                figure.Add(p.Center);
            }

            return figure;
        }

        private static bool Closed(List<Vector2> corners)
        {
            int sides = 0;

            for (int i = 0; i < corners.Count; i++)
            {
                sides += Vector2.Distance(corners[i], corners[(i + 1) % corners.Count]) >= StarlitWand.LineLeast ? 1 : 0;
            }

            return sides >= 3;
        }

        protected override void Lives()
        {
            Projectile.localNPCHitCooldown = Every;
            Lighting.AddLight(Projectile.Center, new Vector3(0.7f, 0.56f, 0.26f) * (State < 0f ? 1.5f : 0.8f));

            if (State > 0f)
            {
                State--;

                if (!Main.dedServ && Age % 2 == 0)
                {
                    ParticleSystem.Spawn(new PixelParticle(Projectile.Center, -Projectile.velocity * 0.05f, Main.rand.NextBool(3) ? PureMana.Blue[1] : PureMana.Gold[1], 20));
                }

                // (a wall in its way: it hangs there)
                if (State <= 0f || Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height))
                {
                    Hangs();
                }

                return;
            }

            Projectile.velocity = Vector2.Zero;

            if (State < 0f)
            {
                if (Projectile.localAI[1]++ == 0f)
                {
                    Anew();
                    Projectile.timeLeft = FlareTicks;
                    ShotFx.Twinkle(Projectile.Center, PureMana.Gold[0], 9, 22);

                    if (State == -1f && Closed(Figure()))
                    {
                        SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.5f, Pitch = 0.5f }, Projectile.Center);
                        ShotFx.Punch(Projectile.Center, 1.6f, 8);
                    }
                }
            }
        }

        private void Hangs()
        {
            State = 0f;
            Projectile.velocity = Vector2.Zero;
            Anew();
            SoundEngine.PlaySound(SoundID.Item9 with { Volume = 0.35f, Pitch = -0.2f + 0.14f * Projectile.ai[0] }, Projectile.Center);
            ShotFx.Twinkle(Projectile.Center, PureMana.Gold[1], 5, 16);

            if (!Mine)
            {
                return;
            }

            // the caster's client closes the figure
            List<Projectile> all = Of(Owner);

            if (all.Count >= StarlitWand.MostStars)
            {
                foreach (Projectile p in all)
                {
                    p.ai[1] = p == Projectile ? -1f : -2f;
                    p.netUpdate = true;
                }
            }

            Projectile.netUpdate = true;
        }

        public override bool? CanDamage() => State > 0f || State == 0f || State == -1f && Flared is > 0 and < 6 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (State > 0f)
            {
                return null;
            }

            float at = 0f;

            if (State == 0f)
            {
                Projectile before = Before();
                return before != null && Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), before.Center, Projectile.Center, 8f, ref at);
            }

            List<Vector2> corners = Figure();

            if (!Closed(corners))
            {
                return false;
            }

            bool inside = false;
            Vector2 middle = targetHitbox.Center.ToVector2();

            for (int i = 0, j = corners.Count - 1; i < corners.Count; j = i++)
            {
                Vector2 a = corners[i], b = corners[j];

                if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), a, b, 20f, ref at))
                {
                    return true;
                }

                if (a.Y > middle.Y != b.Y > middle.Y && middle.X < (b.X - a.X) * (middle.Y - a.Y) / (b.Y - a.Y) + a.X)
                {
                    inside = !inside;
                }
            }

            return inside;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (State <= 0f)
            {
                modifiers.SourceDamage *= State < 0f ? StarlitWand.FlareShare : StarlitWand.LineShare;
                modifiers.Knockback *= State < 0f ? 1f : 0.2f;
                modifiers.HitDirectionOverride = target.Center.X < Owner.Center.X ? -1 : 1;
            }
        }

        // STAR TITHE: a kill pays, whatever part of the sky made it.
        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ParticleBursts.Sparks(target.Center, PureMana.Gold[1], 4, 3f, 14);

            if (!Mine || !PureMana.Killed(target))
            {
                return;
            }

            PureMana.GiveBack(Owner, ManaBolt.StarTitheMana, ManaBolt.StarTitheOverflow);
            Vector2 home = (Owner.Center - target.Center).SafeNormalize(Vector2.UnitY);

            for (int i = 0; i < 7; i++)
            {
                ParticleSystem.Spawn(new PixelParticle(target.Center + Main.rand.NextVector2Circular(8f, 8f), home.RotatedByRandom(0.35f) * Main.rand.NextFloat(5f, 9f), PureMana.Gold[1], 26));
            }
        }

        public override void OnKill(int timeLeft)
        {
            if (State == 0f)
            {
                ShotFx.Twinkle(Projectile.Center, PureMana.Gold[2], 3, 14);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float beat = 0.86f + 0.14f * (float)Math.Sin(Age * 0.15f + Projectile.ai[0]);

            if (State > 0f)
            {
                ShotFx.Halo(Projectile.Center, PureMana.Gold[2], 1, 0.5f);
                Point5(Projectile.Center, 11f, Age * 0.35f, 1f);
                return false;
            }

            if (State == -1f)
            {
                Flares();
            }

            Projectile before = State == 0f ? Before() : null;

            if (before != null)
            {
                Ray(before.Center, Projectile.Center, 0.62f, 1.1f);
            }

            float t = Flared / (float)FlareTicks, fade = State < 0f ? 1f - t : MathHelper.Clamp(Projectile.timeLeft / 20f, 0f, 1f);
            ShotFx.Halo(Projectile.Center, PureMana.Gold[2], State < 0f ? 2 : 1, 0.42f * fade);
            Point5(Projectile.Center, (State < 0f ? 13f + 6f * (1f - t) : 10f) * beat, 0f, fade);
            return false;
        }

        // The whole figure, white hot, and what is inside it alight.
        private void Flares()
        {
            List<Vector2> corners = Figure();

            if (!Closed(corners))
            {
                return;
            }

            float t = Flared / (float)FlareTicks, fade = (1f - t) * (1f - t);
            Vector2 low = corners[0], high = corners[0];

            foreach (Vector2 c in corners)
            {
                low = Vector2.Min(low, c);
                high = Vector2.Max(high, c);
            }

            var points = corners.ToArray();
            Color inside = Veil(PureMana.Gold[1], 0.34f), grain = Veil(PureMana.Gold[0], 0.5f);
            Mage.SpellArt.Fill((low + high) / 2f, (high.X - low.X) / 2f, (high.Y - low.Y) / 2f, (dx, dy) =>
            {
                float x = dx + (low.X + high.X) / 2f, y = dy + (low.Y + high.Y) / 2f;
                bool within = false;

                for (int i = 0, j = points.Length - 1; i < points.Length; j = i++)
                {
                    if (points[i].Y > y != points[j].Y > y && x < (points[j].X - points[i].X) * (y - points[i].Y) / (points[j].Y - points[i].Y) + points[i].X)
                    {
                        within = !within;
                    }
                }

                return !within ? Color.Transparent : (x + y * 2f + Flared * 6f) % 46f is > -3f and < 3f ? grain : inside;
            }, fade);

            for (int i = 0; i < points.Length; i++)
            {
                Ray(points[i], points[(i + 1) % points.Length], 1f - t, 2.4f * (1f - t) + 0.8f);
            }
        }

        // A line of light with a glint that runs along it.
        private void Ray(Vector2 from, Vector2 to, float strength, float half)
        {
            Vector2 way = to - from;
            float length = way.Length();

            if (length < 4f)
            {
                return;
            }

            float glint = Age * 5f % (length + 60f);
            ArtCells.Begin();
            ArtCells.Strip(from, way / length, length, half + 1.4f, (s, b) =>
                Math.Abs(b) > half + 0.9f ? Color.Transparent
                : Math.Abs(s - glint) < 9f || half > 1.6f && Math.Abs(b) < half * 0.5f ? PureMana.Gold[0]
                : Math.Abs(b) < half ? PureMana.Gold[1] : Veil(PureMana.Gold[2], 0.7f));
            ArtCells.End(Color.White, Color.Transparent, strength);
        }

        // A star of five points, a cell of white at its heart.
        private static void Point5(Vector2 at, float radius, float turn, float opacity)
        {
            ArtCells.Begin();
            Mage.SpellArt.Cells(at, radius, radius, (dx, dy) =>
            {
                float angle = (float)Math.Atan2(dy, dx) - turn + MathHelper.PiOver2, fifth = MathHelper.TwoPi / 5f;
                float a = Math.Abs(((angle % fifth) + fifth) % fifth - fifth / 2f) / (fifth / 2f);      // 1 at a point, 0 between two
                float edge = radius * (0.42f + 0.58f * a * a), away = (float)Math.Sqrt(dx * dx + dy * dy);
                return away > edge ? Color.Transparent : away < radius * 0.3f ? PureMana.Gold[0] : away < edge * 0.72f ? PureMana.Gold[1] : PureMana.Gold[2];
            });
            ArtCells.End(Color.White, PureMana.Gold[3], opacity);
        }
    }
}

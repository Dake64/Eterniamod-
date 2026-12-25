using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Summoner.WhipMoves
{
    // A CREATURE OF YOURS JUMPS AT A FOE BECAUSE YOUR WHIP TOLD IT TO (D-077, 2026-12-25). For a moment the whip moves it
    // and not its own head: from where it was to the foe, by the road its order says, and the blow lands with it.
    // Every client moves its own copy the same way.
    //   Cord    (Revenite Lash)   straight along a chain of soul light that joins the two;
    //   Pounce  (Beast Whip)      a low leap;
    //   Dive    (Beastcaller, up) high up, and down on its head, with a thud round it;
    //   Charge  (Beastcaller, on) flat along the ground, through the foe and out the other side;
    //   Howl    (Alpha's Lash)    the whole pack, one after another, red-eyed.
    // ai[0]: the foe plus one. ai[1]: the creature's identity. ai[2]: the order, plus ten times the ticks it waits.
    public class CreatureLeap : WhipSpell
    {
        public const int Cord = 0;
        public const int Pounce = 1;
        public const int Dive = 2;
        public const int Charge = 3;
        public const int Howl = 4;

        private const float DiveReach = 52f;

        private Vector2 from;
        private bool landed;

        protected override int Lasts => 90;
        protected override int Size => 20;
        protected override int MostFoes => Order == Dive ? 3 : Order == Charge ? 4 : 1;

        private int Order => (int)Projectile.ai[2] % 10;
        private int Waits => (int)Projectile.ai[2] / 10;
        private int Flight => Order switch { Dive => 22, Charge => 16, Cord => 10, _ => 13 };

        private Color Tone => Order switch
        {
            Cord => new Color(120, 255, 170),
            Dive => new Color(255, 214, 110),
            Charge => new Color(190, 236, 120),
            Howl => new Color(255, 120, 70),
            _ => new Color(255, 220, 160),
        };

        public override bool ShouldUpdatePosition() => false;

        // It strikes as it gets there; charging, all the way.
        public override bool? CanDamage()
        {
            int t = Age - 1 - Waits;
            bool strikes = Order == Charge ? t > 2 && t <= Flight + 1 : t >= Flight && t <= Flight + 1;
            return strikes ? base.CanDamage() : false;
        }

        protected override void Lives()
        {
            Projectile creature = WhipPack.Of(Projectile.owner, Projectile.ai[1]);
            NPC foe = FoeOf(Projectile.ai[0]);

            if (creature == null || foe == null && !landed)
            {
                Projectile.Kill();
                return;
            }

            int t = Age - 1 - Waits;

            if (t < 0)
            {
                Projectile.Center = creature.Center;
                return;
            }

            if (t == 0)
            {
                from = creature.Center;
                Leaves(creature);
            }

            if (t > Flight + 1 || foe == null)
            {
                creature.velocity = Order == Charge ? creature.velocity : (from - Projectile.Center).SafeNormalize(-Vector2.UnitY) * 5f + new Vector2(0f, -3f);
                Projectile.Kill();
                return;
            }

            float k = MathHelper.Clamp(t / (float)Flight, 0f, 1f);
            Vector2 to = foe.Center;

            if (Order == Charge)
            {
                // on past it, as far again as half the way
                to += (foe.Center - from).SafeNormalize(Vector2.UnitX) * (foe.width * 0.5f + 70f);
            }

            float eased = Order switch { Dive => k * k * k * 0.85f + k * 0.15f, Charge => k * (2f - k), _ => k * k * 0.6f + k * 0.4f };
            float high = Order switch { Dive => 150f, Pounce => 46f, Howl => 34f, _ => 0f };
            Vector2 at = Vector2.Lerp(from, to, eased) - new Vector2(0f, high * 4f * k * (1f - k) * (Order == Dive ? 1f - k * 0.3f : 1f));
            Vector2 way = at - creature.Center;

            creature.Center = at;
            creature.velocity = way.LengthSquared() > 1f ? Vector2.Normalize(way) * Math.Min(way.Length(), 6f) * 0.4f : creature.velocity * 0.5f;
            Projectile.Center = at;

            if (t >= Flight && !landed)
            {
                landed = true;
                Lands(way);
            }

            if (!Main.dedServ)
            {
                Trail(creature, way);
                Lighting.AddLight(at, Tone.ToVector3() * 0.35f);
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, Order == Dive ? DiveReach : 24f);

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) =>
            modifiers.HitDirectionOverride = target.Center.X < from.X ? -1 : 1;

        private void Leaves(Projectile creature)
        {
            if (Main.dedServ)
            {
                return;
            }

            SoundEngine.PlaySound((Order == Cord ? SoundID.Item8 with { Pitch = 0.5f, Volume = 0.45f } : SoundID.Item1 with { Pitch = -0.2f, Volume = 0.6f }) with { MaxInstances = 4 }, creature.Center);
            ParticleBursts.Puff(creature.Bottom, Order == Cord ? new Color(70, 150, 100) : new Color(170, 150, 120), 3, 22);
        }

        private void Lands(Vector2 way)
        {
            if (Main.dedServ)
            {
                return;
            }

            Vector2 at = Projectile.Center;
            ParticleBursts.Flash(at, Tone, 1, 3, 8);
            ShotFx.Cone(at, way.SafeNormalize(Vector2.UnitY), Tone, 5, 5f, 0.6f, 14);

            if (Order == Dive)
            {
                ParticleBursts.Ring(at, Tone, 8f, DiveReach, 14, 2);
                SoundEngine.PlaySound(SoundID.Item14 with { Pitch = 0.4f, Volume = 0.35f, MaxInstances = 3 }, at);
            }
        }

        private void Trail(Projectile creature, Vector2 way)
        {
            if (way.LengthSquared() < 9f)
            {
                return;
            }

            Vector2 side = new Vector2(-way.Y, way.X).SafeNormalize(Vector2.UnitY);

            for (int i = 0; i < 2; i++)
            {
                Vector2 at = creature.Center - way * Main.rand.NextFloat() + side * Main.rand.NextFloat(-8f, 8f);
                ParticleSystem.Spawn(new PixelParticle(at, way * 0.04f, i == 0 ? Tone : Color.Lerp(Tone, Color.White, 0.5f), 14));
            }
        }

        // The road it follows: a chain of light, for the Revenite Lash; three strokes of speed for the rest.
        public override bool PreDraw(ref Color lightColor)
        {
            int t = Age - 1 - Waits;

            if (t < 1)
            {
                return false;
            }

            NPC foe = FoeOf(Projectile.ai[0]);
            ArtCells.Begin();

            if (Order == Cord && foe != null)
            {
                Links(from, foe.Center, MathHelper.Clamp(1.6f - t / (float)Flight, 0f, 1f));
            }
            else
            {
                Vector2 way = Projectile.Center - from;

                if (way.LengthSquared() > 400f)
                {
                    Vector2 along = Vector2.Normalize(way), side = new Vector2(-along.Y, along.X);

                    for (int i = -1; i <= 1; i++)
                    {
                        Vector2 at = Projectile.Center + side * i * 9f - along * (12f + Math.Abs(i) * 8f);
                        ArtCells.Line(at, at - along * Math.Min(way.Length() * 0.4f, 46f), Glow(Tone, i == 0 ? 0.8f : 0.5f), i == 0 ? 2 : 1);
                    }
                }
            }

            ArtCells.End(Color.White, Color.Transparent);
            return false;
        }

        // Links of soul light, every other one seen from its edge, running toward the foe.
        private void Links(Vector2 a, Vector2 b, float strength)
        {
            float length = Vector2.Distance(a, b);

            if (length < 8f || strength <= 0f)
            {
                return;
            }

            Vector2 along = (b - a) / length, side = new Vector2(-along.Y, along.X);
            int links = (int)(length / 10f);

            for (int i = 0; i < links; i++)
            {
                Vector2 at = a + along * (i * 10f + Age * 3f % 10f) + side * (float)Math.Sin(i * 0.7f + Age * 0.5f) * 2f;
                Color link = Glow(i % 5 == 0 ? new Color(255, 120, 120) : Tone, strength);

                if (i % 2 == 0)
                {
                    ArtCells.Line(at + side * 2f, at + side * 2f + along * 8f, link);
                    ArtCells.Line(at - side * 2f, at - side * 2f + along * 8f, link);
                }
                else
                {
                    ArtCells.Line(at, at + along * 8f, Glow(Color.White, strength));
                }
            }
        }
    }
}

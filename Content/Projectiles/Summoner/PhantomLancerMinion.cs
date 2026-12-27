using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Particles;
using Eternia.Content.Players;

namespace Eternia.Content.Projectiles.Summoner
{
    // Sentinel fused with golem and bound to a spectre (D-052, step 5: the seventh legionnaire,
    // after Plantera). LANCE: it waits farther out and its lunge is a long, fast charge that runs
    // the whole line -- every foe in its path is struck once. The first legionnaire that fights a
    // crowd; on one foe it is one lunge like any other (SummonDpsSourceSmokeTest).
    // THE CAVALRY (D-077, 2026-12-25; the charge of the Rohirrim): half of them wait in line on each side of the foe and
    // charge at the same step, through it and past each other, to the other side. Mark a foe (your whip does it, or a
    // right click) and wherever they are they lower their lances and charge it at once, all of them, twice as hard
    // (PhantomReliquary.CallShare).
    public class PhantomLancerMinion : LegionMinion
    {
        public const int AttackTicks = 30;

        private const int Trail = 7;

        public static readonly Color Pale = new Color(240, 255, 252);
        public static readonly Color Mist = new Color(140, 236, 226);
        public static readonly Color Deep = new Color(48, 104, 150);

        private int side;
        private bool called;
        private float lance = -0.6f;

        public override int AttackInterval => AttackTicks;
        protected override Vector2 Bulk => new Vector2(72f, 56f);
        public override float HoverDistance => 190f;
        public override float LungeSpeed => 24f;
        public override int LungeTicks => 18;
        public override float MoveSpeed => 12f;
        public override float Inertia => 10f;

        protected override float OwnLight => 0.6f;

        // A rider with a restless horse: it trots from one side to the other, and rears up where it stops.
        protected override SummonHabit Habit => Manner;
        private static readonly SummonHabit Manner = new() { OnFoot = true, Far = 240f, High = 8f, Pace = 3.2f, Loose = 16f, Least = 40, Most = 130 };
        private const int RearTicks = 40;
        private float Rears => (float)Math.Sin(MathHelper.Pi * Through(RearTicks));
        private bool Trots => Errand.Count > 0 && !Errand.Stays && !Lunging;

        protected override Vector2 Shift => new Vector2(0f, Trots ? -5f * Math.Abs((float)Math.Sin(Projectile.Center.X * 0.05f)) : -7f * Rears);

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileID.Sets.TrailCacheLength[Type] = Trail;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 34;
            Projectile.height = 30;
        }

        protected override void Fight(Player player, NPC target)
        {
            if (Legion.Charging && !called)
            {
                called = true;
                Anew();
                Charge(target, 1.3f);

                if (!Main.dedServ && Rank == 0)
                {
                    SoundEngine.PlaySound(SoundID.Roar with { Pitch = 0.7f, Volume = 0.35f }, Projectile.Center);
                }

                return;
            }

            if (Lunging)
            {
                return;
            }

            called = false;

            if (side == 0)
            {
                side = Rank % 2 == 0 ? -1 : 1;
            }

            int line = Math.Max(1, (Ranks + 1) / 2);
            float lane = (Rank / 2 - (line - 1) / 2f) * Math.Min(34f, 200f / line);
            Vector2 post = target.Center + new Vector2(side * (HoverDistance + target.width / 2f), lane);
            Glide(post + target.velocity, MoveSpeed * 1.9f, 0.34f);
            Face = -side;

            if (Ready && Beat() && Vector2.DistanceSquared(Projectile.Center, post) < 110f * 110f)
            {
                Charge(target, 1f);

                if (!Main.dedServ && Rank == 0)
                {
                    SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.3f, Volume = 0.5f }, Projectile.Center);
                }
            }
        }

        // Through where the foe will be, and as far again on the other side.
        private void Charge(NPC target, float quicker)
        {
            float speed = LungeSpeed * quicker, far = Vector2.Distance(Projectile.Center, target.Center);
            Vector2 aim = target.Center + target.velocity * MathHelper.Clamp(far / speed, 0f, 20f);
            Projectile.velocity = (aim - Projectile.Center).SafeNormalize(Vector2.UnitX) * speed;
            side = Projectile.velocity.X < 0f ? -1 : 1;
            Strike(Math.Max(LungeTicks, Math.Min(38, (int)((far + 150f) / speed))));
        }

        protected override void Rest(Player player)
        {
            side = 0;
            called = false;
            base.Rest(player);
        }

        protected override float Lean => Lunging ? MathHelper.WrapAngle(Projectile.velocity.ToRotation() - (Projectile.velocity.X < 0f ? MathHelper.Pi : 0f)) * 0.6f
            : Projectile.velocity.X * 0.01f - Projectile.spriteDirection * 0.42f * Rears + (Trots ? 0.05f * (float)Math.Sin(Projectile.Center.X * 0.05f) : 0f);

        protected override void LegionAI(NPC target)
        {
            // up while it waits, down as it charges
            lance = MathHelper.Lerp(lance, Lunging ? 0.04f : target != null ? -0.5f : -1.1f, Lunging ? 0.5f : 0.16f);
            Lighting.AddLight(Projectile.Center, Mist.ToVector3() * 0.35f);

            // hooves of mist
            if (!Main.dedServ && Lunging && Main.rand.NextBool(2))
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Bottom + new Vector2(Main.rand.NextFloat(-14f, 14f), 4f), -Projectile.velocity * 0.06f, Main.rand.NextBool() ? Mist : Pale, 20));
            }
        }

        // The ones it was a moment ago ride behind it.
        protected override void Behind(Color light)
        {
            if (!Lunging)
            {
                return;
            }

            for (int i = Trail - 1; i > 0; i -= 2)
            {
                if (Projectile.oldPos[i] != Vector2.Zero)
                {
                    Sheet(Projectile.oldPos[i] + Projectile.Size / 2f, light * (0.34f - 0.045f * i), (Projectile.frame + i) % Frames);
                }
            }
        }

        // The lance, couched under its arm, and the wind it splits.
        protected override void Before(Color light)
        {
            int way = Projectile.spriteDirection;
            float turn = Projectile.rotation + way * lance;
            Vector2 along = new Vector2(way, 0f).RotatedBy(turn), across = new Vector2(-along.Y, along.X);
            Vector2 hand = Projectile.Center + new Vector2(way * 2f, -6f).RotatedBy(Projectile.rotation) * Projectile.scale;
            const float back = 18f, ahead = 52f;

            ArtCells.Begin();

            for (float s = -back; s <= ahead; s += 2f)
            {
                float wide = s < -2f ? 1.2f : s < 6f ? 5f - Math.Abs(s - 2f) * 0.7f : 3.4f * (1f - (s - 6f) / (ahead - 4f));
                ArtCells.Line(hand + along * s - across * wide, hand + along * s + across * wide, s >= -2f && s < 6f ? Mist : Pale);
                ArtCells.Dot(hand + along * s + across * Math.Max(0f, wide - 1f) * (across.Y > 0f ? 1f : -1f), s < 6f ? Deep : Mist);
            }

            ArtCells.End(light, new Color(28, 50, 88));

            if (!Lunging)
            {
                return;
            }

            Vector2 tip = hand + along * ahead;
            float strong = called ? 1f : 0.6f;
            ArtCells.Begin();

            for (int half = -1; half <= 1; half += 2)
            {
                for (float s = 0f; s < 44f; s += 2f)
                {
                    ArtCells.Dot(tip - along * s + across * half * (3f + (float)Math.Sqrt(s) * 2.3f), (s < 14f ? Pale : Mist) with { A = 0 } * (strong * (1f - s / 46f)), called ? 2 : 1);
                }
            }

            ArtCells.End(Color.White, Color.Transparent);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);

            if (called)
            {
                modifiers.SourceDamage *= PhantomReliquary.CallShare;
            }
        }
    }
}

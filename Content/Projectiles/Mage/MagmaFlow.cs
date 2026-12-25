using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Guardian;

namespace Eternia.Content.Projectiles.Mage
{
    // LAVA ON THE GROUND (D-077): it runs both ways from where it fell, further on the side it was going, down
    // every step and over none higher than a tile; it glows, bubbles, grows a crust and dies. Whoever stands
    // in it burns -- in one pool or in three, the same.
    public class MagmaFlow : StaffSpell
    {
        private const float Step = 8f;
        private const int Most = 40;
        private const int Grows = 34;

        private static readonly Color Hot = new Color(255, 240, 160);
        private static readonly Color Gold = new Color(255, 180, 60);
        private static readonly Color Red = new Color(228, 78, 28);
        private static readonly Color Dark = new Color(120, 32, 26);
        private static readonly Color Crust = new Color(58, 34, 38);

        // the floor under it, a step apart, from its middle outward: ahead and behind
        private readonly float[] ahead = new float[Most];
        private readonly float[] behind = new float[Most];
        private int far, near;

        protected override int Lasts => Awakened ? MagmaTome.AwakenedFlowTicks : MagmaTome.FlowTicks;

        protected override bool HasElement => false;

        private int Way => State < 0f ? -1 : 1;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.timeLeft = MagmaTome.AwakenedFlowTicks;
            Projectile.usesLocalNPCImmunity = false;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = MagmaTome.FlowEvery;
        }

        protected override void Begins()
        {
            Projectile.timeLeft = Lasts;
            Projectile.velocity = Vector2.Zero;

            // (only so many at once: the first ones cool)
            int pools = 0;
            Projectile oldest = null;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == Projectile.owner && p.type == Type && p.timeLeft > 40)
                {
                    pools++;
                    oldest = oldest == null || p.timeLeft < oldest.timeLeft ? p : oldest;
                }
            }

            if (pools > MagmaTome.MostPools)
            {
                oldest.timeLeft = 40;
            }

            float? floor = ShieldGround.Floor(Projectile.Center.X, Projectile.Center.Y, 2, 10);

            if (floor == null)
            {
                return;
            }

            float reach = MagmaTome.FlowReach * (Awakened ? 2f : 1f);
            far = Runs(ahead, Way, floor.Value, reach);
            near = Runs(behind, -Way, floor.Value, reach * 0.45f);
        }

        // How far it gets one way: every pixel down carries it further.
        private int Runs(float[] into, int way, float floor, float reach)
        {
            int count = 0;

            for (float gone = 0f; count < Most && gone < reach; count++)
            {
                into[count] = floor;
                float? next = ShieldGround.Floor(Projectile.Center.X + way * (count + 1) * Step, floor, 1, 12);

                if (next == null || next < floor - 17f)
                {
                    return count + 1;
                }

                gone += next > floor + 2f ? -0.6f * Math.Min(next.Value - floor, 48f) : Step;
                floor = next.Value;
            }

            return count;
        }

        private float Shown => MathHelper.Clamp(Age / (float)Grows, 0f, 1f);

        private float Life => MathHelper.Clamp(Projectile.timeLeft / 70f, 0f, 1f);

        protected override void Lives()
        {
            float open = 1f - (float)Math.Pow(1f - Shown, 2);

            for (int i = 0; i < far * open; i += 3)
            {
                Lighting.AddLight(new Vector2(Projectile.Center.X + Way * i * Step, ahead[i] - 6f), 0.7f * Life, 0.28f * Life, 0.06f * Life);
            }

            if (Main.dedServ || Age % 4 != 0 || Life < 0.5f || far == 0)
            {
                return;
            }

            int at = Main.rand.Next(Math.Max(1, (int)(far * open)));
            Vector2 top = new Vector2(Projectile.Center.X + Way * at * Step, ahead[at] - 6f);
            ParticleSystem.Spawn(new PixelParticle(top, new Vector2(Main.rand.NextFloat(-0.6f, 0.6f), Main.rand.NextFloat(-2.2f, -0.8f)), Main.rand.NextBool() ? Gold : Red, 26, Main.rand.NextBool(3) ? 2 : 1) { Gravity = 0.09f });

            if (Age % 40 == 0)
            {
                SoundEngine.PlaySound(SoundID.LiquidsHoneyLava with { Volume = 0.25f, MaxInstances = 2 }, Projectile.Center);
            }
        }

        public override bool? CanDamage() => Life >= 0.4f && far > 0 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float open = 1f - (float)Math.Pow(1f - Shown, 2);
            return Touches(ahead, (int)(far * open), Way, targetHitbox) || Touches(behind, (int)(near * open), -Way, targetHitbox);
        }

        private bool Touches(float[] floor, int count, int way, Rectangle target)
        {
            for (int i = 0; i < count; i++)
            {
                float x = Projectile.Center.X + way * i * Step;

                if (x > target.Left - Step && x < target.Right + Step && target.Bottom > floor[i] - 14f && target.Top < floor[i] + 4f)
                {
                    return true;
                }
            }

            return false;
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire3, ElementalSignature.HellfireTicks);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.Knockback *= 0f;

        public override bool PreDraw(ref Color lightColor)
        {
            if (far == 0)
            {
                return false;
            }

            float open = 1f - (float)Math.Pow(1f - Shown, 2);
            float right = Way > 0 ? far * open : near * open, left = Way > 0 ? near * open : far * open;
            float[] onRight = Way > 0 ? ahead : behind, onLeft = Way > 0 ? behind : ahead;
            int countRight = Way > 0 ? far : near, countLeft = Way > 0 ? near : far;
            float low = 0f, high = 0f;

            for (int i = 0; i < Most; i++)
            {
                low = Math.Max(low, Math.Max(i < far ? ahead[i] : 0f, i < near ? behind[i] : 0f));
                high = i == 0 ? ahead[0] : Math.Min(high, Math.Min(i < far ? ahead[i] : high, i < near ? behind[i] : high));
            }

            float life = Life, cold = 1f - life, time = Age * 0.05f;
            Vector2 centre = new Vector2(Projectile.Center.X, (low + high) / 2f);
            SpellArt.Fill(centre, Math.Max(left, right) * Step + 6f, (low - high) / 2f + 20f, (dx, dy) =>
            {
                float away = Math.Abs(dx) / Step;
                float[] floor = dx < 0f ? onLeft : onRight;
                float reach = dx < 0f ? left : right;
                int i = (int)away, count = dx < 0f ? countLeft : countRight;

                if (away >= reach || i >= count)
                {
                    return Color.Transparent;
                }

                float under = floor[i] - (centre.Y + dy);
                float end = Math.Min(1f, (reach - away) / 1.6f);
                float drop = i + 1 < count && floor[i + 1] > floor[i] + 4f || i > 0 && floor[i] > floor[i - 1] + 4f ? 1f : 0f;

                // a fall: it hangs down the step
                if (drop > 0f && i > 0 && floor[i] > floor[i - 1] + 4f && away - i < 0.75f && under > 0f && under < floor[i] - floor[i - 1])
                {
                    return ((int)(under - Age * 1.5f) & 15) < 5 ? Hot : away - i < 0.35f ? Gold : Red;
                }

                float thick = (6f + 2.6f * (float)Math.Sin(dx * 0.09f + time * 1.3f) + 1.8f * (float)Math.Sin(dx * 0.23f - time * 2f)) * end * (0.55f + 0.45f * life);

                if (under > thick || under < -3f)
                {
                    return Color.Transparent;
                }

                float flow = (float)Math.Sin(dx * 0.13f - Math.Sign(dx) * Age * 0.09f + under * 0.5f) + 0.5f * (float)Math.Sin(dx * 0.31f + time);

                if (flow < -1.05f + 2.3f * cold)
                {
                    return under > thick - 2f ? Dark : Crust;
                }

                return under > thick - 2.2f ? flow > 0.5f ? Hot : Gold : under > thick - 5f ? flow > 0.9f ? Gold : Red : Dark;
            }, Math.Min(1f, Projectile.timeLeft / 24f));
            return false;
        }
    }
}

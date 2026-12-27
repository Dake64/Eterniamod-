using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Summoner
{
    // Construct fused with soldier. First Hardmode legionnaire.
    // ARMOR-BREAKER: heavy and slow, and its blow ignores a quarter of the foe's defense; a burst
    // of sparks shows the crack.
    // THE BEAR HUG (D-077, 2026-12-25; every wrestler, and the golem that will not let go): it walks up to the foe, throws
    // its arms of molten stone round it and squeezes. A small foe cannot leave them (FusionMatrix.HoldKeeps).
    public class FusionGolemMinion : LegionMinion
    {
        public const int AttackTicks = 42;
        public const float DefenseKept = 0.75f;

        // Heavy: it walks with a lurch, stops for a long while, and lifts its arms of stone over its head to show them.
        protected override SummonHabit Habit => Manner;
        private static readonly SummonHabit Manner = new() { OnFoot = true, Far = 150f, High = 3f, Pace = 1.1f, Loose = 18f, Least = 60, Most = 170 };
        private const int FlexTicks = 64;
        private float Flex => Math.Min(1f, 2.6f * (float)Math.Sin(MathHelper.Pi * Through(FlexTicks)));

        // (its sheet is taller than its body: its feet go on the ground)
        protected override Vector2 Shift => new Vector2(0f, -8f - (Errand.Count > 0 && !Errand.Stays ? 4f * Math.Abs((float)Math.Sin(Projectile.Center.X * 0.075f)) : 0f));

        private const int SqueezeTicks = 8;

        public static readonly Color Pale = new Color(255, 240, 180);
        public static readonly Color Gold = new Color(255, 186, 74);
        public static readonly Color Ember = new Color(232, 96, 36);

        private int held = -1;
        private float grip;

        public override int AttackInterval => AttackTicks;
        protected override Vector2 Bulk => new Vector2(52f, 52f);
        public override float MoveSpeed => 9f;
        public override float Inertia => 14f;

        protected override float OwnLight => 0.3f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 34;
            Projectile.height = 34;
            Projectile.knockBack = 0f; // it does not push away what it holds
        }

        protected override void Fight(Player player, NPC target)
        {
            // one on each side, the next pair over them
            int side = Rank % 2 == 0 ? -1 : 1, pair = Rank / 2, pairs = (Ranks + 1) / 2;
            float room = Math.Max(26f, Math.Min(36f, target.height * 1.4f / Math.Max(1, pairs)));
            Vector2 place = target.Center + new Vector2(side * (target.width / 2f + 20f + 8f * (pair % 2)), (pair - (pairs - 1) / 2f) * room);
            Glide(place + target.velocity, MoveSpeed * 1.9f, 0.3f);
            Face = -side;

            bool near = Vector2.DistanceSquared(Projectile.Center, place) < 44f * 44f;
            held = near ? target.whoAmI : -1;

            if (near && Ready)
            {
                Strike(SqueezeTicks);

                if (!Main.dedServ)
                {
                    SoundEngine.PlaySound(SoundID.NPCHit41 with { Pitch = -0.3f, Volume = 0.4f }, Projectile.Center);
                }
            }

            if (near && grip > 0.6f && Main.netMode != NetmodeID.MultiplayerClient && Small(target))
            {
                target.velocity.X *= FusionMatrix.HoldKeeps;
                target.velocity.Y *= target.velocity.Y < 0f || target.noGravity ? FusionMatrix.HoldKeeps : 1f;
                target.netUpdate |= SinceStrike == 1;
            }
        }

        private static bool Small(NPC npc) => !npc.boss && npc.knockBackResist > 0f && npc.realLife < 0;

        protected override void Rest(Player player)
        {
            held = -1;
            base.Rest(player);
        }

        protected override void Spent()
        {
        }

        protected override float Lean => Projectile.velocity.X * 0.02f;

        // Its arms reach round what it holds.
        public override void ModifyDamageHitbox(ref Rectangle hitbox) => hitbox.Inflate(26, 6);

        protected override void LegionAI(NPC target)
        {
            grip = MathHelper.Clamp(grip + (held >= 0 ? 0.12f : -0.12f), 0f, 1f);
            Lighting.AddLight(Projectile.Center, Ember.ToVector3() * 0.45f);
        }

        // Two arms of four stones each, joined by the fire inside: hanging at its sides, or closed round the foe.
        protected override void Before(Color light)
        {
            NPC foe = held >= 0 && Main.npc[held].active ? Main.npc[held] : null;
            float squeeze = Lunging ? (float)Math.Sin(MathHelper.Pi * SinceStrike / SqueezeTicks) : 0f;
            int way = Projectile.spriteDirection;
            ArtCells.Begin();

            for (int arm = 0; arm < 2; arm++)
            {
                float high = arm == 0 ? -1f : 1f;
                Vector2 shoulder = Projectile.Center + new Vector2(way * (arm == 0 ? 17f : -16f), -14f) * Projectile.scale;
                Vector2 hangs = shoulder + new Vector2(way * (13f - 20f * arm), 22f + 2f * (float)Math.Sin(Main.GameUpdateCount * 0.08f + arm));
                float beat = 3f * (float)Math.Sin(Antic * 0.4f);
                hangs = Vector2.Lerp(hangs, shoulder + new Vector2(way * (6f - 12f * arm), -26f - beat), Flex);
                Vector2 fist = hangs, elbow = (shoulder + hangs) / 2f + new Vector2(way * (8f - 14f * arm) * (1f + 0.6f * Flex), 0f);

                if (foe != null)
                {
                    float wide = foe.width / 2f + 6f - 8f * squeeze, tall = Math.Min(30f, foe.height * 0.3f + 6f) - 5f * squeeze;
                    Vector2 middle = new Vector2(foe.Center.X, MathHelper.Lerp(foe.Center.Y, Projectile.Center.Y, 0.6f));
                    fist = Vector2.Lerp(fist, middle + new Vector2(way * wide * 0.72f, high * tall * 0.45f), grip);
                    elbow = Vector2.Lerp(elbow, middle + new Vector2(-way * wide * 0.1f, high * (tall + 12f)), grip);
                }

                for (int i = 0; i <= 14; i++)
                {
                    float k = i / 14f;
                    ArtCells.Dot(Bow(shoulder, elbow, fist, k), i % 3 == 0 ? Pale : Gold, 2);
                }

                for (int i = 0; i < 4; i++)
                {
                    float k = 0.16f + 0.28f * i;
                    Stone(Bow(shoulder, elbow, fist, Math.Min(1f, k)), i == 3 ? 8f : 5.6f - 0.4f * (i % 2), i == 3, squeeze);
                }
            }

            ArtCells.End(light, new Color(36, 20, 28));
        }

        private static Vector2 Bow(Vector2 a, Vector2 b, Vector2 c, float k) => Vector2.Lerp(Vector2.Lerp(a, b, k), Vector2.Lerp(b, c, k), k);

        private static void Stone(Vector2 at, float radius, bool fist, float hot) => SpellArt.Cells(at, radius, radius, (x, y) =>
        {
            // a block with its corners knocked off, lit from above and to the left
            if (Math.Abs(x) + Math.Abs(y) > radius * 1.45f || Math.Abs(x) > radius - 0.5f || Math.Abs(y) > radius - 0.5f)
            {
                return Color.Transparent;
            }

            if (fist && Math.Abs(y - x * 0.4f) < 1.2f)
            {
                return Color.Lerp(Ember, Pale, hot);
            }

            float lit = -x * 0.6f - y;
            return lit > radius * 0.55f ? new Color(190, 160, 146) : lit > -radius * 0.45f ? new Color(134, 100, 100) : new Color(86, 60, 72);
        });

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);

            modifiers.DefenseEffectiveness *= DefenseKept;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!Main.dedServ)
            {
                ParticleBursts.Sparks(Vector2.Lerp(target.Center, Projectile.Center, 0.3f), Gold, 6, 4f, 20);
            }
        }
    }
}

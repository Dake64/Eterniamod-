using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Buffs;
using Eternia.Content.Players;

namespace Eternia.Content.Projectiles.Summoner
{
    // Base for every Advanced Summoner legion minion. Two things make the legion a legion:
    //   1) each one costs only HALF a minion slot, so you field twice the bodies, and
    //   2) SWARM SYNERGY -- every legion minion hits harder for each other one alive.
    //
    // THE LUNGE (D-052, step 5, 2026-12-06): a legionnaire circles its foe and lunges THROUGH it
    // once every AttackInterval ticks; it only harms while lunging, and its hit cooldown is the
    // interval, so one lunge strikes a foe once. Until then it sat on the foe striking four times
    // a second, two to a slot: 2.4x to 2.7x the vanilla summon of its stage, per slot, and four
    // times with the whole army. Now each strikes about as hard as the vanilla summon of its
    // stage, half as often, so a slot -- two of them, the synergy at its cap -- deals 0.85x to 1x
    // that summon (SummonDpsSourceSmokeTest). The signatures are each minion's own.
    public abstract class LegionMinion : ModProjectile
    {
        // Damage bonus per OTHER legion minion alive, and its ceiling (6% and 60% until step 5).
        public const float SwarmBonusPer = 0.05f;
        public const float SwarmBonusCap = 0.30f;

        public virtual float MoveSpeed => 10f;
        public virtual float Inertia => 11f;

        // Ticks between two lunges; also the hit cooldown, so a lunge strikes a foe once.
        public abstract int AttackInterval { get; }

        // How fast and how long the lunge flies (and harms): it starts HoverDistance from the foe
        // and carries on past it.
        public virtual float LungeSpeed => 16f;
        public virtual int LungeTicks => 12;
        public virtual float HoverDistance => 70f;

        // Every legionnaire has its own sheet beside its class (tools/gen_summons.ps1): four
        // frames of a hover -- the body floats, tails and glows flicker -- facing right.
        public const int Frames = 4;

        private int attackTimer = -1;
        private int lungeLeft;

        public bool Lunging => lungeLeft > 0;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = Frames;
            Main.projPet[Type] = true;
            ProjectileID.Sets.MinionSacrificable[Type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.minionSlots = 0.5f; // half a slot: twice the legion
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 18000;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = AttackInterval;
        }

        public override bool MinionContactDamage() => true;

        // Only the lunge harms; between lunges the legionnaire circles its foe.
        public override bool? CanDamage() => lungeLeft > 0 ? null : false;

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }

            var legion = player.GetModPlayer<LegionMinionPlayer>();

            if (player.HasBuff(ModContent.BuffType<LegionMinionBuff>()))
            {
                Projectile.timeLeft = 2;
            }

            // Report in: keeps the shared buff alive and feeds the swarm tally.
            legion.ReportLegionMinion();

            // A fresh legionnaire starts part-way through its count, so a swarm lunges in turn,
            // not all at once.
            if (attackTimer < 0)
            {
                attackTimer = Projectile.identity * 7 % AttackInterval;
            }

            // The count runs through the lunge too, so a lunge comes every AttackInterval ticks.
            if (attackTimer < AttackInterval)
            {
                attackTimer++;
            }

            NPC target = FindTarget(player);

            if (lungeLeft > 0)
            {
                // The lunge flies straight on, through the foe and past it.
                if (--lungeLeft == 0)
                {
                    Projectile.velocity *= 0.35f;
                }
            }
            else if (target != null)
            {
                // Circle the foe, each at its own place on the ring, so the swarm surrounds it.
                float angle = Projectile.identity * 2.4f + Main.GameUpdateCount * 0.02f;
                Vector2 post = target.Center + angle.ToRotationVector2() * HoverDistance;
                Chase(post, MoveSpeed * 1.2f);

                float distance = Vector2.Distance(Projectile.Center, target.Center);

                if (attackTimer >= AttackInterval && distance < HoverDistance + 160f)
                {
                    // Lead a moving foe a little, then fly through where it will be.
                    Vector2 aim = target.Center + target.velocity * MathHelper.Clamp(distance / LungeSpeed, 0f, 20f);

                    attackTimer = 0;
                    lungeLeft = LungeTicks;
                    Projectile.velocity = (aim - Projectile.Center).SafeNormalize(Vector2.UnitX) * LungeSpeed;

                    if (Projectile.owner == Main.myPlayer)
                    {
                        Projectile.netUpdate = true;
                    }

                    OnLunge(target);
                }
            }
            else
            {
                Idle(player);
            }

            if (Projectile.velocity.X != 0f)
            {
                Projectile.spriteDirection = Projectile.velocity.X > 0f ? 1 : -1;
            }

            Projectile.rotation = Projectile.velocity.X * 0.05f;

            // The hover: a frame every 7 ticks, whatever the legion is doing.
            if (++Projectile.frameCounter >= 7)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Frames;
            }

            LegionAI(target);
        }

        // A lunge begins (every client sees it: the AI runs on each).
        protected virtual void OnLunge(NPC target)
        {
        }

        // Each minion's own per-tick touch (dust, light), after the movement.
        protected virtual void LegionAI(NPC target)
        {
        }

        // SWARM SYNERGY: the bigger the legion, the harder every member hits.
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            int others = Main.player[Projectile.owner]
                .GetModPlayer<LegionMinionPlayer>().LegionCount - 1;

            if (others <= 0)
            {
                return;
            }

            modifiers.SourceDamage *=
                1f + MathHelper.Clamp(others * SwarmBonusPer, 0f, SwarmBonusCap);
        }

        private void Chase(Vector2 targetCenter, float speed)
        {
            Vector2 desired =
                (targetCenter - Projectile.Center).SafeNormalize(Vector2.Zero) * speed;

            Projectile.velocity =
                (Projectile.velocity * (Inertia - 1f) + desired) / Inertia;
        }

        private void Idle(Player player)
        {
            // Spread the legion out around the summoner so a big swarm reads clearly.
            int index = Projectile.identity % 8;
            float angle = MathHelper.TwoPi * (index / 8f);

            Vector2 idle = player.Center + angle.ToRotationVector2() * 60f
                + new Vector2(0f, -30f);

            float dist = Vector2.Distance(Projectile.Center, idle);

            if (dist > 1600f)
            {
                Projectile.Center = idle;
                Projectile.velocity = Vector2.Zero;
                return;
            }

            if (dist > 30f)
            {
                Chase(idle, MoveSpeed);
            }
            else
            {
                Projectile.velocity *= 0.9f;
            }
        }

        private NPC FindTarget(Player player)
        {
            if (player.HasMinionAttackTargetNPC)
            {
                NPC chosen = Main.npc[player.MinionAttackTargetNPC];

                if (chosen.CanBeChasedBy() &&
                    Vector2.Distance(Projectile.Center, chosen.Center) < 900f)
                {
                    return chosen;
                }
            }

            NPC target = null;
            float maxDistance = 700f;

            foreach (NPC npc in Main.npc)
            {
                if (!npc.CanBeChasedBy())
                {
                    continue;
                }

                float distance = Vector2.Distance(Projectile.Center, npc.Center);

                if (distance < maxDistance)
                {
                    maxDistance = distance;
                    target = npc;
                }
            }

            return target;
        }
    }
}

using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Buffs;
using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles.Summoner
{
    // Base for every Advanced Summoner legion minion. Two things make the legion a legion:
    //   1) they are many: the small ones (the Wisp, the Spirit Soldier) take HALF a minion slot, the others one, as big
    //      as you (all seven took half a slot until D-091, 2026-12-26: thirty bodies in the last army), and
    //   2) SWARM SYNERGY -- every legion minion hits harder for each other one alive.
    //
    // THE LUNGE (D-052, step 5, 2026-12-06): a legionnaire circles its foe and lunges THROUGH it
    // once every AttackInterval ticks; it only harms while lunging, and its hit cooldown is the
    // interval, so one lunge strikes a foe once. Until then it sat on the foe striking four times
    // a second, two to a slot: 2.4x to 2.7x the vanilla summon of its stage, per slot, and four
    // times with the whole army. Now each strikes about as hard as the vanilla summon of its
    // stage, half as often, so a slot -- the synergy at its cap -- deals 0.85x to 1x that summon (SummonDpsSourceSmokeTest). The signatures are each minion's own.
    //
    // ITS OWN WAY TO FIGHT (D-077, 2026-12-25). All seven circled and lunged, one drawing or another. The lunge is now
    // only the WINDOW in which a legionnaire harms (Strike: once per AttackInterval, whatever it does with it), and each
    // fights in its own way: a swarm, a wall of shields, a stone that falls, arms that do not let go, a web of light, a
    // charge of horse, hands out of the ground. What each does is in Fight; Rest is what it does with no foe.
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

        // It may strike again.
        protected bool Ready => attackTimer >= AttackInterval;

        // Ticks since its last blow began.
        protected int SinceStrike => attackTimer;

        // Its place among its own kind, from 0, and how many of them there are.
        protected int Rank { get; private set; }
        protected int Ranks { get; private set; } = 1;

        // Which way it looks (0: the way it goes).
        protected int Face;

        protected Player Owner => Main.player[Projectile.owner];

        protected LegionMinionPlayer Legion => Owner.GetModPlayer<LegionMinionPlayer>();

        // The blow begins: for this long it harms what it touches, each foe once.
        protected void Strike(int ticks)
        {
            attackTimer = 0;
            lungeLeft = ticks;

            if (Projectile.owner == Main.myPlayer)
            {
                Projectile.netUpdate = true;
            }
        }

        // The blow ends this soon: it has landed.
        protected void Ends(int ticks) => lungeLeft = System.Math.Min(lungeLeft, ticks);

        // The step they keep: true once every AttackInterval, for each place in the ranks at its own moment (0: all at once).
        protected bool Beat(int late = 0) => (Main.GameUpdateCount + (uint)late) % (uint)AttackInterval == 0;

        // It may strike the same foe again at once (a blow out of its turn).
        protected void Anew() => System.Array.Clear(Projectile.localNPCImmunity);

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
            Projectile.minionSlots = Slots;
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
            Rank = legion.ReportLegionMinion(Projectile);
            Ranks = System.Math.Max(Rank + 1, legion.CountOf(Type));
            Face = 0;
            Errand = default;
            Antic = -1;
            Steps = false;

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

            if (lungeLeft > 0 && --lungeLeft == 0)
            {
                Spent();
            }

            if (!Called(player))
            {
                if (target != null)
                {
                    Fight(player, target);
                }
                else if (lungeLeft == 0)
                {
                    Rest(player);
                    Steps = Habit.OnFoot && Math.Abs(Projectile.velocity.X) > 0.5f;
                    Stride += Steps ? Math.Min(Math.Abs(Projectile.velocity.X), 7f) * 0.05f : 0f;
                }
            }

            if (Face != 0)
            {
                Projectile.spriteDirection = Face;
            }
            else if (Projectile.velocity.X != 0f)
            {
                Projectile.spriteDirection = Projectile.velocity.X > 0f ? 1 : -1;
            }

            Projectile.rotation = Lean;

            // The hover: a frame every 7 ticks, whatever the legion is doing.
            if (++Projectile.frameCounter >= 7)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Frames;
            }

            LegionAI(target);
        }

        // An order of yours it is busy with (the wisps' ball): it does nothing else.
        protected virtual bool Called(Player player) => false;

        // How it fights: its movement every tick, and its Strike when it is Ready. This one circles its foe and lunges
        // through it.
        protected virtual void Fight(Player player, NPC target)
        {
            if (Lunging)
            {
                return;
            }

            Chase(Post(target), MoveSpeed * 1.2f);

            float distance = Vector2.Distance(Projectile.Center, target.Center);

            if (Ready && distance < HoverDistance + 160f)
            {
                // Lead a moving foe a little, then fly through where it will be.
                Vector2 aim = target.Center + target.velocity * MathHelper.Clamp(distance / LungeSpeed, 0f, 20f);
                Projectile.velocity = (aim - Projectile.Center).SafeNormalize(Vector2.UnitX) * LungeSpeed;
                Strike(LungeTicks);
            }
        }

        // Its place on the ring round the foe, so the swarm surrounds it.
        protected virtual Vector2 Post(NPC target) =>
            target.Center + (Projectile.identity * 2.4f + Main.GameUpdateCount * 0.02f).ToRotationVector2() * HoverDistance;

        // The blow is over.
        protected virtual void Spent() => Projectile.velocity *= 0.35f;

        protected virtual float Lean => Projectile.velocity.X * 0.05f;

        // With no foe near.
        protected virtual void Rest(Player player) => Idle(player);

        // The minion slots it takes.
        protected virtual float Slots => SummonSize.Normal;

        // How it spends its time while you stand still (D-092), what it is at, and how far into its antic it is (-1: none).
        protected abstract SummonHabit Habit { get; }
        protected SummonErrand Errand { get; private set; }
        protected int Antic { get; private set; } = -1;

        // It goes along the ground with nothing to fight, and how far into its step it is.
        protected bool Steps { get; private set; }
        protected float Stride { get; private set; }

        // How far through an antic this long, 0 to 1 (0 before it and after it).
        protected float Through(int ticks) => Antic >= 0 && Antic < ticks ? Antic / (float)ticks : 0f;

        // The room it takes in the file behind you: its drawing (one frame of its sheet), and how high it floats.
        protected abstract Vector2 Bulk { get; }
        protected virtual float Floats => 0f;

        // Each minion's own per-tick touch (dust, light), after the movement.
        protected virtual void LegionAI(NPC target)
        {
        }

        // --- Drawn ---------------------------------------------------------------------------------------------------
        //
        // Its sheet, centred on it, between what lies behind it and what it holds: a spear, a chain of stones, a beam.

        // How much of it is seen, where it is drawn from its middle, and the height under which nothing shows.
        protected virtual float Seen => 1f;
        protected virtual Vector2 Shift => Vector2.Zero;
        protected virtual float CutAt => float.MaxValue;

        // The light it is drawn in: a spirit gives a little of its own.
        protected virtual float OwnLight => 0.45f;

        protected virtual void Behind(Color light)
        {
        }

        protected virtual void Before(Color light)
        {
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Color light = Color.Lerp(lightColor, Color.White, OwnLight);
            Behind(light);
            Sheet(Projectile.Center + Shift, light * Seen, Projectile.frame);
            Before(light);
            return false;
        }

        // Its sheet at a point of the world, cut under a height.
        protected void Sheet(Vector2 at, Color color, int frame, float? turn = null, int? facing = null)
        {
            Texture2D sheet = TextureAssets.Projectile[Type].Value;
            Rectangle source = sheet.Frame(1, Frames, 0, frame);
            Vector2 middle = source.Size() / 2f;
            float under = at.Y + middle.Y * Projectile.scale - CutAt;

            if (under > 0f)
            {
                // whole art pixels, or its last row would thin out as it sinks
                source.Height -= System.Math.Min(source.Height, (int)(under / Projectile.scale / 2f) * 2);

                if (source.Height <= 0)
                {
                    return;
                }
            }

            Main.EntitySpriteDraw(sheet, at - Main.screenPosition, source, color, turn ?? Projectile.rotation, middle, Projectile.scale,
                (facing ?? Projectile.spriteDirection) < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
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

        // To a place, and still there: quick from far away, slowing as it arrives.
        protected void Glide(Vector2 to, float topSpeed, float ease = 0.25f)
        {
            Vector2 way = (to - Projectile.Center) * 0.3f;

            if (way.LengthSquared() > topSpeed * topSpeed)
            {
                way = Vector2.Normalize(way) * topSpeed;
            }

            Projectile.velocity = Vector2.Lerp(Projectile.velocity, way, ease);
        }

        // Left behind: it comes back at once.
        protected bool Strayed(Player player, Vector2 home)
        {
            if (Vector2.DistanceSquared(Projectile.Center, player.Center) < 1600f * 1600f)
            {
                return false;
            }

            Projectile.Center = home;
            Projectile.velocity = Vector2.Zero;
            return true;
        }

        protected void Chase(Vector2 targetCenter, float speed)
        {
            Vector2 desired =
                (targetCenter - Projectile.Center).SafeNormalize(Vector2.Zero) * speed;

            Projectile.velocity =
                (Projectile.velocity * (Inertia - 1f) + desired) / Inertia;
        }

        private void Idle(Player player)
        {
            SummonCampPlayer camp = player.GetModPlayer<SummonCampPlayer>();

            // you are staying: it goes about its own business round you
            if (camp.Roam(Projectile, Bulk, Habit, out SummonErrand errand) && !Strayed(player, errand.To))
            {
                Errand = errand;
                Antic = errand.Antic;
                camp.Stroll(Projectile, Bulk, Habit, errand);
                Face = errand.Stays && !(Habit.OnFoot && Math.Abs(Projectile.velocity.X) > 0.5f) ? errand.Look : Math.Abs(Projectile.velocity.X) > 0.3f ? Math.Sign(Projectile.velocity.X) : Projectile.spriteDirection;
                return;
            }

            Errand = default;
            Vector2 place = camp.Place(Projectile, Bulk, Floats, walks: Habit.OnFoot);

            if (Strayed(player, place))
            {
                return;
            }

            float pace = Math.Max(MoveSpeed, player.velocity.Length() + 4f);

            // what has legs goes on them (D-098)
            if (Habit.OnFoot)
            {
                camp.March(Projectile, Bulk, place.X, pace);
            }
            else
            {
                Glide(place, pace);
            }

            // waiting, it looks at you
            if (Math.Abs(Projectile.velocity.X) < 0.8f)
            {
                Face = player.Center.X < Projectile.Center.X ? -1 : 1;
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

                // (from you as well: it goes behind you, and what comes at you comes at it)
                float distance = Math.Min(Vector2.Distance(Projectile.Center, npc.Center), Vector2.Distance(player.Center, npc.Center));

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

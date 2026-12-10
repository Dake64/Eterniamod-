using System;
using System.IO;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Buffs;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Tech;

namespace Eternia.Content.Projectiles.Summoner
{
    // Base for every Tech Summoner drone. Drones are RANGED minions: they hold formation around
    // the engineer and shoot, rather than body-slamming like the Beast Tamer's pack. Their shots
    // knock SCRAP off what they hit, and on ASSEMBLE (D-054) they fly to the engineer and stick to
    // the body: DOCKED, they fire at the cursor when the engineer clicks, and when the suit's plates
    // break they fall, sparking, and REBOOT a while. Subclasses tune fire rate, shot speed and what
    // they fire.
    public abstract class DroneMinion : ModProjectile
    {
        public virtual int ShotCooldown => 45;
        public virtual float ShotSpeed => 11f;
        public virtual float Range => 600f;
        public virtual float MoveSpeed => 11f;
        public virtual float Inertia => 14f;

        protected virtual int ShotType => ModContent.ProjectileType<DroneLaser>();

        // The suit this drone builds on ASSEMBLE (its number is its rank: a tie between the kinds you
        // have most of goes to the more advanced).
        public virtual SuitKind Suit => SuitKind.None;

        // Ticks left stuck to the engineer's body (0 = free), its place there, and ticks left of the
        // reboot after the plates broke. The engineer's client sets them (TechSummonerPlayer) and
        // they travel with the drone (SendExtraAI), so every client draws the suit.
        public int DockTicks;
        public int DockSlot;
        public int RebootTicks;

        // On its place on the body (each client finds out for itself).
        private bool attached;

        // Where each drone sits on the body, facing right (mirrored when the engineer turns): the arm
        // first (the suit's weapon, AssembleRules.ArmOffset), then the shoulders, the hips, the chest,
        // the legs and over the head.
        private static readonly Vector2[] BodySlots =
        {
            AssembleRules.ArmOffset, new Vector2(-10f, -12f), AssembleRules.ShoulderOffset, new Vector2(-12f, 4f),
            new Vector2(0f, -2f), new Vector2(-6f, 16f), new Vector2(6f, 16f), new Vector2(0f, -24f),
        };

        // What this drone deals a second on its own: the suit's weapon pours the docked fleet's sum
        // into your aim (SuitWeapon).
        public float DamagePerSecond(Player player) => Projectile.damage * 60f / Math.Max(1, EffectiveCooldown(player));

        // The suit goes on: fly to the body and stick there.
        public void BeginDock(int ticks, int slot)
        {
            DockTicks = ticks + 30;
            DockSlot = slot;
            RebootTicks = 0;
            attached = false;
            Projectile.ai[0] = 1000f;
            Projectile.netUpdate = true;
        }

        // The suit holds longer (Scrap Furnace): so does the drone's place on your body.
        public void ExtendDock(int ticks)
        {
            if (DockTicks <= 0)
            {
                return;
            }

            DockTicks += ticks;
            Projectile.netUpdate = true;
        }

        // The suit comes off; broken, the drone drops and reboots this long.
        public void EndDock(int rebootTicks)
        {
            DockTicks = 0;
            attached = false;
            RebootTicks = rebootTicks;

            if (rebootTicks > 0)
            {
                Projectile.velocity = new Vector2(Main.rand.NextFloat(-3f, 3f), Main.rand.NextFloat(-4f, -1.5f));
            }

            Projectile.netUpdate = true;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((ushort)Math.Clamp(DockTicks, 0, ushort.MaxValue));
            writer.Write((ushort)Math.Clamp(RebootTicks, 0, ushort.MaxValue));
            writer.Write((byte)Math.Clamp(DockSlot, 0, byte.MaxValue));
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            DockTicks = reader.ReadUInt16();
            RebootTicks = reader.ReadUInt16();
            DockSlot = reader.ReadByte();
        }

        // Only a rebooting drone touches the ground, and it never dies of it.
        public override bool OnTileCollide(Vector2 oldVelocity) => false;

        // Every drone has its own sheet beside its class (tools/gen_summons.ps1): four frames
        // with the rotor blur and the running lights cycling, guns to the right. The sprite
        // stays upright and turns to face whatever it is shooting; it used to spin in place,
        // which was fine for a placeholder blob and wrong for anything with a barrel.
        public const int Frames = 4;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = Frames;
            Main.projPet[Type] = true;
            ProjectileID.Sets.MinionSacrificable[Type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 26;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.minionSlots = 1f;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 18000;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }

        // Drones shoot; they do not ram.
        public override bool MinionContactDamage() => false;

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }

            var drones = player.GetModPlayer<DroneMinionPlayer>();

            if (player.HasBuff(ModContent.BuffType<DroneMinionBuff>()))
            {
                Projectile.timeLeft = 2;
            }

            drones.DroneActive = true;

            Projectile.tileCollide = RebootTicks > 0;
            Projectile.scale = DockTicks > 0 ? 0.7f : 1f;

            if (RebootTicks > 0)
            {
                Reboot();
                return;
            }

            if (DockTicks > 0)
            {
                Docked(player);
                Animate();
                return;
            }

            attached = false;
            Hover(player);

            NPC target = FindTarget(player);

            if (target != null)
            {
                Fire(player, target);
                Projectile.spriteDirection = target.Center.X >= Projectile.Center.X ? 1 : -1;
            }
            else if (Math.Abs(Projectile.velocity.X) > 0.5f)
            {
                Projectile.spriteDirection = Projectile.velocity.X > 0f ? 1 : -1;
            }

            // A hovering airframe banks a little into its motion, no more.
            Projectile.rotation = Projectile.velocity.X * 0.03f;

            Animate();
        }

        // Rotor blur and running lights: a frame every 5 ticks.
        private void Animate()
        {
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Frames;
            }
        }

        // Stuck to the suit: fly to its place on the body, then ride it. It fights no more on its own:
        // its power goes into the suit's weapon (SuitWeapon). The arm drone aims where you aim.
        private void Docked(Player player)
        {
            DockTicks--;

            Vector2 offset = BodySlots[DockSlot % BodySlots.Length];
            offset.X *= player.direction;
            Vector2 spot = player.MountedCenter + offset + new Vector2(0f, player.gfxOffY);

            if (!attached)
            {
                Vector2 toSpot = spot - Projectile.Center;

                if (toSpot.LengthSquared() > AssembleRules.DockSnap * AssembleRules.DockSnap && toSpot.LengthSquared() < 2000f * 2000f)
                {
                    Projectile.velocity = toSpot.SafeNormalize(Vector2.Zero) * AssembleRules.DockSpeed;
                    Projectile.rotation = Projectile.velocity.X * 0.03f;
                    return;
                }

                attached = true;
                SoundEngine.PlaySound(SoundID.Item149 with { Volume = 0.5f, Pitch = 0.3f }, Projectile.Center);
            }

            Projectile.Center = spot;
            Projectile.velocity = player.velocity;
            Projectile.rotation = 0f;
            Projectile.spriteDirection = player.direction;

            // The arm turns to the cursor while you fire (only its owner knows where that is).
            if (DockSlot == 0 && Main.myPlayer == Projectile.owner && player.GetModPlayer<TechSummonerPlayer>().SuitFiring)
            {
                float aim = (Main.MouseWorld - Projectile.Center).ToRotation();
                Projectile.rotation = player.direction == 1 ? aim : aim - MathHelper.Pi;
            }

            Lighting.AddLight(Projectile.Center, AssembleRules.SuitColor(Suit).ToVector3() * 0.25f);
        }

        // Docked, a drone wears a glow of its own colour behind it.
        public override bool PreDraw(ref Color lightColor)
        {
            if (DockTicks > 0 && attached && ParticleSystem.GlowTexture != null)
            {
                Texture2D glow = ParticleSystem.GlowTexture.Value;
                Color color = AssembleRules.SuitColor(Suit) with { A = 0 };

                Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition, null, color * 0.55f, 0f,
                    glow.Size() / 2f, 1.3f, SpriteEffects.None, 0);
            }

            return true;
        }

        // The plates broke: the drone drops, sparking, and lies dead a while.
        private void Reboot()
        {
            RebootTicks--;

            Projectile.velocity.X *= 0.97f;
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.3f, 10f);
            Projectile.rotation = MathHelper.Lerp(Projectile.rotation, 0.6f * Projectile.spriteDirection, 0.1f);

            if (Main.rand.NextBool(5))
            {
                Dust spark = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Electric, 0f, -1f, 100, default, 0.8f);
                spark.noGravity = true;
            }

            if (RebootTicks == 0)
            {
                SoundEngine.PlaySound(SoundID.Item93 with { Volume = 0.5f, Pitch = 0.4f }, Projectile.Center);
            }
        }

        // Hold a slot in the formation ring around the engineer.
        private void Hover(Player player)
        {
            int index = Projectile.identity % 6;
            float angle = MathHelper.TwoPi * (index / 6f);

            Vector2 station = player.Center
                + angle.ToRotationVector2() * 70f
                + new Vector2(0f, -40f);

            float dist = Vector2.Distance(Projectile.Center, station);

            if (dist > 1600f)
            {
                Projectile.Center = station;
                Projectile.velocity = Vector2.Zero;
                return;
            }

            if (dist > 20f)
            {
                Vector2 desired =
                    (station - Projectile.Center).SafeNormalize(Vector2.Zero) * MoveSpeed;

                Projectile.velocity =
                    (Projectile.velocity * (Inertia - 1f) + desired) / Inertia;
            }
            else
            {
                Projectile.velocity *= 0.9f;
            }
        }

        private void Fire(Player player, NPC target)
        {
            // ai[0] counts down to the next shot.
            Projectile.ai[0]++;

            int cooldown = EffectiveCooldown(player);

            if (Projectile.ai[0] < cooldown || Main.myPlayer != Projectile.owner)
            {
                return;
            }

            Projectile.ai[0] = 0f;

            Vector2 dir =
                (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * ShotSpeed;

            Projectile shot = Projectile.NewProjectileDirect(
                Projectile.GetSource_FromAI(),
                Projectile.Center,
                dir,
                ShotType,
                Projectile.damage,
                Projectile.knockBack,
                Projectile.owner);

            ConfigureShot(shot);

            // Its share of the scrap: a slow drone's shot stands for more seconds of fire (step 9).
            float chance = AssembleRules.DronePieceChance(ShotCooldown);

            if (shot.ModProjectile is DroneLaser laser)
            {
                laser.PieceChance = chance;
            }
            else if (shot.ModProjectile is DroneMissile missile)
            {
                missile.PieceChance = chance;
            }

            Projectile.netUpdate = true;
        }

        // Lets a drone shape the bolt it just fired (pierce, size, ...).
        protected virtual void ConfigureShot(Projectile shot) { }

        // Rapid Cycling (the Tech branch): the fleet fires faster. (Combat AI did it, 30%, for any
        // Summoner, until 2026-12-10.)
        private int EffectiveCooldown(Player player) =>
            player.GetModPlayer<TechSummonerPlayer>().RapidCycling
                ? (int)(ShotCooldown * AssembleRules.RapidCyclingCadence)
                : ShotCooldown;

        private NPC FindTarget(Player player)
        {
            // Targeting Uplink (the Tech branch): the fleet acquires targets from farther out. (Targeting
            // Array did it for any Summoner until 2026-12-10.)
            float range = player.GetModPlayer<TechSummonerPlayer>().Uplink
                ? Range * AssembleRules.UplinkRangeMult
                : Range;

            if (player.HasMinionAttackTargetNPC)
            {
                NPC chosen = Main.npc[player.MinionAttackTargetNPC];

                if (chosen.CanBeChasedBy() &&
                    Vector2.Distance(Projectile.Center, chosen.Center) < range * 1.5f)
                {
                    return chosen;
                }
            }

            NPC target = null;
            float best = range;

            foreach (NPC npc in Main.npc)
            {
                if (!npc.CanBeChasedBy())
                {
                    continue;
                }

                float distance = Vector2.Distance(Projectile.Center, npc.Center);

                if (distance < best)
                {
                    best = distance;
                    target = npc;
                }
            }

            return target;
        }
    }
}

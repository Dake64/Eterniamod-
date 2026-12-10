using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Tech
{
    // The ASSEMBLE suit's weapon (D-054, step 2): your click fires it at the cursor, from the drone on
    // your arm. Each suit fires its own way --
    //   Scout     an arm blaster: steady bolts that bend a little toward the nearest foe;
    //   Repeater  an arm minigun: it spins up while you hold, from a bullet every 12 ticks to one
    //             every 4;
    //   Tesla     a gauntlet: an arc that leaps between four foes and electrifies them;
    //   Plasma    a cannon: slow balls that burst and set what they catch on fire;
    //   Rail      a railgun arm: hold and it charges, full it fires a beam through the whole line;
    //   Missile   a shoulder launcher: a fan of three missiles that seek and burst;
    //   Omega     a matrix: bursts of three shots that pierce and electrify.
    // Its power is the whole fleet's (AssembleRules.SuitPower, the tier's, held in tech.SuitPower): every
    // drone stuck to you counts.
    // From Plantera the suit carries TURRETS too (the tiers): each fires its kind's weapon on its own,
    // from its own drone, at the nearest foe it can see.
    // Everything here runs on the suit's owner's client; its shots are ordinary projectiles.
    public static class SuitWeapon
    {
        // Where the arm is: the drone in body slot 0 sits here, and the shots leave from it.
        public static Vector2 Muzzle(Player player) =>
            player.MountedCenter + new Vector2(AssembleRules.ArmOffset.X * player.direction, AssembleRules.ArmOffset.Y + player.gfxOffY);

        // Where the shoulder is: the Missile's salvo leaves from it.
        public static Vector2 Shoulder(Player player) =>
            player.MountedCenter + new Vector2(AssembleRules.ShoulderOffset.X * player.direction, AssembleRules.ShoulderOffset.Y + player.gfxOffY);

        public static void Update(Player player, TechSummonerPlayer tech)
        {
            SuitKind kind = tech.Suit;

            if (tech.WeaponTimer > 0)
            {
                tech.WeaponTimer--;
            }

            if (tech.RetortCooldown > 0)
            {
                tech.RetortCooldown--;
            }

            if (kind == SuitKind.Repeater)
            {
                tech.Spin = tech.SuitFiring
                    ? Math.Min(AssembleRules.RepeaterSpinUpTicks, tech.Spin + 1)
                    : Math.Max(0, tech.Spin - 3);
            }

            if (kind == SuitKind.Rail)
            {
                Charge(player, tech);
                Turrets(player, tech);
                return;
            }

            if (tech.SuitFiring && tech.WeaponTimer <= 0)
            {
                Trigger(player, tech, kind);
            }

            Turrets(player, tech);

            // The Omega's burst runs on by itself once begun.
            if (tech.BurstLeft > 0 && --tech.BurstGap <= 0)
            {
                tech.BurstLeft--;
                tech.BurstGap = AssembleRules.OmegaBurstGap;
                Shoot(player, tech, SuitKind.Omega, ModContent.ProjectileType<SuitBolt>(), 18f, 0.03f);
                SoundEngine.PlaySound(SoundID.Item12 with { Volume = 0.45f, Pitch = 0.4f }, player.Center);
            }
        }

        private static void Trigger(Player player, TechSummonerPlayer tech, SuitKind kind)
        {
            tech.WeaponTimer = kind == SuitKind.Repeater
                ? (int)MathHelper.Lerp(AssembleRules.RepeaterSlowTicks, AssembleRules.RepeaterFastTicks,
                    tech.Spin / (float)AssembleRules.RepeaterSpinUpTicks)
                : AssembleRules.Cadence(kind);

            switch (kind)
            {
                case SuitKind.Repeater:
                    Shoot(player, tech, kind, ModContent.ProjectileType<SuitBolt>(), 16f, 0.06f);
                    SoundEngine.PlaySound(SoundID.Item11 with { Volume = 0.35f, Pitch = 0.2f }, player.Center);
                    break;

                case SuitKind.Tesla:
                    Shoot(player, tech, kind, ModContent.ProjectileType<TeslaArc>(), 10f, 0f);
                    SoundEngine.PlaySound(SoundID.Item93 with { Volume = 0.6f }, player.Center);
                    break;

                case SuitKind.Plasma:
                    Shoot(player, tech, kind, ModContent.ProjectileType<PlasmaOrb>(), 7f, 0f);
                    SoundEngine.PlaySound(SoundID.Item91 with { Volume = 0.6f, Pitch = -0.3f }, player.Center);
                    break;

                case SuitKind.Omega:
                    tech.BurstLeft = AssembleRules.OmegaBurst;
                    tech.BurstGap = 1;
                    break;

                case SuitKind.Missile:
                    Salvo(player, tech);
                    break;

                default:
                    Shoot(player, tech, SuitKind.Scout, ModContent.ProjectileType<SuitBolt>(), 14f, 0f);
                    SoundEngine.PlaySound(SoundID.Item12 with { Volume = 0.5f }, player.Center);
                    break;
            }
        }

        // The Rail charges while you hold, sparks gathering on the arm; full, it fires by itself.
        private static void Charge(Player player, TechSummonerPlayer tech)
        {
            if (!tech.SuitFiring)
            {
                tech.Charge = Math.Max(0, tech.Charge - 2);
                return;
            }

            tech.Charge++;
            Vector2 muzzle = Muzzle(player);

            if (Main.rand.NextBool(2))
            {
                Vector2 from = muzzle + Main.rand.NextVector2CircularEdge(24f, 24f);
                Dust dust = Dust.NewDustPerfect(from, DustID.Electric, (muzzle - from) * 0.12f, 100, default, 0.7f);
                dust.noGravity = true;
            }

            if (tech.Charge < AssembleRules.RailChargeTicks)
            {
                return;
            }

            tech.Charge = 0;
            Shoot(player, tech, SuitKind.Rail, ModContent.ProjectileType<RailBeam>(), 16f, 0f);
            SoundEngine.PlaySound(SoundID.Item72 with { Volume = 0.8f }, player.Center);
            ParticleBursts.Flash(muzzle, AssembleRules.SuitColor(SuitKind.Rail), 1, 4, 12);
        }

        // The turrets fire on their own: each kind from its first drone on your body, at the nearest foe
        // within AssembleRules.TurretRange that it can see.
        private static void Turrets(Player player, TechSummonerPlayer tech)
        {
            if (tech.TurretMask == 0)
            {
                return;
            }

            for (int k = (int)SuitKind.Scout; k <= (int)SuitKind.Omega; k++)
            {
                SuitKind kind = (SuitKind)k;

                if (!tech.HasTurret(kind) || --tech.TurretTimer[k] > 0)
                {
                    continue;
                }

                DroneMinion drone = FirstDocked(player, kind, out float kindDps);
                NPC target = drone == null ? null : NearestSeen(drone.Projectile.Center);

                // Nothing to shoot at: look again in a moment.
                if (target == null)
                {
                    tech.TurretTimer[k] = 10;
                    continue;
                }

                // Turret Servos (the Tech branch): every turret fires a quarter faster; a shot pays for the
                // time it stands for.
                int cadence = Math.Max(1, (int)Math.Round(AssembleRules.TurretCadence(kind) *
                    (tech.TurretServos ? AssembleRules.TurretServosCadence : 1f)));
                tech.TurretTimer[k] = cadence;

                int damage = Math.Max(1, (int)Math.Round(kindDps * AssembleRules.TurretShare * tech.SuitDamageMult *
                    cadence / 60f));
                Vector2 from = drone.Projectile.Center;
                Vector2 aim = (target.Center - from).SafeNormalize(Vector2.UnitX * player.direction);

                (int type, float speed) = kind switch
                {
                    SuitKind.Tesla => (ModContent.ProjectileType<TeslaArc>(), 10f),
                    SuitKind.Plasma => (ModContent.ProjectileType<PlasmaOrb>(), 7f),
                    SuitKind.Rail => (ModContent.ProjectileType<RailBeam>(), 16f),
                    SuitKind.Missile => (ModContent.ProjectileType<DroneMissile>(), 8f),
                    _ => (ModContent.ProjectileType<SuitBolt>(), 15f),
                };

                Projectile.NewProjectile(player.GetSource_FromThis(), from, aim * speed, type, damage,
                    FleetKnockback(player), player.whoAmI, (int)kind);
                SoundEngine.PlaySound(SoundID.Item12 with { Volume = 0.25f, Pitch = 0.5f }, from);
                ParticleBursts.Flash(from, AssembleRules.SuitColor(kind), 1, 2, 8);
            }
        }

        // The first docked drone of a kind, and the damage a second of all of that kind docked.
        private static DroneMinion FirstDocked(Player player, SuitKind kind, out float kindDps)
        {
            DroneMinion first = null;
            kindDps = 0f;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];

                if (projectile.active && projectile.owner == player.whoAmI && projectile.ModProjectile is DroneMinion drone &&
                    drone.Suit == kind && drone.DockTicks > 0 && drone.RebootTicks <= 0)
                {
                    first ??= drone;
                    kindDps += drone.DamagePerSecond(player);
                }
            }

            return first;
        }

        private static NPC NearestSeen(Vector2 from)
        {
            NPC best = null;
            float bestDistance = AssembleRules.TurretRange * AssembleRules.TurretRange;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.CanBeChasedBy())
                {
                    continue;
                }

                float distance = Vector2.DistanceSquared(npc.Center, from);

                if (distance < bestDistance && Collision.CanHitLine(from, 1, 1, npc.position, npc.width, npc.height))
                {
                    best = npc;
                    bestDistance = distance;
                }
            }

            return best;
        }

        // The Missile's shoulder launcher: a fan of missiles toward the cursor, each seeking its own foe.
        private static void Salvo(Player player, TechSummonerPlayer tech)
        {
            Vector2 from = Shoulder(player);
            Vector2 aim = (Main.MouseWorld - from).SafeNormalize(Vector2.UnitX * player.direction);
            int damage = ShotDamage(player, tech, SuitKind.Missile);
            float knockback = FleetKnockback(player);

            for (int i = 0; i < AssembleRules.MissileSalvo; i++)
            {
                float turn = (i - (AssembleRules.MissileSalvo - 1) / 2f) * AssembleRules.MissileFan;
                Projectile.NewProjectile(player.GetSource_FromThis(), from, aim.RotatedBy(turn) * 8f,
                    ModContent.ProjectileType<DroneMissile>(), damage, knockback, player.whoAmI, (int)SuitKind.Missile);
            }

            SoundEngine.PlaySound(SoundID.Item61 with { Volume = 0.6f }, player.Center);
            ParticleBursts.Puff(from, new Color(120, 120, 120), 4, 30);
        }

        private static void Shoot(Player player, TechSummonerPlayer tech, SuitKind kind, int type, float speed, float spread)
        {
            Vector2 muzzle = Muzzle(player);
            Vector2 aim = (Main.MouseWorld - muzzle).SafeNormalize(Vector2.UnitX * player.direction);

            if (spread > 0f)
            {
                aim = aim.RotatedByRandom(spread);
            }

            Projectile.NewProjectile(player.GetSource_FromThis(), muzzle, aim * speed, type,
                ShotDamage(player, tech, kind), FleetKnockback(player), player.whoAmI, (int)kind);
        }

        // A shot's damage: the docked fleet's damage a second, times the suit's power and its bonuses,
        // times the share of a second the shot stands for.
        public static int ShotDamage(Player player, TechSummonerPlayer tech, SuitKind kind)
        {
            float fleet = 0f;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];

                if (projectile.active && projectile.owner == player.whoAmI &&
                    projectile.ModProjectile is DroneMinion drone && drone.DockTicks > 0 && drone.RebootTicks <= 0)
                {
                    fleet += drone.DamagePerSecond(player);
                }
            }

            return Math.Max(1, (int)Math.Round(fleet * tech.SuitPower * tech.SuitDamageMult * AssembleRules.ShotSeconds(kind)));
        }

        private static float FleetKnockback(Player player)
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];

                if (projectile.active && projectile.owner == player.whoAmI && projectile.ModProjectile is DroneMinion)
                {
                    return projectile.knockBack;
                }
            }

            return 2f;
        }

        // What strikes you answers to the plates: the Tesla's shock it, the Plasma's burn it, the
        // Missile's burst around you and throw everything near you away. From the Moon Lord every
        // armour you wear answers.
        public static void Retort(Player player, TechSummonerPlayer tech, int npcIndex)
        {
            if (tech.RetortCooldown > 0 || npcIndex < 0 || npcIndex >= Main.maxNPCs)
            {
                return;
            }

            NPC attacker = Main.npc[npcIndex];

            if (!attacker.active || attacker.friendly || attacker.dontTakeDamage)
            {
                return;
            }

            bool answered = false;

            if (tech.Wears(SuitKind.Tesla))
            {
                answered = true;
                int damage = (int)(ShotDamage(player, tech, SuitKind.Tesla) * AssembleRules.RetortShare * tech.RetortMult);
                Vector2 toward = (attacker.Center - player.Center).SafeNormalize(Vector2.UnitX * player.direction);
                Projectile.NewProjectile(player.GetSource_FromThis(), player.Center, toward * 10f,
                    ModContent.ProjectileType<TeslaArc>(), Math.Max(1, damage), 2f, player.whoAmI);
            }

            if (tech.Wears(SuitKind.Plasma))
            {
                answered = true;
                int damage = (int)(ShotDamage(player, tech, SuitKind.Plasma) * AssembleRules.RetortShare * tech.RetortMult);
                Projectile.NewProjectile(player.GetSource_FromThis(), attacker.Center, Vector2.Zero,
                    ModContent.ProjectileType<PlasmaOrb>(), Math.Max(1, damage), 2f, player.whoAmI, 0f, 1f);
            }

            if (tech.Wears(SuitKind.Missile))
            {
                answered = true;
                int damage = (int)(ShotDamage(player, tech, SuitKind.Missile) * AssembleRules.RetortShare * tech.RetortMult);
                Projectile.NewProjectile(player.GetSource_FromThis(), player.Center, Vector2.Zero,
                    ModContent.ProjectileType<DroneMissile>(), Math.Max(1, damage), AssembleRules.MissileRetortKnockback,
                    player.whoAmI, (int)SuitKind.Missile, 1f);
            }

            if (answered)
            {
                tech.RetortCooldown = AssembleRules.RetortTicks;
            }
        }
    }
}

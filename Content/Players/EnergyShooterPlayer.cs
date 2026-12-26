using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Passives;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger;
using Eternia.Content.Projectiles;
using Eternia.Content.Souls;
using Eternia.Content.Systems;

namespace Eternia.Content.Players
{
    // The Energy Gunner's HEAT, spent (D-051, docs/energy-gunner-discharge.md; the numbers live in
    // EnergyDischargeRules).
    //   * Only energy weapons (IEnergyWeapon) heat. Every shot adds its heat AND stores its damage
    //     in it; as the heat cools, what it stored cools with it.
    //   * The class skill is the DISCHARGE: from 30% heat, all of it leaves as a ray
    //     (EnergyDischarge) that pays back a share of what the heat stored. The heat drops to 0.
    //     There is no fixed rest: the heat is the cost.
    //   * Holding heat gives little: fire rate only (+5% from 40%, +10% from 70%).
    //   * At 100% the weapon OVERHEATS: it burns you and locks until it cools (30%; 60% from
    //     Plantera); from the Moon Lord it never locks -- it vents to 40% and you keep firing.
    //   * From Plantera, a Discharge at the RED LINE (90%+) is an OVERLOAD: x1.5, and its line burns.
    // Until 2026-12-05 the heat was a thermostat: +10%/+20% damage at 40-70% and 70-99%, so the
    // best play was always to sit at 70-99% and decide nothing.
    //
    // The Energy branch (19 nodes + MELTDOWN) turns each part of it: ApplyBranch reads the nodes by
    // name every frame into the fields below, and the rest of the class reads only those.
    //
    // The owner decides: the heat builds and the Discharge fires only on the owner's client (the
    // ray is a projectile, so everyone sees it).
    public class EnergyShooterPlayer : ModPlayer
    {
        public float Heat;
        public bool Overheated;

        // What the heat holds: the damage of every shot it still carries.
        public float StoredDamage;

        // While the ray is out (its ticks left), the gunner's weapons are quiet.
        public int DischargeTicks;

        // Lingering Charge: the window after a ray when energy shots hit harder.
        public int ChargedTicks;

        // The streak: how long the gunner has fired without a pause (the Pulse SMG's cold burst) and
        // how many shots in a row (the Pulse Accelerator). A pause past StreakGapTicks breaks it; so
        // does the Discharge.
        public int FiringTicks;
        public int StreakShots;

        private int ticksSinceFire;
        private bool wasAtRedLine;

        // --- The branch, read every frame (ApplyBranch) ------------------------------------------
        private float readyBase = EnergyDischargeRules.ReadyPercent;      // Capacitor: 25
        private float redLineBase = EnergyDischargeRules.RedLinePercent;  // Red Zone: 85
        private float coilMult = EnergyDischargeRules.OverloadMult;       // Overload Coil: x1.75
        private float hotFrom = EnergyDischargeRules.HotPercent;         // Overclock: 30
        private int ventDelay = EnergyDischargeRules.VentDelayTicks;     // Heat Sink: +60
        private float heatMult = 1f;                                     // Thermal Feedback: x1.15
        private float maxHeatBonus;                                      // Expanded Core: +20
        private float rayLengthMult = 1f;                                // Long Exposure: x4/3
        private int rayFlags;                                            // Focused Lens, Scorch, Plasma Conduits, Burning Ground
        private bool afterglow;
        private bool chainReaction;
        private bool emergencyVent;
        private bool refractoryLining;
        private bool lingeringCharge;
        private bool pressureValve;
        private bool twinCoils;
        private bool meltdown;

        // Where the Discharge is ready and where the red line starts: the branch's, less what the
        // armour takes off (Coilwright, the Fusion Exo), never past the rules' floors.
        public float ReadyPercent => EnergyDischargeRules.ReadyFor(readyBase, AccReadyDrop);

        public float RedLine => EnergyDischargeRules.RedLineFor(redLineBase, AccRedLineDrop);

        // What an Overload multiplies by: x1.5, Overload Coil's x1.75, plus the Fusion Exo's.
        private float overloadMult => coilMult + AccOverloadBonus;

        public float MaxHeat => EnergyDischargeRules.BaseMaxHeat + maxHeatBonus;

        public float HeatPercent => MaxHeat <= 0f ? 0f : Heat / MaxHeat * 100f;

        // 0 stable, 1 hot, 2 critical.
        public int Zone =>
            Overheated ? 0 :
            HeatPercent >= EnergyDischargeRules.CriticalPercent ? 2 :
            HeatPercent >= EnergyDischargeRules.HotPercent ? 1 : 0;

        public bool DischargeReady =>
            !Overheated && DischargeTicks <= 0 && StoredDamage > 0f &&
            EnergyDischargeRules.Ready(HeatPercent, ReadyPercent);

        // From Plantera, at the red line: the next Discharge is an OVERLOAD.
        public bool AtRedLine =>
            !Overheated && EnergyDischargeRules.IsOverload(HeatPercent, MechanicTier.Current(), RedLine);

        // What the next Discharge would pay in all (the bar's readout): its strikes, for the ray the
        // weapon in hand would fire now (a longer ray strikes more times).
        public int NextDischarge =>
            StoredDamage <= 0f
                ? 0
                : EnergyDischargeRules.RayPays(
                    EnergyDischargeRules.Total(StoredDamage, AccDischargePower, AtRedLine, overloadMult),
                    RayTicksNow());

        // How long the ray would last if fired now: the tier, Long Exposure and the weapon in hand.
        private int RayTicksNow()
        {
            var held = Player.HeldItem?.ModItem as IEnergyWeapon;

            return EnergyDischargeRules.RayTicksFor(
                MechanicTier.Current(),
                rayLengthMult * (held?.DischargeLengthMult ?? 1f));
        }

        // Lingering Charge's window is open: energy shots spawn charged (EnergyGunnerGlobalProjectile).
        public bool ChargedShots => ChargedTicks > 0 && IsActiveEnergyGunner();

        // --- Accessory hooks (reset every frame; accessories re-apply them) -------------
        public float AccHeatPerShotMult = 1f;
        public float AccCoolRateMult = 1f;
        public float AccBurnMult = 1f;     // an overheat burns this share (Refractory Plating, a Coolant Draught: x0.5)
        public float AccDischargePower;   // the Discharge pays this much more (+0.10 = +10%)
        public float AccReadyDrop;        // the Discharge is ready this many points of heat sooner (Coilwright: 10)
        public float AccStoreKeep;        // as the heat cools, this share of what it would lose stays stored (Coilwright: 0.5)
        public float AccRedLineDrop;      // the red line starts this many points lower (Fusion Exo: 10)
        public float AccOverloadBonus;    // added to what an Overload multiplies by (Fusion Exo: +0.25)

        public override void ResetEffects()
        {
            AccHeatPerShotMult = 1f;
            AccCoolRateMult = 1f;
            AccBurnMult = 1f;
            AccDischargePower = 0f;
            AccReadyDrop = 0f;
            AccStoreKeep = 0f;
            AccRedLineDrop = 0f;
            AccOverloadBonus = 0f;
        }

        public override void PostUpdateEquips()
        {
            ApplyBranch();
        }

        // THE ENERGY BRANCH: each node's turn of the Discharge (their plain Ranger share is in
        // EterniaStatsPlayer; their numbers in EnergyDischargeRules).
        private void ApplyBranch()
        {
            bool on = IsActiveEnergyGunner();

            ventDelay = EnergyDischargeRules.VentDelayTicks + (on && HasEnergy("Heat Sink") ? EnergyDischargeRules.HeatSinkDelayTicks : 0);
            readyBase = on && HasEnergy("Capacitor") ? EnergyDischargeRules.CapacitorReadyPercent : EnergyDischargeRules.ReadyPercent;
            heatMult = on && HasEnergy("Thermal Feedback") ? EnergyDischargeRules.ThermalFeedbackHeat : 1f;
            hotFrom = on && HasEnergy("Overclock") ? EnergyDischargeRules.OverclockHotPercent : EnergyDischargeRules.HotPercent;
            refractoryLining = on && HasEnergy("Refractory Lining");
            maxHeatBonus = on && HasEnergy("Expanded Core") ? EnergyDischargeRules.ExpandedCoreHeat : 0f;
            afterglow = on && HasEnergy("Afterglow");
            rayLengthMult = on && HasEnergy("Long Exposure") ? EnergyDischargeRules.LongExposureLength : 1f;
            chainReaction = on && HasEnergy("Chain Reaction");
            redLineBase = on && HasEnergy("Red Zone") ? EnergyDischargeRules.RedZonePercent : EnergyDischargeRules.RedLinePercent;
            emergencyVent = on && HasEnergy("Emergency Vent");
            coilMult = on && HasEnergy("Overload Coil") ? EnergyDischargeRules.OverloadCoilMult : EnergyDischargeRules.OverloadMult;
            lingeringCharge = on && HasEnergy("Lingering Charge");
            pressureValve = on && HasEnergy("Pressure Valve");
            twinCoils = on && HasEnergy("Twin Coils");
            meltdown = on && HasEnergy(MeltdownNode);

            rayFlags =
                (on && HasEnergy("Focused Lens") ? EnergyDischarge.WideFlag : 0) |
                (on && HasEnergy("Scorch") ? EnergyDischarge.FireFlag : 0) |
                (on && HasEnergy("Plasma Conduits") ? EnergyDischarge.ConduitsFlag : 0) |
                (on && HasEnergy("Burning Ground") ? EnergyDischarge.BurningGroundFlag : 0);
        }

        // The Energy keystone's name, from the registry (so the tree and the effect never disagree).
        private static readonly string MeltdownNode = PassiveRegistry.KeystoneName("Energy");

        public override void PostUpdate()
        {
            // Cleared here (late), not in ResetEffects, which runs before the Soul re-activates.
            if (!IsActiveEnergyGunner())
            {
                Heat = 0f;
                Overheated = false;
                StoredDamage = 0f;
                DischargeTicks = 0;
                ChargedTicks = 0;
                FiringTicks = 0;
                StreakShots = 0;
                return;
            }

            if (DischargeTicks > 0)
            {
                DischargeTicks--;
            }

            if (ChargedTicks > 0)
            {
                ChargedTicks--;
            }

            ticksSinceFire++;

            // The streak runs while the shots keep coming; a pause breaks it.
            if (ticksSinceFire > EnergySignatureRules.StreakGapTicks)
            {
                FiringTicks = 0;
                StreakShots = 0;
            }
            else
            {
                FiringTicks++;
            }

            // The heat waits a moment after the last shot (Heat Sink: a second more), then cools --
            // and what it stored cools with it.
            if (ticksSinceFire > ventDelay && Heat > 0f)
            {
                float before = Heat;
                Heat -= EnergyDischargeRules.VentPerTick * AccCoolRateMult;

                if (Heat < 0f)
                {
                    Heat = 0f;
                }

                StoredDamage = EnergyDischargeRules.StoredAfterCooling(StoredDamage, before, Heat, AccStoreKeep);
            }

            // An overheated weapon stays locked until it cools -- but the engine learns to VENT
            // instead of seize:
            //   AWAKENED  (Muro)      locked until it falls to 30%.
            //   DEEPENED  (Plantera)  released at 60%: an overheat costs a moment, not a fight.
            //   PERFECTED (Moon Lord) it never seizes at all: it vents straight to 40% and you keep
            //                         firing (it still burns).
            // (Emergency Vent frees it a quarter sooner, counted from the top.)
            if (Overheated)
            {
                int tier = MechanicTier.Current();
                float release = MaxHeat * EnergyDischargeRules.ReleaseFor(tier, emergencyVent);

                if (!EnergyDischargeRules.Seizes(tier))
                {
                    float before = Heat;
                    Heat = release;
                    StoredDamage = EnergyDischargeRules.StoredAfterCooling(StoredDamage, before, Heat, AccStoreKeep);
                    Overheated = false;
                }
                else if (Heat <= release)
                {
                    Overheated = false;
                }
            }

            BodyEffects();
        }

        // THE BODY: the gun steams as it heats, crackles in the critical zone, and spits red at the
        // red line (with a ring the moment it gets there). Local: the heat lives on the owner.
        private void BodyEffects()
        {
            if (Main.dedServ || Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            bool redLine = AtRedLine;

            if (redLine && !wasAtRedLine)
            {
                ParticleBursts.Ring(Player.Center, new Color(255, 120, 60), 8f, 36f, 18, 2);
                SoundEngine.PlaySound(SoundID.MaxMana with { Pitch = -0.4f, Volume = 0.6f }, Player.Center);
            }

            wasAtRedLine = redLine;

            Vector2 hand = Player.MountedCenter + new Vector2(Player.direction * 14f, -2f);

            if (Overheated)
            {
                if (Main.rand.NextBool(4))
                {
                    Dust.NewDust(Player.position, Player.width, Player.height, DustID.Smoke);
                }

                return;
            }

            float heat = HeatPercent;

            if (heat >= EnergyDischargeRules.HotPercent && Main.rand.NextBool(heat >= EnergyDischargeRules.CriticalPercent ? 5 : 10))
            {
                Dust steam = Dust.NewDustPerfect(hand, DustID.Smoke, new Vector2(0f, -Main.rand.NextFloat(0.4f, 1.2f)), 150, default, 0.8f);
                steam.noGravity = true;
            }

            if (heat >= EnergyDischargeRules.CriticalPercent && Main.rand.NextBool(redLine ? 3 : 6))
            {
                Dust spark = Dust.NewDustPerfect(hand, redLine ? DustID.Torch : DustID.Electric, Main.rand.NextVector2Circular(2f, 2f), 100, default, redLine ? 1.3f : 0.8f);
                spark.noGravity = true;
            }

            if (redLine)
            {
                Lighting.AddLight(hand, 0.6f, 0.25f, 0.1f);
            }
        }

        public override bool CanUseItem(Item item)
        {
            if (!IsActiveEnergyGunner() || Player.whoAmI != Main.myPlayer)
            {
                return true;
            }

            // (Until step 6 the gunner's weapons waited while the ray was out. The Discharge's cost is
            // the heat -- the owner's rule 3 -- and the wait made a fast gun pay twice: the guns fire
            // through the ray now, and the heat they build is the next Discharge's.)
            if (!IsEnergyWeapon(item) ||
                !item.DamageType
                    .CountsAsClass(DamageClass.Ranged))
            {
                return true;
            }

            // A right click that fires nothing costs no heat, and a locked weapon does it all the same.
            var energy = (IEnergyWeapon)item.ModItem;
            int shots = energy.HeatShots(Player);

            if (shots <= 0 || !energy.Ready(Player))
            {
                return true;
            }

            // Locked out while the weapon vents.
            if (Overheated)
            {
                return false;
            }

            ticksSinceFire = 0;
            bool wasReady = EnergyDischargeRules.Ready(HeatPercent, ReadyPercent);

            // (a heavy right click pays for several shots at once)
            for (int i = 0; i < shots; i++)
            {
                StreakShots++;

                // Each energy weapon runs its own amount of heat, bent by its signature (the Pulse SMG's
                // cold burst; Thermal Feedback: 15% more).
                Heat += energy.HeatThisShot(Player) * heatMult * AccHeatPerShotMult;

                // ...and the heat keeps the shot's damage, every bolt of it.
                StoredDamage += Player.GetWeaponDamage(item) * System.Math.Max(1, energy.BoltsPerShot);
            }

            // The Energy Sidearm pings the moment the Discharge is ready: it teaches the key.
            if (energy.PingsWhenReady && !wasReady && Heat < MaxHeat && EnergyDischargeRules.Ready(HeatPercent, ReadyPercent))
            {
                SoundEngine.PlaySound(SoundID.MaxMana with { Pitch = 0.3f, Volume = 0.7f }, Player.Center);
                Announce("READY", new Color(255, 210, 90));
            }

            if (Heat >= MaxHeat)
            {
                Heat = MaxHeat;
                Overheat();
            }

            return true;
        }

        private void Overheat()
        {
            // The overheat burns (true damage) and sets you on fire. Refractory Lining: a third
            // less; Refractory Plating and a Coolant Draught (tonic) halve it -- never to nothing.
            int burn = EnergyDischargeRules.BurnFor(refractoryLining, AccBurnMult);
            if (burn > 0)
            {
                Player.Hurt(
                    PlayerDeathReason.ByCustomReason(
                        NetworkText.FromLiteral($"{Player.name} overheated.")),
                    burn,
                    0);
            }

            Player.AddBuff(BuffID.OnFire, 180); // Burning

            // Pressure Valve: the foes near you take a tenth of what the heat held.
            if (pressureValve)
            {
                PressureBlast();
            }

            // MELTDOWN: the weapon never locks -- the heat leaves by itself as a free Overload.
            if (meltdown)
            {
                CombatText.NewText(Player.Hitbox, new Color(255, 90, 40), "MELTDOWN!", true);
                FireDischarge(forcedOverload: true);
                return;
            }

            Overheated = true;
            CombatText.NewText(Player.Hitbox, Color.OrangeRed, "OVERHEAT!");
        }

        private void PressureBlast()
        {
            int damage = System.Math.Max(1, (int)(StoredDamage * EnergyDischargeRules.PressureValveShare));
            float radius = EnergyDischargeRules.PressureValveRadius;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || !npc.CanBeChasedBy() ||
                    Vector2.DistanceSquared(Player.Center, npc.Center) > radius * radius)
                {
                    continue;
                }

                int dir = System.Math.Sign(npc.Center.X - Player.Center.X);
                npc.SimpleStrikeNPC(damage, dir == 0 ? 1 : dir, false, 6f, DamageClass.Ranged);
            }

            if (!Main.dedServ)
            {
                ParticleBursts.Ring(Player.Center, new Color(255, 140, 60), 10f, radius, 22, 3);
                ParticleBursts.Sparks(Player.Center, new Color(255, 140, 60), 18, 6f);
                SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.8f }, Player.Center);
            }
        }

        // --- THE KEY: THE DISCHARGE ----------------------------------------------------------------

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (IsActiveEnergyGunner() && EterniaKeybinds.SkillKey.JustPressed)
            {
                TryDischarge();
            }
        }

        private void TryDischarge()
        {
            if (DischargeTicks > 0)
            {
                return;
            }

            if (Overheated)
            {
                Announce("OVERHEATED", new Color(170, 170, 175));
                SoundEngine.PlaySound(SoundID.MenuTick, Player.position);
                return;
            }

            if (!DischargeReady)
            {
                Announce($"DISCHARGE AT {(int)ReadyPercent}%", new Color(170, 170, 175));
                SoundEngine.PlaySound(SoundID.MenuTick, Player.position);
                return;
            }

            FireDischarge(forcedOverload: false);
        }

        // All the heat leaves as the ray. MELTDOWN fires it by itself at 100%, always an Overload.
        private void FireDischarge(bool forcedOverload)
        {
            int tier = MechanicTier.Current();
            float heatPercent = HeatPercent;
            bool overload = forcedOverload || EnergyDischargeRules.IsOverload(heatPercent, tier, RedLine);
            float total = EnergyDischargeRules.Total(StoredDamage, AccDischargePower, overload, overloadMult);

            // The weapon in hand bends the ray (its signature): the Laser Rifle's lasts longer, the
            // Hyper Beam's follows the cursor before the Moon Lord, the Reactor Cannon fires two.
            var held = Player.HeldItem?.ModItem as IEnergyWeapon;
            float lengthMult = rayLengthMult * (held?.DischargeLengthMult ?? 1f);
            bool sweeps = EnergyDischargeRules.Sweeps(tier) || (held?.DischargeSweeps ?? false);
            int rays = System.Math.Max(1, held?.DischargeRays ?? 1);

            // A strike is cut from the base ray, so a longer ray strikes more times (step 6).
            int rayTicks = EnergyDischargeRules.RayTicksFor(tier, lengthMult);
            int perStrike = EnergyDischargeRules.PerStrike(total);
            int flags = rayFlags |
                (overload ? EnergyDischarge.OverloadFlag : 0) |
                (sweeps ? EnergyDischarge.SweepFlag : 0);

            Vector2 aim = (Main.MouseWorld - Player.MountedCenter).SafeNormalize(Vector2.UnitX * Player.direction);

            if (rays <= 1)
            {
                Projectile.NewProjectile(
                    Player.GetSource_FromThis(),
                    Player.MountedCenter,
                    aim,
                    ModContent.ProjectileType<EnergyDischarge>(),
                    perStrike,
                    2f,
                    Player.whoAmI,
                    rayTicks,
                    heatPercent,
                    flags);
            }
            else
            {
                // The twin reactor: two rays fanned either side of the aim, each a share of the
                // Discharge (on one big foe both land: the whole of it; on a crowd they cover twice the ground).
                int share = System.Math.Max(1, (int)(perStrike * EnergySignatureRules.ReactorRayShare));

                for (int r = 0; r < rays; r++)
                {
                    float offset = (r - (rays - 1) / 2f) * 2f * EnergySignatureRules.ReactorRaySpread;

                    Projectile.NewProjectile(
                        Player.GetSource_FromThis(),
                        Player.MountedCenter,
                        aim.RotatedBy(offset),
                        ModContent.ProjectileType<EnergyDischarge>(),
                        share,
                        2f,
                        Player.whoAmI,
                        rayTicks,
                        heatPercent,
                        flags);
                }
            }

            SkillRite.Perform(Player, RiteKind.Discharge, heatPercent, overload ? 1f : 0f, aim);

            // Twin Coils: a thin second ray at another foe near you.
            if (twinCoils && FindTwinTarget(aim, out Vector2 twinAim))
            {
                Projectile.NewProjectile(
                    Player.GetSource_FromThis(),
                    Player.MountedCenter,
                    twinAim,
                    ModContent.ProjectileType<EnergyDischarge>(),
                    System.Math.Max(1, (int)(perStrike * EnergyDischargeRules.TwinCoilsShare)),
                    1f,
                    Player.whoAmI,
                    rayTicks,
                    heatPercent,
                    (flags & ~EnergyDischarge.SweepFlag) | EnergyDischarge.ThinFlag);
            }

            // The heat is spent: all of it (Afterglow: down to 15%, holding nothing).
            Heat = afterglow ? MaxHeat * EnergyDischargeRules.AfterglowPercent / 100f : 0f;
            StoredDamage = 0f;
            DischargeTicks = rayTicks;
            ChargedTicks = lingeringCharge ? rayTicks + EnergyDischargeRules.LingeringChargeTicks : 0;
            StreakShots = 0; // the Pulse Accelerator starts over
            FiringTicks = 0;
            Overheated = false;
            wasAtRedLine = false;

            Announce(overload ? "OVERLOAD!" : "DISCHARGE", overload ? new Color(255, 120, 60) : new Color(120, 230, 255));
        }

        // The nearest foe the second ray can see, at least ten degrees off the first ray.
        private bool FindTwinTarget(Vector2 aim, out Vector2 twinAim)
        {
            twinAim = Vector2.Zero;
            float best = EnergyDischargeRules.RayLength * EnergyDischargeRules.RayLength;
            bool throughWalls = (rayFlags & EnergyDischarge.ConduitsFlag) != 0;
            float minDot = (float)System.Math.Cos(EnergyDischargeRules.TwinCoilsMinAngle);

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || !npc.CanBeChasedBy())
                {
                    continue;
                }

                Vector2 to = npc.Center - Player.MountedCenter;
                float distance = to.LengthSquared();

                if (distance >= best || distance < 1f)
                {
                    continue;
                }

                Vector2 dir = to / (float)System.Math.Sqrt(distance);

                if (Vector2.Dot(dir, aim) > minDot)
                {
                    continue;
                }

                if (!throughWalls && !Collision.CanHitLine(Player.MountedCenter, 1, 1, npc.position, npc.width, npc.height))
                {
                    continue;
                }

                best = distance;
                twinAim = dir;
            }

            return twinAim != Vector2.Zero;
        }

        // The Beam Pistol's spearhead: a foe its bolt pierces feeds the heat a point and stores the
        // bolt's damage, like a shot (never the overheat: it stops just short of the ceiling). The
        // owner's client calls it, from the bolt's hit.
        public void FeedFromHit(float heat, float damage)
        {
            // (The guns fire through the ray since step 6, so the Spearhead feeds through it too.)
            if (!IsActiveEnergyGunner() || Overheated)
            {
                return;
            }

            Heat = System.Math.Min(MaxHeat * 0.99f, Heat + heat);
            StoredDamage += System.Math.Max(0f, damage);
            ticksSinceFire = 0;
        }

        // A weapon held with the button down pays as it goes: each beat of its use time is one more use
        // (Projectiles.Ranger.EnergyMoves.HeldEnergy). False: it is locked, and lets go. On the owner's client.
        public bool PayUse(Item item) => CanUseItem(item);

        // The Pulse SMG lets steam out: this much heat goes, and what it stored goes with it. A locked
        // weapon that falls to its release is free at once.
        public void Vent(float points)
        {
            if (!IsActiveEnergyGunner() || Heat <= 0f)
            {
                return;
            }

            float was = Heat;
            Heat = System.Math.Max(0f, Heat - points);
            StoredDamage = EnergyDischargeRules.StoredAfterCooling(StoredDamage, was, Heat, AccStoreKeep);
        }

        // Chain Reaction: a foe the Discharge kills gives back a tenth of the heat (never the
        // overheat: it stops just short of the ceiling).
        public void OnDischargeKill()
        {
            if (!chainReaction || !IsActiveEnergyGunner())
            {
                return;
            }

            Heat = System.Math.Min(MaxHeat * 0.99f, Heat + MaxHeat * EnergyDischargeRules.ChainReactionHeat);
        }

        // --- What holding the heat still gives --------------------------------------------------

        public override void ModifyWeaponDamage(Item item, ref StatModifier damage)
        {
            if (!IsActiveEnergyGunner() ||
                !IsEnergyWeapon(item) ||
                !item.DamageType
                    .CountsAsClass(DamageClass.Ranged))
            {
                return;
            }

            // Lingering Charge: for 3 seconds after the ray, energy shots hit 15% harder.
            if (ChargedTicks > 0)
            {
                damage += EnergyDischargeRules.LingeringChargeDamage;
            }
        }

        // Holding heat gives LITTLE: fire rate only. The damage is in the Discharge (D-018).
        public override float UseSpeedMultiplier(Item item)
        {
            if (!IsActiveEnergyGunner() ||
                Overheated ||
                !IsEnergyWeapon(item) ||
                !item.DamageType
                    .CountsAsClass(DamageClass.Ranged))
            {
                return 1f;
            }

            return 1f + EnergyDischargeRules.FireRateBonus(HeatPercent, hotFrom);
        }

        public override void OnHitNPCWithProj(
            Projectile proj,
            NPC target,
            NPC.HitInfo hit,
            int damageDone)
        {
            if (!IsActiveEnergyGunner() ||
                !proj.DamageType
                    .CountsAsClass(DamageClass.Ranged))
            {
                return;
            }

            if (Zone == 2)
            {
                for (int i = 0; i < 6; i++)
                {
                    Dust.NewDust(target.position, target.width, target.height, DustID.Electric);
                }
            }
        }

        // Only real energy weapons heat. The pre-Hardmode prototypes and any vanilla gun stay
        // cold, so a promoted Energy Gunner feeds the Discharge purely with the energy arsenal.
        public static bool IsEnergyWeapon(Item item)
        {
            return item.ModItem is
                Content.Items.Weapons.Ranger.IEnergyWeapon;
        }

        private bool HasEnergy(string node)
        {
            var soul = Player.GetModPlayer<EterniaPlayer>();
            var stats = Player.GetModPlayer<EterniaStatsPlayer>();

            return stats.HasActivePassive(soul.ActiveSoul, node);
        }

        private void Announce(string text, Color color)
        {
            CombatText.NewText(Player.Hitbox, color, text, true);
        }

        public bool IsActiveEnergyGunner()
        {
            var soul =
                Player.GetModPlayer<EterniaPlayer>();

            return soul.HasClassSoulNow &&
                soul.EffectiveSoul == SoulId.Ranger &&
                Player.GetModPlayer<SubclassPlayer>().CurrentSubclass ==
                "Energy Gunner";
        }
    }
}

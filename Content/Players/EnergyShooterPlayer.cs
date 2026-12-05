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
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger;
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
    // The owner decides: the heat builds and the Discharge fires only on the owner's client (the
    // ray is a projectile, so everyone sees it). The old Energy nodes still shape it here until the
    // tree is rebuilt (step 2 of the design).
    public class EnergyShooterPlayer : ModPlayer
    {
        public float Heat;
        public bool Overheated;

        // What the heat holds: the damage of every shot it still carries.
        public float StoredDamage;

        // While the ray is out (its ticks left), the gunner's weapons are quiet.
        public int DischargeTicks;

        private int ticksSinceFire;
        private bool wasAtRedLine;

        // Reactor Core raises the ceiling (Reactor Mejorado in the spec).
        public float MaxHeat => EnergyDischargeRules.BaseMaxHeat + (HasEnergy("Reactor Core") ? 30f : 0f);

        public float HeatPercent => MaxHeat <= 0f ? 0f : Heat / MaxHeat * 100f;

        // 0 stable, 1 hot, 2 critical.
        public int Zone =>
            Overheated ? 0 :
            HeatPercent >= EnergyDischargeRules.CriticalPercent ? 2 :
            HeatPercent >= EnergyDischargeRules.HotPercent ? 1 : 0;

        public bool DischargeReady =>
            !Overheated && DischargeTicks <= 0 && StoredDamage > 0f &&
            EnergyDischargeRules.Ready(HeatPercent, EnergyDischargeRules.ReadyPercent);

        // From Plantera, at the red line: the next Discharge is an OVERLOAD.
        public bool AtRedLine =>
            !Overheated && EnergyDischargeRules.IsOverload(HeatPercent, MechanicTier.Current(), EnergyDischargeRules.RedLinePercent);

        // What the next Discharge would pay in all (the bar's readout).
        public int NextDischarge =>
            (int)EnergyDischargeRules.Total(StoredDamage, HeatPercent, MechanicTier.Current(), AccDischargePower,
                EnergyDischargeRules.RedLinePercent, EnergyDischargeRules.OverloadMult);

        // --- Accessory hooks (reset every frame; accessories re-apply them) -------------
        public float AccHeatPerShotMult = 1f;
        public float AccCoolRateMult = 1f;
        public bool AccOverheatShield;
        public float AccDischargePower;   // the Discharge pays this much more (+0.10 = +10%)

        public override void ResetEffects()
        {
            AccHeatPerShotMult = 1f;
            AccCoolRateMult = 1f;
            AccOverheatShield = false;
            AccDischargePower = 0f;
        }

        public override void PostUpdate()
        {
            // Cleared here (late), not in ResetEffects, which runs before the Soul re-activates.
            if (!IsActiveEnergyGunner())
            {
                Heat = 0f;
                Overheated = false;
                StoredDamage = 0f;
                DischargeTicks = 0;
                return;
            }

            if (DischargeTicks > 0)
            {
                DischargeTicks--;
            }

            ticksSinceFire++;

            // The heat waits a moment after the last shot, then cools -- and what it stored cools
            // with it. Disipadores (Ion Surge) vents faster.
            if (ticksSinceFire > EnergyDischargeRules.VentDelayTicks && Heat > 0f)
            {
                float before = Heat;
                Heat -= EnergyDischargeRules.VentPerTick * (HasEnergy("Ion Surge") ? 1.5f : 1f) * AccCoolRateMult;

                if (Heat < 0f)
                {
                    Heat = 0f;
                }

                StoredDamage = EnergyDischargeRules.StoredAfterCooling(StoredDamage, before, Heat);
            }

            // An overheated weapon stays locked until it cools -- but the engine learns to VENT
            // instead of seize:
            //   AWAKENED  (Muro)      locked until it falls to 30%.
            //   DEEPENED  (Plantera)  released at 60%: an overheat costs a moment, not a fight.
            //   PERFECTED (Moon Lord) it never seizes at all: it vents straight to 40% and you keep
            //                         firing (it still burns).
            if (Overheated)
            {
                int tier = MechanicTier.Current();
                float release = MaxHeat * EnergyDischargeRules.ReleaseAt(tier);

                if (!EnergyDischargeRules.Seizes(tier))
                {
                    float before = Heat;
                    Heat = release;
                    StoredDamage = EnergyDischargeRules.StoredAfterCooling(StoredDamage, before, Heat);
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

            // While the ray is out, the gunner's weapons wait for it (potions and tools do not).
            if (DischargeTicks > 0 && item.damage > 0)
            {
                return false;
            }

            if (!IsEnergyWeapon(item) ||
                !item.DamageType
                    .CountsAsClass(DamageClass.Ranged))
            {
                return true;
            }

            // Locked out while the weapon vents.
            if (Overheated)
            {
                return false;
            }

            ticksSinceFire = 0;

            // Each energy weapon runs its own amount of heat. Refrigeración (Energy Core)
            // reduces the heat per shot.
            var energy = (IEnergyWeapon)item.ModItem;

            Heat += energy.HeatPerShot * (HasEnergy("Energy Core") ? 0.7f : 1f) * AccHeatPerShotMult;

            // ...and the heat keeps the shot's damage, every bolt of it.
            StoredDamage += Player.GetWeaponDamage(item) * System.Math.Max(1, energy.BoltsPerShot);

            if (Heat >= MaxHeat)
            {
                Heat = MaxHeat;
                Overheat();
            }

            return true;
        }

        private void Overheat()
        {
            Overheated = true;

            // True damage to the player. Materiales Refractarios (Fusion Cannon) softens it;
            // a Coolant Rig (accessory) shrugs the meltdown off entirely.
            int selfDamage = HasEnergy("Fusion Cannon") ? 15 : 30;

            if (!AccOverheatShield)
            {
                Player.Hurt(
                    PlayerDeathReason.ByCustomReason(
                        NetworkText.FromLiteral($"{Player.name} overheated.")),
                    selfDamage,
                    0);
            }

            Player.AddBuff(BuffID.OnFire, 180); // Burning

            CombatText.NewText(Player.Hitbox, Color.OrangeRed, "OVERHEAT!");

            // Reactor de Emergencia (Overload): the meltdown blasts nearby enemies.
            if (HasEnergy("Overload") && Player.whoAmI == Main.myPlayer)
            {
                EmergencyExplosion();
            }
        }

        private void EmergencyExplosion()
        {
            const float radius = 220f;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || npc.friendly || npc.dontTakeDamage)
                {
                    continue;
                }

                if (Vector2.DistanceSquared(Player.Center, npc.Center) > radius * radius)
                {
                    continue;
                }

                int dir = System.Math.Sign(npc.Center.X - Player.Center.X);
                npc.SimpleStrikeNPC(90, dir == 0 ? 1 : dir, false, 8f, DamageClass.Ranged);
            }

            for (int i = 0; i < 30; i++)
            {
                Dust.NewDust(Player.position, Player.width, Player.height, DustID.Electric);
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
                Announce($"DISCHARGE AT {(int)EnergyDischargeRules.ReadyPercent}%", new Color(170, 170, 175));
                SoundEngine.PlaySound(SoundID.MenuTick, Player.position);
                return;
            }

            int tier = MechanicTier.Current();
            float heatPercent = HeatPercent;
            bool overload = EnergyDischargeRules.IsOverload(heatPercent, tier, EnergyDischargeRules.RedLinePercent);
            float total = EnergyDischargeRules.Total(StoredDamage, heatPercent, tier, AccDischargePower,
                EnergyDischargeRules.RedLinePercent, EnergyDischargeRules.OverloadMult);
            int rayTicks = EnergyDischargeRules.RayTicksFor(tier, 1f);
            int flags = (overload ? EnergyDischarge.OverloadFlag : 0) |
                (EnergyDischargeRules.Sweeps(tier) ? EnergyDischarge.SweepFlag : 0);

            Vector2 aim = (Main.MouseWorld - Player.MountedCenter).SafeNormalize(Vector2.UnitX * Player.direction);

            Projectile.NewProjectile(
                Player.GetSource_FromThis(),
                Player.MountedCenter,
                aim,
                ModContent.ProjectileType<EnergyDischarge>(),
                EnergyDischargeRules.PerStrike(total, rayTicks),
                2f,
                Player.whoAmI,
                rayTicks,
                heatPercent,
                flags);

            // The heat is spent: all of it.
            Heat = 0f;
            StoredDamage = 0f;
            DischargeTicks = rayTicks;
            wasAtRedLine = false;

            Announce(overload ? "OVERLOAD!" : "DISCHARGE", overload ? new Color(255, 120, 60) : new Color(120, 230, 255));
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

            // Núcleo Inestable (Overcharge): the hotter you run, the harder you hit. (The old
            // tree's; it goes when the tree is rebuilt -- holding heat should give little.)
            if (HasEnergy("Overcharge"))
            {
                damage += HeatPercent / 100f * 0.20f;
            }
        }

        public override void ModifyWeaponCrit(Item item, ref float crit)
        {
            if (!IsActiveEnergyGunner() ||
                !IsEnergyWeapon(item) ||
                !item.DamageType
                    .CountsAsClass(DamageClass.Ranged))
            {
                return;
            }

            // (The old tree's; it goes when the tree is rebuilt.)
            if (Zone == 2 && HasEnergy("Particle Beam"))
            {
                crit += 8f;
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

            return 1f + EnergyDischargeRules.FireRateBonus(HeatPercent, EnergyDischargeRules.HotPercent);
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

        // Conductores de Plasma (Plasma Reactor): in the critical zone, shots pierce,
        // burn and grow. Read by EnergyGunnerGlobalProjectile. (The old tree's.)
        public bool ConductorsOfPlasma =>
            IsActiveEnergyGunner() && Zone == 2 && HasEnergy("Plasma Reactor");

        // Only real energy weapons heat. The pre-Hardmode prototypes and any vanilla gun stay
        // cold, so a promoted Energy Gunner feeds the Discharge purely with the energy arsenal.
        private static bool IsEnergyWeapon(Item item)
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

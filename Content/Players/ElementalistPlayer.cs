using Microsoft.Xna.Framework;

using ETERNIA;
using Terraria;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

using Eternia.Content.Globals;
using Eternia.Content.Particles;
using Eternia.Content.Passives;
using Eternia.Content.Progression;
using Eternia.Content.Souls;
using Eternia.Content.Systems;
using Eternia.Content.UI;

namespace Eternia.Content.Players
{
    // THE ELEMENTALIST: five elements, one at a time. The active element reshapes every magic
    // weapon (stats here; on-hit and projectile tweaks in ElementalAffinityGlobalProjectile /
    // ElementalAffinityGlobalItem); the mode key cycles it; every spell that costs mana fills
    // the CHARGE and raises that element's MASTERY; full, the skill key unleashes the element's
    // ULTIMATE. Numbers and words live in ElementalAttunement.
    //
    // Both keys were read in PostUpdate until 2026-09-24 -- for every copy of every Elementalist
    // on the client, so your Z ran the others' Ultimates on your screen (an Earthquake struck
    // from there) -- and the Ultimate had a key of its own (Z). The keys are read in
    // ProcessTriggers now, where only the owner reads them, and the Ultimate is the Class Skill.
    //
    // A failed press SAYS why (a silent key reads as "the key is broken"): on cooldown, not
    // enough charge.
    public class ElementalistPlayer : ModPlayer
    {
        // =================================================
        // ELEMENTS (Fire / Ice / Lightning / Wind / Earth)
        // =================================================

        // Casts made in each element: its MASTERY (a level every fifty, up to ten).
        public int FireAffinity;
        public int IceAffinity;
        public int LightningAffinity;
        public int WindAffinity;
        public int EarthAffinity;

        public int FireLevel => ElementalAttunement.LevelOf(FireAffinity);
        public int IceLevel => ElementalAttunement.LevelOf(IceAffinity);
        public int LightningLevel => ElementalAttunement.LevelOf(LightningAffinity);
        public int WindLevel => ElementalAttunement.LevelOf(WindAffinity);
        public int EarthLevel => ElementalAttunement.LevelOf(EarthAffinity);

        // Element indices: 0 Fire, 1 Ice, 2 Lightning, 3 Wind, 4 Earth.
        public int CurrentElement;

        // Hardmode switching mechanic: a short cooldown between swaps (reduced by the
        // Elemental Mastery nodes) and a temporary magic surge on swap (Momentum Shift).
        public int SwitchTimer;
        public int SurgeTimer;

        private const int BaseSwitchCooldown = 45; // 0.75s

        // =================================================
        // CHARGE (the Ultimate's fuel)
        // =================================================

        public float ElementCharge;

        public const int MaxElementCharge = 100;

        public bool ChargeFull => ElementCharge >= MaxElementCharge;

        public readonly string[] Elements =
        {
            "Fire",
            "Ice",
            "Lightning",
            "Wind",
            "Earth"
        };

        // --- Equipment hooks (reset every frame; the tree, sets and accessories re-apply them) --
        //   * AccSwitchCooldownCut -- ticks off the switch's rest;
        //   * AccSurgeBonusTicks   -- ticks on the swap surge;
        //   * AccChargeGain        -- every cast charges this much more (0.2 = a fifth);
        //   * AccChargeRegen       -- charge a second, filling on its own;
        //   * AccUltimateDamage    -- the Ultimate hits this much harder;
        //   * AccUltimateRadius    -- the Ultimate reaches this much further;
        //   * AccChargeKeep        -- charge an Ultimate leaves behind (never more than half).
        // The keys are read in ProcessTriggers, BEFORE this tick's ResetEffects: an Ultimate
        // fired there still sees the hooks the equipment set on the tick before.
        public int AccSwitchCooldownCut;
        public int AccSurgeBonusTicks;
        public float AccChargeGain;
        public float AccChargeRegen;
        public float AccUltimateDamage;
        public float AccUltimateRadius;
        public float AccChargeKeep;

        public override void ResetEffects()
        {
            AccSwitchCooldownCut = 0;
            AccSurgeBonusTicks = 0;
            AccChargeGain = 0f;
            AccChargeRegen = 0f;
            AccUltimateDamage = 0f;
            AccUltimateRadius = 0f;
            AccChargeKeep = 0f;
        }

        // =================================================
        // ELEMENTAL AFFINITY (the subclass mechanic)
        // While promoted, the active element modifies practically every magic weapon:
        // the on-hit / projectile effects live in ElementalAffinityGlobalProjectile and
        // ElementalAffinityGlobalItem; the passive stat effects live here.
        // =================================================

        public override void PostUpdateEquips()
        {
            if (!IsActiveElementalist())
            {
                return;
            }

            bool holdingMagic =
                Player.HeldItem != null &&
                Player.HeldItem.DamageType.CountsAsClass(DamageClass.Magic);

            switch (CurrentElement)
            {
                case 0: // Fire: more magic damage.
                    Player.GetDamage(DamageClass.Magic) += 0.12f;
                    break;

                case 3: // Wind: cheaper, faster casting.
                    Player.manaCost -= 0.15f;
                    Player.GetAttackSpeed(DamageClass.Magic) += 0.15f;
                    break;

                case 4: // Earth: defensive while wielding magic.
                    if (holdingMagic)
                    {
                        Player.statDefense += 12;
                        Player.noKnockback = true;
                    }
                    break;

                // Ice (1) and Lightning (2) are on-hit affinities (see the global
                // projectile), so they add no passive stat here.
            }

            // Momentum Shift's swap surge: a temporary magic-damage boost, and the body shows it.
            if (SurgeTimer > 0)
            {
                Player.GetDamage(DamageClass.Magic) += SurgeAmount();
                Player.armorEffectDrawShadowSubtle = true;
            }
        }

        // =================================================
        // POST UPDATE (the clocks, the body)
        // =================================================

        public override void PostUpdate()
        {
            if (!IsActiveElementalist())
            {
                return;
            }

            if (SwitchTimer > 0)
            {
                SwitchTimer--;
            }

            if (SurgeTimer > 0)
            {
                SurgeTimer--;
            }

            // The charge that fills on its own (the equipment's AccChargeRegen): the owner's, a
            // sixtieth of it a tick.
            if (Player.whoAmI == Main.myPlayer && AccChargeRegen > 0f)
            {
                GainCharge(AccChargeRegen / 60f);
            }

            // The owner's body carries a ready Ultimate: the element swirls around you.
            if (Player.whoAmI == Main.myPlayer && ChargeFull && Main.rand.NextBool(5))
            {
                Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, ElementDust(CurrentElement));
                d.noGravity = true;
                d.velocity = Main.rand.NextVector2Circular(1.5f, 1.5f);
                d.scale = 1.1f;
            }
        }

        // =================================================
        // THE KEYS: the mode key cycles, the skill key unleashes
        // =================================================

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (!IsActiveElementalist())
            {
                return;
            }

            if (EterniaKeybinds.ChangeNote.JustPressed)
            {
                TrySwitch();
            }

            if (EterniaKeybinds.SkillKey.JustPressed)
            {
                TryUltimate();
            }
        }

        // CHANGE ELEMENT (short cooldown; Elemental Mastery nodes speed it up)
        private void TrySwitch()
        {
            if (SwitchTimer > 0)
            {
                SoundEngine.PlaySound(SoundID.MenuTick, Player.position);
                return;
            }

            CurrentElement++;

            if (CurrentElement >= Elements.Length)
            {
                CurrentElement = 0;
            }

            SwitchTimer = SwitchCooldown();

            // Momentum Shift: a brief magic surge on swap.
            if (HasElementNode("Momentum Shift"))
            {
                SurgeTimer = SurgeDuration();

                CombatText.NewText(
                    Player.Hitbox,
                    Color.White,
                    "SURGE!"
                );
            }

            CombatText.NewText(
                Player.Hitbox,
                ElementColor(CurrentElement),
                Elements[CurrentElement]
            );

            ParticleBursts.Ring(Player.Center, ElementColor(CurrentElement), 6f, 40f, 16, 1);
        }

        public static Color ElementColor(int element)
        {
            return ElementalAttunement.ColorOf(element);
        }

        public static int ElementDust(int element)
        {
            return element switch
            {
                0 => DustID.Torch,
                1 => DustID.IceTorch,
                2 => DustID.Electric,
                3 => DustID.Cloud,
                4 => DustID.Dirt,
                _ => DustID.Torch
            };
        }

        public bool IsActiveElementalist()
        {
            var soul =
                Player.GetModPlayer<EterniaPlayer>();

            return soul.HasClassSoulNow &&
                soul.EffectiveSoul == SoulId.Mage &&
                Player.GetModPlayer<SubclassPlayer>().CurrentSubclass ==
                "Elementalist";
        }

        // Whether an element sub-branch node is invested. Used by the affinity globals
        // to supercharge the active element in Hardmode (longer burns, more arcs, etc.).
        public bool HasElementNode(string node)
        {
            var soul = Player.GetModPlayer<EterniaPlayer>();
            var stats = Player.GetModPlayer<EterniaStatsPlayer>();

            return stats.HasActivePassive(soul.ActiveSoul, node);
        }

        // Elemental Mastery (Hardmode): faster swaps + the swap surge.
        private int SwitchCooldown()
        {
            int cd = BaseSwitchCooldown;

            if (HasElementNode("Elemental Flux"))
            {
                cd -= 20;
            }

            if (HasElementNode("Grand Attunement"))
            {
                cd -= 15;
            }

            // Attunement accessories let you flow between elements faster.
            cd -= AccSwitchCooldownCut;

            // The elements stop resisting the change of hands:
            //   DEEPENED  (Plantera)  switching costs half as long.
            //   PERFECTED (Moon Lord) no cooldown at all -- you flow between all five freely,
            //                         which is the whole point of being an Elementalist.
            int tier = MechanicTier.Current();

            if (tier >= MechanicTier.Perfected)
            {
                return 0;
            }

            if (tier >= MechanicTier.Deepened)
            {
                cd /= 2;
            }

            return System.Math.Max(8, cd);
        }

        private int SurgeDuration()
        {
            return (HasElementNode("Grand Attunement") ? 300 : 180) + AccSurgeBonusTicks;
        }

        private float SurgeAmount()
        {
            return HasElementNode("Grand Attunement") ? 0.25f : 0.15f;
        }

        // =================================================
        // THE CHARGE AND THE MASTERY: every paid spell, any magic weapon
        // =================================================

        // Read when the mana is actually paid, not when the key is pressed -- a cast refused for
        // want of mana charges nothing. Until 2026-09-24 only the mod's own elemental bolts
        // charged (on hit), so a vanilla staff never reached an Ultimate, and the mastery grew
        // only from them too.
        public override void OnConsumeMana(Item item, int manaConsumed)
        {
            if (!IsActiveElementalist() || item == null || item.mana <= 0
                || !item.DamageType.CountsAsClass(DamageClass.Magic))
            {
                return;
            }

            GainAffinity(CurrentElement);
            GainCharge(ElementalAttunement.ChargeForCast(item.mana) * ChargeGain());
        }

        // How much more every cast charges: the equipment's share, and Primordial Tide's quarter.
        private float ChargeGain()
        {
            return 1f + AccChargeGain
                + (HasElementNode("Primordial Tide") ? ElementalAttunement.PrimordialTideCharge : 0f);
        }

        public bool GainCharge(float amount)
        {
            if (!IsActiveElementalist() || amount <= 0f)
            {
                return false;
            }

            bool wasFull = ChargeFull;

            ElementCharge = System.Math.Min(MaxElementCharge, ElementCharge + amount);

            // Full: a chime once, so the charge filling is heard as well as seen.
            if (!wasFull && ChargeFull && Player.whoAmI == Main.myPlayer)
            {
                SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.5f, Pitch = 0.1f }, Player.position);
            }

            return true;
        }

        // An Ultimate spends the charge; the equipment's AccChargeKeep leaves some behind, never
        // more than half (the next Ultimate is always earned by casting).
        public void ConsumeCharge()
        {
            ElementCharge = System.Math.Clamp(AccChargeKeep, 0f, MaxElementCharge / 2f);
        }

        // =================================================
        // AFFINITY (mastery)
        // =================================================

        public bool GainAffinity()
        {
            return GainAffinity(CurrentElement);
        }

        public bool GainAffinity(int element)
        {
            if (!IsActiveElementalist())
            {
                return false;
            }

            switch (element)
            {
                case 0:
                    FireAffinity++;
                    return true;

                case 1:
                    IceAffinity++;
                    return true;

                case 2:
                    LightningAffinity++;
                    return true;

                case 3:
                    WindAffinity++;
                    return true;

                case 4:
                    EarthAffinity++;
                    return true;
            }

            return false;
        }

        public int LevelOf(int element)
        {
            return element switch
            {
                0 => FireLevel,
                1 => IceLevel,
                2 => LightningLevel,
                3 => WindLevel,
                4 => EarthLevel,
                _ => 1,
            };
        }

        // =================================================
        // ELEMENT
        // =================================================

        public string GetCurrentElement()
        {
            return Elements[CurrentElement];
        }

        public override void SaveData(TagCompound tag)
        {
            tag["FireAffinity"] = FireAffinity;
            tag["IceAffinity"] = IceAffinity;
            tag["LightningAffinity"] = LightningAffinity;
            tag["WindAffinity"] = WindAffinity;
            tag["EarthAffinity"] = EarthAffinity;
            tag["CurrentElement"] = CurrentElement;
        }

        public override void LoadData(TagCompound tag)
        {
            FireAffinity =
                tag.ContainsKey("FireAffinity")
                    ? tag.GetInt("FireAffinity")
                    : 0;

            IceAffinity =
                tag.ContainsKey("IceAffinity")
                    ? tag.GetInt("IceAffinity")
                    : 0;

            LightningAffinity =
                tag.ContainsKey("LightningAffinity")
                    ? tag.GetInt("LightningAffinity")
                    : 0;

            WindAffinity =
                tag.ContainsKey("WindAffinity")
                    ? tag.GetInt("WindAffinity")
                    : 0;

            EarthAffinity =
                tag.ContainsKey("EarthAffinity")
                    ? tag.GetInt("EarthAffinity")
                    : 0;

            CurrentElement =
                tag.ContainsKey("CurrentElement")
                    ? tag.GetInt("CurrentElement")
                    : 0;

            if (CurrentElement < 0 ||
                CurrentElement >= Elements.Length)
            {
                CurrentElement = 0;
            }
        }

        // Death empties the charge and ends the surge: no Ultimate waiting at the spawn point.
        public override void Kill(double damage, int hitDirection, bool pvp, Terraria.DataStructures.PlayerDeathReason damageSource)
        {
            ElementCharge = 0f;
            SurgeTimer = 0;
        }

        // =================================================
        // THE ULTIMATE (the skill key, at a full charge)
        // =================================================

        private void TryUltimate()
        {
            var skill = Player.GetModPlayer<SkillPlayer>();

            if (!skill.CanUseSkill())
            {
                Announce("ON COOLDOWN", new Color(170, 170, 175));
                SoundEngine.PlaySound(SoundID.MenuTick, Player.position);
                return;
            }

            if (!ChargeFull)
            {
                Announce($"CHARGE {(int)ElementCharge}/{MaxElementCharge}", ElementColor(CurrentElement));
                SoundEngine.PlaySound(SoundID.MenuClose, Player.position);
                return;
            }

            Ultimate();
        }

        // The active element's Ultimate -- with the keystone CATACLYSM, all five at once: real
        // damage to everything around you, grown by each element's mastery and the tier, plus the
        // element's own effect. The owner strikes (the strikes sync themselves); every client plays
        // the ceremony.
        public void Ultimate()
        {
            int element = CurrentElement;
            int tier = MechanicTier.Current();
            bool cataclysm = HasElementNode(PassiveRegistry.KeystoneName("Elemental"));

            float reach = ElementalAttunement.UltimateRadius * ElementalAttunement.RadiusMult(tier) * (1f + AccUltimateRadius);
            float windReach = ReachOf(ElementalAttunement.Wind, reach);

            Player.GetModPlayer<SkillPlayer>().SetCooldown(ElementalAttunement.UltimateRest);
            ConsumeCharge();

            if (Player.whoAmI == Main.myPlayer)
            {
                // CATACLYSM: every element, each at its own mastery and 40% of its weight.
                float share = cataclysm ? ElementalAttunement.CataclysmShare : 1f;

                for (int e = 0; e < Elements.Length; e++)
                {
                    if (cataclysm || e == element)
                    {
                        Unleash(e, UltimateDamageOf(e, tier, share), ReachOf(e, reach));
                    }
                }
            }

            UltimateCeremony(element, cataclysm, reach, windReach);

            if (Player.whoAmI == Main.myPlayer)
            {
                ElementalAttunementUI.FireUltimate(element, tier, LevelOf(element), cataclysm, Player.Center);

                // The other clients see the same Ultimate on their copy of you (MP sync).
                if (Main.netMode == NetmodeID.MultiplayerClient)
                {
                    SendUltimate(Mod, Player.whoAmI, element, cataclysm, reach, windReach, ignoreClient: -1);
                }
            }
        }

        // An element's Ultimate damage: its own mastery and the tier, the equipment, and the share
        // of its weight it comes out at (all of it, or CATACLYSM's 40%).
        private int UltimateDamageOf(int element, int tier, float share)
        {
            return (int)(ElementalAttunement.UltimateDamage(LevelOf(element), tier) * (1f + AccUltimateDamage) * share);
        }

        // An element's reach: the Ultimate's, and Tempest Winds carries the Cyclone further.
        private float ReachOf(int element, float reach)
        {
            return element == ElementalAttunement.Wind && HasElementNode("Tempest Winds")
                ? reach * ElementalAttunement.TempestWindsReach
                : reach;
        }

        private void Unleash(int element, int damage, float radius)
        {
            switch (element)
            {
                case ElementalAttunement.Fire:
                    Inferno(damage, radius);
                    break;
                case ElementalAttunement.Ice:
                    Blizzard(damage, radius);
                    break;
                case ElementalAttunement.Lightning:
                    Thunderstorm(damage, radius);
                    break;
                case ElementalAttunement.Wind:
                    Cyclone(damage, radius);
                    break;
                default:
                    Earthquake(damage, radius);
                    break;
            }
        }

        // Everything the Ultimate can reach: hostile, hittable, not a critter.
        private bool InReach(NPC npc, float radius)
        {
            return npc.active && !npc.friendly && !npc.dontTakeDamage && !npc.CountsAsACritter
                && Vector2.Distance(Player.Center, npc.Center) <= radius;
        }

        private void Strike(NPC npc, int damage)
        {
            npc.SimpleStrikeNPC(damage, npc.Center.X < Player.Center.X ? -1 : 1, false, 0f, DamageClass.Magic);
        }

        // INFERNO: everything in reach struck and set ablaze with Hellfire. Pyromancer: 30% harder.
        private void Inferno(int damage, float radius)
        {
            if (HasElementNode("Pyromancer"))
            {
                damage = (int)(damage * ElementalAttunement.PyromancerInfernoMult);
            }

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!InReach(npc, radius))
                {
                    continue;
                }

                Strike(npc, damage);
                npc.AddBuff(BuffID.OnFire3, ElementalAttunement.InfernoBurnTicks);
            }
        }

        // BLIZZARD: everything in reach struck and frostbitten; lesser foes frozen solid, bosses
        // chilled deep. Absolute Zero: the freeze and the chill hold twice as long.
        private void Blizzard(int damage, float radius)
        {
            int hold = HasElementNode("Absolute Zero") ? ElementalAttunement.AbsoluteZeroHoldMult : 1;

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!InReach(npc, radius))
                {
                    continue;
                }

                Strike(npc, damage);
                npc.AddBuff(BuffID.Frostburn2, ElementalAttunement.BlizzardFrostbiteTicks);

                if (npc.boss)
                {
                    ElementalStatusGlobalNPC.Chill(npc, deep: true, ElementalAttunement.BlizzardChillTicks * hold);
                }
                else
                {
                    ElementalStatusGlobalNPC.Freeze(npc, ElementalAttunement.BlizzardFreezeTicks * hold);
                }
            }
        }

        // THUNDERSTORM: the nearest foes in reach, struck hard -- the single-target Ultimate.
        // Tempest: three more foes struck.
        private void Thunderstorm(int damage, float radius)
        {
            int count = ElementalAttunement.ThunderTargets
                + (HasElementNode("Tempest") ? ElementalAttunement.TempestExtraTargets : 0);

            var targets = new System.Collections.Generic.List<NPC>();

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (InReach(npc, radius))
                {
                    targets.Add(npc);
                }
            }

            targets.Sort((a, b) =>
                Vector2.DistanceSquared(Player.Center, a.Center).CompareTo(Vector2.DistanceSquared(Player.Center, b.Center)));

            int struck = (int)(damage * ElementalAttunement.ThunderMult);

            for (int i = 0; i < targets.Count && i < count; i++)
            {
                Strike(targets[i], struck);

                ParticleBursts.Flash(targets[i].Center, ElementColor(ElementalAttunement.Lightning), 1, 3, 12);
                ParticleBursts.Sparks(targets[i].Center, ElementColor(ElementalAttunement.Lightning), 12, 9f, 20);
            }
        }

        // CYCLONE: everything in reach struck; lesser foes blasted away and confused; you run
        // faster for a while. Tempest Winds: it reaches 25% further (ReachOf).
        private void Cyclone(int damage, float radius)
        {
            int struck = (int)(damage * ElementalAttunement.CycloneMult);

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!InReach(npc, radius))
                {
                    continue;
                }

                Strike(npc, struck);

                if (!npc.boss)
                {
                    Vector2 away = npc.Center - Player.Center;
                    npc.velocity = (away == Vector2.Zero ? Vector2.UnitX : Vector2.Normalize(away)) * ElementalAttunement.CycloneKnockback
                        + new Vector2(0f, -4f);
                    npc.netUpdate = true;
                    npc.AddBuff(BuffID.Confused, ElementalAttunement.CycloneConfuseTicks);
                }
            }

            Player.AddBuff(BuffID.Swiftness, ElementalAttunement.CycloneHasteTicks);
        }

        // EARTHQUAKE: everything in reach struck harder, its armour shattered. Tectonic: 30% harder.
        private void Earthquake(int damage, float radius)
        {
            float mult = ElementalAttunement.QuakeMult
                * (HasElementNode("Tectonic") ? ElementalAttunement.TectonicQuakeMult : 1f);

            int struck = (int)(damage * mult);

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!InReach(npc, radius))
                {
                    continue;
                }

                Strike(npc, struck);
                npc.AddBuff(BuffID.Ichor, ElementalAttunement.QuakeIchorTicks);
            }
        }

        // The world side of the Ultimate, on every client: the element's sound, the ring thrown
        // out to the Ultimate's own edge (you SEE the reach), the element's particles, the word.
        // CATACLYSM throws all five rings, one after another, and says its own name.
        private void UltimateCeremony(int element, bool cataclysm, float reach, float windReach)
        {
            if (cataclysm)
            {
                SoundEngine.PlaySound(SoundID.Item74 with { Volume = 0.9f, Pitch = -0.4f }, Player.Center);
                SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.7f, Pitch = -0.3f }, Player.Center);

                ParticleBursts.Flash(Player.Center, Color.White, 1, 6, 22);

                for (int e = 0; e < Elements.Length; e++)
                {
                    ElementBurst(e, e == ElementalAttunement.Wind ? windReach : reach, 24 + 6 * e, 12);
                }

                Announce(PassiveRegistry.KeystoneName("Elemental").ToUpperInvariant(), Color.White);
                return;
            }

            Color color = ElementColor(element);

            SoundStyle sound = element switch
            {
                ElementalAttunement.Fire => SoundID.Item74,
                ElementalAttunement.Ice => SoundID.Item28,
                ElementalAttunement.Lightning => SoundID.Item122,
                ElementalAttunement.Wind => SoundID.Item43,
                _ => SoundID.Item14,
            };

            SoundEngine.PlaySound(sound with { Volume = 0.9f, Pitch = -0.2f }, Player.Center);

            ParticleBursts.Flash(Player.Center, color, 1, 5, 18);
            ElementBurst(element, element == ElementalAttunement.Wind ? windReach : reach, 30, 24);

            Announce(ElementalAttunement.UltimateNames[element], color);
        }

        // One element's burst around you: its ring out to its reach, its sparks, its particles and
        // its dust.
        private void ElementBurst(int element, float radius, int ringLife, int amount)
        {
            Color color = ElementColor(element);

            ParticleBursts.Ring(Player.Center, color, 16f, radius, ringLife, 2);
            ParticleBursts.Sparks(Player.Center, color, amount, 12f, 30);

            if (element == ElementalAttunement.Earth)
            {
                ParticleBursts.Puff(Player.Center, new Color(120, 90, 60), 10, 50);
            }
            else if (element == ElementalAttunement.Wind)
            {
                ParticleBursts.Motes(Player.Center, color, 18, 40f, 40);
            }

            for (int i = 0; i < amount; i++)
            {
                Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, ElementDust(element));
                d.noGravity = true;
                d.velocity = Main.rand.NextVector2Circular(6f, 6f);
                d.scale = 1.3f;
            }
        }

        // --- Multiplayer: the Ultimate on every screen -----------------------------------------
        // The owner strikes (the strikes sync themselves) and sends the element, whether it was a
        // CATACLYSM, and the reach (the Cyclone's apart: Tempest Winds carries it further); the
        // server relays; every other copy plays the same ceremony. A remote copy never strikes.
        public static void SendUltimate(Mod mod, int who, int element, bool cataclysm, float reach, float windReach, int ignoreClient)
        {
            ModPacket packet = mod.GetPacket();
            packet.Write((byte)EterniaMessageType.ElementalUltimate);
            packet.Write((byte)who);
            packet.Write((byte)element);
            packet.Write(cataclysm);
            packet.Write(reach);
            packet.Write(windReach);
            packet.Send(-1, ignoreClient);
        }

        public void ReceiveUltimate(int element, bool cataclysm, float reach, float windReach)
        {
            if (Player.whoAmI == Main.myPlayer || element < 0 || element >= Elements.Length)
            {
                return;
            }

            CurrentElement = element;
            UltimateCeremony(element, cataclysm, reach, windReach);
        }

        // Dramatic = bigger, bolder combat text that flies up over the player -- impossible
        // to miss mid-fight, unlike the tiny default combat text.
        private void Announce(string text, Color color)
        {
            CombatText.NewText(Player.Hitbox, color, text, true);
        }
    }
}

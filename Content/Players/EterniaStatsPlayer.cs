using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using System.Collections.Generic;
using Eternia.Content.Passives;
using Eternia.Content.Progression;
using Eternia.Content.Souls;

namespace Eternia.Content.Players
{
    public class EterniaStatsPlayer : ModPlayer
    {
        // =====================================================
        // PLAYER STATS
        // =====================================================

        public int Vitality;
        public int Power;
        public int Precision;
        public int Agility;
        public int Focus;

        // Damage per Power point. 0.3% at first; halved to 0.15% on 2026-07-16 when the owner
        // felt 38 points (+11.4%) was too much too soon; raised to 0.25% on 2026-09-12 when,
        // at 42 points (+6.3%), it did not move an 11-damage sword's tooltip by a full point
        // and he could not tell it did anything. PowerTooltipGlobalItem prints it on weapons.
        // The number itself lives in StatCatalog since 2026-09-17; this is its old address.
        public const float PowerDamagePerPoint = StatCatalog.PowerDamagePerPoint;
         
        // =====================================================
        // WARRIOR AFFINITIES
        // =====================================================

        public int BleedAffinity;
        public int ComboAffinity;
        public int DefenseAffinity;
        public int PrecisionAffinity;
        public int RageAffinity;
        public int ControlAffinity;
        
        public int EnergyAffinity;
        public int BowAffinity;
        public int GunAffinity;
        public int MusicAffinity;
        
        public int ElementalAffinity;
        public int CurseAffinity;
        public int InfinityAffinity;
        public int ArcaneAffinity;
        
        public int BeastAffinity;
        public int FusionAffinity;
        public int TechAffinity;
        public int ShadowAffinity;
        
        
        public bool HasPassive(string passiveName)
        {
            return UnlockedPassives.Contains(passiveName);
        }

        // Small themed bonus per affinity point (capped), so filling a branch with
        // minor nodes is worthwhile. Notable nodes add their own effects on top.
        private void ApplyAffinityMastery()
        {
            // Warrior
            Player.GetDamage(DamageClass.Melee) += AffinityCap(BleedAffinity) * 0.0018f;
            Player.GetAttackSpeed(DamageClass.Melee) += AffinityCap(ComboAffinity) * 0.0012f;
            Player.statDefense += AffinityCap(DefenseAffinity) / 12;
            Player.GetCritChance(DamageClass.Melee) += AffinityCap(PrecisionAffinity) * 0.12f;
            Player.GetDamage(DamageClass.Melee) += AffinityCap(RageAffinity) * 0.0018f;
            Player.GetKnockback(DamageClass.Melee) += AffinityCap(ControlAffinity) * 0.03f;

            // Ranger
            Player.GetDamage(DamageClass.Ranged) += AffinityCap(EnergyAffinity) * 0.0018f;
            Player.GetCritChance(DamageClass.Ranged) += AffinityCap(BowAffinity) * 0.12f;
            Player.GetAttackSpeed(DamageClass.Ranged) += AffinityCap(GunAffinity) * 0.0012f;
            Player.moveSpeed += AffinityCap(MusicAffinity) * 0.0015f;

            // Mage
            Player.GetDamage(DamageClass.Magic) += AffinityCap(ElementalAffinity) * 0.0018f;
            Player.GetDamage(DamageClass.Magic) += AffinityCap(CurseAffinity) * 0.0018f;
            Player.statManaMax2 += AffinityCap(InfinityAffinity) / 4;
            Player.manaRegenBonus += AffinityCap(ArcaneAffinity) / 8;

            // Summoner
            Player.GetDamage(DamageClass.Summon) += AffinityCap(BeastAffinity) * 0.0018f;
            Player.GetAttackSpeed(DamageClass.Summon) += AffinityCap(FusionAffinity) * 0.0012f;
            // Tech: armor penetration for the summons (2026-12-10). It was summon CRIT -- and summons
            // never land a crit.
            Player.GetArmorPenetration(DamageClass.Summon) += AffinityCap(TechAffinity) / 10;
            Player.GetDamage(DamageClass.Summon) += AffinityCap(ShadowAffinity) * 0.0018f;
        }

        // Cap high enough that a fully-invested branch keeps contributing. A full
        // branch now grants ~86 affinity (notables ~63 + ~10 minors x2 + keystone 3),
        // so a cap of 100 means no invested point is ever wasted. (With the old caps
        // of 40/75 the notables alone capped it out and the minor nodes gave nothing.)
        private static int AffinityCap(int affinity)
        {
            return System.Math.Min(affinity, 100);
        }

        public bool HasActivePassive(
            SoulId activeSoul,
            string passiveName)
        {
            return HasPassive(passiveName) &&
                PassiveRegistry.IsPassiveAllowedForSoul(activeSoul, passiveName);
        }
        
        // =====================================================
        // UNLOCKED PASSIVES
        // =====================================================

        public List<string> UnlockedPassives =
            new List<string>();

        // =====================================================
        // AVAILABLE POINTS
        // =====================================================

        public int StatPoints;

        // =====================================================
        // INITIALIZE
        // =====================================================

        public override void Initialize()
        {
            Vitality = 0;
            Power = 0;
            Precision = 0;
            Agility = 0;
            Focus = 0;

            StatPoints = 0;
        }

        // =====================================================
        // APPLY STATS
        // =====================================================

        public override void PostUpdateEquips()
        {
            // =================================================
            // THE FIVE STATS -- the maths lives in StatCatalog, once, next to the words the
            // panel prints (2026-09-17: it was written here AND twice in the panel).
            // =================================================

            foreach (StatDefinition stat in StatCatalog.All)
            {
                stat.Apply(Player, StatCatalog.PointsIn(this, stat.Id));
            }

            var soulPlayer =
                Player.GetModPlayer<EterniaPlayer>();

            if (!soulPlayer.HasClassSoulNow)
            {
                return;
            }

            // Generic affinity mastery: every point of affinity gives a small THEMED
            // bonus, so minor "path" nodes (which just grant affinity) still matter.
            ApplyAffinityMastery();

            // =====================================================
            // WARRIOR PASSIVES
            // =====================================================
            // Sword Mastery

            if (HasActivePassive(soulPlayer.ActiveSoul, "Sword Mastery"))
            {
                Player.GetDamage(DamageClass.Melee) += 0.05f;
            }

            // Blood Flow

            if (HasActivePassive(soulPlayer.ActiveSoul, "Blood Flow"))
            {
                Player.GetArmorPenetration(DamageClass.Melee) += 3;
            }

            // Combo-branch nodes (Combo Instinct, Flow State, Perfect Rhythm, Rapid
            // Blows, Unbroken Chain, Thousand Cuts) no longer grant flat stats here;
            // they modify the Peleador's Combo instead (see FighterPlayer).

            // Shield Training

            if (HasActivePassive(soulPlayer.ActiveSoul, "Shield Training"))
            {
                Player.statDefense += 2;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Iron Wall"))
            {
                Player.statDefense += 4;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Fortress Body"))
            {
                Player.endurance += 0.06f;
            }

           // Precision Flow

            if (HasActivePassive(soulPlayer.ActiveSoul, "Precision Flow"))
            {
                Player.yoyoString = true;
            }

            // Blood Rage

            if (HasActivePassive(soulPlayer.ActiveSoul, "Blood Rage"))
            {
                if (Player.statLife < Player.statLifeMax2 * 0.35f)
                {
                    Player.GetDamage(DamageClass.Melee) += 0.12f;
                }
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Savage Fury"))
            {
                if (Player.statLife < Player.statLifeMax2 * 0.50f)
                {
                    Player.GetAttackSpeed(DamageClass.Melee) += 0.10f;
                }
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Last Stand"))
            {
                if (Player.statLife < Player.statLifeMax2 * 0.25f)
                {
                    Player.GetDamage(DamageClass.Melee) += 0.20f;
                }
            }

            // Heavy Impact

            if (HasActivePassive(soulPlayer.ActiveSoul, "Heavy Impact"))
            {
                Player.GetKnockback(DamageClass.Melee) += 1.5f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Hemorrhage"))
            {
                Player.GetDamage(DamageClass.Melee) += 0.08f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Crimson Reaper"))
            {
                Player.GetCritChance(DamageClass.Melee) += 10f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Bulwark"))
            {
                Player.statDefense += 5;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Unbreakable"))
            {
                Player.endurance += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Keen Edge"))
            {
                Player.GetCritChance(DamageClass.Melee) += 8f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Lethal Precision"))
            {
                Player.GetDamage(DamageClass.Melee) += 0.12f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Berserk Momentum"))
            {
                Player.GetAttackSpeed(DamageClass.Melee) += 0.06f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Undying Wrath"))
            {
                Player.GetDamage(DamageClass.Melee) += 0.10f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Crushing Blows"))
            {
                Player.GetDamage(DamageClass.Melee) += 0.08f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Overwhelming Force"))
            {
                Player.GetKnockback(DamageClass.Melee) += 2f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Aegis"))
            {
                Player.statDefense += 5;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Stonewall"))
            {
                Player.endurance += 0.04f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Last Bastion"))
            {
                Player.statLifeMax2 += 20;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Pinpoint"))
            {
                Player.GetCritChance(DamageClass.Melee) += 8f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Exploit Weakness"))
            {
                Player.GetDamage(DamageClass.Melee) += 0.10f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Perfect Aim"))
            {
                Player.GetArmorPenetration(DamageClass.Melee) += 5;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Bloodlust"))
            {
                Player.GetDamage(DamageClass.Melee) += 0.08f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Frenzy"))
            {
                Player.GetAttackSpeed(DamageClass.Melee) += 0.06f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Reckless Assault"))
            {
                Player.GetCritChance(DamageClass.Melee) += 10f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Stagger"))
            {
                Player.GetKnockback(DamageClass.Melee) += 2f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Brutal Force"))
            {
                Player.GetDamage(DamageClass.Melee) += 0.08f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Shockwave"))
            {
                Player.GetArmorPenetration(DamageClass.Melee) += 4;
            }

            // =====================================================
            // RANGER PASSIVES
            // =====================================================

            // The Energy branch (2026-12-05, the Energy Gunner pass, D-051): the plain Ranger share
            // of each node. Their other half -- the turn of the Discharge each one gives the Energy
            // Gunner -- is read by name in EnergyShooterPlayer.ApplyBranch. (The old eight nodes are
            // retired; "Overcharge" below, in the Mage's block, is the Infinity branch's own.)
            if (HasActivePassive(soulPlayer.ActiveSoul, "Heat Sink"))
            {
                Player.GetDamage(DamageClass.Ranged) += 0.04f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Capacitor"))
            {
                Player.GetAttackSpeed(DamageClass.Ranged) += 0.04f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Focused Lens"))
            {
                Player.GetCritChance(DamageClass.Ranged) += 10f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Thermal Feedback"))
            {
                Player.GetDamage(DamageClass.Ranged) += 0.06f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Overclock"))
            {
                Player.GetAttackSpeed(DamageClass.Ranged) += 0.08f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Refractory Lining"))
            {
                Player.statDefense += 6;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Expanded Core"))
            {
                Player.GetDamage(DamageClass.Ranged) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Scorch"))
            {
                Player.GetCritChance(DamageClass.Ranged) += 10f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Afterglow"))
            {
                Player.GetDamage(DamageClass.Ranged) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Long Exposure"))
            {
                Player.GetDamage(DamageClass.Ranged) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Chain Reaction"))
            {
                Player.statLifeMax2 += 20;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Red Zone"))
            {
                Player.GetCritChance(DamageClass.Ranged) += 4f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Plasma Conduits"))
            {
                Player.GetArmorPenetration(DamageClass.Ranged) += 5;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Emergency Vent"))
            {
                Player.statLifeMax2 += 20;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Overload Coil"))
            {
                Player.GetDamage(DamageClass.Ranged) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Lingering Charge"))
            {
                Player.GetCritChance(DamageClass.Ranged) += 4f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Burning Ground"))
            {
                Player.GetDamage(DamageClass.Ranged) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Pressure Valve"))
            {
                Player.statLifeMax2 += 20;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Twin Coils"))
            {
                Player.GetDamage(DamageClass.Ranged) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Bow Precision"))
            {
                Player.GetAttackSpeed(DamageClass.Ranged) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Eagle Eye"))
            {
                Player.GetCritChance(DamageClass.Ranged) += 10f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Hunter Instinct"))
            {
                Player.arrowDamage += 0.15f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Quick Trigger"))
            {
                Player.GetAttackSpeed(DamageClass.Ranged) += 0.04f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Rapid Chamber"))
            {
                Player.GetAttackSpeed(DamageClass.Ranged) += 0.08f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Deadshot"))
            {
                Player.GetCritChance(DamageClass.Ranged) += 12f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Musical Soul"))
            {
                Player.moveSpeed += 0.03f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Resonance"))
            {
                Player.endurance += 0.02f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Symphony Master"))
            {
                Player.GetDamage(DamageClass.Generic) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Piercing Shot"))
            {
                Player.GetArmorPenetration(DamageClass.Ranged) += 5;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Storm of Arrows"))
            {
                Player.GetAttackSpeed(DamageClass.Ranged) += 0.10f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Hair Trigger"))
            {
                Player.GetAttackSpeed(DamageClass.Ranged) += 0.08f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Bullet Storm"))
            {
                Player.GetDamage(DamageClass.Ranged) += 0.12f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Battle Hymn"))
            {
                Player.moveSpeed += 0.04f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Grand Finale"))
            {
                Player.GetDamage(DamageClass.Generic) += 0.08f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Marksman"))
            {
                Player.GetDamage(DamageClass.Ranged) += 0.08f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "True Flight"))
            {
                Player.GetCritChance(DamageClass.Ranged) += 8f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Volley"))
            {
                Player.GetAttackSpeed(DamageClass.Ranged) += 0.08f;
            }

            // The Bow branch's back half (2026-10-02, the Archer pass): the plain Ranger share of each
            // node. Their other half -- the turn of the hunt each one gives the promoted Archer -- is
            // read by name in ArcherPlayer and ArcherGlobalProjectile.
            if (HasActivePassive(soulPlayer.ActiveSoul, "Hunter's Mark"))
            {
                Player.GetDamage(DamageClass.Ranged) += 0.06f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Tracker"))
            {
                Player.GetCritChance(DamageClass.Ranged) += 4f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Steady Hands"))
            {
                Player.statDefense += 4;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Keen Talons"))
            {
                Player.GetArmorPenetration(DamageClass.Ranged) += 5;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Long Watch"))
            {
                Player.GetDamage(DamageClass.Ranged) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Tireless Pursuit"))
            {
                Player.statLifeMax2 += 20;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Exposed Prey"))
            {
                Player.GetArmorPenetration(DamageClass.Ranged) += 5;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Full Draw"))
            {
                Player.GetDamage(DamageClass.Ranged) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Flurry"))
            {
                Player.GetCritChance(DamageClass.Ranged) += 4f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Unblinking"))
            {
                Player.statLifeMax2 += 20;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Sky Sovereign"))
            {
                Player.GetDamage(DamageClass.Ranged) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Full Auto"))
            {
                Player.GetAttackSpeed(DamageClass.Ranged) += 0.08f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Armor Piercing"))
            {
                Player.GetArmorPenetration(DamageClass.Ranged) += 5;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Executioner"))
            {
                Player.GetCritChance(DamageClass.Ranged) += 10f;
            }

            // The Gun branch's back half (2026-10-07, the Gunslinger pass): the plain Ranger share
            // of each node, the Bow's back half's numbers. Their other half -- the turn of the weak
            // points each one gives the Gunslinger -- is read by name in GunslingerPlayer and
            // WeakPointGlobalProjectile.
            if (HasActivePassive(soulPlayer.ActiveSoul, "Hamstring"))
            {
                Player.GetDamage(DamageClass.Ranged) += 0.06f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Trick Shot"))
            {
                Player.GetCritChance(DamageClass.Ranged) += 4f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Steady Aim"))
            {
                Player.statDefense += 4;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Second Wound"))
            {
                Player.GetArmorPenetration(DamageClass.Ranged) += 5;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Powder Keg"))
            {
                Player.GetDamage(DamageClass.Ranged) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Marked for Death"))
            {
                Player.statLifeMax2 += 20;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Jammed"))
            {
                Player.GetArmorPenetration(DamageClass.Ranged) += 5;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Dead Man's Hand"))
            {
                Player.GetDamage(DamageClass.Ranged) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Ricochet"))
            {
                Player.GetCritChance(DamageClass.Ranged) += 4f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Hammer Back"))
            {
                Player.statLifeMax2 += 20;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "High Noon"))
            {
                Player.GetDamage(DamageClass.Ranged) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Encore"))
            {
                Player.moveSpeed += 0.04f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "War Anthem"))
            {
                Player.GetDamage(DamageClass.Generic) += 0.06f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Crescendo"))
            {
                Player.GetDamage(DamageClass.Ranged) += 0.08f;
            }

            // =====================================================
            // MAGE PASSIVES
            // =====================================================

            // --- The Elemental branch's plain Mage share: it works for any Mage, before the
            //     promotion too. What each node does to the Elementalist's ONE element (2026-10-01:
            //     the chain fed most) lives in ElementalistPlayer and the affinity globals ---
            if (HasActivePassive(soulPlayer.ActiveSoul, "Elemental Flux"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.04f;
            }
            // Fire
            if (HasActivePassive(soulPlayer.ActiveSoul, "Kindling"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.06f;
            }
            if (HasActivePassive(soulPlayer.ActiveSoul, "Ember Fury"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.08f;
            }
            if (HasActivePassive(soulPlayer.ActiveSoul, "Pyromancer"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.10f;
            }
            if (HasActivePassive(soulPlayer.ActiveSoul, "Wildfire"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.08f;
            }
            // Water (Ice's chain until 2026-10-01)
            if (HasActivePassive(soulPlayer.ActiveSoul, "Ripple"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.06f;
            }
            if (HasActivePassive(soulPlayer.ActiveSoul, "Undertow"))
            {
                Player.GetCritChance(DamageClass.Magic) += 10f;
            }
            if (HasActivePassive(soulPlayer.ActiveSoul, "Frozen Tide"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.08f;
            }
            if (HasActivePassive(soulPlayer.ActiveSoul, "Tidecaller"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.08f;
            }
            // Wind
            if (HasActivePassive(soulPlayer.ActiveSoul, "Zephyr"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.05f;
                Player.manaCost -= 0.05f;
            }
            if (HasActivePassive(soulPlayer.ActiveSoul, "Gale Force"))
            {
                Player.manaCost -= 0.10f;
            }
            if (HasActivePassive(soulPlayer.ActiveSoul, "Tempest Winds"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.12f;
            }
            if (HasActivePassive(soulPlayer.ActiveSoul, "Eye of the Storm"))
            {
                Player.GetCritChance(DamageClass.Magic) += 8f;
            }
            // Earth
            if (HasActivePassive(soulPlayer.ActiveSoul, "Stone Skin"))
            {
                Player.statDefense += 5;
            }
            if (HasActivePassive(soulPlayer.ActiveSoul, "Tremor"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.08f;
            }
            if (HasActivePassive(soulPlayer.ActiveSoul, "Tectonic"))
            {
                Player.statDefense += 8;
                Player.GetDamage(DamageClass.Magic) += 0.10f;
            }
            if (HasActivePassive(soulPlayer.ActiveSoul, "Mountain Heart"))
            {
                Player.statDefense += 6;
            }

            // The merge (2026-10-01): its plain Mage share; the surge the infusion leaves is read by
            // ElementalistPlayer.
            if (HasActivePassive(soulPlayer.ActiveSoul, "Elemental Surge"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.06f;
            }

            // The skill's node (2026-09-24): its plain Mage share; the faster Link is read by
            // ElementalistPlayer.
            if (HasActivePassive(soulPlayer.ActiveSoul, "Primordial Tide"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.08f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Dark Ritual"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.03f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Forbidden Hex"))
            {
                Player.GetArmorPenetration(DamageClass.Magic) += 4;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Cursed Blood"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.15f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Infinite Pages"))
            {
                Player.manaCost -= 0.04f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Endless Wisdom"))
            {
                Player.statManaMax2 += 10;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Limit Break"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.15f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Arcane Melody"))
            {
                Player.manaRegenBonus += 2;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Mystic Chorus"))
            {
                Player.manaRegenBonus += 4;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Grand Orchestra"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.10f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Withering Curse"))
            {
                Player.GetArmorPenetration(DamageClass.Magic) += 5;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Doom Bringer"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.12f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Boundless Mana"))
            {
                Player.statManaMax2 += 15;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Eternal Flow"))
            {
                Player.manaCost -= 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Harmonic Field"))
            {
                Player.manaRegenBonus += 4;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Celestial Symphony"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.10f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Soul Rot"))
            {
                Player.GetArmorPenetration(DamageClass.Magic) += 5;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Blight"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.08f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Malediction"))
            {
                Player.GetCritChance(DamageClass.Magic) += 8f;
            }

            // The Curse branch's back half (2026-09-24): the plain Mage share of each node. Their
            // other half -- the turn of the loop each one gives the promoted Cursed Mage -- is
            // read by name in CursedMagePlayer, the way the Infinity branch's is read by
            // InfinityMagePlayer.
            if (HasActivePassive(soulPlayer.ActiveSoul, "Hex Weaver"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.03f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Lingering Hex"))
            {
                Player.GetArmorPenetration(DamageClass.Magic) += 4;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Unholy Vigor"))
            {
                Player.statLifeMax2 += 20;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Black Sacrament"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.08f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Grave Tithe"))
            {
                Player.GetCritChance(DamageClass.Magic) += 4f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Cataclysmic Pact"))
            {
                Player.GetArmorPenetration(DamageClass.Magic) += 5;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Widening Doom"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Profane Ward"))
            {
                Player.statDefense += 4;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Dark Reprieve"))
            {
                Player.statLifeMax2 += 20;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Residual Malice"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Sovereign of Ruin"))
            {
                Player.GetCritChance(DamageClass.Magic) += 4f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Mana Font"))
            {
                Player.statManaMax2 += 15;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Overflow"))
            {
                Player.manaCost -= 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Infinite Well"))
            {
                Player.manaRegenBonus += 4;
            }

            // The Infinity branch's back half (2026-09-23): the plain Mage share of each node.
            // Their other half -- the turn of the loop each one gives the promoted Infinity
            // Mage -- is read by name in InfinityMagePlayer, the way the Defense branch's is
            // read by GuardianPlayer.
            if (HasActivePassive(soulPlayer.ActiveSoul, "Spellweaver"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.03f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Deep Reservoir"))
            {
                Player.statManaMax2 += 10;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Font of Power"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.08f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Surging Well"))
            {
                Player.manaRegenBonus += 3;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Arcane Momentum"))
            {
                Player.manaCost -= 0.04f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Long Burn"))
            {
                Player.statManaMax2 += 10;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Overcharge"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Twin Cast"))
            {
                Player.GetCritChance(DamageClass.Magic) += 4f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Wellspring"))
            {
                Player.statManaMax2 += 15;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Residual Charge"))
            {
                Player.manaCost -= 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Second Wind"))
            {
                Player.manaRegenBonus += 4;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Astral Resonance"))
            {
                Player.manaRegenBonus += 4;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Ley Line"))
            {
                Player.GetDamage(DamageClass.Magic) += 0.08f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Cosmic Chord"))
            {
                Player.statManaMax2 += 25;
            }

            // =====================================================
            // SUMMONER PASSIVES
            // =====================================================

            // The Fusion branch (2026-12-06, the Advanced Summoner pass, D-052): the plain Summoner
            // share of each node ("whip speed" is summon attack speed: in tModLoader only whips use
            // it). Their other half -- the turn of the bar or the Ascension each one gives the
            // Advanced Summoner, and its four minion slots -- is read by name in
            // AdvancedSummonerPlayer.ApplyBranch. (The old eight nodes are retired.)
            if (HasActivePassive(soulPlayer.ActiveSoul, "Rallying Cry"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.04f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Herald's Mark"))
            {
                Player.GetAttackSpeed(DamageClass.Summon) += 0.06f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Swelling Ranks"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.04f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Judgment"))
            {
                Player.whipRangeMultiplier += 0.10f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Bright Halo"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Deep Echo"))
            {
                Player.GetKnockback(DamageClass.Summon) += 0.25f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Far Echo"))
            {
                Player.maxTurrets += 1;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Gathering Host"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.04f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Short Vigil"))
            {
                Player.statLifeMax2 += 20;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Exaltation"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Fading Glory"))
            {
                Player.GetAttackSpeed(DamageClass.Summon) += 0.06f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Rippling Echo"))
            {
                Player.GetArmorPenetration(DamageClass.Summon) += 5;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Rising Host"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.04f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Echoing Lash"))
            {
                Player.statDefense += 6;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Unbroken Command"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Choir of Echoes"))
            {
                Player.statLifeMax2 += 20;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Endless Chorus"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Countless Host"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.04f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "First Light"))
            {
                Player.statLifeMax2 += 20;
            }

            // The Beast branch (2026-12-08, the Beast Tamer pass, D-053 step 6): the plain Summoner share
            // of each node. Their other half -- the turn of taming, life, healing, Ferocity or the PRIMAL
            // FORM each one gives the Beast Tamer, and its four minion slots -- is read by name in
            // BeastTamerPlayer.ApplyBranch. (The old eight nodes are retired.)
            if (HasActivePassive(soulPlayer.ActiveSoul, "Scent of Blood"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.04f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Gentle Hand"))
            {
                Player.GetAttackSpeed(DamageClass.Summon) += 0.06f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Growing Pack"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.04f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Mending Lash"))
            {
                Player.whipRangeMultiplier += 0.10f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Thick Hide"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Primal Might"))
            {
                Player.GetKnockback(DamageClass.Summon) += 0.25f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Patient Hunter"))
            {
                Player.maxTurrets += 1;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Den of Many"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.04f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Lingering Rage"))
            {
                Player.statLifeMax2 += 20;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Feast of Prey"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Long Hunt"))
            {
                Player.GetAttackSpeed(DamageClass.Summon) += 0.06f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Deep Wounds"))
            {
                Player.GetArmorPenetration(DamageClass.Summon) += 5;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Great Pack"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.04f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Will to Live"))
            {
                Player.statDefense += 6;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Ironhide Form"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Seasoned Pack"))
            {
                Player.statLifeMax2 += 20;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Swift Return"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Boundless Pack"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.04f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Alpha's Call"))
            {
                Player.statLifeMax2 += 20;
            }

            // The Tech branch (2026-12-10, the Tech Summoner pass, D-054 step 5): the plain Summoner share
            // of each node. Their other half -- the turn of the scrap, the plates, the suit, its weapon or
            // its turrets each one gives the Tech Summoner, and its four minion slots -- is read by name in
            // TechSummonerPlayer.ApplyBranch. (The old eight nodes are retired.)
            if (HasActivePassive(soulPlayer.ActiveSoul, "Salvage Protocol"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.04f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Targeting Uplink"))
            {
                Player.GetAttackSpeed(DamageClass.Summon) += 0.06f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Spare Chassis"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.04f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Reinforced Plating"))
            {
                Player.whipRangeMultiplier += 0.10f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Calibrated Arms"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Extended Frame"))
            {
                Player.GetKnockback(DamageClass.Summon) += 0.25f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Field Repairs"))
            {
                Player.maxTurrets += 1;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Hangar Bay"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.04f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Quick Release"))
            {
                Player.statLifeMax2 += 20;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Turret Servos"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Rapid Cycling"))
            {
                Player.GetAttackSpeed(DamageClass.Summon) += 0.06f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Reactive Armor"))
            {
                Player.GetArmorPenetration(DamageClass.Summon) += 5;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Assembly Line"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.04f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Self-Repair"))
            {
                Player.statDefense += 6;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Full Load"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Steady Arms"))
            {
                Player.statLifeMax2 += 20;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Scrap Furnace"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Grand Hangar"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.04f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Final Plate"))
            {
                Player.statLifeMax2 += 20;
            }




            if (HasActivePassive(soulPlayer.ActiveSoul, "Necrotic Pact"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.05f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Bone Conduit"))
            {
                Player.maxMinions += 1;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Grave Legion"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.15f;
            }



            if (HasActivePassive(soulPlayer.ActiveSoul, "Soul Harvest"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.08f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Legion of the Dead"))
            {
                Player.maxMinions += 1;
            }




            if (HasActivePassive(soulPlayer.ActiveSoul, "Dark Communion"))
            {
                Player.GetDamage(DamageClass.Summon) += 0.08f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Wraith Form"))
            {
                Player.GetCritChance(DamageClass.Summon) += 8f;
            }

            if (HasActivePassive(soulPlayer.ActiveSoul, "Undying Horde"))
            {
                Player.maxMinions += 1;
            }
        }

        // =====================================================
        // SAVE DATA
        // =====================================================

        public override void SaveData(TagCompound tag)
        {
            tag["Vitality"] = Vitality;
            tag["Power"] = Power;
            tag["Precision"] = Precision;
            tag["Agility"] = Agility;
            tag["Focus"] = Focus;
            // WARRIOR
            tag["BleedAffinity"] = BleedAffinity;
            tag["ComboAffinity"] = ComboAffinity;
            tag["DefenseAffinity"] = DefenseAffinity;
            tag["PrecisionAffinity"] = PrecisionAffinity;
            tag["RageAffinity"] = RageAffinity;
            tag["ControlAffinity"] = ControlAffinity;
            // RANGER
            tag["EnergyAffinity"] = EnergyAffinity;
            tag["BowAffinity"] = BowAffinity;
            tag["GunAffinity"] = GunAffinity;
            tag["MusicAffinity"] = MusicAffinity;
            // MAGE
            tag["ElementalAffinity"] = ElementalAffinity;
            tag["CurseAffinity"] = CurseAffinity;
            tag["InfinityAffinity"] = InfinityAffinity;
            tag["ArcaneAffinity"] = ArcaneAffinity;
            // SUMMONER
            tag["BeastAffinity"] = BeastAffinity;
            tag["FusionAffinity"] = FusionAffinity;
            tag["TechAffinity"] = TechAffinity;
            tag["ShadowAffinity"] = ShadowAffinity;
            
            tag["UnlockedPassives"] = UnlockedPassives;

            tag["StatPoints"] = StatPoints;
        }

        // =====================================================
        // LOAD DATA
        // =====================================================

        public override void LoadData(TagCompound tag)
        {
            Vitality = tag.GetInt("Vitality");
            Power = tag.GetInt("Power");
            Precision = tag.GetInt("Precision");
            Agility = tag.GetInt("Agility");
            Focus = tag.GetInt("Focus");
            // WARRIOR
            BleedAffinity = tag.GetInt("BleedAffinity");
            ComboAffinity = tag.GetInt("ComboAffinity");
            DefenseAffinity = tag.GetInt("DefenseAffinity");
            PrecisionAffinity = tag.GetInt("PrecisionAffinity");
            RageAffinity = tag.GetInt("RageAffinity");
            ControlAffinity = tag.GetInt("ControlAffinity");
            // RANGER
            EnergyAffinity = tag.GetInt("EnergyAffinity");
            BowAffinity = tag.GetInt("BowAffinity");
            GunAffinity = tag.GetInt("GunAffinity");
            MusicAffinity = tag.GetInt("MusicAffinity");
            // MAGE
            ElementalAffinity = tag.GetInt("ElementalAffinity");
            CurseAffinity = tag.GetInt("CurseAffinity");
            InfinityAffinity = tag.GetInt("InfinityAffinity");
            ArcaneAffinity = tag.GetInt("ArcaneAffinity");
            // SUMMONER
            BeastAffinity = tag.GetInt("BeastAffinity");
            FusionAffinity = tag.GetInt("FusionAffinity");
            TechAffinity = tag.GetInt("TechAffinity");
            ShadowAffinity = tag.GetInt("ShadowAffinity");
            
            if (tag.ContainsKey("UnlockedPassives"))
            {
                UnlockedPassives =
                    new List<string>(
                        tag.Get<List<string>>("UnlockedPassives")
                    );

                // Renamed nodes (PassiveRegistry.RenamedPassives) take their new name first.
                if (PassiveRegistry.ApplyRenames(UnlockedPassives) > 0)
                {
                    Mod.Logger.Info($"[save] {Player.name}: renamed passives moved to their new names");
                }

                // Retired nodes (PassiveRegistry.RetiredPassives) leave the list here, and
                // their cost is owed back. The points live in EterniaLevelPlayer, which loads
                // separately, so the refund waits for OnEnterWorld.
                var dropped = new List<string>();
                pendingPassiveRefund += PassiveRegistry.DropRetired(UnlockedPassives, dropped);

                foreach (string name in dropped)
                {
                    Mod.Logger.Info($"[save] {Player.name}: retired passive '{name}' dropped, its cost refunded");
                }

                // Nodes of a branch whose subclass is still being built (D-061) leave too, at
                // their cost: that path is closed until it ships.
                var closed = new List<string>();
                pendingPassiveRefund += PassiveRegistry.DropClosed(UnlockedPassives, closed);

                foreach (string name in closed)
                {
                    Mod.Logger.Info($"[save] {Player.name}: passive '{name}' is on a closed path, its cost refunded");
                }
            }

            ClearClosedAffinities();

            StatPoints = tag.GetInt("StatPoints");
        }

        // Points owed back for retired nodes found in the save (see LoadData).
        private int pendingPassiveRefund;

        // A closed branch (D-061) holds no affinity: its nodes were refunded above, and the
        // affinity is what promotion reads.
        private void ClearClosedAffinities()
        {
            static int Keep(string affinity, int value) =>
                ClassPromotionRules.IsAffinityOpen(affinity) ? value : 0;

            BleedAffinity = Keep("Bleed", BleedAffinity);
            ComboAffinity = Keep("Combo", ComboAffinity);
            DefenseAffinity = Keep("Defense", DefenseAffinity);
            PrecisionAffinity = Keep("Precision", PrecisionAffinity);
            RageAffinity = Keep("Rage", RageAffinity);
            ControlAffinity = Keep("Control", ControlAffinity);
            EnergyAffinity = Keep("Energy", EnergyAffinity);
            BowAffinity = Keep("Bow", BowAffinity);
            GunAffinity = Keep("Gun", GunAffinity);
            MusicAffinity = Keep("Music", MusicAffinity);
            ElementalAffinity = Keep("Elemental", ElementalAffinity);
            CurseAffinity = Keep("Curse", CurseAffinity);
            InfinityAffinity = Keep("Infinity", InfinityAffinity);
            ArcaneAffinity = Keep("Arcane", ArcaneAffinity);
            BeastAffinity = Keep("Beast", BeastAffinity);
            FusionAffinity = Keep("Fusion", FusionAffinity);
            TechAffinity = Keep("Tech", TechAffinity);
            ShadowAffinity = Keep("Shadow", ShadowAffinity);
        }

        public override void OnEnterWorld()
        {
            if (pendingPassiveRefund <= 0)
            {
                return;
            }

            Player.GetModPlayer<EterniaLevelPlayer>().passivePoints += pendingPassiveRefund;

            Main.NewText(
                $"Eternia: {pendingPassiveRefund} passive point(s) returned -- nodes you had were retired from the tree, or belong to a path still being built.",
                new Color(255, 215, 80));

            pendingPassiveRefund = 0;
        }

    }
}

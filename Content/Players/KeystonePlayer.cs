using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Passives;
using Eternia.Content.Souls;

namespace Eternia.Content.Players
{
    // Applies each unlocked KEYSTONE's build-defining effect (with its trade-off).
    // Effects are plain stat modifiers so they all live here; keystone names come
    // from PassiveRegistry so the tree data and the effects stay in sync. Only the
    // active class's keystones apply.
    public class KeystonePlayer : ModPlayer
    {
        public override void PostUpdateEquips()
        {
            if (Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            var soul = Player.GetModPlayer<EterniaPlayer>();

            if (!soul.HasClassSoulNow)
            {
                return;
            }

            var stats = Player.GetModPlayer<EterniaStatsPlayer>();

            foreach (string affinity in AffinitiesFor(soul.ActiveSoul))
            {
                if (stats.UnlockedPassives.Contains(
                        PassiveRegistry.KeystoneName(affinity)))
                {
                    ApplyKeystone(affinity);
                }
            }
        }

        private static string[] AffinitiesFor(SoulId soul)
        {
            return soul switch
            {
                SoulId.Warrior => new[]
                    { "Bleed", "Combo", "Defense", "Precision", "Rage", "Control" },
                SoulId.Ranger => new[]
                    { "Energy", "Bow", "Gun", "Music" },
                SoulId.Mage => new[]
                    { "Elemental", "Curse", "Infinity", "Shadow", "Arcane" },
                SoulId.Summoner => new[]
                    { "Beast", "Fusion", "Tech" },
                _ => new string[0]
            };
        }

        private void ApplyKeystone(string affinity)
        {
            switch (affinity)
            {
                case "Bleed":
                    // Hemorrhagic Frenzy: raw melee power. Its price is paid at the finisher
                    // (+25 Crimson Execution cost, in SwordsmanSkillPlayer.EffectiveCost), NOT
                    // in attack speed -- fewer swings would starve the Crimson Trail the
                    // keystone sits on top of.
                    Player.GetDamage(DamageClass.Melee) += 0.20f;
                    break;
                case "Combo":
                    // FRENZY: handled by FighterPlayer (a conditional buff while the
                    // Peleador holds max Combo), not a flat always-on keystone.
                    break;
                case "Defense":
                    // IMMOVABLE OBJECT: handled by GuardianPlayer (a conditional buff while the
                    // shield is up: +15% damage reduction and no knockback) and by
                    // GuardianSkillPlayer (the Retaliation returns tripled), not a flat
                    // always-on keystone. It used to cost 25% move speed -- a price paid by a
                    // class that has to hug its enemy to hit it at all.
                    break;
                case "Precision":
                    Player.GetCritChance(DamageClass.Melee) += 30f;
                    Player.GetDamage(DamageClass.Melee) -= 0.15f;
                    break;
                case "Rage":
                    Player.GetDamage(DamageClass.Melee) += 0.25f;
                    Player.statLifeMax2 -= 40;
                    break;
                case "Control":
                    Player.GetKnockback(DamageClass.Melee) += 1.2f;
                    Player.GetDamage(DamageClass.Melee) += 0.12f;
                    Player.GetAttackSpeed(DamageClass.Melee) -= 0.12f;
                    break;

                case "Energy":
                    // MELTDOWN is held by EnergyShooterPlayer: at 100% heat the weapon does not lock,
                    // the heat leaves by itself as a free Overload. It was OVERCHARGED CORE until
                    // 2026-12-05: +22% ranged damage for -12% ranged crit, and nothing in it touched
                    // the heat.
                    break;
                case "Bow":
                    // LEGEND OF THE HUNT: handled by ArcherPlayer (every eighth Perfect Shot is a
                    // Legendary Shot, and a prey felled inside the Hawk's Eye keeps it open longer),
                    // not a flat always-on keystone. It was HAWKEYE until 2026-10-02: +30% ranged
                    // crit for -12% ranged damage, and nothing in it touched the hunt.
                    break;
                case "Gun":
                    // NO BLIND SPOT is held by GunslingerPlayer: every Interrupt and COUNTERSHOT
                    // readies Dead Eye. It was TRIGGER DISCIPLINE until 2026-10-07: +28% fire rate
                    // for -14% ranged damage, and nothing in it touched the weak points.
                    break;
                case "Music":
                    Player.GetDamage(DamageClass.Generic) += 0.14f;
                    Player.endurance -= 0.12f;
                    break;

                case "Elemental":
                    // AVATAR: handled by ElementalistPlayer and ElementalAffinityGlobalProjectile (the
                    // infusion lasts half again as long and its element's effect doubles), not a flat
                    // always-on keystone. It was CATACLYSM until 2026-10-01 (all five Ultimates at
                    // once), and before that +25% magic damage for +25% mana cost: nothing in it
                    // touched the elements.
                    break;
                case "Curse":
                    // PACT OF RUIN: handled by CursedMagePlayer (over the Collapse line, +30% magic
                    // damage, and a Burst unleashed from over it a quarter stronger), not a flat
                    // always-on keystone. It used to be +30% magic damage for -40 max life, bought
                    // by any Mage: nothing in it touched the Corruption it capped.
                    break;
                case "Infinity":
                    // PERPETUUM: handled by InfinityMagePlayer (every spell cast during the
                    // Overload prolongs it, and the closing Overload refills the well to half),
                    // not a flat always-on keystone. It used to be -30% mana cost for -14% magic
                    // damage: a keystone that took damage from a subclass whose whole loop is
                    // "spend the well and hit harder" fought the mechanic it sat on.
                    break;
                case "Arcane":
                    Player.manaRegenBonus += 8;
                    Player.statManaMax2 -= 40;
                    break;

                case "Beast":
                    // THE WILD HUNT is held by BeastTamerPlayer: during the PRIMAL FORM the prey that die
                    // bleeding still feed Ferocity, and a full bar as it ends turns the pack again at
                    // once -- one time (PrimalFormRules.WildHuntChains). It was APEX ALPHA until 2026-12-08: +30% summon damage for -1 minion, and
                    // nothing in it touched the taming.
                    break;
                case "Fusion":
                    // ETERNAL HOST is held by AdvancedSummonerPlayer: kills during the Ascension
                    // prolong it, and it ends leaving Command at a quarter. It was LIVING SWARM until
                    // 2026-12-06: +2 minions for -15% summon damage, and nothing in it touched the
                    // Ascension.
                    break;
                case "Tech":
                    // ENDLESS ASSEMBLY is held by TechSummonerPlayer: in the suit the scrap still falls
                    // from what its weapon hits, and a full bar as the suit runs out puts it on again
                    // at once -- one time. It was COMBAT PROTOCOL until 2026-12-10: +30% summon crit
                    // for -12% summon attack speed, and summons never land a crit.
                    break;
                case "Shadow":
                    Player.GetDamage(DamageClass.Summon) += 0.30f;
                    Player.statLifeMax2 -= 40;
                    break;
            }
        }
    }
}

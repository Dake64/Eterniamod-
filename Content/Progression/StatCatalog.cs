using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Souls;

namespace Eternia.Content.Progression
{
    // THE FIVE STATS, WRITTEN ONCE. Until 2026-09-17 every per-point number lived three times:
    // where it was applied (EterniaStatsPlayer.PostUpdateEquips), in the panel's row text and
    // in the panel's "what it gives you now" line -- with a test whose only job was to notice
    // when one of the three drifted. Now the number is here, and the maths, the panel and the
    // tooltip all read it: the panel cannot lie about a stat by construction.
    //
    // Each stat also knows for which Souls it does anything. A Warrior sees Focus (+3 mana per
    // point) next to Power as if they were equals; a Summoner sees Precision, and minions never
    // crit. Stat points are permanent (the Soul Reforge refunds passives, not stats), so the
    // panel says it before the point is spent.
    public sealed class StatDefinition
    {
        public StatId Id;
        public string Name;
        public Color Color;

        // The per-point rate, as the panel prints it ("+3 max HP, +0.05% damage reduction").
        public string PerPoint;

        // What N points give, in the same words ("+66 max HP, +3.3% damage reduction").
        public Func<int, string> Describe;

        // The maths: applied every frame with the player's points in this stat.
        public Action<Player, int> Apply;

        // Why this stat does nothing (or next to nothing) for a Soul, or null when it matters.
        public Func<SoulId, string> IdleFor;

        public bool Matters(SoulId soul) => IdleFor(soul) == null;
    }

    public static class StatCatalog
    {
        public const int VitalityHpPerPoint = 3;
        public const float VitalityEndurancePerPoint = 0.0005f;      // 0.05% damage reduction

        // 0.25%/pt since the 2026-09-12 playtest: 0.15% did not move an 11-damage sword's
        // tooltip by a full point.
        public const float PowerDamagePerPoint = 0.0025f;

        public const float PrecisionCritPerPoint = 0.1f;

        public const float AgilityMoveSpeedPerPoint = 0.005f;       // 0.5%
        public const float AgilityRunSpeedPerPoint = 0.01f;         // 1%

        public const int FocusManaPerPoint = 3;
        public const int FocusPointsPerManaRegen = 2;               // +1 mana regen every two points

        public static readonly StatDefinition[] All =
        {
            new StatDefinition
            {
                Id = StatId.Vitality,
                Name = "Vitality",
                Color = Color.IndianRed,
                PerPoint = $"+{VitalityHpPerPoint} max HP, +{VitalityEndurancePerPoint * 100f:0.##}% damage reduction",
                Describe = n => $"+{n * VitalityHpPerPoint} max HP, +{n * VitalityEndurancePerPoint * 100f:0.##}% damage reduction",
                Apply = (player, n) =>
                {
                    player.statLifeMax2 += n * VitalityHpPerPoint;
                    player.endurance += n * VitalityEndurancePerPoint;
                },
                IdleFor = soul => null,
            },
            new StatDefinition
            {
                Id = StatId.Power,
                Name = "Power",
                Color = Color.Orange,
                PerPoint = $"+{PowerDamagePerPoint * 100f:0.##}% all damage",
                Describe = n => $"+{n * PowerDamagePerPoint * 100f:0.##}% all damage",
                Apply = (player, n) =>
                {
                    player.GetDamage(DamageClass.Generic) += n * PowerDamagePerPoint;
                },
                IdleFor = soul => null,
            },
            new StatDefinition
            {
                Id = StatId.Precision,
                Name = "Precision",
                Color = Color.Yellow,
                PerPoint = $"+{PrecisionCritPerPoint:0.##}% critical chance",
                Describe = n => $"+{n * PrecisionCritPerPoint:0.##}% critical chance",
                Apply = (player, n) =>
                {
                    player.GetCritChance(DamageClass.Generic) += n * PrecisionCritPerPoint;
                },
                // Minions and whips never crit: a Summoner's Precision is a wasted point.
                IdleFor = soul => soul == SoulId.Summoner ? "minions never crit" : null,
            },
            new StatDefinition
            {
                Id = StatId.Agility,
                Name = "Agility",
                Color = Color.LimeGreen,
                PerPoint = $"+{AgilityMoveSpeedPerPoint * 100f:0.#}% move speed, +{AgilityRunSpeedPerPoint * 100f:0.#}% run speed",
                Describe = n => $"+{n * AgilityMoveSpeedPerPoint * 100f:0.#}% move speed, +{n * AgilityRunSpeedPerPoint * 100f:0.#}% run speed",
                Apply = (player, n) =>
                {
                    player.moveSpeed += n * AgilityMoveSpeedPerPoint;
                    player.maxRunSpeed += n * AgilityRunSpeedPerPoint;
                },
                IdleFor = soul => null,
            },
            new StatDefinition
            {
                Id = StatId.Focus,
                Name = "Focus",
                Color = Color.Cyan,
                PerPoint = $"+{FocusManaPerPoint} max mana, +{1f / FocusPointsPerManaRegen:0.#} mana regen",
                Describe = n => $"+{n * FocusManaPerPoint} max mana, +{n / FocusPointsPerManaRegen} mana regen",
                Apply = (player, n) =>
                {
                    player.statManaMax2 += n * FocusManaPerPoint;
                    player.manaRegenBonus += n / FocusPointsPerManaRegen;
                },
                IdleFor = soul => soul switch
                {
                    SoulId.Warrior => "a Warrior spends no mana",
                    SoulId.Ranger => "a Ranger spends no mana",
                    SoulId.Summoner => "only the mana to cast a minion",
                    _ => null,
                },
            },
        };

        public static StatDefinition Get(StatId id)
        {
            foreach (StatDefinition stat in All)
            {
                if (stat.Id == id)
                {
                    return stat;
                }
            }

            throw new ArgumentOutOfRangeException(nameof(id));
        }

        public static int PointsIn(EterniaStatsPlayer stats, StatId id)
        {
            return id switch
            {
                StatId.Vitality => stats.Vitality,
                StatId.Power => stats.Power,
                StatId.Precision => stats.Precision,
                StatId.Agility => stats.Agility,
                _ => stats.Focus,
            };
        }

        public static int TotalInvested(EterniaStatsPlayer stats)
        {
            return stats.Vitality + stats.Power + stats.Precision + stats.Agility + stats.Focus;
        }

        // What to raise, for the panel's advice line: the subclass's own order where a guide
        // has one, the class's otherwise. (The affinity that decides the promotion is the tree's
        // business, not the stat panel's.)
        public static string Advice(SoulId soul, string subclass)
        {
            switch (subclass)
            {
                case "Fighter":
                    return "Fighter: Power, then Agility (you fight in close), then Vitality.";
                case "Swordsman":
                    return "Swordsman: Power (the bleed itself scales with affinity, not stats), then Vitality, then Precision.";
                case "Guardian":
                    return "Guardian: Vitality, then Power.";
            }

            return soul switch
            {
                SoulId.Warrior => "Warrior: Power, then Vitality. Focus does nothing for you.",
                SoulId.Mage => "Mage: Power, then Focus (mana), then Vitality.",
                SoulId.Ranger => "Ranger: Power, then Precision, then Agility. Focus does nothing for you.",
                SoulId.Summoner => "Summoner: Power, then Vitality. Precision does nothing (minions never crit).",
                _ => "Bind a class Soul first: what a stat is worth depends on your class.",
            };
        }
    }
}

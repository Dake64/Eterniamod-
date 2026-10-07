using System.Collections.Generic;
using System.Linq;

using Eternia.Content.Progression;
using Eternia.Content.UI;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Eternia.Content.Players
{
    public class EterniaLevelPlayer : ModPlayer
    {
        private const int BaseExpRequirement = 100;
        private const int StatPointsPerLevel = 3;
        private const int PassivePointsPerLevel = 1;

        public int level = 1;
        public int currentExp;
        public int expToNextLevel = BaseExpRequirement;

        // Legacy field kept for save compatibility; spendable stat points live
        // in EterniaStatsPlayer.StatPoints.
        public int statPoints;
        public int passivePoints;

        // Permanent, ONCE-per-character upgrades, in the Life Crystal / Demon Heart mould: the
        // Prototype Learning Module (+5% EXP) is the first. The KEYS are saved so a second copy of
        // the same item can never be consumed; the bonus they add up to is saved beside them.
        // (Owner, 2026-09-13: "un item consumible que te haga ganar un 5% mas de exp y solo se
        // pueda consumir una vez".)
        private readonly HashSet<string> permanentUpgrades = new HashSet<string>();

        public int PermanentExpBonusPercent;

        public bool HasPermanentUpgrade(string key) => permanentUpgrades.Contains(key);

        public bool TryTakePermanentUpgrade(string key, int expBonusPercent)
        {
            if (!permanentUpgrades.Add(key))
            {
                return false;
            }

            PermanentExpBonusPercent += expBonusPercent;
            return true;
        }

        public bool AddExperience(int amount)
        {
            if (amount <= 0)
            {
                return false;
            }

            var soul =
                Player.GetModPlayer<EterniaPlayer>();

            if (!soul.HasClassSoulNow)
            {
                return false;
            }

            // Applied HERE, on the receiving side, so it covers singleplayer kills and the EXP
            // packet a server sends the killer alike -- the bonus lives with the character.
            if (PermanentExpBonusPercent > 0)
            {
                amount = (int)System.Math.Round(
                    amount * (1f + PermanentExpBonusPercent / 100f));
            }

            currentExp += amount;

            // THE LEVEL CAP (LevelCaps, 2026-10-06): a soul grows only as far as its world has
            // gone. At the cap the EXP is KEPT -- the bar fills and waits -- and the boss that
            // raises the cap pays it out as levels (PostUpdate). An endless grind must not wrap
            // the int.
            if (currentExp < 0 || currentExp > LevelCapRules.MaxStoredExp)
            {
                currentExp = LevelCapRules.MaxStoredExp;
            }

            GrowToCap();

            return true;
        }

        // Every level the EXP pays for, up to the world's cap.
        private void GrowToCap()
        {
            int cap = LevelCaps.Current();

            while (currentExp >= expToNextLevel && level < cap)
            {
                LevelUp();
            }
        }

        // At the world's cap: the EXP bar holds full and says which boss raises it.
        public bool AtCap => level >= LevelCaps.Current();

        // At the cap every point of EXP is kept for the next boss: the whole bar's worth.
        public int StoredExp => AtCap ? currentExp : 0;

        // The cap as this player last saw it, so the boss that raises it is announced once.
        private int knownCap;

        // A raised cap waiting for its lock to break on screen (LimitBreakUI): the levels, the
        // banner and the burst land WITH the break, not before it. breakFrom is the cap it broke
        // from (two bosses inside the same half second break one lock).
        private int breakIn;
        private int breakFrom;

        public override void OnEnterWorld()
        {
            knownCap = LevelCaps.Current();
            breakIn = 0;
            GrowToCap();
        }

        // A boss fell and the world's cap rose: LIMIT BROKEN. The padlock shows and shakes over
        // the player (LimitBreakUI), and when it breaks the kept EXP becomes levels at once (the
        // banner gathers them). Only the owner's client: the level lives there.
        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            if (breakIn > 0 && --breakIn == 0)
            {
                LevelUpBannerUI.ShowLimitBreak(knownCap);
                LimitBreakBurst(knownCap - breakFrom);
                GrowToCap();
            }

            int cap = LevelCaps.Current();

            if (cap == knownCap)
            {
                return;
            }

            bool rose = knownCap > 0 && cap > knownCap;

            if (rose && breakIn <= 0)
            {
                breakFrom = knownCap;
            }

            knownCap = cap;

            if (!rose)
            {
                return;
            }

            LimitBreakUI.Fire(breakFrom, cap, Player.Center);
            breakIn = LimitBreakUI.BreakAt;
        }

        // LIMIT BROKEN in the world, at the break: a lock giving way and glass shattering, golden
        // dust thrown off the body in a ring and sparks rising -- more of everything for a bigger
        // step (LimitBreakUI.PowerFor: King Slime's +2 the least, the Moon Lord's +13 the most).
        private void LimitBreakBurst(int step)
        {
            float power = LimitBreakUI.PowerFor(step);

            SoundEngine.PlaySound(SoundID.Unlock with { Volume = 0.9f }, Player.Center);
            SoundEngine.PlaySound(SoundID.Shatter with { Volume = 0.5f + 0.4f * power, Pitch = 0.2f - 0.2f * power }, Player.Center);

            int ring = (int)(28 + 36 * power);

            for (int i = 0; i < ring; i++)
            {
                Vector2 direction = (MathHelper.TwoPi * i / ring).ToRotationVector2();

                Dust d = Dust.NewDustPerfect(
                    Player.Center,
                    DustID.GoldFlame,
                    direction * (3f + 5f * power),
                    0,
                    default,
                    1.3f + 0.5f * power);

                d.noGravity = true;
            }

            int sparks = (int)(10 + 20 * power);

            for (int i = 0; i < sparks; i++)
            {
                Dust d = Dust.NewDustPerfect(
                    Player.Center + new Vector2(Main.rand.NextFloat(-16f, 16f), Main.rand.NextFloat(-8f, 24f)),
                    DustID.Enchanted_Gold,
                    new Vector2(Main.rand.NextFloat(-0.8f, 0.8f), -Main.rand.NextFloat(3f, 7f) * (0.7f + 0.4f * power)),
                    0,
                    default,
                    1.1f + 0.3f * power);

                d.noGravity = true;
            }
        }

        private void LevelUp()
        {
            currentExp -= expToNextLevel;
            level++;
            expToNextLevel = GetExpRequirement(level);

            passivePoints += PassivePointsPerLevel;

            var statsPlayer =
                Player.GetModPlayer<EterniaStatsPlayer>();

            statsPlayer.StatPoints += StatPointsPerLevel;

            LevelUpBannerUI.Show(
                level,
                StatPointsPerLevel,
                PassivePointsPerLevel);

            SoundEngine.PlaySound(SoundID.Item4);

            Player.statLife = Player.statLifeMax2;
            Player.HealEffect(Player.statLifeMax2);

            CombatText.NewText(
                Player.getRect(),
                Color.Gold,
                $"LEVEL {level}"
            );
        }

        public override void SaveData(TagCompound tag)
        {
            tag["level"] = level;
            tag["currentExp"] = currentExp;
            tag["expToNextLevel"] = expToNextLevel;
            tag["statPoints"] = statPoints;
            tag["passivePoints"] = passivePoints;
            tag["permanentUpgrades"] = permanentUpgrades.ToList();
            tag["permanentExpBonus"] = PermanentExpBonusPercent;
        }

        public override void LoadData(TagCompound tag)
        {
            level =
                tag.ContainsKey("level")
                ? tag.GetInt("level")
                : 1;

            currentExp =
                tag.ContainsKey("currentExp")
                ? tag.GetInt("currentExp")
                : 0;

            expToNextLevel =
                tag.ContainsKey("expToNextLevel")
                ? tag.GetInt("expToNextLevel")
                : GetExpRequirement(level);

            if (level <= 0)
            {
                level = 1;
            }

            if (expToNextLevel <= 0)
            {
                expToNextLevel = GetExpRequirement(level);
            }

            statPoints =
                tag.ContainsKey("statPoints")
                ? tag.GetInt("statPoints")
                : 0;

            passivePoints =
                tag.ContainsKey("passivePoints")
                ? tag.GetInt("passivePoints")
                : 0;

            permanentUpgrades.Clear();

            if (tag.ContainsKey("permanentUpgrades"))
            {
                foreach (string key in tag.GetList<string>("permanentUpgrades"))
                {
                    permanentUpgrades.Add(key);
                }
            }

            PermanentExpBonusPercent =
                tag.ContainsKey("permanentExpBonus")
                ? tag.GetInt("permanentExpBonus")
                : 0;
        }

        private static int GetExpRequirement(int targetLevel)
        {
            return (int)(
                BaseExpRequirement *
                System.Math.Pow(targetLevel, 1.5)
            );
        }
    }
}

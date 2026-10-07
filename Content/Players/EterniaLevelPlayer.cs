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

        public override void OnEnterWorld()
        {
            knownCap = LevelCaps.Current();
            GrowToCap();
        }

        // A boss fell and the world's cap rose: LIMIT BROKEN, and the kept EXP becomes levels at
        // once (the banner gathers them). Only the owner's client: the level lives there.
        public override void PostUpdate()
        {
            if (Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            int cap = LevelCaps.Current();

            if (cap == knownCap)
            {
                return;
            }

            bool rose = knownCap > 0 && cap > knownCap;
            knownCap = cap;

            if (!rose)
            {
                return;
            }

            LevelUpBannerUI.ShowLimitBreak(cap);
            GrowToCap();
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

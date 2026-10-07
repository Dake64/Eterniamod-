using System.Collections.Generic;
using Eternia.Content.Items.Weapons.Fighter;
using Eternia.Content.Items.Weapons.Guardian;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Items.Weapons.Promotion;
using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Progression;
using Eternia.Content.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Eternia.Content.Players
{
    public class PromotionRewardPlayer : ModPlayer
    {
        private readonly List<string> awardedPromotions =
            new List<string>();

        public override void PostUpdateEquips()
        {
            if (Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            var soul =
                Player.GetModPlayer<EterniaPlayer>();

            if (!soul.HasClassSoulNow)
            {
                return;
            }

            string baseClass =
                ClassPromotionRules.GetBaseClassName(soul.ActiveSoul);

            string subclass =
                Player.GetModPlayer<SubclassPlayer>().CurrentSubclass;

            if (subclass == ClassPromotionRules.None ||
                subclass == baseClass ||
                !ClassPromotionRules.IsPromotionForSoul(
                    soul.ActiveSoul,
                    subclass) ||
                awardedPromotions.Contains(subclass))
            {
                return;
            }

            PromotionReward reward =
                GetReward(subclass);

            if (!reward.HasItem)
            {
                return;
            }

            awardedPromotions.Add(subclass);
            GivePromotionReward(reward);

            // THE AWAKENING. The ceremony plays the build-up and flash, then raises the banner
            // (naming the mechanic you just inherited) and plays its own sounds.
            AwakeningCeremony.Begin(subclass);
        }

        private void GivePromotionReward(PromotionReward reward)
        {
            if (!HasItem(Player.inventory, reward.ItemType))
            {
                Player.QuickSpawnItem(
                    Player.GetSource_GiftOrReward(),
                    reward.ItemType
                );
            }

            if (reward.AmmoType > 0 &&
                reward.AmmoStack > 0 &&
                !HasItem(Player.inventory, reward.AmmoType))
            {
                Player.QuickSpawnItem(
                    Player.GetSource_GiftOrReward(),
                    reward.AmmoType,
                    reward.AmmoStack
                );
            }
        }

        private static PromotionReward GetReward(string subclass)
        {
            return subclass switch
            {
                "Swordsman" => new PromotionReward(
                    ModContent.ItemType<BloodletterBlade>()),
                "Fighter" => new PromotionReward(
                    ModContent.ItemType<TrainingGauntlet>()),
                "Guardian" => new PromotionReward(
                    ModContent.ItemType<TrainingShield>()),
                "Yoyo Master" => new PromotionReward(
                    ModContent.ItemType<PracticeYoyo>()),
                "Berserker" => new PromotionReward(
                    ModContent.ItemType<RageCleaver>()),
                "Stunner" => new PromotionReward(
                    ModContent.ItemType<ImpactMace>()),
                "Energy Gunner" => new PromotionReward(
                    ModContent.ItemType<EnergySidearm>()),
                "Archer" => new PromotionReward(
                    ModContent.ItemType<Longbow>(),
                    ItemID.WoodenArrow,
                    250),
                "Gunslinger" => new PromotionReward(
                    ModContent.ItemType<TrainingPistol>(),
                    ItemID.MusketBall,
                    250),
                "Virtuoso" => new PromotionReward(
                    ModContent.ItemType<ResonantCrossbow>(),
                    ItemID.WoodenArrow,
                    250),
                "Elementalist" => new PromotionReward(
                    ModContent.ItemType<ElementalApprenticeStaff>()),
                "Cursed Mage" => new PromotionReward(
                    ModContent.ItemType<CursedApprenticeTome>()),
                "Infinity Mage" => new PromotionReward(
                    ModContent.ItemType<InfinityTome>()),
                "Arcane Bard" => new PromotionReward(
                    ModContent.ItemType<ArcaneFocus>()),
                "Beast Tamer" => new PromotionReward(
                    ModContent.ItemType<BeastWhip>()),
                "Advanced Summoner" => new PromotionReward(
                    ModContent.ItemType<FusionWhip>()),
                "Tech Summoner" => new PromotionReward(
                    ModContent.ItemType<TechWhip>()),
                "Necromancer" => new PromotionReward(
                    ModContent.ItemType<BeginnerNecromancyBook>()),
                _ => default
            };
        }

        private static bool HasItem(Item[] items, int itemType)
        {
            for (int i = 0; i < items.Length; i++)
            {
                if (items[i].type == itemType)
                {
                    return true;
                }
            }

            return false;
        }

        // Versioned like SubclassPlayer. The awarded list is a set of promotion NAMES; on load
        // it is sanitised: names with no reward on the roster are dropped, duplicates collapse.
        // Legacy names are deliberately NOT mapped to their successor here: a promotion that
        // folded into another (2026-07-10 to 2026-09-19: "Infinity Mage" into "Necromancer")
        // never handed out the successor's reward, so the migrated lock must still earn it.
        // The old entry stays, harmless, until its promotion is live again -- as the Infinity
        // Mage is since 2026-09-19, when the entry simply counts as awarded once more.
        public const int SaveVersion = 1;

        public override void SaveData(TagCompound tag)
        {
            tag["SaveVersion"] = SaveVersion;
            tag["AwardedPromotions"] = awardedPromotions;
        }

        public override void LoadData(TagCompound tag)
        {
            awardedPromotions.Clear();

            if (!tag.ContainsKey("AwardedPromotions"))
            {
                return;
            }

            int savedVersion = tag.ContainsKey("SaveVersion") ? tag.GetInt("SaveVersion") : 0;

            var saved =
                tag.Get<List<string>>("AwardedPromotions");

            if (saved == null)
            {
                return;
            }

            foreach (string name in saved)
            {
                string sanitized = SanitizeAwardedPromotion(name);

                if (sanitized != name)
                {
                    Mod.Logger.Info(
                        $"[save] {Player.name}: awarded promotion '{name}' (save v{savedVersion}) -> '{sanitized ?? "dropped"}'");
                }

                if (sanitized != null && !awardedPromotions.Contains(sanitized))
                {
                    awardedPromotions.Add(sanitized);
                }
            }
        }

        // null = not a promotion this roster rewards; drop it.
        public static string SanitizeAwardedPromotion(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return null;
            }

            return GetReward(name).ItemType != 0 ? name : null;
        }

        private readonly struct PromotionReward
        {
            public PromotionReward(
                int itemType,
                int ammoType = 0,
                int ammoStack = 0)
            {
                ItemType = itemType;
                AmmoType = ammoType;
                AmmoStack = ammoStack;
            }

            public int ItemType { get; }

            public int AmmoType { get; }

            public int AmmoStack { get; }

            public bool HasItem => ItemType > 0;
        }
    }
}

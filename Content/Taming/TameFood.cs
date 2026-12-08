using System.Collections.Generic;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Taming;

namespace Eternia.Content.Taming
{
    // What each diet eats (D-053, docs/beast-tamer-taming.md "Lo que comen"). Every item exists
    // in 1.4.4.9 (ids checked with tools/xnbdump --itemid). A PERFECT meal (a gold critter, a
    // Golden Delight, a Golden Carp) fills the taming bar alone and makes a better tame.
    // The five mythic creatures of the mod (step 5) eat only their own DELICACY, cooked from
    // hardmode materials (Content/Items/Taming); a delicacy is never a perfect meal.
    public static class TameFood
    {
        private static readonly int[] Critters =
        {
            ItemID.Bunny, ItemID.Bird, ItemID.BlueJay, ItemID.Cardinal, ItemID.Squirrel,
            ItemID.SquirrelRed, ItemID.Frog, ItemID.Mouse, ItemID.Penguin, ItemID.Duck
        };

        private static readonly int[] GoldCritters =
        {
            ItemID.GoldBunny, ItemID.GoldBird, ItemID.SquirrelGold, ItemID.GoldFrog, ItemID.GoldMouse
        };

        private static readonly int[] Plants =
        {
            ItemID.Apple, ItemID.Apricot, ItemID.Banana, ItemID.BlackCurrant, ItemID.BloodOrange,
            ItemID.Cherry, ItemID.Coconut, ItemID.Elderberry, ItemID.Grapefruit, ItemID.Lemon,
            ItemID.Mango, ItemID.Peach, ItemID.Pineapple, ItemID.Plum, ItemID.Rambutan,
            ItemID.Mushroom, ItemID.GlowingMushroom
        };

        private static readonly int[] PerfectPlants = { ItemID.GoldenDelight };

        private static readonly int[] Insects =
        {
            ItemID.Worm, ItemID.Firefly, ItemID.LightningBug, ItemID.Grasshopper,
            ItemID.EnchantedNightcrawler, ItemID.Lavafly, ItemID.Snail, ItemID.GlowingSnail,
            ItemID.Buggy, ItemID.Grubby, ItemID.Sluggy, ItemID.LadyBug, ItemID.WaterStrider,
            ItemID.MonarchButterfly
        };

        private static readonly int[] GoldInsects =
        {
            ItemID.GoldWorm, ItemID.GoldGrasshopper, ItemID.GoldButterfly, ItemID.GoldDragonfly,
            ItemID.GoldLadyBug, ItemID.GoldWaterStrider
        };

        private static readonly int[] Fish =
        {
            ItemID.Bass, ItemID.Trout, ItemID.Salmon, ItemID.AtlanticCod, ItemID.Tuna,
            ItemID.RedSnapper, ItemID.NeonTetra, ItemID.ArmoredCavefish, ItemID.Damselfish,
            ItemID.CrimsonTigerfish, ItemID.FrostMinnow, ItemID.PrincessFish, ItemID.SpecularFish,
            ItemID.VariegatedLardfish, ItemID.Ebonkoi, ItemID.Hemopiranha, ItemID.Stinkfish,
            ItemID.DoubleCod, ItemID.FlarefinKoi, ItemID.Obsidifish, ItemID.Shrimp
        };

        private static readonly int[] PerfectFish = { ItemID.GoldenCarp };

        private static HashSet<int> anyFood;

        // Does this diet eat this item, and is it a perfect meal?
        public static bool Accepts(TameDiet diet, int itemType, out bool perfect)
        {
            perfect = false;

            switch (diet)
            {
                case TameDiet.Meat:
                    // Meat eaters take fish too.
                    perfect = Contains(GoldCritters, itemType) || Contains(PerfectFish, itemType);
                    return perfect || Contains(Critters, itemType) || Contains(Fish, itemType);

                case TameDiet.Plants:
                    perfect = Contains(PerfectPlants, itemType);
                    return perfect || Contains(Plants, itemType);

                case TameDiet.Insects:
                    perfect = Contains(GoldInsects, itemType);
                    return perfect || Contains(Insects, itemType);

                case TameDiet.Fish:
                    perfect = Contains(PerfectFish, itemType);
                    return perfect || Contains(Fish, itemType);

                case TameDiet.GriffinDelicacy:
                    return itemType == ModContent.ItemType<GriffinDelicacy>();

                case TameDiet.ManticoreDelicacy:
                    return itemType == ModContent.ItemType<ManticoreDelicacy>();

                case TameDiet.PhoenixDelicacy:
                    return itemType == ModContent.ItemType<PhoenixDelicacy>();

                case TameDiet.HydraDelicacy:
                    return itemType == ModContent.ItemType<HydraDelicacy>();

                case TameDiet.StarDragonDelicacy:
                    return itemType == ModContent.ItemType<StarDragonDelicacy>();
            }

            return false;
        }

        public static bool Accepts(TameDiet diet, int itemType) => Accepts(diet, itemType, out _);

        // Is this item a meal for ANY diet? (So a fruit or a bunny is not eaten or released
        // while it is being fed to a subdued creature.)
        public static bool IsFood(int itemType)
        {
            if (anyFood == null)
            {
                var all = new HashSet<int>();

                foreach (int[] list in new[]
                         {
                             Critters, GoldCritters, Plants, PerfectPlants, Insects, GoldInsects, Fish,
                             PerfectFish
                         })
                {
                    all.UnionWith(list);
                }

                all.Add(ModContent.ItemType<GriffinDelicacy>());
                all.Add(ModContent.ItemType<ManticoreDelicacy>());
                all.Add(ModContent.ItemType<PhoenixDelicacy>());
                all.Add(ModContent.ItemType<HydraDelicacy>());
                all.Add(ModContent.ItemType<StarDragonDelicacy>());

                anyFood = all;
            }

            return anyFood.Contains(itemType);
        }

        // Does the player carry anything this diet eats (main inventory, coins and ammo)?
        public static bool Carries(Player player, TameDiet diet)
        {
            for (int i = 0; i < 58; i++)
            {
                Item item = player.inventory[i];

                if (!item.IsAir && Accepts(diet, item.type))
                {
                    return true;
                }
            }

            return false;
        }

        // The short name the floating hint uses ("bring fruit or mushrooms").
        public static string DietName(TameDiet diet)
        {
            switch (diet)
            {
                case TameDiet.Meat:
                    return "meat or fish";
                case TameDiet.Plants:
                    return "fruit or mushrooms";
                case TameDiet.Insects:
                    return "insects";
                case TameDiet.GriffinDelicacy:
                    return "a Griffin's Delicacy";
                case TameDiet.ManticoreDelicacy:
                    return "a Manticore's Delicacy";
                case TameDiet.PhoenixDelicacy:
                    return "a Phoenix's Delicacy";
                case TameDiet.HydraDelicacy:
                    return "a Hydra's Delicacy";
                case TameDiet.StarDragonDelicacy:
                    return "a Star Dragon's Delicacy";
                default:
                    return "fish";
            }
        }

        private static bool Contains(int[] list, int itemType)
        {
            foreach (int type in list)
            {
                if (type == itemType)
                {
                    return true;
                }
            }

            return false;
        }
    }
}

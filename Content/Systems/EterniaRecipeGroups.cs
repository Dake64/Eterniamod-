using System.Linq;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Accessories.Wings;
using Eternia.Content.Items.Weapons.Ranger;

namespace Eternia.Content.Systems
{
    // Recipe groups so the Swordsman sword line crafts from EITHER ore variant of a
    // tier (a Tungsten world is not locked out of the "silver" sword, etc.).
    public class EterniaRecipeGroups : ModSystem
    {
        public override void AddRecipeGroups()
        {
            RecipeGroup.RegisterGroup(
                "EterniaSilver",
                new RecipeGroup(
                    () => "Silver or Tungsten Bar",
                    ItemID.SilverBar, ItemID.TungstenBar));

            RecipeGroup.RegisterGroup(
                "EterniaGold",
                new RecipeGroup(
                    () => "Gold or Platinum Bar",
                    ItemID.GoldBar, ItemID.PlatinumBar));

            RecipeGroup.RegisterGroup(
                "EterniaEvilBar",
                new RecipeGroup(
                    () => "Demonite or Crimtane Bar",
                    ItemID.DemoniteBar, ItemID.CrimtaneBar));

            RecipeGroup.RegisterGroup(
                "EterniaEvilScale",
                new RecipeGroup(
                    () => "Shadow Scale or Tissue Sample",
                    ItemID.ShadowScale, ItemID.TissueSample));

            RecipeGroup.RegisterGroup(
                "EterniaMythril",
                new RecipeGroup(
                    () => "Mythril or Orichalcum Bar",
                    ItemID.MythrilBar, ItemID.OrichalcumBar));

            RecipeGroup.RegisterGroup(
                "EterniaAdamantite",
                new RecipeGroup(
                    () => "Adamantite or Titanium Bar",
                    ItemID.AdamantiteBar, ItemID.TitaniumBar));

            // The two bows of the evil biomes are one rung: either goes into the Molten Longbow.
            RecipeGroup.RegisterGroup(
                "EterniaHunterBow",
                new RecipeGroup(
                    () => "Corrupt Hunter or Crimson Hunter",
                    ModContent.ItemType<CorruptHunter>(), ModContent.ItemType<CrimsonHunter>()));

            // The weapons of Terraria that a recipe asks for (D-094), where the world gives one or the other: by its evil,
            // by its ore, or by which chest you opened.
            Either("EterniaEvilSword", "Light's Bane or Blood Butcherer", ItemID.LightsBane, ItemID.BloodButcherer);
            Either("EterniaIceBlade", "Ice Blade or Ice Boomerang", ItemID.IceBlade, ItemID.IceBoomerang);
            Either("EterniaChestSpear", "Spear or Trident", ItemID.Spear, ItemID.Trident);
            Either("EterniaMythrilHalberd", "Mythril or Orichalcum Halberd", ItemID.MythrilHalberd, ItemID.OrichalcumHalberd);
            Either("EterniaSparkWand", "Wand of Sparking or Frosting", ItemID.WandofSparking, ItemID.WandofFrosting);
            Either("EterniaFireStaff", "Flower of Fire or Flamelash", ItemID.FlowerofFire, ItemID.Flamelash);
            Either("EterniaStormStaff", "Thunder Zapper or Nimbus Rod", ItemID.ThunderStaff, ItemID.NimbusRod);
            Either("EterniaGemStaff", "Sapphire or Emerald Staff", ItemID.SapphireStaff, ItemID.EmeraldStaff);
            Either("EterniaFineStaff", "Ruby or Diamond Staff", ItemID.RubyStaff, ItemID.DiamondStaff);
            Either("EterniaEvilStaff", "Vilethorn or Crimson Rod", ItemID.Vilethorn, ItemID.CrimsonRod);
            Either("EterniaOldBook", "Water Bolt, Book of Skulls or Demon Scythe", ItemID.WaterBolt, ItemID.BookofSkulls, ItemID.DemonScythe);
            Either("EterniaEvilBook", "Cursed Flames or Golden Shower", ItemID.CursedFlames, ItemID.GoldenShower);
            Either("EterniaGoldBow", "Gold or Platinum Bow", ItemID.GoldBow, ItemID.PlatinumBow);
            Either("EterniaMythrilRepeater", "Mythril or Orichalcum Repeater", ItemID.MythrilRepeater, ItemID.OrichalcumRepeater);
            Either("EterniaOrbGun", "Musket or The Undertaker", ItemID.Musket, ItemID.TheUndertaker);

            // Any class's second wings open the Fourfold ones (D-096).
            Either("EterniaSecondWings", "Meteorfall, Starwritten, Windreader or Swarmqueen Wings", ModContent.ItemType<MeteorfallWings>(),
                ModContent.ItemType<StarwrittenWings>(), ModContent.ItemType<WindreaderWings>(), ModContent.ItemType<SwarmqueenWings>());

            // Any pair of wings there is, the other mods' too, to join to the Terraspark Boots (D-099). (Not the piece they make: it has
            // wings as well.)
            Either(WingedTerrasparkBoots.AnyWings, "Any Wings", ContentSamples.ItemsByType.Values
                .Where(item => item.wingSlot > 0 && item.accessory && item.type != ModContent.ItemType<WingedTerrasparkBoots>())
                .Select(item => item.type).OrderBy(type => type).ToArray());
        }

        private static void Either(string name, string says, params int[] items) =>
            RecipeGroup.RegisterGroup(name, new RecipeGroup(() => says, items));
    }
}

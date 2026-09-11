using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // HARDMODE -- CURSED MAGE (Corruption).
    // Set bonus: +55 base Corruption. Corruption is both this class's power AND its poison, so
    // the armour is not "safer" -- it shoves you further onto the ladder you already climb.
    [AutoloadEquip(EquipType.Head)]
    public class BlightweaveHood : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/BlightweaveHood";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 9, rare: ItemRarityID.Yellow, valueSilver: 260);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Magic) += 0.08f;
            player.statManaMax2 += 60;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<BlightweaveRobe>() &&
            legs.type == ModContent.ItemType<BlightweaveLeggings>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "+55 base Corruption. Your power and your poison, both.";

            player.GetModPlayer<CursedMagePlayer>().BaseCorruption += 55;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient(ItemID.SpectreBar, 12)
                .AddIngredient(ItemID.SoulofNight, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class BlightweaveRobe : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/BlightweaveRobe";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 12, rare: ItemRarityID.Yellow, valueSilver: 320);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Magic) += 0.16f;
            player.statManaMax2 += 60;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient(ItemID.SpectreBar, 18)
                .AddIngredient(ItemID.SoulofNight, 12)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class BlightweaveLeggings : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/BlightweaveLeggings";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 9, rare: ItemRarityID.Yellow, valueSilver: 260);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Magic) += 8f;
            player.moveSpeed += 0.08f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient(ItemID.SpectreBar, 14)
                .AddIngredient(ItemID.SoulofNight, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

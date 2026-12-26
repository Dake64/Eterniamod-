using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Armor
{
    // PRE-HARDMODE SUMMONER SET.
    // Set bonus: +2 minions. The pre-Hardmode Summoner's whole problem is roster size.
    [AutoloadEquip(EquipType.Head)]
    public class PackmasterHood : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/PackmasterHood";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 4, rare: ItemRarityID.Orange, valueSilver: 60);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player) =>
            player.maxMinions += 1;

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<PackmasterChest>() &&
            legs.type == ModContent.ItemType<PackmasterLeggings>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "+1 minion, and your whip tags bite deeper";

            // Two with the hood's, as the hardmode sets give: moving up must never cost a slot (D-087).
            player.maxMinions += 1;
            player.GetDamage(DamageClass.SummonMeleeSpeed) += 0.10f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient(ItemID.BeeWax, 10)
                .AddIngredient(ItemID.Leather, 6)
                .AddTile(TileID.Anvils)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class PackmasterChest : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/PackmasterChest";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 6, rare: ItemRarityID.Orange, valueSilver: 80);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player) =>
            player.GetDamage(DamageClass.Summon) += 0.10f;

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient(ItemID.BeeWax, 14)
                .AddIngredient(ItemID.Leather, 8)
                .AddTile(TileID.Anvils)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class PackmasterLeggings : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/PackmasterLeggings";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 4, rare: ItemRarityID.Orange, valueSilver: 60);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Summon) += 0.05f;
            player.moveSpeed += 0.08f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient(ItemID.BeeWax, 12)
                .AddIngredient(ItemID.Leather, 6)
                .AddTile(TileID.Anvils)
                .Register();
    }
}

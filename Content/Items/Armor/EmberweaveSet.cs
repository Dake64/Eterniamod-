using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Armor
{
    // PRE-HARDMODE MAGE SET.
    // Set bonus: your spells cost far less -- the pre-Hardmode Mage's real problem is mana.
    [AutoloadEquip(EquipType.Head)]
    public class EmberweaveHood : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/EmberweaveHood";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 4, rare: ItemRarityID.Orange, valueSilver: 60);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Magic) += 6f;
            player.statManaMax2 += 40;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<EmberweaveRobe>() &&
            legs.type == ModContent.ItemType<EmberweaveLeggings>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "-14% mana cost, and mana regenerates far faster";

            player.manaCost -= 0.14f;
            player.manaRegenBonus += 12;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient(ItemID.JungleSpores, 10)
                .AddIngredient(ItemID.Stinger, 6)
                .AddTile(TileID.Anvils)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class EmberweaveRobe : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/EmberweaveRobe";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 6, rare: ItemRarityID.Orange, valueSilver: 80);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Magic) += 0.08f;
            player.statManaMax2 += 40;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient(ItemID.JungleSpores, 14)
                .AddIngredient(ItemID.Vine, 4)
                .AddTile(TileID.Anvils)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class EmberweaveLeggings : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/EmberweaveLeggings";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 4, rare: ItemRarityID.Orange, valueSilver: 60);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.statManaMax2 += 40;
            player.moveSpeed += 0.08f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient(ItemID.JungleSpores, 12)
                .AddIngredient(ItemID.Stinger, 4)
                .AddTile(TileID.Anvils)
                .Register();
    }
}

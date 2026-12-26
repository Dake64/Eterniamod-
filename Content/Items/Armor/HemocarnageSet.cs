using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // HARDMODE -- SWORDSMAN (Crimson Trail).
    // Set bonus: you bank Crimson Trail 60% faster, so your technique is always loaded.
    [AutoloadEquip(EquipType.Head)]
    public class HemocarnageHelm : WarriorArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/HemocarnageHelm";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 13, rare: ItemRarityID.LightPurple, valueSilver: 200);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player) =>
            player.GetCritChance(DamageClass.Melee) += 10f;

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<HemocarnageChest>() &&
            legs.type == ModContent.ItemType<HemocarnageGreaves>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "Crimson Trail builds 60% faster";

            player.GetModPlayer<CrimsonTrailPlayer>().AccTrailGainMult *= 1.60f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<SteelboundHelm>(1)
                .AddRecipeGroup("EterniaAdamantite", 8)
                .AddIngredient(ItemID.SoulofNight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class HemocarnageChest : WarriorArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/HemocarnageChest";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 17, rare: ItemRarityID.LightPurple, valueSilver: 260);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Melee) += 0.12f;
            player.lifeSteal += 0.5f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<SteelboundChest>(1)
                .AddRecipeGroup("EterniaAdamantite", 13)
                .AddIngredient(ItemID.SoulofNight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class HemocarnageGreaves : WarriorArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/HemocarnageGreaves";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 13, rare: ItemRarityID.LightPurple, valueSilver: 200);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Melee) += 6f;
            player.moveSpeed += 0.08f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<SteelboundGreaves>(1)
                .AddRecipeGroup("EterniaAdamantite", 10)
                .AddIngredient(ItemID.SoulofNight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

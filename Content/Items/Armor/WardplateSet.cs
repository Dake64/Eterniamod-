using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // HARDMODE -- GUARDIAN (the Aura).
    // Set bonus: the Defensive Aura -- the Guardian's actual weapon -- hits harder and reaches
    // further, through the same Acc* hooks the shield accessories use. Does nothing without a
    // shield equipped, and nothing for any other class.
    [AutoloadEquip(EquipType.Head)]
    public class WardplateHelm : WarriorArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/WardplateHelm";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 15, rare: ItemRarityID.LightPurple, valueSilver: 200);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player) =>
            player.statDefense += 4;

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<WardplateChest>() &&
            legs.type == ModContent.ItemType<WardplateGreaves>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "Your Defensive Aura hits 25% harder and reaches further";

            var guardian = player.GetModPlayer<GuardianPlayer>();
            guardian.AccAuraDamage += 0.25f;
            guardian.AccAuraRadius += 0.20f;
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
    public class WardplateChest : WarriorArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/WardplateChest";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 20, rare: ItemRarityID.LightPurple, valueSilver: 260);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player)
        {
            player.statDefense += 6;
            player.endurance += 0.05f;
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
    public class WardplateGreaves : WarriorArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/WardplateGreaves";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 15, rare: ItemRarityID.LightPurple, valueSilver: 200);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player) =>
            player.statDefense += 4;

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<SteelboundGreaves>(1)
                .AddRecipeGroup("EterniaAdamantite", 10)
                .AddIngredient(ItemID.SoulofNight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // HARDMODE -- ENERGY GUNNER (Temperature).
    // Set bonus: energy weapons run 25% cooler and vent 60% faster -- the whole set exists to let
    // you PARK in the 70-99% critical zone instead of just visiting it.
    [AutoloadEquip(EquipType.Head)]
    public class ReactorSuitHelm : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/ReactorSuitHelm";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 12, rare: ItemRarityID.Yellow, valueSilver: 260);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player) =>
            player.GetCritChance(DamageClass.Ranged) += 10f;

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<ReactorSuitChest>() &&
            legs.type == ModContent.ItemType<ReactorSuitGreaves>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus =
                "Energy weapons run 25% cooler and vent 60% faster. Live in the critical zone.";

            var energy = player.GetModPlayer<EnergyShooterPlayer>();
            energy.AccHeatPerShotMult *= 0.75f;
            energy.AccCoolRateMult *= 1.60f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient(ItemID.ChlorophyteBar, 10)
                .AddIngredient<PlasmaCore>(8)
                .AddIngredient<AncientBattery>(5)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class ReactorSuitChest : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/ReactorSuitChest";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 16, rare: ItemRarityID.Yellow, valueSilver: 320);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player) =>
            player.GetDamage(DamageClass.Ranged) += 0.14f;

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient(ItemID.ChlorophyteBar, 16)
                .AddIngredient<PlasmaCore>(12)
                .AddIngredient<AncientBattery>(8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class ReactorSuitGreaves : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/ReactorSuitGreaves";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 12, rare: ItemRarityID.Yellow, valueSilver: 260);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetAttackSpeed(DamageClass.Ranged) += 0.10f;
            player.moveSpeed += 0.08f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient(ItemID.ChlorophyteBar, 12)
                .AddIngredient<PlasmaCore>(10)
                .AddIngredient<AncientBattery>(6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // HARDMODE -- TECH SUMMONER (ASSEMBLE, D-054; the Power Core until 2026-12-09).
    // Set bonus: scrap fills the bar 60% faster and the suit's plates are 20% thicker. This is the
    // engineer's set: it leans into the subclass's defensive, always-uptime feel.
    [AutoloadEquip(EquipType.Head)]
    public class ExoframeHelm : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/ExoframeHelm";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 12, rare: ItemRarityID.Yellow, valueSilver: 280);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player)
        {
            player.maxMinions += 1;
            player.statDefense += 4;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<ExoframeChest>() &&
            legs.type == ModContent.ItemType<ExoframeGreaves>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus =
                "Scrap fills the bar 60% faster, and the suit's plates are 20% thicker";

            var tech = player.GetModPlayer<TechSummonerPlayer>();
            tech.AccScrapGainMult *= 1.60f;
            tech.AccPlateBonus += 0.20f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient(ItemID.ChlorophyteBar, 10)
                .AddIngredient<DroneChassis>(3)
                .AddIngredient<CommandChip>(3)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class ExoframeChest : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/ExoframeChest";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 16, rare: ItemRarityID.Yellow, valueSilver: 340);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player)
        {
            player.maxMinions += 1;
            player.GetDamage(DamageClass.Summon) += 0.14f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient(ItemID.ChlorophyteBar, 16)
                .AddIngredient<DroneChassis>(5)
                .AddIngredient<ServoCore>(5)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class ExoframeGreaves : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/ExoframeGreaves";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 12, rare: ItemRarityID.Yellow, valueSilver: 280);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.statDefense += 4;
            player.moveSpeed += 0.08f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient(ItemID.ChlorophyteBar, 12)
                .AddIngredient<ServoCore>(4)
                .AddIngredient<CommandChip>(4)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

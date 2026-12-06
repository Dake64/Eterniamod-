using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // HARDMODE -- ADVANCED SUMMONER (Legion / Command).
    // Set bonus: +2 minions (and the legion costs HALF a slot each, so that is really +4 bodies),
    // a full roster is worth more, and Command charges faster. Everything this class wants.
    [AutoloadEquip(EquipType.Head)]
    public class LegionRegaliaHood : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/LegionRegaliaHood";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 10, rare: ItemRarityID.Yellow, valueSilver: 270);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player)
        {
            player.maxMinions += 1;
            player.GetDamage(DamageClass.Summon) += 0.08f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<LegionRegaliaChest>() &&
            legs.type == ModContent.ItemType<LegionRegaliaLeggings>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus =
                "+2 minions, your Ascension's echoes hit harder, and Command fills 50% faster";

            var legion = player.GetModPlayer<AdvancedSummonerPlayer>();
            legion.AccCommandRateMult *= 1.50f;
            legion.AccEchoShare += 0.10f; // the LEGION bonus went with D-052; step 3 reworks the set

            player.maxMinions += 2;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient(ItemID.ChlorophyteBar, 10)
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class LegionRegaliaChest : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/LegionRegaliaChest";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 14, rare: ItemRarityID.Yellow, valueSilver: 330);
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
                .AddIngredient(ItemID.SoulofLight, 12)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class LegionRegaliaLeggings : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/LegionRegaliaLeggings";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 10, rare: ItemRarityID.Yellow, valueSilver: 270);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetAttackSpeed(DamageClass.Summon) += 0.10f;
            player.moveSpeed += 0.08f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient(ItemID.ChlorophyteBar, 12)
                .AddIngredient(ItemID.SoulofLight, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

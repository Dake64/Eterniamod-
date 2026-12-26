using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // POST-PLANTERA -- CURSED MAGE (the edge), the middle rung. Corruption is both this class's
    // power AND its poison, so the armour is not "safer" -- it shoves you further onto the ladder
    // you already climb: +40 worn Corruption (a floor that never bleeds off), and the Collapse
    // line ten points higher, so you can ride closer to the top before the curse turns on you.
    // It was +55 worn and nothing else until 2026-09-24 -- in a curse outfit that alone sat
    // past the Collapse line, before the worn Corruption was capped at half the scale.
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
            player.setBonus = "+40 worn Corruption, and the Collapse starts 10 points higher. Your power and your poison, both.";

            var cursed = player.GetModPlayer<CursedMagePlayer>();

            if (!cursed.IsActiveCursedMage())
            {
                return;
            }

            cursed.BaseCorruption += 40;
            cursed.AccCollapseHeadroom += 10;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<HexbinderHat>(1)
                .AddIngredient(ItemID.SpectreBar, 8)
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
                .AddIngredient<HexbinderRobe>(1)
                .AddIngredient(ItemID.SpectreBar, 13)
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
                .AddIngredient<HexbinderLeggings>(1)
                .AddIngredient(ItemID.SpectreBar, 10)
                .AddIngredient(ItemID.SoulofNight, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // POST-GOLEM -- CURSED MAGE (the Burst), the last rung and the definitive set before the
    // Moon Lord. Hexbinder fed the CLIMB, Blightweave paid for the EDGE; this one is the BURST:
    // its power stronger and longer, and more energy back, so the valve you open at the
    // Collapse line is also the biggest thing you do. Boundless's place in the Infinity Mage's
    // ladder, for the curse. (Until 2026-10-01 the Burst was a blast: a quarter harder, 15% wider.)
    //
    // A cowl the horns have grown through, over a robe and a cape, in black-crimson with violet
    // fire in the eyes: the pact, paid.
    [AutoloadEquip(EquipType.Head)]
    public class RuinswornHood : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/RuinswornHood";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 13, rare: ItemRarityID.Cyan, valueSilver: 320);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Magic) += 0.12f;
            player.GetCritChance(DamageClass.Magic) += 6f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<RuinswornRobe>() &&
            legs.type == ModContent.ItemType<RuinswornLeggings>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus =
                "Your Cursed Burst's power is 15% stronger, lasts 15% longer and hands back 20 more Cursed Energy";

            var cursed = player.GetModPlayer<CursedMagePlayer>();

            if (!cursed.IsActiveCursedMage())
            {
                return;
            }

            cursed.AccBurstPower += 0.15f;
            cursed.AccBurstDuration += 0.15f;
            cursed.AccBurstRefund += 20;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<BlightweaveHood>(1)
                .AddIngredient(ItemID.SpectreBar, 6)
                .AddIngredient<NullsteelBar>(6)
                .AddIngredient(ItemID.SoulofFright, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class RuinswornRobe : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/RuinswornRobe";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 17, rare: ItemRarityID.Cyan, valueSilver: 400);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Magic) += 0.14f;
            player.statLifeMax2 += 20;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<BlightweaveRobe>(1)
                .AddIngredient(ItemID.SpectreBar, 8)
                .AddIngredient<NullsteelBar>(8)
                .AddIngredient(ItemID.SoulofFright, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class RuinswornLeggings : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/RuinswornLeggings";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 13, rare: ItemRarityID.Cyan, valueSilver: 320);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Magic) += 8f;
            player.moveSpeed += 0.10f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<BlightweaveLeggings>(1)
                .AddIngredient(ItemID.SpectreBar, 7)
                .AddIngredient<NullsteelBar>(7)
                .AddIngredient(ItemID.SoulofFright, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

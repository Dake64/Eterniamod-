using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // HARDMODE -- ELEMENTALIST (the flow), the middle rung. Attuner fed the CHARGE; this one is
    // the FLOW between the elements: you swap almost instantly AND every Surge lasts longer --
    // both halves of the swap, which the accessories force you to choose between. Quintessence,
    // after Golem, is the Ultimate.
    //
    // Gated on being an Elementalist since 2026-09-24, like every rung of every ladder: its
    // hooks were only ever read by one, but the rule is that the set says so itself.
    [AutoloadEquip(EquipType.Head)]
    public class PrismaticHood : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/PrismaticHood";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 10, rare: ItemRarityID.LightPurple, valueSilver: 220);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Magic) += 8f;
            player.statManaMax2 += 60;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<PrismaticRobe>() &&
            legs.type == ModContent.ItemType<PrismaticLeggings>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "Your element's mastery grows twice as fast, and the Surge after your Ultimate lasts 3 seconds longer";

            var elem = player.GetModPlayer<ElementalistPlayer>();

            if (!elem.IsActiveElementalist())
            {
                return;
            }

            elem.AccMasteryGain += 1f;
            elem.AccSurgeBonusTicks += 180;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient(ItemID.HallowedBar, 12)
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class PrismaticRobe : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/PrismaticRobe";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 13, rare: ItemRarityID.LightPurple, valueSilver: 280);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Magic) += 0.14f;
            player.statManaMax2 += 60;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient(ItemID.HallowedBar, 18)
                .AddIngredient(ItemID.SoulofLight, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class PrismaticLeggings : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/PrismaticLeggings";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 10, rare: ItemRarityID.LightPurple, valueSilver: 220);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.manaCost -= 0.10f;
            player.moveSpeed += 0.08f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient(ItemID.HallowedBar, 14)
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

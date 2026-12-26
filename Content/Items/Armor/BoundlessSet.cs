using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // POST-GOLEM -- INFINITY MAGE (the Arcane Overload), the last rung and the definitive set
    // before the Moon Lord. Manaweave fed the WELL, Everflow paid off the BRIM; this one is the
    // OVERLOAD: it runs a quarter longer, hits harder, and leaves a quarter more of the well
    // behind -- which at Plantera's tier (half kept) means you come out of an Overload with
    // three quarters of a well and the key already resting. Rampart's place in the Guardian's
    // ladder, for the Mage.
    //
    // A robe under a spilling mantle, in white-blue: the well worn.
    [AutoloadEquip(EquipType.Head)]
    public class BoundlessCrown : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/BoundlessCrown";

        // A crown, not a helm: the hair shows under it.
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            if (!Main.dedServ)
            {
                ArmorIDs.Head.Sets.DrawFullHair[Item.headSlot] = true;
            }
        }

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 13, rare: ItemRarityID.Cyan, valueSilver: 320);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Magic) += 0.12f;
            player.statManaMax2 += 30;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<BoundlessRobe>() &&
            legs.type == ModContent.ItemType<BoundlessLeggings>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus =
                "Your Arcane Overload runs 25% longer, hits 10% harder, and leaves a quarter more of the well";

            var mage = player.GetModPlayer<InfinityMagePlayer>();

            if (!mage.IsActiveInfinityMage())
            {
                return;
            }

            mage.AccOverloadDurationMult *= 1.25f;
            mage.AccOverloadPower += 0.10f;
            mage.AccOverloadKeep += 0.25f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<EverflowCrown>(1)
                .AddIngredient(ItemID.SpectreBar, 6)
                .AddIngredient<NullsteelBar>(6)
                .AddIngredient(ItemID.SoulofMight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class BoundlessRobe : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/BoundlessRobe";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 17, rare: ItemRarityID.Cyan, valueSilver: 400);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Magic) += 0.16f;
            player.manaRegenBonus += 14;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<EverflowRobe>(1)
                .AddIngredient(ItemID.SpectreBar, 8)
                .AddIngredient<NullsteelBar>(8)
                .AddIngredient(ItemID.SoulofMight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class BoundlessLeggings : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/BoundlessLeggings";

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
                .AddIngredient<EverflowLeggings>(1)
                .AddIngredient(ItemID.SpectreBar, 6)
                .AddIngredient<NullsteelBar>(7)
                .AddIngredient(ItemID.SoulofMight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // EARLY HARDMODE -- INFINITY MAGE (the well). The first rung of the ladder, from the first
    // bars the Wall of Flesh opens: it does not touch the Arcane Overload at all, it just makes
    // the WELL fill and hold, which is the half of the loop a fresh Infinity Mage lives in
    // (the Overload is ten seconds away and burns everything). Wardplate's place in the
    // Guardian's ladder, for the Mage.
    //
    // Inert for any other class -- the pieces' own bonuses are plain Mage power, as every
    // ladder's are; only the set bonus is the subclass's, and it gates on being one.
    // The Mage's own hat -- vanilla's Wizard Hat silhouette, because the Infinity Mage IS the
    // plain Mage, perfected (owner, 2026-09-23: "una version mejorada del mago que ya existe").
    [AutoloadEquip(EquipType.Head)]
    public class ManaweaveHat : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/ManaweaveHat";

        // A hat, not a helm: the hair shows under the brim, the way vanilla draws its hats.
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            if (!Main.dedServ)
            {
                ArmorIDs.Head.Sets.DrawHatHair[Item.headSlot] = true;
            }
        }

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 8, rare: ItemRarityID.Pink, valueSilver: 160);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Magic) += 0.06f;
            player.statManaMax2 += 20;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<ManaweaveRobe>() &&
            legs.type == ModContent.ItemType<ManaweaveLeggings>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "Your Overflow builds 20% faster and settles 20% slower";

            var mage = player.GetModPlayer<InfinityMagePlayer>();

            if (!mage.IsActiveInfinityMage())
            {
                return;
            }

            mage.AccOverflowGainMult *= 1.20f;
            mage.AccOverflowDecayMult *= 0.80f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<EmberweaveHood>(1)
                .AddRecipeGroup("EterniaAdamantite", 7)
                .AddIngredient(ItemID.SoulofNight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class ManaweaveRobe : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/ManaweaveRobe";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 11, rare: ItemRarityID.Pink, valueSilver: 210);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Magic) += 0.09f;
            player.manaRegenBonus += 6;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<EmberweaveRobe>(1)
                .AddRecipeGroup("EterniaAdamantite", 11)
                .AddIngredient(ItemID.SoulofNight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class ManaweaveLeggings : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/ManaweaveLeggings";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 8, rare: ItemRarityID.Pink, valueSilver: 160);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.statManaMax2 += 10;
            player.moveSpeed += 0.06f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<EmberweaveLeggings>(1)
                .AddRecipeGroup("EterniaAdamantite", 8)
                .AddIngredient(ItemID.SoulofNight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

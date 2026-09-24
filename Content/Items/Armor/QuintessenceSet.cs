using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // POST-GOLEM -- ELEMENTALIST (the Ultimate), the last rung and the definitive set before the
    // Moon Lord. Attuner fed the CHARGE, Prismatic the FLOW between the elements; this one is the
    // ULTIMATE: it hits a quarter harder, reaches further, and leaves a fifth of the charge
    // behind, so the next one comes sooner. Boundless's place in the Infinity Mage's ladder,
    // Ruinsworn's in the Cursed Mage's.
    //
    // A gold circlet with five points, each lit in its element -- fire, ice, lightning, wind,
    // earth, the order of the gems over your head, the storm the tallest -- over a sapphire robe
    // and a gold cape: the five, crowned.
    [AutoloadEquip(EquipType.Head)]
    public class QuintessenceCrown : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/QuintessenceCrown";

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
            player.GetCritChance(DamageClass.Magic) += 6f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<QuintessenceRobe>() &&
            legs.type == ModContent.ItemType<QuintessenceLeggings>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "Your Ultimate hits 25% harder, reaches 15% further and leaves 20 charge behind";

            var elem = player.GetModPlayer<ElementalistPlayer>();

            if (!elem.IsActiveElementalist())
            {
                return;
            }

            elem.AccUltimateDamage += 0.25f;
            elem.AccUltimateRadius += 0.15f;
            elem.AccChargeKeep += 20f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient(ItemID.SpectreBar, 8)
                .AddIngredient<NullsteelBar>(8)
                .AddIngredient(ItemID.SoulofSight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class QuintessenceRobe : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/QuintessenceRobe";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 17, rare: ItemRarityID.Cyan, valueSilver: 400);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Magic) += 0.14f;
            player.statManaMax2 += 40;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient(ItemID.SpectreBar, 12)
                .AddIngredient<NullsteelBar>(12)
                .AddIngredient(ItemID.SoulofSight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class QuintessenceLeggings : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/QuintessenceLeggings";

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
                .AddIngredient(ItemID.SpectreBar, 10)
                .AddIngredient<NullsteelBar>(10)
                .AddIngredient(ItemID.SoulofSight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

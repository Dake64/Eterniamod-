using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // POST-GOLEM -- ELEMENTALIST (the infusion), the last rung and the definitive set before the
    // Moon Lord. Attuner feeds the LINK, Prismatic the MASTERY; this one is the INFUSION: its
    // missiles hit a quarter harder, it lasts longer, and it leaves a fifth of the Link behind, so
    // the next one comes sooner (it was the Ultimate's -- harder, further -- until the infusion
    // took its place, 2026-10-01). Boundless's place in the Infinity Mage's ladder, Ruinsworn's in
    // the Cursed Mage's.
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
            player.setBonus = "Your infused missiles hit 25% harder, the infusion lasts 15% longer, and it leaves 20 Link behind";

            var elem = player.GetModPlayer<ElementalistPlayer>();

            if (!elem.IsActiveElementalist())
            {
                return;
            }

            elem.AccInfusionPower += 0.25f;
            elem.AccInfusionDuration += 0.15f;
            elem.AccLinkKeep += 20f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<PrismaticHood>(1)
                .AddIngredient(ItemID.SpectreBar, 6)
                .AddIngredient<NullsteelBar>(6)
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
                .AddIngredient<PrismaticRobe>(1)
                .AddIngredient(ItemID.SpectreBar, 8)
                .AddIngredient<NullsteelBar>(8)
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
                .AddIngredient<PrismaticLeggings>(1)
                .AddIngredient(ItemID.SpectreBar, 7)
                .AddIngredient<NullsteelBar>(7)
                .AddIngredient(ItemID.SoulofSight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

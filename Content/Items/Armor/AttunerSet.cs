using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // EARLY HARDMODE -- ELEMENTALIST (the Link). The first rung of the ladder, from the first
    // bars the Wall of Flesh opens: it does not touch the element, it makes the ELEMENTAL LINK --
    // every cast fills it more, and it fills a little on its own -- which is the half of the loop a
    // freshly promoted Elementalist lives in (the infusion is ten seconds of casting away; the
    // Ultimate was, until the infusion took its place on 2026-10-01). Manaweave's place in the
    // Infinity Mage's ladder, Hexbinder's in the Cursed Mage's.
    //
    // Inert for any other class -- the pieces' own bonuses are plain Mage power, as every
    // ladder's are; only the set bonus is the subclass's, and it gates on being one.
    // A wrapped headcloth with a sky-blue stone at the brow and a plume, over an ochre robe and an
    // ivory mantle: the wanderer who listens to the elements. Not a hood (five Mage sets wear
    // one), not a hat (the Mage's and the witch's).
    [AutoloadEquip(EquipType.Head)]
    public class AttunerWrap : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/AttunerWrap";

        // A wrap, not a hood: the hair shows below it, the way vanilla draws its hats.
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
            body.type == ModContent.ItemType<AttunerMantle>() &&
            legs.type == ModContent.ItemType<AttunerLeggings>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "Every cast fills your Elemental Link 25% more, and the Link fills by 1 a second on its own";

            var elem = player.GetModPlayer<ElementalistPlayer>();

            if (!elem.IsActiveElementalist())
            {
                return;
            }

            elem.AccLinkGain += 0.25f;
            elem.AccLinkRegen += 1f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<EmberweaveHood>(1)
                .AddRecipeGroup("EterniaAdamantite", 7)
                .AddIngredient(ItemID.SoulofLight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class AttunerMantle : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/AttunerMantle";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 11, rare: ItemRarityID.Pink, valueSilver: 210);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Magic) += 0.08f;
            player.manaCost -= 0.06f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<EmberweaveRobe>(1)
                .AddRecipeGroup("EterniaAdamantite", 10)
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class AttunerLeggings : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/AttunerLeggings";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 8, rare: ItemRarityID.Pink, valueSilver: 160);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Magic) += 4f;
            player.moveSpeed += 0.06f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<EmberweaveLeggings>(1)
                .AddRecipeGroup("EterniaAdamantite", 8)
                .AddIngredient(ItemID.SoulofLight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

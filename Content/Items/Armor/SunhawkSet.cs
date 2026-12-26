using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // POST-GOLEM -- ARCHER (the eye), the last rung and the definitive set before the Moon Lord
    // (2026-10-02, the Archer pass). Stalker feeds the PREY, Hawkeye Garb the RHYTHM; this one is
    // the HAWK'S EYE itself: it lasts longer, its Perfect Shots hit harder, and it leaves some
    // Concentration behind when it closes, so the next one comes sooner. Quintessence's place in
    // the Elementalist's ladder, Ruinsworn's in the Cursed Mage's.
    //
    // A raptor's helm with a golden beak over the face and cream feathers swept back off the crown,
    // a bronze breastplate under a feathered cloak, armoured tassets: the hawk itself.
    [AutoloadEquip(EquipType.Head)]
    public class SunhawkHelm : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/SunhawkHelm";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 13, rare: ItemRarityID.Cyan, valueSilver: 320);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Ranged) += 0.12f;
            player.GetCritChance(DamageClass.Ranged) += 6f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<SunhawkCuirass>() &&
            legs.type == ModContent.ItemType<SunhawkGreaves>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "Your Hawk's Eye lasts 1 second longer and its Perfect Shots hit 15% harder; when it closes, 30 Concentration stays";

            var archer = player.GetModPlayer<ArcherPlayer>();

            if (!archer.IsActiveArcher())
            {
                return;
            }

            archer.AccEyeBonusTicks += 60;
            archer.AccPerfectDamage += 0.15f;
            archer.AccEyeKeep += 30f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<HawkeyeGarbHood>(1)
                .AddIngredient(ItemID.ShroomiteBar, 6)
                .AddIngredient<NullsteelBar>(6)
                .AddIngredient(ItemID.SoulofFlight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class SunhawkCuirass : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/SunhawkCuirass";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 17, rare: ItemRarityID.Cyan, valueSilver: 400);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Ranged) += 0.14f;
            player.ammoCost80 = true;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<HawkeyeGarbChest>(1)
                .AddIngredient(ItemID.ShroomiteBar, 8)
                .AddIngredient<NullsteelBar>(8)
                .AddIngredient(ItemID.SoulofFlight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class SunhawkGreaves : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/SunhawkGreaves";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 13, rare: ItemRarityID.Cyan, valueSilver: 320);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Ranged) += 8f;
            player.moveSpeed += 0.10f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<HawkeyeGarbLeggings>(1)
                .AddIngredient(ItemID.ShroomiteBar, 7)
                .AddIngredient<NullsteelBar>(7)
                .AddIngredient(ItemID.SoulofFlight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

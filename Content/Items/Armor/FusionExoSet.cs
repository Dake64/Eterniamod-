using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // POST-GOLEM -- ENERGY GUNNER (the red line), the last rung and the definitive set before the
    // Moon Lord (2026-12-05, the Energy Gunner pass, step 3 of D-051): Shroomite, the Ranger's own
    // bar, Nullsteel, the Marshal's and Sunhawk's rung, and the Plasma Cores the Martians carry.
    // Coilwright teaches the CYCLE, the Reactor Suit feeds the DISCHARGE; the Fusion Exo lives at
    // the RED LINE -- it starts lower, so more of your Discharges are Overloads, and an Overload
    // pays more. The plant runs hot on purpose.
    //
    // A closed white helm with one wide visor glowing fusion-orange across the face, plated
    // shoulders over a pale cuirass, and armoured tassets: the suit that walks into the reactor.
    [AutoloadEquip(EquipType.Head)]
    public class FusionExoHelm : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/FusionExoHelm";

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
            body.type == ModContent.ItemType<FusionExoPlate>() &&
            legs.type == ModContent.ItemType<FusionExoGreaves>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "The red line starts 10% lower, and an OVERLOAD multiplies by 0.25 more";

            var energy = player.GetModPlayer<EnergyShooterPlayer>();

            if (!energy.IsActiveEnergyGunner())
            {
                return;
            }

            energy.AccRedLineDrop += 10f;
            energy.AccOverloadBonus += 0.25f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<ReactorSuitHelm>(1)
                .AddIngredient(ItemID.ShroomiteBar, 6)
                .AddIngredient<NullsteelBar>(6)
                .AddIngredient<PlasmaCore>(4)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class FusionExoPlate : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/FusionExoPlate";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 17, rare: ItemRarityID.Cyan, valueSilver: 400);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        // Energy weapons spend no ammo, so the Marshal's and Sunhawk's ammo saving would be dead
        // weight here: a little crit in its place.
        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Ranged) += 0.14f;
            player.GetCritChance(DamageClass.Ranged) += 4f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<ReactorSuitChest>(1)
                .AddIngredient(ItemID.ShroomiteBar, 8)
                .AddIngredient<NullsteelBar>(8)
                .AddIngredient<PlasmaCore>(6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class FusionExoGreaves : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/FusionExoGreaves";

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
                .AddIngredient<ReactorSuitGreaves>(1)
                .AddIngredient(ItemID.ShroomiteBar, 7)
                .AddIngredient<NullsteelBar>(7)
                .AddIngredient<PlasmaCore>(5)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // HARDMODE, AFTER THE MECHANICAL BOSSES -- ENERGY GUNNER (the Discharge), the middle rung of the
    // ladder. Coilwright teaches the CYCLE; the Reactor Suit feeds the DISCHARGE itself: your shots
    // heat less, so more of them -- and more of their damage -- fit in the heat before it is full,
    // and the Discharge pays more for what it holds. The Fusion Exo is the RED LINE after it. The
    // Gunslinger Rig's place in the Gunslinger's ladder, and its bar: Chlorophyte.
    //
    // Until 2026-12-05 (D-051) it was the Energy Gunner's only set, and its bonus served the old
    // thermostat: "run 25% cooler and vent 60% faster -- live in the critical zone". The zone gives
    // fire rate only now, and venting faster throws away what the heat stored, so the bonus became
    // the Discharge's. Its pieces came down from Yellow to the middle rung's Lime and numbers.
    [AutoloadEquip(EquipType.Head)]
    public class ReactorSuitHelm : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/ReactorSuitHelm";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 12, rare: ItemRarityID.Lime, valueSilver: 240);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player) =>
            player.GetCritChance(DamageClass.Ranged) += 10f;

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<ReactorSuitChest>() &&
            legs.type == ModContent.ItemType<ReactorSuitGreaves>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus =
                "Your energy shots heat 15% less, so more of them fit in the heat, and the Discharge pays 20% more";

            var energy = player.GetModPlayer<EnergyShooterPlayer>();

            if (!energy.IsActiveEnergyGunner())
            {
                return;
            }

            energy.AccHeatPerShotMult *= 0.85f;
            energy.AccDischargePower += 0.20f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<CoilwrightGoggles>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 7)
                .AddIngredient<PlasmaCore>(8)
                .AddIngredient<AncientBattery>(5)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class ReactorSuitChest : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/ReactorSuitChest";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 15, rare: ItemRarityID.Lime, valueSilver: 300);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player) =>
            player.GetDamage(DamageClass.Ranged) += 0.14f;

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<CoilwrightHarness>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 11)
                .AddIngredient<PlasmaCore>(12)
                .AddIngredient<AncientBattery>(8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class ReactorSuitGreaves : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/ReactorSuitGreaves";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 12, rare: ItemRarityID.Lime, valueSilver: 240);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        // +6% ranged speed (it was +10%: with the visor's +10 crit the set stood above the Gunslinger
        // Rig and the Hawkeye Garb, its rung's peers).
        public override void UpdateEquip(Player player)
        {
            player.GetAttackSpeed(DamageClass.Ranged) += 0.06f;
            player.moveSpeed += 0.08f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<CoilwrightBoots>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 8)
                .AddIngredient<PlasmaCore>(10)
                .AddIngredient<AncientBattery>(6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

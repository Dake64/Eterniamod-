using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // EARLY HARDMODE -- ENERGY GUNNER (the cycle), the first rung of the ladder (2026-12-05, the
    // Energy Gunner pass, step 3 of D-051), from the first bars the Wall of Flesh opens. A freshly
    // promoted Energy Gunner has to LEARN the heat's cycle -- fire, fill, spend -- so this set makes
    // the cycle forgiving: the Discharge is ready sooner, and a pause to dodge does not throw away
    // what the heat stored (it cools half as fast). The Duelist's place in the Gunslinger's ladder.
    //
    // Inert for any other class -- the pieces' own bonuses are plain Ranger power, as every
    // ladder's are; only the set bonus is the subclass's, and it gates on being one.
    // A tinkerer's leather cap with brass goggles strapped over the eyes, copper coils wound on the
    // shoulders over a leather harness with an energy crystal at the chest, and wrapped boots: the
    // workshop, not the reactor (the Reactor Suit) or the fusion plant (the Fusion Exo).
    [AutoloadEquip(EquipType.Head)]
    public class CoilwrightGoggles : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/CoilwrightGoggles";

        // A cap: the hair shows below it, the way vanilla draws its hats.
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
            player.GetDamage(DamageClass.Ranged) += 0.06f;
            player.GetCritChance(DamageClass.Ranged) += 4f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<CoilwrightHarness>() &&
            legs.type == ModContent.ItemType<CoilwrightBoots>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "The Discharge is ready with 10% less heat, and as your heat cools, what it stored cools half as fast";

            var energy = player.GetModPlayer<EnergyShooterPlayer>();

            if (!energy.IsActiveEnergyGunner())
            {
                return;
            }

            energy.AccReadyDrop += 10f;
            energy.AccStoreKeep += 0.5f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<HuntersGarbHood>(1)
                .AddRecipeGroup("EterniaAdamantite", 7)
                .AddIngredient<EnergyCrystal>(4)
                .AddIngredient(ItemID.SoulofLight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class CoilwrightHarness : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/CoilwrightHarness";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 11, rare: ItemRarityID.Pink, valueSilver: 210);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Ranged) += 0.08f;
            player.GetCritChance(DamageClass.Ranged) += 4f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<HuntersGarbChest>(1)
                .AddRecipeGroup("EterniaAdamantite", 10)
                .AddIngredient<EnergyCrystal>(6)
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class CoilwrightBoots : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/CoilwrightBoots";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 8, rare: ItemRarityID.Pink, valueSilver: 160);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Ranged) += 4f;
            player.moveSpeed += 0.08f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<HuntersGarbLeggings>(1)
                .AddRecipeGroup("EterniaAdamantite", 8)
                .AddIngredient<EnergyCrystal>(5)
                .AddIngredient(ItemID.SoulofLight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

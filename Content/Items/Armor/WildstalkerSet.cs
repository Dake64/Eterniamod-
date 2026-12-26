using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Taming;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // EARLY HARDMODE -- BEAST TAMER (the hunt), the first rung of the ladder (2026-12-08, step 7 of
    // D-053): leather, Souls of Night and griffin feathers from the Hallow's sky. A freshly promoted
    // Beast Tamer has to LEARN the blood -- bite, bleed, feed -- so this set fills Ferocity faster and
    // pays for every prey that falls bleeding.
    //
    // Inert for any other class -- the pieces' own bonuses are plain Summoner power (slots and summon
    // damage), as every ladder's are; only the set bonus is the subclass's, and it gates on being one.
    // A wolf-pelt hood with its ears still on, a ragged hide coat, and hunter's boots: the one who
    // tracks the pack, not the alpha's hide (Alphahide) nor the beast of old it becomes (Primeval).
    [AutoloadEquip(EquipType.Head)]
    public class WildstalkerHood : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/WildstalkerHood";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 6, rare: ItemRarityID.Pink, valueSilver: 150);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player)
        {
            player.maxMinions += 1;
            player.GetDamage(DamageClass.Summon) += 0.06f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<WildstalkerCoat>() &&
            legs.type == ModContent.ItemType<WildstalkerBoots>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "Ferocity fills 25% faster, and every prey that dies bleeding gives 5 more";

            var tamer = player.GetModPlayer<BeastTamerPlayer>();

            if (!tamer.IsActiveBeastTamer())
            {
                return;
            }

            tamer.AccFerocityGainMult *= 1.25f;
            tamer.AccPreyFill += 5f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<PackmasterHood>(1)
                .AddIngredient(ItemID.Leather, 6)
                .AddIngredient(ItemID.SoulofNight, 6)
                .AddIngredient<GriffinFeather>(2)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class WildstalkerCoat : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/WildstalkerCoat";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 9, rare: ItemRarityID.Pink, valueSilver: 200);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player)
        {
            player.maxMinions += 1;
            player.GetDamage(DamageClass.Summon) += 0.08f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<PackmasterChest>(1)
                .AddIngredient(ItemID.Leather, 8)
                .AddIngredient(ItemID.SoulofNight, 8)
                .AddIngredient<GriffinFeather>(3)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class WildstalkerBoots : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/WildstalkerBoots";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 7, rare: ItemRarityID.Pink, valueSilver: 150);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetAttackSpeed(DamageClass.Summon) += 0.06f;
            player.moveSpeed += 0.08f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<PackmasterLeggings>(1)
                .AddIngredient(ItemID.Leather, 7)
                .AddIngredient(ItemID.SoulofNight, 6)
                .AddIngredient<GriffinFeather>(2)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

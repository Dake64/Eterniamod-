using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Taming;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // AFTER THE MECHANICAL BOSSES -- BEAST TAMER (the bond), the middle rung of the ladder (reworked
    // 2026-12-08, step 7 of D-053): chlorophyte and manticore spines from the desert. The Wildstalker
    // fills the bar and the Primeval deepens the form; the Alphahide keeps the pack standing -- your
    // creatures have 20% more life, and your tamer whips heal 30% more.
    //
    // Until 2026-12-08 it was "Ferocity 60% faster and the Primal Form 20% harder", any Summoner's,
    // from Spooky Wood (a Pumpkin Moon wood, after Plantera) at the mechanical bosses' rung.
    //
    // Inert for any other class -- the pieces' own bonuses are plain Summoner power (slots and summon
    // damage), as every ladder's are; only the set bonus is the subclass's, and it gates on being one.
    [AutoloadEquip(EquipType.Head)]
    public class AlphahideHood : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/AlphahideHood";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 10, rare: ItemRarityID.Yellow, valueSilver: 270);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player)
        {
            player.maxMinions += 1;
            player.GetDamage(DamageClass.Summon) += 0.08f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<AlphahideChest>() &&
            legs.type == ModContent.ItemType<AlphahideGreaves>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "Your creatures have 20% more life, and your tamer whips heal 30% more";

            var tamer = player.GetModPlayer<BeastTamerPlayer>();

            if (!tamer.IsActiveBeastTamer())
            {
                return;
            }

            tamer.AccCreatureLife += 0.20f;
            tamer.AccWhipHeal += 0.30f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<WildstalkerHood>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 7)
                .AddIngredient<ManticoreSpine>(2)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class AlphahideChest : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/AlphahideChest";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 14, rare: ItemRarityID.Yellow, valueSilver: 330);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player)
        {
            player.maxMinions += 1;
            player.GetDamage(DamageClass.Summon) += 0.14f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<WildstalkerCoat>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 11)
                .AddIngredient<ManticoreSpine>(3)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class AlphahideGreaves : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/AlphahideGreaves";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 10, rare: ItemRarityID.Yellow, valueSilver: 270);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetAttackSpeed(DamageClass.Summon) += 0.10f;
            player.moveSpeed += 0.08f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<WildstalkerBoots>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 8)
                .AddIngredient<ManticoreSpine>(2)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // AFTER THE MECHANICAL BOSSES -- ADVANCED SUMMONER (the Ascension), the middle rung of the ladder
    // (reworked 2026-12-06, step 3 of D-052). The Herald fills the bar; the Legion Regalia deepens
    // what the bar buys: the Ascension lasts a second longer, and its echoes carry 10% more of the
    // hit. (Until D-052 the set gave +2 minions to anyone and Command 50% faster; the slots are the
    // Ascendant's now, and the filling the Herald's.)
    //
    // Inert for any other class -- the pieces' own bonuses are plain Summoner power (slots and summon
    // damage), as every ladder's are; only the set bonus is the subclass's, and it gates on being one.
    [AutoloadEquip(EquipType.Head)]
    public class LegionRegaliaHood : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/LegionRegaliaHood";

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
            body.type == ModContent.ItemType<LegionRegaliaChest>() &&
            legs.type == ModContent.ItemType<LegionRegaliaLeggings>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus =
                "Your Ascension lasts 1 second longer, and its echoes carry 10% more of the hit";

            var legion = player.GetModPlayer<AdvancedSummonerPlayer>();

            if (!legion.IsActiveAdvancedSummoner())
            {
                return;
            }

            legion.AccAscensionBonusTicks += 60;
            legion.AccEchoShare += 0.10f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<HeraldCap>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 7)
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class LegionRegaliaChest : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/LegionRegaliaChest";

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
                .AddIngredient<HeraldMantle>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 11)
                .AddIngredient(ItemID.SoulofLight, 12)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class LegionRegaliaLeggings : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/LegionRegaliaLeggings";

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
                .AddIngredient<HeraldBoots>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 8)
                .AddIngredient(ItemID.SoulofLight, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

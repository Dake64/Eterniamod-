using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Taming;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // AFTER GOLEM -- BEAST TAMER (the form), the last rung of the ladder (2026-12-08, step 7 of D-053):
    // Beetle Husks (Golem), hydra scales from the jungle and Souls of Might. The Wildstalker fills the
    // bar and the Alphahide keeps the pack standing; the Primeval is the beast of old the pack turns
    // into -- two more creatures out, and the PRIMAL FORM hits 20% harder and lasts 2 seconds longer.
    //
    // Inert for any other class -- the pieces' own bonuses are plain Summoner power (slots and summon
    // damage), as every ladder's are; only the set bonus is the subclass's, and it gates on being one.
    // A great beast's skull crowned with antlers, its socket lit green, over a plate of jade scales and
    // tasset greaves: older than the alpha, and wilder.
    [AutoloadEquip(EquipType.Head)]
    public class PrimevalSkull : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/PrimevalSkull";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 11, rare: ItemRarityID.Cyan, valueSilver: 320);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player)
        {
            player.maxMinions += 1;
            player.GetDamage(DamageClass.Summon) += 0.12f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<PrimevalPlate>() &&
            legs.type == ModContent.ItemType<PrimevalGreaves>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "+2 minion slots, and the Primal Form hits 20% harder and lasts 2 seconds longer";

            var tamer = player.GetModPlayer<BeastTamerPlayer>();

            if (!tamer.IsActiveBeastTamer())
            {
                return;
            }

            player.maxMinions += 2;
            tamer.AccFrenzyDamage += 0.20f;
            tamer.AccFormBonusTicks += 120;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<AlphahideHood>(1)
                .AddIngredient(ItemID.BeetleHusk, 4)
                .AddIngredient<HydraScale>(1)
                .AddIngredient(ItemID.SoulofMight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class PrimevalPlate : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/PrimevalPlate";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 15, rare: ItemRarityID.Cyan, valueSilver: 400);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player)
        {
            player.maxMinions += 1;
            player.GetDamage(DamageClass.Summon) += 0.14f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<AlphahideChest>(1)
                .AddIngredient(ItemID.BeetleHusk, 6)
                .AddIngredient<HydraScale>(2)
                .AddIngredient(ItemID.SoulofMight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class PrimevalGreaves : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/PrimevalGreaves";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 11, rare: ItemRarityID.Cyan, valueSilver: 320);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Summon) += 0.08f;
            player.moveSpeed += 0.10f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<AlphahideGreaves>(1)
                .AddIngredient(ItemID.BeetleHusk, 4)
                .AddIngredient<HydraScale>(1)
                .AddIngredient(ItemID.SoulofMight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

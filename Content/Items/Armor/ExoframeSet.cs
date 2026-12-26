using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // AFTER THE MECHANICAL BOSSES -- TECH SUMMONER (the suit), the middle rung of the ladder (reworked
    // 2026-12-10, step 6 of D-054): chlorophyte and the subclass's own drone parts. The Salvager fills
    // the bar and the Dreadnought is the arsenal; the Exoframe holds the SUIT -- its plates 20% thicker,
    // and it lasts 2 seconds longer.
    //
    // Until 2026-12-10 it was the Tech Summoner's only set: scrap 60% faster and plates 20% thicker
    // (the Power Core's "+60% charge" before ASSEMBLE), any Summoner's, at 12/16/12 defense. The
    // filling went to the Salvager; its pieces came down to the middle rung's numbers (the
    // Alphahide's and the Legion Regalia's).
    //
    // Inert for any other class -- the pieces' own bonuses are plain Summoner power (slots and summon
    // damage), as every ladder's are; only the set bonus is the subclass's, and it gates on being one.
    [AutoloadEquip(EquipType.Head)]
    public class ExoframeHelm : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/ExoframeHelm";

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
            body.type == ModContent.ItemType<ExoframeChest>() &&
            legs.type == ModContent.ItemType<ExoframeGreaves>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "The suit's plates are 20% thicker, and it lasts 2 seconds longer";

            var tech = player.GetModPlayer<TechSummonerPlayer>();

            if (!tech.IsActiveTechSummoner())
            {
                return;
            }

            tech.AccPlateBonus += 0.20f;
            tech.AccSuitBonusTicks += 120;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<SalvagerMask>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 7)
                .AddIngredient<DroneChassis>(3)
                .AddIngredient<CommandChip>(3)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class ExoframeChest : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/ExoframeChest";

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
                .AddIngredient<SalvagerRig>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 11)
                .AddIngredient<DroneChassis>(5)
                .AddIngredient<ServoCore>(5)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class ExoframeGreaves : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/ExoframeGreaves";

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
                .AddIngredient<SalvagerBoots>(1)
                .AddIngredient(ItemID.ChlorophyteBar, 8)
                .AddIngredient<ServoCore>(4)
                .AddIngredient<CommandChip>(4)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // EARLY HARDMODE -- ADVANCED SUMMONER (the bar), the first rung of the ladder (2026-12-06, step 3
    // of D-052), from the first bars the Wall of Flesh opens. A freshly promoted Advanced Summoner has
    // to LEARN the bar -- fight, fill, ascend -- so this set makes the filling quicker, and teaches the
    // mark: the foe you mark with the whip fills Command one time more (x3 instead of x2).
    //
    // Inert for any other class -- the pieces' own bonuses are plain Summoner power (slots and summon
    // damage), as every ladder's are; only the set bonus is the subclass's, and it gates on being one.
    // A herald's soft cap with a padded roll, a cloth tail down the back and a gold badge at the
    // front, a royal-blue mantle with a parchment collar, and wrapped boots: the one who announces
    // the host, not the host's regalia (Legion) nor the one it crowns (Ascendant).
    [AutoloadEquip(EquipType.Head)]
    public class HeraldCap : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/HeraldCap";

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
            SetArmorDefaults(defense: 6, rare: ItemRarityID.Pink, valueSilver: 150);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player)
        {
            player.maxMinions += 1;
            player.GetDamage(DamageClass.Summon) += 0.06f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<HeraldMantle>() &&
            legs.type == ModContent.ItemType<HeraldBoots>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "Command fills 25% faster, and the foe you mark fills it one time more (x3, not x2)";

            var herald = player.GetModPlayer<AdvancedSummonerPlayer>();

            if (!herald.IsActiveAdvancedSummoner())
            {
                return;
            }

            herald.AccCommandRateMult *= 1.25f;
            herald.AccMarkedBonus += 1f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<PackmasterHood>(1)
                .AddRecipeGroup("EterniaAdamantite", 7)
                .AddIngredient(ItemID.Silk, 8)
                .AddIngredient(ItemID.SoulofLight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class HeraldMantle : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/HeraldMantle";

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
                .AddRecipeGroup("EterniaAdamantite", 10)
                .AddIngredient(ItemID.Silk, 12)
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class HeraldBoots : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/HeraldBoots";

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
                .AddRecipeGroup("EterniaAdamantite", 8)
                .AddIngredient(ItemID.Silk, 10)
                .AddIngredient(ItemID.SoulofLight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

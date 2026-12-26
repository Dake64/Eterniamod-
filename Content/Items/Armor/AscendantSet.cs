using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // AFTER GOLEM -- ADVANCED SUMMONER (the army), the last rung of the ladder (2026-12-06, step 3 of
    // D-052): Beetle Husks (Golem) + Nullsteel (the top of Eternia's ore ladder) + Souls of Sight. The
    // Herald fills the bar and the Legion Regalia deepens the Ascension; the Ascendant is the host
    // itself -- two more summons for the Advanced Summoner, and during the Ascension they cut through
    // 10 more defense.
    //
    // Inert for any other class -- the pieces' own bonuses are plain Summoner power (slots and summon
    // damage), as every ladder's are; only the set bonus is the subclass's, and it gates on being one.
    // A crown of gold rays standing round an ivory band, a long ivory robe with a gold seam, and a
    // robe's hem: the one the host crowns, pale and lit, not the Legion's violet ritual.
    [AutoloadEquip(EquipType.Head)]
    public class AscendantCrown : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/AscendantCrown";

        // A crown: the hair shows below it, the way vanilla draws its hats.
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
            SetArmorDefaults(defense: 11, rare: ItemRarityID.Cyan, valueSilver: 320);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player)
        {
            player.maxMinions += 1;
            player.GetDamage(DamageClass.Summon) += 0.12f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<AscendantRobe>() &&
            legs.type == ModContent.ItemType<AscendantLeggings>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "+2 minion slots, and during the Ascension your summons ignore 10 more defense";

            var ascendant = player.GetModPlayer<AdvancedSummonerPlayer>();

            if (!ascendant.IsActiveAdvancedSummoner())
            {
                return;
            }

            player.maxMinions += 2;
            ascendant.AccAscensionArmorPen += 10;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<LegionRegaliaHood>(1)
                .AddIngredient(ItemID.BeetleHusk, 4)
                .AddIngredient<NullsteelBar>(6)
                .AddIngredient(ItemID.SoulofSight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class AscendantRobe : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/AscendantRobe";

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
                .AddIngredient<LegionRegaliaChest>(1)
                .AddIngredient(ItemID.BeetleHusk, 6)
                .AddIngredient<NullsteelBar>(8)
                .AddIngredient(ItemID.SoulofSight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class AscendantLeggings : SummonerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/AscendantLeggings";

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
                .AddIngredient<LegionRegaliaLeggings>(1)
                .AddIngredient(ItemID.BeetleHusk, 4)
                .AddIngredient<NullsteelBar>(7)
                .AddIngredient(ItemID.SoulofSight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // TIER 3 SOUL-METAL SET -- the last armour before Hellstone.
    // Set bonus: the metal is dense enough to answer loudly; your class hits harder and crits more.
    [AutoloadEquip(EquipType.Head)]
    public class ReveniteHelm : SoulMetalArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/ReveniteHelm";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 7, rare: ItemRarityID.Green, valueSilver: 80);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player) =>
            player.GetCritChance(DamageClass.Generic) += 6f;

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<ReveniteChest>() &&
            legs.type == ModContent.ItemType<ReveniteGreaves>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "+14% damage and +5% crit for your Soul's class, and +4 defense";

            player.statDefense += 4;

            var soul = player.GetModPlayer<EterniaPlayer>();

            if (soul.HasClassSoulNow)
            {
                DamageClass dc = SoulAscensionPlayer.ClassOf(soul.ActiveSoul);

                player.GetDamage(dc) += 0.14f;
                player.GetCritChance(dc) += 5f;
            }
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<AnimiteHelm>(1)
                .AddIngredient<ReveniteBar>(8)
                .AddTile(TileID.Anvils)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class ReveniteChest : SoulMetalArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/ReveniteChest";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 8, rare: ItemRarityID.Green, valueSilver: 110);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player) =>
            player.GetDamage(DamageClass.Generic) += 0.06f;

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<AnimiteChest>(1)
                .AddIngredient<ReveniteBar>(14)
                .AddTile(TileID.Anvils)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class ReveniteGreaves : SoulMetalArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/ReveniteGreaves";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 7, rare: ItemRarityID.Green, valueSilver: 80);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player) =>
            player.moveSpeed += 0.10f;

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<AnimiteGreaves>(1)
                .AddIngredient<ReveniteBar>(11)
                .AddTile(TileID.Anvils)
                .Register();
    }
}

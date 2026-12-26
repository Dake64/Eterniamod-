using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // TIER 2 SOUL-METAL SET (mid pre-Hardmode).
    // Set bonus: a stronger answer from the metal, plus a little extra plating.
    [AutoloadEquip(EquipType.Head)]
    public class AnimiteHelm : SoulMetalArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/AnimiteHelm";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 5, rare: ItemRarityID.Blue, valueSilver: 40);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player) =>
            player.GetCritChance(DamageClass.Generic) += 4f;

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<AnimiteChest>() &&
            legs.type == ModContent.ItemType<AnimiteGreaves>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "+10% damage for your Soul's class, and +2 defense";

            player.statDefense += 2;

            var soul = player.GetModPlayer<EterniaPlayer>();

            if (soul.HasClassSoulNow)
            {
                player.GetDamage(SoulAscensionPlayer.ClassOf(soul.ActiveSoul)) += 0.10f;
            }
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<SoulstoneHelm>(1)
                .AddIngredient<AnimiteBar>(7)
                .AddTile(TileID.Anvils)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class AnimiteChest : SoulMetalArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/AnimiteChest";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 6, rare: ItemRarityID.Blue, valueSilver: 55);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player) =>
            player.GetDamage(DamageClass.Generic) += 0.04f;

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<SoulstoneChest>(1)
                .AddIngredient<AnimiteBar>(11)
                .AddTile(TileID.Anvils)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class AnimiteGreaves : SoulMetalArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/AnimiteGreaves";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 5, rare: ItemRarityID.Blue, valueSilver: 40);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player) =>
            player.moveSpeed += 0.08f;

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<SoulstoneGreaves>(1)
                .AddIngredient<AnimiteBar>(9)
                .AddTile(TileID.Anvils)
                .Register();
    }
}

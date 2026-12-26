using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // HARDMODE TIER 2 SOUL-METAL SET. Class-agnostic.
    [AutoloadEquip(EquipType.Head)]
    public class AetheriumHelm : SoulMetalArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/AetheriumHelm";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 14, rare: ItemRarityID.Pink, valueSilver: 260);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player) =>
            player.GetCritChance(DamageClass.Generic) += 8f;

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<AetheriumChest>() &&
            legs.type == ModContent.ItemType<AetheriumGreaves>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "+22% damage and +6% crit for your Soul's class, and +6 defense";

            player.statDefense += 6;

            var soul = player.GetModPlayer<EterniaPlayer>();

            if (soul.HasClassSoulNow)
            {
                DamageClass dc = SoulAscensionPlayer.ClassOf(soul.ActiveSoul);
                player.GetDamage(dc) += 0.22f;
                player.GetCritChance(dc) += 6f;
            }
        }

        public override void AddRecipes() =>
            CreateRecipe().AddIngredient<WraithiteHelm>(1).AddIngredient<AetheriumBar>(8).AddTile(TileID.MythrilAnvil).Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class AetheriumChest : SoulMetalArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/AetheriumChest";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 18, rare: ItemRarityID.Pink, valueSilver: 340);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player) =>
            player.GetDamage(DamageClass.Generic) += 0.09f;

        public override void AddRecipes() =>
            CreateRecipe().AddIngredient<WraithiteChest>(1).AddIngredient<AetheriumBar>(14).AddTile(TileID.MythrilAnvil).Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class AetheriumGreaves : SoulMetalArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/AetheriumGreaves";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 14, rare: ItemRarityID.Pink, valueSilver: 260);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.04f;
            player.moveSpeed += 0.12f;
        }

        public override void AddRecipes() =>
            CreateRecipe().AddIngredient<WraithiteGreaves>(1).AddIngredient<AetheriumBar>(11).AddTile(TileID.MythrilAnvil).Register();
    }
}

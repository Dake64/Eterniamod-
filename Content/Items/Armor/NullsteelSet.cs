using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // HARDMODE TIER 3 SOUL-METAL SET -- the top of Eternia's ore ladder.
    // Class-agnostic, and the loudest answer the metal gives: your class hits hard, crits hard,
    // and the plating is thick.
    [AutoloadEquip(EquipType.Head)]
    public class NullsteelHelm : SoulMetalArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/NullsteelHelm";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 18, rare: ItemRarityID.Lime, valueSilver: 400);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player) =>
            player.GetCritChance(DamageClass.Generic) += 10f;

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<NullsteelChest>() &&
            legs.type == ModContent.ItemType<NullsteelGreaves>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "+30% damage and +10% crit for your Soul's class, and +8 defense";

            player.statDefense += 8;

            var soul = player.GetModPlayer<EterniaPlayer>();

            if (soul.HasClassSoulNow)
            {
                DamageClass dc = SoulAscensionPlayer.ClassOf(soul.ActiveSoul);
                player.GetDamage(dc) += 0.30f;
                player.GetCritChance(dc) += 10f;
            }
        }

        public override void AddRecipes() =>
            CreateRecipe().AddIngredient<AetheriumHelm>(1).AddIngredient<NullsteelBar>(10).AddTile(TileID.MythrilAnvil).Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class NullsteelChest : SoulMetalArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/NullsteelChest";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 22, rare: ItemRarityID.Lime, valueSilver: 520);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player) =>
            player.GetDamage(DamageClass.Generic) += 0.12f;

        public override void AddRecipes() =>
            CreateRecipe().AddIngredient<AetheriumChest>(1).AddIngredient<NullsteelBar>(17).AddTile(TileID.MythrilAnvil).Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class NullsteelGreaves : SoulMetalArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/NullsteelGreaves";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 18, rare: ItemRarityID.Lime, valueSilver: 400);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.05f;
            player.moveSpeed += 0.14f;
        }

        public override void AddRecipes() =>
            CreateRecipe().AddIngredient<AetheriumGreaves>(1).AddIngredient<NullsteelBar>(13).AddTile(TileID.MythrilAnvil).Register();
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // TIER 1 SOUL-METAL SET (early pre-Hardmode).
    // The first armour Eternia ever gives you -- it exists because playtest found the mod had
    // nothing of its own between the start of the game and Hellstone.
    // Set bonus: the metal answers to your Soul, whichever class that is.
    [AutoloadEquip(EquipType.Head)]
    public class SoulstoneHelm : SoulMetalArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/SoulstoneHelm";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 3, rare: ItemRarityID.White, valueSilver: 18);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player) =>
            player.GetCritChance(DamageClass.Generic) += 2f;

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<SoulstoneChest>() &&
            legs.type == ModContent.ItemType<SoulstoneGreaves>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "+6% damage for your Soul's class";

            var soul = player.GetModPlayer<EterniaPlayer>();

            if (soul.HasClassSoulNow)
            {
                player.GetDamage(SoulAscensionPlayer.ClassOf(soul.ActiveSoul)) += 0.06f;
            }
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<SoulstoneBar>(8)
                .AddTile(TileID.Anvils)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class SoulstoneChest : SoulMetalArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/SoulstoneChest";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 4, rare: ItemRarityID.White, valueSilver: 24);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player) =>
            player.GetDamage(DamageClass.Generic) += 0.02f;

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<SoulstoneBar>(14)
                .AddTile(TileID.Anvils)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class SoulstoneGreaves : SoulMetalArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/SoulstoneGreaves";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 3, rare: ItemRarityID.White, valueSilver: 18);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player) =>
            player.moveSpeed += 0.05f;

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<SoulstoneBar>(11)
                .AddTile(TileID.Anvils)
                .Register();
    }
}

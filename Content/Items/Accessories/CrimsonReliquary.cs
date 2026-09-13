using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Hardmode, once all three mechanical bosses are down: the Hemophage Sigil and the Crimson
    // Chalice forged into ONE slot. It gives exactly what the two gave together -- Trail x1.8
    // (the pair was x1.35 x 1.35 = x1.82), +5% melee, +12% melee crit, the Chalice's regen and
    // life steal -- and nothing more: the reward is the slot it frees, not more numbers. It will
    // not be worn next to any piece it absorbs (CrimsonTrailFamily).
    public class CrimsonReliquary : WarriorAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/CrimsonReliquary";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Yellow, 420);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<CrimsonTrailPlayer>().AccTrailGainMult *= 1.80f;
            player.GetDamage(DamageClass.Melee) += 0.05f;
            player.GetCritChance(DamageClass.Melee) += 12f;
            player.lifeSteal += 0.5f;
            player.lifeRegen += 2;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            CrimsonTrailFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<HemophageSigil>(1)
                .AddIngredient<CrimsonChalice>(1)
                .AddIngredient(ItemID.SoulofSight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

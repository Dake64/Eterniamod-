using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Hardmode. Crimson Trail floods in 35% faster (was 60%: with Hemocarnage x1.6, the Chalice
    // x1.35 and the Bulwark x1.3 all multiplying together, the gauge refilled in seconds and the
    // owner asked for the Sigil to be nerfed, 2026-09-12). Now it matches the Chalice, so the
    // pair is x1.82 instead of x2.16, and its melee bonus is a Band's worth, not an Emblem's.
    public class HemophageSigil : WarriorAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/HemophageSigil";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Pink, 200);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<CrimsonTrailPlayer>().AccTrailGainMult *= 1.35f;

            player.GetDamage(DamageClass.Melee) += 0.05f;
        }

        // A combined piece of the family (Reliquary, Covenant) already contains this one.
        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            CrimsonTrailFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<BloodletterBand>(1)
                .AddIngredient(ItemID.WarriorEmblem, 1)
                .AddIngredient(ItemID.SoulofNight, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

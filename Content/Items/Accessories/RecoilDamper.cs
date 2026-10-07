using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Pre-Hardmode. The Gunslinger's weak points look 15% bigger to its bullets (2026-10-07: it
    // made Momentum bleed away slower, and Momentum is gone).
    public class RecoilDamper : RangerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/RecoilDamper";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Green, 60);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<GunslingerPlayer>().AccRadiusMult += 0.15f;

            player.GetAttackSpeed(DamageClass.Ranged) += 0.05f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Shackle, 1)
                .AddRecipeGroup("IronBar", 12)
                .AddIngredient(ItemID.Leather, 6)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Hardmode. A weak point you hit scars 20% shorter: you can do it again sooner (2026-10-07: it
    // built Momentum faster, and Momentum is gone).
    public class HotStreakRig : RangerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/HotStreakRig";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Pink, 200);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var gunslinger = player.GetModPlayer<GunslingerPlayer>();
            gunslinger.AccScarMult *= 0.80f;

            player.GetAttackSpeed(DamageClass.Ranged) += 0.08f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<RecoilDamper>(1)
                .AddIngredient(ItemID.RangerEmblem, 1)
                .AddIngredient(ItemID.SoulofMight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

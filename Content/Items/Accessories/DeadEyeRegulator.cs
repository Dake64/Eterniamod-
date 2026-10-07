using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Hardmode. Dead Eye rests two seconds less, and every verb of a weak point lasts 15% longer
    // (2026-10-07: it lengthened the automatic Dead Eye and slowed Momentum, and both are gone).
    public class DeadEyeRegulator : RangerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/DeadEyeRegulator";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Yellow, 280);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var gunslinger = player.GetModPlayer<GunslingerPlayer>();
            gunslinger.AccRestCut += 120;
            gunslinger.AccEffectMult += 0.15f;

            player.GetCritChance(DamageClass.Ranged) += 6f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<RecoilDamper>(1)
                .AddIngredient(ItemID.SniperScope, 1)
                .AddIngredient(ItemID.SoulofSight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

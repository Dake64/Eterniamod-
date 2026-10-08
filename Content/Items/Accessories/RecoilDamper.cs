using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Pre-Hardmode, the duel family's first piece (DuelFamily, the Gunslinger pass, 2026-10-07): the
    // Gunslinger's weak points look 15% bigger to its bullets, and +5% ranged attack speed for any
    // Ranger. Heated into the Hot Streak Rig or tuned into the Dead Eye Regulator, each of which
    // carries it. (Until 2026-10-07 it made Momentum bleed away 30% slower; Momentum is gone.)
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

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            DuelFamily.CanEquipTogether(equippedItem, incomingItem);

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

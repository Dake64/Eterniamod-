using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Hardmode: the Recoil Damper heated into a gun-hot rig (DuelFamily, the Gunslinger pass,
    // 2026-10-07). What the Damper gave (the points 15% bigger, +5% ranged attack speed), and its
    // own: +6% ranged damage, and a weak point you hit scars 20% shorter -- the same point comes back
    // to you sooner. Refuses the Damper. (Until 2026-10-07 it built Momentum 45% faster.)
    public class HotStreakRig : RangerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/HotStreakRig";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Pink, 200);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var gunslinger = player.GetModPlayer<GunslingerPlayer>();

            // The Damper's share
            gunslinger.AccRadiusMult += 0.15f;
            player.GetAttackSpeed(DamageClass.Ranged) += 0.05f;

            // The rig's own
            gunslinger.AccScarMult *= 0.80f;
            player.GetDamage(DamageClass.Ranged) += 0.06f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            DuelFamily.CanEquipTogether(equippedItem, incomingItem);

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

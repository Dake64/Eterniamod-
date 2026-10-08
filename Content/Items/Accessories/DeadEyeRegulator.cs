using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Hardmode: the Recoil Damper tuned into a regulator for the key (DuelFamily, the Gunslinger pass,
    // 2026-10-07). What the Damper gave (the points 15% bigger, +5% ranged attack speed), and its
    // own: +6% ranged crit, Dead Eye rests two seconds less, and every verb of a weak point lasts 15%
    // longer. Refuses the Damper. (Until 2026-10-07 it lengthened the automatic Dead Eye and slowed
    // Momentum; both are gone. Its Sniper Scope came after Plantera; Hallowed bars come before.)
    public class DeadEyeRegulator : RangerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/DeadEyeRegulator";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Pink, 200);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var gunslinger = player.GetModPlayer<GunslingerPlayer>();

            // The Damper's share
            gunslinger.AccRadiusMult += 0.15f;
            player.GetAttackSpeed(DamageClass.Ranged) += 0.05f;

            // The regulator's own
            gunslinger.AccRestCut += 120;
            gunslinger.AccEffectMult += 0.15f;
            player.GetCritChance(DamageClass.Ranged) += 6f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            DuelFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<RecoilDamper>(1)
                .AddIngredient(ItemID.HallowedBar, 8)
                .AddIngredient(ItemID.SoulofSight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

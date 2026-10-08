using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Post-Plantera: the Hot Streak Rig and the Dead Eye Regulator stitched into ONE quickdraw
    // holster -- the whole duel family on a single slot (DuelFamily, the Gunslinger pass,
    // 2026-10-07). What both gave (the Damper counted once): the points 15% bigger, +5% ranged attack
    // speed, +6% ranged damage, +6% ranged crit; points scarring 20% shorter; Dead Eye resting two
    // seconds less and every verb 15% longer. And what neither had: Dead Eye rests a further second
    // less. Two slots become one; that is the reward. Refuses every piece it absorbs.
    public class QuickdrawHolster : RangerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/QuickdrawHolster";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Lime, 420);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var gunslinger = player.GetModPlayer<GunslingerPlayer>();

            // The Damper's share, once
            gunslinger.AccRadiusMult += 0.15f;
            player.GetAttackSpeed(DamageClass.Ranged) += 0.05f;

            // The Rig's share
            gunslinger.AccScarMult *= 0.80f;
            player.GetDamage(DamageClass.Ranged) += 0.06f;

            // The Regulator's share
            gunslinger.AccRestCut += 120;
            gunslinger.AccEffectMult += 0.15f;
            player.GetCritChance(DamageClass.Ranged) += 6f;

            // The holster's own
            gunslinger.AccRestCut += 60;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            DuelFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<HotStreakRig>(1)
                .AddIngredient<DeadEyeRegulator>(1)
                .AddIngredient(ItemID.ShroomiteBar, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

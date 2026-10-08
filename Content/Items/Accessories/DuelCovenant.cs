using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Post-Moon Lord: the Quickdraw Holster and the Eternal Sight bound into ONE covenant -- the
    // whole duel family, and the Ranger capstone with it, on a single slot (DuelFamily, the
    // Gunslinger pass, 2026-10-07). Everything the Holster gave (the points 15% bigger, +5% ranged
    // attack speed, +6% ranged damage, +6% crit, scars 20% shorter, Dead Eye resting three seconds
    // less, every verb 15% longer), everything the Sight gives (+14% ranged damage, +8% crit, the
    // points another 15% bigger, every verb another 10% longer, and its gifts to the other Rangers
    // -- the Energy Gunner's Temperature, the Archer's Concentration and Perfect Shots -- so it stays
    // a capstone whichever subclass you took), and the covenant's own: Dead Eye's called shot hits
    // 20% harder. Three slots become one. Refuses every piece it absorbs, and the Covenant of the
    // Hunt (both carry the Sight).
    public class DuelCovenant : RangerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/DuelCovenant";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Purple, 900);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var gunslinger = player.GetModPlayer<GunslingerPlayer>();

            // Gunslinger (the Holster's share and the Sight's, together): the Damper's +0.15 and the
            // Sight's +0.15; the Regulator's 0.15 and the Sight's 0.10
            gunslinger.AccRadiusMult += 0.30f;
            gunslinger.AccScarMult *= 0.80f;
            gunslinger.AccRestCut += 180;
            gunslinger.AccEffectMult += 0.25f;

            // The Holster's +5% speed, +6% damage and +6% crit, and the Sight's share for every Ranger
            player.GetAttackSpeed(DamageClass.Ranged) += 0.05f;
            player.GetDamage(DamageClass.Ranged) += 0.20f;
            player.GetCritChance(DamageClass.Ranged) += 14f;

            // Energy Gunner (the Sight's share)
            var energy = player.GetModPlayer<EnergyShooterPlayer>();
            energy.AccHeatPerShotMult *= 0.85f;
            energy.AccCoolRateMult *= 1.30f;

            // Archer (the Sight's share)
            var archer = player.GetModPlayer<ArcherPlayer>();
            archer.AccFocusRegenMult *= 1.30f;
            archer.AccPerfectDamage += 0.15f;

            // The covenant's own
            gunslinger.AccCalledDamage += 0.20f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            DuelFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<QuickdrawHolster>(1)
                .AddIngredient<EternalSight>(1)
                .AddIngredient(ItemID.LunarBar, 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Post-Moon Lord: the Arc Condenser and the Eternal Sight bound into ONE covenant -- the whole
    // reactor family, and the Ranger capstone with it, on a single slot (ReactorFamily, D-051).
    // Everything the Condenser gave (shots heat 10% less, +10% ranged crit, the stored damage cooling
    // a quarter slower, an overheat burning half, +6 defense, the Discharge paying 15% more),
    // everything the Sight gives (+14% ranged damage, +8% crit, shots another 15% cooler and the
    // Discharge another 10%, and its gifts to the other Rangers -- the Archer's Concentration and
    // Perfect Shots, the Gunslinger's weak points -- so it stays a capstone whichever subclass you
    // took), and the covenant's own: the Discharge pays a further 20% more. Three slots become one.
    // Refuses every piece it absorbs, and the Covenants of the Hunt and the Duel (all carry the Sight).
    public class ReactorCovenant : RangerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/ReactorCovenant";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Purple, 900);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var energy = player.GetModPlayer<EnergyShooterPlayer>();

            // Energy Gunner (the Condenser's share and the Sight's, together): the rig's x0.90 and the
            // Sight's x0.85; the condenser's +0.15 and the Sight's +0.10
            energy.AccHeatPerShotMult *= 0.765f;
            energy.AccStoreKeep += 0.25f;
            energy.AccBurnMult *= 0.5f;
            energy.AccDischargePower += 0.25f;

            // The Condenser's +10% crit and +6 defense, and the Sight's share for every Ranger
            player.GetDamage(DamageClass.Ranged) += 0.14f;
            player.GetCritChance(DamageClass.Ranged) += 18f;
            player.statDefense += 6;

            // Archer (the Sight's share)
            var archer = player.GetModPlayer<ArcherPlayer>();
            archer.AccFocusRegenMult *= 1.30f;
            archer.AccPerfectDamage += 0.15f;

            // Gunslinger (the Sight's share)
            var gunslinger = player.GetModPlayer<GunslingerPlayer>();
            gunslinger.AccRadiusMult += 0.15f;
            gunslinger.AccEffectMult += 0.10f;

            // The covenant's own
            energy.AccDischargePower += 0.20f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            ReactorFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ArcCondenser>(1)
                .AddIngredient<EternalSight>(1)
                .AddIngredient(ItemID.LunarBar, 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}

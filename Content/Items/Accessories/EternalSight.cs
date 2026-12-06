using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Accessories
{
    // Post-Moon Lord. The Ranger's capstone -- it feeds all three Ranger mechanics at once
    // (the Discharge, Concentration, the weak points). With the Huntmaster's Scope it forges the
    // Covenant of the Hunt (HuntFamily, 2026-10-02), with the Quickdraw Holster the Covenant of the
    // Duel (DuelFamily, 2026-10-07), with the Arc Condenser the Covenant of the Reactor
    // (ReactorFamily, D-051); all three refuse it.
    public class EternalSight : RangerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/EternalSight";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Red, 600);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            // Energy Gunner
            var energy = player.GetModPlayer<Players.EnergyShooterPlayer>();
            energy.AccHeatPerShotMult *= 0.85f;
            energy.AccDischargePower += 0.10f;

            // Archer
            var archer = player.GetModPlayer<Players.ArcherPlayer>();
            archer.AccFocusRegenMult *= 1.30f;
            archer.AccPerfectDamage += 0.15f;

            // Gunslinger
            var gunslinger = player.GetModPlayer<Players.GunslingerPlayer>();
            gunslinger.AccRadiusMult += 0.15f;
            gunslinger.AccEffectMult += 0.10f;

            player.GetDamage(DamageClass.Ranged) += 0.14f;
            player.GetCritChance(DamageClass.Ranged) += 8f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            HuntFamily.CanEquipTogether(equippedItem, incomingItem) && DuelFamily.CanEquipTogether(equippedItem, incomingItem)
            && ReactorFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<SoulOfTheHunt>(1)
                .AddIngredient(ItemID.AvengerEmblem, 1)
                .AddIngredient(ItemID.LunarBar, 12)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}

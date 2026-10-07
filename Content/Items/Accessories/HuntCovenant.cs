using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Post-Moon Lord: the Huntmaster's Scope and the Eternal Sight bound into ONE covenant -- the
    // whole hunt family, and the Ranger capstone with it, on a single slot (HuntFamily, the Archer
    // pass, 2026-10-02). Everything the Scope gave (+10% ranged damage, +4% crit, +5 defense,
    // Concentration 25% faster, the Hawk's Eye a second longer and its Perfect Shots 15% harder,
    // a blow rattling the bar 65% less, a quarter more from every arrow that strikes the prey, the
    // key resting a second less), everything the Sight gives (+14% ranged damage, +8% crit,
    // Concentration 30% faster, Perfect Shots 15% harder, and its gifts to the other Rangers -- the
    // Energy Gunner's Temperature, the Gunslinger's weak points -- so it stays a capstone whichever
    // subclass you took), and the covenant's own: your arrows hit your prey 10% harder. Three slots
    // become one; that is the reward. Refuses every piece it absorbs.
    public class HuntCovenant : RangerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/HuntCovenant";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Purple, 900);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var archer = player.GetModPlayer<ArcherPlayer>();

            // Archer (the Scope's share and the Sight's, together): the Lens's x1.25 and the
            // Sight's x1.30; the Falcon Eye's 0.15 and the Sight's 0.15
            archer.AccFocusRegenMult *= 1.625f;
            archer.AccPerfectDamage += 0.30f;
            archer.AccEyeBonusTicks += 60;
            archer.AccFocusLossMult *= 0.35f;
            archer.AccPreyFocusMult += 0.25f;
            archer.AccEyeRestCut += 60;

            // The Scope's +10%, +4% and 5 defense, and the Sight's share for every Ranger
            player.GetDamage(DamageClass.Ranged) += 0.24f;
            player.GetCritChance(DamageClass.Ranged) += 12f;
            player.statDefense += 5;

            // Energy Gunner (the Sight's share)
            var energy = player.GetModPlayer<EnergyShooterPlayer>();
            energy.AccHeatPerShotMult *= 0.85f;
            energy.AccCoolRateMult *= 1.30f;

            // Gunslinger (the Sight's share)
            var gunslinger = player.GetModPlayer<GunslingerPlayer>();
            gunslinger.AccRadiusMult += 0.15f;
            gunslinger.AccEffectMult += 0.10f;

            // The covenant's own
            archer.AccPreyBonus += 0.10f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            HuntFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<HuntmastersScope>(1)
                .AddIngredient<EternalSight>(1)
                .AddIngredient(ItemID.LunarBar, 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}

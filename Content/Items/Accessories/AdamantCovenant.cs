using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Post-Moon Lord: the Wardstone and the Eternal Bulwark forged into ONE seal -- the whole
    // shield family, and the Warrior capstone with it, on a single slot. +50% aura damage
    // (30 + 20), the aura pulsing 30% faster and 40% wider (25 + 15), Guard building 15%
    // faster, +12% melee damage, +25 defense (13 + 12), and the Bulwark's gifts to the other
    // Warriors (the Combo, Crimson Trail) so it stays the capstone whichever subclass you took.
    // The seal's own: the Retaliation hits 25% harder. Three slots become one; that is the
    // reward. Refuses every piece it absorbs, and the other two covenants, which hold the same
    // Bulwark.
    public class AdamantCovenant : WarriorAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/AdamantCovenant";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Purple, 900);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            // Escudero (the Wardstone and the Bulwark's share together)
            var guardian = player.GetModPlayer<GuardianPlayer>();
            guardian.AccAuraDamage += 0.50f;
            guardian.AccAuraPulseMult *= 0.70f;
            guardian.AccAuraRadius += 0.40f;
            guardian.AccGuardGainMult *= 1.15f;
            guardian.AccRetaliationMult *= 1.25f;

            player.GetDamage(DamageClass.Melee) += 0.12f;
            player.statDefense += 25;

            // Fighter (the Bulwark's share)
            var fighter = player.GetModPlayer<FighterPlayer>();
            fighter.AccBonusMaxCombo += 5;
            fighter.AccBonusComboDuration += 90;

            // Swordsman (the Bulwark's share)
            player.GetModPlayer<CrimsonTrailPlayer>().AccTrailGainMult *= 1.30f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            ShieldFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Wardstone>(1)
                .AddIngredient<EternalBulwark>(1)
                .AddIngredient(ItemID.LunarBar, 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Post-Moon Lord: the Unbroken Wraps and the Eternal Bulwark forged into ONE slot -- the
    // whole Combo family, and the Warrior capstone with it, on a single hand. +16 max Combo, a
    // 4.5 s longer window, +8% melee speed, +20% melee damage (8 + 12), +12 defense, and the
    // Bulwark's gifts to the other Warriors (Crimson Trail, the Escudero's aura) so it stays
    // the capstone whichever subclass you took. Three slots become one; that is the reward.
    // Refuses every piece it absorbs, and the Sanguine Covenant, which holds the same Bulwark.
    public class IronCovenant : WarriorAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/IronCovenant";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Purple, 900);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            // Fighter (the Wraps and the Bulwark's share together)
            var fighter = player.GetModPlayer<FighterPlayer>();
            fighter.AccBonusMaxCombo += 16;
            fighter.AccBonusComboDuration += 270;

            player.GetAttackSpeed(DamageClass.Melee) += 0.08f;
            player.GetDamage(DamageClass.Melee) += 0.20f;
            player.statDefense += 12;

            // Swordsman (the Bulwark's share)
            player.GetModPlayer<CrimsonTrailPlayer>().AccTrailGainMult *= 1.30f;

            // Escudero (the Bulwark's share)
            var guardian = player.GetModPlayer<GuardianPlayer>();
            guardian.AccAuraDamage += 0.20f;
            guardian.AccAuraRadius += 0.15f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            ComboFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<UnbrokenWraps>(1)
                .AddIngredient<EternalBulwark>(1)
                .AddIngredient(ItemID.LunarBar, 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}

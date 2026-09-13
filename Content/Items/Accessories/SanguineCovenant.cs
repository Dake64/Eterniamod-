using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Post-Moon Lord: the Crimson Reliquary and the Eternal Bulwark forged into ONE slot -- the
    // whole Crimson Trail family, and the Warrior capstone with it, on a single finger. Trail
    // x2.3 (the pair was x1.8 x 1.3 = x2.34), +17% melee (5 + 12), +12% melee crit, +12 defense,
    // the Chalice's regen and life steal, and the Bulwark's gifts to the other Warriors (Combo
    // ceiling and window, the Escudero's aura) so it stays the capstone whichever subclass you
    // took. Three slots become one; that is the reward. Refuses every piece it absorbs.
    public class SanguineCovenant : WarriorAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/SanguineCovenant";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Purple, 900);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            // Swordsman
            player.GetModPlayer<CrimsonTrailPlayer>().AccTrailGainMult *= 2.30f;
            player.GetDamage(DamageClass.Melee) += 0.17f;
            player.GetCritChance(DamageClass.Melee) += 12f;
            player.lifeSteal += 0.5f;
            player.lifeRegen += 2;
            player.statDefense += 12;

            // Fighter (the Bulwark's share)
            var fighter = player.GetModPlayer<FighterPlayer>();
            fighter.AccBonusMaxCombo += 5;
            fighter.AccBonusComboDuration += 90;

            // Escudero (the Bulwark's share)
            var guardian = player.GetModPlayer<GuardianPlayer>();
            guardian.AccAuraDamage += 0.20f;
            guardian.AccAuraRadius += 0.15f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            CrimsonTrailFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<CrimsonReliquary>(1)
                .AddIngredient<EternalBulwark>(1)
                .AddIngredient(ItemID.LunarBar, 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}

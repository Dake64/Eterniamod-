using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Hardmode, once all three mechanical bosses are down: the Chain Breaker and the Endless
    // Rhythm forged into ONE slot. Exactly what the two gave together -- +11 max Combo, a 3 s
    // longer window, +8% melee speed, +8% melee damage -- and nothing more: the reward is the
    // slot it frees. It will not be worn next to any piece it absorbs (ComboFamily).
    public class UnbrokenWraps : WarriorAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/UnbrokenWraps";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Yellow, 420);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var fighter = player.GetModPlayer<FighterPlayer>();
            fighter.AccBonusMaxCombo += 11;
            fighter.AccBonusComboDuration += 180;

            player.GetAttackSpeed(DamageClass.Melee) += 0.08f;
            player.GetDamage(DamageClass.Melee) += 0.08f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            ComboFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ChainBreaker>(1)
                .AddIngredient<EndlessRhythm>(1)
                .AddIngredient(ItemID.SoulofSight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Base-endgame curse weapon. Its bolts get stronger the more Corruption you carry. SENTENCE:
    // 3 s after its first hit, 30% of what it dealt the foe meanwhile strikes again (97 -> 105:
    // it sat at 0.44x the Lunar Flare, the lowest of every mage weapon's endgame).
    public class ScepterOfTheEnd : CurseWeapon
    {
        public override int EnergyCost => 16;
        public override int Signature => CurseSignatures.Sentence;

        protected override float CorruptionDamageMultiplier(int corruption) =>
            1f + corruption * 0.003f; // +60% at 200

        public override void SetDefaults()
        {
            SetCurseDefaults(105, 22, ItemRarityID.Red, 12f);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 60;
            Item.height = 60;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.LunarBar, 12)
                .AddIngredient(ItemID.FragmentNebula, 6)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}

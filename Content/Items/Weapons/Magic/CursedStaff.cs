using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Scales its damage once Corruption passes 50 -- the player's introduction to the
    // high-risk game. CURSED BLAZE: Cursed Inferno, and a trail of cursed flames behind it.
    public class CursedStaff : CurseWeapon
    {
        public override int EnergyCost => 8;
        public override int Signature => CurseSignatures.Blaze;

        protected override float CorruptionDamageMultiplier(int corruption) =>
            corruption > 50 ? 1.3f : 1f;

        public override void SetDefaults()
        {
            SetCurseDefaults(57, 22, ItemRarityID.LightRed);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 52;
            Item.height = 52;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaMythril", 12)
                .AddIngredient(ItemID.SoulofNight, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

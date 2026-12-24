using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;

namespace Eternia.Content.Items.Weapons.Magic
{
    // The last pre-Hardmode curse weapon. High damage, very high Cursed Energy cost --
    // a preview of the high-stakes Hardmode style. ABYSS: a slow skull that grows as it flies,
    // up to 40% harder at 25 tiles (34 every 26 ticks -> 41 every 34: the big hit the guide
    // promised, and the growth counts in MagicDps).
    public class AbyssalCodex : CurseWeapon
    {
        public override int EnergyCost => 18;
        public override int Signature => CurseSignatures.Abyss;
        protected override bool HeldAsStaff => false; // a tome, held as drawn (D-060)

        public override void SetDefaults()
        {
            SetCurseDefaults(41, 34, ItemRarityID.Orange, 7f);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 32;
            Item.height = 34;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HellstoneBar, 12)
                .AddIngredient(ItemID.Obsidian, 8)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

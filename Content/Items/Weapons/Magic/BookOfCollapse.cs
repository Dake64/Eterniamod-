using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Very high damage, and a big power spike once Corruption passes 150 -- it rewards
    // wearing a load that rides the edge of the Cursed Collapse. COLLAPSE: it implodes -- the
    // foes around are struck and pulled in.
    public class BookOfCollapse : CurseWeapon
    {
        public override int EnergyCost => 14;
        public override int Signature => CurseSignatures.Collapse;
        protected override bool HeldAsStaff => false; // a tome, held as drawn (D-060)

        protected override float CorruptionDamageMultiplier(int corruption) =>
            corruption > 150 ? 1.5f : 1f;

        public override void SetDefaults()
        {
            SetCurseDefaults(80, 24, ItemRarityID.Yellow);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 32;
            Item.height = 34;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.ChlorophyteBar, 14)
                .AddIngredient(ItemID.SoulofFright, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

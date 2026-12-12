using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Early Hardmode. Cheap, and refunds energy on hit -- an easy introduction to the
    // two-resource game. SIN: the bolt leaps to two more foes, each leap at 60%.
    public class GrimoireOfSin : CurseWeapon
    {
        public override int EnergyCost => 6;
        protected override int RefundOnHit => 3;
        public override int Signature => CurseSignatures.Sin;
        protected override bool HeldAsStaff => false; // a tome, held as drawn (D-060)
        protected override float SignatureParam => CurseSignatures.SinLeaps;

        public override void SetDefaults() =>
            SetCurseDefaults(51, 20, ItemRarityID.LightRed, 12f);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaMythril", 12)
                .AddIngredient(ItemID.SoulofNight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

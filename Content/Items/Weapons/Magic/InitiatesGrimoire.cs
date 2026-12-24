using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;

namespace Eternia.Content.Items.Weapons.Magic
{
    // First curse weapon. Low damage, low cost, refunds a little Cursed Energy on hit --
    // it teaches you to keep casting without draining out. HEX: every hit hexes the foe, and
    // your curse spells strike a hexed foe harder (11 -> 10: the hexes count in MagicDps).
    public class InitiatesGrimoire : CurseWeapon
    {
        public override int EnergyCost => 3;
        protected override int RefundOnHit => 2;
        public override int Signature => CurseSignatures.Hex;
        protected override bool HeldAsStaff => false; // a tome, held as drawn (D-060)

        public override void SetDefaults()
        {
            SetCurseDefaults(10, 22, ItemRarityID.White);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 32;
            Item.height = 34;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Wood, 15)
                .AddIngredient(ItemID.Cobweb, 10)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}

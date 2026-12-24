using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Area attack. Rewards catching multiple enemies by returning extra Cursed Energy
    // per foe in the burst. FORBIDDEN: the burst leaves a cursed pool that burns (20 -> 16:
    // the pool counts in MagicDps).
    public class ForbiddenTome : CurseWeapon
    {
        public override int EnergyCost => 8;
        protected override int RefundOnHit => 2;
        public override int Signature => CurseSignatures.Forbidden;
        protected override bool HeldAsStaff => false; // a tome, held as drawn (D-060)

        public override void SetDefaults()
        {
            SetCurseDefaults(16, 28, ItemRarityID.Green);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 32;
            Item.height = 34;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaEvilBar", 8)
                .AddRecipeGroup("EterniaEvilScale", 6)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

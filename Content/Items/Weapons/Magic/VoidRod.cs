using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Piercing bolts, medium cost. Each foe pierced refunds energy, so cutting through a
    // line makes the next cast effectively cheaper. VOID: it pierces three and drags them
    // along its way (17 -> 20: it sat at 0.71x the Space Gun, under its stage's other two).
    public class VoidRod : CurseWeapon
    {
        public override int EnergyCost => 6;
        protected override int RefundOnHit => 2;
        public override int Signature => CurseSignatures.Void;

        public override void SetDefaults()
        {
            SetCurseDefaults(20, 24, ItemRarityID.Blue, 12f);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 44;
            Item.height = 44;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaEvilBar", 8)
                .AddIngredient(ItemID.Cobweb, 15)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

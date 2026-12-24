using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Wind tier. Craftable. CAROM: an air blade that pierces, and bounces off walls and floors
    // twice.
    public class GaleScepter : ElementalStaff
    {
        public override int Element => 2;

        public override int Signature => ElementalSignature.Carom;

        // Awakened (the Elementalist's infusion): twin air blades.
        public override int AwakenedShots => ElementalSignature.AwakenedGaleShots;

        public override void SetDefaults()
        {
            SetElementalDefaults(19, 22, 7, ItemRarityID.Green, 14f);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 48;
            Item.height = 48;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Cloud, 25)
                .AddIngredient(ItemID.Wood, 10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

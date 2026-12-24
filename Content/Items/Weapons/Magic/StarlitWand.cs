using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles;

namespace Eternia.Content.Items.Weapons.Magic
{
    // THE INFINITY ARSENAL, 2/8 -- after the first boss. Fallen stars and sapphires on a wand.
    // STAR TITHE: every kill hands back 16 mana -- and, to an Infinity Mage, 4 Overflow.
    public class StarlitWand : InfinityWeapon
    {
        public override string Texture => "ETERNIA/Content/Items/Weapons/Magic/StarlitWand";

        public override string SignatureName => "Star Tithe";
        public override string SignatureText => "every kill hands back 16 mana (Infinity Mage: and 4 Overflow)";

        protected override int Signature => ManaBolt.Star;

        public override void SetDefaults()
        {
            Item.damage = 16;
            SetInfinityDefaults(useTime: 22, mana: 8, rare: ItemRarityID.Blue, shootSpeed: 10f, staff: true);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 44;
            Item.height = 44;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.FallenStar, 8)
                .AddIngredient(ItemID.Sapphire, 6)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

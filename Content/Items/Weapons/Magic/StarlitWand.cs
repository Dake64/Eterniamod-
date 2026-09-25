using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles;

namespace Eternia.Content.Items.Weapons.Magic
{
    // THE INFINITY ARSENAL, 2/8 -- after the first boss. Fallen stars and sapphires on a wand.
    // STAR TITHE: every kill hands back 10 mana -- and, to an Infinity Mage, 4 Overflow.
    public class StarlitWand : InfinityWeapon
    {
        public override string Texture => "ETERNIA/Content/Items/Weapons/Magic/StarlitWand";

        public override string SignatureName => "Star Tithe";
        public override string SignatureText => "every kill hands back 10 mana (Infinity Mage: and 4 Overflow)";

        protected override int Signature => ManaBolt.Star;

        public override void SetDefaults()
        {
            Item.damage = 16;
            SetInfinityDefaults(useTime: 22, mana: 5, rare: ItemRarityID.Blue, shootSpeed: 10f, staff: true);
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

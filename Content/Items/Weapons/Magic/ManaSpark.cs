using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles;

namespace Eternia.Content.Items.Weapons.Magic
{
    // THE INFINITY ARSENAL, 1/8 -- the first night. A rod of whittled wood and three fallen
    // stars. KINDLE: every fifth cast costs nothing -- the first lesson of the well, that mana
    // spent well comes back.
    public class ManaSpark : InfinityWeapon
    {
        public override string Texture => "ETERNIA/Content/Items/Weapons/Magic/ManaSpark";

        public override string SignatureName => "Kindle";
        public override string SignatureText => "every fifth cast costs no mana";

        protected override int Signature => ManaBolt.Spark;

        public const int FreeEvery = 5;

        // Casts made with this rod; the one after every fourth is free.
        private int casts;

        public override void SetDefaults()
        {
            Item.damage = 12;
            SetInfinityDefaults(useTime: 20, mana: 3, rare: ItemRarityID.White, shootSpeed: 9f, staff: true);
        }

        public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
        {
            if (casts % FreeEvery == FreeEvery - 1)
            {
                mult = 0f;
            }
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Microsoft.Xna.Framework.Vector2 position, Microsoft.Xna.Framework.Vector2 velocity, int type, int damage, float knockback)
        {
            casts++;
            return base.Shoot(player, source, position, velocity, type, damage, knockback);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup(RecipeGroupID.Wood, 10)
                .AddIngredient(ItemID.FallenStar, 3)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}

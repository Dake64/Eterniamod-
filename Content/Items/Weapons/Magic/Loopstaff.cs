using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles;

namespace Eternia.Content.Items.Weapons.Magic
{
    // THE INFINITY ARSENAL, 6/8 -- after Plantera. A staff whose spell comes home. LOOP: the bolt
    // flies out, turns, and comes back through the foes to your hand -- striking on both passes
    // -- and a bolt caught hands back half the mana it cost.
    public class Loopstaff : InfinityWeapon
    {
        public override string Texture => "ETERNIA/Content/Items/Weapons/Magic/Loopstaff";

        public override string SignatureName => "Loop";
        public override string SignatureText => "the bolt flies out and returns through the foes, striking both ways; caught, it hands back half its mana";

        protected override int Signature => ManaBolt.Loop;

        public override void SetDefaults()
        {
            Item.damage = 64;
            SetInfinityDefaults(useTime: 24, mana: 24, rare: ItemRarityID.Lime, shootSpeed: 13f, staff: true);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 56;
            Item.height = 56;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            float refund = player.GetManaCost(Item) / 2;

            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, Signature, 0f, refund);
            return false;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.ChlorophyteBar, 14)
                .AddIngredient(ItemID.Ectoplasm, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

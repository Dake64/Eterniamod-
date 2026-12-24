using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles;

namespace Eternia.Content.Items.Weapons.Magic
{
    // THE INFINITY ARSENAL, 5/8 -- the mechanical bosses. A sceptre whose spells do not end.
    // RECURSION: a bolt that kills splits into two shards at half damage that seek the next foes
    // -- three, when an Infinity Mage casts it with the well brimming. Shards never split again.
    public class RecursionScepter : InfinityWeapon
    {
        public override string Texture => "ETERNIA/Content/Items/Weapons/Magic/RecursionScepter";

        public override string SignatureName => "Recursion";
        public override string SignatureText => "a kill splits the bolt into two seeking shards at half damage (Infinity Mage, brimming: three)";

        protected override int Signature => ManaBolt.Recursion;

        public override void SetDefaults()
        {
            Item.damage = 56;
            SetInfinityDefaults(useTime: 22, mana: 20, rare: ItemRarityID.Pink, shootSpeed: 12f, staff: true);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 52;
            Item.height = 52;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            float shards = Brimming(player) ? 3f : 2f;

            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, Signature, shards);
            return false;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HallowedBar, 12)
                .AddIngredient(ItemID.SoulofSight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

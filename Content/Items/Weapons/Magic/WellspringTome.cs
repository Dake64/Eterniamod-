using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles;

namespace Eternia.Content.Items.Weapons.Magic
{
    // THE INFINITY ARSENAL, 3/8 -- the underworld's bars (no Book: books sit on the Dungeon's
    // shelves, after Skeletron, and this tome belongs before him). A tome that rewards a full cup.
    // OVERFILL: cast at full mana -- or, as an Infinity Mage, with the well brimming -- and the
    // bolt pierces two foes more.
    public class WellspringTome : InfinityWeapon
    {
        public override string Texture => "ETERNIA/Content/Items/Weapons/Magic/WellspringTome";

        public override string SignatureName => "Overfill";
        public override string SignatureText => "cast at full mana (Infinity Mage: or brimming), the bolt pierces two foes more";

        protected override int Signature => ManaBolt.Well;

        public override void SetDefaults()
        {
            Item.damage = 35;
            SetInfinityDefaults(useTime: 24, mana: 16, rare: ItemRarityID.Orange, shootSpeed: 11f, staff: false);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 32;
            Item.height = 34;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            // The mana is already paid when Shoot runs: "full" is full before this cast.
            bool full = player.statMana + player.GetManaCost(Item) >= player.statManaMax2;
            float overfill = full || Brimming(player) ? 1f : 0f;

            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, Signature, overfill);
            return false;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HellstoneBar, 12)
                .AddIngredient(ItemID.Obsidian, 8)
                .AddIngredient(ItemID.FallenStar, 10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

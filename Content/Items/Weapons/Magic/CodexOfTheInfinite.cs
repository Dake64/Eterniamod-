using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles;

namespace Eternia.Content.Items.Weapons.Magic
{
    // THE INFINITY ARSENAL, 8/8 -- after the Moon Lord, the last page. Three bolts in a fan every
    // cast. PERPETUAL: while an Infinity Mage's Arcane Overload runs, this codex's echo carries
    // the spell's WHOLE damage instead of a third -- the Overload truly casts every spell twice.
    public class CodexOfTheInfinite : InfinityWeapon
    {
        public override string Texture => "ETERNIA/Content/Items/Weapons/Magic/CodexOfTheInfinite";

        public override string SignatureName => "Perpetual";
        public override string SignatureText => "three bolts a cast; in the Arcane Overload its drops' bolts carry the whole spell, not a third";

        protected override int Signature => ManaBolt.Infinite;

        public const int Bolts = 3;
        public const float FanRadians = 0.12f;

        public override void SetDefaults()
        {
            Item.damage = 71;
            SetInfinityDefaults(useTime: 22, mana: 32, rare: ItemRarityID.Red, shootSpeed: 14f, staff: false);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 34;
            Item.height = 36;
        }

        // PERPETUAL: the echo is the whole spell.
        public override float EchoFractionFor(Player player, float fraction) => 1f;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = 0; i < Bolts; i++)
            {
                float angle = (i - (Bolts - 1) / 2f) * FanRadians;

                // Each bolt of the fan is a different rune (ai[1]: the glyph).
                Projectile.NewProjectile(source, position, velocity.RotatedBy(angle), type, damage, knockback, player.whoAmI, Signature, i);
            }

            return false;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.LunarBar, 12)
                .AddIngredient(ItemID.FragmentNebula, 10)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}

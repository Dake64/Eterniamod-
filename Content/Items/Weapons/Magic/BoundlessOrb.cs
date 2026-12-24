using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles;

namespace Eternia.Content.Items.Weapons.Magic
{
    // THE INFINITY ARSENAL, 7/8 -- after Golem. An orb with no bottom. SINGULARITY: every sixth
    // cast also looses a slow knot of mana that drags foes in and bursts for three times the
    // damage -- every third cast while an Infinity Mage's Arcane Overload runs.
    public class BoundlessOrb : InfinityWeapon
    {
        public override string Texture => "ETERNIA/Content/Items/Weapons/Magic/BoundlessOrb";

        public override string SignatureName => "Singularity";
        public override string SignatureText => "every sixth cast also looses a singularity that drags foes in and bursts for triple damage (in the Overload: every third)";

        // Its own bolt, a heavy swirling orb (it fired the Codex's until 2026-09-25).
        protected override int Signature => ManaBolt.Orb;

        public const int SingularityEvery = 6;
        public const int SingularityEveryOverloaded = 3;

        // Casts made with this orb; the singularity rides on the count.
        private int casts;

        public override void SetDefaults()
        {
            Item.damage = 81;
            SetInfinityDefaults(useTime: 26, mana: 28, rare: ItemRarityID.Yellow, shootSpeed: 13f, staff: false);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 56;
            Item.height = 56;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            casts++;

            int every = Overloaded(player) ? SingularityEveryOverloaded : SingularityEvery;

            if (casts % every == 0)
            {
                Projectile.NewProjectile(
                    source,
                    position,
                    velocity.SafeNormalize(Vector2.UnitX) * 4f,
                    ModContent.ProjectileType<ManaSingularity>(),
                    damage,
                    knockback,
                    player.whoAmI);
            }

            return base.Shoot(player, source, position, velocity, type, damage, knockback);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.SpectreBar, 12)
                .AddIngredient<Eternia.Content.Items.Materials.NullsteelBar>(8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

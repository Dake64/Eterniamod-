using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Items.Weapons.Magic
{
    // The Elemental Mage's ultimate weapon (post Moon Lord). Craftable, from the Grimoire of the
    // Four Elements. Your element (Element = -1), or each of the four in turn for anyone else: a seed of the
    // world, in the element's season. THE WORLD TREE (D-077, 2026-12-24): the right button plants it where the
    // cursor points (Mage.WorldTree); every cast makes it grow, through four ages, and it sheds its leaves
    // on the foes near it by itself. Planted anew, it is an age younger. 156 damage since 2026-10-01.
    public class HeartOfGaia : ElementalStaff
    {
        public override int Element => -1;

        public override int Signature => ElementalSignature.Worldheart;

        public const int TreeTicks = 60 * 20;                                    // after the last cast
        public static readonly float[] GrowsAt = { 0f, 5f, 14f, 28f };           // casts, for each of its ages
        public static readonly int[] LeavesAt = { 0, 1, 2, 3 };                  // and the leaves it sheds at each...
        public const int SeasonCasts = 7;                                        // casts before its season can turn
        public const int LeafEvery = 36;                                         // ...this often...
        public const float LeafShare = 0.3f;                                     // ...at this share of the hit
        public const float LeafReach = 560f;
        public const float PlantReach = 700f;
        public const float AwakenedGrowth = 2f;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = false;
        }

        // (in leaf in the season of its last cast)
        public override int HeldFrame(Player player) => LastCast;

        protected override int CastType => ModContent.ProjectileType<GaiaSeed>();

        public override bool AltFunctionUse(Player player) => true;

        protected override bool Gesture(in StaffCast cast)
        {
            Projectile tree = StaffSpell.Find<WorldTree>(cast.Player);

            if (cast.Right)
            {
                // moved, it loses an age
                float growth = tree == null ? 0f : GrowsAt[System.Math.Max(0, WorldTree.AgeOf(tree.ai[1]) - 1)];
                tree?.Kill();
                cast.Send<WorldTree>(WorldTree.Foot(cast.Cursor(PlantReach)), Vector2.Zero, 1f, growth);
                return true;
            }

            cast.Send<GaiaSeed>(cast.Head(), cast.Velocity);
            (tree?.ModProjectile as WorldTree)?.Grow(cast.Element, cast.Awakened ? AwakenedGrowth : 1f);
            return true;
        }

        public override void SetDefaults()
        {
            SetElementalDefaults(156, 18, 16, ItemRarityID.Purple);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 64;
            Item.height = 64;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<GrimoireOfFiveElements>(1)
                .AddIngredient(ItemID.LunarBar, 15)
                .AddIngredient(ItemID.FragmentNebula, 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}

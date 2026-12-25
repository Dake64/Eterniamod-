using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Water, frozen (Ice's until 2026-10-01), Hardmode ice biome. Craftable. GLACIER: a great
    // crystal, one hit in five freezes a lesser foe (a boss is chilled deep), and a wall of ice for it to break
    // (Mage.GlacierWall). 82 damage since 2026-10-01: at 68 it was 0.77x the Cursed Flames.
    public class GlacialScepter : ElementalStaff
    {
        public override int Element => 1;

        public override int Signature => ElementalSignature.Glacier;

        // THE WALL (D-077, 2026-12-24): the right button stands a wall of ice at the cursor; the scepter's own
        // crystal breaks it, and its pieces fly on the way the crystal went (Mage.GlacierWall).
        public const int WallTicks = 480;
        public const float WallTall = 104f;
        public const float WallReach = 560f;
        public const int WallShards = 6;
        public const int AwakenedShards = 3;
        public const float ShardShare = 0.42f;
        public const float ShardReach = 300f;       // they come together this far off, over this height
        public const float ShardSpread = 70f;

        public override bool AltFunctionUse(Player player) => true;

        protected override bool Gesture(in StaffCast cast)
        {
            if (!cast.Right)
            {
                return false;
            }

            cast.Send<GlacierWall>(GlacierWall.Foot(cast.Cursor(WallReach)), Vector2.Zero);
            return true;
        }

        public override void SetDefaults()
        {
            SetElementalDefaults(82, 24, 11, ItemRarityID.Lime);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 56;
            Item.height = 56;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaAdamantite", 12)
                .AddIngredient(ItemID.IceBlock, 25)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

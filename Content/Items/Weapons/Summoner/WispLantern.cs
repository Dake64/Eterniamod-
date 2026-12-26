using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // THE SEED OF THE LEGION -- the only legion staff crafted from raw materials. Everything
    // stronger is FUSED from staves you already own, so keep making these: every fusion eats them.
    public class WispLantern : LegionStaff
    {
        // Held right click (SummonMoves.WispBall): the wisps gather in one ball, which strikes for each of them, from
        // BallFrom of its damage at once to BallShare held this long, and flies this far at most.
        public const int BallTicks = 60;
        public const float BallFrom = 1f;
        public const float BallShare = 4f;
        public const float BallReach = 900f;

        protected override Color HeldCircleColor => new Color(96, 224, 192);

        protected override int MinionType => ModContent.ProjectileType<WispMinion>();

        public override void SetDefaults()
        {
            SetStaffDefaults(5, 30, ItemRarityID.White);
            Item.width = 52;
            Item.height = 52;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Wood, 12)
                .AddIngredient(ItemID.Torch, 6)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}

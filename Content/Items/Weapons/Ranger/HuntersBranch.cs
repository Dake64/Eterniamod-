using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Projectiles.Ranger.Bows;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Starter bow, from wood and gel: its arrows fly a little faster (12.5, not 11). It was "fast"
    // -- 7 damage every 14 ticks, 1.7x the Iron Bow once the arrow is counted -- until the balance
    // of 2026-10-02 (tests/BowDpsSourceSmokeTest.ps1).
    public class HuntersBranch : ArcherBow
    {
        public override Vector2 HeldGrip => new Vector2(16f, 22f);
        public override Vector2 HeldMuzzle => new Vector2(20f, 22f);

        // Its own arrow (D-065); it keeps the arrow's effect: the ammo's arrow wears it.
        public override int Round => ModContent.ProjectileType<BranchArrow>();

        public override void SetDefaults()
        {
            SetBowDefaults(5, 23, ItemRarityID.White, shootSpeed: 12.5f, knockBack: 1.5f);
            Item.width = 26;
            Item.height = 44;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Wood, 12)
                .AddIngredient(ItemID.Gel, 4)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}

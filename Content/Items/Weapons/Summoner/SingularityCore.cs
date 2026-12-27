using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // THE FINAL FUSION: Lancer + Sentinel collapse into a Singularity Wraith, which halves the
    // defenses of whatever it touches. A field full of them is the Advanced Summoner's whole
    // fantasy. Both staves are consumed.
    public class SingularityCore : LegionStaff
    {
        protected override Color HeldCircleColor => new Color(192, 64, 255);

        protected override int MinionType =>
            ModContent.ProjectileType<SingularityWraithMinion>();

        public override void SetDefaults()
        {
            SetStaffDefaults(138, 32, ItemRarityID.Red, mana: 16);
            Item.width = 52;
            Item.height = 52;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<PhantomReliquary>(1)
                .AddIngredient<SentinelBeacon>(1)
                .AddIngredient(ItemID.StardustCellStaff, 1)
                .AddIngredient(ItemID.LunarBar, 12)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}

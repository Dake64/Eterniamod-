using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // FUSION: two Wisps become one Spirit Soldier. Both lanterns are consumed.
    public class SpiritBanner : LegionStaff
    {
        // Each soldier's shield takes one small shot, and is up again after this long.
        public const int GuardRest = 180;

        protected override Color HeldCircleColor => new Color(160, 255, 255);

        protected override int MinionType => ModContent.ProjectileType<SpiritSoldierMinion>();

        public override void SetDefaults()
        {
            SetStaffDefaults(10, 32, ItemRarityID.Blue);
            Item.width = 52;
            Item.height = 52;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<WispLantern>(2)
                .AddIngredient(ItemID.Bone, 15)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

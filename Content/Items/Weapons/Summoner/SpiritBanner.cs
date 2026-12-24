using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // FUSION: two Wisps become one Spirit Soldier. Both lanterns are consumed.
    public class SpiritBanner : LegionStaff
    {
        protected override Color HeldCircleColor => new Color(160, 255, 255);

        protected override int MinionType => ModContent.ProjectileType<SpiritSoldierMinion>();

        public override void SetDefaults()
        {
            SetStaffDefaults(10, 32, ItemRarityID.Blue);
            Item.width = 44;
            Item.height = 44;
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

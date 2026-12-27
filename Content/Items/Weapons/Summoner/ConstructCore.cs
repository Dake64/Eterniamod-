using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // FUSION: a Spirit Soldier bound with a Wisp and forged into matter. The best pre-Hardmode
    // legionnaire. Both staves are consumed.
    public class ConstructCore : LegionStaff
    {
        // Where it comes down the ground quakes, this far to each side of it.
        public const float QuakeReach = 72f;

        protected override Color HeldCircleColor => new Color(96, 224, 255);

        protected override int MinionType => ModContent.ProjectileType<ArcaneConstructMinion>();

        public override void SetDefaults()
        {
            SetStaffDefaults(27, 32, ItemRarityID.LightRed, mana: 12);
            Item.width = 52;
            Item.height = 52;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<SpiritBanner>(1)
                .AddIngredient<WispLantern>(1)
                .AddIngredient(ItemID.HellstoneBar, 10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

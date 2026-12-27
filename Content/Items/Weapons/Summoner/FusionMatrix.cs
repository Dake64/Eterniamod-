using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // FUSION: Construct + Soldier collapse into a Fusion Golem. First Hardmode legionnaire --
    // heavy, and it shatters armor. Both staves are consumed.
    public class FusionMatrix : LegionStaff
    {
        // What a small foe in its arms keeps of its speed, tick after tick.
        public const float HoldKeeps = 0.6f;

        protected override Color HeldCircleColor => new Color(255, 144, 64);

        protected override int MinionType => ModContent.ProjectileType<FusionGolemMinion>();

        public override void SetDefaults()
        {
            SetStaffDefaults(48, 32, ItemRarityID.LightPurple, mana: 12);
            Item.width = 52;
            Item.height = 52;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ConstructCore>(1)
                .AddIngredient<SpiritBanner>(1)
                .AddIngredient(ItemID.SpiderStaff, 1)
                .AddRecipeGroup("EterniaMythril", 6)
                .AddIngredient(ItemID.SoulofLight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

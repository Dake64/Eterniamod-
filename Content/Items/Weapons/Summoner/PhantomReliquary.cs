using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // FUSION (D-052, step 5): Sentinel + Golem, bound to a spectre -- the seventh legionnaire,
    // after Plantera, between the Sentinel Beacon and the Singularity Core. A Phantom Lancer,
    // whose charge runs through a whole line of foes. Both staves are consumed.
    public class PhantomReliquary : LegionStaff
    {
        // Mark a foe and all of them charge it at once, for this share of a charge; not again for this long.
        public const int CallRest = 480;
        public const float CallShare = 2f;

        protected override Color HeldCircleColor => new Color(176, 255, 255);

        protected override int MinionType => ModContent.ProjectileType<PhantomLancerMinion>();

        public override void SetDefaults()
        {
            SetStaffDefaults(114, 30, ItemRarityID.Yellow, mana: 14);
            Item.width = 52;
            Item.height = 52;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<SentinelBeacon>(1)
                .AddIngredient<FusionMatrix>(1)
                .AddIngredient(ItemID.SpectreBar, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

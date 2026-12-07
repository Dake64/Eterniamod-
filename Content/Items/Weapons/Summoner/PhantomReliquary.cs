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
        protected override int MinionType => ModContent.ProjectileType<PhantomLancerMinion>();

        public override void SetDefaults() =>
            SetStaffDefaults(60, 30, ItemRarityID.Yellow, mana: 14);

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

using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // First Hardmode assembly. Heavy plasma bolts that set targets ablaze.
    public class PlasmaDroneKit : DroneKit
    {
        // The bombs of one run, and how wide each bursts.
        public const int Bombs = 2;
        public const int Blast = 76;

        protected override int DroneType => ModContent.ProjectileType<PlasmaDrone>();

        public override void SetDefaults()
        {
            SetKitDefaults(63, 30, ItemRarityID.LightPurple, mana: 12);
            Item.width = 52;
            Item.height = 40;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<DroneChassis>(3)
                .AddIngredient<ServoCore>(3)
                .AddIngredient<CommandChip>(2)
                .AddIngredient<PlasmaCore>(8)
                .AddRecipeGroup("EterniaMythril", 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

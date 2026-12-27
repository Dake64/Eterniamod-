using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // Your first assembly. One of each part -- the simplest drone that flies.
    public class ScoutDroneKit : DroneKit
    {
        // A foe in its light: every other drone's shot within LightReach turns to it, LightTurn of the way an update.
        public const float LightReach = 440f;
        public const float LightTurn = 0.09f;

        protected override int DroneType => ModContent.ProjectileType<ScoutDrone>();

        public override void SetDefaults()
        {
            SetKitDefaults(18, 30, ItemRarityID.Blue);
            Item.width = 48;
            Item.height = 36;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<DroneChassis>(1)
                .AddIngredient<ServoCore>(1)
                .AddIngredient<CommandChip>(1)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

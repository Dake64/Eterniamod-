using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // A rapid-fire platform: twin servos, chattering guns.
    public class RepeaterDroneKit : DroneKit
    {
        // The rounds it holds back for one run over the foe.
        public const int Magazine = 5;

        protected override int DroneType => ModContent.ProjectileType<RepeaterDrone>();

        public override void SetDefaults()
        {
            SetKitDefaults(20, 30, ItemRarityID.Green);
            Item.width = 56;
            Item.height = 36;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ScoutDroneKit>(1)
                .AddIngredient<DroneChassis>(1)
                .AddIngredient<ServoCore>(1)
                .AddIngredient<CommandChip>(1)
                .AddIngredient<EnergeticFragment>(10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

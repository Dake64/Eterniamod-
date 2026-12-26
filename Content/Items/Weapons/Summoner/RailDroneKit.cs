using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // Post-mechs assembly. A long-range sniper platform whose railshots pierce a whole line.
    public class RailDroneKit : DroneKit
    {
        // The foes in line a round goes through.
        public const int Through = 3;

        protected override int DroneType => ModContent.ProjectileType<RailDrone>();

        public override void SetDefaults()
        {
            SetKitDefaults(125, 30, ItemRarityID.Pink, mana: 14);
            Item.width = 64;
            Item.height = 30;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<RepeaterDroneKit>(1)
                .AddIngredient<DroneChassis>(2)
                .AddIngredient<ServoCore>(1)
                .AddIngredient<CommandChip>(1)
                .AddIngredient<AncientBattery>(6)
                .AddIngredient(ItemID.HallowedBar, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

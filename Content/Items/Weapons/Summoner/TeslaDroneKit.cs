using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // The best pre-Hardmode build. A plasma core in the barrel: its bolts electrify.
    public class TeslaDroneKit : DroneKit
    {
        // With the kit in your hand the fence stands at your cursor, this far from you at most.
        public const float SteerReach = 720f;

        protected override int DroneType => ModContent.ProjectileType<TeslaDrone>();

        public override void SetDefaults()
        {
            SetKitDefaults(39, 30, ItemRarityID.Orange, mana: 12);
            Item.width = 48;
            Item.height = 40;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ScoutDroneKit>(1)
                .AddIngredient<DroneChassis>(1)
                .AddIngredient<ServoCore>(1)
                .AddIngredient<CommandChip>(1)
                .AddIngredient<PlasmaCore>(4)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

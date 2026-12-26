using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // The engineer's masterpiece. Every part you know how to build, poured into one drone.
    public class OmegaDroneKit : DroneKit
    {
        // Right click with this many of them out (SummonMoves.OmegaWarship): they make up a warship, for ShipTicks; not
        // again until ShipRest after it was called. Its gun carries what they would have fired, ShipShare times over.
        public const int ShipLeast = 3;
        public const int ShipTicks = 360;
        public const int ShipRest = 1500;
        public const float ShipShare = 1.5f;
        public const int BeamEvery = 40;

        protected override int DroneType => ModContent.ProjectileType<OmegaDrone>();

        public override void SetDefaults()
        {
            SetKitDefaults(143, 30, ItemRarityID.Red, mana: 16);
            Item.width = 54;
            Item.height = 46;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<MissileDroneKit>(1)
                .AddIngredient<DroneChassis>(1)
                .AddIngredient<ServoCore>(1)
                .AddIngredient<CommandChip>(1)
                .AddIngredient<AncientBattery>(8)
                .AddIngredient(ItemID.LunarBar, 10)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}

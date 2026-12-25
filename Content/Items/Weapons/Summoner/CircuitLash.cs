using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // The Tech Summoner's first Hardmode whip. Paints a target for the fleet to focus.
    // 
    // PLUGGED IN (D-077, 2026-12-25; Livewire): its end stays in the foe it strikes and the cable hangs between you for
    // PlugTicks after the last lash on it. Every PulseEvery ticks a current goes from the foe to the nearest of your drones,
    // up to MostDrones, through everything on its way: PulseShare, and DroneShare more for each drone (WhipMoves.PluggedCable).
    public class CircuitLash : SummonerWhip
    {
        public const int PlugTicks = 180;
        public const int PulseEvery = 30;
        public const float PulseShare = 0.15f;
        public const float DroneShare = 0.05f;
        public const int MostDrones = 3;
        public const float CableReach = 640f;

        protected override int WhipProjectile =>
            ModContent.ProjectileType<CircuitLashProjectile>();

        public override void SetDefaults()
        {
            SetWhipDefaults(37, 26, ItemRarityID.LightPurple);
            Item.width = 52;
            Item.height = 52;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaMythril", 8)
                .AddIngredient<DamagedCircuit>(10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

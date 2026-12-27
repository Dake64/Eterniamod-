using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // Post-Plantera assembly (D-054, step 3): a launcher platform whose missiles seek and burst. The
    // Ectoplasm keeps it behind Plantera, between the Rail and the Omega.
    public class MissileDroneKit : DroneKit
    {
        // The missiles it lets go at once.
        public const int Salvo = 3;

        protected override int DroneType => ModContent.ProjectileType<MissileDrone>();

        public override void SetDefaults()
        {
            SetKitDefaults(510, 30, ItemRarityID.Lime, mana: 15);
            Item.width = 54;
            Item.height = 40;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<PlasmaDroneKit>(1)
                .AddIngredient<DroneChassis>(2)
                .AddIngredient<ServoCore>(1)
                .AddIngredient<CommandChip>(2)
                .AddIngredient<AncientBattery>(10)
                .AddIngredient(ItemID.ChlorophyteBar, 8)
                .AddIngredient(ItemID.Ectoplasm, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

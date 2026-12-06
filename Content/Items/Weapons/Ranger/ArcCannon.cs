using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-mechs. A heavy chain-lightning cannon. Its signature, ELECTRIFIED: its arcs take 8
    // defense off every foe they strike, for 4 s.
    public class ArcCannon : EnergyWeapon
    {
        public override float HeatPerShot => 4.7f;

        protected override int SignatureFor(Player player, float heatPercent) => EnergySignatureRules.Electrify;

        protected override int EnergyProjectile =>
            ModContent.ProjectileType<EnergyChainBolt>();

        public override void SetDefaults() =>
            SetEnergyDefaults(69, 14, ItemRarityID.Lime, shootSpeed: 13f, knockBack: 3f);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.ChlorophyteBar, 14)
                .AddIngredient<PlasmaCore>(8)
                .AddIngredient(ItemID.SoulofFright, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

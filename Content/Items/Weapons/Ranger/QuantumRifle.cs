using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger;
using Eternia.Content.Projectiles.Ranger.Energy;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-mechs. Seeking bolts that pierce two. Its signature, QUANTUM LEAP: one shot in five
    // fires twice -- a twin bolt beside the first.
    public class QuantumRifle : EnergyWeapon
    {
        public override float HeatPerShot => 4f;

        private int shots;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            base.Shoot(player, source, position, velocity, type, damage, knockback);

            if (EnergySignatureRules.EveryNth(++shots, EnergySignatureRules.QuantumEvery))
            {
                base.Shoot(player, source, position, velocity.RotatedBy(0.06f), type, damage, knockback);
            }

            return false;
        }

        protected override int Pierce => 2;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<QuantumPhase>();

        public override void SetDefaults() =>
            SetEnergyDefaults(49, 12, ItemRarityID.Yellow, shootSpeed: 13f);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.ChlorophyteBar, 16)
                .AddIngredient<PlasmaCore>(10)
                .AddIngredient<AncientBattery>(4)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

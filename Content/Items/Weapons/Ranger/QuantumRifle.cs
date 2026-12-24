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
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(19f, 21f);

        public override Vector2 HeldMuzzle => new Vector2(66f, 17f);

        public override float HeldRecoil => 0.15f;

        public override float HeldKickback => 4.0f;

        public override bool HeldTwoHanded => true;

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

        public override void SetDefaults()
        {
            SetEnergyDefaults(49, 12, ItemRarityID.Yellow, shootSpeed: 13f);
            Item.width = 66;
            Item.height = 30;
        }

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

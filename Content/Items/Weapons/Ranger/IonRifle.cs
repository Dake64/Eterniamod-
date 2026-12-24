using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger;
using Eternia.Content.Projectiles.Ranger.Energy;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Post-mechs. Seeking ion bolts. Its signature, ION CHARGE: every hit charges the foe, and
    // your energy bolts strike it 3% harder a charge (five at most, 4 s after the last).
    public class IonRifle : EnergyWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/EnergyGuns.js.
        public override Vector2 HeldGrip => new Vector2(19f, 19f);

        public override Vector2 HeldMuzzle => new Vector2(66f, 11f);

        public override float HeldRecoil => 0.15f;

        public override float HeldKickback => 4.0f;

        public override bool HeldTwoHanded => true;

        public override float HeatPerShot => 4f;

        protected override int SignatureFor(Player player, float heatPercent) => EnergySignatureRules.IonCharge;

        // Its own shot (D-065).
        protected override int EnergyProjectile =>
            ModContent.ProjectileType<IonSeeker>();

        public override void SetDefaults()
        {
            SetEnergyDefaults(55, 12, ItemRarityID.LightPurple, shootSpeed: 12f);
            Item.width = 66;
            Item.height = 28;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HallowedBar, 12)
                .AddIngredient<PlasmaCore>(6)
                .AddIngredient(ItemID.SoulofSight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

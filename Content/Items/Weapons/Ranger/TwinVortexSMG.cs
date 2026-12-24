using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{    // SUPPRESSION, after the mechanical bosses (hallowed bars and Souls of Sight). Dual SMGs: two
    // bullets a shot, and each pierces one more foe. 0.95x the Megashark, both bullets counted
    // (GunDps; the pierce reaches other foes, not this one).
    public class TwinVortexSMG : GunnerGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public override Vector2 HeldGrip => new Vector2(15f, 21f);

        public override Vector2 HeldMuzzle => new Vector2(58f, 9f);

        public override float HeldRecoil => 0.12f;

        public override float HeldKickback => 3.0f;

        // Its own round (D-065); it converts its ammo: its signature is its round.
        public override int Round => ModContent.ProjectileType<VortexTwin>();

        public override bool ConvertsAmmo => true;

        public const int ExtraPierce = 1;

        protected override int BulletsPerShot => 2;
        protected override float SpreadDegrees => 6f;

        public override GunFamily Family => GunFamily.Suppression;

        public override void SetDefaults()
        {
            SetGunDefaults(13, 10, ItemRarityID.Pink, shootSpeed: 13f, knockBack: 1.5f);
            Item.width = 58;
            Item.height = 30;
        }

        // A piercing bullet hits each foe once on its own clock -- the player's shared immunity would
        // stop the next bullets.
        protected override void ModifyBullet(Projectile bullet)
        {
            if (bullet.penetrate > 0)
            {
                bullet.penetrate += ExtraPierce;
                bullet.usesLocalNPCImmunity = true;
                bullet.localNPCHitCooldown = -1;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HallowedBar, 10)
                .AddIngredient(ItemID.SoulofSight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
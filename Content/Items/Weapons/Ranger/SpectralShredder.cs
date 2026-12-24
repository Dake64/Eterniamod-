using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{    // RIFLE, after Plantera (spectre bars). A spectral rifle whose bullets pass through walls: what
    // hides behind cover is still in its line. 0.92x the Venus Magnum (GunDps).
    public class SpectralShredder : GunnerGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public override Vector2 HeldGrip => new Vector2(21f, 19f);

        public override Vector2 HeldMuzzle => new Vector2(68f, 11f);

        public override float HeldRecoil => 0.12f;

        public override float HeldKickback => 3.0f;

        public override bool HeldTwoHanded => true;

        // Its own round (D-065); it converts its ammo: its signature is its round.
        public override int Round => ModContent.ProjectileType<PhantomRound>();

        public override bool ConvertsAmmo => true;

        public override GunFamily Family => GunFamily.Rifle;

        public override void SetDefaults()
        {
            SetGunDefaults(145, 24, ItemRarityID.Yellow, shootSpeed: 16f, knockBack: 4.5f);
            Item.width = 68;
            Item.height = 28;
        }

        protected override void ModifyBullet(Projectile bullet)
        {
            bullet.tileCollide = false;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.SpectreBar, 14)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
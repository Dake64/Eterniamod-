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
        // Its own round (D-065); it converts its ammo: its signature is its round.
        public override int Round => ModContent.ProjectileType<PhantomRound>();

        public override bool ConvertsAmmo => true;

        public override GunFamily Family => GunFamily.Rifle;

        public override void SetDefaults() =>
            SetGunDefaults(145, 24, ItemRarityID.Yellow, shootSpeed: 16f, knockBack: 4.5f);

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
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{    // RIFLE, the Celestial Pillars (vortex fragments). A vortex rifle whose bullets fly half again as
    // fast: the far point is never out of reach. 0.94x the Chain Gun (GunDps). Until 2026-10-07 it
    // took Luminite bars, so it came after the Moon Lord beside the Singularity Barrage; it is the
    // pillars' gun now.
    public class VortexRipper : GunnerGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public override Vector2 HeldGrip => new Vector2(21f, 21f);

        public override Vector2 HeldMuzzle => new Vector2(70f, 13f);

        public override float HeldRecoil => 0.15f;

        public override float HeldKickback => 4.0f;

        public override bool HeldTwoHanded => true;

        // Its own round (D-065); it converts its ammo: its signature is its round.
        public override int Round => ModContent.ProjectileType<VortexLance>();

        public override bool ConvertsAmmo => true;

        public const float FastBullet = 1.5f;

        public override GunFamily Family => GunFamily.Rifle;

        public override void SetDefaults()
        {
            SetGunDefaults(180, 18, ItemRarityID.Cyan, shootSpeed: 15f, knockBack: 4f);
            Item.width = 70;
            Item.height = 30;
        }

        protected override void ModifyBullet(Projectile bullet)
        {
            bullet.velocity *= FastBullet;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.FragmentVortex, 18)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
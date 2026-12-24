using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{    // PISTOL, the first ores (silver). Both barrels at once: two bullets a shot, slowly. 0.93x the
    // Flintlock Pistol, both bullets counted (GunDps).
    public class TwinDerringer : GunnerGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public override Vector2 HeldGrip => new Vector2(11f, 17f);

        public override Vector2 HeldMuzzle => new Vector2(38f, 9f);

        public override float HeldRecoil => 0.35f;

        public override float HeldKickback => 3.0f;

        // Its own round (D-065); it keeps the ammo's effect: the ammo's bullet wears it.
        public override int Round => ModContent.ProjectileType<DerringerBall>();

        protected override int BulletsPerShot => 2;
        protected override float SpreadDegrees => 6f;

        public override GunFamily Family => GunFamily.Pistol;

        public override void SetDefaults()
        {
            SetGunDefaults(7, 24, ItemRarityID.Blue, shootSpeed: 12f, knockBack: 2f);
            Item.width = 38;
            Item.height = 26;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaSilver", 10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
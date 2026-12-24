using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{    // SHOTGUN, early hardmode (adamantite and Souls of Light). An auto-loading shotgun: five pellets,
    // and every third blast loads two more. 0.94x the vanilla Shotgun, the extra pellets counted
    // (GunDps).
    public class Autoloader : GunnerGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public override Vector2 HeldGrip => new Vector2(15f, 19f);

        public override Vector2 HeldMuzzle => new Vector2(56f, 9f);

        public override float HeldRecoil => 0.35f;

        public override float HeldKickback => 7.0f;

        public override bool HeldTwoHanded => true;

        // Its own round (D-065); it keeps the ammo's effect: the ammo's bullet wears it.
        public override int Round => ModContent.ProjectileType<AutoloaderSlug>();

        public const int ExtraEvery = 3;
        public const int ExtraPellets = 2;

        protected override int BulletsPerShot => 5;
        protected override float SpreadDegrees => 12f;

        public override GunFamily Family => GunFamily.Shotgun;

        public override void SetDefaults()
        {
            SetGunDefaults(12, 40, ItemRarityID.LightPurple, shootSpeed: 11f, knockBack: 3f);
            Item.width = 56;
            Item.height = 28;
        }

        protected override int PelletsFor(int shot) => BulletsPerShot + (shot % ExtraEvery == 0 ? ExtraPellets : 0);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaAdamantite", 12)
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
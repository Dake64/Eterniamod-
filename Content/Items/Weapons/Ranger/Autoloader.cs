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
        // Its own round (D-065); it keeps the ammo's effect: the ammo's bullet wears it.
        public override int Round => ModContent.ProjectileType<AutoloaderSlug>();

        public const int ExtraEvery = 3;
        public const int ExtraPellets = 2;

        protected override int BulletsPerShot => 5;
        protected override float SpreadDegrees => 12f;

        public override GunFamily Family => GunFamily.Shotgun;

        public override void SetDefaults() =>
            SetGunDefaults(12, 40, ItemRarityID.LightPurple, shootSpeed: 11f, knockBack: 3f);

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
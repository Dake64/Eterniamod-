using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{    // PISTOL, the start (iron and wood). The first gun in your hand: plain and steady, and every
    // fifth shot is a HEAVY ROUND that hits 60% harder. 0.97x the Flintlock Pistol (GunDps).
    public class ScrapPistol : GunnerGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public override Vector2 HeldGrip => new Vector2(13f, 19f);

        public override Vector2 HeldMuzzle => new Vector2(44f, 9f);

        public override float HeldRecoil => 0.3f;

        public override float HeldKickback => 4.0f;

        // Its own round (D-065); it keeps the ammo's effect: the ammo's bullet wears it.
        public override int Round => ModContent.ProjectileType<ScrapShot>();

        public const int HeavyEvery = 5;
        public const float HeavyRound = 1.6f;

        public override GunFamily Family => GunFamily.Pistol;

        public override void SetDefaults()
        {
            SetGunDefaults(7, 13, ItemRarityID.White, shootSpeed: 12f, knockBack: 1.5f);
            Item.width = 44;
            Item.height = 26;
        }

        protected override float DamageFor(int shot) => shot % HeavyEvery == 0 ? HeavyRound : 1f;

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("IronBar", 8)
                .AddIngredient(ItemID.Wood, 5)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
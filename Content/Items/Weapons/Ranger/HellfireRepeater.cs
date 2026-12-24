using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{    // RIFLE, the Underworld (hellstone). A lever-action rifle forged in the fire: slow, heavy shots,
    // and every bullet sets its target ablaze -- the Gunslinger's gun for the Wall of Flesh. 0.93x the
    // Phoenix Blaster (GunDps; the burn is a status, not counted).
    public class HellfireRepeater : GunnerGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public override Vector2 HeldGrip => new Vector2(19f, 17f);

        public override Vector2 HeldMuzzle => new Vector2(64f, 7f);

        public override float HeldRecoil => 0.2f;

        public override float HeldKickback => 4.0f;

        public override bool HeldTwoHanded => true;

        // Its own round (D-065); it converts its ammo: its signature is its round.
        public override int Round => ModContent.ProjectileType<HellfireRound>();

        public override bool ConvertsAmmo => true;

        public const int BurnTicks = 180;

        public override GunFamily Family => GunFamily.Rifle;

        public override void SetDefaults()
        {
            SetGunDefaults(58, 26, ItemRarityID.Orange, shootSpeed: 16f, knockBack: 4f);
            Item.width = 64;
            Item.height = 26;
        }

        public override void OnBulletHit(Projectile bullet, NPC target, Player player, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, BurnTicks);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HellstoneBar, 14)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
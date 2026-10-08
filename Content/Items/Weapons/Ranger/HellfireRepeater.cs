using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Items.Weapons.Ranger
{    // RIFLE, the Underworld (hellstone). A lever-action rifle forged in the fire: slow, heavy shots,
    // and every bullet sets its target ablaze -- the Gunslinger's gun for the Wall of Flesh. 0.93x the
    // Phoenix Blaster (GunDps; the burn is a status, not counted).
    public class HellfireRepeater : GunnerGun
    {
        public const int BurnTicks = 180;

        public override GunFamily Family => GunFamily.Rifle;

        public override void SetDefaults() =>
            SetGunDefaults(58, 26, ItemRarityID.Orange, shootSpeed: 16f, knockBack: 4f);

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
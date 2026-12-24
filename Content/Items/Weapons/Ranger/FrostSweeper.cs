using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{    // SHOTGUN, after the mechanical bosses (hallowed bars, Souls of Might, ice). A frost scattergun:
    // six pellets that frost-burn what they sweep. 0.95x the Megashark (GunDps; the frostburn is a
    // status, not counted). (Until 2026-10-07 it also put Chilled on its targets -- a player
    // debuff that did nothing to a foe.)
    public class FrostSweeper : GunnerGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public override Vector2 HeldGrip => new Vector2(19f, 19f);

        public override Vector2 HeldMuzzle => new Vector2(60f, 11f);

        public override float HeldRecoil => 0.35f;

        public override float HeldKickback => 7.0f;

        public override bool HeldTwoHanded => true;

        // Its own round (D-065); it converts its ammo: its signature is its round.
        public override int Round => ModContent.ProjectileType<FrostShard>();

        public override bool ConvertsAmmo => true;

        public const int FrostburnTicks = 180;

        protected override int BulletsPerShot => 6;
        protected override float SpreadDegrees => 14f;

        public override GunFamily Family => GunFamily.Shotgun;

        public override void SetDefaults()
        {
            SetGunDefaults(18, 36, ItemRarityID.Lime, shootSpeed: 10f, knockBack: 3f);
            Item.width = 60;
            Item.height = 28;
        }

        public override void OnBulletHit(Projectile bullet, NPC target, Player player, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Frostburn, FrostburnTicks);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HallowedBar, 10)
                .AddIngredient(ItemID.SoulofMight, 8)
                .AddIngredient(ItemID.IceBlock, 30)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
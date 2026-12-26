using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Guardian;
using Eternia.Content.Projectiles.Ranger.GunMoves;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // SHOTGUN, after the mechanical bosses (hallowed bars, Souls of Might, ice). A frost scattergun:
    // six pellets that frost-burn what they sweep. 0.95x the Megashark (GunDps; the frostburn is a
    // status, not counted).
    //
    // THE WALL (D-077, 2026-12-24): the right button stands one up at the cursor (GunMoves.IceWall): light foes and
    // their shots stop at it, and a blast through it takes it along in splinters. 1.1x.
    // (Until 2026-10-07 it also put Chilled on its targets -- a player
    // debuff that did nothing to a foe.)
    public class FrostSweeper : GunnerGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public override Vector2 HeldGrip => new Vector2(21f, 25f);

        public override Vector2 HeldMuzzle => new Vector2(68f, 17f);

        public override float HeldRecoil => 0.35f;

        public override float HeldKickback => 7.0f;

        public override bool HeldTwoHanded => true;

        // Its own round (D-065); it converts its ammo: its signature is its round.
        public override int Round => ModContent.ProjectileType<FrostShard>();

        public override bool ConvertsAmmo => true;

        public const int FrostburnTicks = 180;

        public const int WallTicks = 360;
        public const float WallReach = 320f;
        public const int Splinters = 8;
        public const float SplinterShare = 0.6f;

        protected override bool SecondUse(Player player) => true;

        protected override float SecondUsePace => 0.5f;

        // Its frames are its cold (D-078): it breathes out as it fires, and gathers it again.
        public override int HeldFrame(Player player) => player.itemAnimation <= 0 ? 0 : System.Math.Clamp(4 - (int)System.Math.Ceiling(4f * (player.itemAnimationMax - player.itemAnimation + 1f) / player.itemAnimationMax), 0, 3);

        protected override bool Gesture(in StaffCast cast, int type)
        {
            if (cast.Right)
            {
                Vector2 at = cast.Cursor(WallReach);
                cast.Cast<IceWall>(new Vector2(at.X, ShieldGround.Floor(at.X, at.Y, 5, 8) ?? at.Y + 46f), Vector2.Zero);
            }

            return cast.Right;
        }

        protected override int BulletsPerShot => 6;
        protected override float SpreadDegrees => 14f;

        public override GunFamily Family => GunFamily.Shotgun;

        public override void SetDefaults()
        {
            SetGunDefaults(18, 36, ItemRarityID.Lime, shootSpeed: 10f, knockBack: 3f);
            Item.width = 68;
            Item.height = 38;
        }

        public override void OnBulletHit(Projectile bullet, NPC target, Player player, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Frostburn, FrostburnTicks);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Autoloader>(1)
                .AddIngredient(ItemID.HallowedBar, 8)
                .AddIngredient(ItemID.SoulofMight, 8)
                .AddIngredient(ItemID.IceBlock, 30)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.GunMoves;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // SUPPRESSION, after the mechanical bosses (hallowed bars and Souls of Sight). Dual SMGs: two
    // bullets a shot, and each pierces one more foe. 0.95x the Megashark, both bullets counted
    // (GunDps; the pierce reaches other foes, not this one).
    //
    // GUN KATA (D-077, 2026-12-24): with a foe behind you, one of the two guns looks there. The right button is the
    // dance: both guns, every way, and for a moment nothing touches you (GunMoves.GunKata). 1.1x.
    public class TwinVortexSMG : GunnerGun, IHeldWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public override Vector2 HeldGrip => new Vector2(15f, 23f);

        public override Vector2 HeldMuzzle => new Vector2(56f, 11f);

        public override float HeldRecoil => 0.12f;

        public override float HeldKickback => 3.0f;

        // Its own round (D-065); it converts its ammo: its signature is its round.
        public override int Round => ModContent.ProjectileType<VortexTwin>();

        public override bool ConvertsAmmo => true;

        public const int ExtraPierce = 1;

        public const float BehindReach = 360f;

        public const int KataTicks = 40;
        public const int BeatTicks = 4;
        public const int DodgeTicks = 18;
        public const float KataShare = 1f;
        public const float KataReach = 420f;
        public const int KataRest = 80;

        private uint rested;

        public bool HeldPair => true;

        // Its frames are its cells (D-078): they light and fire in turn.
        public override int HeldFrame(Player player) => player.itemAnimation > 0 ? shotCount % 4 : 0;

        protected override bool SecondUse(Player player) => Main.GameUpdateCount >= rested;

        protected override float SecondUsePace => KataTicks / (float)Item.useTime;

        protected override bool Gesture(in StaffCast cast, int type)
        {
            Player player = cast.Player;

            if (cast.Right)
            {
                rested = Main.GameUpdateCount + KataTicks + KataRest;
                cast.Cast<GunKata>(player.Center, Vector2.Zero, 1f, 0f, 0f, cast.Aim.ToRotation());
                return true;
            }

            float ahead = cast.Aim.X;
            NPC behind = StaffSpell.NearestTo(player.Center, BehindReach, n => (n.Center.X - player.Center.X) * ahead < 0f && Collision.CanHit(player, n));

            if (behind == null)
            {
                return false;
            }

            // one each way
            shotCount++;
            Vector2 back = (behind.Center - player.MountedCenter).SafeNormalize(-cast.Aim);
            float spread = MathHelper.ToRadians(SpreadDegrees);
            Fire(cast, type, cast.Velocity.RotatedByRandom(spread));
            Fire(cast, type, (back * cast.Velocity.Length()).RotatedByRandom(spread));
            player.GetModPlayer<GunMovePlayer>().PointOther(back.ToRotation(), player.itemAnimationMax + 2);
            return true;
        }

        protected override int BulletsPerShot => 2;
        protected override float SpreadDegrees => 6f;

        public override GunFamily Family => GunFamily.Suppression;

        public override void SetDefaults()
        {
            SetGunDefaults(13, 10, ItemRarityID.Pink, shootSpeed: 13f, knockBack: 1.5f);
            Item.width = 56;
            Item.height = 34;
        }

        // A piercing bullet hits each foe once on its own clock -- the player's shared immunity would
        // stop the next bullets.
        protected override void ModifyBullet(Projectile bullet)
        {
            if (bullet.penetrate > 0)
            {
                bullet.penetrate += ExtraPierce;
                bullet.usesLocalNPCImmunity = true;
                bullet.localNPCHitCooldown = -1;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<RattlerSMG>(1)
                .AddIngredient(ItemID.Minishark, 1)
                .AddIngredient(ItemID.HallowedBar, 8)
                .AddIngredient(ItemID.SoulofSight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

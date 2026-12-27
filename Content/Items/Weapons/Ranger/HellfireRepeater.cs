using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.GunMoves;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // RIFLE, the Underworld (hellstone). A lever-action rifle forged in the fire: slow, heavy shots,
    // and every bullet sets its target ablaze -- the Gunslinger's gun for the Wall of Flesh. 0.93x the
    // Phoenix Blaster (GunDps; the burn is a status, not counted).
    //
    // THE LEVER (D-077, 2026-12-24): the right button throws it, and the rifle goes once round the hand in a ring of fire
    // (GunMoves.RifleTwirl) and comes back with a coal in the chamber: the next shot bursts. 1.18x, 1.5x with
    // somebody in the ring.
    public class HellfireRepeater : GunnerGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public override Vector2 HeldGrip => new Vector2(23f, 21f);

        public override Vector2 HeldMuzzle => new Vector2(74f, 11f);

        public override float HeldRecoil => 0.2f;

        public override float HeldKickback => 4.0f;

        public override bool HeldTwoHanded => true;

        // Its own round (D-065); it converts its ammo: its signature is its round.
        public override int Round => ModContent.ProjectileType<HellfireRound>();

        public override bool ConvertsAmmo => true;

        public const int BurnTicks = 180;

        public const int TwirlTicks = 20;
        public const float TwirlShare = 0.6f;
        public const float TwirlReach = 72f;

        // The hot round: the bullet itself, and its burst.
        public const float HotShare = 1.4f;
        public const float BlastShare = 0.85f;
        public const float BlastReach = 66f;

        private bool hot;

        protected override bool SecondUse(Player player) => !hot;

        protected override float SecondUsePace => TwirlTicks / (float)Item.useTime;

        // Its frames are its fire (D-078): a crack that smoulders; with the coal in, it burns.
        public override int HeldFrame(Player player) => (hot ? 2 : 0) + (int)(Main.GameUpdateCount / 8 % 2);

        protected override float DamageFor(int shot) => hot ? HotShare : 1f;

        protected override bool SpecialFor(int shot) => hot;

        protected override bool Gesture(in StaffCast cast, int type)
        {
            if (cast.Right)
            {
                hot = true;
                cast.Cast<RifleTwirl>(cast.Player.MountedCenter, cast.Aim, TwirlShare);
            }

            return cast.Right;
        }

        protected override void ModifyBullet(Projectile bullet) => hot = false;

        public override GunFamily Family => GunFamily.Rifle;

        public override void SetDefaults()
        {
            SetGunDefaults(58, 26, ItemRarityID.Orange, shootSpeed: 16f, knockBack: 4f);
            Item.width = 74;
            Item.height = 34;
        }

        public override void OnBulletHit(Projectile bullet, NPC target, Player player, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, BurnTicks);

            if (IsSpecial(bullet) && bullet.owner == Main.myPlayer)
            {
                Projectile.NewProjectile(bullet.GetSource_FromThis(), bullet.Center, Vector2.Zero, ModContent.ProjectileType<HellBlast>(),
                    System.Math.Max(1, (int)(bullet.damage * BlastShare / HotShare)), hit.Knockback, player.whoAmI);
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaOrbGun", 1)
                .AddIngredient(ItemID.HellstoneBar, 10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

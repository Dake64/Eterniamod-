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
    // RIFLE, after Plantera (spectre bars). A spectral rifle whose bullets pass through walls: what
    // hides behind cover is still in its line. 0.92x the Venus Magnum (GunDps).
    //
    // WHO STAYS BEHIND (D-077, 2026-12-24): the right button leaves your ghost where you stand; it shoots when you do.
    // Again, and you change places with it, once (GunMoves.GhostGunner). 1.2x.
    public class SpectralShredder : GunnerGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public override Vector2 HeldGrip => new Vector2(23f, 29f);

        public override Vector2 HeldMuzzle => new Vector2(76f, 19f);

        public override float HeldRecoil => 0.12f;

        public override float HeldKickback => 3.0f;

        public override bool HeldTwoHanded => true;

        // Its own round (D-065); it converts its ammo: its signature is its round.
        public override int Round => ModContent.ProjectileType<PhantomRound>();

        public override bool ConvertsAmmo => true;

        public const int GhostTicks = 360;
        public const float GhostShare = 0.35f;
        public const float TradeReach = 1600f;
        public const int TradeStyle = TeleportationStyleID.RodOfDiscord;

        public override GunFamily Family => GunFamily.Rifle;

        private static GhostGunner GhostOf(Player player) => StaffSpell.Find<GhostGunner>(player)?.ModProjectile as GhostGunner;

        protected override bool SecondUse(Player player) => GhostOf(player) is not GhostGunner ghost ||
            !ghost.Spent && Vector2.Distance(ghost.Projectile.Center, player.Center) < TradeReach;

        protected override float SecondUsePace => 0.75f;

        // Its frames are its lantern (D-078): the soul in it flickers; when it is out with your ghost, it is dark.
        public override int HeldFrame(Player player) => GhostOf(player) != null ? 3 : (int)(Main.GameUpdateCount / 8 % 3);

        protected override bool Gesture(in StaffCast cast, int type)
        {
            GhostGunner ghost = GhostOf(cast.Player);

            if (!cast.Right)
            {
                ghost?.Echo(Main.MouseWorld, cast.Velocity.Length(), cast.Damage);
                return false;
            }

            if (ghost != null)
            {
                ghost.Trade();
            }
            else
            {
                cast.Cast<GhostGunner>(cast.Player.Center, Vector2.Zero, 1f, cast.Aim.ToRotation());
            }

            return true;
        }

        public override void SetDefaults()
        {
            SetGunDefaults(145, 24, ItemRarityID.Yellow, shootSpeed: 16f, knockBack: 4.5f);
            Item.width = 76;
            Item.height = 42;
        }

        protected override void ModifyBullet(Projectile bullet)
        {
            bullet.tileCollide = false;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ChlorophyteAutogun>(1)
                .AddIngredient(ItemID.SpectreBar, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

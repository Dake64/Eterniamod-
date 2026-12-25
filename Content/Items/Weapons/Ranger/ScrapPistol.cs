using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.GunMoves;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // PISTOL, the start (iron and wood). IT NEVER LASTS (D-077, 2026-12-24): eight rounds, and then it is only scrap to
    // throw. The right button throws it before that, and every round left in it makes it burst harder; the bits
    // fly home and are a pistol again (GunMoves.ThrownScrap). 0.86x the Flintlock Pistol fired to the last
    // round, 1.09x thrown whole (GunDps).
    public class ScrapPistol : GunnerGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public override Vector2 HeldGrip => new Vector2(13f, 25f);

        public override Vector2 HeldMuzzle => new Vector2(52f, 11f);

        public override float HeldRecoil => 0.3f;

        public override float HeldKickback => 4.0f;

        // Its own round (D-065); it keeps the ammo's effect: the ammo's bullet wears it.
        public override int Round => ModContent.ProjectileType<ScrapShot>();

        public const int Rounds = 8;

        // Thrown: what it is worth empty, what each round left adds, and the ticks until it is whole again.
        public const float ThrowShare = 2f;
        public const float RoundShare = 0.22f;
        public const int RebuildTicks = 44;
        public const float BurstReach = 52f;

        private int left = Rounds;
        private uint back;

        public override bool Ready(Player player) => Main.GameUpdateCount >= back;

        // Its frames are what is left in it (D-078): full, two thirds, one third, the last ones, none.
        public override int HeldFrame(Player player) => left <= 0 ? 4 : 3 - (left - 1) / 2;

        protected override bool SecondUse(Player player) => true;

        // (thrown empty, it takes no bullet)
        public override bool CanConsumeAmmo(Item ammo, Player player) => left > 0 && base.CanConsumeAmmo(ammo, player);

        // (asked before the use: the last round is still a shot)
        public override bool HeldQuiet(Player player) => left <= 0 && player.itemAnimation == 0 || base.HeldQuiet(player);

        protected override SoundStyle FireSound => left > 0 ? SoundID.Item11 : SoundID.Item1;

        protected override bool Gesture(in StaffCast cast, int type)
        {
            if (!cast.Right && left > 0)
            {
                left--;
                return false;
            }

            cast.Cast<ThrownScrap>(cast.From, cast.Aim * 13f - new Vector2(0f, 2f), ThrowShare + RoundShare * left, left);
            left = Rounds;
            back = Main.GameUpdateCount + RebuildTicks;
            return true;
        }

        public override GunFamily Family => GunFamily.Pistol;

        public override void SetDefaults()
        {
            SetGunDefaults(9, 13, ItemRarityID.White, shootSpeed: 12f, knockBack: 1.5f);
            Item.width = 52;
            Item.height = 36;
        }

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

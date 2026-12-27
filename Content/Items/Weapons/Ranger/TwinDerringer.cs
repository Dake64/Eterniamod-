using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // PISTOL, the first ores (silver). ONE IN EACH HAND (D-077, 2026-12-24): the left button is the left gun, the right
    // button the right one, two bullets each. Left, right, left, right: every shot from the other hand comes
    // sooner than the one before; the same hand twice, or a breath too long, and the rhythm is gone. 0.93x
    // the Flintlock Pistol from one hand, 1.21x in rhythm (GunDps).
    public class TwinDerringer : GunnerGun, IHeldWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public override Vector2 HeldGrip => new Vector2(11f, 19f);

        public override Vector2 HeldMuzzle => new Vector2(42f, 11f);

        public override float HeldRecoil => 0.35f;

        public override float HeldKickback => 3.0f;

        // Its own round (D-065); it keeps the ammo's effect: the ammo's bullet wears it.
        public override int Round => ModContent.ProjectileType<DerringerBall>();

        public const int RhythmMost = 5;
        public const float RhythmPace = 0.06f;
        public const int RhythmTicks = 40;

        private int rhythm;
        private bool lastRight;
        private uint lastAt;

        protected override int BulletsPerShot => 2;
        protected override float SpreadDegrees => 6f;

        public override GunFamily Family => GunFamily.Pistol;

        public bool HeldPair => true;

        // Its frames are its rhythm (D-078): the barrels warm up.
        public override int HeldFrame(Player player) => (rhythm + 1) / 2;

        protected override bool SecondUse(Player player) => true;

        public override bool SecondShoots => true;

        public override float UseSpeedMultiplier(Player player) => 1f + RhythmPace * rhythm;

        protected override bool Gesture(in StaffCast cast, int type)
        {
            bool other = cast.Right != lastRight && Main.GameUpdateCount - lastAt <= cast.Player.itemAnimationMax + RhythmTicks;
            rhythm = other ? System.Math.Min(RhythmMost, rhythm + 1) : 0;
            lastRight = cast.Right;
            lastAt = Main.GameUpdateCount;
            return false;
        }

        public override void HoldItem(Player player)
        {
            if (rhythm > 0 && player.itemAnimation == 0 && Main.GameUpdateCount - lastAt > player.itemAnimationMax + RhythmTicks)
            {
                rhythm = 0;
            }
        }

        public override void SetDefaults()
        {
            SetGunDefaults(7, 24, ItemRarityID.Blue, shootSpeed: 12f, knockBack: 2f);
            Item.width = 42;
            Item.height = 30;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ScrapPistol>(1)
                .AddIngredient(ItemID.FlintlockPistol, 1)
                .AddRecipeGroup("EterniaSilver", 6)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

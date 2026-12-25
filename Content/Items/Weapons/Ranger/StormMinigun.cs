using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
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
    // SUPPRESSION, dropped by the Martian Saucer. A true minigun: relentless volume. 0.87x the
    // Chain Gun by its bullets alone (GunDps).
    //
    // THE STORM (D-077, 2026-12-24): its barrels are slow to turn, and turning they gather a cloud over your head
    // (GunMoves.EyeOfTheStorm). It throws bolts where you aim, stronger as it grows; whole, letting go of the
    // gun brings all of it down at once. The right button turns the barrels without firing. 1.1x held, 1.2x
    // broken in time.
    public class StormMinigun : GunnerGun
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/GunslingerGuns.js.
        public override Vector2 HeldGrip => new Vector2(21f, 37f);

        public override Vector2 HeldMuzzle => new Vector2(82f, 21f);

        public override float HeldRecoil => 0.06f;

        public override float HeldKickback => 2.0f;

        public override bool HeldTwoHanded => true;

        // Its own round (D-065); it converts its ammo: its signature is its round.
        public override int Round => ModContent.ProjectileType<StormRound>();

        public override bool ConvertsAmmo => true;

        // The cloud: what a turn of the barrels adds to it (firing, or only turning), a bolt every so many
        // turns, its share, and all of it at once.
        public const float ChargePerShot = 0.025f;
        public const float ChargePerTurn = 0.045f;
        public const int BoltEvery = 12;
        public const float BoltShare = 1.5f;
        public const float BoltReach = 160f;
        public const float BreakShare = 14f;
        public const float BreakReach = 92f;
        public const int LetGoTicks = 12;

        // How fast they turn from rest.
        public const float ColdPace = 0.55f;

        private float spin;
        private uint turnedAt;

        protected override bool SecondUse(Player player) => true;

        public override float UseSpeedMultiplier(Player player) => ColdPace + (1f - ColdPace) * spin;

        // Its frames are its barrels (D-078): round, a step a shot.
        public override int HeldFrame(Player player) => (int)(turns % 4);

        private int turns;

        protected override bool Gesture(in StaffCast cast, int type)
        {
            spin = Main.GameUpdateCount - turnedAt > 30 ? 0f : System.Math.Min(1f, spin + 0.06f);
            turnedAt = Main.GameUpdateCount;
            turns++;

            var storm = (StaffSpell.Find<EyeOfTheStorm>(cast.Player) ?? cast.Cast<EyeOfTheStorm>(cast.Player.Top - new Vector2(0f, 80f), Vector2.Zero))?.ModProjectile as EyeOfTheStorm;
            storm?.Feed(cast.Right ? ChargePerTurn : ChargePerShot, !cast.Right, cast.Damage);

            if (cast.Right && turns % 5 == 0)
            {
                SoundEngine.PlaySound(SoundID.Item23 with { Volume = 0.3f, Pitch = 0.4f }, cast.From);
            }

            return cast.Right;
        }

        protected override float SpreadDegrees => 5f;

        public override GunFamily Family => GunFamily.Suppression;

        public override void SetDefaults()
        {
            SetGunDefaults(25, 4, ItemRarityID.Yellow, shootSpeed: 13f, knockBack: 1f);
            Item.width = 82;
            Item.height = 46;
        }
    }
}

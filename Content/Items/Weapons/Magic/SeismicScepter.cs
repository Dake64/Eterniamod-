using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;

using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Earth, Golem drop -- not craftable. UPHEAVAL: held, it burrows and swells; let go, a crown of rock comes
    // up under them (Mage.SeismicBulge, Mage.SeismicSpires). 136 damage since 2026-10-01: at 88 it was 0.6x the
    // Staff of Earth.
    public class SeismicScepter : ElementalStaff
    {
        public override int Element => 3;

        public override int Signature => ElementalSignature.Aftershock;

        // SOMETHING UNDER THE GROUND (D-077, 2026-12-24): held, it burrows along the floor to the cursor and
        // swells; let go, it comes up as a crown of rock (Mage.SeismicBulge, Mage.SeismicSpires), worth
        // the casts it took, three at most, and a little more for the wait.
        public const float MostCharge = 3f;
        public const float Reach = 640f;
        public const float Speed = 11f;
        public const float AwakenedShare = 0.4f;

        public static float ChargeBonus(float charge) => 1f + 0.05f * (charge - 1f);

        // (its hand closes on what it is about to pull up)
        public override int HeldFrame(Player player) => (int)((StaffSpell.Find<SeismicBulge>(player)?.ModProjectile as SeismicBulge)?.Charge ?? 0f);

        protected override bool Gesture(in StaffCast cast)
        {
            cast.Send<SeismicBulge>(SeismicBulge.Foot(cast.Player.Bottom + new Vector2(cast.Player.direction * 26f, -8f)), Vector2.Zero);
            return true;
        }

        public override void SetDefaults()
        {
            SetElementalDefaults(136, 28, 12, ItemRarityID.Yellow, 11f);
            Item.channel = true;
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 60;
            Item.height = 60;
        }

        // No recipe: dropped by Golem.
    }
}

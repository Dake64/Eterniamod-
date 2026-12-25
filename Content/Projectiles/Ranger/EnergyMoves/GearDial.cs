using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.GunMoves;

namespace Eternia.Content.Projectiles.Ranger.EnergyMoves
{
    // THE PULSE ACCELERATOR'S DIAL (D-077, 2026-12-25): over the head of the one who drives it, and on their screen alone. The needle
    // climbs with every shot; in the green, the right button changes up. The weapon keeps the count.
    public class GearDial : EnergyMove
    {
        private static readonly Color Lime = new Color(196, 255, 106);
        private static readonly Color Green = new Color(92, 226, 96);
        private static readonly Color Red = new Color(255, 78, 66);
        private static readonly Color Dim = new Color(52, 66, 58);
        private static readonly Color Dark = new Color(12, 18, 16);

        // The gears, five rows of three, a bit a cell.
        private static readonly int[] Digits = { 0b010110010010111, 0b111001111100111, 0b111001111001111, 0b101101111001001, 0b111100111001111 };

        private float shown;
        private int bright;

        protected override int Lasts => 90;

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => false;

        public void Flash() => bright = 12;

        protected override void Lives()
        {
            Projectile.Center = Owner.Top - new Vector2(0f, 32f * Owner.gravDir);
            bright = Math.Max(0, bright - 1);

            if (Mine && Owner.HeldItem.ModItem is PulseAccelerator gun && gun.Driving)
            {
                Projectile.timeLeft = Math.Max(Projectile.timeLeft, 30);
                shown = MathHelper.Lerp(shown, gun.Revs, 0.4f);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (!Mine || Owner.HeldItem.ModItem is not PulseAccelerator gun)
            {
                return false;
            }

            float fade = Math.Min(1f, Projectile.timeLeft / 16f);
            Vector2 at = Projectile.Center;
            const float From = MathHelper.Pi * 0.86f, Round = MathHelper.Pi * 1.28f;
            bool ready = gun.InGreen;
            ArtCells.Begin();
            ArtCells.Band(at, 15f, 20f, From, From + Round, (s, b) =>
                s >= PulseAccelerator.GreenFrom && s <= PulseAccelerator.GreenTo ? (ready ? Color.White : Green) : s > PulseAccelerator.GreenTo ? Red : s < shown ? Lime : Dim);
            Vector2 needle = (From + Round * MathHelper.Clamp(shown, 0f, 1f)).ToRotationVector2();
            ArtCells.Line(at + needle * 6f, at + needle * 17f, Color.White);

            // the gear it is in
            int digit = Digits[Math.Clamp(gun.Gear, 0, Digits.Length - 1)];

            for (int i = 0; i < 15; i++)
            {
                if ((digit >> (14 - i) & 1) == 1)
                {
                    ArtCells.Box(at + new Vector2(-3f + i % 3 * 2f, 2f + i / 3 * 2f), 1, 1, bright > 0 ? Color.White : Lime);
                }
            }

            ArtCells.End(Color.White, Dark, fade);
            return false;
        }
    }
}

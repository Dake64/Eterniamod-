using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.BowMoves
{
    // THE REVENITE LONGBOW'S DRAW (D-077, 2026-12-24): as wide as your arms go. All of it, and what leaves is not an
    // arrow but a stake (CarryingStake).
    public class ReveniteDraw : BowDraw
    {
        private bool ready;

        protected override float Full => ReveniteLongbow.DrawUses;

        protected override bool Holds(Item item) => item.ModItem is ReveniteLongbow;

        protected override void Goes()
        {
            if (Held && !ready && Drawn >= 1f)
            {
                ready = true;
                SoundEngine.PlaySound(SoundID.Item37 with { Volume = 0.5f, Pitch = -0.4f }, Shoulder);
                ParticleBursts.Ring(Head(16f), new Color(150, 240, 170), 30f, 5f, 14, 2);
            }

            // the metal groans while it bends
            if (Held && !ready && HeldTicks % 12 == 6)
            {
                SoundEngine.PlaySound(SoundID.Item32 with { Volume = 0.3f, Pitch = -0.5f + 0.5f * Drawn }, Shoulder);
            }
        }

        protected override void Looses()
        {
            if (Drawn >= 1f)
            {
                Send<CarryingStake>(Aim * ReveniteLongbow.StakeSpeed, ReveniteLongbow.StakeShare);
                return;
            }

            Loose(1f + 0.5f * Drawn, 0.9f + 0.4f * Drawn);
        }
    }
}

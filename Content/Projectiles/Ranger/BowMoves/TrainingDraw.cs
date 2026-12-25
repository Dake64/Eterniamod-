using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.BowMoves
{
    // THE TRAINING BOW'S STRING (D-077, 2026-12-24): the first thing a bow teaches. Let go at once and the arrow is
    // quick and light; wait for the string to CLICK and let go right then, and it bites. Past that your
    // arm tires, and the arrow goes by itself.
    public class TrainingDraw : BowDraw
    {
        protected override float Full => TrainingBow.ClickUses;

        protected override int AtLeast => 9;

        private int ClickAt => (int)(Beat * TrainingBow.ClickUses);

        protected override int AtMost => ClickAt + TrainingBow.ClickWindow + 6;

        protected override bool Holds(Item item) => item.ModItem is TrainingBow;

        private bool OnTheClick => HeldTicks >= ClickAt && HeldTicks <= ClickAt + TrainingBow.ClickWindow;

        protected override void Goes()
        {
            if (!Held || HeldTicks != ClickAt)
            {
                return;
            }

            SoundEngine.PlaySound(SoundID.MenuTick with { Volume = 0.9f, Pitch = 0.5f }, Shoulder);
            ShotFx.Twinkle(Head(14f), new Color(255, 236, 170), 4, 14);
        }

        protected override void Looses()
        {
            bool clicked = OnTheClick;
            Projectile arrow = Loose(clicked ? TrainingBow.ClickShare : Drawn >= 1f ? 1f : TrainingBow.EarlyShare + TrainingBow.EarlyGrowth * Drawn, clicked ? 1.5f : 0.7f + 0.3f * Drawn);

            if (clicked && arrow != null)
            {
                ParticleBursts.Sparks(Head(20f), new Color(255, 236, 170), 6, 3f, 14);
            }
        }
    }
}

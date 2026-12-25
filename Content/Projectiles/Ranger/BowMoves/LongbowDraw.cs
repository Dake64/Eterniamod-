using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Eternia.Content.Items.Weapons.Promotion;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.BowMoves
{
    // THREE BREATHS (D-077, 2026-12-24): the promoted Archer's Longbow is drawn with the breath. Stand still and
    // three come, one after another, and the arrow leaves with all of them in it; take a step and the
    // breath you were on is lost.
    public class LongbowDraw : BowDraw
    {
        private float air;

        protected override float Full => Longbow.Breaths * Longbow.BreathUses;

        protected override bool Holds(Item item) => item.ModItem is Longbow;

        // Breaths taken whole, one at least.
        private int Taken => Math.Clamp((int)(air + 0.001f), 0, Longbow.Breaths);

        public override float Drawn => Math.Min(1f, air / Longbow.Breaths);

        private bool Still => Math.Abs(Owner.velocity.X) < 0.6f && Math.Abs(Owner.velocity.Y) < 0.6f;

        protected override void Goes()
        {
            if (!Held)
            {
                return;
            }

            int before = Taken;
            air = Still ? Math.Min(Longbow.Breaths, air + 1f / (Beat * Longbow.BreathUses)) : Math.Max(before, air - 0.08f);

            if (Taken > before)
            {
                SoundEngine.PlaySound(SoundID.Item8 with { Volume = 0.25f + 0.12f * Taken, Pitch = -0.6f + 0.3f * Taken }, Shoulder);
                ParticleBursts.Ring(Head(16f), new Color(255, 226, 150), 26f + 8f * Taken, 4f, 14, 1);

                if (Taken == Longbow.Breaths)
                {
                    ShotFx.Twinkle(Head(22f), new Color(255, 244, 210), 6, 18);
                }
            }

            // the breath itself, a little cloud at the mouth
            if (!Main.dedServ && Still && HeldTicks % 22 == 6)
            {
                ParticleSystem.Spawn(new PixelParticle(Owner.MountedCenter + new Vector2(Owner.direction * 9f, -9f), new Vector2(Owner.direction * 0.5f, -0.25f), new Color(230, 240, 255), 26));
            }
        }

        protected override void Looses()
        {
            int breaths = Taken;
            Projectile arrow = Loose(Longbow.ShareOf(breaths), breaths == Longbow.Breaths ? 1.7f : 1f + 0.2f * breaths);

            if (arrow != null && breaths == Longbow.Breaths)
            {
                arrow.ArmorPenetration += Longbow.LastBreathArmorPen;
                arrow.penetrate = arrow.penetrate > 0 ? arrow.penetrate + 2 : arrow.penetrate;
                arrow.netUpdate = true;
            }
        }

        // The breaths, over the archer's head: a full one is a golden drop, the one being taken fills up.
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Held)
            {
                return false;
            }

            Vector2 at = Owner.Top + new Vector2(0f, -16f);
            ArtCells.Begin();

            for (int i = 0; i < Longbow.Breaths; i++)
            {
                float full = MathHelper.Clamp(air - i, 0f, 1f);
                Vector2 pip = at + new Vector2((i - (Longbow.Breaths - 1) / 2f) * 14f, -(float)Math.Sin((Age + i * 9) * 0.12f) * 1.5f);

                for (int y = -2; y <= 2; y++)
                {
                    int half = y == -2 ? 0 : y == 2 ? 0 : 1;

                    for (int x = -half; x <= half; x++)
                    {
                        bool lit = (2 - y) / 5f < full;
                        ArtCells.Dot(pip + new Vector2(x * 2f, y * 2f), lit ? (full >= 1f ? (x < 0 ? new Color(255, 250, 220) : new Color(255, 208, 96)) : new Color(178, 206, 236)) : new Color(58, 62, 84));
                    }
                }
            }

            ArtCells.End(Color.White, new Color(26, 22, 34));
            return false;
        }
    }
}

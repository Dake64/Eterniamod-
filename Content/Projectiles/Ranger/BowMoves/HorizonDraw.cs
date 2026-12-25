using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.BowMoves
{
    // THE ETERNAL HORIZON'S DRAW (D-077, 2026-12-24): while it is held the bow grows out of itself, light on light,
    // until it stands taller than its archer. Whole, one shot is a line from one side of the sky to the other
    // (HorizonCut). Before that it is an arrow, the heavier the longer it was held.
    public class HorizonDraw : BowDraw
    {
        private static readonly Color Gold = new Color(255, 232, 160);
        private static readonly Color[] Classes = { new Color(236, 74, 74), new Color(94, 226, 124), new Color(104, 160, 255), new Color(206, 122, 255) };

        private bool ready;

        protected override float Full => EternalHorizon.DrawUses;

        protected override bool Holds(Item item) => item.ModItem is EternalHorizon;

        protected override void Goes()
        {
            if (!Held)
            {
                return;
            }

            Lighting.AddLight(Head(20f), 0.9f * Drawn, 0.8f * Drawn, 0.5f * Drawn);

            // the four Souls come to it
            if (!Main.dedServ && HeldTicks % 4 == 0)
            {
                Vector2 head = Head(18f), from = head + Main.rand.NextVector2CircularEdge(70f, 70f);
                ParticleSystem.Spawn(new PixelParticle(from, (head - from) / 22f, Classes[HeldTicks / 4 % 4], 22));
            }

            if (!ready && Drawn >= 1f)
            {
                ready = true;
                SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.8f, Pitch = -0.2f }, Shoulder);
                ParticleBursts.Ring(Head(16f), Gold, 90f, 10f, 18, 3);
            }
        }

        protected override void Looses()
        {
            if (Drawn >= 1f)
            {
                Send<HorizonCut>(Aim, EternalHorizon.CutShare);
                return;
            }

            Loose(1f + EternalHorizon.HeldGrowth * Math.Max(0f, Uses - 1f), 1f + 0.4f * Drawn);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (!Held || Drawn < 0.12f)
            {
                return false;
            }

            float grown = (Drawn - 0.12f) / 0.88f;
            Vector2 at = Head(6f);
            float aim = Aim.ToRotation();
            float pulse = 1f + 0.03f * (float)Math.Sin(Age * 0.3f);

            // three bows of light, one inside another, and the string of the biggest
            ArtCells.Begin();

            for (int i = 0; i < 3; i++)
            {
                float mine = MathHelper.Clamp(grown * 3f - i, 0f, 1f);

                if (mine <= 0f)
                {
                    continue;
                }

                float radius = (34f + i * 24f) * pulse, half = 1.12f * mine;
                Vector2 middle = at - Aim * (radius * 0.55f);
                Color hue = i == 0 ? Gold : i == 1 ? Color.Lerp(Gold, Classes[2], 0.35f) : Color.Lerp(Gold, Classes[3], 0.4f);
                ArtCells.Band(middle, radius - 5f + i, radius, aim - half, aim + half, (along, across) =>
                {
                    float thin = 1f - (float)Math.Pow(Math.Abs(along * 2f - 1f), 3);
                    return across < 1f - thin ? Color.Transparent : Glow(across > 0.66f ? Color.White : hue, (0.9f - i * 0.18f) * mine);
                });

                Vector2 up = middle + (aim - half).ToRotationVector2() * (radius - 2f), down = middle + (aim + half).ToRotationVector2() * (radius - 2f);
                Vector2 nock = middle - Aim * (6f + 14f * mine);
                ArtCells.Line(up, nock, Glow(hue, 0.5f * mine));
                ArtCells.Line(down, nock, Glow(hue, 0.5f * mine));
            }

            // the line it is going to draw
            if (grown >= 1f)
            {
                for (int s = 30; s < 420; s += 2)
                {
                    if ((s + Age * 6) % 40 < 18)
                    {
                        ArtCells.Dot(at + Aim * s, Glow(Gold, 0.5f * (1f - s / 420f)));
                    }
                }
            }

            ArtCells.End(Color.White, Color.Transparent);
            return false;
        }
    }
}

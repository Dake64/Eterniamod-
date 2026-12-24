using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Fighter;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Fighter.Moves
{
    // THE EXACT FLASH of the Hallowed Knuckles (D-077): the punch thrown in the instant the fist glints.
    // Light breaks where it lands -- a crack in the air, black at its heart -- and each one in a row
    // breaks it wider.
    //
    // own: how many came before it in the row (0 to MostChain).
    public class ExactFlash : FistMove
    {
        private static readonly Color Gold = new Color(255, 214, 92);
        private static readonly Color Rose = new Color(255, 142, 196);
        private static readonly Color Night = new Color(34, 12, 40);

        private Vector2 at;
        private bool landed;

        protected override bool Wields(Item item) => item.ModItem is HallowedKnuckles;

        protected override void Start() => SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.2f }, Owner.Center);

        protected override void Move()
        {
            float deep = Math.Max(0f, Thrust(0.04f, 0.18f, 0.7f, 7f));
            Reach = MathHelper.Lerp(14f, HallowedKnuckles.FlashReach - 22f, deep);
            OtherHand = Shoulder + new Vector2(-Facing * 5f, 1f);
            OtherAngle = Aim;
            Lean = 0.26f * deep;
        }

        protected override bool Cuts => T >= 0.08f && T <= 0.45f;

        protected override float Width => 30f;

        protected override int StopTicks(NPC.HitInfo hit) => 5 + Own / 2;

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            Vector2 where = Vector2.Clamp(Point, target.TopLeft, target.BottomRight);
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.35f + 0.06f * Own, Pitch = 0.55f }, where);
            SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.35f, Pitch = 0.1f + 0.14f * Own }, where);
            ParticleBursts.Ring(where, Gold, 6f, 44f + 7f * Own, 14, 2);
            ShotFx.Shards(where, Rose, 6 + 2 * Own, 5f, 0.05f, 26);
            ShotFx.Shards(where, Gold, 6 + 2 * Own, 4f, 0.05f, 30);
            ShotFx.Punch(where, 2.4f + 0.5f * Own, 9);
        }

        protected override void DrawMove(Color light)
        {
            DrawOther(light);

            // (every client sees where the blow was when it stopped being one)
            if (!landed && T >= 0.12f)
            {
                landed = true;
                at = Point;
            }

            if (landed)
            {
                float open = EaseOut(Span(0.12f, 0.3f)), fade = 1f - Span(0.55f, 1f);
                int rays = 5 + Own;
                float size = (34f + 9f * Own) * open;
                ArtCells.Begin();

                for (int layer = 0; layer < 3; layer++)
                {
                    Color colour = layer == 0 ? Gold : layer == 1 ? Rose : Night;
                    int width = 4 - layer;

                    for (int i = 0; i < rays; i++)
                    {
                        // a crooked crack: three straight pieces, the same ones for its three layers
                        float way = Aim + MathHelper.TwoPi * (i + 0.35f * (float)Math.Sin(i * 7.3f + Own)) / rays;
                        float length = size * (0.7f + 0.5f * Math.Abs((float)Math.Sin(i * 3.1f + 1f)));
                        Vector2 from = at;

                        for (int k = 1; k <= 3; k++)
                        {
                            Vector2 to = at + (way + 0.32f * (float)Math.Sin(i * 5.7f + k * 2.9f)).ToRotationVector2() * (length * k / 3f);
                            ArtCells.Line(from, to, colour, Math.Max(1, width - (k - 1)));
                            from = to;
                        }
                    }
                }

                ArtCells.Dot(at, Color.White, 5);
                ArtCells.End(Color.White, Color.Transparent, fade);
                ShotFx.Flare(at, Gold, 6 + 2 * Own, fade * 0.8f);
            }

            DrawPunch(Hand + Aim.ToRotationVector2() * Reach * 0.75f, Aim, Color.White * (1f - Span(0.3f, 0.7f)));
            DrawGauntlet(Hand, Angle, light);
        }
    }
}

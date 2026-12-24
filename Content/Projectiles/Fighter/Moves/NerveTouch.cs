using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Fighter;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Fighter.Moves
{
    // A TOUCH of the Plaguebringer Fists (D-077): two stiff fingers, in and out, each at a place of its
    // own. It hurts little; it lights a point (PressurePoints).
    //
    // own: which of the five it is. Foe: whoever it touches (nobody else is).
    public class NerveTouch : FistMove
    {
        private static readonly Color Sick = new Color(178, 255, 92);

        protected override bool Wields(Item item) => item.ModItem is PlaguebringerFists;

        // (its owner's client, as it is made)
        public void Take(int npc)
        {
            Foe = npc;
            Projectile.netUpdate = true;
        }

        protected override void Start() => SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.5f + 0.06f * Own, Volume = 0.6f }, Owner.Center);

        protected override void Move()
        {
            // one hand, then the other, each to its own place on the foe
            bool odd = (Own & 1) == 1;
            Vector2 to = Held is NPC foe ? PressurePoints.At(foe, Own % PressurePoints.Points) - Shoulder : Aim.ToRotationVector2() * PlaguebringerFists.TouchReach;
            float deep = T < 0.35f ? EaseOut(T / 0.35f) : 1f - EaseOut(Span(0.5f, 1f)) * 0.8f;
            float way = to.ToRotation();
            Vector2 near = Shoulder + (Aim - Facing * 0.5f).ToRotationVector2() * 7f;
            Vector2 far = Shoulder + way.ToRotationVector2() * (6f + 9f * deep);
            Angle = way;
            Reach = 12f + Math.Max(8f, to.Length() - 27f) * deep;
            Hand = far;
            OtherHand = odd ? near : Shoulder + new Vector2(Facing * 4f, 2f);
            OtherAngle = Aim - Facing * 0.3f;
            Lean = 0.12f * deep;
        }

        protected override bool Cuts => T <= 0.6f;

        protected override float Width => 26f;

        protected override int StopTicks(NPC.HitInfo hit) => 0;

        public override bool? CanHitNPC(NPC target) => target.whoAmI == Foe ? null : false;

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            if (target.life > 0)
            {
                PressurePoints.Touch(Owner, target, Math.Max(1, (int)(Projectile.damage / PlaguebringerFists.TouchDamage * PlaguebringerFists.BurstDamage + 0.5f)));
            }
        }

        protected override void DrawMove(Color light)
        {
            DrawOther(light);
            DrawGauntlet(Hand, Angle, light);

            // the two fingers go further than the arm: two needles of light
            float fade = 1f - Span(0.35f, 0.9f);

            if (fade > 0f)
            {
                Vector2 way = Angle.ToRotationVector2(), side = new Vector2(-way.Y, way.X);
                ArtCells.Begin();

                for (int i = -1; i <= 1; i += 2)
                {
                    ArtCells.Line(Hand + way * 14f + side * (i * 3f), Hand + way * Reach + side * (i * 1.5f), new Color(Sick.R, Sick.G, Sick.B, 90), 1);
                }

                ArtCells.Dot(Hand + way * Reach, Color.White, 2);
                ArtCells.End(Color.White, Color.Transparent, fade);
            }
        }
    }
}

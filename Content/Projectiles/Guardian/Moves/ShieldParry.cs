using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Guardian;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Guardian.Moves
{
    // PARRY (the Training Shield, D-077). own Snap: the shield snapped forward, for the few ticks in which a
    // blow would be turned (ShieldMovePlayer.OpenParry). own Turned: it was; the shield rings, the arm
    // sweeps the blow aside, and what it carried leaves as a crescent (ParryCrescent).
    public class ShieldParry : ShieldMove
    {
        public const int Snap = 0, Turned = 1;

        private static readonly Color Gold = new Color(255, 214, 110);

        private bool Won => (int)Projectile.ai[0] == Turned;

        protected override void Start()
        {
            if (!Won)
            {
                SoundEngine.PlaySound(SoundID.Item1 with { Volume = 0.5f, Pitch = 0.7f }, Owner.Center);
                return;
            }

            // the bell of it: heard and seen by all
            SoundEngine.PlaySound(SoundID.NPCHit4 with { Volume = 1f, Pitch = 0.5f }, Owner.Center);
            SoundEngine.PlaySound(SoundID.Item37 with { Volume = 0.8f, Pitch = 0.35f }, Owner.Center);

            if (Main.dedServ)
            {
                return;
            }

            ParticleBursts.Flash(Point, Gold, 1, 4, 8);
            ParticleBursts.Ring(Point, Gold, 8f, 78f, 18, 3);
            ParticleBursts.Sparks(Point, Gold, 26, 7f, 26);
            ShotFx.Twinkle(Point, Color.White, 9, 16);
            ShotFx.Punch(Owner.Center, 5f, 10);
        }

        protected override void Move()
        {
            float push = Won ? 1f - 0.5f * Span(0.3f, 1f) : EaseOut(Span(0f, 0.2f)) * (1f - Span(0.66f, 1f));
            float swept = Won ? EaseOut(Span(0f, 0.45f)) : 0f;
            Angle = Ahead();
            Hand = Shoulder + (Angle - Facing * 0.9f * swept).ToRotationVector2() * (8f + 13f * push);
            Reach = 6f;
            Lean = Won ? 0.16f * (1f - Span(0.5f, 1f)) : 0.06f * push;
        }

        protected override bool Cuts => false;

        protected override void DrawMove(Color light)
        {
            float swept = Won ? EaseOut(Span(0f, 0.45f)) : 0f;
            DrawShield(Hand, Upright(Angle) - Facing * 0.7f * swept, light, Won ? 3 : -1);

            // the edge that catches the blow, lit while it would
            float lit = Won ? 1f - Span(0.2f, 0.9f) : Age <= TrainingShield.ParryTicks ? 1f : 0f;

            if (lit > 0f)
            {
                float at = Angle - Facing * 0.7f * swept;
                ArtCells.Begin();
                ArtCells.Band(Hand, Half + 2f, Half + (Won ? 12f : 6f), at - 0.95f, at + 0.95f, (t, a) =>
                    (a < 0.4f ? Color.White : Gold) * (lit * (float)Math.Sin(t * MathHelper.Pi) * (Won ? 1f : 0.8f)));
                ArtCells.End(Color.White, Color.Transparent);
            }
        }
    }
}

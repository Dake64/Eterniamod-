using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Curses
{
    // THE HAMMER (D-077, 2026-12-24): the Initiate's Grimoire's right click. It rises over a foe with nails in it, however
    // far, and comes down: every nail goes in to the head. ai[1] the foe's index plus one, ai[2] how many.
    public class HexHammer : CurseSpell
    {
        private const int Falls = 13;               // the tick it starts down
        private const int Lands = Falls + 4;
        private const float Handle = 60f;

        private static readonly Color[] Wood = { new Color(226, 190, 255), new Color(150, 92, 206), new Color(88, 40, 138), new Color(30, 10, 54) };

        private int side;

        protected override int Lasts => Lands + 16;

        protected override int Size => 40;

        private float Down => MathHelper.Clamp((Age - Falls) / (float)(Lands - Falls), 0f, 1f);

        // From over the shoulder to flat on the foe.
        private float Turn => MathHelper.Lerp(-2.15f - 0.35f * (float)Math.Sin(MathHelper.Clamp(Age / (float)Falls, 0f, 1f) * MathHelper.PiOver2), -0.06f, Down * Down);

        protected override void Begins()
        {
            NPC foe = FoeOf(State);
            side = (foe?.Center.X ?? Projectile.Center.X) < Owner.Center.X ? -1 : 1;
            SoundEngine.PlaySound(SoundID.Item1 with { Volume = 0.8f, Pitch = -0.5f }, Projectile.Center);
        }

        protected override void Lives()
        {
            NPC foe = FoeOf(State);

            if (foe != null && Age <= Lands)
            {
                Projectile.Center = foe.Center;
            }

            Lighting.AddLight(Projectile.Center, 0.4f, 0.2f, 0.6f);

            if (Age != Lands)
            {
                return;
            }

            if (Mine && foe != null)
            {
                HexNail.Sink(Owner, foe);
            }

            SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Volume = 0.8f, Pitch = 0.2f }, Projectile.Center);
            SoundEngine.PlaySound(SoundID.Tink with { Volume = 0.9f, Pitch = -0.6f }, Projectile.Center);
            ParticleBursts.Flash(Projectile.Center, CurseArt.Violet[1], 1, 4, 10);
            ParticleBursts.Ring(Projectile.Center, CurseArt.Violet[1], 8f, 34f + 8f * Third, 16, 2);
            ParticleBursts.Sparks(Projectile.Center, CurseArt.Violet[0], 6 + 3 * (int)Third, 6f, 22);
            ShotFx.Punch(Projectile.Center, 1.2f + 0.5f * Third, 9);
        }

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanDamage() => Age is >= Lands and <= Lands + 2 ? null : false;

        public override bool? CanHitNPC(NPC target) => target.whoAmI == (int)State - 1 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => true;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= Third * InitiatesGrimoire.SinkShare;
            modifiers.HitDirectionOverride = side == 0 ? 1 : side;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            NPC foe = FoeOf(State);
            float seen = Math.Min(1f, Age / 6f) * MathHelper.Clamp((Lasts - Age) / 9f, 0f, 1f);
            float top = Math.Min(20f, (foe?.height ?? 40) * 0.3f);
            Vector2 grip = Projectile.Center + new Vector2(-side * Handle, -top);
            Vector2 way = Turn.ToRotationVector2() * new Vector2(side, 1f), across = way.RotatedBy(MathHelper.PiOver2);
            Vector2 head = grip + way * Handle;

            ArtCells.Begin();
            ArtCells.Strip(head - across * 24f, across, 48f, 15f, (s, b) =>
            {
                // two faces with a band round each, the seal of the hex between them
                float end = Math.Min(s, 48f - s), a = Math.Abs(b);

                if (a > (end < 9f ? 15f : 12f))
                {
                    return Color.Transparent;
                }

                if (end is > 9f and < 12f)
                {
                    return Wood[3];
                }

                float ring = (float)Math.Sqrt((s - 24f) * (s - 24f) + b * b);

                if (ring is > 4f and < 7f || ring < 1.8f)
                {
                    return Wood[0];
                }

                return end < 3f ? Wood[0] : b < -4f ? Wood[1] : b < 6f ? Wood[2] : Wood[3];
            });
            ArtCells.Strip(grip - way * 16f, way, Handle + 4f, 3.4f, (s, b) => s % 14f < 3f ? Wood[3] : b < 0f ? Wood[1] : Wood[2]);
            ArtCells.End(Color.White, Wood[3], seen * 0.94f);

            // the arc it comes down by
            if (Down is > 0f and < 1f || Age - Lands is >= 0 and < 5)
            {
                float fade = Age < Lands ? 0.75f : 0.75f - (Age - Lands) * 0.15f;
                float from = -2.2f, to = Turn;
                ArtCells.Begin();
                ArtCells.Band(grip, Handle - 14f, Handle + 14f, side > 0 ? from : MathHelper.Pi - from, side > 0 ? to : MathHelper.Pi - to,
                    (t, o) => t < 0.35f || Math.Abs(o - 0.5f) > 0.5f * t ? Color.Transparent : t > 0.8f ? Glow(CurseArt.Violet[1], 0.7f) : Glow(CurseArt.Violet[2], 0.6f));
                ArtCells.End(Color.White, Color.Transparent, fade);
            }

            return false;
        }
    }
}

using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Warrior;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Finishers;

namespace Eternia.Content.Projectiles.Warrior.Moves
{
    // THE MOLTEN GUTRIPPER IS FORGED IN THE HAND (D-077): a click cuts; held, it is raised overhead and
    // HEATS -- red, orange, white. Let go while it is white and it comes down splitting the ground
    // (MoltenFissure). Wait too long and it cools: the smith's timing, not the longest wait, is what
    // hits.
    //
    // ai[0]: 1 when a plain cut goes up. localAI[1] on every client: how long it has heated.
    public class HeatedCut : HeldMove
    {
        private const float Raised = 0.14f;

        private static readonly Color Red = new Color(255, 60, 30);
        private static readonly Color Orange = new Color(255, 150, 40);
        private static readonly Color White = new Color(255, 244, 214);

        private bool falls;         // it was heated, and comes down
        private bool passed;        // the button was up when it was raised: it is only a cut

        private int Heat => (int)Projectile.localAI[1];
        private MoltenGutripper.Glow Colour => MoltenGutripper.GlowAt(Heat);

        protected override bool Wields(Item item) => item.ModItem is MoltenGutripper;

        protected override Button Listens => Button.Left;

        protected override bool Waits => Pressed && T >= Raised && !falls && !passed && Heat < MoltenGutripper.ColdAt + 30;

        protected override void Start()
        {
            SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.25f, PitchVariance = 0.08f }, Owner.Center);
        }

        protected override void Move()
        {
            Reach = SwordReach;

            if (Waits)
            {
                int was = (int)Colour;
                Projectile.localAI[1]++;

                if ((int)Colour != was)
                {
                    Turned();
                }

                // it aims where the cursor is while it waits
                if (Projectile.owner == Main.myPlayer && Heat % 6 == 0)
                {
                    Projectile.ai[2] = (Main.MouseWorld - Shoulder).ToRotation();
                    Projectile.netUpdate = true;
                }

                Angle = -MathHelper.PiOver2 - Facing * (0.55f + 0.02f * (float)Math.Sin(Heat * 0.9f) * Math.Min(1f, Heat / 40f));
                Hand = Shoulder + new Vector2(-Facing * 3f, -13f);
                return;
            }

            if (Heat < MoltenGutripper.HeatFrom)
            {
                passed = T >= Raised;
                bool up = Projectile.ai[0] > 0f;
                Cut(up ? 1.4f : -2f, up ? -1.9f : 1.4f, Raised);
                return;
            }

            falls = true;
            float down = EaseOut(Span(Raised, 0.5f));
            float level = Facing > 0 ? 0f : MathHelper.Pi;
            float end = level + Facing * MathHelper.Clamp(MathHelper.WrapAngle(Aim - level) * Facing + 0.5f, -0.6f, 1.15f);
            float start = -MathHelper.PiOver2 - Facing * 0.55f;
            Angle = start + Facing * MathHelper.WrapAngle((end - start) * Facing) * down;
            Hand = Shoulder + Vector2.Lerp(new Vector2(-Facing * 3f, -13f), Angle.ToRotationVector2() * 13f, down);
        }

        // The steel changes colour: a chime for each, and the white one plain to hear.
        private void Turned()
        {
            switch (Colour)
            {
                case MoltenGutripper.Glow.Orange:
                    SoundEngine.PlaySound(SoundID.Item34 with { Pitch = 0.2f, Volume = 0.4f }, Owner.Center);
                    break;
                case MoltenGutripper.Glow.White:
                    SoundEngine.PlaySound(SoundID.Item37 with { Pitch = 0.5f, Volume = 0.7f }, Owner.Center);

                    if (!Main.dedServ)
                    {
                        ShotFx.Twinkle(Point, White, 7, 16);
                        ParticleBursts.Sparks(Point, Orange, 12, 4f, 20);
                    }

                    break;
                case MoltenGutripper.Glow.Cooled:
                    SoundEngine.PlaySound(SoundID.LiquidsWaterLava with { Volume = 0.5f }, Owner.Center);

                    if (!Main.dedServ)
                    {
                        ParticleBursts.Puff(Point, new Color(190, 190, 196), 8, 40);
                    }

                    break;
            }
        }

        protected override bool Cuts => !Waits && T >= Raised && T <= 0.8f;

        protected override float Width => falls ? 34f : 24f;

        protected override int StopTicks(NPC.HitInfo hit) => falls && Colour == MoltenGutripper.Glow.White ? 6 : 2;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);

            if (falls)
            {
                modifiers.SourceDamage *= MoltenGutripper.HeatDamage(Heat);
                modifiers.Knockback *= Colour == MoltenGutripper.Glow.White ? 1.8f : 1.2f;
            }
        }

        protected override void Effects()
        {
            Color glow = Colours();
            Lighting.AddLight(Point, glow.ToVector3() * (0.2f + 0.5f * Math.Min(1f, Heat / 45f)));

            if (Waits && Main.rand.NextBool(Colour == MoltenGutripper.Glow.White ? 1 : 3))
            {
                Vector2 at = Hand + Angle.ToRotationVector2() * Main.rand.NextFloat(24f, Reach);
                ParticleSystem.Spawn(new PixelParticle(at, new Vector2(Main.rand.NextFloat(-0.5f, 0.5f), -Main.rand.NextFloat(0.8f, 2.2f)), glow, 24));
            }

            // the white blow lands, foe or no foe
            if (falls && Colour == MoltenGutripper.Glow.White && Reaches(0.42f))
            {
                ShotFx.Punch(Point, 3f, 9);

                if (Projectile.owner == Main.myPlayer)
                {
                    MoltenGutripper.Split(Owner, Projectile, Point);
                }
            }
        }

        private Color Colours()
        {
            if (Heat >= MoltenGutripper.ColdAt)
            {
                return Color.Lerp(Orange, new Color(120, 60, 50), MathHelper.Clamp((Heat - MoltenGutripper.ColdAt) / 20f, 0f, 1f));
            }

            return Heat < MoltenGutripper.OrangeAt
                ? Red
                : Heat < MoltenGutripper.WhiteAt
                    ? Color.Lerp(Red, Orange, (Heat - MoltenGutripper.OrangeAt) / (float)(MoltenGutripper.WhiteAt - MoltenGutripper.OrangeAt) + 0.4f)
                    : White;
        }

        protected override void DrawMove(Color light)
        {
            float hot = MathHelper.Clamp(Heat / (float)MoltenGutripper.WhiteAt, 0f, 1f);
            Color glow = Colours();
            Color added = new Color(glow.R, glow.G, glow.B, 0);

            if (falls && Cuts)
            {
                DrawGhosts(glow, 5, 0.2f, 0.5f * hot);
            }

            DrawSword(Color.Lerp(light, Color.White, hot));

            if (Heat > 0)
            {
                DrawSword(added, opacity: 0.25f + 0.55f * hot);

                if (Colour == MoltenGutripper.Glow.White)
                {
                    DrawSword(added, opacity: 0.5f);
                    ShotFx.Halo(Hand + Angle.ToRotationVector2() * Reach * 0.65f, Orange, 3, 0.45f);
                }
            }
        }
    }
}

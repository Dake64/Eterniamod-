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
    // THE SERRATED IRON BLADE IS A SAW (D-077). A click cuts, down and up in turn. Hold it and the cut
    // stops in the foe: the teeth run, biting again and again, the whole blade shaking; let go and it is
    // TORN out, opening the wound.
    //
    // ai[0]: 1 when this cut goes up.
    public class SawBite : HeldMove
    {
        private const float Stuck = 0.42f;          // where along the cut the saw stays

        // where the sprite's teeth are (tools/weapons/SerratedIronBlade.js), in pixels from the hand
        private const float TeethFrom = 12f;
        private const float TeethOut = 7.5f;
        private const float ToothPitch = 8.2f;

        private static readonly Color Tooth = new Color(232, 234, 240);
        private static readonly Color Gore = new Color(206, 36, 44);

        private int sawn;           // ticks it has been sawing
        private bool torn;
        private bool passed;        // the button was up when the saw would have stuck: it is only a cut

        protected override bool Wields(Item item) => item.ModItem is SerratedIronBlade;

        protected override Button Listens => Button.Left;

        private bool Rising => Projectile.ai[0] > 0f;

        protected override bool Waits => Pressed && T >= Stuck && !torn && !passed;

        protected override void Start()
        {
            SoundEngine.PlaySound(SoundID.Item1 with { Pitch = Rising ? 0.15f : 0f, PitchVariance = 0.1f }, Owner.Center);
        }

        protected override void Move()
        {
            if (T < Stuck || (sawn == 0 && !Waits))
            {
                passed = T >= Stuck;
                // a plain cut, if nobody holds it
                Cut(Rising ? 1.4f : -1.9f, Rising ? -1.8f : 1.4f, 0.12f);
                return;
            }

            Reach = SwordReach;

            if (Waits)
            {
                sawn++;

                if (sawn % SerratedIronBlade.SawTicks == 0)
                {
                    Again();
                }

                // it follows the cursor, slowly, and kicks back and forth
                if (Projectile.owner == Main.myPlayer)
                {
                    float wish = (Main.MouseWorld - Shoulder).ToRotation();
                    float turn = MathHelper.WrapAngle(wish - Aim);
                    Projectile.ai[2] = Aim + MathHelper.Clamp(turn, -0.05f, 0.05f);

                    if (sawn % 6 == 0)
                    {
                        Projectile.netUpdate = true;
                    }
                }

                Angle = Aim + (float)Math.Sin(sawn * 1.9f) * 0.035f;
                Hand = Shoulder + Aim.ToRotationVector2() * (12f + (float)Math.Sin(sawn * 1.3f) * 3f);
                return;
            }

            if (!torn)
            {
                torn = true;
                Again();
                SoundEngine.PlaySound(SoundID.Item71 with { Pitch = -0.1f, Volume = 0.8f }, Owner.Center);
            }

            // torn out: up and back over the shoulder
            float pull = EaseOut(Span(Stuck, 0.95f));
            Angle = Aim - Facing * 1.9f * pull;
            Hand = Shoulder + Angle.ToRotationVector2() * MathHelper.Lerp(14f, 5f, pull);
        }

        protected override bool Cuts => torn ? T <= 0.75f && SerratedIronBlade.Tear(sawn) > 0f : T >= 0.12f;

        protected override float Width => 24f;

        // Only the cut and the tear carry the wound that does not close; a tooth just bites.
        protected override bool Bites(NPC target) => sawn == 0 || torn;

        protected override int StopTicks(NPC.HitInfo hit) => sawn > 0 && !torn ? 0 : 2;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);

            if (torn)
            {
                modifiers.SourceDamage *= SerratedIronBlade.Tear(sawn);
            }
            else if (sawn > 0)
            {
                modifiers.SourceDamage *= SerratedIronBlade.SawDamage;
                modifiers.Knockback *= 0f;
                modifiers.ArmorPenetration += SerratedIronBlade.SawPierce;
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            Vector2 at = Vector2.Clamp(Hand + Angle.ToRotationVector2() * Reach * 0.7f, target.TopLeft, target.BottomRight);
            ShotFx.Shards(at, Gore, torn ? 12 : 3, torn ? 4.5f : 2.4f, 0.25f, 30, glowing: false);

            if (torn)
            {
                ShotFx.Punch(at, 2.5f, 8);
            }
        }

        protected override void Effects()
        {
            if (!Waits)
            {
                return;
            }

            if (sawn % 9 == 1)
            {
                SoundEngine.PlaySound(SoundID.Item22 with { Pitch = 0.25f, Volume = 0.32f, PitchVariance = 0.1f }, Owner.Center);
            }

            // sparks off the running teeth
            if (sawn % 2 == 0)
            {
                Vector2 way = Angle.ToRotationVector2();
                ShotFx.Cone(Hand + way * Main.rand.NextFloat(24f, Reach), way.RotatedBy(Facing * 1.2f), new Color(255, 190, 110), 1, 3f, 0.4f, 9);
            }
        }

        protected override void DrawMove(Color light)
        {
            DrawSword(light);

            if (sawn == 0 || torn)
            {
                return;
            }

            // the teeth are the sprite's own; while it saws, a glint and a drop run along their points
            Vector2 along = Angle.ToRotationVector2();
            Vector2 edge = along.RotatedBy(Facing * MathHelper.PiOver2) * TeethOut * Projectile.scale;
            float run = sawn * 2.2f % ToothPitch;
            ArtCells.Begin();

            for (int i = 0; i < 5; i++)
            {
                ArtCells.Dot(Hand + along * (TeethFrom + run + i * ToothPitch) + edge, (i + sawn / 4) % 2 == 0 ? Gore : Tooth);
            }

            ArtCells.End(light, Color.Transparent);
        }
    }
}

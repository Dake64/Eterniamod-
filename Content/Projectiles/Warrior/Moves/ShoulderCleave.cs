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
    // THE SANGUINE CLEAVER IS A GUILLOTINE (D-077): its left click is a wide cut, turned over at each end.
    // The right click, held, rests it on the shoulder and the body winds up behind it -- three steps,
    // each heard and seen -- and letting go brings the whole weight down: a wave of blood along the
    // floor (Finishers.BloodWave), and from the third step the guillotine itself (SanguineGuillotine).
    //
    // ai[0]: 0 and 1 the wide cuts, 2 the shoulder. localAI[1] on every client: how long it has wound up.
    public class ShoulderCleave : HeldMove
    {
        public const int Shoulder0 = 2;

        private const float Set = 0.2f;

        private static readonly Color Blood = new Color(235, 40, 55);
        private static readonly Color Deep = new Color(120, 14, 26);

        private int Wound => (int)Projectile.localAI[1];
        private bool Heavy => (int)Projectile.ai[0] == Shoulder0;
        private int Step => SanguineCleaver.StepAt(Wound);

        protected override bool Wields(Item item) => item.ModItem is SanguineCleaver;

        protected override Button Listens => Heavy ? Button.Right : Button.None;

        // It can be carried on the shoulder as long as they like.
        protected override bool Waits => Heavy && Pressed && T >= Set;

        protected override void Start()
        {
            if (!Heavy)
            {
                SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.45f, PitchVariance = 0.06f }, Owner.Center);
            }
        }

        protected override void Move()
        {
            if (!Heavy)
            {
                bool back = Projectile.ai[0] > 0f;
                Cut(back ? 1.7f : -2.3f, back ? -2.2f : 1.7f, 0.24f, 0.95f, 10f);
                return;
            }

            Reach = SwordReach;
            float rest = -MathHelper.PiOver2 - Facing * 1.15f;      // lying back over the shoulder

            if (Waits || T < Set)
            {
                if (Waits)
                {
                    int was = Step;
                    Projectile.localAI[1]++;

                    if (Step != was)
                    {
                        Stepped();
                    }

                    if (Projectile.owner == Main.myPlayer && Wound % 6 == 0)
                    {
                        Projectile.ai[2] = (Main.MouseWorld - Shoulder).ToRotation();
                        Projectile.netUpdate = true;
                    }
                }

                float shake = Step >= 3 ? 0.03f * (float)Math.Sin(Wound * 1.7f) : 0f;
                Angle = rest - Facing * (0.12f * Step + shake) * Span(0f, Set);
                Hand = Shoulder + new Vector2(Facing * 5f, -7f + Step * 1.5f);
                return;
            }

            // down, all of it
            float down = EaseOut(Span(Set, 0.46f));
            Angle = rest - Facing * 0.12f * Step + Facing * (MathHelper.PiOver2 + 1.15f + 0.12f * Step + 0.65f) * down;
            Hand = Shoulder + Vector2.Lerp(new Vector2(Facing * 5f, -7f), Angle.ToRotationVector2() * 15f, down);
        }

        // One more turn of the winch.
        private void Stepped()
        {
            SoundEngine.PlaySound(SoundID.Item37 with { Pitch = -0.5f + 0.25f * Step, Volume = 0.6f }, Owner.Center);

            if (Main.dedServ)
            {
                return;
            }

            ParticleBursts.Ring(Hand, Blood, 30f + 8f * Step, 6f, 14, 2);
            ShotFx.Twinkle(Point, Step >= 3 ? Color.White : Blood, 3 + Step, 14);
        }

        protected override bool Cuts => T >= (Heavy ? Set + 0.04f : 0.24f) && T <= (Heavy ? 0.62f : 0.85f) && (!Heavy || (Step > 0 && !Waits));

        protected override float Width => Heavy ? 40f : 28f;

        protected override int StopTicks(NPC.HitInfo hit) => Heavy ? 3 + Step * 2 : 3;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);

            if (Heavy)
            {
                modifiers.SourceDamage *= SanguineCleaver.StepDamage(Step);
                modifiers.Knockback *= 1f + 0.3f * Step;
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            if (Heavy)
            {
                ShotFx.Shards(target.Center, Blood, 8 + 5 * Step, 4f + Step, 0.3f, 34, glowing: false);
            }
        }

        protected override void Effects()
        {
            if (Waits && Step > 0 && Main.rand.NextBool(4 - Step))
            {
                Vector2 from = Main.rand.NextVector2CircularEdge(34f, 34f);
                Vector2 at = Hand + Angle.ToRotationVector2() * Reach * 0.6f;
                ParticleSystem.Spawn(new PixelParticle(at + from, from / -14f, Main.rand.NextBool() ? Blood : Deep, 13) { Drag = 1f, Size = 1 });
            }

            if (!Heavy || Waits || Step == 0 || !Reaches(0.44f))
            {
                return;
            }

            // it lands, foe or no foe
            ShotFx.Punch(Point, 2f + 2f * Step, 8 + 2 * Step);
            SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.2f - 0.1f * Step, Volume = 0.35f + 0.15f * Step }, Point);

            if (Projectile.owner != Main.myPlayer)
            {
                return;
            }

            HeldFinisher.Spawn<BloodWave>(Owner, Projectile, Point, (int)(Projectile.damage * SanguineCleaver.WaveShare + 0.5f));

            if (Step >= 3)
            {
                Vector2 way = Aim.ToRotationVector2();
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Owner.MountedCenter + way * 30f, way * 12f, ModContent.ProjectileType<SanguineGuillotine>(),
                    Math.Max(1, (int)(Projectile.damage * SanguineCleaver.GuillotineShare + 0.5f)), 10f, Projectile.owner, 0.6f);
            }
        }

        protected override void DrawMove(Color light)
        {
            if (Cuts)
            {
                DrawGhosts(Heavy ? Blood : Tint, Heavy ? 4 : 2, Heavy ? 0.22f : 0.16f, Heavy ? 0.45f : 0.2f);
            }

            // the wells of the blade (its frames) are its charge: one more full at each step
            DrawSword(light, frame: Heavy ? Step : 0);

            if (Heavy && Step > 0 && T < 0.62f)
            {
                // the edge fills with blood, a third at a time
                Vector2 way = Angle.ToRotationVector2();
                DrawSword(new Color(Blood.R, Blood.G, Blood.B, 0), frame: Step, opacity: 0.18f * Step + (Step >= 3 ? 0.1f * (float)Math.Sin(Wound * 0.35f) : 0f));

                for (int i = 0; i < Step; i++)
                {
                    ShotFx.Flare(Hand + way * (26f + 15f * i), Step >= 3 ? Color.White : Blood, 2, 0.9f);
                }
            }
        }
    }
}

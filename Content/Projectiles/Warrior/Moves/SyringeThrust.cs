using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Warrior;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Finishers;

namespace Eternia.Content.Projectiles.Warrior.Moves
{
    // THE EXSANGUINATOR IS A SYRINGE (D-077), and it works like one. Left click: a straight thrust that
    // stays in for a moment and DRAWS -- the blood runs up the needle and the barrel fills by a third.
    // Right click, with blood in it: the whole barrel goes back in, all at once, and the foe swells and
    // bursts a moment later (Finishers.SpectralNeedle, with the blood it was given).
    //
    // ai[0]: the thirds in the barrel (0 to 3) as the move begins; +10 for an injection; +20 more once
    // it has gone in, so every client sees the barrel empty.
    public class SyringeThrust : HeldMove
    {
        private const float Drawn = 0.26f, In = 0.42f;

        private static readonly Color Blood = new Color(224, 38, 58);

        private int Barrel => (int)Projectile.ai[0] % 10;
        private bool Injects => Projectile.ai[0] >= 10f;
        private bool GoneIn => Projectile.ai[0] >= 30f;

        private float deep;             // how far the thrust is out (0 to 1)
        private int struckAt = -1;      // the tick the needle went in, on the screen of the one who strikes

        protected override bool Wields(Item item) => item.ModItem is Exsanguinator;

        // An injection is held in the foe until the barrel is empty.
        private float Until => Injects ? 0.74f : 0.66f;

        protected override void Start()
        {
            SoundEngine.PlaySound(Injects
                ? SoundID.Item1 with { Pitch = -0.5f, Volume = 0.9f }
                : SoundID.Item1 with { Pitch = 0.4f, PitchVariance = 0.12f, Volume = 0.7f }, Owner.Center);
        }

        protected override void Move()
        {
            deep = T < Drawn ? -0.45f * (float)Math.Sin(Span(0f, Drawn) * MathHelper.PiOver2)
                : T < In ? MathHelper.Lerp(-0.45f, 1f, EaseOut(Span(Drawn, In)))
                : T < Until ? 1f
                : 1f - Span(Until, 1f);

            Angle = Aim;
            Hand = Shoulder + Aim.ToRotationVector2() * (9f + deep * (Injects ? 26f : 20f));
            Reach = Owner.HeldItem.width * 1.05f * Projectile.scale;
        }

        protected override bool Cuts => T >= Drawn + 0.04f && T <= Until;

        protected override float Width => 18f;

        protected override int StopTicks(NPC.HitInfo hit) => Injects ? 6 : 2;

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            if (Owner.HeldItem.ModItem is not Exsanguinator syringe)
            {
                return;
            }

            if (!Injects)
            {
                // one thrust draws a third, however many it goes through
                if (struckAt < 0)
                {
                    syringe.Draw();
                    SoundEngine.PlaySound(SoundID.Item3 with { Pitch = 0.5f + 0.15f * syringe.Blood, Volume = 0.5f }, Owner.Center);
                }

                struckAt = Age;
                return;
            }

            if (GoneIn)
            {
                return;     // it empties into the first foe it reaches
            }

            int burst = (int)(Projectile.damage / Exsanguinator.InjectDamage * Exsanguinator.BurstPerThird * Barrel + 0.5f);
            HeldFinisher.Spawn<SpectralNeedle>(Owner, Projectile, target.Center, burst, target.whoAmI + 1, Barrel);
            syringe.Empty();
            struckAt = Age;
            Projectile.ai[0] += 20f;
            Projectile.netUpdate = true;
            SoundEngine.PlaySound(SoundID.Item17 with { Pitch = -0.4f }, target.Center);
            ShotFx.Punch(target.Center, 2.5f, 8);
        }

        protected override void Effects()
        {
            Lighting.AddLight(Point, Tint.ToVector3() * 0.35f);

            if (T >= Drawn && T < In)
            {
                Vector2 way = Aim.ToRotationVector2();
                Vector2 side = way.RotatedBy(MathHelper.PiOver2) * Main.rand.NextFloat(-9f, 9f);
                ParticleSystem.Spawn(new SparkParticle(Hand + way * Main.rand.NextFloat(10f, Reach) + side, way * 4f, Injects ? Blood : Tint, 9));
            }
        }

        // The frame of its own sprite with that much blood in the barrel: a thrust fills it as it draws,
        // an injection empties it as it goes in.
        private int Level
        {
            get
            {
                if (!Injects)
                {
                    return Math.Min(3, Barrel + (struckAt >= 0 && Age - struckAt > 2 ? 1 : 0));
                }

                return GoneIn ? (int)Math.Ceiling(Barrel * (1f - Span(In, Until))) : Barrel;
            }
        }

        protected override void DrawMove(Color light)
        {
            DrawSword(light, frame: Level);

            bool runs = Injects ? GoneIn : struckAt >= 0;

            if (!runs || T < In || T > Until + 0.1f)
            {
                return;
            }

            // the blood running along the needle: up into the barrel, or out of it
            Vector2 way = Aim.ToRotationVector2();
            float from = Reach * 0.52f, to = Reach + 6f;
            ArtCells.Begin();

            for (int i = 0; i < 6; i++)
            {
                float f = (Age * 0.11f + i / 6f) % 1f;
                float s = MathHelper.Lerp(from, to, Injects ? f : 1f - f);
                ArtCells.Dot(Hand + way * s, new Color(Blood.R, Blood.G, Blood.B, 0), i % 3 == 0 ? 2 : 1);
            }

            ArtCells.End(Color.White, Color.Transparent);
        }
    }
}

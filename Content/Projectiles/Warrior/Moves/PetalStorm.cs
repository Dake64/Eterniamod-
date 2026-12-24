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
    // THE CRIMSON REQUIEM COMES APART (D-077): its left click cuts, and the third cut tolls (Finishers.
    // RequiemToll). Hold the right click and the blade dissolves into a swarm of petals of blood that
    // flies where the cursor goes, the hilt still in the hand; let go and the bell calls them back.
    //
    // ai[0]: 0 down, 1 up, 2 the toll, 3 the storm. velocity: where the storm is wanted.
    public class PetalStorm : HeldMove
    {
        public const int Toll = 2, Storm = 3;

        private const int Petals = 96;
        private const int Dissolve = 14;
        private const int Return = 16;

        private static readonly Color[] Bloods = { new Color(240, 55, 85), new Color(196, 24, 56), new Color(255, 128, 140), new Color(132, 10, 38) };

        private readonly struct Petal
        {
            public readonly float Turn, Far, Pace, Tilt;
            public readonly int Tone;

            public Petal(int i)
            {
                // the same on every client: its place in the swarm comes from its number
                Turn = i * 2.39996f;
                Far = 0.25f + 0.75f * (float)Math.Sqrt((i * 37 % Petals) / (float)Petals);
                Pace = (0.05f + 0.05f * (i * 13 % 7) / 7f) * (i % 5 == 0 ? -1f : 1f);
                Tilt = 0.45f + 0.55f * (i * 29 % 11) / 11f;
                Tone = i % 4;
            }
        }

        private Petal[] petals;
        private Vector2[] at;
        private Vector2 spot;
        private int storm;
        private int back = -1;

        private int Kind => (int)Projectile.ai[0];

        protected override bool Wields(Item item) => item.ModItem is CrimsonRequiem;

        protected override Button Listens => Kind == Storm ? Button.Right : Button.None;

        protected override bool Waits => Kind == Storm && back < 0;

        protected override bool Over => Kind == Storm ? back > Return : base.Over;

        protected override Vector2 Point => Kind == Storm ? spot : base.Point;

        protected override void Start()
        {
            SoundEngine.PlaySound(Kind == Storm
                ? SoundID.Item29 with { Pitch = -0.5f, Volume = 0.6f }
                : SoundID.Item1 with { Pitch = -0.1f + 0.1f * Kind, PitchVariance = 0.06f }, Owner.Center);
        }

        protected override void Move()
        {
            if (Kind != Storm)
            {
                bool up = Kind == 1;
                Cut(up ? 1.5f : -2f, up ? -1.9f : Kind == Toll ? 1.7f : 1.5f, Kind == Toll ? 0.26f : 0.16f);
                return;
            }

            Reach = SwordReach;
            Hand = Shoulder + Aim.ToRotationVector2() * 14f;
            Angle = Aim;

            if (storm++ == 0)
            {
                spot = Hand + Aim.ToRotationVector2() * Reach * 0.6f;
            }

            if (back < 0)
            {
                Follow(CrimsonRequiem.StormRange);
                Vector2 to = Wanted - spot;
                spot += to.SafeNormalize(Vector2.Zero) * Math.Min(19f, to.Length() * 0.16f);

                if (Projectile.owner == Main.myPlayer && storm % 6 == 0)
                {
                    Projectile.ai[2] = (Main.MouseWorld - Shoulder).ToRotation();
                }

                if (storm % CrimsonRequiem.StormTicks == 0)
                {
                    Again();
                }

                if (storm > CrimsonRequiem.LeastStorm && !Pressed)
                {
                    back = 0;
                    SoundEngine.PlaySound(SoundID.Item35 with { Pitch = -0.3f, Volume = 0.6f }, spot);

                    if (Projectile.owner == Main.myPlayer)
                    {
                        HeldFinisher.Spawn<RequiemToll>(Owner, Projectile, spot, (int)(Projectile.damage / CrimsonRequiem.StormDamage * CrimsonRequiem.TollShare + 0.5f));
                    }
                }

                return;
            }

            back++;
        }

        protected override bool Cuts => Kind == Storm ? back < 0 && storm > Dissolve : T >= (Kind == Toll ? 0.26f : 0.16f) && T <= 0.85f;

        protected override int StopTicks(NPC.HitInfo hit) => Kind == Storm ? 0 : 2;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            Kind == Storm ? CircleHits(targetHitbox, spot, CrimsonRequiem.StormWide * Projectile.scale) : BladeHits(targetHitbox);

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);

            if (Kind == Storm)
            {
                modifiers.Knockback *= 0.15f;
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            if (Kind == Storm)
            {
                ShotFx.Shards(target.Center, Bloods[Main.rand.Next(3)], 3, 3f, 0.1f, 24, glowing: false);
            }
        }

        protected override void Effects()
        {
            if (Kind == Toll && Reaches(0.5f) && Projectile.owner == Main.myPlayer)
            {
                HeldFinisher.Spawn<RequiemToll>(Owner, Projectile, Point, (int)(Projectile.damage / CrimsonRequiem.TollCutDamage * CrimsonRequiem.TollShare + 0.5f));
            }

            if (Kind != Storm)
            {
                return;
            }

            Lighting.AddLight(spot, 0.5f, 0.08f, 0.14f);

            if (storm % 14 == 1 && back < 0)
            {
                SoundEngine.PlaySound(SoundID.Grass with { Pitch = 0.3f, Volume = 0.4f }, spot);
            }

            Swarm();
        }

        // Each petal has its place in the swarm and hurries to it, late by its own weight.
        private void Swarm()
        {
            if (petals == null)
            {
                petals = new Petal[Petals];
                at = new Vector2[Petals];

                for (int i = 0; i < Petals; i++)
                {
                    petals[i] = new Petal(i);
                    at[i] = Hand + Angle.ToRotationVector2() * MathHelper.Lerp(16f, Reach, i / (float)Petals);
                }
            }

            float wide = CrimsonRequiem.StormWide + 6f;

            for (int i = 0; i < Petals; i++)
            {
                // they leave the blade from its point down, and come back to it the same way
                if (back < 0 && storm < Dissolve * (1f - i / (float)Petals))
                {
                    at[i] = Hand + Angle.ToRotationVector2() * MathHelper.Lerp(16f, Reach, i / (float)Petals);
                    continue;
                }

                Petal p = petals[i];
                float turn = p.Turn + storm * p.Pace;
                Vector2 place = back >= 0
                    ? Hand + Angle.ToRotationVector2() * MathHelper.Lerp(16f, Reach, i / (float)Petals)
                    : spot + new Vector2((float)Math.Cos(turn), (float)Math.Sin(turn) * p.Tilt) * wide * p.Far;
                at[i] = Vector2.Lerp(at[i], place, back >= 0 ? 0.1f + 0.055f * back : 0.13f + 0.1f * p.Tilt);
            }
        }

        protected override void DrawMove(Color light)
        {
            if (Kind != Storm)
            {
                if (Cuts)
                {
                    DrawGhosts(Tint, Kind == Toll ? 4 : 2, 0.17f, Kind == Toll ? 0.45f : 0.25f);
                }

                DrawSword(light);
                return;
            }

            float whole = back >= 0 ? MathHelper.Clamp((back - 6f) / 10f, 0f, 1f) : MathHelper.Clamp(1f - storm / (float)Dissolve, 0f, 1f);

            if (whole > 0f)
            {
                DrawSword(light, opacity: whole);
            }

            DrawSword(light, hilt: true);

            if (petals == null)
            {
                return;
            }

            ArtCells.Begin();

            for (int i = 0; i < Petals; i++)
            {
                Petal p = petals[i];
                float turn = p.Turn + storm * (0.12f + Math.Abs(p.Pace));
                Vector2 lean = turn.ToRotationVector2() * 2f;
                Color tone = Bloods[p.Tone];
                ArtCells.Dot(at[i], tone, 1);
                ArtCells.Dot(at[i] + lean, tone, 1);

                if (i % 3 == 0)
                {
                    ArtCells.Dot(at[i] - lean, Bloods[(p.Tone + 1) % 4], 1);
                }
            }

            ArtCells.End(Color.Lerp(light, Color.White, 0.55f), new Color(48, 2, 18), 1f - 0.8f * MathHelper.Clamp((back - 8f) / 8f, 0f, 1f));
        }
    }
}

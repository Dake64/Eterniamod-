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
    // THORNRENDER SOWS (D-077): a cut leaves a thorn in every foe it opens (PlantedThorn), up to six,
    // and they stay. The right click is the harvest: the blade is raised, every thorn everywhere BLOOMS
    // at once, and a briar bursts from the ground ahead (Finishers.BriarLine).
    //
    // ai[0]: 0 down, 1 up, 2 the bloom.
    public class BriarCut : HeldMove
    {
        public const int Bloom = 2;

        private static readonly Color Leaf = new Color(150, 210, 80);
        private static readonly Color Flower = new Color(255, 130, 170);

        private int Kind => (int)Projectile.ai[0];

        protected override bool Wields(Item item) => item.ModItem is Thornrender;

        protected override void Start()
        {
            SoundEngine.PlaySound(Kind == Bloom
                ? SoundID.Item29 with { Pitch = -0.3f, Volume = 0.5f }
                : SoundID.Item1 with { Pitch = -0.1f + 0.15f * Kind, PitchVariance = 0.1f }, Owner.Center);
        }

        protected override void Move()
        {
            if (Kind != Bloom)
            {
                Cut(Kind == 0 ? -2f : 1.5f, Kind == 0 ? 1.4f : -1.8f);
                return;
            }

            // raised high, held a breath, and struck into the ground at its feet
            float up = EaseOut(Span(0f, 0.35f)), down = EaseOut(Span(0.45f, 0.62f));
            Angle = -MathHelper.PiOver2 + Facing * (0.15f * up + 2.35f * down);
            Hand = Shoulder + new Vector2(Facing * (4f + 12f * down), MathHelper.Lerp(-16f * up, 6f, down));
            Reach = SwordReach;
        }

        protected override bool Cuts => Kind != Bloom && T >= 0.16f && T <= 0.85f;

        protected override void Struck(NPC target, NPC.HitInfo hit) => PlantedThorn.Plant(Owner, Projectile, target);

        protected override void Effects()
        {
            if (Kind != Bloom)
            {
                return;
            }

            if (Age < Duration * 0.45f)
            {
                Vector2 from = Main.rand.NextVector2CircularEdge(46f, 46f);
                ParticleSystem.Spawn(new PixelParticle(Point + from, from / -16f, Main.rand.NextBool(3) ? Flower : Leaf, 15) { Drag = 1f });
            }

            if (!Reaches(0.55f))
            {
                return;
            }

            ParticleBursts.Ring(Owner.Bottom, Leaf, 8f, 70f, 18, 2);

            if (Projectile.owner == Main.myPlayer)
            {
                PlantedThorn.BloomAll(Owner);
                HeldFinisher.Spawn<BriarLine>(Owner, Projectile, Owner.MountedCenter + new Vector2(Facing * 26f, 0f), (int)(Projectile.damage * Thornrender.BriarShare + 0.5f));
            }
        }

        protected override void DrawMove(Color light)
        {
            if (Kind == Bloom && T < 0.5f)
            {
                // the whole blade in flower: petals along it
                DrawSword(light);
                float open = Span(0.1f, 0.4f);
                Vector2 way = Angle.ToRotationVector2();
                ArtCells.Begin();

                for (int i = 0; i < 5; i++)
                {
                    Vector2 at = Hand + way * (22f + i * 11f) + way.RotatedBy(MathHelper.PiOver2) * (i % 2 == 0 ? 7f : -7f);
                    float r = 5f * MathHelper.Clamp(open * 5f - i, 0f, 1f);

                    for (int p = 0; r > 0f && p < 5; p++)
                    {
                        ArtCells.Dot(at + (p * MathHelper.TwoPi / 5f + i).ToRotationVector2() * r, Flower, 2);
                    }

                    if (r > 0f)
                    {
                        ArtCells.Dot(at, new Color(255, 230, 120), 1);
                    }
                }

                ArtCells.End(light, new Color(70, 22, 40));
                return;
            }

            if (Cuts)
            {
                DrawGhosts(Tint, 2, 0.16f, 0.2f);
            }

            DrawSword(light);
        }
    }
}

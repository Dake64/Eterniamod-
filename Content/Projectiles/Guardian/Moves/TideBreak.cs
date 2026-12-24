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
    // HIGH TIDE (the Luminite Barrier, D-077): the shield drawn back, brimming, and thrown open; what it held
    // rolls out of it as a full moon (MoonWave). It is made by lowering it (LuminiteBarrier.OnLowered).
    public class TideBreak : ShieldMove
    {
        private const float Pours = 0.4f;

        private static readonly Color Moon = new Color(206, 250, 242);
        private static readonly Color Sea = new Color(74, 190, 190);

        protected override void Start() => SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.6f, Pitch = -0.2f }, Owner.Center);

        protected override void Move()
        {
            float push = T < Pours ? -EaseOut(Span(0f, Pours)) : MathHelper.Lerp(-1f, 1f, EaseOut(Span(Pours, 0.62f))) * (1f - Span(0.75f, 1f));
            Angle = Ahead(1f);
            Hand = Shoulder + Angle.ToRotationVector2() * (12f + 10f * push);
            Reach = 12f;
            Lean = 0.18f * push;

            if (Projectile.owner == Main.myPlayer && Reaches(Pours + 0.06f))
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Hand, Aim.ToRotationVector2() * MoonWave.Speed, ModContent.ProjectileType<MoonWave>(),
                    Projectile.damage, 7f, Projectile.owner);
            }
        }

        protected override bool Cuts => false;

        protected override void Effects()
        {
            Lighting.AddLight(Hand, Moon.ToVector3() * 0.6f);

            if (T < Pours)
            {
                Vector2 from = Hand + Main.rand.NextVector2CircularEdge(44f, 44f);
                ParticleSystem.Spawn(new PixelParticle(from, (Hand - from) * 0.09f, Main.rand.NextBool() ? Moon : Sea, 11));
            }
        }

        protected override void DrawMove(Color light)
        {
            DrawShield(Hand, Upright(Angle), light, T < Pours ? 3 : 0);

            if (T < Pours)
            {
                float grown = Span(0f, Pours);
                ArtCells.Begin();
                ArtCells.Band(Hand, Half + 14f - 12f * grown, Half + 18f - 12f * grown, 0f, MathHelper.TwoPi, (t, a) => Moon with { A = 0 } * (0.9f * grown));
                ArtCells.End(Color.White, Color.Transparent);
            }
        }
    }
}

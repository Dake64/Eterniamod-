using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Warrior.Finishers
{    // The Soulforged Sabre's finisher (D-069): SOUL CHAIN. The broken chain that hangs from 01's
    // guard lashes out along the aim and snaps back, striking all along its length. One hit.
    public class SoulChain : HeldFinisher
    {
        private const float Length = 200f;

        protected override int Life => 22;

        private float Out => Age < 8 ? 1f - (float)Math.Pow(1f - Span(0, 8), 2) : Age < 12 ? 1f : 1f - Span(12, Life);

        private Vector2 Hand => Owner.RotatedRelativePoint(Owner.MountedCenter);
        private Vector2 End => Hand + Aim.ToRotationVector2() * Length * Out;

        protected override void Start()
        {
            SoundEngine.PlaySound(SoundID.Item153 with { Pitch = -0.3f, Volume = 0.8f }, Owner.Center);
        }

        public override bool? CanDamage() => Age >= 2 && Age <= 16 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => LineHits(targetHitbox, Hand, End, 14f);

        protected override void Effects()
        {
            if (Age == 8)
            {
                SoundEngine.PlaySound(SoundID.Tink with { Pitch = 0.2f, Volume = 0.7f }, End);
                ParticleBursts.Sparks(End, Tint, 5, 3f, 14);
            }

            Lighting.AddLight(End, Tint.ToVector3() * 0.4f);
        }

        protected override void DrawStrike()
        {
            Vector2 hand = Hand, end = End;
            Line(hand, end, Tint, 0.9f, 2, 3f, Age / 4);
            float span = Vector2.Distance(hand, end);

            for (float d = 14f; d < span; d += 14f)
            {
                ShotFx.Flare(Vector2.Lerp(hand, end, d / span), new Color(215, 200, 240), 1, 0.9f, true);
            }

            ShotFx.Flare(end, Color.White, 3, 1f);
        }
    }
}
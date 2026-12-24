using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Warrior.Finishers
{    // The Silverlight Rapier's finisher (D-069): FLECHE. The duellist's running thrust: a needle of
    // light shoots on from the point and bursts into a star where it ends. One hit along it.
    public class Fleche : HeldFinisher
    {
        private const float MaxReach = 240f;

        private float reach;

        protected override int Life => 20;

        private Vector2 End => Projectile.Center + Aim.ToRotationVector2() * reach;

        protected override void Start()
        {
            // it stops at the first wall (the world is the same everywhere: so is where it stops)
            reach = MaxReach;

            for (float d = 16f; d <= MaxReach; d += 8f)
            {
                Point tile = (Projectile.Center + Aim.ToRotationVector2() * d).ToTileCoordinates();

                if (WorldGen.InWorld(tile.X, tile.Y) && WorldGen.SolidTile(tile.X, tile.Y))
                {
                    reach = d;
                    break;
                }
            }

            SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.7f, Volume = 0.45f }, Projectile.Center);
            SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.6f }, Projectile.Center);
        }

        public override bool? CanDamage() => Age >= 1 && Age <= 6 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            LineHits(targetHitbox, Projectile.Center, Projectile.Center + Aim.ToRotationVector2() * reach * Span(0, 3), 16f);

        protected override void Effects()
        {
            if (Age == 3)
            {
                ShotFx.Twinkle(End, Color.White, 6, 16);
                ParticleBursts.Sparks(End, Tint, 6, 3.5f, 16);
            }

            Lighting.AddLight(End, Tint.ToVector3() * 0.5f * (1f - Span(3, Life)));
        }

        protected override void DrawStrike()
        {
            float fade = 1f - Span(6, Life);
            Vector2 end = Projectile.Center + Aim.ToRotationVector2() * reach * Span(0, 3);
            Line(Projectile.Center, end, Tint, fade * 0.5f, 3);
            Line(Projectile.Center, end, Color.White, fade, 1);

            if (Age >= 3)
            {
                ShotFx.Flare(End, Color.White, 4, fade);
                ShotFx.Flare(End, Tint, 3, fade, true);
            }
        }
    }
}
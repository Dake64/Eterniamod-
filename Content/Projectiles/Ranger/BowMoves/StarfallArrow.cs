using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.BowMoves
{
    // A STAR OF THE CELESTIAL HORIZON'S RAIN (D-077, 2026-12-24): it goes up a spark and comes down an arrow of light.
    public class StarfallArrow : SkyShot
    {
        private static readonly Color Star = new Color(150, 170, 255);
        private static readonly Color Rose = new Color(255, 176, 222);

        protected override int Rises => 14;

        protected override float Falls => 34f;

        protected override float Slant => 60f;

        protected override int Size => 18;

        protected override int MostFoes => 2;

        private Color Hue => Projectile.identity % 2 == 0 ? Star : Rose;

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone) => Projectile.timeLeft = Math.Min(Projectile.timeLeft, 2);

        public override void OnKill(int timeLeft)
        {
            if (!Falling || Main.dedServ)
            {
                return;
            }

            SoundEngine.PlaySound(SoundID.Item10 with { Volume = 0.3f, Pitch = 0.5f, MaxInstances = 4 }, Projectile.Center);
            ShotFx.Twinkle(Projectile.Center, Hue, 5, 16);
            ParticleBursts.Sparks(Projectile.Center, Hue, 5, 3.4f, 16);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Away || Seen <= 0f)
            {
                return false;
            }

            Vector2 way = Projectile.rotation.ToRotationVector2();
            float tail = Falling ? 104f : 46f;
            Color hue = Hue;
            ArtCells.Begin();
            ArtCells.Strip(Projectile.Center + way * 14f, -way, tail, 7f, (s, b) =>
            {
                // the head an arrow's, the rest a comet's
                float half = s < 12f ? s * 0.55f : s < 16f ? 3f : 4.4f * (1f - (s - 16f) / (tail - 16f)), a = Math.Abs(b);
                return a > half ? Color.Transparent : s < 14f ? (a < half * 0.5f ? Glow(Color.White, 1f) : Glow(hue, 1f)) : Glow(a < half * 0.4f ? Color.Lerp(hue, Color.White, 0.6f) : hue, 0.9f * (1f - s / tail));
            });
            ArtCells.End(Color.White, Color.Transparent, Seen);
            return false;
        }
    }
}

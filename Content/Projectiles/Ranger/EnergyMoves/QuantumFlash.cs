using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.GunMoves;

namespace Eternia.Content.Projectiles.Ranger.EnergyMoves
{
    // THROUGH THE DOOR (D-077, 2026-12-25): the one who shot is there, all at once, and the air where they come out splits. What is left
    // behind is only light: them, still running, for a moment.
    //
    // Its place is where they come out; ai[0], ai[1] where they were; ai[2] the way they looked.
    public class QuantumFlash : EnergyMove
    {
        private static readonly Color White = new Color(246, 255, 255);
        private static readonly Color Cyan = new Color(110, 240, 252);
        private static readonly Color Teal = new Color(36, 140, 176);
        private static readonly Color Deep = new Color(16, 52, 92);

        protected override int Lasts => 24;

        protected override int MostFoes => 6;

        private Vector2 Was => new Vector2(Projectile.ai[0], Projectile.ai[1]);

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanDamage() => Age <= 4 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, QuantumRifle.FlashReach);

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item8 with { Volume = 0.8f, Pitch = 0.6f }, Projectile.Center);
            SoundEngine.PlaySound(SoundID.Item71 with { Volume = 0.6f, Pitch = 0.5f }, Projectile.Center);
            ParticleBursts.Ring(Projectile.Center, Cyan, 6f, QuantumRifle.FlashReach, 16, 2);
            ParticleBursts.Motes(Was, Cyan, 12, 18f, 30);
            ShotFx.Punch(Projectile.Center, 1.6f, 8);
        }

        protected override void Lives() => Lighting.AddLight(Projectile.Center, 0.3f, 0.8f, 0.9f);

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone) => ShotFx.Twinkle(target.Center, White, 6, 12, diagonal: true);

        public override bool PreDraw(ref Color lightColor)
        {
            float t = Age / (float)Lasts, fade = 1f - t;
            int look = Projectile.ai[2] < 0f ? -1 : 1;

            // them, where they were: a runner cut in slices that slide apart
            SpellArt.Fill(Was, 30f, 24f, (dx, dy) =>
            {
                int slice = (int)Math.Floor(dy / 6f);
                float x = (dx - (slice % 2 == 0 ? 1f : -1f) * t * 22f) * look;
                bool body = dy > -22f && dy < -9f && Math.Abs(x) < 6f || dy >= -9f && dy < 7f && Math.Abs(x) < 7.4f ||
                    dy >= 7f && dy < 21f && (Math.Abs(x - 1f - (dy - 7f) * 0.6f) < 3f || Math.Abs(x + 1f + (dy - 7f) * 0.5f) < 3f);
                return !body ? Color.Transparent : Math.Abs(x) < 2.2f ? White : slice % 2 == 0 ? Cyan : Teal;
            }, fade * 0.8f);

            // the thread between the two places
            if (Age < 9)
            {
                Vector2 way = Projectile.Center - Was;
                float long1 = way.Length();
                ArtCells.Begin();
                ArtCells.Strip(Was, way / Math.Max(1f, long1), long1, 4f, (s, b) => Math.Abs(b) > 3f * (1f - Age / 9f) * (s / Math.Max(1f, long1)) + 0.6f ? Color.Transparent : Glow(Math.Abs(b) < 1f ? White : Cyan, 0.9f));
                ArtCells.End(Color.White, Color.Transparent);
            }

            // the cuts where they come out
            float open = 1f - (float)Math.Pow(1f - Math.Min(1f, t * 2.2f), 3);
            ArtCells.Begin();

            for (int i = 0; i < 3; i++)
            {
                float a = Projectile.identity * 1.3f + i * MathHelper.Pi / 3f + 0.3f;
                Vector2 way = a.ToRotationVector2();
                float reach = QuantumRifle.FlashReach * (0.8f + 0.25f * i % 1f) * open;
                ArtCells.Strip(Projectile.Center - way * reach, way, reach * 2f, 6f, (s, b) =>
                {
                    float half = 4.6f * (1f - Math.Abs(s / reach - 1f)) * fade * fade * 1.3f;
                    return Math.Abs(b) > half ? Color.Transparent : Math.Abs(b) < half * 0.5f ? White : Cyan;
                });
            }

            ArtCells.End(Color.White, Deep, Math.Min(1f, fade * 2f));
            return false;
        }
    }
}

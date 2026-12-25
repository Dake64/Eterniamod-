using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Curses
{
    // A RAY OF THE BLACK SUN (D-077, 2026-12-24): a dark splinter with a burning edge, out of the sun and to the cursor.
    public class EclipseRay : CurseSpell
    {
        protected override int Lasts => 70;

        protected override int Size => 10;

        protected override int MostFoes => 1;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = true;
        }

        protected override void Lives()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            Lighting.AddLight(Projectile.Center, 0.4f, 0.22f, 0.24f);
        }

        protected override void Curses(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.timeLeft = Math.Min(Projectile.timeLeft, 1);
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Sparks(Projectile.Center, CurseArt.Corona[1], 4, 3f, 12);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 way = Projectile.rotation.ToRotationVector2();
            float length = Math.Min(38f, 6f + Age * 14f);
            ArtCells.Begin();
            ArtCells.Strip(Projectile.Center + way * 8f, -way, length, 5f, (s, b) =>
            {
                float half = s < 8f ? 1f + s * 0.42f : 4.4f * (1f - (s - 8f) / Math.Max(1f, length - 8f)), a = Math.Abs(b);
                return a > half ? Color.Transparent : a < half - 2f ? CurseArt.Black : s < 14f ? CurseArt.Corona[0] : s < 26f ? CurseArt.Corona[1] : CurseArt.Corona[2];
            });
            ArtCells.End(Color.White, Color.Transparent);
            return false;
        }
    }
}

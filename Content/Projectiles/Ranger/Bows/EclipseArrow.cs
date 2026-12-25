using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Ranger.BowMoves;

namespace Eternia.Content.Projectiles.Ranger.Bows
{
    // The Eclipse Recurve's own arrow (D-065): a black arrow with a burning corona round its head --
    // the sun behind the moon -- on a dark ribbon edged in orange. It ends in a dark ring. Converts its
    // ammo.
    public class EclipseArrow : BowArrow
    {
        private static readonly Color Corona = new(255, 150, 40);

        protected override Color Hue => Corona;
        protected override float HaloOpacity => 0.3f;

        public override void Paint(Projectile p, int age, bool heavy, Color ammo)
        {
            // (D-077: which of the two it carries on its head, the sun or the moon)
            bool moon = EclipseRecurve.IsMoon(p);
            Color[] tones = moon ? SkyMark.Moon : SkyMark.Sun;
            ShotFx.Ribbon(p, moon ? new Color(26, 30, 66) : new Color(30, 16, 24), Color.Transparent, 3, 0.7f, 70f, light: false);
            base.Paint(p, age, heavy, ammo);

            Vector2 head = p.Center + p.velocity.SafeNormalize(Vector2.UnitX) * 10f;
            float r = heavy ? 7f : 5f;
            ArtCells.Begin();

            for (float y = -r; y <= r; y += 2f)
            {
                for (float x = -r; x <= r; x += 2f)
                {
                    // (a disc; the moon with a bite out of it)
                    if (x * x + y * y <= r * r && !(moon && (x - r * 0.6f) * (x - r * 0.6f) + (y + r * 0.4f) * (y + r * 0.4f) < r * r * 0.6f))
                    {
                        ArtCells.Dot(head + new Vector2(x, y), x + y < -r * 0.3f ? tones[0] : tones[1]);
                    }
                }
            }

            ArtCells.End(Color.White, moon ? new Color(26, 30, 66) : new Color(96, 34, 12));
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            Color hue = EclipseRecurve.IsMoon(p) ? SkyMark.Moon[1] : Corona;
            ParticleBursts.Ring(p.Center, hue, 3f, heavy ? 26f : 16f, 14, 1);
            ParticleBursts.Sparks(p.Center, hue, heavy ? 6 : 3, 2.4f, 14);
        }
    }
}

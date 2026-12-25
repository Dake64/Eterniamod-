using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Mage
{
    // THE FOUR, EACH ONCE: four pillars of light come down on the cursor, one of each element, one after
    // another, in the order they were cast. ai[1]: which of the four it is.
    public class SealPillar : StaffSpell
    {
        private const int Stands = 20;

        protected override int Lasts => (int)State * GrimoireOfFiveElements.PillarGap + Stands;

        protected override int MostFoes => 6;

        private int Burst => Age - (int)State * GrimoireOfFiveElements.PillarGap;

        private float Half => Awakened ? 40f : 28f;

        public override bool ShouldUpdatePosition() => false;

        protected override void Begins()
        {
            Projectile.timeLeft = Lasts;
        }

        protected override void Lives()
        {
            if (Burst != 1)
            {
                return;
            }

            Color[] tones = SpellArt.Tones(Element);
            SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.45f, Pitch = -0.3f + 0.2f * State, MaxInstances = 4 }, Projectile.Center);
            ParticleBursts.Ring(Projectile.Center, tones[1], 10f, 70f, 16, 2);
            ShotFx.Shards(Projectile.Center, tones[1], 12, 6f, 0.12f, 30);
            ShotFx.Punch(Projectile.Center, 2.4f, 8);
        }

        public override bool? CanDamage() => Burst is >= 1 and <= 4 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            targetHitbox.Intersects(new Rectangle((int)(Projectile.Center.X - Half), (int)Projectile.Center.Y - 420, (int)(Half * 2f), 470));

        public override bool PreDraw(ref Color lightColor)
        {
            if (Burst < -6)
            {
                return false;
            }

            Color[] tones = SpellArt.Tones(Element);
            Vector2 middle = Projectile.Center - new Vector2(0f, 180f);

            // a thread first, where it will fall
            if (Burst < 1)
            {
                SpellArt.Fill(middle, 2f, 230f, (dx, dy) => tones[1], 0.6f);
                return false;
            }

            float t = Burst / (float)Stands, half = Half * (float)Math.Pow(1f - t, 0.7) + 1f;
            SpellArt.Fill(middle, half, 230f, (dx, dy) =>
            {
                float edge = Math.Abs(dx) / half + 0.13f * (float)Math.Sin(dy * 0.08f - Burst * 0.9f + dx * 0.1f) + 0.08f * (float)Math.Sin(dy * 0.21f + Burst * 1.3f);
                edge += Math.Max(0f, -dy - 170f) / 60f;      // (it thins out into the sky)
                return edge < 0.3f ? tones[0] : edge < 0.58f ? tones[1] : edge < 0.84f ? tones[2] : edge < 1f ? Veil(tones[3], 0.8f) : Color.Transparent;
            }, Math.Min(1f, (1f - t) * 2.5f));
            return false;
        }
    }
}

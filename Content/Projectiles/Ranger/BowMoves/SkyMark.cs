using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Ranger.BowMoves
{
    // THE ECLIPSE RECURVE'S SKY (D-077, 2026-12-24): suns (left) gather over the foe they strike, and so do moons
    // (right). The first of the other kind crosses them, and it goes dark: an eclipse over their heads,
    // as hard as all that had gathered.
    //
    // ai[0] the foe, ai[1] how many have gathered, ai[2] 0 suns, 1 moons, 2 the eclipse.
    public class SkyMark : StuckSpell
    {
        public static readonly Color[] Sun = { new Color(255, 248, 206), new Color(255, 196, 84), new Color(242, 118, 38), new Color(118, 38, 34) };
        public static readonly Color[] Moon = { new Color(246, 250, 255), new Color(178, 204, 250), new Color(96, 118, 206), new Color(34, 38, 92) };
        private static readonly Color Black = new Color(12, 6, 18);

        private int crossed;

        protected override int Lasts => Eclipsing ? EclipseRecurve.EclipseTicks : EclipseRecurve.MarkTicks;

        protected override int Size => 24;

        private bool Eclipsing => Projectile.ai[2] == 2f;

        private bool Moons => Projectile.ai[2] == 1f;

        // An arrow of the sun or of the moon has struck. On the archer's client.
        public void Take(bool moon, int damage)
        {
            if (Eclipsing)
            {
                return;
            }

            Projectile.damage = damage;

            if (moon == Moons)
            {
                Feed(EclipseRecurve.Most);
                return;
            }

            float gathered = State;
            Projectile.ai[2] = 2f;
            Projectile.timeLeft = EclipseRecurve.EclipseTicks;
            Projectile.netUpdate = true;
            Blow(damage * EclipseRecurve.EclipseShare * gathered);
        }

        // (the dark falls on whoever stands under it, not on its foe alone)
        public override bool? CanHitNPC(NPC target) => null;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, EclipseRecurve.EclipseReach);

        protected override int MostFoes => 5;

        protected override void Rides(NPC foe) => Goes();

        protected override void Lost()
        {
            if (Eclipsing)
            {
                Goes();
                return;
            }

            Projectile.Kill();
        }

        private void Goes()
        {
            if (!Eclipsing)
            {
                return;
            }

            if (crossed++ == 0)
            {
                SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.55f, Pitch = -0.5f }, Projectile.Center);
                ParticleBursts.Ring(Projectile.Center, Sun[1], 10f, EclipseRecurve.EclipseReach + 14f, 20, 3);
                ShotFx.Punch(Projectile.Center, 1.5f + State * 0.6f, 9);
            }

            Lighting.AddLight(Projectile.Center, 0.8f, 0.4f, 0.16f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (!Eclipsing)
            {
                if (Foe is not NPC foe)
                {
                    return false;
                }

                // what has gathered, in an arc over its head
                int count = (int)State;
                bool moons = Moons;
                Color[] tones = moons ? Moon : Sun;
                float fade = Math.Min(1f, Projectile.timeLeft / 20f);

                for (int i = 0; i < count; i++)
                {
                    float turn = -MathHelper.PiOver2 + (i - (count - 1) / 2f) * 0.42f;
                    float reach = Math.Max(foe.height, foe.width * 0.6f) * 0.5f + 24f;
                    Vector2 at = foe.Center + new Vector2((float)Math.Cos(turn) * reach, (float)Math.Sin(turn) * reach);
                    float swell = Rested < 8 && i == count - 1 ? 1.6f - Rested * 0.08f : 1f;
                    SpellArt.Fill(at, 13f * swell, 13f * swell, (dx, dy) =>
                    {
                        dx /= swell;
                        dy /= swell;
                        float d = dx * dx + dy * dy;

                        if (moons)
                        {
                            float bite = (dx - 3.6f) * (dx - 3.6f) + (dy + 2f) * (dy + 2f);
                            return d < 50f && bite > 30f ? (dx + dy < -4f ? tones[0] : tones[1]) : d < 74f && bite > 24f ? tones[3] : Color.Transparent;
                        }

                        float ray = 5f + 4.6f * (float)Math.Pow(Math.Abs(Math.Cos(Math.Atan2(dy, dx) * 4f + Age * 0.04f)), 4);
                        return d < 16f ? tones[0] : d < 30f ? tones[1] : d < ray * ray ? tones[2] : Color.Transparent;
                    }, fade);
                }

                return false;
            }

            // the eclipse: a black disc, its corona in rags
            float t = crossed / (float)EclipseRecurve.EclipseTicks;
            float open = (1f - (float)Math.Pow(1f - Math.Min(1f, t * 4f), 3)) * (t > 0.7f ? (1f - t) / 0.3f : 1f);
            float radius = (26f + 6f * State) * open;

            if (radius < 3f)
            {
                return false;
            }

            SpellArt.Fill(Projectile.Center, EclipseRecurve.EclipseReach + 10f, EclipseRecurve.EclipseReach + 10f, (dx, dy) =>
            {
                float d = (float)Math.Sqrt(dx * dx + dy * dy);

                if (d < radius)
                {
                    return Black;
                }

                float turn = (float)Math.Atan2(dy, dx);
                float lump = SpellArt.Lumps(turn, 4, crossed * 0.12f);
                float reach = radius + (EclipseRecurve.EclipseReach - radius) * open * (0.25f + 0.75f * lump * lump);

                if (d > reach)
                {
                    return Color.Transparent;
                }

                float k = (d - radius) / Math.Max(1f, reach - radius);
                Color[] tones = dx - dy > 0f ? Sun : Moon;
                return d < radius + 3f ? tones[0] : k < 0.4f ? tones[1] : k < 0.75f ? tones[2] : Veil(tones[3], 0.7f);
            });
            return false;
        }
    }
}

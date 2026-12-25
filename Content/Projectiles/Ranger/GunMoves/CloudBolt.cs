using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Ranger.GunMoves
{
    // A BOLT OUT OF IT (D-077, 2026-12-24): from the belly of the storm to the foe under the cursor. ai[1] = 1: the whole
    // storm at once, as wide as a house.
    //
    // It is born in the cloud; its velocity is the way to where it falls.
    public class CloudBolt : GunSpell
    {
        private static readonly Color[] Tones = { new Color(255, 255, 244), new Color(255, 240, 140), new Color(160, 176, 255), new Color(58, 62, 150) };

        private Vector2 to;

        private bool Great => State == 1f;

        protected override int Lasts => Great ? 26 : 13;

        protected override int Size => 10;

        protected override int MostFoes => Great ? 6 : 2;

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanDamage() => Age <= 3 ? null : false;

        protected override void Begins()
        {
            Projectile.timeLeft = Lasts;
            to = Projectile.Center + Projectile.velocity;
            SoundEngine.PlaySound(Great ? SoundID.Item122 with { Volume = 0.9f, Pitch = -0.2f } : SoundID.Item94 with { Volume = 0.35f, Pitch = 0.3f, MaxInstances = 3 }, to);
            ParticleBursts.Sparks(to, Tones[1], Great ? 18 : 6, Great ? 8f : 4f, 18);
            ShotFx.Crackle(to, Tones[1], Great ? 6 : 2, Great ? 64f : 24f, 10);

            if (Great)
            {
                ParticleBursts.Flash(to, Tones[1], 2, 6, 10);
                ParticleBursts.Ring(to, Tones[1], 10f, StormMinigun.BreakReach, 20, 3);
                ShotFx.Punch(to, 6f, 12);
            }
        }

        protected override void Lives()
        {
            for (int i = 0; i <= 4; i++)
            {
                Lighting.AddLight(Vector2.Lerp(Projectile.Center, to, i / 4f), 0.6f, 0.6f, 0.6f);
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float at = 0f;
            return Great && CircleHits(targetHitbox, to, StormMinigun.BreakReach)
                || Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, to, Great ? 40f : 16f, ref at);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float t = Age / (float)Lasts, fade = t < 0.55f ? 1f : (1f - t) * 2.2f;
            int seed = Projectile.identity * 31 + Age / 4 * 7;
            SpellArt.Lightning(Projectile.Center, to, (Great ? 6f : 2.4f) * (1f - t * 0.7f), seed, Great ? 40f : 24f, Great ? 0.5f : 0.3f, Tones, fade);

            if (Great)
            {
                SpellArt.Lightning(Projectile.Center + new Vector2(-34f, 0f), to + new Vector2(-18f, 0f), 2.6f * (1f - t), seed + 91, 40f, 0.3f, Tones, fade);
                SpellArt.Lightning(Projectile.Center + new Vector2(34f, 0f), to + new Vector2(18f, 0f), 2.6f * (1f - t), seed + 57, 40f, 0.3f, Tones, fade);
            }

            return false;
        }
    }
}

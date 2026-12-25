using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Mage
{
    // LIGHTNING OUT OF THE CLOUD (D-077): from its belly to the foe, or the ground, under it. A struck foe
    // charges the cloud. The great bolt spends that charge, and leaps to the foes about.
    //
    // It is born at the cloud's belly; its velocity is the way to where it falls. ai[1]: the charge it spends
    // (0: a common bolt); under zero, a leap.
    public class StormBolt : StaffSpell
    {
        private static readonly Color[] Tones = { new Color(250, 255, 255), new Color(166, 240, 255), new Color(70, 150, 246), new Color(42, 54, 160) };

        private Vector2 to;

        protected override int Lasts => State > 0f ? 22 : 13;

        protected override int Size => 10;

        private bool Leap => State < 0f;

        private Vector2 From => Projectile.Center;

        public override bool ShouldUpdatePosition() => false;

        protected override int MostFoes => Leap ? 1 : 5;

        protected override void Begins()
        {
            Projectile.timeLeft = Lasts;
            to = Projectile.Center + Projectile.velocity;
            float strong = State > 0f ? 0.4f + 0.6f * State / StormOrb.MostCharge : 0f;

            if (!Leap)
            {
                SoundEngine.PlaySound((State > 0f ? SoundID.Item122 : SoundID.Item94) with { Volume = 0.4f + 0.4f * strong, Pitch = State > 0f ? -0.35f : 0.25f, MaxInstances = 4 }, to);
            }

            ParticleBursts.Sparks(to, Tones[1], Leap ? 4 : 7 + (int)(10f * strong), 4f + 4f * strong, 16);
            ShotFx.Crackle(to, Tones[1], Leap ? 1 : 2 + (int)(4f * strong), 22f + 24f * strong, 9);

            if (State > 0f)
            {
                ParticleBursts.Flash(to, Tones[1], 2, 5, 9);
                ParticleBursts.Ring(to, Tones[1], 8f, 40f + 50f * strong, 18, 2);
                ShotFx.Punch(to, 2f + 5f * strong, 10);
            }
        }

        protected override void Lives()
        {
            for (int i = 0; i <= 4; i++)
            {
                Lighting.AddLight(Vector2.Lerp(From, to, i / 4f), 0.35f, 0.6f, 0.8f);
            }
        }

        public override bool? CanDamage() => Age <= 3 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float at = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), From, to + (to - From).SafeNormalize(Vector2.UnitY) * 8f, State > 0f ? 34f : 18f, ref at);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= State > 0f ? 1f + StormOrb.ChargeShare * State : 1f;
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (StruckFoes > 1)
            {
                return;
            }

            if (State == 0f && Find<StormCloud>(Owner)?.ModProjectile is StormCloud cloud)
            {
                cloud.Charged(cloud.Projectile.ai[1] + 1f);
            }

            // the great one leaps, and any at all, awakened
            int leaps = State > 0f ? StormOrb.GreatLeaps + (Awakened ? 2 : 0) : State == 0f && Awakened ? 2 : 0;
            Vector2 at = target.Center;
            int last = target.whoAmI, before = -1;

            for (int i = 0; i < leaps; i++)
            {
                NPC next = Nearest(at, StormOrb.LeapReach, n => n.whoAmI != last && n.whoAmI != before);

                if (next == null)
                {
                    return;
                }

                Spawn<StormBolt>(at, next.Center - at, StormOrb.LeapShare * (State > 0f ? 1f + StormOrb.ChargeShare * State : 1f), -1f - i);
                at = next.Center;
                before = last;
                last = next.whoAmI;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // it cracks from its cloud to the ground, and shakes once more before it goes
            float t = Age / (float)Lasts;
            float strong = State > 0f ? 1f + State / StormOrb.MostCharge : 0f;
            int seed = Projectile.identity * 31 + Age / 4 * 7;
            float width = (State > 0f ? 2.4f + 2.4f * strong : Leap ? 1.6f : 2.6f) * (1f - t * 0.75f);
            SpellArt.Lightning(From, to, width, seed, 22f + 10f * strong, Leap ? 0f : 0.3f + 0.15f * strong, Tones, t < 0.6f ? 1f : (1f - t) * 2.5f);
            return false;
        }
    }
}

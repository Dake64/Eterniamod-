using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Items.Weapons.Promotion;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.GunMoves;

namespace Eternia.Content.Projectiles.Ranger.EnergyMoves
{
    // THE ENERGY SIDEARM'S CLIP (D-077, 2026-12-25): the eighth shot sends it up over the gun with that ping everybody
    // knows. It comes down again to the hand, and the moment it glints there is the beat: a shot pressed on
    // it hits twice as hard. Only a sight; the gun keeps the time (EnergySidearm).
    public class SpentClip : EnergyMove
    {
        private static readonly Color Brass = new Color(236, 184, 84);
        private static readonly Color Shade = new Color(140, 84, 34);
        private static readonly Color Dark = new Color(30, 18, 14);
        private static readonly Color Hot = new Color(255, 236, 170);

        protected override int Lasts => EnergySidearm.BeatTicks + EnergySidearm.BeatSlack + 4;

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => false;

        // It was caught by the shot it was waiting for.
        private bool Caught => State == 1f;

        public void Catch()
        {
            State = 1f;
            Projectile.timeLeft = Math.Min(Projectile.timeLeft, 2);
            Projectile.netUpdate = true;
        }

        protected override void Begins()
        {
            // (the ping: a bell, high)
            SoundEngine.PlaySound(SoundID.Item35 with { Volume = 0.8f, Pitch = 0.75f }, Projectile.Center);
            ParticleBursts.Sparks(Projectile.Center, Hot, 5, 3f, 16);
        }

        protected override void Lives()
        {
            // up, and down to the same hand, whatever its owner does meanwhile
            float t = Age / (float)EnergySidearm.BeatTicks, up = 4f * t * (1f - t);
            Projectile.Center = Owner.MountedCenter + new Vector2(Owner.direction * (14f + 6f * up), -8f - 46f * up) * new Vector2(1f, Owner.gravDir);

            if (Age == EnergySidearm.BeatTicks && Mine)
            {
                SoundEngine.PlaySound(SoundID.MenuTick with { Volume = 0.8f, Pitch = 0.6f }, Projectile.Center);
                ShotFx.Twinkle(Projectile.Center, Color.White, 6, 12);
            }
        }

        public override void OnKill(int timeLeft)
        {
            if (Caught)
            {
                ParticleBursts.Ring(Projectile.Center, Hot, 4f, 30f, 14, 2);
                ShotFx.Twinkle(Projectile.Center, Hot, 7, 14, diagonal: true);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Age > EnergySidearm.BeatTicks + EnergySidearm.BeatSlack)
            {
                return false;
            }

            float away = EnergySidearm.BeatTicks - Age;
            Vector2 along = (Age * 0.42f).ToRotationVector2();
            bool beat = Math.Abs(away) <= EnergySidearm.BeatSlack;
            ArtCells.Begin();
            ArtCells.Strip(Projectile.Center - along * 7f, along, 14f, 4.4f, (s, b) => beat ? (Math.Abs(b) < 2f ? Color.White : Hot) : (int)(s / 3.4f) % 2 == 0 ? Brass : b < 0f ? Hot : Shade);
            ArtCells.End(LitAt(Projectile.Center, 0.6f), Dark);

            // the ring that shuts on it: shut, shoot
            if (Mine)
            {
                float r = 9f + Math.Max(0f, away) * 0.9f;
                ArtCells.Begin();
                ArtCells.Band(Projectile.Center, r, r + 2.2f, 0f, MathHelper.TwoPi, (s, b) => beat ? Color.White : (int)(s * 16f) % 2 == 0 ? Color.Transparent : Hot);
                ArtCells.End(Color.White, Color.Transparent, beat ? 1f : 0.7f);
            }

            return false;
        }
    }
}

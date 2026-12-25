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
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Projectiles.Ranger.LabMoves
{
    // A CHARGE THAT WAITS (D-077, 2026-12-24): what a round of the Pulse Launcher leaves where it lands -- on a wall, on the
    // floor, on a foe -- beating faster and faster until the button is pressed. All at once is worth more
    // than one by one: each makes the others hit harder.
    //
    // ai[0] the foe it is on (index plus one; 0: the world), and its velocity where on it; ai[1] 0 it waits, above
    // zero the ticks to its blast, -1 it went.
    public class PulseMine : GunSpell
    {
        private const float Reach = 66f;

        private static readonly Color Shell = new Color(108, 132, 92);
        private static readonly Color Olive = new Color(62, 80, 60);
        private static readonly Color Dark = new Color(18, 26, 26);
        private static readonly Color Pulse = new Color(118, 255, 176);
        private static readonly Color Pale = new Color(226, 255, 232);
        private static readonly Color[] Tones = { new Color(240, 255, 240), new Color(132, 255, 176), new Color(34, 190, 130), new Color(12, 78, 88) };

        private int since;

        protected override int Lasts => PulseLauncher.MineTicks;

        protected override int Size => 12;

        protected override int MostFoes => 4;

        public bool Waits => State == 0f;

        private bool Went => State < 0f;

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanDamage() => Went && since <= 3 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, Reach);

        protected override void Begins() => SoundEngine.PlaySound(SoundID.Item108 with { Volume = 0.3f, Pitch = 0.6f, MaxInstances = 3 }, Projectile.Center);

        // It goes off in this many ticks, with so many others. On the shooter's client.
        public void Go(int wait, int together)
        {
            State = 1f + wait;
            Projectile.damage = Math.Max(1, (int)(Projectile.damage * PulseLauncher.Together(together) + 0.5f));
            Projectile.timeLeft = Math.Max(Projectile.timeLeft, wait + 30);
            Projectile.netUpdate = true;
        }

        protected override void Lives()
        {
            if (Went)
            {
                since++;
                return;
            }

            if (Projectile.ai[0] > 0f && FoeOf(Projectile.ai[0]) is NPC foe)
            {
                Projectile.Center = foe.Center + Projectile.velocity;
            }
            else if (Projectile.ai[0] > 0f && Waits && Mine)
            {
                Go(4, 1);                                          // its foe is gone: so is it
            }

            if (Mine && Waits && Projectile.timeLeft < 30)
            {
                Go(0, 1);
            }

            Lighting.AddLight(Projectile.Center, 0.1f, 0.3f, 0.18f);

            if (State > 0f && --State <= 0f)
            {
                State = -1f;
                Projectile.timeLeft = 20;
                since = 0;
                Blast();
            }
        }

        private void Blast()
        {
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.4f, Pitch = 0.45f, MaxInstances = 5 }, Projectile.Center);
            ParticleBursts.Ring(Projectile.Center, Pulse, 6f, Reach, 14, 2);
            ParticleBursts.Sparks(Projectile.Center, Pulse, 6, 5f, 18);
            ShotFx.Punch(Projectile.Center, 1.2f, 6);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Went)
            {
                SpellArt.Blast(Projectile.Center, Reach, since / 20f, Projectile.identity * 7, Tones);
                return false;
            }

            // a studded shell with a light in it; the light beats, slow at first
            float old = Math.Min(1f, Age / 240f);
            int beat = (int)MathHelper.Lerp(44f, 20f, old);
            bool on = State > 0f ? Age % 6 < 3 : Age % beat < 8;
            Vector2 at = Projectile.Center;
            ArtCells.Begin();
            SpellArt.Cells(at, 9f, 9f, (dx, dy) =>
            {
                float d = (float)Math.Sqrt(dx * dx + dy * dy), a = (float)Math.Atan2(dy, dx) + Projectile.identity;
                bool stud = Math.Abs((float)Math.Sin(a * 2f)) > 0.86f;

                if (d > (stud ? 9f : 7f))
                {
                    return Color.Transparent;
                }

                return d < 3.4f ? on ? (d < 1.8f ? Color.White : Pulse) : Olive : d > 7f ? Olive : dx + dy < 0f ? Shell : Olive;
            });

            ArtCells.End(LitAt(at, 0.5f), Dark);

            // its beat, in the air: one thin ring, half seen
            if (on)
            {
                float r = 11f + Age % beat;
                ArtCells.Begin();
                ArtCells.Band(at, r, r + 2f, 0f, MathHelper.TwoPi, (s, b) => (int)(s * 24f) % 3 == 0 ? Color.Transparent : Pale);
                ArtCells.End(Color.White, Color.Transparent, 0.5f);
            }

            return false;
        }
    }
}

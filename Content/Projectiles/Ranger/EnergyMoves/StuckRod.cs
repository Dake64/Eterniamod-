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
    // THE RAILGUN MK II'S ROD, STUCK (D-077, 2026-12-25): it stays where it ended -- in the wall, in the foe -- until the
    // gun's magnet calls. Then every rod comes home at once, through whoever is in the way.
    //
    // ai[0] its turn; ai[1] 1 once called; ai[2] the foe it is in (index plus one), its velocity where on it.
    public class StuckRod : EnergyMove
    {
        private static readonly Color Steel = new Color(214, 224, 236);
        private static readonly Color Grey = new Color(132, 144, 166);
        private static readonly Color Dark = new Color(30, 32, 44);
        private static readonly Color Red = new Color(255, 96, 72);
        private static readonly Color Pale = new Color(255, 214, 190);

        private float speed;

        protected override int Lasts => RailgunMkII.RodTicks;

        protected override int Size => 14;

        public bool Called => State == 1f;

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanDamage() => Called ? null : false;

        // The magnet. On the shooter's client.
        public void Call()
        {
            State = 1f;
            Projectile.ai[2] = 0f;
            Projectile.timeLeft = 180;
            Projectile.netUpdate = true;
        }

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item52 with { Volume = 0.5f, Pitch = 0.4f, MaxInstances = 3 }, Projectile.Center);
            ParticleBursts.Sparks(Projectile.Center, Pale, 5, 3.4f, 16);
        }

        protected override void Lives()
        {
            if (!Called)
            {
                if (FoeOf(Projectile.ai[2]) is NPC foe)
                {
                    Projectile.Center = foe.Center + Projectile.velocity;
                }

                return;
            }

            // out it comes, slowly, and then nothing holds it
            Vector2 home = Shoulder + new Vector2(Owner.direction * 16f, 0f), way = home - Projectile.Center;
            speed = Math.Min(30f, speed + (Age % 2 == 0 ? 1.4f : 0.8f));
            float away = way.Length();

            if (away < speed + 14f)
            {
                ShotFx.Twinkle(home, Pale, 4, 10);
                SoundEngine.PlaySound(SoundID.Item149 with { Volume = 0.5f, Pitch = 0.3f, MaxInstances = 6 }, home);
                Projectile.Kill();
                return;
            }

            way /= away;
            Projectile.Center += way * speed;
            Projectile.ai[0] = Utils.AngleLerp(Projectile.ai[0], way.ToRotation() + MathHelper.Pi, 0.25f);
            Lighting.AddLight(Projectile.Center, 0.6f, 0.2f, 0.15f);

            if (!Main.dedServ)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center, -way * 1.4f, Red, 14, 2));
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ParticleBursts.Sparks(target.Center, Pale, 7, 5f, 18);
            ShotFx.Punch(target.Center, 1f, 6);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 along = Projectile.ai[0].ToRotationVector2();
            bool called = Called;
            float hum = called ? 0f : 0.7f * (float)Math.Sin(Math.Min(Age, 14) * 1.6f) * Math.Max(0f, 1f - Age / 14f) * 4f;
            Vector2 at = Projectile.Center + new Vector2(-along.Y, along.X) * hum;

            if (called)
            {
                // the line of the magnet that has it
                Vector2 home = Shoulder + new Vector2(Owner.direction * 16f, 0f);
                ShotFx.Arc(at, home, Red, 10f, (int)(Main.GameUpdateCount / 3) + Projectile.identity * 13, 0.35f);
            }

            ArtCells.Begin();
            ArtCells.Strip(at - along * 17f, along, 34f, 3.4f, (s, b) =>
            {
                float half = s > 27f ? (34f - s) * 0.5f : 3.2f;

                if (Math.Abs(b) > half)
                {
                    return Color.Transparent;
                }

                return s < 4f || s > 9f && s < 12f ? Red : b < 0f ? Steel : Grey;
            });
            ArtCells.End(LitAt(at, called ? 0.8f : 0.25f), Dark);

            if (!called && Age % 60 < 8)
            {
                ShotFx.Flare(at - along * 14f, Red, 3, 0.7f);
            }

            return false;
        }
    }
}

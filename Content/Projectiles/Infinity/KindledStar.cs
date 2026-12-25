using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Infinity
{
    // THE FOUR LIGHTS OF A MANA SPARK THROWN AS ONE (D-077): a great star that flies straight and bursts on the
    // first foe, the first wall, or where the cursor was.
    //
    // ai[0]: the ticks it has to fly. ai[1]: 0 flying, 1 burst.
    public class KindledStar : InfinitySpell
    {
        private const int BurstTicks = 20;

        protected override int Lasts => 120;

        protected override int Size => 22;

        protected override int MostFoes => State > 0f ? 5 : 0;

        private int Burst => (int)Projectile.localAI[1];

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = true;
        }

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item9 with { Volume = 0.8f, Pitch = -0.3f }, Projectile.Center);
        }

        protected override void Lives()
        {
            Lighting.AddLight(Projectile.Center, new Vector3(0.5f, 0.7f, 1.1f));

            if (State > 0f)
            {
                Projectile.velocity = Vector2.Zero;

                if (++Projectile.localAI[1] == 1f)
                {
                    Projectile.timeLeft = BurstTicks;
                    SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.55f, Pitch = 0.5f }, Projectile.Center);
                    ParticleBursts.Ring(Projectile.Center, PureMana.Blue[1], 8f, ManaSpark.StarRadius, 18, 2);
                    ParticleBursts.Sparks(Projectile.Center, PureMana.Blue[0], 14, 6f, 22);
                    ShotFx.Punch(Projectile.Center, 2f, 8);
                }

                return;
            }

            if (Mine && Age >= Math.Max(4f, Projectile.ai[0]))
            {
                Goes();
            }

            if (!Main.dedServ)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + Main.rand.NextVector2Circular(9f, 9f), -Projectile.velocity * 0.08f, Main.rand.NextBool() ? PureMana.Blue[1] : PureMana.Blue[2], 22, Main.rand.NextBool(3) ? 2 : 1));
            }
        }

        private void Goes()
        {
            State = 1f;
            Projectile.velocity = Vector2.Zero;
            Projectile.netUpdate = true;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Goes();
            return false;
        }

        // (it is the burst that strikes; a foe in its way sets it off)
        public override bool? CanDamage() => State == 0f || Burst < 4 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            State > 0f ? CircleHits(targetHitbox, Projectile.Center, ManaSpark.StarRadius) : null;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SourceDamage *= ManaSpark.StarShare;

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (State == 0f)
            {
                Goes();
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float t = Burst / (float)BurstTicks, spin = Age * 0.16f;

            if (State > 0f)
            {
                float swell = 1f - (float)Math.Pow(1f - Math.Min(1f, t * 2f), 3);
                Mage.SpellArt.Blast(Projectile.Center, ManaSpark.StarRadius * 0.8f, t, Projectile.identity, PureMana.Blue);
                KindledLight.Star(Projectile.Center, ManaSpark.StarRadius * 1.25f * swell, 0f, PureMana.Blue, (1f - t) * (1f - t));
                return false;
            }

            ShotFx.Halo(Projectile.Center, PureMana.Blue[2], 2, 0.6f);
            KindledLight.Star(Projectile.Center, 26f, spin, PureMana.Blue, 0.75f);
            KindledLight.Star(Projectile.Center, 20f, -spin + MathHelper.PiOver4, PureMana.Blue, 1f);
            return false;
        }
    }
}

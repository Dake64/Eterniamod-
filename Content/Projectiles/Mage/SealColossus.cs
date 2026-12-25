using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Mage
{
    // FOUR SEALS THE SAME: a colossus of that element, slow, that goes through everyone and every wall.
    public class SealColossus : StaffSpell
    {
        protected override int Lasts => 90;

        protected override int Size => 20;

        private float Radius => (Awakened ? 60f : 40f) * MathHelper.Clamp(Age / 10f, 0.2f, 1f);

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item88 with { Volume = 0.6f, Pitch = -0.4f }, Projectile.Center);
        }

        protected override void Lives()
        {
            Color[] tones = SpellArt.Tones(Element);
            Lighting.AddLight(Projectile.Center, tones[1].ToVector3());

            if (Age % 6 == 0)
            {
                ShotFx.Punch(Projectile.Center, 0.8f, 6);
            }

            if (!Main.dedServ)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + Main.rand.NextVector2CircularEdge(Radius, Radius), -Projectile.velocity * 0.15f, tones[Main.rand.Next(1, 3)], 28, 2));
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, Radius);

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ShotFx.Shards(target.Center, SpellArt.Tones(Element)[1], 10, 5f, 0.05f, 28);
            ShotFx.Punch(target.Center, 2f, 8);
        }

        public override void OnKill(int timeLeft)
        {
            ShotFx.Shards(Projectile.Center, SpellArt.Tones(Element)[1], 24, 6f, 0.04f, 34);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            SpellArt.Orb(Projectile.Center, Radius, Element, Age, Projectile.velocity);
            return false;
        }
    }
}

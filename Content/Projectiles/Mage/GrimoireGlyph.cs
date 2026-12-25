using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Particles;
using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles.Mage
{
    // A SIGN OFF THE GRIMOIRE'S PAGE (D-077, 2026-12-24): its element's old mark, written in the air and sent.
    // ai[1] = 1: loosed by the seals, it looks for its own foe.
    public class GrimoireGlyph : StaffSpell
    {
        protected override int Lasts => 130;

        protected override int Size => 18;

        public override bool Steered => State > 0f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = true;
        }

        protected override void Begins()
        {
            Projectile.penetrate = Element == ElementalAttunement.Wind ? 2 : 1;
        }

        protected override void Lives()
        {
            Lighting.AddLight(Projectile.Center, SpellArt.Tones(Element)[1].ToVector3() * 0.7f);

            if (State > 0f && Age > 12 && Nearest(Projectile.Center, 520f) is NPC foe)
            {
                float speed = Projectile.velocity.Length();
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, (foe.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * Math.Max(12f, speed), 0.12f);
            }

            if (!Main.dedServ && Age % 2 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + Main.rand.NextVector2Circular(9f, 9f), -Projectile.velocity * 0.05f, SpellArt.Tones(Element)[Main.rand.Next(0, 3)], 20));
            }
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item27 with { Volume = 0.35f, Pitch = 0.4f }, Projectile.Center);
            ShotFx.Shards(Projectile.Center, SpellArt.Tones(Element)[1], 9, 3.4f, 0.05f, 26);
            ParticleBursts.Ring(Projectile.Center, SpellArt.Tones(Element)[1], 6f, 26f, 14, 2);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            for (int i = 2; i > 0; i--)
            {
                SpellArt.Sign(Projectile.Center - Projectile.velocity * 0.9f * i, 13f - i * 2f, Element, 0.4f / i);
            }

            SpellArt.Sign(Projectile.Center, 13f + (float)Math.Sin(Age * 0.3f), Element, 1f);
            return false;
        }
    }
}

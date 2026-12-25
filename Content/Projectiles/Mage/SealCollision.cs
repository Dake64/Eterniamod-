using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Mage
{
    // TWO SEALS AND TWO: the first element and the second rush at each other from both sides of the cursor,
    // and burst where they meet. ai[1]: the seals' code.
    public class SealCollision : StaffSpell
    {
        private const int Rush = 18;
        private const int BlastTicks = 22;
        private const float Apart = 190f;

        protected override int Lasts => Rush + BlastTicks;

        protected override int MostFoes => 8;

        private float Radius => Awakened ? 140f : 100f;

        private int Other => GrimoireSeals.At((int)State, 2);

        private float Off => Apart * (1f - (float)Math.Pow(Math.Min(1f, Age / (float)Rush), 2.2));

        public override bool ShouldUpdatePosition() => false;

        protected override void Lives()
        {
            if (Age == Rush)
            {
                SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.8f }, Projectile.Center);
                SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.4f, Pitch = 0.2f }, Projectile.Center);
                ShotFx.Punch(Projectile.Center, 5f, 12);
                ParticleBursts.Ring(Projectile.Center, SpellArt.Tones(Element)[1], 14f, Radius + 24f, 22, 2);
                ShotFx.Shards(Projectile.Center, SpellArt.Tones(Element)[1], 16, 7f, 0.05f, 34);
                ShotFx.Shards(Projectile.Center, SpellArt.Tones(Other)[1], 16, 7f, 0.05f, 34);
            }

            Lighting.AddLight(Projectile.Center, SpellArt.Tones(Element)[1].ToVector3());
        }

        public override bool? CanDamage() => Age >= Rush && Age < Rush + 4 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, Radius);

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = target.Center.X < Projectile.Center.X ? -1 : 1;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Age < Rush)
            {
                SpellArt.Orb(Projectile.Center - new Vector2(Off, 0f), 22f, Element, Age, Vector2.UnitX);
                SpellArt.Orb(Projectile.Center + new Vector2(Off, 0f), 22f, Other, Age, -Vector2.UnitX);
                return false;
            }

            // each half of the blast is the element that came from that side; they mix where they met
            float t = (Age - Rush) / (float)BlastTicks;
            Color[] one = SpellArt.Tones(Element), other = SpellArt.Tones(Other);
            SpellArt.Blast(Projectile.Center, Radius, t, Projectile.identity, one, other);
            return false;
        }
    }
}

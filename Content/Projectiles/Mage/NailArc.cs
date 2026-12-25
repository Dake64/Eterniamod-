using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Mage
{
    // LIGHTNING BETWEEN TWO NAILS (D-077): from its centre along its velocity, through whoever stands there.
    public class NailArc : StaffSpell
    {
        private static readonly Color[] Blood = { new Color(255, 244, 240), new Color(255, 150, 150), new Color(226, 52, 76), new Color(104, 18, 52) };

        protected override int Lasts => 12;

        protected override bool HasElement => false;

        protected override int MostFoes => 5;

        private Vector2 To => Projectile.Center + Projectile.velocity;

        public override bool ShouldUpdatePosition() => false;

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item93 with { Volume = 0.3f, Pitch = 0.3f, MaxInstances = 2 }, Projectile.Center);
            ParticleBursts.Sparks(To, Blood[1], 3, 3f, 12);
        }

        protected override void Lives()
        {
            Lighting.AddLight(Vector2.Lerp(Projectile.Center, To, 0.5f), 0.7f, 0.2f, 0.25f);
        }

        public override bool? CanDamage() => Age <= 3 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float at = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, To, 14f, ref at);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.Knockback *= 0f;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float t = Age / (float)Lasts;
            SpellArt.Lightning(Projectile.Center, To, 2.4f * (1f - t * 0.6f), Projectile.identity * 31 + Age / 4 * 7, 14f, 0.1f, Blood, t < 0.5f ? 1f : (1f - t) * 2f);
            return false;
        }
    }
}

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
    // A STROKE BETWEEN TWO POINTS (D-077, 2026-12-24, the lab): what a coin, a node or a charge throws. It is there all at
    // once, strikes what is on its way in its first moment, and fades. Its place is where it starts;
    // ai[0], ai[1] where it ends; ai[2] what it carries (0: only light, it strikes nobody).
    public abstract class LabRay : GunSpell
    {
        protected override int Lasts => 16;

        protected virtual float Wide => 14f;

        protected override int MostFoes => 4;

        protected Vector2 End => new Vector2(Projectile.ai[0], Projectile.ai[1]);

        protected float Carries => Projectile.ai[2];

        protected float Fade => Projectile.timeLeft / (float)Lasts;

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanDamage() => Carries > 0f && Age <= 2 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float at = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, End, Wide, ref at);
        }

        protected override void Lives()
        {
            Vector2 way = End - Projectile.Center;

            for (float t = 0f; t <= 1f; t += 0.125f)
            {
                Lighting.AddLight(Projectile.Center + way * t, 0.3f * Fade, 0.45f * Fade, 0.7f * Fade);
            }
        }
    }
}

using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Guardian;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Guardian
{
    // The blow that was turned (the Training Shield's parry, D-077), going back: a crescent of gold that
    // opens as it flies and passes through whoever is in the way.
    public class ParryCrescent : ShieldEcho
    {
        public const float Speed = 15f;

        private static readonly Color Gold = new Color(255, 206, 92);
        private static readonly Color Deep = new Color(206, 116, 30);

        protected override int Lasts => 26;

        private float Open => 22f + 1.5f * Age;

        protected override void Lives()
        {
            Projectile.velocity *= 0.985f;
            Lighting.AddLight(Projectile.Center, Gold.ToVector3() * 0.7f);

            if (!Main.dedServ && Age % 2 == 0)
            {
                Vector2 side = Projectile.velocity.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2) * Main.rand.NextFloat(-Open, Open);
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + side, Projectile.velocity * 0.2f, Gold, 14));
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 side = Projectile.velocity.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2) * Open;
            float point = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center - side, Projectile.Center + side, 26f, ref point);
        }

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            ParticleBursts.Sparks(target.Center, Gold, 10, 5f, 20);
            ShotFx.Twinkle(target.Center, Color.White, 6, 14);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float way = Projectile.velocity.ToRotation();
            float fade = MathHelper.Clamp(Projectile.timeLeft / 8f, 0f, 1f);
            float r = Open * 1.25f;
            Vector2 centre = Projectile.Center - way.ToRotationVector2() * r * 0.75f;
            ArtCells.Begin();

            // thick in its middle, to nothing at the horns; its outer edge white
            ArtCells.Band(centre, r - 16f, r, way - 1.05f, way + 1.05f, (t, a) =>
            {
                float full = (float)Math.Sin(t * MathHelper.Pi);
                float into = 1f - a;

                if (into > full * full * 0.95f)
                {
                    return Color.Transparent;
                }

                return into < 0.2f ? Color.White : into < 0.55f ? Gold : Deep;
            });

            ArtCells.End(Color.White, new Color(96, 40, 10), fade);
            return false;
        }
    }
}

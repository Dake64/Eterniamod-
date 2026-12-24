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
    // THE CHORD (the Mythril Bulwark, D-077): everything that rang in the shield, going out ahead: bows of
    // sound, one more for each blow, that open as they go and shake as they pass. ai[0]: how many.
    public class ResonanceWave : ShieldEcho
    {
        public const float Speed = 12f;

        private static readonly Color Note = new Color(140, 244, 196);
        private static readonly Color Deep = new Color(44, 150, 122);

        protected override int Lasts => 32;

        private int Rings => Math.Max(1, (int)Projectile.ai[0]);

        // How far it opens to each side of its way.
        private float Open => 20f + (1.5f + 0.5f * Rings) * Age;

        protected override void Lives()
        {
            Lighting.AddLight(Projectile.Center, Note.ToVector3() * 0.5f);

            if (!Main.dedServ && Age % 3 == 0)
            {
                Vector2 side = Projectile.velocity.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2) * Main.rand.NextFloat(-Open, Open);
                ParticleBursts.Motes(Projectile.Center + side, Note, 1, 2f, 24);
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 side = Projectile.velocity.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2) * Open;
            float point = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center - side, Projectile.Center + side, 30f, ref point);
        }

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            SoundEngine.PlaySound(SoundID.Item35 with { Volume = 0.35f, Pitch = 0.4f }, target.Center);
            ParticleBursts.Ring(target.Center, Note, 6f, 32f, 14, 2);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float way = Projectile.velocity.ToRotation();
            Vector2 forward = way.ToRotationVector2();
            float fade = MathHelper.Clamp(Projectile.timeLeft / 12f, 0f, 1f);
            float r = Open * 1.3f + 10f, half = (float)Math.Asin(MathHelper.Clamp(Open / r, 0f, 1f));
            int age = Age;
            ArtCells.Begin();

            for (int i = 0; i <= Rings; i++)
            {
                // each bow behind the last, shaking the other way
                int n = i;
                float back = 13f * i;
                Vector2 centre = Projectile.Center - forward * (r + back);
                float wide = half * (1f - 0.12f * i);
                float bright = 1f - 0.2f * i;
                ArtCells.Band(centre, r - 7f, r + 5f, way - wide, way + wide, (t, a) =>
                {
                    // the line of it trembles: a string, plucked
                    float tremble = 0.5f + 0.3f * (float)Math.Sin(t * 26f + age * (n % 2 == 0 ? 1.1f : -1.1f)) * (float)Math.Sin(t * MathHelper.Pi);
                    float off = Math.Abs(a - tremble);
                    float ends = (float)Math.Sin(t * MathHelper.Pi);
                    return off < 0.13f ? Veil(Color.Lerp(Note, Color.White, 0.6f), bright * ends * fade) : off < 0.32f ? Veil(Deep, 0.9f * bright * ends * fade) : Color.Transparent;
                });
            }

            ArtCells.End(Color.White, Color.Transparent);
            return false;
        }
    }
}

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
    // THE ION RIFLE'S EYE IN THE SKY (D-077, 2026-12-25): it looks for a moment, three thin lines that close on one place; then
    // the sky comes down there, and walks after the cursor.
    //
    // Its place is the middle of the ray, on the floor's height; ai[0] where the shooter wants it.
    public class OrbitalRay : EnergyMove
    {
        private const float High = 1200f;

        private static readonly Color White = new Color(255, 255, 255);
        private static readonly Color Pale = new Color(194, 246, 255);
        private static readonly Color Cyan = new Color(84, 196, 246);
        private static readonly Color Deep = new Color(28, 72, 150);

        private float floor;

        protected override int Lasts => IonRifle.LockTicks + IonRifle.RayTicks + 10;

        protected override int Every => IonRifle.RayEvery;

        private bool Falls => Age > IonRifle.LockTicks && Projectile.timeLeft > 10;

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanDamage() => Falls ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            targetHitbox.Intersects(new Rectangle((int)(Projectile.Center.X - IonRifle.RayWide / 2f), (int)(floor - High), (int)IonRifle.RayWide, (int)High + 8));

        protected override void Begins()
        {
            floor = Projectile.Center.Y;
            SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.6f, Pitch = 0.5f }, Projectile.Center);
        }

        protected override void Lives()
        {
            if (Mine && Age % 5 == 0)
            {
                Projectile.ai[0] = Main.MouseWorld.X;
                Projectile.netUpdate = true;
            }

            float to = Projectile.ai[0] == 0f ? Projectile.Center.X : Projectile.ai[0];
            float most = Falls ? IonRifle.RaySpeed : IonRifle.RaySpeed * 2f;
            Projectile.position.X += MathHelper.Clamp(to - Projectile.Center.X, -most, most);
            floor = Guardian.ShieldGround.Floor(Projectile.Center.X, floor, 6, 24) ?? floor;
            Projectile.position.Y = floor - Projectile.height / 2f;

            if (Age == IonRifle.LockTicks)
            {
                SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.9f, Pitch = -0.4f }, Projectile.Center);
                SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.7f, Pitch = -0.2f }, Projectile.Center);
                ParticleBursts.Ring(Projectile.Center, Pale, 10f, 110f, 22, 3);
                ShotFx.Punch(Projectile.Center, 5f, 16);
            }

            if (!Falls)
            {
                return;
            }

            for (float up = 0f; up < 480f; up += 60f)
            {
                Lighting.AddLight(Projectile.Center - new Vector2(0f, up), 0.5f, 0.9f, 1.2f);
            }

            if (!Main.dedServ)
            {
                Vector2 foot = new Vector2(Projectile.Center.X + Main.rand.NextFloat(-22f, 22f), floor);
                ParticleSystem.Spawn(new PixelParticle(foot, new Vector2(Main.rand.NextFloat(-4f, 4f), Main.rand.NextFloat(-6f, -2f)), Main.rand.NextBool() ? Pale : Cyan, 26, 2) { Gravity = 0.25f });
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone) => ParticleBursts.Sparks(target.Center, Pale, 4, 5f, 14);

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 foot = new Vector2(Projectile.Center.X, floor);
            float top = Math.Max(foot.Y - High, Main.screenPosition.Y - 8f);

            if (foot.Y < top)
            {
                return false;
            }

            if (Age <= IonRifle.LockTicks)
            {
                // it looks: two lines close on the third, and a mark on the floor closes with them
                float t = Age / (float)IonRifle.LockTicks, off = 62f * (1f - t) * (1f - t);
                bool on = t < 0.7f || Age % 4 < 2;
                ArtCells.Begin();
                ArtCells.Box(new Vector2(foot.X - 1f, top), 1, (int)((foot.Y - top) / 2f), Glow(Cyan, 0.5f));

                if (on)
                {
                    for (int side = -1; side <= 1; side += 2)
                    {
                        for (float y = top; y < foot.Y; y += 12f)
                        {
                            ArtCells.Box(new Vector2(foot.X + side * off, y), 1, 3, Glow(Pale, 0.8f));
                        }
                    }
                }

                float r = 10f + off * 0.6f, turn = Age * 0.05f;
                ArtCells.Band(foot - new Vector2(0f, 2f), r, r + 3f, turn, turn + MathHelper.TwoPi, (s, b) => (int)(s * 8f) % 2 == 0 ? Pale : Color.Transparent);
                ArtCells.End(Color.White, Color.Transparent);
                return false;
            }

            float since = Age - IonRifle.LockTicks, open = Math.Min(1f, since / 5f) * Math.Min(1f, Projectile.timeLeft / 10f);
            float half = IonRifle.RayWide / 2f * open;
            Vector2 middle = new Vector2(foot.X, (top + foot.Y) / 2f);
            SpellArt.Fill(middle, half + 12f, (foot.Y - top) / 2f, (dx, dy) =>
            {
                float y = dy + middle.Y, low = Math.Max(0f, 1f - (foot.Y - y) / 26f);
                float wave = 2.6f * (float)Math.Sin(y * 0.045f + since * 0.9f) + 1.6f * (float)Math.Sin(y * 0.11f + since * 1.5f);
                float edge = half + wave + 11f * low * low, a = Math.Abs(dx);

                if (a > edge)
                {
                    return Color.Transparent;
                }

                float streak = (float)Math.Sin(y * 0.03f + since * 1.2f + dx * 0.5f);
                return a < edge * 0.42f ? White : a < edge * 0.68f ? (streak > 0.5f ? White : Pale) : a < edge * 0.88f ? Cyan : Glow(Deep, 0.9f);
            }, 0.96f);

            // where it strikes the floor
            ShotFx.Halo(foot, Cyan, 4, 0.5f * open);
            ShotFx.Flare(foot - new Vector2(0f, 4f), White, 16, open);
            return false;
        }
    }
}

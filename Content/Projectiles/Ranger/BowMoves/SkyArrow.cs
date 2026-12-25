using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.BowMoves
{
    // THE WOODLAND LONGBOW'S HIGH SHOT (D-077, 2026-12-24): up through the leaves and down on the cursor, whatever is in
    // the way. Two or three sent up together come down one after another, like the first drops of rain.
    public class SkyArrow : SkyShot
    {
        private static readonly Color Leaf = new Color(140, 214, 96);
        private static readonly Color Birch = new Color(236, 220, 178);
        private static readonly Color Wood = new Color(150, 118, 76);

        protected override int Rises => 22;

        protected override float Slant => 90f * ((int)Projectile.ai[0] % 2 * 2 - 1);

        protected override int MostFoes => 2;

        protected override void Flies()
        {
            if (Falling && !Main.dedServ && Age % 3 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center, Main.rand.NextVector2Circular(0.6f, 0.4f) + new Vector2(0f, -1f), Leaf, 22));
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) =>
            modifiers.SourceDamage *= WoodlandLongbow.FarScale(Owner, target);

        public override void OnKill(int timeLeft)
        {
            if (!Falling || Main.dedServ)
            {
                return;
            }

            SoundEngine.PlaySound(SoundID.Dig with { Volume = 0.6f, Pitch = 0.2f }, Projectile.Center);
            ShotFx.Shards(Projectile.Center, Leaf, 7, 3f, 0.12f, 30, glowing: false);
            ParticleBursts.Puff(Projectile.Center, new Color(150, 132, 96), 3, 24);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Away || Seen <= 0f)
            {
                return false;
            }

            Vector2 way = Projectile.rotation.ToRotationVector2();
            float tail = Falling ? 74f : 40f;
            ArtCells.Begin();
            // (a streak of wind, then the arrow over it)
            ArtCells.Strip(Projectile.Center - way * 26f, -way, tail, 3f, (s, b) => Math.Abs(b) < 2.4f * (1f - s / tail) ? Glow(Leaf, 0.5f * (1f - s / tail)) : Color.Transparent);
            ArtCells.End(Color.White, Color.Transparent, Seen);
            ArtCells.Begin();
            ArtCells.Strip(Projectile.Center + way * 10f, -way, 38f, 5f, (s, b) =>
            {
                float a = Math.Abs(b);
                return s < 9f ? (a < s * 0.42f + 0.6f ? (b < 0f ? new Color(232, 238, 244) : new Color(150, 160, 178)) : Color.Transparent)
                    : s > 28f && a < 4.6f - (s - 28f) * 0.12f && a > (s - 28f) * 0.1f ? (b < 0f ? Leaf : new Color(74, 140, 62))
                    : a < 1.3f ? (b < 0f ? Birch : Wood) : Color.Transparent;
            });
            ArtCells.End(LitAt(Projectile.Center, 0.35f), new Color(32, 30, 22), Seen);
            return false;
        }
    }
}

using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Ranger.GunMoves
{
    // THE FLOWER'S SEED (D-077, 2026-12-24): a hard little thing with a tuft behind it, turning as it goes. ai[1] 0 or 1:
    // which way it turns.
    public class FlowerSeed : GunSpell
    {
        private static readonly Color Leaf = new Color(150, 230, 96);
        private static readonly Color Brown = new Color(178, 112, 62);
        private static readonly Color Tuft = new Color(246, 250, 226);

        protected override int Lasts => 90;

        protected override int Size => 10;

        protected override int MostFoes => 1;

        protected override void Lives()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            Lighting.AddLight(Projectile.Center, 0.12f, 0.2f, 0.06f);

            if (Mine && Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height))
            {
                Projectile.Kill();
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Poisoned, 90);

            if (Mine)
            {
                Projectile.Kill();
            }
        }

        public override void OnKill(int timeLeft)
        {
            ShotFx.Shards(Projectile.Center, Tuft, 4, 1.6f, 0.02f, 36, glowing: false);
            ParticleBursts.Sparks(Projectile.Center, Leaf, 4, 3f, 14);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 way = Projectile.rotation.ToRotationVector2();
            float spin = Age * 0.5f * (State == 0f ? 1f : -1f);
            ArtCells.Begin();
            ArtCells.Strip(Projectile.Center + way * 7f, -way, 30f, 7f, (s, b) =>
            {
                if (s < 11f)
                {
                    return Math.Abs(b) > 3.6f * (float)Math.Sin(MathHelper.Pi * (s + 1f) / 13f) ? Color.Transparent : b < 0f ? Leaf : Brown;
                }

                // three hairs that wind round
                for (int i = 0; i < 3; i++)
                {
                    if (Math.Abs(b - (s - 11f) * 0.32f * (float)Math.Sin(spin + i * 2.1f + s * 0.12f)) < 1f)
                    {
                        return Veil(Tuft, 0.95f - (s - 11f) / 24f);
                    }
                }

                return Color.Transparent;
            });
            ArtCells.End(LitAt(Projectile.Center, 0.5f), Color.Transparent);
            return false;
        }
    }
}

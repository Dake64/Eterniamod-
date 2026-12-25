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
    // A SPLINTER OF THE WALL (D-077, 2026-12-24): a long icicle off the Frost Sweeper's wall. It goes through a foe and
    // on. ai[1] which of them it is: no two are cut alike.
    public class WallSplinter : GunSpell
    {
        private static readonly Color White = new Color(246, 254, 255);
        private static readonly Color Pale = new Color(186, 230, 250);
        private static readonly Color Blue = new Color(94, 160, 224);

        protected override int Lasts => 46;

        protected override int Size => 14;

        protected override int MostFoes => 2;

        protected override void Lives()
        {
            Projectile.velocity.Y += 0.12f;
            Projectile.rotation = Projectile.velocity.ToRotation();
            Lighting.AddLight(Projectile.Center, 0.1f, 0.2f, 0.28f);

            if (Mine && Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height))
            {
                Projectile.Kill();
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Frostburn, FrostSweeper.FrostburnTicks);
            ShotFx.Shards(Projectile.Center, Pale, 4, 2.6f, 0.2f, 24);
        }

        public override void OnKill(int timeLeft) => ShotFx.Shards(Projectile.Center, Pale, 5, 2.4f, 0.2f, 26);

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 way = Projectile.rotation.ToRotationVector2();
            float length = 24f + 12f * Hash((int)State * 5 + 1), half = 3.4f + 2f * Hash((int)State * 3 + 2);
            ArtCells.Begin();
            ArtCells.Strip(Projectile.Center - way * length * 0.55f, way, length, half + 1f, (s, b) =>
            {
                float t = s / length, wide = t < 0.3f ? half * (0.5f + t * 1.7f) : half * (1f - (t - 0.3f) / 0.7f);
                return Math.Abs(b) > wide ? Color.Transparent : b < -wide * 0.3f ? White : b < wide * 0.4f ? Pale : Blue;
            });
            ArtCells.End(LitAt(Projectile.Center, 0.6f), new Color(40, 78, 140), Math.Min(1f, Projectile.timeLeft / 10f));
            return false;
        }
    }
}

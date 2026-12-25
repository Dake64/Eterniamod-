using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Summoner.WhipMoves
{
    // A CALTROP (Thorn Lash; D-077, 2026-12-25; Poison Ivy): a barb of the volley that hits no foe takes root where it
    // falls, points up, and waits for one to step on it. ai[1]: which way it leans.
    public class ThornCaltrop : WhipSpell
    {
        public const int LastTicks = 420;

        private static readonly Color Stem = new Color(88, 128, 44);
        private static readonly Color Spine = new Color(206, 226, 122);
        private static readonly Color Bead = new Color(176, 92, 206);

        protected override int Lasts => LastTicks;
        protected override int Size => 18;
        protected override int MostFoes => 1;

        public override bool? CanDamage() => Age > 6 ? base.CanDamage() : false;

        protected override void Lives()
        {
            if (Age == 1 && !Main.dedServ)
            {
                ShotFx.Shards(Projectile.Center, Stem, 3, 1.2f, 0.15f, 18, glowing: false);
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.Struck(target, hit, damageDone);
            target.AddBuff(BuffID.Poisoned, 240);
            Projectile.Kill();
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.Knockback *= 0.3f;

        public override void OnKill(int timeLeft)
        {
            if (Main.dedServ)
            {
                return;
            }

            ShotFx.Shards(Projectile.Center, Spine, timeLeft > 0 ? 5 : 2, 2f, 0.15f, 20, glowing: false);

            if (timeLeft > 0)
            {
                SoundEngine.PlaySound(SoundID.Grass with { Pitch = 0.5f, Volume = 0.6f }, Projectile.Center);
            }
        }

        // Three spines that open as it roots, and a bead of venom on each point.
        public override bool PreDraw(ref Color lightColor)
        {
            float open = MathHelper.Clamp(Age / 8f, 0f, 1f), going = MathHelper.Clamp(Projectile.timeLeft / 40f, 0f, 1f);
            Vector2 foot = Projectile.Center + new Vector2(0f, 7f);
            ArtCells.Begin();

            for (int i = -1; i <= 1; i++)
            {
                float turn = i * 0.85f * open + State * 0.12f;
                Vector2 up = new Vector2(0f, -1f).RotatedBy(turn);
                float tall = (i == 0 ? 14f : 11f) * open;
                ArtCells.Line(foot, foot + up * tall * 0.6f, Stem, 2);
                ArtCells.Line(foot + up * tall * 0.6f, foot + up * tall, Spine);

                if ((Age / 12 + i) % 4 != 0)
                {
                    ArtCells.Dot(foot + up * (tall + 1f), Bead);
                }
            }

            ArtCells.Line(foot - new Vector2(5f, 0f), foot + new Vector2(5f, 0f), Stem);
            ArtCells.End(LitAt(Projectile.Center, 0.2f), new Color(22, 34, 12), going);
            return false;
        }
    }
}

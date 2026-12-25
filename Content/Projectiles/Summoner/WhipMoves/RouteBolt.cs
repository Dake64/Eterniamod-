using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Eternia.Content.Projectiles.Summoner.WhipMoves
{
    // What a drone fires along the Omega Lash's route (OmegaRoute; D-077, 2026-12-25): a short needle of light.
    public class RouteBolt : WhipSpell
    {
        private static readonly Color Line = new Color(120, 230, 255);

        protected override string Subclass => "Tech Summoner";
        protected override int Lasts => 34;
        protected override int Size => 10;
        protected override int MostFoes => 1;

        protected override void Begins()
        {
            Projectile.tileCollide = true;
            SoundEngine.PlaySound(SoundID.Item158 with { Pitch = 0.4f, Volume = 0.25f, MaxInstances = 4 }, Projectile.Center);
        }

        protected override void Lives() => Lighting.AddLight(Projectile.Center, 0.1f, 0.3f, 0.4f);

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.Struck(target, hit, damageDone);
            Projectile.Kill();
        }

        public override void OnKill(int timeLeft)
        {
            if (!Main.dedServ)
            {
                ShotFx.Shards(Projectile.Center, Line, 3, 2f, 0f, 12);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 along = Projectile.velocity.SafeNormalize(Vector2.UnitX);
            ArtCells.Begin();
            ArtCells.Line(Projectile.Center + along * 6f, Projectile.Center - along * 8f, Color.White, 2);
            ArtCells.Line(Projectile.Center - along * 8f, Projectile.Center - along * 20f, Line);
            ArtCells.End(Color.White, Line with { A = 0 });
            return false;
        }
    }
}

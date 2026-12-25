using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Particles;
using Eternia.Content.Tech;

namespace Eternia.Content.Projectiles.Summoner.WhipMoves
{
    // SCRAP THROWN BY THE CLAW (Tech Whip; D-077, 2026-12-25; Doctor Octopus). It spins as it flies and breaks on what it
    // hits; the piece the claw had picked up from the ground falls there again, to be gathered (on its owner's screen,
    // like all scrap: ScrapSystem). ai[0]: which of the three pieces. ai[1] = 1: it was picked up.
    public class HurledScrap : WhipSpell
    {
        private static readonly Color Spark = new Color(255, 214, 130);
        private static readonly Color Live = new Color(64, 224, 255);

        public override string Texture => "ETERNIA/Content/Tech/ScrapPiece";

        protected override string Subclass => "Tech Summoner";
        protected override int Lasts => 60;
        protected override int Size => 14;
        protected override int MostFoes => 1;

        protected override void Begins() => Projectile.tileCollide = true;

        protected override void Lives()
        {
            Projectile.velocity.Y += Age > 14 ? 0.32f : 0f;
            Projectile.rotation += Projectile.velocity.X * 0.045f;

            if (!Main.dedServ && Age % 2 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center, -Projectile.velocity * 0.06f, Main.rand.NextBool(3) ? Live : Spark, 12));
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.Struck(target, hit, damageDone);
            Projectile.Kill();
        }

        public override void OnKill(int timeLeft)
        {
            if (Main.dedServ)
            {
                return;
            }

            SoundEngine.PlaySound(SoundID.Item52 with { Pitch = 0.3f, Volume = 0.5f, MaxInstances = 4 }, Projectile.Center);
            ParticleBursts.Sparks(Projectile.Center, Spark, 6, 4f, 18);

            if (Mine && State == 1f)
            {
                ScrapSystem.Drop(Projectile.Center - Projectile.velocity * 0.5f, 1);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Piece(Projectile.Center, (int)Projectile.ai[0], Projectile.rotation, LitAt(Projectile.Center, 0.4f));
            return false;
        }

        // One piece, as it lies on the ground (Content/Tech/ScrapPiece.png).
        public static void Piece(Vector2 at, int kind, float turn, Color light)
        {
            Texture2D sheet = Terraria.ModLoader.ModContent.Request<Texture2D>("ETERNIA/Content/Tech/ScrapPiece").Value;
            int tall = sheet.Height / ScrapPiece.Frames;
            Main.EntitySpriteDraw(sheet, at - Main.screenPosition, new Rectangle(0, Math.Abs(kind) % ScrapPiece.Frames * tall, sheet.Width, tall), light, turn, new Vector2(sheet.Width, tall) / 2f, 1f, SpriteEffects.None, 0);
        }
    }
}

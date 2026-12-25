using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Summoner.WhipMoves
{
    // A RIDER OF THE LEGION (Legion Lash; D-077, 2026-12-25; Rider's army). It gallops out of the air behind you, lance
    // down, along the way you lashed and through everything on it. Its sheet is drawn in tools/weapons/SummonerWhips.js:
    // four frames of a gallop, facing right. ai[0]: the ticks it waits. velocity: its charge.
    public class LegionRider : WhipSpell
    {
        private const int Frames = 4;
        private const int Rides = 38;

        private static readonly Color Lilac = new Color(190, 140, 255);
        private static readonly Color Pale = new Color(240, 226, 255);

        public override string Texture => "ETERNIA/Content/Projectiles/Summoner/WhipMoves/LegionRider";

        protected override string Subclass => "Advanced Summoner";
        protected override int Lasts => Rides + (int)Projectile.ai[0] + 1;
        protected override int Size => 34;
        protected override int MostFoes => 5;

        private int Waits => (int)Projectile.ai[0];
        private bool Riding => Age > Waits;

        public override void SetStaticDefaults() => Main.projFrames[Type] = Frames;

        public override bool ShouldUpdatePosition() => Riding;

        public override bool? CanDamage() => Riding ? base.CanDamage() : false;

        protected override void Lives()
        {
            if (Age == 1)
            {
                Projectile.timeLeft = Rides + Waits;
            }

            if (!Riding)
            {
                return;
            }

            if (Age == Waits + 1 && !Main.dedServ)
            {
                SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.3f, Volume = 0.4f, MaxInstances = 5 }, Projectile.Center);
                ParticleBursts.Ring(Projectile.Center, Lilac, 6f, 26f, 12, 1);
            }

            Projectile.frameCounter++;
            Projectile.frame = Projectile.frameCounter / 4 % Frames;
            Lighting.AddLight(Projectile.Center, 0.3f, 0.2f, 0.45f);

            if (!Main.dedServ && Projectile.frameCounter % 4 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + new Vector2(-Projectile.velocity.X, 14f), new Vector2(-Projectile.velocity.X * 0.08f, -0.5f), Main.rand.NextBool() ? Lilac : Pale, 20));
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.HitDirectionOverride = Projectile.velocity.X < 0f ? -1 : 1;

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.Struck(target, hit, damageDone);
            ShotFx.Cone(target.Center, Projectile.velocity, Pale, 4, 6f, 0.35f, 12);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (!Riding)
            {
                return false;
            }

            Texture2D sheet = TextureAssets.Projectile[Type].Value;
            Rectangle frame = sheet.Frame(1, Frames, 0, Projectile.frame);
            bool left = Projectile.velocity.X < 0f;
            float turn = MathHelper.Clamp((float)Math.Atan2(Projectile.velocity.Y, Math.Abs(Projectile.velocity.X)), -0.9f, 0.9f) * (left ? -1f : 1f);
            float strength = MathHelper.Clamp(Math.Min((Age - Waits) / 5f, Projectile.timeLeft / 9f), 0f, 1f);

            // two pale copies behind it, and it
            for (int i = 2; i >= 0; i--)
            {
                Main.EntitySpriteDraw(sheet, Projectile.Center - Projectile.velocity * i * 0.9f - Main.screenPosition, frame, (i == 0 ? Color.White : Lilac with { A = 0 }) * (strength * (i == 0 ? 0.92f : 0.34f / i)),
                    turn, frame.Size() / 2f, 1f, left ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
            }

            return false;
        }
    }
}

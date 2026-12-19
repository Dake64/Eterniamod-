using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

using Eternia.Content.NPCs.Bosses;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Bosses
{
    // The Mage's arcane ray (D-070, 2026-12-18). The staff is drawn by the boss
    // (PrototypeMageForm); this is what BURNS: for as long as a ray lasts it follows the staff every
    // tick -- from the orb, along the staff -- and hurts along that line while the form says it burns.
    // It goes with the boss: gone if the boss is, or once it begins to die.
    // ai[0] = the boss (NPC index), ai[1] = how long it lasts, ai[2] = its colour (PrototypeShotColors).
    // The server spawns it; every client follows the same synced pose. Its sprite
    // (tools/gen_bolts.ps1) is a stretch of the ray, 4 frames of its haze waving, drawn pale and
    // tinted, laid end to end along the ray.
    public class PrototypeArcaneBeam : ModProjectile
    {
        private const float HitWidth = 26f;

        private Vector2 from;
        private float angle;
        private float length;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
        }

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.aiStyle = -1;
        }

        private bool Live { get; set; }

        private int Timer => (int)Projectile.localAI[0];

        public override void AI()
        {
            if (Timer == 0)
            {
                Projectile.timeLeft = System.Math.Max(2, (int)Projectile.ai[1]);
            }

            Projectile.localAI[0]++;
            ProjectileFx.Animate(Projectile, 3);

            NPC boss = Main.npc[(int)Projectile.ai[0]];

            if (!boss.active || boss.ModNPC is not PrototypeBoss prototype || prototype.Dying || prototype.CurrentForm == null)
            {
                Projectile.Kill();
                return;
            }

            Live = prototype.CurrentForm.Beam(out from, out angle, out length);
            Projectile.Center = from;
            Projectile.velocity = Vector2.Zero;

            if (!Live)
            {
                return;
            }

            Vector2 dir = angle.ToRotationVector2();

            for (float d = 0f; d < length; d += 120f)
            {
                Lighting.AddLight(from + dir * d, PrototypeShotColors.Light(Projectile));
            }

            if (!Main.dedServ)
            {
                Vector2 along = from + dir * Main.rand.NextFloat(0f, length);
                ParticleSystem.Spawn(new PixelParticle(along, dir.RotatedBy(MathHelper.PiOver2) * Main.rand.NextFloat(-2f, 2f), PrototypeShotColors.Spark(Projectile), Main.rand.Next(12, 22)) { Drag = 0.92f });

                if (Timer % 4 == 0)
                {
                    ParticleBursts.Sparks(from, PrototypeShotColors.Spark(Projectile), 3, 4f, 14);
                }
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (!Live)
            {
                return false;
            }

            float point = 0f;
            return Collision.CheckAABBvLineCollision(
                targetHitbox.TopLeft(), targetHitbox.Size(), from, from + angle.ToRotationVector2() * length, HitWidth, ref point);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (!Live)
            {
                return false;
            }

            Texture2D ray = TextureAssets.Projectile[Type].Value;
            Rectangle src = ProjectileFx.Frame(Projectile, ray);
            Vector2 origin = new Vector2(0f, src.Height / 2f);
            Vector2 dir = angle.ToRotationVector2();
            Vector2 start = from - Main.screenPosition;

            // It opens fast, and narrows as it ends.
            float open = MathHelper.Clamp(Timer / 4f, 0f, 1f) * MathHelper.Clamp(Projectile.timeLeft / 6f, 0f, 1f);
            float throb = 1f + 0.08f * (float)System.Math.Sin(Timer * 0.9f);
            Vector2 scale = new Vector2(1f, 1.6f * open * throb);

            Color glow = PrototypeShotColors.Glow(Projectile, 0) * 0.9f;
            Color heart = Color.White * 0.6f;
            heart.A = 0;

            for (float d = 0f; d < length; d += src.Width)
            {
                Vector2 at = start + dir * d;
                Main.EntitySpriteDraw(ray, at, src, glow, angle, origin, scale, SpriteEffects.None);
                Main.EntitySpriteDraw(ray, at, src, heart, angle, origin, scale * new Vector2(1f, 0.45f), SpriteEffects.None);
            }

            return false;
        }
    }
}

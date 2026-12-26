using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Bosses
{
    // One rib of the cage the Summoner form closes on you in phase 3 (D-079, 2026-12-25). A ring of them
    // appears round you, still and harmless, with an opening on one side whose two ribs burn white; then the
    // ring closes, every rib straight toward the middle, and crumbles there. The way out is the opening.
    // Its velocity is the way it will go (it waits first); ai[0] = how long it waits, ai[1] = 1 beside the
    // opening, ai[2] = its colour (PrototypeShotColors). The server spawns it. Its sprite
    // (tools/prototype/summoner.js, "PrototypeCageRib") is a rib lying across, its hollow side down: the way it goes.
    public class PrototypeCageRib : ModProjectile
    {
        public const float Radius = 440f;         // how far from the middle a ring opens
        public const float Speed = 4.8f;
        private const float Middle = 56f;         // where it crumbles, short of the middle
        private const float Half = 46f;           // half of its length
        private const float Thick = 14f;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 2;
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

        private int Age => (int)Projectile.localAI[0];
        private int Hold => (int)Projectile.ai[0];
        private bool Beside => Projectile.ai[1] >= 1f;
        private int Life => Hold + (int)((Radius - Middle) / Speed);

        public override bool ShouldUpdatePosition() => Age > Hold;

        public override bool? CanDamage() => Age > Hold ? null : false;

        public override void AI()
        {
            Projectile.localAI[0]++;
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, PrototypeShotColors.Light(Projectile) * (Beside ? 0.9f : 0.4f));

            if (!Main.dedServ && Age < Hold && Main.rand.NextBool(6))
            {
                Dust dust = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(30f, 30f), DustID.Bone, Vector2.Zero, 60);
                dust.noGravity = true;
            }

            if (Age >= Life)
            {
                Projectile.Kill();
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 across = Projectile.rotation.ToRotationVector2() * Half;
            float point = 0f;
            return Collision.CheckAABBvLineCollision(
                targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center - across, Projectile.Center + across, Thick, ref point);
        }

        private static Asset<Texture2D> glowAsset;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D body = TextureAssets.Projectile[Type].Value;
            glowAsset ??= ModContent.Request<Texture2D>(Texture + "_Glow", AssetRequestMode.ImmediateLoad);
            Texture2D glow = glowAsset.Value;
            Rectangle src = new Rectangle(0, body.Height / 2, body.Width, body.Height / 2);
            Vector2 origin = src.Size() / 2f;

            // It comes out of the air from a little further out, and shivers just before it goes.
            float shown = MathHelper.Clamp(Age / 16f, 0f, 1f);
            Vector2 way = Projectile.velocity.SafeNormalize(Vector2.UnitY);
            Vector2 at = Projectile.Center - way * 46f * (1f - shown) * (1f - shown) - Main.screenPosition;

            if (Age > Hold - 14 && Age <= Hold)
            {
                at += way * -5f + Main.rand.NextVector2Circular(2f, 2f);
            }

            float strength = (Age > Hold ? 0.9f : 0.5f) * shown;
            Color light = PrototypeShotColors.Glow(Projectile, 0);

            // Moving, it leaves its light behind it.
            for (int i = 3; i >= 1 && Age > Hold; i--)
            {
                Main.EntitySpriteDraw(glow, at - way * (10f * i), src, light * (0.3f - 0.07f * i), Projectile.rotation, origin, 1f, SpriteEffects.None);
            }

            // Lit by itself as much as by the world, so it reads against rock and sky alike.
            Color bone = Color.Lerp(lightColor, new Color(214, 200, 226), 0.7f) * shown;
            Main.EntitySpriteDraw(body, at, src, bone, Projectile.rotation, origin, 1f, SpriteEffects.None);
            Main.EntitySpriteDraw(glow, at, src, light * strength, Projectile.rotation, origin, 1f, SpriteEffects.None);

            if (Beside)
            {
                float beat = 0.6f + 0.4f * (float)System.Math.Sin(Age * 0.22f);
                Color white = Color.White * (0.6f * beat * shown);
                white.A = 0;
                Main.EntitySpriteDraw(body, at, src, white, Projectile.rotation, origin, 1f, SpriteEffects.None);
                ShotFx.Halo(Projectile.Center, Color.White, 1, 0.5f * beat * shown);
            }

            return false;
        }

        public override void OnKill(int timeLeft)
        {
            if (Main.dedServ)
            {
                return;
            }

            SoundEngine.PlaySound(SoundID.DD2_SkeletonDeath with { Volume = 0.18f, Pitch = 0.3f, MaxInstances = 3 }, Projectile.Center);
            ParticleBursts.Sparks(Projectile.Center, PrototypeShotColors.Spark(Projectile), 4, 4f, 16);

            for (int i = 0; i < 4; i++)
            {
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Bone, Main.rand.NextFloat(-2f, 2f), -Main.rand.NextFloat(0.5f, 2.5f));
            }
        }
    }
}

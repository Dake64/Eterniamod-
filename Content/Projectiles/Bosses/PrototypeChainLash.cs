using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Projectiles.Bosses
{
    // Prototype-01's chain lash (D-056, 2026-12-11). The Failed Vessel is held by chains, and it
    // lashes them at you: a chain shoots from the shackle on the side it faces along a line fixed
    // when it is thrown, holds a moment, and is drawn back.
    //   * TELEGRAPH: first a thin violet line flickers along the path for a little over half a
    //     second (harmless) -- step off it;
    //   * then the chain cracks out to its full length, holds, and only then hurts (the whole line);
    //   * drawn back, it is harmless again.
    // ai[0] = the line's angle, ai[1] = the boss (NPC index), ai[2] = its colour
    // (PrototypeShotColors). The boss spawns it on the server; every client runs the same timer
    // from the synced spawn, so the line is where the player sees it.
    public class PrototypeChainLash : ModProjectile
    {
        public const int Telegraph = 36;
        private const int Extend = 10;
        private const int Hold = 12;
        private const int Retract = 14;
        public const int Lifetime = Telegraph + Extend + Hold + Retract;

        private const float MaxLength = 620f;
        private const float HitWidth = 22f;

        private static Asset<Texture2D> linkAsset;

        private float Angle => Projectile.ai[0];
        private int Timer => (int)Projectile.localAI[0];

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Lifetime;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.aiStyle = -1;
        }

        // The shackle it leaves from: the one on the side it lashes toward (its wrist, where its skeleton has it).
        public static Vector2 AnchorOf(NPC boss, float angle)
        {
            if (boss.ModNPC is not NPCs.Bosses.PrototypeBoss { Rig: not null } prototype)
            {
                return boss.Center;
            }

            bool right = System.Math.Cos(angle) >= 0;
            return right == (boss.spriteDirection == 1) ? prototype.Rig.Wrist : prototype.Rig.FreeWrist;
        }

        // How far out the chain is this tick: nothing while it warns, then out fast, held, back.
        private float Length
        {
            get
            {
                int t = Timer - Telegraph;

                if (t < 0)
                {
                    return 0f;
                }

                if (t < Extend)
                {
                    float k = (t + 1) / (float)Extend;
                    return MaxLength * (1f - (1f - k) * (1f - k));
                }

                t -= Extend;

                if (t < Hold)
                {
                    return MaxLength;
                }

                t -= Hold;
                return MaxLength * MathHelper.Clamp(1f - t / (float)Retract, 0f, 1f);
            }
        }

        // It hurts only while it cracks out and holds -- never while it warns or is drawn back.
        private bool Live => Timer >= Telegraph && Timer < Telegraph + Extend + Hold;

        public override void AI()
        {
            NPC boss = Main.npc[(int)Projectile.ai[1]];

            // Its chain goes with it: gone if the boss is, or once the boss begins to die.
            if (!boss.active || boss.ModNPC is not NPCs.Bosses.PrototypeBoss prototype || prototype.Dying)
            {
                Projectile.Kill();
                return;
            }

            Projectile.Center = AnchorOf(boss, Angle);
            Projectile.localAI[0]++;

            Vector2 dir = Angle.ToRotationVector2();
            Vector3 light = PrototypeShotColors.Light(Projectile);

            if (Timer == Telegraph)
            {
                SoundEngine.PlaySound(SoundID.Item71 with { Pitch = -0.5f, Volume = 0.8f }, Projectile.Center);
                SoundEngine.PlaySound(SoundID.Unlock with { Pitch = -0.3f }, Projectile.Center);
            }

            float length = Length;

            if (length > 0f)
            {
                for (float d = 40f; d < length; d += 80f)
                {
                    Lighting.AddLight(Projectile.Center + dir * d, light * 0.6f);
                }

                if (Live && Main.rand.NextBool())
                {
                    Dust dust = Dust.NewDustPerfect(
                        Projectile.Center + dir * Main.rand.NextFloat(length),
                        PrototypeShotColors.Dust(Projectile),
                        dir.RotatedBy(MathHelper.PiOver2) * Main.rand.NextFloat(-1.5f, 1.5f),
                        100,
                        default,
                        1.2f);

                    dust.noGravity = true;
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
            Vector2 dir = Angle.ToRotationVector2();

            return Collision.CheckAABBvLineCollision(
                targetHitbox.TopLeft(), targetHitbox.Size(),
                Projectile.Center, Projectile.Center + dir * Length,
                HitWidth, ref point);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 dir = Angle.ToRotationVector2();
            Vector2 start = Projectile.Center - Main.screenPosition;

            if (Timer < Telegraph)
            {
                // The warning: a thin line of its colour along the whole path, flickering brighter
                // as the lash comes.
                float k = Timer / (float)Telegraph;
                float flicker = (Timer / 3) % 2 == 0 ? 1f : 0.6f;
                Color warn = PrototypeShotColors.Glow(Projectile, 0) * (0.25f + 0.55f * k) * flicker;

                Main.EntitySpriteDraw(
                    TextureAssets.MagicPixel.Value, start, new Rectangle(0, 0, 1, 1), warn,
                    Angle, new Vector2(0f, 0.5f), new Vector2(MaxLength, 2f + 2f * k), SpriteEffects.None);

                return false;
            }

            // The chain, drawn with the links of its other chains, from the shackle out; lit by the world but
            // never quite lost in the dark.
            linkAsset ??= ModContent.Request<Texture2D>("ETERNIA/Content/NPCs/Bosses/Prototype01_Link", AssetRequestMode.ImmediateLoad);
            Texture2D link = linkAsset.Value;
            const float step = 14f;
            float length = Length;
            int i = 0;

            for (float d = step * 0.5f; d < length; d += step, i++)
            {
                Vector2 at = Projectile.Center + dir * d;
                Color color = Color.Lerp(Lighting.GetColor((int)(at.X / 16f), (int)(at.Y / 16f)), Color.White, 0.35f);
                Rectangle src = new Rectangle(0, i % 2 * link.Height / 2, link.Width, link.Height / 2);
                Main.EntitySpriteDraw(link, at - Main.screenPosition, src, color, Angle, src.Size() / 2f, 1f, SpriteEffects.None);
            }

            // Its head glows where it strikes.
            if (length > 0f)
            {
                Color glow = PrototypeShotColors.Glow(Projectile, 0) * 0.8f;
                Main.EntitySpriteDraw(
                    TextureAssets.MagicPixel.Value, start + dir * length, new Rectangle(0, 0, 1, 1), glow,
                    Angle + MathHelper.PiOver4, new Vector2(0.5f), new Vector2(10f, 10f), SpriteEffects.None);
            }

            return false;
        }
    }
}

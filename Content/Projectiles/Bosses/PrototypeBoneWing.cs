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
    // A wing of bone (D-070, 2026-12-18): a horned skull on two wings, which Prototype-01 as a Summoner
    // lets out of the cage of its chest.
    //   * It flies out to its place on a ring round whom it hunts, and CIRCLES there with the others
    //     -- harmless while it circles.
    //   * When its tick comes it FLICKERS white for WarnTicks (the warning), then DIVES straight
    //     through where its prey is, on and out, and fades.
    // ai[0] = whom it hunts (a player's index), plus 256 if it burns (phase 3); ai[1] holds both its
    // tick to dive (the whole number, from its spawn) and its place on the ring (the fraction, of a
    // turn); ai[2] = its colour (PrototypeShotColors). The server spawns it.
    // Its sprite (tools/gen_bosses.ps1, drawn like the boss's pieces, with a _Glow sheet) is the skull
    // facing RIGHT on its wings, 4 frames of a wingbeat, and 4 more burning.
    public class PrototypeBoneWing : ModProjectile
    {
        public const int WarnTicks = 18;
        public const float Ring = 230f;
        private const float DiveSpeed = 13f;
        private const int AfterDive = 70;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 8;
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 26;
            Projectile.height = 26;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 600;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.aiStyle = -1;
        }

        private int Age => (int)Projectile.localAI[0];
        private bool Burning => Projectile.ai[0] >= 256f;
        private int DiveAt => System.Math.Max(WarnTicks + 2, (int)Projectile.ai[1]);
        private float Place => (Projectile.ai[1] - (int)Projectile.ai[1]) * MathHelper.TwoPi;
        private bool Diving => Age >= DiveAt;
        private bool Warning => !Diving && Age >= DiveAt - WarnTicks;

        private Player Prey
        {
            get
            {
                int who = (int)Projectile.ai[0] % 256;
                return who >= 0 && who < Main.maxPlayers ? Main.player[who] : null;
            }
        }

        // Only the dive hurts.
        public override bool CanHitPlayer(Player target) => Diving;

        public override void AI()
        {
            if (Age == 0)
            {
                Projectile.timeLeft = DiveAt + AfterDive;
            }

            Projectile.localAI[0]++;

            Player prey = Prey;
            bool hunting = prey != null && prey.active && !prey.dead;

            if (!Diving)
            {
                // Its spot on the ring, which turns slowly round its prey.
                Vector2 centre = hunting ? prey.Center : Projectile.Center;
                float angle = Place + Age * 0.03f;
                Vector2 spot = centre + angle.ToRotationVector2() * new Vector2(Ring, Ring * 0.75f);
                Vector2 want = (spot - Projectile.Center) * 0.12f;

                if (want.Length() > 14f)
                {
                    want = want.SafeNormalize(Vector2.Zero) * 14f;
                }

                Projectile.velocity = Vector2.Lerp(Projectile.velocity, want, 0.25f);

                if (Age == DiveAt - WarnTicks)
                {
                    SoundEngine.PlaySound(SoundID.Item9 with { Pitch = 0.6f, Volume = 0.45f }, Projectile.Center);
                }

                if (Age == DiveAt - 1)
                {
                    // It locks onto where its prey is now and goes.
                    Vector2 at = hunting ? prey.Center : Projectile.Center + Vector2.UnitY;
                    Projectile.velocity = (at - Projectile.Center).SafeNormalize(Vector2.UnitY) * DiveSpeed;
                    SoundEngine.PlaySound(SoundID.DD2_WyvernDiveDown with { Volume = 0.4f, Pitch = 0.5f }, Projectile.Center);

                    if (Projectile.owner == Main.myPlayer)
                    {
                        Projectile.netUpdate = true;
                    }
                }
            }

            // A wingbeat, faster as it dives.
            if (++Projectile.frameCounter >= (Diving ? 3 : 5))
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % 4;
            }

            Projectile.rotation = Diving ? Projectile.velocity.ToRotation() : MathHelper.Clamp(Projectile.velocity.X * 0.05f, -0.4f, 0.4f);
            Projectile.spriteDirection = Diving ? 1 : (Projectile.velocity.X >= 0f ? 1 : -1);

            if (Projectile.timeLeft < 20)
            {
                Projectile.alpha = (int)MathHelper.Lerp(255f, 0f, Projectile.timeLeft / 20f);
            }

            Lighting.AddLight(Projectile.Center, PrototypeShotColors.Light(Projectile) * (Warning ? 0.7f : 0.3f));

            if (!Main.dedServ && Diving && Main.rand.NextBool(2))
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center, -Projectile.velocity * 0.1f, PrototypeShotColors.Spark(Projectile), Main.rand.Next(10, 18)) { Drag = 0.92f });
            }
        }

        public override void OnKill(int timeLeft)
        {
            if (!Main.dedServ)
            {
                for (int i = 0; i < 6; i++)
                {
                    Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Bone, Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(-2f, 2f));
                }
            }
        }

        private static Asset<Texture2D> glowAsset;

        // Its body lit by the world, its lights over it; flickering white before it dives, with a
        // short streak behind it as it goes.
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D body = TextureAssets.Projectile[Type].Value;
            glowAsset ??= ModContent.Request<Texture2D>(Texture + "_Glow", AssetRequestMode.ImmediateLoad);
            Texture2D glow = glowAsset.Value;

            int frameHeight = body.Height / Main.projFrames[Type];
            int frame = Projectile.frame % 4 + (Burning ? 4 : 0);
            Rectangle src = new Rectangle(0, frame * frameHeight, body.Width, frameHeight);
            Vector2 origin = src.Size() / 2f;
            float fade = 1f - Projectile.alpha / 255f;

            // Facing left while it circles it is mirrored; diving it turns along its flight, upright.
            SpriteEffects fx = SpriteEffects.None;
            float rotation = Projectile.rotation;

            if (Diving && System.Math.Cos(rotation) < 0f)
            {
                fx = SpriteEffects.FlipVertically;
            }
            else if (!Diving && Projectile.spriteDirection < 0)
            {
                fx = SpriteEffects.FlipHorizontally;
            }

            if (Diving)
            {
                for (int i = Projectile.oldPos.Length - 1; i >= 1; i--)
                {
                    if (Projectile.oldPos[i] == Vector2.Zero)
                    {
                        continue;
                    }

                    Vector2 at = Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition;
                    Main.EntitySpriteDraw(glow, at, src, PrototypeShotColors.Glow(Projectile, 0) * (0.5f * fade * (1f - i / (float)Projectile.oldPos.Length)), rotation, origin, 1f, fx);
                }
            }

            Vector2 here = Projectile.Center - Main.screenPosition;
            Main.EntitySpriteDraw(body, here, src, lightColor * fade, rotation, origin, 1f, fx);

            // The warning: the whole creature whitens, steadily (one swell, not a strobe: at most 3
            // flashes a second).
            float warn = Warning ? (Age - (DiveAt - WarnTicks)) / (float)WarnTicks : 0f;
            Color light = Color.White * ((0.8f + 0.2f * warn) * fade);
            light.A = 0;
            Main.EntitySpriteDraw(glow, here, src, light, rotation, origin, 1f, fx);

            if (warn > 0f)
            {
                Color white = Color.White * (0.65f * warn);
                white.A = 0;
                Main.EntitySpriteDraw(body, here, src, white, rotation, origin, 1f, fx);
            }

            return false;
        }
    }
}

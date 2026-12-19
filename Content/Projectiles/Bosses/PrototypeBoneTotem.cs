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
    // A totem of bone (D-070, 2026-12-18): Prototype-01 as a Summoner whips the ground and this bursts
    // out of it -- a column of vertebrae with a horned skull on top, a violet flame in its jaws. A
    // sentry, like a Summoner's own.
    //   * It RISES out of a crack of light for RiseTicks (the warning; touching it never hurts).
    //   * Then it SHOOTS at whom it hunts: before each shot the flame in its jaws swells for
    //     FlareTicks (the warning), then a plasma bolt (PrototypePlasmaBolt, its damage this one's).
    //   * After its last shot it crumbles back into the ground.
    // ai[0] = whom it hunts (a player's index), plus 256 if it burns (phase 3: it shoots faster);
    // ai[2] = its colour (PrototypeShotColors). Spawned by the server, standing on the ground (its
    // bottom on the ground line); only the server (its owner) spawns its shots.
    // Its sprite (tools/gen_bosses.ps1, drawn like the boss's pieces, with a _Glow sheet) is the
    // totem standing, 4 frames of its flame, and 4 more burning.
    public class PrototypeBoneTotem : ModProjectile
    {
        public const int RiseTicks = 40;
        public const int FlareTicks = 16;
        private const int Shots = 6;
        private const int Sink = 24;
        private const float BoltSpeed = 8f;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 8;
        }

        public override void SetDefaults()
        {
            Projectile.width = 28;
            Projectile.height = 76;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 1200;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.aiStyle = -1;
        }

        private int Age => (int)Projectile.localAI[0];
        private bool Burning => Projectile.ai[0] >= 256f;
        private int Every => Burning ? 44 : 54;
        private int Active => Shots * Every;

        private Player Prey
        {
            get
            {
                int who = (int)Projectile.ai[0] % 256;
                return who >= 0 && who < Main.maxPlayers ? Main.player[who] : null;
            }
        }

        // The skull's jaws, where its shots leave: art row 10 of the sheet (gen_bosses.ps1, BoneTotem).
        private const float JawsDrop = 20f;
        private Vector2 Jaws => Projectile.Top + new Vector2(0f, JawsDrop);

        // Touching it never hurts: only its shots do (its damage is theirs).
        public override bool CanHitPlayer(Player target) => false;

        public override void AI()
        {
            if (Age == 0)
            {
                Projectile.timeLeft = RiseTicks + Active + Sink;
                SoundEngine.PlaySound(SoundID.Item69 with { Volume = 0.5f, Pitch = -0.3f }, Projectile.Bottom);
            }

            Projectile.localAI[0]++;
            Projectile.velocity = Vector2.Zero;

            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % 4;
            }

            int t = Age - RiseTicks;

            if (t < 0)
            {
                // Rising: the ground breaks round it.
                if (!Main.dedServ && Main.rand.NextBool(2))
                {
                    Dust.NewDustDirect(Projectile.BottomLeft - new Vector2(8f, 6f), Projectile.width + 16, 8, DustID.Stone, Main.rand.NextFloat(-2f, 2f), -Main.rand.NextFloat(1f, 4f));
                }
            }
            else if (t < Active)
            {
                // Each shot: the flame swells, then it fires at whom it hunts.
                int k = t % Every;

                if (k == Every - FlareTicks)
                {
                    SoundEngine.PlaySound(SoundID.Item20 with { Volume = 0.5f, Pitch = 0.2f }, Jaws);
                }

                if (k == Every - 1)
                {
                    Player prey = Prey;

                    if (Projectile.owner == Main.myPlayer && prey != null && prey.active && !prey.dead)
                    {
                        Vector2 velocity = (prey.Center - Jaws).SafeNormalize(Vector2.UnitX) * BoltSpeed;
                        Projectile.NewProjectile(
                            Projectile.GetSource_FromThis(), Jaws, velocity,
                            ModContent.ProjectileType<PrototypePlasmaBolt>(),
                            Projectile.damage, 0f, Main.myPlayer, 0f, 0f, Projectile.ai[2]);
                    }

                    SoundEngine.PlaySound(SoundID.Item8 with { Volume = 0.55f, Pitch = -0.2f }, Jaws);

                    if (!Main.dedServ)
                    {
                        ParticleBursts.Sparks(Jaws, PrototypeShotColors.Spark(Projectile), 6, 3f, 14);
                    }
                }
            }
            else if (t == Active && !Main.dedServ)
            {
                SoundEngine.PlaySound(SoundID.DD2_SkeletonDeath with { Volume = 0.5f, Pitch = -0.3f }, Projectile.Center);
            }

            Lighting.AddLight(Jaws, PrototypeShotColors.Light(Projectile) * (0.4f + 0.6f * Flare()));
        }

        // How much the flame has swollen toward the next shot (0 to 1).
        private float Flare()
        {
            int t = Age - RiseTicks;

            if (t < 0 || t >= Active)
            {
                return 0f;
            }

            int k = t % Every;
            return k >= Every - FlareTicks ? (k - (Every - FlareTicks)) / (float)FlareTicks : 0f;
        }

        public override void OnKill(int timeLeft)
        {
            if (!Main.dedServ)
            {
                for (int i = 0; i < 12; i++)
                {
                    Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Bone, Main.rand.NextFloat(-1.5f, 1.5f), -Main.rand.NextFloat(0.5f, 2f));
                }
            }
        }

        private static Asset<Texture2D> glowAsset;

        // Its body lit by the world, its lights over it; rising and sinking only what is above the
        // ground shows, a crack of light at its foot; the flame swells before each shot.
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D body = TextureAssets.Projectile[Type].Value;
            glowAsset ??= ModContent.Request<Texture2D>(Texture + "_Glow", AssetRequestMode.ImmediateLoad);
            Texture2D glow = glowAsset.Value;

            int frameHeight = body.Height / Main.projFrames[Type];
            int frame = Projectile.frame % 4 + (Burning ? 4 : 0);
            Vector2 foot = Projectile.Bottom - Main.screenPosition;

            float up = MathHelper.Clamp(Age / (float)RiseTicks, 0f, 1f);
            float sinking = MathHelper.Clamp((Age - RiseTicks - Active) / (float)Sink, 0f, 1f);
            float showFrac = up * (1f - sinking);
            int shown = (int)(frameHeight * showFrac) / 2 * 2;

            // The crack of light it comes out of (and sinks back into), fading once it stands.
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            float crack = Age < RiseTicks ? 1f : Age < RiseTicks + 12 ? 1f - (Age - RiseTicks) / 12f : sinking;

            if (crack > 0f)
            {
                Color c = PrototypeShotColors.Glow(Projectile, 0) * (0.8f * crack);
                for (int i = -12; i <= 12; i += 2)
                {
                    int h = 2 + (6 - System.Math.Abs(i) / 2) / 2 * 2;
                    Main.EntitySpriteDraw(pixel, foot + new Vector2(i, -h), new Rectangle(0, 0, 1, 1), c, 0f, Vector2.Zero, new Vector2(2f, h), SpriteEffects.None);
                }
            }

            if (shown <= 0)
            {
                return false;
            }

            Rectangle src = new Rectangle(0, frame * frameHeight, body.Width, shown);
            Vector2 origin = new Vector2(body.Width / 2f, shown);
            Main.EntitySpriteDraw(body, foot, src, lightColor, 0f, origin, 1f, SpriteEffects.None);

            float flare = Flare();
            Color light = Color.White * (0.75f + 0.25f * flare);
            light.A = 0;
            Main.EntitySpriteDraw(glow, foot, src, light, 0f, origin, 1f, SpriteEffects.None);

            // The flame in its jaws swells before a shot.
            if (flare > 0f && shown == frameHeight)
            {
                Rectangle top = new Rectangle(0, frame * frameHeight, body.Width, 28);
                Vector2 at = Jaws - Main.screenPosition;
                Main.EntitySpriteDraw(glow, at, top, PrototypeShotColors.Glow(Projectile, 0) * (0.8f * flare), 0f, new Vector2(body.Width / 2f, JawsDrop), 1f + 0.5f * flare, SpriteEffects.None);
            }

            return false;
        }
    }
}

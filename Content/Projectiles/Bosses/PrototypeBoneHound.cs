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
    // A hound of bone (D-070, 2026-12-18): Prototype-01 as a Summoner calls its pack out of the ground.
    //   * IT RISES first, out of a circle of runes, for EmergeTicks: harmless -- the warning.
    //   * Then it RUNS along the ground at whom it hunts, leaping walls and steps, and POUNCES when it
    //     is close. When the boss cracks its whip (phase 2+) the server orders every living hound to
    //     pounce at once (ai[1] = 1; the order travels with the hound).
    //   * After Life ticks it falls apart into bones.
    // ai[0] = whom it hunts (a player's index), plus 256 if it burns (phase 3: its burning frames);
    // ai[1] = the pounce order; ai[2] = its colour (PrototypeShotColors). The server spawns it.
    // Its sprite (tools/gen_bosses.ps1, a creature drawn like the boss's pieces, with its own outline
    // and light, and a _Glow sheet of its lights) is a low hound of bone running RIGHT, 4 frames of a
    // gallop, and 4 more of the same burning.
    public class PrototypeBoneHound : ModProjectile
    {
        public const int EmergeTicks = 36;
        private const int Life = 300;
        private const int Crumble = 20;
        private const float Gravity = 0.4f;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 8;
        }

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 26;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = EmergeTicks + Life;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;
            Projectile.aiStyle = -1;
        }

        private int Age => (int)Projectile.localAI[0];
        private bool Burning => Projectile.ai[0] >= 256f;
        private bool Risen => Age >= EmergeTicks;

        private Player Prey
        {
            get
            {
                int who = (int)Projectile.ai[0] % 256;
                return who >= 0 && who < Main.maxPlayers ? Main.player[who] : null;
            }
        }

        private bool grounded;
        private int pounceCooldown;
        private int facing = 1;

        // While it rises it hurts nobody, and once it falls apart neither.
        public override bool CanHitPlayer(Player target) => Risen && Projectile.timeLeft > Crumble;

        public override void AI()
        {
            if (Age == 0)
            {
                SoundEngine.PlaySound(SoundID.DD2_SkeletonSummoned with { Volume = 0.5f, Pitch = 0.2f }, Projectile.Center);
            }

            Projectile.localAI[0]++;

            Player prey = Prey;
            bool hunting = prey != null && prey.active && !prey.dead;

            if (!Risen)
            {
                // Rising out of its circle: it stands where it was called.
                Projectile.velocity = Vector2.Zero;

                if (!Main.dedServ && Main.rand.NextBool(2))
                {
                    Dust d = Dust.NewDustDirect(Projectile.BottomLeft - new Vector2(4f, 4f), Projectile.width + 8, 6, DustID.Bone, 0f, -Main.rand.NextFloat(1f, 3f));
                    d.noGravity = Main.rand.NextBool();
                }

                Animate(6);
                return;
            }

            if (Age == EmergeTicks && !Main.dedServ)
            {
                ParticleBursts.Puff(Projectile.Bottom, PrototypeShotColors.Spark(Projectile), 6, 20);
            }

            float dx = hunting ? prey.Center.X - Projectile.Center.X : 0f;
            float dy = hunting ? prey.Center.Y - Projectile.Center.Y : 0f;

            if (System.Math.Abs(dx) > 8f)
            {
                facing = dx > 0f ? 1 : -1;
            }

            if (pounceCooldown > 0)
            {
                pounceCooldown--;
            }

            // The whip's order: everyone at once, wherever they are.
            if (Projectile.ai[1] >= 1f)
            {
                Projectile.ai[1] = 0f;

                if (hunting)
                {
                    Pounce(new Vector2(dx, dy - 40f).SafeNormalize(Vector2.UnitX * facing) * 10f + new Vector2(0f, -3f));
                }
            }
            else if (grounded && hunting && pounceCooldown <= 0 && System.Math.Abs(dx) < 130f && dy > -110f && dy < 80f)
            {
                Pounce(new Vector2(facing * 9f, -6.5f));
            }
            else if (grounded)
            {
                // The run: toward its prey, quicker when it burns.
                float speed = Burning ? 7f : 5.5f;
                float want = hunting ? facing * speed : 0f;
                Projectile.velocity.X = MathHelper.Lerp(Projectile.velocity.X, want, 0.12f);
            }

            // A gallop on the ground, slower in the air.
            Animate(grounded ? 5 : 10);

            // The ground found this tick (OnTileCollide, after the AI) says next tick it stands.
            Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + Gravity, 10f);
            grounded = false;

            if (Projectile.timeLeft <= Crumble)
            {
                Projectile.velocity.X *= 0.8f;
            }

            Lighting.AddLight(Projectile.Center, PrototypeShotColors.Light(Projectile) * 0.35f);

            if (!Main.dedServ && Burning && Main.rand.NextBool(4))
            {
                ParticleSystem.Spawn(new PixelParticle(
                    Projectile.Center + new Vector2(Main.rand.NextFloat(-14f, 14f), -8f),
                    new Vector2(0f, -Main.rand.NextFloat(0.8f, 2f)), PrototypeShotColors.Spark(Projectile), Main.rand.Next(14, 24)) { Drag = 0.96f });
            }
        }

        private void Pounce(Vector2 velocity)
        {
            Projectile.velocity = velocity;
            pounceCooldown = 50;
            grounded = false;
            SoundEngine.PlaySound(SoundID.DD2_SkeletonHurt with { Volume = 0.45f, Pitch = 0.3f }, Projectile.Center);

            if (Projectile.owner == Main.myPlayer)
            {
                Projectile.netUpdate = true;
            }
        }

        private void Animate(int ticksPerFrame)
        {
            if (++Projectile.frameCounter >= ticksPerFrame)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % 4;
            }
        }

        // It stands on platforms, unless its prey is below it.
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            Player prey = Prey;
            fallThrough = prey != null && prey.active && prey.Bottom.Y > Projectile.Bottom.Y + 40f;
            return true;
        }

        // Landing keeps it on its feet; a wall in its way makes it leap.
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (oldVelocity.Y > 0f && Projectile.velocity.Y != oldVelocity.Y)
            {
                grounded = true;
                Projectile.velocity.Y = 0f;
            }

            if (oldVelocity.X != 0f && Projectile.velocity.X != oldVelocity.X && Risen)
            {
                Projectile.velocity.X = oldVelocity.X * 0.5f;
                Projectile.velocity.Y = -8f;
            }

            return false;
        }

        public override void OnKill(int timeLeft)
        {
            if (Main.dedServ)
            {
                return;
            }

            SoundEngine.PlaySound(SoundID.DD2_SkeletonDeath with { Volume = 0.4f }, Projectile.Center);

            for (int i = 0; i < 10; i++)
            {
                Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Bone, Main.rand.NextFloat(-2f, 2f), -Main.rand.NextFloat(1f, 3f));
            }

            ParticleBursts.Sparks(Projectile.Center, PrototypeShotColors.Spark(Projectile), 6, 3f, 16);
        }

        private static Asset<Texture2D> glowAsset;
        private static Asset<Texture2D> runeAsset;

        // Its body lit by the world, its lights over it; rising, only what is above the ground shows,
        // over the circle it comes out of; falling apart, it fades.
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D body = TextureAssets.Projectile[Type].Value;
            glowAsset ??= ModContent.Request<Texture2D>(Texture + "_Glow", AssetRequestMode.ImmediateLoad);
            Texture2D glow = glowAsset.Value;

            int frameHeight = body.Height / Main.projFrames[Type];
            int frame = Projectile.frame % 4 + (Burning ? 4 : 0);
            Rectangle src = new Rectangle(0, frame * frameHeight, body.Width, frameHeight);
            Vector2 foot = Projectile.Bottom - Main.screenPosition;
            SpriteEffects fx = facing < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            float fade = Projectile.timeLeft < Crumble ? Projectile.timeLeft / (float)Crumble : 1f;

            if (!Risen)
            {
                runeAsset ??= ModContent.Request<Texture2D>("ETERNIA/Content/Projectiles/Bosses/PrototypeRuneTrap", AssetRequestMode.ImmediateLoad);
                Texture2D rune = runeAsset.Value;
                Rectangle runeSrc = new Rectangle(0, 0, rune.Width, rune.Height / 4);
                float k = Age / (float)EmergeTicks;
                Main.EntitySpriteDraw(rune, foot, runeSrc, PrototypeShotColors.Glow(Projectile, 0) * (0.5f + 0.4f * k), 0f, runeSrc.Size() / 2f, new Vector2(1.1f, 0.44f), SpriteEffects.None);

                // Only the part above the ground: it climbs out of the circle.
                int shown = (int)(frameHeight * MathHelper.Clamp(k * 1.15f, 0f, 1f)) / 2 * 2;
                src = new Rectangle(src.X, src.Y, src.Width, shown);

                if (shown <= 0)
                {
                    return false;
                }
            }

            Vector2 origin = new Vector2(body.Width / 2f, src.Height);
            Main.EntitySpriteDraw(body, foot, src, lightColor * fade, 0f, origin, 1f, fx);

            Color light = Color.White * (0.85f * fade);
            light.A = 0;
            Main.EntitySpriteDraw(glow, foot, src, light, 0f, origin, 1f, fx);
            return false;
        }
    }
}

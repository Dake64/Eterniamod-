using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.NPCs.Bosses;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Bosses
{
    // An orb of the Mage's light (D-070, 2026-12-18). Two ways to fly:
    //   * ORBITING (ai[0] = the boss): it circles the boss's tome (PrototypeForm.Focus) until
    //     its tick comes, flickering for the last 18 ticks -- the warning -- then flies straight at
    //     the nearest player. ai[1] holds both: its tick as the whole number, its place on the circle
    //     as the fraction.
    //   * STRAIGHT (ai[0] = -1): it flies as it was thrown -- the ring of sparks of the Blink.
    // ai[2] = its colour (PrototypeShotColors). Every machine flies it the same way; the one who owns
    // it (the server) sends the throw so every client agrees where it went. Its sprite
    // (tools/gen_bolts.ps1) is a ball of light with four sparks circling it, drawn pale and tinted.
    public class PrototypeArcaneOrb : ModProjectile
    {
        private const float Radius = 70f;
        private const float Turn = 0.05f;
        private const int Warn = 18;
        private const float ThrowSpeed = 9f;
        private const int Flight = 150;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileFx.KeepTrail(Type, 6);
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

        private bool Orbits => Projectile.ai[0] >= 0f;
        private int Launch => Orbits ? (int)Projectile.ai[1] : 0;
        private float Slot => Projectile.ai[1] - (int)Projectile.ai[1];
        private int Timer => (int)Projectile.localAI[0];

        public override void AI()
        {
            Projectile.localAI[0]++;
            ProjectileFx.Animate(Projectile, 4);
            Lighting.AddLight(Projectile.Center, PrototypeShotColors.Light(Projectile) * 0.8f);

            if (Timer > Launch + Flight)
            {
                Projectile.Kill();
                return;
            }

            if (Orbits && Timer < Launch)
            {
                NPC boss = Main.npc[(int)Projectile.ai[0]];

                if (!boss.active || boss.ModNPC is not PrototypeBoss prototype || prototype.Dying || prototype.CurrentForm == null || !prototype.CurrentForm.Focus(out Vector2 tome))
                {
                    Projectile.Kill();
                    return;
                }

                float angle = Slot * MathHelper.TwoPi + Timer * Turn;
                Projectile.Center = tome + angle.ToRotationVector2() * Radius;
                Projectile.velocity = Vector2.Zero;
                return;
            }

            if (Orbits && Timer == Launch)
            {
                // Thrown at the nearest player; the owner sends it, so every client flies the same.
                Player target = Nearest();
                Vector2 dir = target != null ? (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) : Vector2.UnitY;
                Projectile.velocity = dir * ThrowSpeed;
                SoundEngine.PlaySound(SoundID.Item9 with { Pitch = 0.1f, Volume = 0.7f }, Projectile.Center);

                if (Projectile.owner == Main.myPlayer)
                {
                    Projectile.netUpdate = true;
                }
            }

            Projectile.rotation += 0.1f;

            if (!Main.dedServ && Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, PrototypeShotColors.Dust(Projectile), Projectile.velocity * -0.2f, 120, default, 1.1f);
                d.noGravity = true;
            }
        }

        private Player Nearest()
        {
            Player best = null;
            float bestDist = float.MaxValue;

            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player p = Main.player[i];

                if (!p.active || p.dead)
                {
                    continue;
                }

                float dist = Vector2.DistanceSquared(p.Center, Projectile.Center);

                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = p;
                }
            }

            return best;
        }

        public override Color? GetAlpha(Color lightColor) => PrototypeShotColors.Glow(Projectile, 150);

        public override bool PreDraw(ref Color lightColor)
        {
            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(lightColor), Orbits && Timer < Launch ? 0f : 0.45f);

            // About to be thrown: it flares white, flickering.
            if (Orbits && Timer < Launch && Timer >= Launch - Warn)
            {
                Texture2D orb = TextureAssets.Projectile[Type].Value;
                Rectangle src = ProjectileFx.Frame(Projectile, orb);
                float on = (Timer / 3) % 2 == 0 ? 0.9f : 0.4f;
                Color flare = Color.White * on;
                flare.A = 0;
                Main.EntitySpriteDraw(orb, Projectile.Center - Main.screenPosition, src, flare, Projectile.rotation, src.Size() / 2f, 1.5f, SpriteEffects.None);
            }

            return false;
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Sparks(Projectile.Center, PrototypeShotColors.Spark(Projectile), 6, 3f, 14);
        }
    }
}

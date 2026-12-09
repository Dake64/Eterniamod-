using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Tech;

namespace Eternia.Content.Projectiles.Summoner
{
    // The Plasma suit's ball (D-054): slow and bright, it bursts on the first foe or wall it meets, or
    // after a second, AssembleRules.PlasmaBlast pixels across, and sets what the burst catches on
    // fire. ai[1] = 1 bursts it where it is born: the burning plates' answer to whoever strikes you.
    // Its sheet (tools/gen_summons.ps1) is a magenta shell whose hot core swells, over a soft glow.
    public class PlasmaOrb : ModProjectile
    {
        private bool Bursting => Projectile.ai[1] >= 2f;

        // The burst's flash and sound, once on every client (the owner bursts it; the others learn it
        // from ai[1]).
        private bool shown;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileID.Sets.MinionShot[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            // Born bursting (the plates' answer), or at the end of its flight.
            if (!Bursting && (Projectile.ai[1] == 1f || Projectile.timeLeft <= 3))
            {
                Burst();
            }

            if (Bursting)
            {
                if (!shown)
                {
                    Show();
                }

                return;
            }

            if (Main.rand.NextBool(2))
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.PinkTorch, 0f, 0f, 100, default, 1.1f);
                dust.noGravity = true;
                dust.velocity *= 0.4f;
            }

            Lighting.AddLight(Projectile.Center, 0.7f, 0.3f, 0.6f);
            ProjectileFx.Animate(Projectile, 5);
        }

        // The ball grows to the burst and strikes everything in it once, for three ticks.
        private void Burst()
        {
            Projectile.ai[1] = 2f;
            Projectile.velocity = Vector2.Zero;
            Projectile.tileCollide = false;
            Projectile.Resize(AssembleRules.PlasmaBlast, AssembleRules.PlasmaBlast);
            Projectile.timeLeft = 3;
            Show();
        }

        private void Show()
        {
            shown = true;
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.6f, Pitch = 0.3f }, Projectile.Center);
            ParticleBursts.Flash(Projectile.Center, AssembleRules.SuitColor(SuitKind.Plasma), 2, 6, 14);
            ParticleBursts.Sparks(Projectile.Center, new Color(255, 150, 90), 10, 4f, 18);
        }

        // The first foe it touches bursts it (and is caught in the burst).
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 180);

            if (!Bursting)
            {
                Burst();
                Projectile.netUpdate = true;
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (!Bursting)
            {
                Burst();
            }

            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Bursting)
            {
                return false;
            }

            // A colour with no alpha adds light: the glow behind, then the ball itself.
            if (ParticleSystem.GlowTexture != null)
            {
                Texture2D glow = ParticleSystem.GlowTexture.Value;
                Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition, null,
                    AssembleRules.SuitColor(SuitKind.Plasma) with { A = 0 }, 0f, glow.Size() / 2f, 1.6f, SpriteEffects.None, 0);
            }

            ProjectileFx.Draw(Projectile, Color.White, 0f);
            return false;
        }
    }
}

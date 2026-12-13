using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Players;

namespace Eternia.Content.Projectiles
{
    public class CursedBoltProjectile : ModProjectile
    {
        // The Cursed Apprentice Tome's own bolt: four frames of a flickering cursed flame
        // (tools/gen_bolts.ps1), fading copies (ProjectileFx, 2026-12-05), and since 2026-12-13
        // (D-065) a violet ribbon with a green head, cursed embers rising off it and a snap of
        // shadowflame where it ends.
        private static readonly Color Curse = new(140, 60, 200);
        private static readonly Color Ember = new(180, 255, 140);

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileFx.KeepTrail(Type, 6);
        }

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;

            Projectile.friendly = true;

            Projectile.DamageType =
                DamageClass.Magic;

            Projectile.penetrate = 1;

            Projectile.timeLeft = 300;

            Projectile.ignoreWater = true;
        }

        public override void AI()
        {
            // The sprite points up on its sheet (tools/gen_bolts.ps1); turn it along the flight.
            Projectile.rotation =
                Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            ProjectileFx.Animate(Projectile, 4);
            Lighting.AddLight(Projectile.Center, 0.4f, 0.15f, 0.55f);

            if (!Main.dedServ && Projectile.timeLeft % 4 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + Main.rand.NextVector2Circular(4f, 4f),
                    new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), -Main.rand.NextFloat(0.4f, 0.9f)), Main.rand.NextBool() ? Ember : Curse, 22));
            }
        }

        // A curse burns by itself, even in a cave.
        public override bool PreDraw(ref Color lightColor)
        {
            ShotFx.Ribbon(Projectile, Ember, Curse * 0.3f, 2, 0.6f, 70f, wave: 2f, waveLength: 16f);
            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(Color.White), 0.2f, headFirst: true);
            return false;
        }

        // Cursed embers where it ends (every client; nothing on a server).
        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Flash(Projectile.Center, Curse, 1, 2, 8);
            ParticleBursts.Sparks(Projectile.Center, Ember, 5, 3f, 16);
        }

        public override void OnHitNPC(
            NPC target,
            NPC.HitInfo hit,
            int damageDone)
        {
            Player player =
                Main.player[Projectile.owner];

            var cursed =
                player.GetModPlayer<CursedMagePlayer>();

            if (!cursed.IsActiveCursedMage())
            {
                return;
            }

            cursed.GainEnergy(2);

            target.AddBuff(
                BuffID.ShadowFlame,
                120);
        }
    }
}

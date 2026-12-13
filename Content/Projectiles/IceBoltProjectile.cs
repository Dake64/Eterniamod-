using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Globals;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles
{
    public class IceBoltProjectile : ModProjectile
    {
        // The Arcane Focus's own bolt: four frames of a glint running down the crystal
        // (tools/gen_bolts.ps1), fading copies (ProjectileFx, 2026-12-05), and since 2026-12-13
        // (D-065) a straight thread of frost in a cold mist and ice that falls where it breaks.
        private static readonly Color Ice = new(150, 215, 255);
        private static readonly Color Mist = new(215, 245, 255);

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileFx.KeepTrail(Type, 6);
        }

        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.DamageType = DamageClass.Magic;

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
            Lighting.AddLight(Projectile.Center, 0.2f, 0.4f, 0.6f);

            if (!Main.dedServ && Projectile.timeLeft % 5 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + Main.rand.NextVector2Circular(4f, 4f), Main.rand.NextVector2Circular(0.3f, 0.3f), Mist, 24));
            }
        }

        // Magic ice glows by itself, even in a cave.
        public override bool PreDraw(ref Color lightColor)
        {
            ShotFx.Ribbon(Projectile, Mist, Ice * 0.2f, 2, 0.6f, 70f);
            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(Color.White), 0.2f, headFirst: true);
            return false;
        }

        // Shards of frost where it ends (every client; nothing on a server).
        public override void OnKill(int timeLeft)
        {
            ShotFx.Shards(Projectile.Center, Ice, 6, 2.2f, 0.2f, 26);
            ShotFx.Twinkle(Projectile.Center, Mist, 3, 14);
        }

        public override void OnHitNPC(
            NPC target,
            NPC.HitInfo hit,
            int damageDone)
        {
            Player player =
                Main.player[Projectile.owner];

            var elementalist =
                player.GetModPlayer<ElementalistPlayer>();

            if (!elementalist.IsActiveElementalist())
            {
                return;
            }

            int frostTime = 180;

            if (elementalist.LevelOf(ElementalAttunement.Water) >= 3)
            {
                frostTime += 60;
            }

            target.AddBuff(
                BuffID.Frostburn,
                frostTime);

            // The chill, deeper from Water mastery 2 (Ice's until 2026-10-01). It was a one-time cut of the target's velocity,
            // which its AI set back on the next tick: no slow at all.
            ElementalStatusGlobalNPC.Chill(target, deep: elementalist.LevelOf(ElementalAttunement.Water) >= 2, ElementalAttunement.ChillTicks);

            // (The charge and the mastery come from casting now -- ElementalistPlayer.OnConsumeMana.)
        }
    }
}

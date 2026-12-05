using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles
{
    // A DROP'S BOLT: what an orbiting drop of the Arcane Overload fires when the Infinity Mage
    // casts a spell of the arsenal -- the echo, made visible (it was a pale copy of the spell).
    // A small drop of mana, head first, that seeks the nearest foe in reach and breaks on it. It
    // carries its share of the spell (InfinityMagePlayer.FireDrops) and never pays anything back:
    // it is not a ManaBolt, so no tithe, siphon or refund can come twice.
    public class OverloadDropBolt : ModProjectile
    {
        public override string Texture => "ETERNIA/Content/Projectiles/OverloadDropBolt";

        // Four frames of a flickering tail (tools/gen_bolts.ps1) and a short trail (ProjectileFx,
        // 2026-12-05).
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileFx.KeepTrail(Type, 5);
        }

        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 90;
        }

        public override void AI()
        {
            NPC target = InfinityMagePlayer.NearestFoe(Projectile.Center, InfinityOverflow.DropReach, null);

            if (target != null)
            {
                Vector2 toward = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY);
                float speed = System.Math.Max(InfinityOverflow.DropBoltSpeed, Projectile.velocity.Length());
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, toward * speed, 0.14f);
            }

            // A dart pointing up on the sheet: the round head leads.
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            Lighting.AddLight(Projectile.Center, InfinityOverflow.OverloadColor.ToVector3() * 0.35f);

            ProjectileFx.Animate(Projectile, 4);

            if (Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.BlueTorch, -Projectile.velocity * 0.12f, 0, InfinityOverflow.OverloadColor, 0.8f);
                d.noGravity = true;
            }
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Puff(Projectile.Center, InfinityOverflow.OverloadColor, 5, 20);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * 0.95f;

        public override bool PreDraw(ref Color lightColor)
        {
            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(lightColor), 0.4f, headFirst: true);
            return false;
        }
    }
}

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Globals;
using Eternia.Content.Particles;
using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles
{
    // A weak point's burst (2026-10-07, the Gunslinger pass): RUPTURE -- the foe bursts on its
    // neighbours (it skips the foe itself) and spreads its poison -- and the COUNTERSHOT, which
    // strikes the foe and everything around it. A hitbox for three frames, everything inside hit
    // once, and a ring in the verb's colour; it never draws, so it borrows a texture only because a
    // projectile has to load one.
    //
    //   ai[0] = radius (px), ai[1] = debuff to put on (0 = none), ai[2] = the verb (its colour).
    //   localAI[1] = the foe to skip, +1 (set by the owner right after the spawn; hits are the owner's).
    public class WeakPointBurst : ModProjectile
    {
        public override string Texture => "ETERNIA/Content/Projectiles/FighterPunchProjectile";

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;

            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;

            Projectile.penetrate = -1;
            Projectile.timeLeft = 3;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override bool PreDraw(ref Color lightColor) => false;

        public override bool? CanHitNPC(NPC target)
        {
            if (Projectile.localAI[1] > 0f && target.whoAmI == (int)Projectile.localAI[1] - 1)
            {
                return false;
            }

            return null;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            int debuff = (int)Projectile.ai[1];

            if (debuff > 0)
            {
                target.AddBuff(debuff, WeakPointRules.RuptureDebuffTicks);
            }
        }

        // Sized and shown on the first tick, not in OnSpawn: a remote client builds it from a sync.
        public override void AI()
        {
            if (Projectile.localAI[0] != 0f)
            {
                return;
            }

            Projectile.localAI[0] = 1f;

            int radius = (int)MathHelper.Clamp(Projectile.ai[0], 16f, 400f);
            Vector2 center = Projectile.Center;

            Projectile.width = radius * 2;
            Projectile.height = radius * 2;
            Projectile.Center = center;

            if (Main.dedServ)
            {
                return;
            }

            Color color = WeakPointGlobalNPC.ColorOf((WeakVerb)(int)Projectile.ai[2]);
            ParticleBursts.Ring(center, color, 8f, radius, 18, 2);
            ParticleBursts.Sparks(center, color, 10 + radius / 12, 6f, 20);
        }
    }
}

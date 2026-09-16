using Eternia.Content.Items.Weapons.Fighter;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Projectiles
{
    // A splash of a fist's effect around a point (FistEffects.Burst): the Thornfist's spore
    // burst, the Hallowed Knuckles' crit of light, the Plaguebringer's contagion. It is a
    // hitbox for three frames -- everything inside is hit once -- and a ring of dust; it never
    // draws, so it borrows the punch's texture only because a projectile has to load one.
    //
    //   ai[0] = radius (px), ai[1] = debuff to put on (0 = none), ai[2] = the dust of the ring.
    //
    // The ring and the size are set on the first AI tick, not in OnSpawn: a remote client
    // builds the projectile from a sync and never runs OnSpawn, but ai[] arrives with it.
    public class FistBurst : ModProjectile
    {
        public override string Texture => "ETERNIA/Content/Projectiles/FighterPunchProjectile";

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;

            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;

            Projectile.penetrate = -1;
            Projectile.timeLeft = 3;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            // Everything inside is hit once by this burst, whatever else is hitting it.
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override bool PreDraw(ref Color lightColor) => false;

        // A burst spawned by the gancho skips the foe the gancho itself launched: the index (+1)
        // rides in localAI[1], set by the owner right after the spawn -- hits are decided on the
        // owner's client, so a local field is enough.
        public override bool? CanHitNPC(NPC target)
        {
            if (Projectile.localAI[1] > 0f && target.whoAmI == (int)Projectile.localAI[1] - 1)
            {
                return false;
            }

            return null;
        }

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

            int dust = (int)Projectile.ai[2];

            if (Main.dedServ || dust < 0)
            {
                return;
            }

            // A ring flying outward from the middle, sized to the burst.
            int count = 12 + radius / 6;

            for (int i = 0; i < count; i++)
            {
                Vector2 direction = (MathHelper.TwoPi * i / count).ToRotationVector2();

                Dust d = Dust.NewDustPerfect(center + direction * radius * 0.35f, dust, direction * (radius / 18f));
                d.noGravity = true;
                d.scale = 1.4f;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            int buff = (int)Projectile.ai[1];

            if (buff > 0)
            {
                FistEffects.Inflict(target, buff, FistEffects.BurstDebuffTicks);
            }
        }
    }
}

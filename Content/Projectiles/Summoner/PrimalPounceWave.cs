using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Taming;

namespace Eternia.Content.Projectiles.Summoner
{
    // The landing of a POUNCE (D-053 step 4): a walker in its PRIMAL FORM leaps at its prey and
    // comes down in a shockwave. Its owner's client makes it where the creature lands; it is a
    // hitbox for three frames -- everything inside is hit once -- and a ring of the creature's
    // colour, so it never draws: it points at a vanilla sheet (the Hornet staff's stinger, loaded
    // at runtime; no Re-Logic art enters the repo) only because a projectile has to load one. Its
    // hits are the creature's own blow (TamedCreatureMinion.CreatureStruck): the species' wound,
    // experience and the beast wound.
    //
    //   ai[0] = the species' index, ai[1] = the creature's id in its owner's Stable, ai[2] = radius.
    //
    // The size and the ring are set on the first AI tick, not in OnSpawn: a remote client builds
    // the projectile from a sync and never runs OnSpawn, but ai[] arrives with it.
    public class PrimalPounceWave : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.HornetStinger;

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;

            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;

            Projectile.penetrate = -1;
            Projectile.timeLeft = 3;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override bool PreDraw(ref Color lightColor) => false;

        public override void AI()
        {
            if (Projectile.localAI[0] != 0f)
            {
                return;
            }

            Projectile.localAI[0] = 1f;

            int radius = (int)MathHelper.Clamp(Projectile.ai[2], 16f, 200f);
            Vector2 center = Projectile.Center;

            Projectile.width = radius * 2;
            Projectile.height = radius;
            Projectile.Center = center;

            if (Main.dedServ)
            {
                return;
            }

            TameSpecies species = TameSpeciesRegistry.Get((int)Projectile.ai[0]);
            Color aura = species?.AuraColor ?? new Color(255, 150, 40);

            ParticleBursts.Ring(center, aura, 8f, radius, 18, 2);
            ParticleBursts.Sparks(center, aura, 10, 5f, 18);

            // Earth thrown up along the ground on both sides.
            for (int i = 0; i < 14; i++)
            {
                float side = i % 2 == 0 ? 1f : -1f;
                Dust dirt = Dust.NewDustPerfect(center + new Vector2(side * Main.rand.NextFloat(radius), 6f), DustID.Dirt,
                    new Vector2(side * Main.rand.NextFloat(1f, 3f), -Main.rand.NextFloat(2f, 4.5f)), 80, default, 1.3f);
                dirt.noGravity = false;
            }

            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.5f, Pitch = -0.2f }, center);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            TamedCreatureMinion.CreatureStruck(Projectile.owner, (int)Projectile.ai[1],
                TameSpeciesRegistry.Get((int)Projectile.ai[0]), target, damageDone);
        }
    }
}

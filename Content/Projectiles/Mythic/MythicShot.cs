using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Summoner;
using Eternia.Content.Taming;

namespace Eternia.Content.Projectiles.Mythic
{
    // A mythic creature's shot (D-053 step 5): the Manticore's spike, the Phoenix's flame, the
    // Hydra's venom, the Star Dragon's breath. ONE projectile for both sides of the creature:
    //   ai[0] = 1  a WILD creature's (Content/NPCs/Mythic): hostile, it hurts players and tamed
    //              creatures (TamedCreatureMinion counts hostile shots as blows);
    //   ai[0] = 0  a TAMED creature's (TamedCreatureMinion): friendly, summon damage, a minion's
    //              shot; its hits do what the creature's bite does (CreatureStruck): its poison or
    //              fire, its experience and, for a Beast Tamer, the beast wound.
    // The side is set again every tick from ai[0], which travels with the projectile, so every
    // client agrees. The creature that fired it is remembered where it was fired (its owner's
    // client, the only one that keeps a Stable), like the Hornet's stingers.
    public abstract class MythicShot : ModProjectile
    {
        public bool Wild => Projectile.ai[0] == 1f;

        private int speciesIndex = -1;
        private int creatureId;

        protected virtual int Frames => 4;
        protected virtual int Size => 14;
        protected virtual int Life => 150;
        protected virtual bool Spins => false;
        protected virtual float Gravity => 0f;
        protected virtual bool ThroughWalls => false;

        // Its glow (light, trail), the dust it sheds and the debuff it leaves on a player.
        protected abstract Color Glow { get; }
        protected abstract int DustType { get; }
        protected virtual int PlayerDebuff => 0;
        protected virtual int PlayerDebuffTicks => 180;

        // Fires one: from a wild creature (server or singleplayer) or a tamed one (its owner).
        public static Projectile Fire(IEntitySource source, Vector2 at, Vector2 velocity, int type, int damage,
            float knockback, bool wild) =>
            Projectile.NewProjectileDirect(source, at, velocity, type, damage, knockback, Main.myPlayer, wild ? 1f : 0f);

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = Frames;
            ProjectileFx.KeepTrail(Type, 5);
            ProjectileID.Sets.MinionShot[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = Size;
            Projectile.height = Size;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            Projectile.timeLeft = Life;
            Projectile.tileCollide = !ThroughWalls;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = -1;
        }

        public override void OnSpawn(IEntitySource source)
        {
            if (source is EntitySource_Parent parent && parent.Entity is Projectile shooter &&
                shooter.ModProjectile is TamedCreatureMinion creature)
            {
                speciesIndex = creature.SpeciesIndex;
                creatureId = creature.CreatureId;
            }

            TakeSide();
        }

        private void TakeSide()
        {
            if (Wild)
            {
                Projectile.hostile = true;
                Projectile.friendly = false;
            }
        }

        public override void AI()
        {
            TakeSide();

            if (Gravity > 0f)
            {
                Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + Gravity, 14f);
            }

            Projectile.rotation = Spins
                ? Projectile.rotation + 0.25f * System.Math.Sign(Projectile.velocity.X == 0f ? 1f : Projectile.velocity.X)
                : Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            ProjectileFx.Animate(Projectile, 4);
            Lighting.AddLight(Projectile.Center, Glow.ToVector3() * 0.45f);

            if (!Main.dedServ && Main.rand.NextBool(3))
            {
                Dust dust = Dust.NewDustPerfect(Projectile.Center, DustType, -Projectile.velocity * 0.15f, 100, default, 1.1f);
                dust.noGravity = true;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (speciesIndex >= 0)
            {
                TamedCreatureMinion.CreatureStruck(Projectile.owner, creatureId,
                    TameSpeciesRegistry.Get(speciesIndex), target, damageDone);
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (PlayerDebuff > 0)
            {
                target.AddBuff(PlayerDebuff, PlayerDebuffTicks);
            }
        }

        public override void OnKill(int timeLeft)
        {
            if (Main.dedServ)
            {
                return;
            }

            for (int i = 0; i < 6; i++)
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustType, 0f, 0f, 100, default, 1.2f);
                dust.noGravity = true;
                dust.velocity *= 1.6f;
            }
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override bool PreDraw(ref Color lightColor)
        {
            ProjectileFx.Draw(Projectile, Color.White, 0.4f, Glow);
            return false;
        }
    }
}

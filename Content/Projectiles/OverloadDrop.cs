using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles
{
    // A DROP OF THE OVERLOAD (2026-09-26, the Overload rebuilt: the owner found it "muy normal").
    // The drop over the Infinity Mage bursts into these when the Overload opens; they orbit the
    // caster while it runs, and InfinityMagePlayer makes them answer every spell of the arsenal
    // with a homing bolt (OverloadDropBolt) and adds one per spell up to the tier's cap -- the
    // crescendo. When the Overload closes they DIVE at the nearest foes and burst: the finale.
    //
    //   ai[0]  the drop's slot on the orbit (0 .. the tier's cap - 1)
    //   ai[1]  0 orbiting, 1 diving (the owner sets it, the sync carries it)
    //   ai[2]  the dive's target (an NPC index, -1 none)
    //   localAI[0]  the owner's fire cooldown; localAI[1]  the dive has begun (every client)
    //
    // Only the owner's client decides a drop's life: it kills an orbiting drop the moment the
    // Overload is gone without a finale (death, the Soul lost). Every client places the orbit
    // itself, from the slot, so the drops turn smoothly on every screen. Orbiting, a drop strikes
    // nothing; diving, it strikes once.
    public class OverloadDrop : ModProjectile
    {
        public override string Texture => "ETERNIA/Content/Projectiles/OverloadDrop";

        private const int DiveTicks = 90;

        public bool Diving => Projectile.ai[1] == 1f;

        // Four frames of the drop wobbling like water (tools/gen_bolts.ps1); it leaves a trail only
        // when it dives (ProjectileFx, 2026-12-05).
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileFx.KeepTrail(Type, 6);
        }

        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 24;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 2;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];

            // Orbiting strikes nothing; diving strikes (friendly is not synced: every client sets it).
            Projectile.friendly = Diving;

            ProjectileFx.Animate(Projectile, Diving ? 4 : 8);

            if (Diving)
            {
                Dive(owner);
                return;
            }

            var mage = owner.GetModPlayer<InfinityMagePlayer>();

            if (Projectile.owner == Main.myPlayer && (!owner.active || owner.dead || !mage.Overloaded))
            {
                Projectile.Kill();
                return;
            }

            Projectile.timeLeft = 2;

            if (Projectile.localAI[0] > 0f)
            {
                Projectile.localAI[0]--;
            }

            // The orbit: the slots spread evenly over the tier's cap, turning, bobbing a little.
            int cap = InfinityOverflow.DropCapFor(MechanicTier.Current());
            float angle = Main.GameUpdateCount * InfinityOverflow.DropOrbitSpeed + Projectile.ai[0] * MathHelper.TwoPi / cap;
            float bob = (float)System.Math.Sin(Main.GameUpdateCount * 0.1f + Projectile.ai[0]) * 3f;

            Projectile.Center = owner.MountedCenter + new Vector2(0f, -6f + bob) + angle.ToRotationVector2() * InfinityOverflow.DropOrbitRadius;
            Projectile.velocity = Vector2.Zero;
            Projectile.rotation = 0f;

            Lighting.AddLight(Projectile.Center, InfinityOverflow.OverloadColor.ToVector3() * 0.4f);

            if (Main.rand.NextBool(6))
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center + new Vector2(0f, 8f), DustID.BlueTorch, new Vector2(0f, 0.6f), 0, InfinityOverflow.OverloadColor, 0.8f);
                d.noGravity = true;
            }
        }

        // THE FINALE: fall on the target, the round belly first; retarget if it died; burst on
        // the hit. With nothing left to seek, the owner bursts it where it is.
        private void Dive(Player owner)
        {
            if (Projectile.localAI[1] == 0f)
            {
                Projectile.localAI[1] = 1f;
                Projectile.timeLeft = DiveTicks;
            }

            int index = (int)Projectile.ai[2];
            NPC target = index >= 0 && index < Main.maxNPCs && Main.npc[index].CanBeChasedBy(Projectile) ? Main.npc[index] : null;

            if (target == null)
            {
                target = InfinityMagePlayer.NearestFoe(Projectile.Center, InfinityOverflow.DropReach, null);

                if (target == null)
                {
                    if (Projectile.owner == Main.myPlayer)
                    {
                        Projectile.Kill();
                    }

                    return;
                }

                Projectile.ai[2] = target.whoAmI;
            }

            Vector2 toward = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY);
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, toward * 18f, 0.22f);
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;

            Lighting.AddLight(Projectile.Center, InfinityOverflow.OverloadColor.ToVector3() * 0.6f);

            Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.BlueTorch, -Projectile.velocity * 0.1f, 0, InfinityOverflow.OverloadColor, 1.1f);
            d.noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.owner == Main.myPlayer)
            {
                Projectile.Kill();
            }
        }

        // The burst, on every screen: a ring and sparks where the drop broke.
        public override void OnKill(int timeLeft)
        {
            Color color = InfinityOverflow.OverloadColor;

            if (Diving)
            {
                ParticleBursts.Ring(Projectile.Center, color, 4f, 44f, 16, 1);
                ParticleBursts.Sparks(Projectile.Center, color, 10, 6f, 18);
                SoundEngine.PlaySound(SoundID.Item27 with { Volume = 0.5f, Pitch = 0.3f }, Projectile.Center);
            }
            else
            {
                ParticleBursts.Puff(Projectile.Center, color, 4, 24);
            }
        }

        // Mana shines by itself.
        public override Color? GetAlpha(Color lightColor) => Color.White * 0.95f;

        public override bool PreDraw(ref Color lightColor)
        {
            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(lightColor), Diving ? 0.45f : 0f);
            return false;
        }
    }
}

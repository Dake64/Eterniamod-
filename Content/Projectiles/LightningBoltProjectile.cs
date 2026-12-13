using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles
{
    // The Revenite Scepter's own bolt: yellow lightning. Four frames, a different crackle in each
    // (tools/gen_bolts.ps1), a jagged ribbon of lightning behind it and little arcs thrown off as it
    // flies (D-065). The Nullsteel Scepter shared it until 2026-12-13; it fires its own surge now
    // (NullsteelSurge, which inherits the strike and the Elementalist's arc and changes only the look).
    public class LightningBoltProjectile : ModProjectile
    {
        // The look: the bolt's colour, its sparks' and its light (a surge of its own overrides them).
        protected virtual Color Bolt => new(255, 225, 80);
        protected virtual Color Spark => new(255, 240, 150);
        protected virtual Vector3 Glow => new(0.6f, 0.55f, 0.2f);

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

            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            // The sprite points up on its sheet (tools/gen_bolts.ps1); turn it along the flight.
            Projectile.rotation =
                Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            // Two updates a tick (extraUpdates): a new crackle every three ticks.
            ProjectileFx.Animate(Projectile, 6);
            Lighting.AddLight(Projectile.Center, Glow);

            // Now and then a little arc jumps off it (age in localAI[0]: two updates a tick).
            if (ShotFx.Tick(Projectile) % 10 == 5)
            {
                ShotFx.Crackle(Projectile.Center, Spark, 1, 16f, 6, 4f);
            }
        }

        // Lightning shines by itself, even in a cave: a jagged ribbon behind the crackling bolt.
        public override bool PreDraw(ref Color lightColor)
        {
            Trail();
            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(Color.White), 0.15f, headFirst: true);
            return false;
        }

        protected virtual void Trail()
        {
            ShotFx.Ribbon(Projectile, Bolt, Bolt * 0.2f, 2, 0.7f, 90f, jag: 5f);
        }

        // A snap of light and arcs where it ends (every client; nothing on a server).
        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Flash(Projectile.Center, Spark, 1, 2, 8);
            ShotFx.Crackle(Projectile.Center, Bolt, 3, 22f, 8);
            ParticleBursts.Sparks(Projectile.Center, Spark, 4, 3f, 12);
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

            // The arc: the nearest other foe takes a third of the hit (half from Lightning level 2),
            // reaching further from level 5. It used to put "electrified" on the target -- a
            // PLAYER debuff; NPCs have none, so it did nothing -- and to draw sparks on the next
            // foe without striking it.
            if (Projectile.owner != Main.myPlayer)
            {
                return;
            }

            // Lightning's mastery went with Lightning (2026-10-01): the bolt grows with yours.
            float chainRange = elementalist.MasteryLevel >= 5 ? 350f : 250f;
            NPC best = null;

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (npc.friendly || npc.dontTakeDamage || npc.CountsAsACritter || npc.whoAmI == target.whoAmI)
                {
                    continue;
                }

                float distance = Vector2.Distance(target.Center, npc.Center);

                if (distance <= chainRange && (best == null || distance < Vector2.Distance(target.Center, best.Center)))
                {
                    best = npc;
                }
            }

            if (best == null)
            {
                return;
            }

            float share = elementalist.MasteryLevel >= 2 ? ElementalAttunement.AffinityArcFraction : ElementalAttunement.ArcFraction;

            best.SimpleStrikeNPC(System.Math.Max(1, (int)(damageDone * share)), 0, false, 0f, DamageClass.Magic);

            int dustAmount = elementalist.MasteryLevel >= 3 ? 25 : 10;

            for (int i = 0; i < dustAmount; i++)
            {
                Dust.NewDust(best.position, best.width, best.height, DustID.YellowTorch);
            }

            // (The charge and the mastery come from casting now -- ElementalistPlayer.OnConsumeMana.)
        }
    }
}

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles
{
    public class LightningBoltProjectile : ModProjectile
    {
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

            Dust.NewDust(
                Projectile.position,
                Projectile.width,
                Projectile.height,
                DustID.YellowTorch);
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

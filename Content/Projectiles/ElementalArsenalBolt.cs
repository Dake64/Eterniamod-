using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Globals;
using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles
{
    // One projectile for the whole Elemental Mage arsenal, parameterized by element in
    // ai[0] (0 Fire, 1 Ice, 2 Lightning, 3 Wind, 4 Earth). Every elemental staff fires
    // this; the affinity/cycle staves pass the player's ACTIVE element.
    //
    // The base element effect (burn/chill/arc/pierce/burst) applies to ANY caster,
    // so pre-Hardmode these read as normal elemental weapons. In Hardmode the Elemental
    // Affinity globals (ElementalAffinityGlobalProjectile/Item) overlay the active
    // affinity on top, so the same arsenal plays completely differently per affinity.
    public class ElementalArsenalBolt : ModProjectile
    {
        private int Element => (int)Projectile.ai[0];

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            Projectile.ignoreWater = true;
        }

        public override void OnSpawn(IEntitySource source)
        {
            // Wind pierces a little on its own (the Wind affinity adds more in Hardmode).
            if (Element == 3)
            {
                Projectile.penetrate = 2;
            }
        }

        public override void AI()
        {
            Dust.NewDust(
                Projectile.position,
                Projectile.width,
                Projectile.height,
                ElementDust(Element));

            Lighting.AddLight(
                Projectile.Center,
                ElementalistPlayer.ElementColor(Element).ToVector3() * 0.3f);
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return ElementalistPlayer.ElementColor(Element);
        }

        // Base element effect -- applies to any caster (works pre-Hardmode), and every one of
        // them REAL. Until 2026-09-24 Ice's slow was vanilla's Chilled and Lightning's was
        // Electrified -- PLAYER debuffs, which an NPC does not have: they did nothing -- and
        // Earth was a puff of dust. (The charge and the mastery come from casting now, for every
        // magic weapon: ElementalistPlayer.OnConsumeMana.)
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            switch (Element)
            {
                case 0: // Fire
                    target.AddBuff(BuffID.OnFire, 240);
                    break;

                case 1: // Ice: frostburn + the chill (a real slow)
                    target.AddBuff(BuffID.Frostburn, 120);
                    ElementalStatusGlobalNPC.Chill(target, deep: false, ElementalAttunement.ChillTicks);
                    break;

                case 2: // Lightning: an arc to the nearest other foe, a third of the hit
                    if (Projectile.owner == Main.myPlayer)
                    {
                        Arc(target, damageDone);
                    }
                    break;

                case 3: // Wind: pure pierce, no debuff
                    break;

                case 4: // Earth: a little rock burst, a quarter of the hit to what stands close
                    for (int i = 0; i < 14; i++)
                    {
                        Dust.NewDust(target.position, target.width, target.height, DustID.Dirt);
                    }

                    if (Projectile.owner == Main.myPlayer)
                    {
                        RockBurst(target, damageDone);
                    }
                    break;
            }
        }

        private static void Arc(NPC source, int damageDone)
        {
            NPC best = null;
            float bestDist = 250f;

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (npc.friendly || npc.dontTakeDamage || npc.CountsAsACritter || npc.whoAmI == source.whoAmI)
                {
                    continue;
                }

                float dist = Vector2.Distance(source.Center, npc.Center);

                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = npc;
                }
            }

            if (best == null)
            {
                return;
            }

            best.SimpleStrikeNPC(System.Math.Max(1, (int)(damageDone * ElementalAttunement.ArcFraction)), 0, false, 0f, DamageClass.Magic);

            for (int i = 0; i < 8; i++)
            {
                Dust.NewDust(best.position, best.width, best.height, DustID.YellowTorch);
            }
        }

        private static void RockBurst(NPC source, int damageDone)
        {
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (npc.friendly || npc.dontTakeDamage || npc.CountsAsACritter || npc.whoAmI == source.whoAmI)
                {
                    continue;
                }

                if (Vector2.Distance(source.Center, npc.Center) <= 48f)
                {
                    npc.SimpleStrikeNPC(System.Math.Max(1, damageDone / 4), 0, false, 0f, DamageClass.Magic);
                }
            }
        }

        private static int ElementDust(int element)
        {
            return element switch
            {
                0 => DustID.Torch,
                1 => DustID.Ice,
                2 => DustID.YellowTorch,
                3 => DustID.Cloud,
                4 => DustID.Dirt,
                _ => DustID.Torch
            };
        }
    }
}

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Globals;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles
{
    // One projectile for the whole Elemental Mage arsenal, parameterized by element in ai[0]
    // (0 Fire, 1 Ice, 2 Lightning, 3 Wind, 4 Earth) and by the staff's SIGNATURE in ai[1]
    // (ElementalSignature). Every elemental staff fires this; the staves of the five elements
    // pass the player's ACTIVE element (or the next of the five).
    //
    // The base element effect (burn/chill/arc/pierce/burst) applies to ANY caster, so
    // pre-Hardmode these read as normal elemental weapons; the signatures are what the hardmode
    // staves do on top. In Hardmode the Elemental Affinity globals (ElementalAffinityGlobalProjectile
    // /Item) overlay the active affinity on top of everything.
    public class ElementalArsenalBolt : ModProjectile
    {
        private int Element => (int)Projectile.ai[0];
        private int Signature => (int)Projectile.ai[1];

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

        public override void AI()
        {
            // The bolt's shape, on EVERY client's first tick (OnSpawn only runs where it was cast).
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                Shape();
            }

            Dust.NewDust(
                Projectile.position,
                Projectile.width,
                Projectile.height,
                ElementDust(Element));

            if (Signature == ElementalSignature.Glacier && Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.IceTorch);
                d.noGravity = true;
                d.scale = 1.2f;
            }

            Lighting.AddLight(
                Projectile.Center,
                ElementalistPlayer.ElementColor(Element).ToVector3() * 0.3f);
        }

        // Pierce is ADDED, never set: the Wind affinity's own pierce, given at spawn, stays.
        private void Shape()
        {
            // Wind pierces a little on its own; a SQUALL pierces five.
            if (Element == 3)
            {
                AddPierce(1);
            }

            if (Signature == ElementalSignature.Squall)
            {
                AddPierce(ElementalSignature.SquallPierce - 1);
            }

            // A GLACIER is a great crystal.
            if (Signature == ElementalSignature.Glacier)
            {
                Projectile.scale = ElementalSignature.GlacierScale;
                Projectile.Resize((int)(14 * ElementalSignature.GlacierScale), (int)(14 * ElementalSignature.GlacierScale));
            }

            // A RICOCHET strikes each foe once and leaps to the next.
            if (Signature == ElementalSignature.Ricochet)
            {
                AddPierce(ElementalSignature.RicochetLeaps);
                Projectile.usesLocalNPCImmunity = true;
                Projectile.localNPCHitCooldown = -1;
            }
        }

        private void AddPierce(int more)
        {
            if (Projectile.penetrate > 0)
            {
                Projectile.penetrate += more;
            }
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return ElementalistPlayer.ElementColor(Element);
        }

        // SQUALL: the gust hurls what it pierces.
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Signature == ElementalSignature.Squall)
            {
                modifiers.Knockback *= ElementalSignature.SquallKnockback;
            }
        }

        // Base element effect -- applies to any caster (works pre-Hardmode), and every one of
        // them REAL. Until 2026-09-24 Ice's slow was vanilla's Chilled and Lightning's was
        // Electrified -- PLAYER debuffs, which an NPC does not have: they did nothing -- and
        // Earth was a puff of dust. (The charge and the mastery come from casting now, for every
        // magic weapon: ElementalistPlayer.OnConsumeMana.) Then the staff's signature.
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            switch (Element)
            {
                case 0: // Fire -- HELLFIRE: Hellfire
                    if (Signature == ElementalSignature.Hellfire)
                    {
                        target.AddBuff(BuffID.OnFire3, ElementalSignature.HellfireTicks);
                    }
                    else
                    {
                        target.AddBuff(BuffID.OnFire, 240);
                    }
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

                case 4: // Earth: a rock burst -- AFTERSHOCK: twice as wide, for half the hit
                    for (int i = 0; i < 14; i++)
                    {
                        Dust.NewDust(target.position, target.width, target.height, DustID.Dirt);
                    }

                    if (Projectile.owner == Main.myPlayer)
                    {
                        RockBurst(target, damageDone, Signature == ElementalSignature.Aftershock);
                    }
                    break;
            }

            if (Projectile.owner != Main.myPlayer)
            {
                return;
            }

            switch (Signature)
            {
                case ElementalSignature.Phoenix:
                    FlameBurst(target, damageDone);
                    break;

                case ElementalSignature.Glacier:
                    if (Main.rand.NextBool(ElementalSignature.GlacierFreezeOneIn))
                    {
                        ElementalStatusGlobalNPC.Freeze(target, ElementalSignature.GlacierFreezeTicks);
                    }
                    break;

                case ElementalSignature.Ricochet:
                    Leap(target);
                    break;
            }
        }

        // Everything a burst can reach: hostile, hittable, not a critter, not the foe it came from.
        private static bool Burstable(NPC npc, NPC source)
        {
            return !npc.friendly && !npc.dontTakeDamage && !npc.CountsAsACritter && npc.whoAmI != source.whoAmI;
        }

        private static void Arc(NPC source, int damageDone)
        {
            NPC best = null;
            float bestDist = 250f;

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!Burstable(npc, source))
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

        private static void RockBurst(NPC source, int damageDone, bool aftershock)
        {
            float radius = aftershock ? ElementalSignature.AftershockRadius : ElementalSignature.RockRadius;
            float share = aftershock ? ElementalSignature.AftershockShare : ElementalSignature.RockShare;

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (Burstable(npc, source) && Vector2.Distance(source.Center, npc.Center) <= radius)
                {
                    npc.SimpleStrikeNPC(System.Math.Max(1, (int)(damageDone * share)), 0, false, 0f, DamageClass.Magic);
                }
            }

            if (!aftershock)
            {
                return;
            }

            // The ground heaves: five pillars of dust across the burst, and the thud.
            for (int k = -2; k <= 2; k++)
            {
                float x = source.Center.X + k * radius * 0.4f;

                for (int j = 0; j < 6; j++)
                {
                    Dust d = Dust.NewDustDirect(new Vector2(x - 4f, source.Bottom.Y - j * 10f), 8, 8, DustID.Dirt);
                    d.velocity = new Vector2(0f, -2.5f - j * 0.4f);
                    d.scale = 1.3f;
                }
            }

            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.5f, Pitch = -0.4f }, source.Center);
        }

        // PHOENIX: the bolt bursts into flame where it lands -- a third of the hit to every foe
        // around it, and they burn.
        private static void FlameBurst(NPC source, int damageDone)
        {
            int share = System.Math.Max(1, (int)(damageDone * ElementalSignature.PhoenixShare));

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (Burstable(npc, source) && Vector2.Distance(source.Center, npc.Center) <= ElementalSignature.PhoenixRadius)
                {
                    npc.SimpleStrikeNPC(share, 0, false, 0f, DamageClass.Magic);
                    npc.AddBuff(BuffID.OnFire, 180);
                }
            }

            Color fire = ElementalAttunement.ColorOf(ElementalAttunement.Fire);
            ParticleBursts.Ring(source.Center, fire, 8f, ElementalSignature.PhoenixRadius, 18, 2);
            ParticleBursts.Sparks(source.Center, fire, 14, 7f, 20);
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.5f, Pitch = 0.2f }, source.Center);
        }

        // RICOCHET: while it has leaps left, the bolt turns to the nearest foe it has not struck.
        private void Leap(NPC from)
        {
            if (Projectile.penetrate <= 1)
            {
                return;
            }

            NPC next = null;
            float best = ElementalSignature.RicochetRange;

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.CanBeChasedBy(Projectile) || npc.whoAmI == from.whoAmI || Projectile.localNPCImmunity[npc.whoAmI] != 0)
                {
                    continue;
                }

                float dist = Vector2.Distance(from.Center, npc.Center);

                if (dist < best)
                {
                    best = dist;
                    next = npc;
                }
            }

            if (next == null)
            {
                return;
            }

            float speed = System.Math.Max(Projectile.velocity.Length(), 8f);
            Projectile.velocity = Vector2.Normalize(next.Center - Projectile.Center) * speed;
            Projectile.netUpdate = true;

            ParticleBursts.Sparks(from.Center, ElementalAttunement.ColorOf(ElementalAttunement.Lightning), 8, 6f, 14);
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

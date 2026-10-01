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
    // (0 Fire, 1 Water, 2 Wind, 3 Earth -- ElementalAttunement; until 2026-10-01 there were five,
    // with Ice and Lightning), by the staff's SIGNATURE in ai[1] (ElementalSignature), and by
    // ai[2] = 1 when it was cast AWAKENED -- while the Elementalist's infusion ran -- which makes
    // its signature its awakened self. Every elemental staff fires this; the staves of many
    // elements pass the Elementalist's element (or the next of the four).
    //
    // The base element effect (burn/soak and chill/pierce/burst) applies to ANY caster, so
    // pre-Hardmode these read as normal elemental weapons; the signatures are what the hardmode
    // staves do on top. In Hardmode the Elemental Affinity globals (ElementalAffinityGlobalProjectile
    // /Item) overlay the element -- and the infusion -- on top of everything.
    public class ElementalArsenalBolt : ModProjectile
    {
        private int Element => (int)Projectile.ai[0];
        private int Signature => (int)Projectile.ai[1];
        private bool Awakened => Projectile.ai[2] == 1f;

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

            // Awakened, the bolt burns brighter and sheds its element.
            if (Awakened && Main.rand.NextBool(2))
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, ElementDust(Element));
                d.noGravity = true;
                d.velocity *= 0.3f;
                d.scale = 1.5f;
            }

            Lighting.AddLight(
                Projectile.Center,
                ElementalistPlayer.ElementColor(Element).ToVector3() * (Awakened ? 0.55f : 0.3f));
        }

        // Pierce is ADDED, never set: the Wind affinity's own pierce, given at spawn, stays.
        private void Shape()
        {
            // Wind pierces a little on its own; a SQUALL pierces five (ten, awakened).
            if (Element == ElementalAttunement.Wind)
            {
                AddPierce(1);
            }

            if (Signature == ElementalSignature.Squall)
            {
                AddPierce((Awakened ? ElementalSignature.AwakenedSquallPierce : ElementalSignature.SquallPierce) - 1);
            }

            // A GLACIER is a great crystal (twice as great, awakened).
            if (Signature == ElementalSignature.Glacier)
            {
                float scale = Awakened ? ElementalSignature.AwakenedGlacierScale : ElementalSignature.GlacierScale;
                Projectile.scale = scale;
                Projectile.Resize((int)(14 * scale), (int)(14 * scale));
            }

            // A RICOCHET strikes each foe once and leaps to the next (five times, awakened); the
            // awakened Spark Rod's LEAP once.
            if (Signature == ElementalSignature.Ricochet || Signature == ElementalSignature.Leap)
            {
                AddPierce(Signature == ElementalSignature.Leap ? ElementalSignature.LeapLeaps
                    : Awakened ? ElementalSignature.AwakenedRicochetLeaps : ElementalSignature.RicochetLeaps);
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
            Color color = ElementalistPlayer.ElementColor(Element);
            return Awakened ? Color.Lerp(color, Color.White, 0.25f) : color;
        }

        // SQUALL: the gust hurls what it pierces (twice as far, awakened).
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Signature == ElementalSignature.Squall)
            {
                modifiers.Knockback *= Awakened ? ElementalSignature.AwakenedSquallKnockback : ElementalSignature.SquallKnockback;
            }
        }

        // Base element effect -- applies to any caster (works pre-Hardmode), and every one of
        // them REAL. Until 2026-09-24 Ice's slow was vanilla's Chilled and Lightning's was
        // Electrified -- PLAYER debuffs, which an NPC does not have: they did nothing -- and
        // Earth was a puff of dust. (The Link and the mastery come from casting, for every magic
        // weapon: ElementalistPlayer.OnConsumeMana.) Then the staff's signature, awakened or not.
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            bool owner = Projectile.owner == Main.myPlayer;

            switch (Element)
            {
                case ElementalAttunement.Fire: // HELLFIRE: Hellfire (awakened, it spreads)
                    if (Signature == ElementalSignature.Hellfire)
                    {
                        target.AddBuff(BuffID.OnFire3, ElementalSignature.HellfireTicks);

                        if (Awakened && owner)
                        {
                            SpreadHellfire(target);
                        }
                    }
                    else
                    {
                        target.AddBuff(BuffID.OnFire, 240);
                    }
                    break;

                case ElementalAttunement.Water: // the soak, frostburn and the chill (a real slow)
                    target.AddBuff(BuffID.Wet, ElementalAttunement.SoakTicks);
                    target.AddBuff(BuffID.Frostburn, 120);
                    ElementalStatusGlobalNPC.Chill(target, deep: false, ElementalAttunement.ChillTicks);
                    break;

                case ElementalAttunement.Wind: // pure pierce, no debuff
                    break;

                case ElementalAttunement.Earth: // a rock burst -- AFTERSHOCK: twice as wide, for half the hit
                    for (int i = 0; i < 14; i++)
                    {
                        Dust.NewDust(target.position, target.width, target.height, DustID.Dirt);
                    }

                    if (owner)
                    {
                        RockBurst(target, damageDone, Signature == ElementalSignature.Aftershock, Awakened);
                    }
                    break;
            }

            if (!owner)
            {
                return;
            }

            switch (Signature)
            {
                case ElementalSignature.Phoenix:
                    FlameBurst(target, damageDone, Awakened);
                    break;

                case ElementalSignature.Glacier:
                    if (Awakened || Main.rand.NextBool(ElementalSignature.GlacierFreezeOneIn))
                    {
                        ElementalStatusGlobalNPC.Freeze(target, ElementalSignature.GlacierFreezeTicks);
                    }
                    break;

                case ElementalSignature.Ricochet:
                case ElementalSignature.Leap:
                    Leap(target);
                    break;

                case ElementalSignature.Icicles:
                    Icicles(target, damageDone);
                    break;
            }
        }

        // Everything a burst can reach: hostile, hittable, not a critter, not the foe it came from.
        private static bool Burstable(NPC npc, NPC source)
        {
            return !npc.friendly && !npc.dontTakeDamage && !npc.CountsAsACritter && npc.whoAmI != source.whoAmI;
        }

        private static void RockBurst(NPC source, int damageDone, bool aftershock, bool awakened)
        {
            float radius = !aftershock ? ElementalSignature.RockRadius
                : awakened ? ElementalSignature.AwakenedAftershockRadius : ElementalSignature.AftershockRadius;
            float share = !aftershock ? ElementalSignature.RockShare
                : awakened ? ElementalSignature.AwakenedAftershockShare : ElementalSignature.AftershockShare;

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
                    d.scale = awakened ? 1.6f : 1.3f;
                }
            }

            SoundEngine.PlaySound(SoundID.Item14 with { Volume = awakened ? 0.7f : 0.5f, Pitch = -0.4f }, source.Center);
        }

        // PHOENIX: the bolt bursts into flame where it lands -- a third of the hit to every foe
        // around it (two thirds, twice as wide, awakened), and they burn.
        private static void FlameBurst(NPC source, int damageDone, bool awakened)
        {
            float radius = awakened ? ElementalSignature.AwakenedPhoenixRadius : ElementalSignature.PhoenixRadius;
            int share = System.Math.Max(1, (int)(damageDone * (awakened ? ElementalSignature.AwakenedPhoenixShare : ElementalSignature.PhoenixShare)));

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (Burstable(npc, source) && Vector2.Distance(source.Center, npc.Center) <= radius)
                {
                    npc.SimpleStrikeNPC(share, 0, false, 0f, DamageClass.Magic);
                    npc.AddBuff(BuffID.OnFire, 180);
                }
            }

            Color fire = ElementalAttunement.ColorOf(ElementalAttunement.Fire);
            ParticleBursts.Ring(source.Center, fire, 8f, radius, 18, 2);
            ParticleBursts.Sparks(source.Center, fire, awakened ? 22 : 14, 7f, 20);
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.5f, Pitch = 0.2f }, source.Center);
        }

        // MAGMA TOME, awakened: its Hellfire spreads to every foe within five tiles.
        private static void SpreadHellfire(NPC source)
        {
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (Burstable(npc, source) && Vector2.Distance(source.Center, npc.Center) <= ElementalSignature.AwakenedHellfireRadius)
                {
                    npc.AddBuff(BuffID.OnFire3, ElementalSignature.HellfireTicks);
                }
            }

            ParticleBursts.Ring(source.Center, ElementalAttunement.ColorOf(ElementalAttunement.Fire), 6f, ElementalSignature.AwakenedHellfireRadius, 14, 1);
        }

        // BOREAL STAFF, awakened: the crystal bursts into four icicles that fly out from the foe.
        private void Icicles(NPC from, int damageDone)
        {
            int share = System.Math.Max(1, (int)(damageDone * ElementalSignature.IcicleShare));
            float start = Main.rand.NextFloat(MathHelper.TwoPi);

            for (int i = 0; i < ElementalSignature.IcicleCount; i++)
            {
                Vector2 direction = (start + MathHelper.TwoPi * i / ElementalSignature.IcicleCount).ToRotationVector2();
                Vector2 at = from.Center + direction * (System.Math.Max(from.width, from.height) / 2f + 12f);

                Projectile.NewProjectile(Projectile.GetSource_FromThis(), at, direction * 9f, Type, share, 0f, Projectile.owner,
                    ElementalAttunement.Water, ElementalSignature.None, 0f);
            }

            ParticleBursts.Sparks(from.Center, ElementalAttunement.ColorOf(ElementalAttunement.Water), 10, 5f, 16);
        }

        // RICOCHET (and the awakened LEAP): while it has leaps left, the bolt turns to the nearest
        // foe it has not struck.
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

            ParticleBursts.Sparks(from.Center, ElementalAttunement.ColorOf(Element), 8, 6f, 14);
        }

        private static int ElementDust(int element)
        {
            return element switch
            {
                ElementalAttunement.Fire => DustID.Torch,
                ElementalAttunement.Water => DustID.Ice,
                ElementalAttunement.Wind => DustID.Cloud,
                ElementalAttunement.Earth => DustID.Dirt,
                _ => DustID.Torch
            };
        }
    }
}

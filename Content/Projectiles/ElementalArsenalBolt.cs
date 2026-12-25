using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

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
    // THE LOOK (2026-10-01, the owner: "las armas hazlas unicas"): it was one round dot tinted four
    // ways for sixteen staves. Each signature is drawn its own way now, in full colour -- an ember,
    // a spark, a glob of magma, a firebird, an ice crystal, a glacier, an air blade, a storm orb, a
    // whirlwind, a boulder, a spear of rock -- and the staves of many elements have a look for each
    // of the four (the Apprentice's bolts, the Sage's orbs, the Grimoire's glyphs, the Cataclysm's
    // comets, the Heart's seeds). tools/gen_bolts.ps1 draws them.
    //
    // The base element effect (burn/soak and chill/pierce/burst) applies to ANY caster, so
    // pre-Hardmode these read as normal elemental weapons; the signatures are what each staff does
    // on top. In Hardmode the Elemental Affinity globals (ElementalAffinityGlobalProjectile
    // /Item) overlay the element -- and the infusion -- on top of everything. The shape is set on
    // every client's first tick (ai travels with the bolt; OnSpawn runs only where it was cast);
    // what it leaves behind -- cinders, shards, icicles -- and every strike move on the owner's.
    public class ElementalArsenalBolt : ModProjectile
    {
        private int Element => (int)Projectile.ai[0];
        private int Signature => (int)Projectile.ai[1];
        private bool Awakened => Projectile.ai[2] == 1f;

        // What it does: the Sage's, the Cataclysm's and the Heart's do what their element's staff does.
        private int Behaves => ElementalSignature.Behaviour(Signature, Element);

        // Carom's bounces left; whether this hit is a Flashpoint flare; whether the boulder landed.
        private int bounces;
        private bool flared;
        private bool landed;

        private static Asset<Texture2D>[] looks;

        // =================================================
        // THE LOOK
        // =================================================

        // Each signature's sprite; the staves of many elements have one per element.
        private static string LookName(int signature, int element)
        {
            string e = ElementalAttunement.Names[System.Math.Clamp(element, 0, ElementalAttunement.Count - 1)];

            return signature switch
            {
                ElementalSignature.Hellfire => "Magma",
                ElementalSignature.Phoenix => "Phoenix",
                ElementalSignature.Glacier => "Glacier",
                ElementalSignature.Ricochet => "Storm",
                ElementalSignature.Squall => "Squall",
                ElementalSignature.Aftershock => "Seismic",
                ElementalSignature.Cinders => "Ember",
                ElementalSignature.Flashpoint => "Spark",
                ElementalSignature.Shards => "Boreal",
                ElementalSignature.Carom => "Gale",
                ElementalSignature.Boulder => "Boulder",
                ElementalSignature.Lore => "Sage" + e,
                ElementalSignature.Apprentice => "Apprentice" + e,
                ElementalSignature.Fourfold => "Glyph" + e,
                ElementalSignature.Attuned => "Comet" + e,
                ElementalSignature.Worldheart => "Gaia" + e,
                ElementalSignature.Cinder => "Cinder",
                ElementalSignature.Icicle => "Icicle",
                _ => null,
            };
        }

        private static int LookIndex(int signature, int element) =>
            signature * ElementalAttunement.Count + (ElementalSignature.LooksByElement(signature) ? System.Math.Clamp(element, 0, ElementalAttunement.Count - 1) : 0);

        // How a look flies: pointing its way, spinning, or upright.
        private enum Pose { Point, Spin, Upright }

        private static Pose PoseOf(int signature) => signature switch
        {
            ElementalSignature.Flashpoint or ElementalSignature.Hellfire or ElementalSignature.Ricochet or ElementalSignature.Squall
                or ElementalSignature.Boulder or ElementalSignature.Lore or ElementalSignature.Worldheart => Pose.Spin,
            ElementalSignature.Fourfold or ElementalSignature.Cinder => Pose.Upright,
            _ => Pose.Point,
        };

        private static float SpinOf(int signature) => signature switch
        {
            ElementalSignature.Flashpoint => 0.35f,
            ElementalSignature.Ricochet => 0.25f,
            ElementalSignature.Squall => -0.4f,
            ElementalSignature.Hellfire => 0.08f,
            ElementalSignature.Lore => 0.12f,
            _ => 0.06f,
        };

        // The spinning ones also leave fading copies of themselves over their ribbon (the ribbon, the
        // motes and the death are ElementalBoltLook's, D-065).
        private static bool HasTrail(int signature) =>
            signature is ElementalSignature.Flashpoint or ElementalSignature.Hellfire or ElementalSignature.Ricochet
                or ElementalSignature.Squall or ElementalSignature.Lore or ElementalSignature.Worldheart;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            ProjectileID.Sets.TrailingMode[Type] = 0;

            if (Main.dedServ)
            {
                return;
            }

            looks = new Asset<Texture2D>[ElementalSignature.Count * ElementalAttunement.Count];

            for (int s = 0; s < ElementalSignature.Count; s++)
            {
                for (int e = 0; e < ElementalAttunement.Count; e++)
                {
                    string name = LookName(s, e);

                    if (name == null || (e > 0 && !ElementalSignature.LooksByElement(s)))
                    {
                        continue;
                    }

                    // ElementalArsenalBolt_<look>.png, beside the class.
                    looks[LookIndex(s, e)] = ModContent.Request<Texture2D>(Texture + "_" + name);
                }
            }
        }

        public override void Unload()
        {
            looks = null;
        }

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

            int behaves = Behaves;

            // A boulder and a cinder fall.
            if (behaves == ElementalSignature.Boulder)
            {
                Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + ElementalSignature.BoulderGravity, 16f);
            }
            else if (Signature == ElementalSignature.Cinder)
            {
                Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + ElementalSignature.CinderGravity, 10f);
            }

            // CINDERS: the ember sheds a burning cinder every few ticks of flight (the owner's).
            if (behaves == ElementalSignature.Cinders && Projectile.owner == Main.myPlayer
                && ++Projectile.localAI[1] >= ElementalSignature.CinderEvery)
            {
                Projectile.localAI[1] = 0f;

                int share = System.Math.Max(1, (int)(Projectile.damage * ElementalSignature.CinderShare));
                Vector2 drift = Projectile.velocity * 0.15f + new Vector2(Main.rand.NextFloat(-0.6f, 0.6f), 0.4f);

                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, drift, Type, share, 0f, Projectile.owner,
                    ElementalAttunement.Fire, ElementalSignature.Cinder, 0f);
            }

            switch (PoseOf(Signature))
            {
                case Pose.Point:
                    Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
                    break;

                case Pose.Spin:
                    Projectile.rotation += Signature == ElementalSignature.Boulder ? Projectile.velocity.X * 0.06f : SpinOf(Signature);
                    break;

                case Pose.Upright:
                    Projectile.rotation = 0f;
                    break;
            }

            bool child = Signature == ElementalSignature.Cinder || Signature == ElementalSignature.Icicle;

            // What it sheds as it flies -- awakened, its element too (ElementalBoltLook, D-065).
            ElementalBoltLook.Fly(Projectile, Signature, Element, Awakened);

            Lighting.AddLight(
                Projectile.Center,
                ElementalistPlayer.ElementColor(Element).ToVector3() * (child ? 0.15f : Awakened ? 0.55f : 0.3f));
        }

        // Pierce is ADDED, never set: the Wind affinity's own pierce, given at spawn, stays.
        private void Shape()
        {
            // Wind pierces a little on its own.
            if (Element == ElementalAttunement.Wind)
            {
                AddPierce(1);
            }

            switch (Behaves)
            {
                // A SQUALL pierces five (ten, awakened).
                case ElementalSignature.Squall:
                    AddPierce((Awakened ? ElementalSignature.AwakenedSquallPierce : ElementalSignature.SquallPierce) - 1);
                    break;

                // A GLACIER is a great crystal (twice as great, awakened).
                case ElementalSignature.Glacier:
                    Grow(Awakened ? ElementalSignature.AwakenedGlacierScale : ElementalSignature.GlacierScale, 14);
                    break;

                // A RICOCHET strikes each foe once and leaps to the next (five times, awakened); the
                // awakened FLASHPOINT spark leaps once.
                case ElementalSignature.Ricochet:
                    AddPierce(Awakened ? ElementalSignature.AwakenedRicochetLeaps : ElementalSignature.RicochetLeaps);
                    OncePerFoe();
                    break;

                case ElementalSignature.Flashpoint when Awakened:
                    AddPierce(ElementalSignature.LeapLeaps);
                    OncePerFoe();
                    break;

                // CAROM: the blade bounces off walls and floors.
                case ElementalSignature.Carom:
                    bounces = ElementalSignature.CaromBounces;
                    break;

                // BOULDER: a heavy stone that rolls through three foes (six, twice as big, awakened).
                case ElementalSignature.Boulder:
                    Grow(Awakened ? ElementalSignature.AwakenedBoulderScale : 1f, 18);
                    AddPierce((Awakened ? ElementalSignature.AwakenedBoulderFoes : ElementalSignature.BoulderFoes) - 1);
                    OncePerFoe();
                    Projectile.timeLeft = ElementalSignature.BoulderTicks;
                    break;

                case ElementalSignature.Cinder:
                    Projectile.Resize(8, 8);
                    Projectile.timeLeft = ElementalSignature.CinderTicks;
                    break;

                case ElementalSignature.Icicle:
                    Projectile.Resize(8, 8);
                    Projectile.timeLeft = ElementalSignature.IcicleTicks;
                    break;
            }
        }

        private void AddPierce(int more)
        {
            if (Projectile.penetrate > 0)
            {
                Projectile.penetrate += more;
            }
        }

        // Grows on top of whatever the infusion grew (it multiplies, never sets).
        private void Grow(float scale, int size)
        {
            Projectile.scale *= scale;
            Projectile.Resize((int)(size * scale), (int)(size * scale));
        }

        private void OncePerFoe()
        {
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            switch (Behaves)
            {
                // CAROM: off the wall, off the floor.
                case ElementalSignature.Carom when bounces > 0:
                    bounces--;

                    if (Projectile.velocity.X != oldVelocity.X)
                    {
                        Projectile.velocity.X = -oldVelocity.X;
                    }

                    if (Projectile.velocity.Y != oldVelocity.Y)
                    {
                        Projectile.velocity.Y = -oldVelocity.Y;
                    }

                    ParticleBursts.Motes(Projectile.Center, ElementalAttunement.ColorOf(ElementalAttunement.Wind), 6, 10f, 18);
                    SoundEngine.PlaySound(SoundID.Item10 with { Volume = 0.4f, Pitch = 0.5f }, Projectile.Center);
                    return false;

                case ElementalSignature.Boulder:
                    return Roll(oldVelocity);
            }

            return true;
        }

        // BOULDER: it lands with a thud and rolls on; a wall stops it, and so does its own slowing.
        private bool Roll(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X && System.Math.Abs(oldVelocity.X) > 1f)
            {
                return true;
            }

            if (Projectile.velocity.Y != oldVelocity.Y)
            {
                if (oldVelocity.Y > 0f)
                {
                    if (!landed)
                    {
                        landed = true;
                        ParticleBursts.Puff(Projectile.Bottom, new Color(120, 110, 120), 6, 30);
                        SoundEngine.PlaySound(SoundID.Dig with { Volume = 0.6f, Pitch = -0.3f }, Projectile.Center);

                        if (Projectile.owner == Main.myPlayer)
                        {
                            Projectile.netUpdate = true;
                        }
                    }

                    Projectile.velocity.Y = oldVelocity.Y > 3f ? -oldVelocity.Y * 0.3f : 0f;
                    Projectile.velocity.X = oldVelocity.X * 0.97f;

                    if (System.Math.Abs(Projectile.velocity.X) < 1f)
                    {
                        return true;
                    }
                }
                else
                {
                    Projectile.velocity.Y = 0f;
                }
            }

            return false;
        }

        public override Color? GetAlpha(Color lightColor)
        {
            Color color = ElementalistPlayer.ElementColor(Element);
            return Awakened ? Color.Lerp(color, Color.White, 0.25f) : color;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            switch (Behaves)
            {
                // SQUALL: the gust hurls what it pierces (twice as far, awakened).
                case ElementalSignature.Squall:
                    modifiers.Knockback *= Awakened ? ElementalSignature.AwakenedSquallKnockback : ElementalSignature.SquallKnockback;
                    break;

                case ElementalSignature.Boulder:
                    modifiers.Knockback *= ElementalSignature.BoulderKnockback;
                    break;

                // FLASHPOINT: every third spark that strikes -- any foe, the caster's count -- flares.
                case ElementalSignature.Flashpoint:
                    var caster = Main.player[Projectile.owner].GetModPlayer<ElementalistPlayer>();

                    if (++caster.FlashpointHits >= ElementalSignature.FlashpointEvery)
                    {
                        caster.FlashpointHits = 0;
                        modifiers.SourceDamage *= 1f + ElementalSignature.FlashpointBonus;
                        flared = true;
                    }
                    break;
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
            int behaves = Behaves;

            switch (Element)
            {
                case ElementalAttunement.Fire: // HELLFIRE: Hellfire (awakened, it spreads)
                    if (behaves == ElementalSignature.Hellfire)
                    {
                        target.AddBuff(BuffID.OnFire3, ElementalSignature.HellfireTicks);

                        if (Awakened && owner)
                        {
                            SpreadHellfire(target);
                        }
                    }
                    else
                    {
                        Touch(target, damageDone, Element, owner);
                    }
                    break;

                case ElementalAttunement.Earth when behaves == ElementalSignature.Aftershock: // twice as wide, for half the hit
                    if (owner)
                    {
                        RockBurst(target, damageDone, behaves == ElementalSignature.Aftershock, Awakened);
                    }
                    break;

                default:
                    Touch(target, damageDone, Element, owner);
                    break;
            }

            if (!owner)
            {
                return;
            }

            switch (behaves)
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
                    Leap(target);
                    break;

                case ElementalSignature.Flashpoint:
                    if (flared)
                    {
                        flared = false;
                        Flare(target);
                    }

                    if (Awakened)
                    {
                        Leap(target);
                    }
                    break;

                case ElementalSignature.Shards:
                    Shatter(Projectile, target, damageDone, Awakened);
                    break;

                // APPRENTICE: the promotion staff's strikes fill the Link (never while infused).
                case ElementalSignature.Apprentice:
                    var ele = Main.player[Projectile.owner].GetModPlayer<ElementalistPlayer>();

                    if (!ele.Infused)
                    {
                        ele.GainLink(ElementalSignature.ApprenticeLink);
                    }
                    break;
            }
        }

        // What an element does to whoever it strikes, for anyone: the bolt's, and every other spell of the
        // arsenal's (Mage.StaffSpell).
        public static void Touch(NPC target, int damageDone, int element, bool owner)
        {
            switch (element)
            {
                case ElementalAttunement.Fire:
                    target.AddBuff(BuffID.OnFire, 240);
                    break;

                case ElementalAttunement.Water: // the soak, frostburn and the chill (a real slow)
                    target.AddBuff(BuffID.Wet, ElementalAttunement.SoakTicks);
                    target.AddBuff(BuffID.Frostburn, 120);
                    ElementalStatusGlobalNPC.Chill(target, deep: false, ElementalAttunement.ChillTicks);
                    break;

                case ElementalAttunement.Wind: // pure pierce, no debuff
                    break;

                case ElementalAttunement.Earth: // a rock burst
                    for (int i = 0; i < 14; i++)
                    {
                        Dust.NewDust(target.position, target.width, target.height, DustID.Dirt);
                    }

                    if (owner)
                    {
                        RockBurst(target, damageDone, aftershock: false, awakened: false);
                    }
                    break;
            }
        }

        // Everything a burst can reach: hostile, hittable, not a critter, not the foe it came from.
        private static bool Burstable(NPC npc, NPC source)
        {
            return !npc.friendly && !npc.dontTakeDamage && !npc.CountsAsACritter && npc.whoAmI != source.whoAmI;
        }

        // The foes a burst reaches, nearest first, at most `count` of them: it struck EVERY foe in
        // reach until 2026-10-01 -- in a pack, or on a worm's segments, several times the staff.
        private static List<NPC> Nearest(NPC source, float radius, int count)
        {
            var near = new List<NPC>();

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (Burstable(npc, source) && Vector2.Distance(source.Center, npc.Center) <= radius)
                {
                    near.Add(npc);
                }
            }

            near.Sort((a, b) =>
                Vector2.DistanceSquared(source.Center, a.Center).CompareTo(Vector2.DistanceSquared(source.Center, b.Center)));

            if (near.Count > count)
            {
                near.RemoveRange(count, near.Count - count);
            }

            return near;
        }

        private static void RockBurst(NPC source, int damageDone, bool aftershock, bool awakened)
        {
            float radius = !aftershock ? ElementalSignature.RockRadius
                : awakened ? ElementalSignature.AwakenedAftershockRadius : ElementalSignature.AftershockRadius;
            float share = !aftershock ? ElementalSignature.RockShare
                : awakened ? ElementalSignature.AwakenedAftershockShare : ElementalSignature.AftershockShare;
            int count = !aftershock ? ElementalSignature.RockTargets
                : awakened ? ElementalSignature.AwakenedAftershockTargets : ElementalSignature.AftershockTargets;

            foreach (NPC npc in Nearest(source, radius, count))
            {
                npc.SimpleStrikeNPC(System.Math.Max(1, (int)(damageDone * share)), 0, false, 0f, DamageClass.Magic);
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

        // PHOENIX: the bolt bursts into flame where it lands -- a third of the hit to the five foes
        // nearest (two thirds, twice as wide, eight foes, awakened), and they burn.
        private static void FlameBurst(NPC source, int damageDone, bool awakened)
        {
            float radius = awakened ? ElementalSignature.AwakenedPhoenixRadius : ElementalSignature.PhoenixRadius;
            int share = System.Math.Max(1, (int)(damageDone * (awakened ? ElementalSignature.AwakenedPhoenixShare : ElementalSignature.PhoenixShare)));
            int count = awakened ? ElementalSignature.AwakenedPhoenixTargets : ElementalSignature.PhoenixTargets;

            foreach (NPC npc in Nearest(source, radius, count))
            {
                npc.SimpleStrikeNPC(share, 0, false, 0f, DamageClass.Magic);
                npc.AddBuff(BuffID.OnFire, 180);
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

        // FLASHPOINT: the spark flares on the foe.
        private static void Flare(NPC at)
        {
            Color fire = ElementalAttunement.ColorOf(ElementalAttunement.Fire);
            ParticleBursts.Flash(at.Center, Color.Lerp(fire, Color.White, 0.4f), 1, 4, 12);
            ParticleBursts.Sparks(at.Center, fire, 12, 6f, 16);
            SoundEngine.PlaySound(SoundID.Item74 with { Volume = 0.45f, Pitch = 0.5f }, at.Center);
        }

        // SHARDS: the crystal breaks into two shards that fly on either side of its way (awakened,
        // four icicles all around) -- never at the foe it broke on.
        public static void Shatter(Projectile crystal, NPC from, int damageDone, bool awakened)
        {
            int count = awakened ? ElementalSignature.IcicleCount : ElementalSignature.ShardCount;
            int share = System.Math.Max(1, (int)(damageDone * (awakened ? ElementalSignature.IcicleShare : ElementalSignature.ShardShare)));
            float speed = System.Math.Max(crystal.velocity.Length(), 8f) * 0.9f;
            float heading = crystal.velocity.ToRotation();
            float start = Main.rand.NextFloat(MathHelper.TwoPi);

            for (int i = 0; i < count; i++)
            {
                float angle = awakened ? start + MathHelper.TwoPi * i / count : heading + (i == 0 ? -0.35f : 0.35f);
                Vector2 direction = angle.ToRotationVector2();
                Vector2 at = from.Center + direction * (System.Math.Max(from.width, from.height) / 2f + 10f);

                int shard = Projectile.NewProjectile(crystal.GetSource_FromThis(), at, direction * speed, ModContent.ProjectileType<ElementalArsenalBolt>(), share, 0f, crystal.owner,
                    ElementalAttunement.Water, ElementalSignature.Icicle, 0f);

                if (shard >= 0 && shard < Main.maxProjectiles)
                {
                    Main.projectile[shard].usesLocalNPCImmunity = true;
                    Main.projectile[shard].localNPCImmunity[from.whoAmI] = -1;
                }
            }

            ParticleBursts.Sparks(from.Center, ElementalAttunement.ColorOf(ElementalAttunement.Water), awakened ? 10 : 6, 5f, 16);
        }

        // RICOCHET (and the awakened FLASHPOINT): while it has leaps left, the bolt turns to the
        // nearest foe it has not struck.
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

        // Each signature drawn its own way, in full colour; awakened, a halo of its element behind
        // it. A bolt with no signature is the old tinted dot.
        public override bool PreDraw(ref Color lightColor)
        {
            // Each missile's own ribbon, under its sprite (ElementalBoltLook, D-065).
            ElementalBoltLook.Paint(Projectile, Signature, Element, Awakened);

            int look = Signature >= 0 && Signature < ElementalSignature.Count ? LookIndex(Signature, Element) : -1;
            Texture2D texture = looks != null && look >= 0 ? looks[look]?.Value : null;

            if (texture == null)
            {
                return true;
            }

            Vector2 origin = texture.Size() / 2f;
            float scale = Projectile.scale;
            Color color = Color.White * Projectile.Opacity;

            // A glyph bobs; a cinder flickers.
            if (Signature == ElementalSignature.Fourfold || Signature == ElementalSignature.Cinder)
            {
                scale *= 1f + (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 9f + Projectile.whoAmI) * 0.08f;
            }

            if (HasTrail(Signature))
            {
                for (int k = Projectile.oldPos.Length - 1; k > 0; k--)
                {
                    if (Projectile.oldPos[k] == Vector2.Zero)
                    {
                        continue;
                    }

                    float fade = 1f - k / (float)Projectile.oldPos.Length;
                    Vector2 trail = Projectile.oldPos[k] + Projectile.Size / 2f - Main.screenPosition;
                    Main.EntitySpriteDraw(texture, trail, null, color * (0.3f * fade), Projectile.rotation, origin, scale * (0.6f + 0.4f * fade), SpriteEffects.None);
                }
            }

            if (Awakened)
            {
                Color halo = ElementalistPlayer.ElementColor(Element) * 0.45f * Projectile.Opacity;
                halo.A = 0;
                Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, halo, Projectile.rotation, origin, scale * 1.35f, SpriteEffects.None);
            }

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, color, Projectile.rotation, origin, scale, SpriteEffects.None);

            return false;
        }

        // Every missile ends its own way (on every client: a bolt's death travels with it). It had
        // no death of its own until 2026-12-13: ElementalBoltLook, D-065.
        public override void OnKill(int timeLeft)
        {
            ElementalBoltLook.Burst(Projectile, Signature, Element, Awakened);
        }
    }
}

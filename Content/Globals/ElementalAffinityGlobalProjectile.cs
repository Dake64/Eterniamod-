using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Globals
{
    // The Elementalist's element in action: it modifies practically EVERY magic weapon the
    // promoted Elementalist casts. This global applies the element's on-hit behaviour (burn /
    // soak and chill / rock burst) and projectile tweaks (wind pierce) to any Magic-class
    // projectile they fire -- and THE INFUSION on top (2026-10-01): while it runs, every missile
    // cast is marked with it where it is cast and grows, speeds, pierces, seeks, hits harder and
    // explodes, freezes, heals or shatters by the infusion's element (ElementalAttunement). The
    // mark travels with the missile to every client (Send/ReceiveExtraAI), so its look does too;
    // its hits are the owner's. Stat effects live in ElementalistPlayer; projectile speed in the
    // global item.
    public class ElementalAffinityGlobalProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;

        // The infusion this missile carries: its element plus one (0: none), whether AVATAR
        // doubles its effect, and how much harder it hits.
        public int Infusion;
        public bool InfusionAvatar;
        public float InfusionPower;

        private bool shaped;

        public bool Infused => Infusion > 0;

        public int InfusedElement => Infusion - 1;

        private int Effect => InfusionAvatar ? ElementalAttunement.AvatarEffect : 1;

        private static bool IsElementalMagic(Projectile projectile, out ElementalistPlayer ele)
        {
            ele = null;

            if (projectile.owner < 0 || projectile.owner >= Main.maxPlayers)
            {
                return false;
            }

            Player owner = Main.player[projectile.owner];

            if (owner == null || !owner.active)
            {
                return false;
            }

            ele = owner.GetModPlayer<ElementalistPlayer>();

            return ele.IsActiveElementalist() &&
                projectile.DamageType.CountsAsClass(DamageClass.Magic);
        }

        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (!IsElementalMagic(projectile, out ElementalistPlayer ele))
            {
                return;
            }

            // Wind: extra pierce (only for projectiles that already pierce a finite amount, so it
            // does not turn single-hit spells into infinite piercers). Gale Force deepens it.
            if (ele.Element == ElementalAttunement.Wind && projectile.penetrate > 0)
            {
                projectile.penetrate += ele.HasElementNode("Gale Force") ? 2 : 1;
            }

            // THE INFUSION: every missile that hurts, cast while it runs, is the infusion's.
            if (ele.Infused && projectile.friendly && projectile.damage > 0)
            {
                Infusion = ele.InfusedElement + 1;
                InfusionAvatar = ele.InfusedAvatar;
                InfusionPower = ele.InfusionPowerNow;
                Shape(projectile, ele);
            }
        }

        // What the infusion does to a missile's body, where it is cast: the Inferno and the
        // Earthquake grow it, the Tidal Wave grows it and lets it pierce, the Cyclone speeds it
        // and lets it pierce. (Seeking is the Cyclone's flight, in PostAI.)
        private void Shape(Projectile projectile, ElementalistPlayer ele)
        {
            shaped = true;

            switch (InfusedElement)
            {
                case ElementalAttunement.Fire:
                    projectile.scale *= ElementalAttunement.InfernoScale;
                    break;

                case ElementalAttunement.Water:
                    projectile.scale *= ElementalAttunement.TideScale;
                    if (projectile.penetrate > 0)
                    {
                        projectile.penetrate += ElementalAttunement.TidePierce * Effect;
                    }
                    break;

                case ElementalAttunement.Wind:
                    projectile.velocity *= ElementalAttunement.CycloneVelocity;
                    if (projectile.penetrate > 0)
                    {
                        projectile.penetrate += ElementalAttunement.CyclonePierce * Effect;
                    }
                    break;

                case ElementalAttunement.Earth:
                    projectile.scale *= ElementalAttunement.QuakeScale;
                    break;
            }
        }

        // The infusion's mark, to every client: the look travels with the missile.
        public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write((byte)Infusion);

            if (Infusion > 0)
            {
                bitWriter.WriteBit(InfusionAvatar);
                binaryWriter.Write(InfusionPower);
            }
        }

        public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader)
        {
            Infusion = binaryReader.ReadByte();

            if (Infusion > 0)
            {
                InfusionAvatar = bitReader.ReadBit();
                InfusionPower = binaryReader.ReadSingle();
            }
        }

        // The infused missile's flight, on every client: its trail and its light -- and the
        // Cyclone's seeking, the owner's.
        public override void PostAI(Projectile projectile)
        {
            if (!Infused)
            {
                return;
            }

            // A copy that arrived by the net never ran Shape: its size is the look, set once.
            if (!shaped)
            {
                shaped = true;

                if (InfusedElement == ElementalAttunement.Fire) projectile.scale *= ElementalAttunement.InfernoScale;
                else if (InfusedElement == ElementalAttunement.Water) projectile.scale *= ElementalAttunement.TideScale;
                else if (InfusedElement == ElementalAttunement.Earth) projectile.scale *= ElementalAttunement.QuakeScale;
            }

            Color color = ElementalAttunement.ColorOf(InfusedElement);
            Lighting.AddLight(projectile.Center, color.ToVector3() * (InfusionAvatar ? 0.7f : 0.5f));

            if (!Main.dedServ && Main.rand.NextBool(InfusionAvatar ? 1 : 2))
            {
                Dust d = Dust.NewDustDirect(projectile.position, projectile.width, projectile.height, ElementalistPlayer.ElementDust(InfusedElement));
                d.noGravity = true;
                d.velocity = -projectile.velocity * 0.2f + Main.rand.NextVector2Circular(0.6f, 0.6f);
                d.scale = (InfusionAvatar ? 1.5f : 1.2f) * System.Math.Max(1f, projectile.scale);
            }

            if (InfusedElement == ElementalAttunement.Wind && projectile.owner == Main.myPlayer)
            {
                Seek(projectile);
            }
        }

        // The CYCLONE: the missile turns toward the nearest foe it can chase -- never a missile the
        // cursor steers, a held one, or one that stands still.
        private static void Seek(Projectile projectile)
        {
            if (!projectile.friendly || projectile.damage <= 0 || projectile.aiStyle == ProjAIStyleID.MagicMissile || projectile.aiStyle == ProjAIStyleID.HeldProjectile
                || projectile.velocity.LengthSquared() < 1f || projectile.ModProjectile is StaffSpell { Steered: true })
            {
                return;
            }

            Player owner = Main.player[projectile.owner];
            float range = owner.GetModPlayer<ElementalistPlayer>().HasElementNode("Tempest Winds")
                ? ElementalAttunement.TempestWindsSeekRange
                : ElementalAttunement.CycloneSeekRange;

            NPC target = null;
            float best = range;

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.CanBeChasedBy(projectile))
                {
                    continue;
                }

                float distance = Vector2.Distance(projectile.Center, npc.Center);

                if (distance < best)
                {
                    best = distance;
                    target = npc;
                }
            }

            if (target == null)
            {
                return;
            }

            float speed = projectile.velocity.Length();
            Vector2 wanted = Vector2.Normalize(target.Center - projectile.Center) * speed;
            projectile.velocity = Vector2.Lerp(projectile.velocity, wanted, ElementalAttunement.CycloneSeekTurn);

            if (projectile.timeLeft % 15 == 0)
            {
                projectile.netUpdate = true;
            }
        }

        public override void ModifyHitNPC(
            Projectile projectile,
            NPC target,
            ref NPC.HitModifiers modifiers)
        {
            if (!IsElementalMagic(projectile, out ElementalistPlayer ele))
            {
                return;
            }

            // Fire: extra damage against burning enemies. Pyromancer sharpens it.
            if (ele.Element == ElementalAttunement.Fire && Burning(target))
            {
                modifiers.SourceDamage *= ele.HasElementNode("Pyromancer")
                    ? ElementalAttunement.PyromancerVsBurning
                    : ElementalAttunement.FireVsBurning;
            }

            // THE INFUSION: the missile hits harder by its share; the Earthquake's stone hurls back.
            if (Infused)
            {
                modifiers.SourceDamage *= 1f + InfusionPower;

                if (InfusedElement == ElementalAttunement.Earth)
                {
                    modifiers.Knockback *= ElementalAttunement.QuakeKnockback;
                }
            }
        }

        public override void OnHitNPC(
            Projectile projectile,
            NPC target,
            NPC.HitInfo hit,
            int damageDone)
        {
            if (!IsElementalMagic(projectile, out ElementalistPlayer ele))
            {
                return;
            }

            bool owner = projectile.owner == Main.myPlayer;

            switch (ele.Element)
            {
                case ElementalAttunement.Fire:
                    // A foe that dies burning spreads its fire (Wildfire) -- read before this hit
                    // sets the burn.
                    bool diedBurning = target.life <= 0 && Burning(target);

                    target.AddBuff(BuffID.OnFire, ele.HasElementNode("Ember Fury")
                        ? ElementalAttunement.EmberFuryBurnTicks
                        : ElementalAttunement.FireBurnTicks);

                    if (owner && diedBurning && ele.HasElementNode("Wildfire"))
                    {
                        Wildfire(target);
                    }
                    break;

                case ElementalAttunement.Water:
                    // The soak, the cold of the deep and the chill (deeper with Undertow), and a
                    // chance to freeze (Frozen Tide freezes far more often). Until 2026-09-24 Ice's
                    // chill and freeze were vanilla's Chilled and Frozen -- PLAYER debuffs an NPC does
                    // not have: they did nothing.
                    target.AddBuff(BuffID.Wet, ElementalAttunement.SoakTicks);
                    target.AddBuff(BuffID.Frostburn, 180);
                    ElementalStatusGlobalNPC.Chill(target, deep: ele.HasElementNode("Undertow"), ElementalAttunement.ChillTicks);

                    int oneIn = ele.HasElementNode("Frozen Tide") ? ElementalAttunement.FrozenTideHitFreezeOneIn : ElementalAttunement.FreezeOneIn;

                    if (Main.rand.NextBool(oneIn))
                    {
                        ElementalStatusGlobalNPC.Freeze(target, ElementalAttunement.FreezeTicks);
                    }
                    break;

                case ElementalAttunement.Earth:
                    // The rock burst: half the hit onto the NEAREST few foes (Tremor / Tectonic
                    // widen it, Mountain Heart reaches more).
                    if (owner)
                    {
                        float radius = ele.HasElementNode("Tectonic") ? ElementalAttunement.TectonicBurstRadius
                            : ele.HasElementNode("Tremor") ? ElementalAttunement.TremorBurstRadius
                            : ElementalAttunement.BurstRadius;

                        int targets = ElementalAttunement.BurstTargets + (ele.HasElementNode("Mountain Heart") ? ElementalAttunement.MountainBurstTargets : 0);

                        EarthBurst(target, damageDone, radius, ElementalAttunement.BurstShare, targets);
                    }
                    break;

                // Wind: its payoff is pierce + speed + cheap casting, no on-hit.
            }

            if (!Infused || !owner)
            {
                return;
            }

            // THE INFUSION's own blow, the owner's.
            switch (InfusedElement)
            {
                case ElementalAttunement.Fire:
                    // INFERNO: the missile explodes -- half the hit (Pyromancer 65%, AVATAR up to all
                    // of it) onto every foe within four tiles -- and the target burns with Hellfire.
                    float blast = System.Math.Min(1f, Effect * (ElementalAttunement.InfernoBlastShare
                        + (ele.HasElementNode("Pyromancer") ? ElementalAttunement.PyromancerBlastShare : 0f)));
                    InfernoBlast(target, damageDone, blast);
                    target.AddBuff(BuffID.OnFire3, ElementalAttunement.InfernoHellfireTicks);
                    break;

                case ElementalAttunement.Water:
                    // TIDAL WAVE: a lesser foe frozen one hit in three (Frozen Tide one in two; AVATAR
                    // twice the odds), and the hit heals you.
                    int tideOneIn = ele.HasElementNode("Frozen Tide") ? ElementalAttunement.FrozenTideFreezeOneIn : ElementalAttunement.TideFreezeOneIn;

                    if (Main.rand.NextFloat() < Effect / (float)tideOneIn)
                    {
                        ElementalStatusGlobalNPC.Freeze(target, ElementalAttunement.TideFreezeTicks);
                    }

                    ele.TryTideHeal();
                    break;

                case ElementalAttunement.Earth:
                    // EARTHQUAKE: the stone breaks their armour and shatters onto the nearest foes
                    // (Tectonic five shards; AVATAR twice as many).
                    target.AddBuff(BuffID.Ichor, ElementalAttunement.QuakeIchorTicks);
                    int shards = Effect * (ele.HasElementNode("Tectonic") ? ElementalAttunement.TectonicShards : ElementalAttunement.QuakeShards);
                    Shatter(target, damageDone, shards);
                    break;

                // CYCLONE: its blow is its flight -- speed, pierce, the seek -- and your haste.
            }
        }

        private static bool Burning(NPC npc)
        {
            return npc.HasBuff(BuffID.OnFire) || npc.HasBuff(BuffID.OnFire3);
        }

        // Everything a burst can reach: hostile, hittable, not a critter, not the foe it came from.
        private static bool Burstable(NPC npc, NPC source)
        {
            return npc.active && !npc.friendly && !npc.dontTakeDamage && !npc.CountsAsACritter && npc.whoAmI != source.whoAmI;
        }

        // The nearest foes to a hit, within reach, nearest first.
        private static List<NPC> Nearest(NPC source, float radius)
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

            return near;
        }

        // The rock burst: a share of the hit onto the nearest few foes within reach. Direct strikes,
        // not projectiles, so it never recurses through OnHitNPC. It struck EVERY foe within reach
        // until 2026-10-01 -- several times any other element in a pack, or on a worm's segments.
        private static void EarthBurst(NPC source, int damageDone, float radius, float shareOfHit, int targets)
        {
            List<NPC> near = Nearest(source, radius);
            int share = System.Math.Max(1, (int)(damageDone * shareOfHit));

            for (int i = 0; i < near.Count && i < targets; i++)
            {
                near[i].SimpleStrikeNPC(share, 0, false, 0f, DamageClass.Magic);
            }

            for (int i = 0; i < 16; i++)
            {
                Dust.NewDust(source.position, source.width, source.height, DustID.Dirt);
            }
        }

        // INFERNO: the infused missile explodes -- its share of the hit onto every foe within four
        // tiles, and they burn.
        private static void InfernoBlast(NPC source, int damageDone, float blast)
        {
            int share = System.Math.Max(1, (int)(damageDone * blast));

            foreach (NPC npc in Nearest(source, ElementalAttunement.InfernoBlastRadius))
            {
                npc.SimpleStrikeNPC(share, 0, false, 0f, DamageClass.Magic);
                npc.AddBuff(BuffID.OnFire, ElementalAttunement.FireBurnTicks);
            }

            Color fire = ElementalAttunement.ColorOf(ElementalAttunement.Fire);
            ParticleBursts.Ring(source.Center, fire, 6f, ElementalAttunement.InfernoBlastRadius, 16, 2);
            ParticleBursts.Sparks(source.Center, fire, 12, 7f, 18);
            Terraria.Audio.SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.4f, Pitch = 0.3f }, source.Center);
        }

        // EARTHQUAKE: the infused stone shatters -- a third of the hit onto each of the nearest foes
        // within five tiles, one shard each.
        private static void Shatter(NPC source, int damageDone, int shards)
        {
            List<NPC> near = Nearest(source, ElementalAttunement.QuakeShardRadius);
            int share = System.Math.Max(1, (int)(damageDone * ElementalAttunement.QuakeShardShare));
            Color earth = ElementalAttunement.ColorOf(ElementalAttunement.Earth);

            for (int i = 0; i < near.Count && i < shards; i++)
            {
                near[i].SimpleStrikeNPC(share, 0, false, 0f, DamageClass.Magic);
                ParticleBursts.Sparks(near[i].Center, earth, 6, 4f, 14);
            }

            ParticleBursts.Puff(source.Center, new Color(120, 90, 60), 8, 30);
        }

        // WILDFIRE: a foe that dies burning sets every foe near it ablaze.
        private static void Wildfire(NPC source)
        {
            foreach (NPC npc in Nearest(source, ElementalAttunement.WildfireRadius))
            {
                npc.AddBuff(BuffID.OnFire, ElementalAttunement.WildfireBurnTicks);
            }

            for (int i = 0; i < 24; i++)
            {
                Dust d = Dust.NewDustDirect(source.position, source.width, source.height, DustID.Torch);
                d.velocity = Main.rand.NextVector2Circular(5f, 5f);
                d.noGravity = true;
                d.scale = 1.4f;
            }
        }
    }
}

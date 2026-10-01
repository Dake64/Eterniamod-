using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Globals
{
    // The Elementalist's element in action: it modifies practically EVERY magic weapon the
    // promoted Elementalist casts. This global applies the element's on-hit behaviour (burn /
    // soak and chill / rock burst) and projectile tweaks (wind pierce) to any Magic-class
    // projectile they fire, and AVATAR's on top. Stat effects (fire damage, wind mana and cast,
    // water regen, earth defense) live in ElementalistPlayer; projectile speed lives in the
    // global item.
    public class ElementalAffinityGlobalProjectile : GlobalProjectile
    {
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
            // does not turn single-hit spells into infinite piercers). Gale Force deepens it, and
            // so does the AVATAR.
            if (ele.Element == ElementalAttunement.Wind && projectile.penetrate > 0)
            {
                projectile.penetrate += (ele.HasElementNode("Gale Force") ? 2 : 1)
                    + (ele.Avatar ? ElementalAttunement.AvatarWindPierce : 0);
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

                    if (owner && ele.Avatar)
                    {
                        target.AddBuff(BuffID.OnFire3, ElementalAttunement.InfernoBurnTicks / 2);
                        FlameBurst(target, damageDone);
                    }

                    if (owner && diedBurning && ele.HasElementNode("Wildfire"))
                    {
                        Wildfire(target);
                    }
                    break;

                case ElementalAttunement.Water:
                    // The soak, the cold of the deep and the chill (deeper with Undertow), and a
                    // chance to freeze (Frozen Tide and the AVATAR freeze far more often). Until
                    // 2026-09-24 Ice's chill and freeze were vanilla's Chilled and Frozen -- PLAYER
                    // debuffs an NPC does not have: they did nothing.
                    target.AddBuff(BuffID.Wet, ElementalAttunement.SoakTicks);
                    target.AddBuff(BuffID.Frostburn, 180);
                    ElementalStatusGlobalNPC.Chill(target, deep: ele.HasElementNode("Undertow"), ElementalAttunement.ChillTicks);

                    int oneIn = ele.Avatar ? ElementalAttunement.AvatarFreezeOneIn
                        : ele.HasElementNode("Frozen Tide") ? ElementalAttunement.FrozenTideFreezeOneIn
                        : ElementalAttunement.FreezeOneIn;

                    if (Main.rand.NextBool(oneIn))
                    {
                        ElementalStatusGlobalNPC.Freeze(target, ElementalAttunement.FreezeTicks);
                    }

                    if (owner)
                    {
                        ele.TryAvatarHeal();
                    }
                    break;

                case ElementalAttunement.Earth:
                    // The rock burst: half the hit onto the NEAREST few foes (Tremor / Tectonic
                    // widen it, Mountain Heart and the AVATAR reach more).
                    if (owner)
                    {
                        float radius = ele.HasElementNode("Tectonic") ? ElementalAttunement.TectonicBurstRadius
                            : ele.HasElementNode("Tremor") ? ElementalAttunement.TremorBurstRadius
                            : ElementalAttunement.BurstRadius;

                        int targets = ele.Avatar ? ElementalAttunement.AvatarBurstTargets
                            : ElementalAttunement.BurstTargets + (ele.HasElementNode("Mountain Heart") ? ElementalAttunement.MountainBurstTargets : 0);

                        EarthBurst(target, damageDone, radius, targets);
                    }
                    break;

                // Wind: its payoff is pierce + speed + cheap casting, no on-hit.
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

        // The rock burst: half the hit onto the nearest few foes within reach. Direct strikes, not
        // projectiles, so it never recurses through OnHitNPC. It struck EVERY foe within reach
        // until 2026-10-01 -- several times any other element in a pack, or on a worm's segments.
        private static void EarthBurst(NPC source, int damageDone, float radius, int targets)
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

            int share = System.Math.Max(1, (int)(damageDone * ElementalAttunement.BurstShare));

            for (int i = 0; i < near.Count && i < targets; i++)
            {
                near[i].SimpleStrikeNPC(share, 0, false, 0f, DamageClass.Magic);
            }

            for (int i = 0; i < 16; i++)
            {
                Dust.NewDust(source.position, source.width, source.height, DustID.Dirt);
            }
        }

        // AVATAR in Fire: the hit bursts into flame -- a third of it onto every foe around -- and
        // they burn.
        private static void FlameBurst(NPC source, int damageDone)
        {
            int share = System.Math.Max(1, (int)(damageDone * ElementalAttunement.AvatarFlameShare));

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (Burstable(npc, source) && Vector2.Distance(source.Center, npc.Center) <= ElementalAttunement.AvatarFlameRadius)
                {
                    npc.SimpleStrikeNPC(share, 0, false, 0f, DamageClass.Magic);
                    npc.AddBuff(BuffID.OnFire, ElementalAttunement.FireBurnTicks);
                }
            }

            for (int i = 0; i < 10; i++)
            {
                Dust d = Dust.NewDustDirect(source.position, source.width, source.height, DustID.Torch);
                d.velocity *= 2f;
                d.noGravity = true;
            }
        }

        // WILDFIRE: a foe that dies burning sets every foe near it ablaze.
        private static void Wildfire(NPC source)
        {
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (Burstable(npc, source) && Vector2.Distance(source.Center, npc.Center) <= ElementalAttunement.WildfireRadius)
                {
                    npc.AddBuff(BuffID.OnFire, ElementalAttunement.WildfireBurnTicks);
                }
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

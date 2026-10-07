using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Globals;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles;
using Eternia.Content.Souls;
using Eternia.Content.Systems;

namespace Eternia.Content.Players
{
    // The GUNSLINGER (2026-10-07, the Gunslinger pass; it was the Gunner, and its saves carry over --
    // ClassPromotionRules.LegacyPromotions). It does not hit harder: it hits WHERE IT MATTERS. Some
    // foes carry WEAK POINTS that only it sees -- a zone and a verb (WeakPointProfiles) -- and a
    // bullet whose line crosses one does the verb (WeakPointGlobalProjectile); the numbers are
    // WeakPointRules', the foe's side WeakPointGlobalNPC's.
    //
    // This runs the Gunslinger's own part:
    //   * THE KEY -- DEAD EYE: the point nearest the cursor is called, and the next shot within two
    //     seconds flies to it and does its verb in full, whatever the gun. The key rests ten
    //     seconds (eight after Plantera, six after the Moon Lord).
    //   * THE SHOT: its blast (a shotgun's pellets share one) and whether it was calm (a pistol shot
    //     after half a second of silence sees a bigger point).
    //   * THE VERB: a hit's family, the gear and the tree make its length and strength; a shotgun's
    //     pellets gather for a few ticks -- three of one blast on one point are POINT BLANK -- and a
    //     hit as a window's ring touches its point (Weak Point III) is a COUNTERSHOT.
    //
    // Until 2026-10-07 it ran on MOMENTUM (+4 a bullet that landed, DEAD EYE by itself at 100):
    // with a fast gun most of a fight was Dead Eye, decided by nothing.
    public class GunslingerPlayer : ModPlayer
    {
        // --- Equipment hooks (reset every frame; the gear, the tree and the tiers re-apply them) --
        //   * AccEffectMult       -- every verb lasts this much longer;
        //   * AccEffectBonusTicks -- ticks on every verb but the freeze;
        //   * AccScarMult         -- a point scars this much (lower heals sooner);
        //   * AccRestCut          -- ticks off Dead Eye's rest;
        //   * AccRadiusMult       -- the points look this much bigger to your bullets;
        //   * AccShatterBonus / AccCrippleBonus / AccExposeBonus -- added to those verbs' strength.
        public float AccEffectMult = 1f;
        public int AccEffectBonusTicks;
        public float AccScarMult = 1f;
        public int AccRestCut;
        public float AccRadiusMult = 1f;
        public float AccShatterBonus;
        public float AccCrippleBonus;
        public float AccExposeBonus;

        public float SpotRadiusMult => AccRadiusMult;

        // --- The shot (decided in CanUseItem, read by the bullets as they spawn) ---
        public int ShotId;
        public bool ShotCalm;
        private int ticksSinceFire = 999;

        // --- DEAD EYE: the called point and the seconds left to take the shot ---
        public int CalledNpc = -1;
        public int CalledSpot = -1;
        public int CalledTimer;

        // --- A shotgun's pellets, gathering on a point for a few ticks ---
        private struct Blast
        {
            public int Npc;
            public int Spot;
            public int ShotId;
            public int Pellets;
            public int Window;
            public int Damage;
            public int Age;
        }

        private readonly List<Blast> blasts = new List<Blast>();

        public override void ResetEffects()
        {
            AccEffectMult = 1f;
            AccEffectBonusTicks = 0;
            AccScarMult = 1f;
            AccRestCut = 0;
            AccRadiusMult = 1f;
            AccShatterBonus = 0f;
            AccCrippleBonus = 0f;
            AccExposeBonus = 0f;
        }

        public override void PostUpdate()
        {
            // Cleared here (late), not in ResetEffects, which runs before the Soul re-activates.
            if (!IsActiveGunslinger())
            {
                CalledNpc = -1;
                CalledTimer = 0;
                blasts.Clear();
                return;
            }

            ticksSinceFire++;

            if (CalledTimer > 0 && --CalledTimer <= 0)
            {
                CalledNpc = -1;
                CalledSpot = -1;
            }

            // The pellets of a blast have landed: the point is done once, with all of them.
            for (int i = blasts.Count - 1; i >= 0; i--)
            {
                Blast blast = blasts[i];
                blast.Age++;

                if (blast.Age < WeakPointRules.PelletGather)
                {
                    blasts[i] = blast;
                    continue;
                }

                blasts.RemoveAt(i);

                if (blast.Npc >= 0 && blast.Npc < Main.maxNPCs && Main.npc[blast.Npc].active)
                {
                    Resolve(Main.npc[blast.Npc], blast.Spot, blast.Window, GunFamily.Shotgun, blast.Pellets, false, blast.Damage);
                }
            }
        }

        // --- THE SHOT ------------------------------------------------------------------------------

        public override bool CanUseItem(Item item)
        {
            if (IsActiveGunslinger() && item.useAmmo == AmmoID.Bullet)
            {
                ShotCalm = ticksSinceFire >= WeakPointRules.CalmTicks;
                ShotId++;
                ticksSinceFire = 0;
            }

            return true;
        }

        // The first bullet after the key takes the call (WeakPointGlobalProjectile, as it spawns).
        public bool TakeCalledShot(out int npc, out int spot)
        {
            npc = CalledNpc;
            spot = CalledSpot;

            if (CalledTimer <= 0 || CalledNpc < 0)
            {
                return false;
            }

            CalledTimer = 0;
            return true;
        }

        // --- THE KEY: DEAD EYE ---------------------------------------------------------------------

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (IsActiveGunslinger() && EterniaKeybinds.SkillKey.JustPressed)
            {
                TryDeadEye();
            }
        }

        private void TryDeadEye()
        {
            var skill = Player.GetModPlayer<SkillPlayer>();

            if (!skill.CanUseSkill())
            {
                Announce($"DEAD EYE {skill.SkillCooldown / 60f:0.0} s", new Color(170, 170, 175));
                return;
            }

            if (!FindCalledPoint(out NPC npc, out int spot))
            {
                Announce("NO WEAK POINT", new Color(170, 170, 175));
                SoundEngine.PlaySound(SoundID.MenuTick, Player.position);
                return;
            }

            CalledNpc = npc.whoAmI;
            CalledSpot = spot;
            CalledTimer = WeakPointRules.CalledArmTicks;
            skill.SetCooldown(WeakPointRules.RestFor(MechanicTier.Current(), AccRestCut));

            Announce("DEAD EYE", new Color(255, 215, 90));
            SoundEngine.PlaySound(SoundID.Unlock with { Volume = 0.6f, Pitch = 0.5f }, Player.Center);
        }

        // The open point nearest the cursor, on a foe in reach.
        private bool FindCalledPoint(out NPC best, out int bestSpot)
        {
            best = null;
            bestSpot = -1;
            float bestDistance = WeakPointRules.CalledPickRadius;
            int tier = MechanicTier.Current();

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (Vector2.Distance(Player.Center, npc.Center) > WeakPointRules.CalledRange)
                {
                    continue;
                }

                WeakSpot[] spots = WeakPointProfiles.For(npc);

                if (spots.Length == 0)
                {
                    continue;
                }

                var state = npc.GetGlobalNPC<WeakPointGlobalNPC>();

                for (int i = 0; i < spots.Length && i < WeakPointRules.MaxSpots; i++)
                {
                    if (!state.Available(npc, i, spots[i], Player.Center, tier, out _))
                    {
                        continue;
                    }

                    float d = Vector2.Distance(Main.MouseWorld, WeakPointProfiles.WorldPosition(npc, spots[i]));

                    if (d < bestDistance)
                    {
                        bestDistance = d;
                        best = npc;
                        bestSpot = i;
                    }
                }
            }

            return best != null;
        }

        // --- THE VERB ------------------------------------------------------------------------------

        // A bullet crossed an open point (WeakPointGlobalProjectile.OnHitNPC, the owner's client).
        public void OnWeakPointHit(NPC target, int spot, int window, GunFamily family, bool called, int shotId, int damage)
        {
            // A shotgun's pellets gather: the blast decides how much of the verb it does.
            if (family == GunFamily.Shotgun && !called)
            {
                for (int i = 0; i < blasts.Count; i++)
                {
                    Blast blast = blasts[i];

                    if (blast.Npc == target.whoAmI && blast.Spot == spot && blast.ShotId == shotId)
                    {
                        blast.Pellets++;
                        blast.Damage = System.Math.Max(blast.Damage, damage);
                        blasts[i] = blast;
                        return;
                    }
                }

                blasts.Add(new Blast { Npc = target.whoAmI, Spot = spot, ShotId = shotId, Pellets = 1, Window = window, Damage = damage });
                return;
            }

            Resolve(target, spot, window, family, 1, called, damage);
        }

        private void Resolve(NPC target, int spot, int window, GunFamily family, int pellets, bool called, int damage)
        {
            WeakSpot[] spots = WeakPointProfiles.For(target);

            if (spot < 0 || spot >= spots.Length)
            {
                return;
            }

            var state = target.GetGlobalNPC<WeakPointGlobalNPC>();

            // Another blast, or another Gunslinger, got there first.
            if (state.Scar[spot] > 0)
            {
                return;
            }

            WeakSpot point = spots[spot];
            int tier = MechanicTier.Current();
            bool boss = WeakPointProfiles.IsBossLike(target);
            float mult = WeakPointRules.FamilyMult(family, pellets, called) * AccEffectMult;
            bool countershot = tier >= WeakPointRules.TierThree && point.Window && WeakPointRules.IsCountershot(window);

            byte flags = 0;

            if (countershot)
            {
                flags |= WeakPointGlobalNPC.FlagCountershot;
            }

            if (family == GunFamily.Shotgun && pellets >= WeakPointRules.PointBlankPellets)
            {
                flags |= WeakPointGlobalNPC.FlagPointBlank;
            }

            int ticks = 1;
            float power = 0f;

            switch (point.Verb)
            {
                case WeakVerb.Shatter:
                    ticks = WeakPointRules.Scale(WeakPointRules.ShatterTicks, mult, AccEffectBonusTicks);
                    power = WeakPointRules.ShatterShare + AccShatterBonus;
                    break;
                case WeakVerb.Interrupt:
                    // The freeze grows with the hit, never with the gear's flat seconds.
                    ticks = WeakPointRules.Scale(WeakPointRules.InterruptFreeze, mult, 0);
                    break;
                case WeakVerb.Cripple:
                    ticks = WeakPointRules.Scale(WeakPointRules.CrippleTicks, mult, AccEffectBonusTicks);
                    power = WeakPointRules.CrippleSlow + AccCrippleBonus;
                    break;
                case WeakVerb.Disarm:
                    ticks = WeakPointRules.Scale(WeakPointRules.DisarmTicks, mult, AccEffectBonusTicks);
                    break;
                case WeakVerb.Expose:
                    ticks = WeakPointRules.Scale(WeakPointRules.ExposeTicks, mult, AccEffectBonusTicks);
                    power = WeakPointRules.ExposeBonus + AccExposeBonus;
                    break;
            }

            int scar = WeakPointRules.ScarFor(AccScarMult);

            state.Apply(target, spot, point.Verb, ticks, power, scar, flags);

            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                WeakPointGlobalNPC.Send(Mod, target, spot, point.Verb, ticks, power, scar, flags, ignoreClient: -1);
            }

            // The bursts are the owner's projectiles: RUPTURE on the neighbours (and its poison), the
            // COUNTERSHOT on the foe and around it.
            if (point.Verb == WeakVerb.Rupture)
            {
                SpawnBurst(WeakPointProfiles.WorldPosition(target, point), (int)(damage * WeakPointRules.RuptureShare), point.Debuff, point.Verb, target.whoAmI);
            }

            if (countershot)
            {
                SpawnBurst(target.Center, (int)(damage * (boss ? WeakPointRules.BossContraShare : WeakPointRules.ContraShare)), 0, point.Verb, -1);
            }
        }

        private void SpawnBurst(Vector2 at, int damage, int debuff, WeakVerb verb, int skipNpc)
        {
            if (damage <= 0)
            {
                return;
            }

            int p = Projectile.NewProjectile(
                Player.GetSource_FromThis(), at, Vector2.Zero, ModContent.ProjectileType<WeakPointBurst>(),
                damage, 0f, Player.whoAmI, WeakPointRules.RuptureRadius, debuff, (float)verb);

            if (p >= 0 && p < Main.maxProjectiles && skipNpc >= 0)
            {
                Main.projectile[p].localAI[1] = skipNpc + 1;
            }
        }

        public override void Kill(double damage, int hitDirection, bool pvp, Terraria.DataStructures.PlayerDeathReason damageSource)
        {
            CalledNpc = -1;
            CalledTimer = 0;
            blasts.Clear();
        }

        // A Gun node owned on the active Soul.
        public bool HasPassive(string node)
        {
            var soul = Player.GetModPlayer<EterniaPlayer>();
            return Player.GetModPlayer<EterniaStatsPlayer>().HasActivePassive(soul.ActiveSoul, node);
        }

        public bool IsActiveGunslinger()
        {
            var soul = Player.GetModPlayer<EterniaPlayer>();

            return soul.HasClassSoulNow &&
                soul.EffectiveSoul == SoulId.Ranger &&
                Player.GetModPlayer<SubclassPlayer>().CurrentSubclass == "Gunslinger";
        }

        private void Announce(string text, Color color)
        {
            CombatText.NewText(Player.Hitbox, color, text, true);
        }
    }
}

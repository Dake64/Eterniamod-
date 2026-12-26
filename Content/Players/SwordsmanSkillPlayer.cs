using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Buffs;
using Eternia.Content.NPCs;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles;

namespace Eternia.Content.Players
{
    // The Swordsman technique: Crimson Execution. Spends Crimson Trail to unleash a burst on
    // nearby bleeding enemies -- the reborn "EXECUTE!" that used to fire automatically at 5
    // bleed stacks. It is the only sink for the resource, gated behind the class Skill key.
    //
    // The Swordsman only exists in hardmode (subclasses resolve off Main.hardMode), so the whole
    // power fantasy is staged across HARDMODE milestones rather than pre-HM -> HM:
    //
    //   1 FINISHER     (Wall of Flesh)  finish only what YOU made bleed.
    //   2 HEMORRHAGE   (Plantera)       the execution draws its own blood: it bleeds the whole
    //                                   zone itself, so you stop marking enemies one by one.
    //                                   Only what ALREADY bled takes the cut; a fresh foe is
    //                                   opened for the next press, never killed by this one.
    //   3 ANNIHILATION (Moon Lord)      anything left under a share of its max life simply dies.
    //
    // Bosses are permanently exempt from the instant kill -- they take the burst like everyone
    // else, but letting one key delete them would erase every boss fight in the mod.
    public class SwordsmanSkillPlayer : ModPlayer
    {
        // 70 of the 100-point gauge. Was 50; the owner's 2026-09-12 playtest: "la barra se carga muy
        // rapido y para gastarla deberia ser el 70 %, no el 50 %". Merciless still takes 10 off,
        // the Hemorrhagic Frenzy keystone still adds 25 (95, clamped to the gauge).
        public const int TechniqueCost = 70;

        // What the execution ACTUALLY costs you, once the deep Bleed nodes have their say.
        // Merciless discounts it; the Hemorrhagic Frenzy keystone buys constant melee power by
        // making the finisher far rarer. Both the skill and the bar read this, so the fire line
        // drawn on the gauge always matches the real cost.
        public int EffectiveCost()
        {
            var swordsman =
                Player.GetModPlayer<SwordsmanPlayer>();

            int cost = TechniqueCost;

            if (swordsman.HasActivePassive("Merciless"))
            {
                cost -= 10;
            }

            if (swordsman.HasKeystone("Hemorrhagic Frenzy"))
            {
                cost += 25;
            }

            return System.Math.Clamp(cost, 10, CrimsonTrailPlayer.MaxCrimsonTrail);
        }

        // 60 ticks = 1 s. Was 90 (1.5 s); the owner asked for 1 s in the 2026-09-12 playtest.
        // The real limiter is the 70 Trail the execution costs, not the timer.
        private const int TechniqueCooldown = 60;

        // --- Equipment hooks (reset every frame; armour re-applies them) --------------------
        // The Swordsman's hardmode armour ladder reaches the TECHNIQUE through these, the way
        // the accessories reach the gauge through AccTrailGainMult:
        //   * AccExecutionDamageMult -- multiplies the burst every struck enemy takes;
        //   * AccExecutionKillRefund -- Trail handed back for every enemy the execution KILLS
        //     (Carnifex's toll). Kills only: a boss never refunds, so the loop only spins in a
        //     crowd, which is the one place the execution is meant to chain.
        public float AccExecutionDamageMult = 1f;
        public int AccExecutionKillRefund;

        public override void ResetEffects()
        {
            AccExecutionDamageMult = 1f;
            AccExecutionKillRefund = 0;
        }

        public const int TierFinisher = 1;
        public const int TierHemorrhage = 2;
        public const int TierAnnihilation = 3;

        // Tuned across several playtests, all upward: 8 tiles was cramped, 12 and 14 still short.
        // The base tier now sits ABOVE the original 16 -- the owner plays this as a crowd tool,
        // not a tight melee finisher. The upper rungs were 28 / 40 (an even ~1.4x step) until the
        // 2026-09-12 playtest asked for 32 / 50: since Hemorrhage only OPENS what it reaches, a
        // wider zone is more targets for the NEXT press, not more damage now; and 50 tiles (800 px)
        // reaches past the top and bottom of a 1080p screen, so Annihilation clears what you see.
        private const float RadiusFinisher = 320f;      // 20 tiles
        private const float RadiusHemorrhage = 512f;    // 32 tiles
        private const float RadiusAnnihilation = 800f;  // 50 tiles

        // Delegates to the shared ladder so the execution, the central Acc* growth in
        // MechanicTierPlayer and the Eternal's advice can never disagree about your progress.
        public static int CurrentTier() => MechanicTier.Current();

        public static float TierRadius(int tier)
        {
            return tier switch
            {
                TierAnnihilation => RadiusAnnihilation,
                TierHemorrhage => RadiusHemorrhage,
                _ => RadiusFinisher,
            };
        }

        // Soul Ascension is the dial on the endgame tier: 25% of max life at Moon Lord, widening
        // to 40% fully ascended. That finally gives Ascension a payoff you can feel.
        private float AnnihilationThreshold()
        {
            int soulTier =
                Player.GetModPlayer<SoulAscensionPlayer>().SoulTier;

            return 0.25f + 0.03f * soulTier;
        }

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (!Player.GetModPlayer<SwordsmanPlayer>().IsActiveSwordsman())
            {
                return;
            }

            if (!EterniaKeybinds.SkillKey.JustPressed)
            {
                return;
            }

            var skillPlayer =
                Player.GetModPlayer<SkillPlayer>();
            var crimson =
                Player.GetModPlayer<CrimsonTrailPlayer>();

            // --- Failed presses: big text + a distinct sound, so you always learn WHY ---

            if (!skillPlayer.CanUseSkill())
            {
                Announce("ON COOLDOWN", new Color(170, 170, 175));
                SoundEngine.PlaySound(SoundID.MenuTick, Player.position);
                return;
            }

            int cost = EffectiveCost();

            if (crimson.CrimsonTrail < cost)
            {
                Announce(
                    $"CRIMSON {crimson.CrimsonTrail}/{cost}",
                    new Color(200, 70, 70));
                SoundEngine.PlaySound(SoundID.MenuClose, Player.position);
                return;
            }

            int tier = CurrentTier();
            float radius = TierRadius(tier);

            // Wide Cut (deep Bleed node): four tiles further at every tier.
            if (Player.GetModPlayer<SwordsmanPlayer>().HasActivePassive("Wide Cut"))
            {
                radius += 64f;
            }

            // Check BEFORE spending, so a mistimed press never burns the Trail for nothing.
            if (CountTargetsInRange(tier, radius) == 0)
            {
                Announce(
                    tier >= TierHemorrhage ? "NOTHING IN RANGE" : "NOTHING BLEEDING",
                    new Color(200, 70, 70));
                SoundEngine.PlaySound(SoundID.MenuClose, Player.position);
                return;
            }

            // --- Commit the execution ---

            crimson.TrySpend(cost);
            skillPlayer.SetCooldown(TechniqueCooldown);

            int annihilated = PerformCrimsonExecution(tier, radius, out int refund);
            SkillRite.Perform(Player, RiteKind.Execution);

            if (annihilated > 0)
            {
                Announce($"ANNIHILATION x{annihilated}", new Color(255, 40, 55));
            }
            else
            {
                Announce("CRIMSON EXECUTION!", new Color(255, 60, 70));
            }

            // The toll goes straight back into the gauge -- not through Add, which would let
            // the Trail-gain multipliers inflate a fixed refund.
            if (refund > 0)
            {
                crimson.Refund(refund);
                Announce($"TOLL +{refund}", new Color(170, 30, 40));
            }

            // The camera punch grows with the tier, so the endgame version lands like a truck.
            Main.instance.CameraModifiers.Add(
                new PunchCameraModifier(
                    Player.Center,
                    new Vector2(0f, 1f),
                    2f + tier * 2f,
                    6f,
                    10 + tier * 4,
                    1000f,
                    "CrimsonExecute"));
        }

        private bool IsValidTarget(NPC npc, float radius)
        {
            return npc.active
                && !npc.friendly
                && npc.life > 0
                && !npc.dontTakeDamage
                && Vector2.Distance(npc.Center, Player.Center) <= radius;
        }

        // A boss never dies to the instant kill. It still eats the burst, but the fight stays a
        // fight -- otherwise one key erases Prototype-01 and every vanilla boss with it.
        private static bool IsBossLike(NPC npc)
        {
            return npc.boss
                || NPCID.Sets.ShouldBeCountedAsBoss[npc.type];
        }

        private int CountTargetsInRange(int tier, float radius)
        {
            int bleedType =
                ModContent.BuffType<BleedDebuff>();

            int count = 0;

            foreach (NPC npc in Main.npc)
            {
                if (!IsValidTarget(npc, radius))
                {
                    continue;
                }

                // From Hemorrhage on the execution bleeds the zone itself, so anything standing
                // in it counts; at Finisher tier you may only finish what already bleeds.
                if (tier < TierHemorrhage && !npc.HasBuff(bleedType))
                {
                    continue;
                }

                count++;
            }

            return count;
        }

        // Returns how many enemies were outright annihilated (endgame tier only), and how much
        // Trail the kills hand back (AccExecutionKillRefund per enemy that died to the burst).
        private int PerformCrimsonExecution(int tier, float radius, out int refund)
        {
            int bleedType =
                ModContent.BuffType<BleedDebuff>();

            int affinity =
                Player.GetModPlayer<EterniaStatsPlayer>().BleedAffinity;

            int executeDamage =
                (int)((50 + affinity * 5) * AccExecutionDamageMult);

            var swordsman =
                Player.GetModPlayer<SwordsmanPlayer>();

            // Arterial Strike (deep Bleed node): the burst itself hits harder.
            if (swordsman.HasActivePassive("Arterial Strike"))
            {
                executeDamage = (int)(executeDamage * 1.3f);
            }

            bool bloodDebt = swordsman.HasActivePassive("Blood Debt");
            bool deathmark = swordsman.HasActivePassive("Deathmark");
            bool killedAny = false;

            float threshold = AnnihilationThreshold();

            var bleed =
                Player.GetModPlayer<WarriorBleedPlayer>();

            SoundEngine.PlaySound(SoundID.Item71, Player.position);

            int annihilated = 0;
            refund = 0;

            foreach (NPC npc in Main.npc)
            {
                if (!IsValidTarget(npc, radius))
                {
                    continue;
                }

                // Read this BEFORE the tier opens anything: only a wound that was already
                // running takes the cut.
                bool wasBleeding = npc.HasBuff(bleedType);

                if (tier >= TierHemorrhage)
                {
                    // Hemorrhage's whole gift is that the execution opens the zone ITSELF. It
                    // used to strike everything it opened in the same press, and the burst
                    // (hundreds of damage with a deep Bleed branch, x2-x2.5 in the armour
                    // ladder) killed foes that had never bled -- the owner read that as
                    // Annihilation leaking down a tier (2026-09-12: "alguien sin sangrado lo
                    // mata y eso deberia hacerlo en aniquilacion, no en hemorragia"). So the
                    // press now OPENS the unbled and CUTS the bleeding; the kill of a fresh foe
                    // belongs to the next press, or to Annihilation's threshold below.
                    bleed.ApplyBleed(npc);
                }
                else if (!wasBleeding)
                {
                    continue;
                }

                int hitDirection =
                    npc.Center.X >= Player.Center.X ? 1 : -1;

                if (wasBleeding)
                {
                    npc.SimpleStrikeNPC(
                        executeDamage,
                        hitDirection,
                        false,
                        3f,
                        DamageClass.Melee);
                }

                // Annihilation does not care whether the wound was old or new: what is left
                // under the threshold dies. That is the tier's promise, and the ONLY way the
                // execution kills something it did not first bleed.
                bool wiped =
                    tier >= TierAnnihilation
                    && npc.active
                    && npc.life > 0
                    && !IsBossLike(npc)
                    && npc.life <= npc.lifeMax * threshold;

                if (wiped)
                {
                    // Route the kill through the normal damage pipeline (rather than zeroing
                    // life) so loot, kill credit and multiplayer sync all behave.
                    npc.SimpleStrikeNPC(
                        npc.life + npc.defense * 2 + 1000,
                        hitDirection,
                        false,
                        0f,
                        DamageClass.Melee);

                    annihilated++;
                }

                // A kill -- by the burst or by the wipe -- pays the toll. A boss never dies to
                // either, so the refund only ever comes from a crowd.
                bool killed = !npc.active || npc.life <= 0;

                if (killed)
                {
                    killedAny = true;
                    refund += AccExecutionKillRefund;
                }

                // Deathmark (deep Bleed node): what survives the cut is marked for five seconds.
                if (deathmark && wasBleeding && !killed)
                {
                    npc.GetGlobalNPC<BleedGlobalNPC>().DeathmarkTimer = 300;
                }

                bool opened = !wasBleeding && !wiped;

                int dustCount = wiped ? 48 : opened ? 14 : 32;

                for (int i = 0; i < dustCount; i++)
                {
                    Dust dust = Dust.NewDustDirect(
                        npc.position,
                        npc.width,
                        npc.height,
                        DustID.Blood,
                        Scale: wiped ? 1.9f : opened ? 1.1f : 1.4f);
                    dust.velocity *= wiped ? 3.2f : opened ? 1.4f : 2.2f;
                    dust.noGravity = i % 3 == 0;
                }

                // Three verbs for three outcomes, so the tier's rule is readable on the target:
                // OPENED (it bleeds now, next press cuts it), EXECUTE! (it bled, it took the
                // cut), ANNIHILATED (it was under the threshold, it is gone).
                CombatText.NewText(
                    npc.Hitbox,
                    wiped ? new Color(255, 30, 40) : opened ? new Color(150, 30, 40) : Color.Red,
                    wiped ? "ANNIHILATED" : opened ? "OPENED" : "EXECUTE!",
                    !opened);
            }

            // Blood Debt (deep Bleed node): a press that kills hands 10 Trail back, once.
            if (bloodDebt && killedAny)
            {
                refund += 10;
            }

            return annihilated;
        }

        // Dramatic = bigger, bolder combat text that flies up over the player -- impossible
        // to miss mid-fight, unlike the tiny default combat text.
        private void Announce(string text, Color color)
        {
            CombatText.NewText(Player.Hitbox, color, text, true);
        }
    }
}

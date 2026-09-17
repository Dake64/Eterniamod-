using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;
using Eternia.Content.Souls;

namespace Eternia.Content.Players
{
    // The Peleador's Combo.
    //
    // ANY WARRIOR using a fist weapon builds Combo, and the Combo passive branch works on it
    // from the first point: damage, attack speed and move speed per point, a bigger cap, a
    // longer window, faster generation, retention on hurt, Frenzy at max. Exactly as the
    // Bleed branch works for any Warrior before the Swordsman exists.
    //
    // It was not always so. Until 2026-09-16 the branch only acted for a PROMOTED Peleador,
    // and pre-hardmode the Combo was "only a counter" -- so the twenty-odd points a Warrior
    // had to sink into the branch to BECOME a Peleador did nothing until the Wall of Flesh
    // (owner: "todas las pasivas ayudan al combo pero no te sirve si es prehardmode").
    //
    // What the promotion adds is what a promotion should add: the Remate (FighterSkillPlayer)
    // and the chain learning to hold (the deepening tiers at Plantera and the Moon Lord).
    //
    // Building a hit grants Combo and refreshes the window; if you stop swinging it decays
    // to 0, and taking a hit halves it unless a passive conserves it.
    public class FighterPlayer : ModPlayer
    {
        public int Combo;

        public int ComboTimer;

        private const int BaseMaxCombo = 20;

        private const int BaseComboDuration = 150; // 2.5s at 60fps

        // --- Accessory hooks (reset every frame; accessories re-apply them) -------------
        public int AccBonusMaxCombo;
        public int AccBonusComboDuration;

        // How much of the Combo SURVIVES a hit (a promoted Peleador loses half by default).
        // Equipment raises it with Math.Max, never adds, so two sources of "the chain holds"
        // do not stack into immunity: the Ironchain set keeps three quarters, the Sure
        // Footing node two thirds, and wearing both keeps three quarters.
        public float AccHurtComboKeep = 0.5f;

        // THE DRAIN. The window does not run down evenly: a missed half-second is forgiven, and
        // past it the chain bleeds out faster every tick -- owner, 2026-09-16: "que si no pegas la
        // barra se baje mas rapido para que sientan un castigo de no pegar". A 2.5 s window is
        // gone in about 1.4 s of not hitting; with Adrenaline Rush in about 1.8 s.
        //
        //   rate (ticks of window per tick) = 1 + max(0, sinceHit - Grace) / Ramp * ComboDrainMult
        //
        // ComboDrainMult is the hook the passive tree will pull later ("en un futuro la velocidad
        // de bajada se mejorara con el arbol"): below 1 the ramp climbs slower. Reset every
        // frame; nothing lowers it yet.
        public const int ComboDrainGraceTicks = 30;
        public const int ComboDrainRampTicks = 24;
        public float ComboDrainMult = 1f;

        // Ticks since the last hit landed, and the fraction of a tick of drain carried over.
        private int ticksSinceHit;
        private float drainCarry;

        // How fast the window is running down right now (1 = evenly), for the HUD.
        public float ComboDrainRate =>
            1f + System.Math.Max(0, ticksSinceHit - ComboDrainGraceTicks) / (float)ComboDrainRampTicks * ComboDrainMult;

        // Counterpunch (deep Combo node): a hit taken primes the next punch, for two seconds.
        private int counterpunchTimer;

        // One-Two (deep Combo node): punches landed in a row on the SAME foe. The third of each
        // three builds one more; switching targets restarts the count.
        private int streakTarget = -1;
        private int streakHits;

        public int EffectiveMaxCombo =>
            BaseMaxCombo +
            (HasActivePassive("Unbroken Chain") ? 10 : 0) +
            AccBonusMaxCombo;

        private int EffectiveComboDuration =>
            BaseComboDuration +
            (HasActivePassive("Adrenaline Rush") ? 90 : 0) +
            (HasActivePassive("Sure Footing") ? 60 : 0) +
            AccBonusComboDuration;

        public bool AtMaxCombo => Combo >= EffectiveMaxCombo;

        // PERFECTED (Moon Lord): holding the peak no longer burns the window at all.
        public bool HoldingPeak =>
            IsActiveFighter() && MechanicTier.Current() >= MechanicTier.Perfected && AtMaxCombo;

        // The window as it stands this frame, for whoever restarts the chain (the Remate).
        public int ComboWindowNow => EffectiveComboDuration;

        // Restart the window as a fresh hit would: full length, the drain back at its grace.
        public void RestartWindow()
        {
            ComboTimer = Combo > 0 ? EffectiveComboDuration : 0;
            ticksSinceHit = 0;
            drainCarry = 0f;
        }

        public override void ResetEffects()
        {
            AccBonusMaxCombo = 0;
            AccBonusComboDuration = 0;
            AccHurtComboKeep = 0.5f;
            ComboDrainMult = 1f;
        }

        public override void PostUpdate()
        {
            // The Combo exists for any Warrior, so it is cleared only when you are no longer a
            // Warrior. Cleared HERE (late), not in
            // ResetEffects, which runs before the Soul re-activates each frame and would wipe the
            // combo the instant it was built.
            if (!IsActiveWarrior())
            {
                Combo = 0;
                ComboTimer = 0;
                return;
            }

            if (counterpunchTimer > 0)
            {
                counterpunchTimer--;
            }

            // Decay if you stop swinging. For a plain Warrior the whole Combo is lost, and that
            // is also the promoted Peleador's starting deal -- but the chain LEARNS to hold:
            //
            //   DEEPENED  (Plantera)  a missed beat only frays the chain in half, instead of
            //                         erasing it. You stop being punished for one bad moment.
            //   PERFECTED (Moon Lord) it frays by a third, and holding the peak no longer burns
            //                         the window at all -- max Combo lasts as long as you keep it.
            if (Combo > 0)
            {
                int tier = IsActiveFighter()
                    ? MechanicTier.Current()
                    : MechanicTier.Awakened;

                if (!HoldingPeak)
                {
                    ticksSinceHit++;

                    // The drain accelerates past the grace; fractions carry over so a rate of
                    // 1.5 really is one and a half ticks of window per tick.
                    drainCarry += ComboDrainRate;

                    int drain = (int)drainCarry;
                    drainCarry -= drain;
                    ComboTimer -= drain;
                }

                if (ComboTimer <= 0)
                {
                    Combo = tier switch
                    {
                        >= MechanicTier.Perfected => Combo * 2 / 3,
                        >= MechanicTier.Deepened => Combo / 2,
                        _ => 0,
                    };

                    ComboTimer = Combo > 0 ? EffectiveComboDuration : 0;
                    ticksSinceHit = 0;
                    drainCarry = 0f;
                }
            }

            // The rest of what the Combo does -- its STATS -- lives in PostUpdateEquips below.
            // Only the visuals of a running chain stay here.
            if (Combo <= 0)
            {
                return;
            }

            if (AtMaxCombo && HasActivePassive("Perpetual Motion"))
            {
                if (Main.rand.NextBool(2))
                {
                    Dust.NewDust(
                        Player.position, Player.width, Player.height,
                        DustID.GoldFlame);
                }

                Lighting.AddLight(Player.Center, 1f, 0.8f, 0.2f);
            }

            // Ambient flow dust once the chain is going.
            if (Combo >= EffectiveMaxCombo / 2 && Main.rand.NextBool(4))
            {
                Dust.NewDust(
                    Player.position, Player.width, Player.height, DustID.Torch);
            }
        }

        // What the Combo DOES, for any Warrior with points in the branch: set HERE, not in
        // PostUpdate. PostUpdate runs after the frame's item use, and ResetEffects wipes every
        // stat before the next one -- so a bonus written there reached the weapon tooltip and
        // never a punch (Flow State, Rope-a-Dope and Frenzy were dead in play until 2026-09-16).
        // PostUpdateEquips runs before the punch is thrown, and the tooltip reads the same stat.
        public override void PostUpdateEquips()
        {
            if (!IsActiveWarrior() || Combo <= 0)
            {
                return;
            }

            // Combo Instinct / Limit Breaker: melee damage per point, as a STAT rather than a
            // multiplier on the punch's hit -- the tree promises "+1% melee damage", and a stat
            // is what the weapon's damage on the tooltip shows climbing with the chain (owner:
            // "no se ve que cambie el dano del arma").
            Player.GetDamage(DamageClass.Melee) += GetComboMultiplier() - 1f;

            if (HasActivePassive("Flow State"))
            {
                Player.GetAttackSpeed(DamageClass.Melee) += Combo * 0.006f;
            }

            if (HasActivePassive("Perfect Rhythm"))
            {
                Player.moveSpeed += Combo * 0.005f;
            }

            // Sure Footing (deep Combo node): the window bleeds out 30% slower when you stop
            // hitting -- the drain hook the readout promised the tree would pull.
            if (HasActivePassive("Sure Footing"))
            {
                ComboDrainMult *= 0.7f;
            }

            // Rope-a-Dope (deep Combo node): with the chain past half you roll with the punches.
            if (Combo >= EffectiveMaxCombo / 2 && HasActivePassive("Rope-a-Dope"))
            {
                Player.endurance += 0.08f;
            }

            // Frenzy: a strong buff WHILE you hold max Combo (keystone).
            if (AtMaxCombo && HasActivePassive("Perpetual Motion"))
            {
                Player.GetDamage(DamageClass.Melee) += 0.15f;
                Player.GetAttackSpeed(DamageClass.Melee) += 0.10f;
                Player.endurance += 0.08f;
            }
        }

        // How much Combo a hit grants: 1, and more from the generation passives.
        public int ComboGainForHit(bool crit, bool pointBlank, NPC target = null)
        {
            int gain = 1;

            if (HasActivePassive("Rapid Blows") && (crit || pointBlank))
            {
                gain += 1;
            }

            // Bare-Knuckle (deep Combo node): up close is where the chain is built.
            if (pointBlank && HasActivePassive("Bare-Knuckle"))
            {
                gain += 1;
            }

            // One-Two (deep Combo node): the third punch in a row on the same foe.
            if (target != null && HasActivePassive("One-Two"))
            {
                if (target.whoAmI != streakTarget)
                {
                    streakTarget = target.whoAmI;
                    streakHits = 0;
                }

                if (++streakHits % 3 == 0)
                {
                    gain += 1;
                }
            }

            // Counterpunch (deep Combo node): the first punch after being hit builds +3. Primed
            // in OnHurt, spent here, so it is one answer per hit taken.
            if (counterpunchTimer > 0 && HasActivePassive("Counterpunch"))
            {
                gain += 3;
                counterpunchTimer = 0;
            }

            // Gate of Breath (every open gate): the chain rebuilds faster inside the gate, so
            // it closes on a full one.
            if (Player.GetModPlayer<FighterSkillPlayer>().GateOpen)
            {
                gain += Progression.FighterGates.BreathExtraCombo;
            }

            return gain;
        }

        public void AddCombo(int amount)
        {
            if (!IsActiveWarrior() || amount <= 0)
            {
                return;
            }

            int max = EffectiveMaxCombo;
            bool wasMax = Combo >= max;

            Combo += amount;

            if (Combo > max)
            {
                Combo = max;
            }

            ComboTimer = EffectiveComboDuration;
            ticksSinceHit = 0;
            drainCarry = 0f;

            // Celebrate first reaching max Combo.
            if (!wasMax && Combo >= max)
            {
                for (int i = 0; i < 30; i++)
                {
                    Dust.NewDust(
                        Player.position, Player.width, Player.height,
                        DustID.GoldFlame);
                }
            }
        }

        // Damage multiplier from Combo, for any Warrior -- and only from unlocked damage passives:
        // the Combo grants nothing on its own.
        public float GetComboMultiplier()
        {
            if (!IsActiveWarrior() || Combo <= 0)
            {
                return 1f;
            }

            float perCombo = 0f;

            if (HasActivePassive("Combo Instinct"))
            {
                perCombo += 0.01f;
            }

            if (HasActivePassive("Limit Breaker"))
            {
                perCombo += 0.01f;
            }

            return 1f + Combo * perCombo;
        }

        // A hit taken halves the Combo of any Warrior who built one. Conservation keeps it.
        public override void OnHurt(Player.HurtInfo info)
        {
            if (!IsActiveWarrior())
            {
                return;
            }

            // Counterpunch is primed whether or not there was a Combo to lose.
            if (HasActivePassive("Counterpunch"))
            {
                counterpunchTimer = 120;
            }

            if (Combo <= 0)
            {
                return;
            }

            // (The Gate of Pulse used to keep the chain here, 2026-09-16 to 17: the same thing as
            // Thousand Cuts, the node every deep Peleador has. A gate never repeats the tree.)
            if (HasActivePassive("Thousand Cuts"))
            {
                return; // Conservation: keep the Combo.
            }

            // Half by default; the chain holds better with the Ironchain set (three quarters).
            // (Sure Footing used to add "two thirds" here -- dead code: it requires Thousand
            // Cuts, which keeps the whole chain first. Since 2026-09-17 it slows the drain.)
            float keep = AccHurtComboKeep;

            Combo = (int)(Combo * keep);
        }

        // What a landed punch does INSIDE a gate; called by the punch projectile.
        //   Gate of Pulse (the second gate and up): the punch PULSES -- everything within three
        //     tiles of the foe takes half the blow (a FistBurst that skips the foe itself).
        //   Gate of Blood (the third and up): the punch gives back 3% of its damage.
        // Neither touches what the tree already gives (owner, 2026-09-17: "checa que los buffos
        // que dan las puertas no tengan en comun con el arbol"): Pulse used to keep the chain
        // through a hit taken, which is Thousand Cuts, a node every deep Peleador has.
        public void OnPunchLanded(NPC target, NPC.HitInfo hit, int damageDone)
        {
            var gates = Player.GetModPlayer<FighterSkillPlayer>();

            if (!gates.GateOpen || damageDone <= 0)
            {
                return;
            }

            if (gates.GateTier >= 2 && target != null)
            {
                Items.Weapons.Fighter.FistEffects.Burst(
                    Player,
                    target.Center,
                    Progression.FighterGates.PulseRadius,
                    System.Math.Max(1, (int)(hit.SourceDamage * Progression.FighterGates.PulseFraction)),
                    0,
                    Terraria.ID.DustID.GoldFlame,
                    target);
            }

            if (gates.GateTier < 3)
            {
                return;
            }

            int heal = System.Math.Max(1, (int)(damageDone * Progression.FighterGates.BloodLifesteal));
            heal = System.Math.Min(heal, Player.statLifeMax2 - Player.statLife);

            if (heal > 0)
            {
                Player.statLife += heal;
                Player.HealEffect(heal);
            }
        }

        public bool HasActivePassive(string passiveName)
        {
            var soul = Player.GetModPlayer<EterniaPlayer>();

            return Player.GetModPlayer<EterniaStatsPlayer>()
                .HasActivePassive(soul.ActiveSoul, passiveName);
        }

        // Any active Warrior (base class or a Warrior subclass) can build the Combo.
        public bool IsActiveWarrior()
        {
            var soul = Player.GetModPlayer<EterniaPlayer>();

            return soul.HasClassSoulNow &&
                soul.EffectiveSoul == SoulId.Warrior;
        }

        // The promoted Peleador (Fighter): the Remate and the deepening tiers are his alone.
        public bool IsActiveFighter()
        {
            return IsActiveWarrior() &&
                Player.GetModPlayer<SubclassPlayer>().CurrentSubclass == "Fighter";
        }
    }
}

using Terraria.ModLoader;

using Eternia.Content.Progression;

namespace Eternia.Content.Players
{
    // Every subclass mechanic DEEPENS with the world's hardmode milestones, not just the
    // Swordsman's. This feeds the same public Acc* hooks that accessories, armor sets and the
    // mechanic tonics already use, so the growth stacks cleanly with all of them and NO
    // subclass file needed changing -- the tuning of each mechanic stays where it belongs.
    //
    // Applied in PostUpdateEquips, which always runs before subclasses read their hooks in
    // PostUpdate, so it lands the same frame regardless of mod load order (the same reasoning
    // as MechanicTonicPlayer, deliberately mirrored).
    //
    // At tier 1 (Wall of Flesh) steps is 0 and every value below is untouched, so the original
    // balance is exactly preserved until Plantera.
    public class MechanicTierPlayer : ModPlayer
    {
        public override void PostUpdateEquips()
        {
            int steps = MechanicTier.Steps();

            if (steps <= 0)
            {
                return;
            }

            // Shared curves, so no subclass ends up quietly scaling faster than another.
            float gain = 0.20f * steps;             // resources build +20% / +40%
            float slower = 1f - 0.15f * steps;      // decay/loss falls to 85% / 70%
            float power = 0.10f * steps;            // payoff damage +10% / +20%
            int window = 60 * steps;                // effect windows +1s / +2s

            // --- WARRIOR ---------------------------------------------------------------

            Player.GetModPlayer<CrimsonTrailPlayer>().AccTrailGainMult += gain;

            var fighter = Player.GetModPlayer<FighterPlayer>();
            fighter.AccBonusMaxCombo += 3 * steps;
            fighter.AccBonusComboDuration += window;

            var guardian = Player.GetModPlayer<GuardianPlayer>();
            guardian.AccAuraDamage += power;
            guardian.AccAuraRadius += 0.12f * steps;

            // --- MAGE ------------------------------------------------------------------

            var elementalist = Player.GetModPlayer<ElementalistPlayer>();
            elementalist.AccSurgeBonusTicks += window;
            // (The Link fills no faster: the tiers lengthen and strengthen the infusion instead --
            // the balance pass of 2026-10-01, tools\sim_elemental_infusion.ps1.)

            // Lower reserve = the same army costs less of your maximum life.
            Player.GetModPlayer<NecromancerPlayer>().AccReserveMult *= slower;

            // --- RANGER ----------------------------------------------------------------

            // The Discharge pays more (its tiers also open the RED LINE at Plantera and, at the Moon
            // Lord, a ray that lasts longer, follows the cursor and an overheat that never locks:
            // EnergyDischargeRules). Until 2026-12-05 the heat vented faster and built slower here,
            // which only made the heat a smaller thing to spend.
            Player.GetModPlayer<EnergyShooterPlayer>().AccDischargePower += power;

            var archer = Player.GetModPlayer<ArcherPlayer>();
            archer.AccFocusRegenMult += gain;
            archer.AccFocusLossMult *= slower;
            archer.AccPerfectDamage += power;
            archer.AccEyeBonusTicks += window;

            // The Gunslinger's verbs last longer and its points scar shorter (its tiers also open
            // Weak Point II and III and shorten Dead Eye's rest: WeakPointRules).
            var gunslinger = Player.GetModPlayer<GunslingerPlayer>();
            gunslinger.AccEffectBonusTicks += window;
            gunslinger.AccScarMult *= slower;

            // --- SUMMONER --------------------------------------------------------------

            var beast = Player.GetModPlayer<BeastTamerPlayer>();
            beast.AccFerocityGainMult += gain;
            beast.AccFerocityDecayMult *= slower;
            beast.AccFrenzyDamage += power;

            // The Advanced Summoner's tiers are its rules (AscensionRules, D-052): the Ascension lasts
            // seven seconds and its echo leaps to two foes from Plantera, eight seconds and a last
            // burst from the Moon Lord. Until 2026-12-06 Command built faster, a full roster paid
            // more and the Overclock ran longer here.

            // The Tech Summoner's suit holds longer and rests less by its rules (AssembleRules, D-054);
            // here scrap fills faster, the plates grow thicker and the suit's weapon hits harder.
            // Until 2026-12-09 the Power Core charged faster, the Overdrive ran longer and its shield
            // hardened here.
            var tech = Player.GetModPlayer<TechSummonerPlayer>();
            tech.AccScrapGainMult += gain;
            tech.AccPlateBonus += power;
            tech.AccSuitDamage += power;
        }
    }
}

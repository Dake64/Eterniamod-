using System;
using Microsoft.Xna.Framework;

namespace Eternia.Content.Progression
{
    // THE BASTION: what the Escudero's Guard buys. Owner, 2026-09-17, on the review of the
    // Guardian: "si hazlo". Until then the Guardian had no skill at all -- the sheet said
    // "Skill: READY" over nothing -- and its best trick, the reflect (every blow taken returned
    // to everything around you), was invisible and never in the player's hands.
    //
    // GUARD is the resource: it builds only while the shield is up and the aura is armed --
    // every pulse that lands adds a little (more in a crowd), every blow the raised shield
    // takes adds a lot. Tanking is the fast road. Lower the shield and Guard holds for a
    // breath, then bleeds out.
    //
    // At FULL Guard, with the shield up, the skill key PLANTS the shield -- the BASTION: for
    // four seconds you do not move and nothing moves you, the aura doubles its reach and its
    // pace, you take a fifth less, and EVERY point of damage that reaches you is counted. When
    // the stance ends -- the time runs out, or you lower the shield, or you press the key
    // again -- the count comes back as RETALIATION: a burst on everything within the reflect's
    // reach and a half, worth twice what was absorbed plus three times your defense (so a
    // Bastion nobody hit still strikes like a wall falling), scaled by everything that scales
    // the aura. Plantera teaches the Retaliation to stun what it hits; the Moon Lord, to heal
    // you a tenth of what it returns.
    //
    // It is the reflect made into a verb -- "your defense is your damage", literally -- and a
    // different shape from the Peleador's gates (a stance you leave, not a ladder you climb)
    // and the Swordsman's execution (a burst you are paid for taking, not for dealing).
    public static class GuardianBastion
    {
        // --- Guard: the resource ------------------------------------------------------------
        public const int GuardMax = 100;

        // A pulse that lands: four, plus one per further foe under it, eight at most.
        public const int GuardPerPulse = 4;
        public const int GuardPerExtraFoe = 1;
        public const int GuardPerPulseCap = 8;

        // A blow the raised shield takes: twelve. Eight hits fill the bar.
        public const int GuardPerHit = 12;

        // The shield lowered: two seconds of grace, then a point every four ticks.
        public const int GuardGraceTicks = 120;
        public const int GuardDecayEvery = 4;

        // --- The stance ---------------------------------------------------------------------
        public const int BastionTicks = 240;
        public const float BastionRadiusMult = 2f;
        public const float BastionPulseMult = 0.5f;
        public const float BastionEndurance = 0.20f;

        // --- Retaliation --------------------------------------------------------------------
        // Every point absorbed comes back doubled; three per point of defense is the floor.
        public const float ReturnMult = 2f;
        public const int DefenseToDamage = 3;
        public const float RetaliationRadiusMult = 1.5f;   // of the reflect's reach
        public const float RetaliationKnockback = 8f;

        // DEEPENED (Plantera): what the burst hits is stunned -- bosses for a third of it.
        public const int StunTicks = 90;
        public const int BossStunTicks = 30;

        // PERFECTED (Moon Lord): a tenth of what it returns heals you, a quarter of your life
        // at most.
        public const float HealFraction = 0.10f;
        public const float HealCapOfMaxLife = 0.25f;

        // The rest after a Retaliation. Guard is the real limiter (seven seconds of hugging, or
        // eight blows), so the key itself rests only three seconds.
        public const int Cooldown = 180;

        public static readonly Color GuardColor = new Color(150, 200, 255);
        public static readonly Color BastionColor = new Color(255, 214, 120);

        // The burst's damage: what was absorbed, doubled (tripled with the keystone), plus the
        // defense floor, times every aura multiplier (tree, accessories, armour, the Escudero's
        // own defense scaling).
        public static int RetaliationDamage(int absorbed, int defense, float auraMult, float returnMult = ReturnMult)
        {
            return Math.Max(1, (int)((absorbed * returnMult + defense * DefenseToDamage) * auraMult));
        }

        // Immovable Object (the Defense keystone): the count returns tripled.
        public const float KeystoneReturnMult = 3f;

        // Aftershock (deep Defense node): a second burst, half as strong, a second later.
        public const int AftershockDelay = 60;
        public const float AftershockFraction = 0.5f;

        // Tremor (deep Defense node): planting the shield strikes everything in the reflect's
        // reach for three times your defense.
        public const int TremorDefenseToDamage = 3;
        public const float TremorKnockback = 6f;

        // Guard for a pulse that landed on `foes` enemies.
        public static int GuardForPulse(int foes)
        {
            if (foes <= 0)
            {
                return 0;
            }

            return Math.Min(GuardPerPulseCap, GuardPerPulse + GuardPerExtraFoe * (foes - 1));
        }

        // What the stance gives, for the readout and the sheet.
        public static string StanceText =>
            "Planted: nothing moves you, the aura reaches twice as far and pulses twice as fast, " +
            "and everything that hits you is counted";

        public static string RetaliationText(int tier)
        {
            string text = "Retaliation: every point absorbed returns doubled to all around you";

            if (tier >= MechanicTier.Deepened)
            {
                text += ", and stuns";
            }

            if (tier >= MechanicTier.Perfected)
            {
                text += "; a tenth of it heals you";
            }

            return text;
        }
    }
}

using Eternia.Content.Progression;

namespace Eternia.Content.Taming
{
    // The numbers of FEROCITY and the PRIMAL FORM (D-053 step 4, docs/beast-tamer-taming.md).
    // One place, so the bar, the tooltips and the guide read the same values (D-040). They are
    // provisional: the balance step (8) and the simulation (9) fix them.
    //
    // Ferocity is BLOOD: it fills while foes bleed from your beasts' wound (your creatures' bites
    // and the tamer whips open it), and when prey dies bleeding. Without blood it drains. Full,
    // the Class Skill key turns your creature(s) PRIMAL for a while: bigger, stronger, faster,
    // tougher, and with their family's own attack.
    public static class PrimalFormRules
    {
        public const float MaxFerocity = 100f;

        // Per second, for each foe bleeding from YOUR beast wound, up to BleedingCounted foes.
        public const float FillPerBleeding = 4f;
        public const int BleedingCounted = 3;

        // A prey that dies while bleeding from your wound.
        public const float FillPerPrey = 10f;

        // Without a bleeding foe it waits this long, then drains from full to empty in DrainSeconds.
        public const int CalmTicks = 5 * 60;
        public const float DrainSeconds = 30f;

        // The wound a creature's blow opens (BleedGlobalNPC beast wound, 6 a second): a first bite
        // opens it for WoundTicks, every next bite adds WoundStepTicks, up to WoundMaxTicks.
        public const int WoundTicks = 180;
        public const int WoundStepTicks = 90;
        public const int WoundMaxTicks = 480;

        // The form. Damage and life are multipliers; the life one divides the blows it takes.
        public const float Scale = 1.5f;
        public const float DamageMult = 1.6f;
        public const float SpeedMult = 1.4f;
        public const float LifeMult = 1.5f;

        // FRENZY (the Shark): bites twice as often and its wounds last twice as long.
        public const int FrenzyHitCooldown = 10;
        public const int FrenzyWoundMult = 2;

        // VOLLEY (the Hornet): stingers in a fan, and the fan's half-width in radians.
        public const int VolleyShots = 5;
        public const float VolleySpread = 0.45f;

        // POUNCE (walkers): how often it leaps, and the wave it lands with.
        public const int PounceTicks = 50;
        public const int PounceRadius = 72;

        // The Griffin's SKYFALL (step 5): its swoop ends in a wider shockwave.
        public const int SkyfallRadius = 96;

        // SWOOP (flyers): how often it dashes, for how long, and how fast.
        public const int SwoopTicks = 70;
        public const int SwoopDashTicks = 18;
        public const float SwoopSpeed = 2.2f;

        // How long the form lasts and how long it rests after, by the world's tier.
        public static int DurationTicks(int tier) =>
            tier >= MechanicTier.Perfected ? 16 * 60 :
            tier >= MechanicTier.Deepened ? 14 * 60 :
            12 * 60;

        public static int RestTicks(int tier) =>
            tier >= MechanicTier.Perfected ? 10 * 60 :
            tier >= MechanicTier.Deepened ? 12 * 60 :
            15 * 60;

        // How many creatures turn: the leader (or the strongest out) alone; two after Plantera;
        // every creature out after the Moon Lord.
        public static int Transformed(int tier) =>
            tier >= MechanicTier.Perfected ? int.MaxValue :
            tier >= MechanicTier.Deepened ? 2 :
            1;
    }
}

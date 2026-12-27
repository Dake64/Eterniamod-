using Eternia.Content.Progression;

namespace Eternia.Content.Taming
{
    // The numbers of FEROCITY and the PRIMAL FORM (D-053 step 4, docs/beast-tamer-taming.md).
    // One place, so the bar, the tooltips and the guide read the same values (D-040). The
    // simulation (step 9, toolssim_beast_primal.ps1) weighed them against the siblings.
    //
    // Ferocity is BLOOD: it fills while foes bleed from your beasts' wound (your creatures' bites
    // and the combat whips open it), and when prey dies bleeding. Without blood it drains. Full,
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

        // THE FORM'S STRENGTH, by the world's tier (step 9): the fewer creatures turn, the stronger
        // each -- the leader alone hits x1.8; the two of Plantera x1.4 each; the whole pack of the
        // Moon Lord x1.1 each. (x2.5 and x1.8 until D-091, 2026-12-26: a great beast takes the room, and has the
        // strength, of two now, so the one that turns is twice as much of the pack.) The gear and the tiers' "the form hits X% harder" multiply it. Until
        // 2026-12-09 it was x1.6 at every tier, and against a boss the key was worth +9% early in
        // hardmode and +291% after the Moon Lord (the siblings: +11-17% and +94-114%); now +20% and
        // +111% (toolssim_beast_primal.ps1).
        public const float AwakenedDamageMult = 1.8f;
        public const float DeepenedDamageMult = 1.4f;
        public const float PerfectedDamageMult = 1.1f;

        public static float DamageMult(int tier) =>
            tier >= MechanicTier.Perfected ? PerfectedDamageMult :
            tier >= MechanicTier.Deepened ? DeepenedDamageMult :
            AwakenedDamageMult;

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

        // What a transformed creature's blows add to their knockback.
        public const float FormKnockback = 1.5f;

        // THE BEAST BRANCH (D-053 step 6): what its nodes turn of the bar and the form for the Beast
        // Tamer (BeastTamerPlayer.ApplyBranch reads them every frame; the cards quote these numbers,
        // and BeastBranchSourceSmokeTest pins them).

        // Scent of Blood: Ferocity fills 25% faster.
        public const float ScentOfBloodFill = 1.25f;

        // Primal Might: the form hits 15% harder and knocks foes back twice as hard.
        public const float PrimalMightDamage = 0.15f;
        public const float PrimalMightKnockback = 3f;

        // Lingering Rage: Ferocity waits 10 seconds before it drains, not 5, and drains 40% slower.
        public const int LingeringCalmTicks = 10 * 60;
        public const float LingeringDrainMult = 0.6f;

        // Feast of Prey: a prey that dies bleeding gives 15 Ferocity, not 10.
        public const float FeastFillPerPrey = 15f;

        // THE WILD HUNT goes on ONCE (step 9): a form its prey refilled begins again at once, but the
        // second one ends with the rest. Unbounded, a fight with prey dying around kept the pack PRIMAL
        // 98% of the time (the simulation); once, 88% -- and 79% without the keystone.
        public const int WildHuntChains = 1;

        // Long Hunt: the form lasts 3 seconds longer.
        public const int LongHuntTicks = 180;

        // Deep Wounds: four bleeding foes count at once, not three.
        public const int DeepWoundsCounted = 4;

        // Ironhide Form: the form takes half of every blow, not two thirds.
        public const float IronhideLifeMult = 2f;

        // Swift Return: the key rests 4 seconds less after the form.
        public const int SwiftReturnCutTicks = 240;

        // THE GEAR (step 7): the Wildheart Mantle cuts the rest by 2 seconds; with Swift Return the
        // rest never drops under 5 seconds.
        public const int MantleRestCutTicks = 120;
        public const int MinRestTicks = 5 * 60;

        // Growing Pack, Den of Many, Great Pack and Boundless Pack: a minion slot each (the Beast
        // Tamer's only; its promotion gives the fifth).
        public const int BranchSlot = 1;

        // Alpha's Call: one more creature turns (two before Plantera, three before the Moon Lord;
        // after it every creature out turns anyway).
        public static int TransformedFor(int tier, bool alphasCall)
        {
            int count = Transformed(tier);
            return alphasCall && count != int.MaxValue ? count + 1 : count;
        }
    }
}

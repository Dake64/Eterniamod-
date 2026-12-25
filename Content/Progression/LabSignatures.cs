using Eternia.Content.Items.Weapons.Ranger;

namespace Eternia.Content.Progression
{
    // WHAT EACH GUN OF THE LAB DOES (D-077, 2026-12-24), in the words of its tooltip, with the numbers its code uses (D-040):
    // GunSignatures' own two lines, for the prototypes.
    public static class LabSignatures
    {
        private static int Percent(float share) => (int)(share * 100f + 0.5f);

        private static int Seconds(int ticks) => (ticks + 30) / 60;

        public static string LeftOf(string gun) => gun switch
        {
            nameof(CoilPistol) => $"Shoot a coin out of the air: the shot leaves it as a rail to the nearest foe, for {Percent(CoilPistol.RailShare(1))}% damage. Through two coins, {Percent(CoilPistol.RailShare(2))}%; through three, {Percent(CoilPistol.RailShare(3))}%",
            nameof(SparkCarbine) => $"Moving charges it. A charged shot hits {Percent(SparkCarbine.SparkBonus)}% harder and leaps to one more foe: a full charge is {SparkCarbine.SparkShots} of them",
            nameof(ElectromagneticRifle) => $"Its darts make a foe north or south, up to {ElectromagneticRifle.PoleMost} of them. A north and a south are dragged together and crash, for {Percent(ElectromagneticRifle.CrashShare)}% damage a dart. A dart of the other pole shuts the field on the foe, for {Percent(ElectromagneticRifle.SnapShare)}% a dart",
            nameof(PulseLauncher) => $"Two charges a shot. They strike and stay there, on foe, wall or floor, up to {PulseLauncher.Mines}",
            nameof(ExperimentalPhotonRifle) => $"Its light bounces off walls {ExperimentalPhotonRifle.Bounces} times, {Percent(ExperimentalPhotonRifle.BounceBonus)}% harder each time, and the way it went stays drawn in the air",
            nameof(UnstablePlasmaCannon) => $"Hold to charge it, up to {Percent(UnstablePlasmaCannon.FullShare)}% damage; let it go in the red and it is {Percent(UnstablePlasmaCannon.CriticalShare)}%. Past the red it goes off in your hands: {Percent(UnstablePlasmaCannon.MeltShare)}% damage all round you, and {Percent(UnstablePlasmaCannon.MeltHurt)}% of your life",
            _ => "",
        };

        public static string RightOf(string gun) => gun switch
        {
            nameof(CoilPistol) => $"Flip a coin to the cursor, up to {CoilPistol.Coins} in the air",
            nameof(SparkCarbine) => $"Let the whole charge go as thunder: up to {Percent(SparkCarbine.ThunderShare)}% damage, from foe to foe, {SparkCarbine.ThunderFoes} at most",
            nameof(ElectromagneticRifle) => "Turn the magnets round: north to south, south to north",
            nameof(TeslaRepeater) => $"Leave a node in the air, up to {TeslaRepeater.Nodes}, for {Seconds(TeslaRepeater.NodeTicks)} seconds. A bead that comes by one is thrown as lightning at a foe it sees, round any corner, {Percent(TeslaRepeater.NodeBonus)}% harder for each node on the way",
            nameof(PulseLauncher) => $"Set every charge off, for {Percent(PulseLauncher.BlastShare)}% damage, {Percent(PulseLauncher.TogetherShare)}% harder for each one that goes with it",
            nameof(ExperimentalPlasmaShotgun) => $"Pump it, up to {ExperimentalPlasmaShotgun.Pumps} times: {ExperimentalPlasmaShotgun.PumpPellets} more blobs, a wider blast and a harder kick for each",
            nameof(ExperimentalPhotonRifle) => $"Light every thread at once: each is a beam for a moment, {Percent(ExperimentalPhotonRifle.FlashShare)}% damage. Up to {ExperimentalPhotonRifle.Threads} threads",
            nameof(RailgunPrototype) => $"Plant it on its legs: you cannot walk, and two lines close on what you aim at. When they are one, the shot goes through every foe for {Percent(RailgunPrototype.SteadyShare)}% damage and throws you back",
            _ => "",
        };
    }
}

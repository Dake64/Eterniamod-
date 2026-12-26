using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Progression
{
    // HOW WHAT EACH STANDARD, KIT AND WHISTLE CALLS FIGHTS (D-077, 2026-12-25), in the words of its tooltip, with the numbers
    // its code uses (D-040): GunSignatures' own two lines, for the Summoner's creatures and machines.
    public static class SummonGestures
    {
        private static int Percent(float share) => (int)(share * 100f + 0.5f);

        private static int Seconds(int ticks) => (ticks + 30) / 60;

        private static int Tiles(float pixels) => (int)(pixels / 16f + 0.5f);

        public static string LeftOf(string item) => item switch
        {
            nameof(WispLantern) => "A swarm: the wisps come from every side, bite and are gone",
            nameof(SpiritBanner) => $"A phalanx: they stand shield by shield between you and the foe and thrust together. Each shield stops one hostile shot every {Seconds(SpiritBanner.GuardRest)} seconds",
            nameof(ConstructCore) => $"It rises over the foe and lets itself fall: the ground shakes {Tiles(ConstructCore.QuakeReach)} tiles to each side",
            nameof(FusionMatrix) => "It holds the foe in its arms and squeezes. A foe it holds can hardly take a step (not a boss)",
            nameof(SentinelBeacon) => "They stand in a ring round the foe, joined by threads, and strike by turns. Whatever is inside the ring or on a thread is struck too",
            nameof(PhantomReliquary) => "Cavalry: two lines ride at the foe from both sides and cross in it",
            nameof(SingularityCore) => "It comes up out of the foe's own shadow, claws it and sinks again",
            nameof(ScoutDroneKit) => $"It holds the foe in its lamp: the shots of all your drones bend toward a lit foe within {Tiles(ScoutDroneKit.LightReach)} tiles",
            nameof(RepeaterDroneKit) => $"A gunship: it loads {RepeaterDroneKit.Magazine} rounds and flies over the foe firing them all in one pass",
            nameof(TeslaDroneKit) => "Two of them make a fence of lightning between them; one alone, with the ground. Hold the kit and the fence goes where your cursor is",
            nameof(PlasmaDroneKit) => $"A bomber: they cross high over the foe in file and drop {PlasmaDroneKit.Bombs} bombs each. A bomb bursts {PlasmaDroneKit.Blast / 16f:0.#} tiles wide",
            nameof(RailDroneKit) => $"A sniper: it stays behind you, its red sight closes on the foe and the round goes through {RailDroneKit.Through} of them",
            nameof(MissileDroneKit) => $"It loads {MissileDroneKit.Salvo} missiles and lets them all go at once",
            nameof(OmegaDroneKit) => "They fly in a wedge, all firing ahead",
            nameof(TamerWhistle) => $"Hold it for the LONG whistle: the ones that are out come to your side at once, and nothing hurts them for {Seconds(TamerWhistle.HeelTicks)} seconds. Once every {Seconds(TamerWhistle.HeelRest)}",
            _ => "",
        };

        public static string RightOf(string item) => item switch
        {
            nameof(WispLantern) => $"Hold it and they gather over you into one great flame; let go and it flies to your cursor and bursts for {Percent(WispLantern.BallShare)}% of what all of them bite for",
            nameof(PhantomReliquary) => $"Mark a foe: they all charge it at once for {Percent(PhantomReliquary.CallShare)}% damage. Once every {Seconds(PhantomReliquary.CallRest)} seconds",
            nameof(OmegaDroneKit) => $"With {OmegaDroneKit.ShipLeast} or more they join into a WARSHIP for {Seconds(OmegaDroneKit.ShipTicks)} seconds. Its one gun follows your cursor and fires {Percent(OmegaDroneKit.ShipShare)}% of what they fire apart. Once every {Seconds(OmegaDroneKit.ShipRest)} seconds",
            _ => "",
        };
    }
}

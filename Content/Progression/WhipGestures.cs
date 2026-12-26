using Eternia.Content.Items.Weapons.Promotion;
using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Projectiles.Summoner;
using Eternia.Content.Projectiles.Summoner.WhipMoves;

namespace Eternia.Content.Progression
{
    // HOW EACH WHIP FIGHTS (D-077, 2026-12-25), in the words of its tooltip, with the numbers its code uses (D-040):
    // GunSignatures' own two lines, for the Summoner's whips.
    public static class WhipGestures
    {
        private static int Percent(float share) => (int)(share * 100f + 0.5f);

        private static int Seconds(int ticks) => (ticks + 30) / 60;

        private static int Tiles(float pixels) => (int)(pixels / 16f + 0.5f);

        public static string LeftOf(string whip) => whip switch
        {
            nameof(TrainingWhip) => $"Only the tip cracks: a foe it catches takes {Percent(TrainingWhip.SnapShare)}% damage",
            nameof(ReveniteLash) => $"A soul cord joins the foe it strikes to the nearest of your creatures, and the creature flies along it into the foe for {Percent(ReveniteLash.CordShare)}% damage",
            nameof(ThornLash) => $"The barbs of its volley that hit no foe take root where they fall, up to {ThornLash.Caltrops}, and wait for one to step on them",
            nameof(BloodfangWhip) => $"It bites for {Percent(BloodfangWhip.BiteShare)}% damage as it goes and holds on. As it comes back it tears up to {BloodfangWhip.MostBitten} of those it bit, {Percent(BloodfangWhip.TearShare)}% each",
            nameof(NullsteelLash) => $"Its tip goes in through a rift and comes out of another, behind the foe nearest your cursor and up to {Tiles(NullsteelLash.RiftReach)} tiles away: {Percent(NullsteelLash.BehindShare)}% damage from there, and walls do not stop it",
            nameof(MoltenLash) => "Hold it with a foe near and it goes round over your head in a ring of fire that grows; let go, or let them get away, and it leaves as one long lash that sets the ground alight",
            nameof(BeastWhip) => $"Lash across your own creatures: up to {BeastWhip.MostLeaps} of them jump on the foe for {Percent(BeastWhip.LeapShare)}% damage each",
            nameof(BeastcallerWhip) => $"Where you crack it is the order. Up: your creatures jump and fall on the foe, {Percent(BeastcallerWhip.DiveShare)}% damage each. Ahead: they charge through it, {Percent(BeastcallerWhip.ChargeShare)}% each. Down: they stand round you for {Seconds(BeastcallerWhip.GuardTicks)} seconds, bite what comes near and take {Percent(BeastcallerWhip.CoverShare)}% of every blow",
            nameof(FeralLash) => $"Two whips, one in each hand, {Percent(FeralLash.EachShare)}% damage each. A foe both of them strike is cut where they cross, for {Percent(FeralLash.CrossShare)}% more",
            nameof(SavageLash) => $"Keep the button down as it strikes: it stays wound round the foe and tightens {SavageLash.SqueezesPerUse} times a lash, from {Percent(SavageLash.FirstSqueeze)}% to {Percent(SavageLash.LastSqueeze)}% damage. Let go and it is torn off for {Percent(SavageLash.RipShare)}%",
            nameof(WildmendLash) => $"A flower opens where it cracks, up to {WildmendLash.MostFlowers}. Your creatures heal {Percent(WildmendLash.FlowerHeal)}% of their life on it. Lash a flower and its petals cut the foes round it for {Percent(WildmendLash.PetalShare)}% damage",
            nameof(AlphasLash) => $"Its end is the head of a ghost wolf. Every {AlphasLash.HowlEvery}rd lash bites for {Percent(AlphasLash.BiteShare)}% damage and howls: up to {AlphasLash.MostPack} of your creatures leap on the foe, {Percent(AlphasLash.PackShare)}% each",
            nameof(CircuitLash) => $"It stays plugged into the foe for {Seconds(CircuitLash.PlugTicks)} seconds. {60 / CircuitLash.PulseEvery} times a second a current goes from it to your nearest drones, up to {CircuitLash.MostDrones}, through all on its way: {Percent(CircuitLash.PulseShare)}% damage, {Percent(CircuitLash.DroneShare)}% more for each drone",
            nameof(FusionLash) => $"Every lash that strikes gathers a soul at its tip, up to {FusionLash.MostSouls}",
            nameof(LegionLash) => $"A ghost rider charges along every lash for {Percent(LegionLash.RiderShare)}% damage. Every {LegionLash.RowEvery}th, a row of {LegionLash.Row}",
            nameof(FusionWhip) => $"For {Seconds(FusionWhip.MarkTicks)} seconds, two of your summons that hit the foe you lashed almost at once become one for a moment and strike it together, for {Percent(FusionWhip.DanceShare)}% of the lash",
            nameof(TechWhip) => $"Its end is a claw: it picks up the scrap it passes over, and every {TechWhip.TearEvery}rd lash tears a piece off the foe. The next lash hurls all it holds, up to {TechWhip.MostScrap}, for {Percent(TechWhip.HurlShare)}% damage each",
            _ => "",
        };

        public static string RightOf(string whip) => whip switch
        {
            nameof(LeatherLash) => $"The lasso: it closes on the first foe it meets and drags a small one to your feet. Your next lash on it hits for {Percent(LeatherLash.RopedShare)}% damage",
            nameof(ThornLash) => $"Barb volley: a slower lash that throws {ThornWhipProjectile.Barbs} poison barbs, {Percent(ThornWhipProjectile.BarbShare)}% damage each",
            nameof(FusionLash) => $"Brings the ball of souls down on your cursor: {Percent(FusionLash.BallShare)}% damage and {Percent(FusionLash.SoulShare)}% more for each soul, in a blast that grows with them",
            nameof(OmegaLash) => $"Hold it and draw a route with your cursor. Let go, and up to {OmegaLash.MostDrones} of your drones fly it, firing at what is near: {60 / OmegaLash.VolleyEvery} volleys a second, {Percent(OmegaLash.VolleyShare)}% damage among them all",
            _ => "",
        };
    }
}

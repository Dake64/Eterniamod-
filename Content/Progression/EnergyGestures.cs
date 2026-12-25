using Eternia.Content.Items.Weapons.Promotion;
using Eternia.Content.Items.Weapons.Ranger;

namespace Eternia.Content.Progression
{
    // HOW EACH ENERGY WEAPON FIGHTS (D-077, 2026-12-25), in the words of its tooltip, with the numbers its code uses (D-040):
    // GunSignatures' own two lines, for the Energy Gunner's arsenal. What its bolts carry with the heat is another
    // thing, and its own (EnergySignatureRules).
    public static class EnergyGestures
    {
        private static int Percent(float share) => (int)(share * 100f + 0.5f);

        private static int Seconds(int ticks) => (ticks + 30) / 60;

        private static int Tiles(float pixels) => (int)(pixels / 16f + 0.5f);

        public static string LeftOf(string gun) => gun switch
        {
            nameof(EnergySidearm) => $"PING! The clip flies up with every {EnergySidearm.Clip}th shot. Let go, and shoot again the moment it is back at your hand: that shot hits for {Percent(EnergySidearm.BeatShare)}% damage",
            nameof(LaserRifle) => $"Every {LaserRifle.LineEvery}rd shot draws a line along the floor under your cursor: a moment later it all goes up, for {Percent(LaserRifle.LineShare)}% damage",
            nameof(BeamPistol) => $"With a foe right in front of you the beam stays at the muzzle: a sabre that cuts them all, for {Percent(BeamPistol.SabreShare)}% damage",
            nameof(PlasmaCarbine) => $"Its drops stay on the foe. The {PlasmaCarbine.Drops}th sets them all off, for {Percent(PlasmaCarbine.PopShare)}% damage round it",
            nameof(RailgunMkII) => $"Its rods stay stuck where they end, up to {RailgunMkII.Rods}",
            nameof(PhotonBlaster) => $"Hold it and the light gathers in three steps. Let go at the first for {Percent(PhotonBlaster.FirstShare)}% damage, at the second for {Percent(PhotonBlaster.SecondShare)}%, at the third for {Percent(PhotonBlaster.ThirdShare)}% through everything",
            nameof(PulseAccelerator) => "Every shot pushes the needle of its dial up",
            nameof(QuantumRifle) => $"Its bolts leave a door where they end, in the air or in a foe: up to {QuantumRifle.Marks} of them, for {Seconds(QuantumRifle.MarkTicks)} seconds",
            nameof(ArcCannon) => $"Held on a foe within {Tiles(ArcCannon.StreamReach)} tiles, its bolts become one stream that does not let go: it bites harder and harder, up to {Percent(ArcCannon.BiteBonus)}% more, and leaps on to {ArcCannon.StreamLeaps} more foes for {Percent(ArcCannon.LeapShare)}%",
            nameof(PlasmaShotgun) => $"Its flash eats the foes' shots right in front of you, and each one it eats, up to {PlasmaShotgun.EatMost}, is a pellet more in the next blast",
            nameof(FusionRifle) => $"Hold it: {FusionRifle.Slugs} cells fill and leave together, {Percent(FusionRifle.SlugShare)}% damage each. Let go before, and only what was ready does",
            nameof(EterniaReactorCannon) => $"Keep firing: after {EterniaReactorCannon.OpenShots} shots two more cannons unfold over your shoulders, and each picks a foe of its own for {Percent(EterniaReactorCannon.WingShare)}% damage",
            _ => "",
        };

        public static string RightOf(string gun) => gun switch
        {
            nameof(PulseSMG) => $"Vent it: the pressure {PulseSMG.SteamFull} shots leave goes out as steam, up to {Percent(PulseSMG.SteamShare)}% damage, throws foes back and takes up to {(int)PulseSMG.SteamVent} heat with it. It works on a locked gun",
            nameof(RailgunMkII) => $"The magnet: every rod comes home through the foes on its way, {Percent(RailgunMkII.RecallShare)}% damage each",
            nameof(TeslaCannon) => $"A slow ball of thunder: it strikes up to {TeslaCannon.ZapFoes} foes round it {60 / TeslaCannon.ZapEvery} times a second for {Percent(TeslaCannon.ZapShare)}% damage, and goes out in one last bolt on {TeslaCannon.LastFoes} of them, {Percent(TeslaCannon.LastShare)}%",
            nameof(IonRifle) => $"After {IonRifle.RayHits} hits it calls the satellite: a moment, and a ray comes down at your cursor and walks after it, {IonRifle.RayTicks / IonRifle.RayEvery} strikes of {Percent(IonRifle.RayShare)}% damage",
            nameof(PulseAccelerator) => $"Change up while the needle is in the green: {PulseAccelerator.Gears} gears, each {Percent(PulseAccelerator.GearPace)}% quicker, and in the last its bolts go through {PulseAccelerator.TopPierce} foes. Out of the green it grinds down a gear",
            nameof(QuantumRifle) => $"Steps through the door nearest your cursor. For that blink nothing can hit you, and the foes round it take {Percent(QuantumRifle.FlashShare)}% damage",
            nameof(HyperBeam) => $"Hold it to gather up to {(int)HyperBeam.KiUses} shots; let go and they leave as one wave through everything, {HyperBeam.KiHits} strikes of up to {Percent(HyperBeam.KiUses * HyperBeam.KiPerUse / HyperBeam.KiHits)}% damage",
            nameof(NeutronLauncher) => $"A star too heavy to move: light foes circle it, and your own stars fall into it, up to {NeutronLauncher.MostStars}. Then it caves in for {Percent(NeutronLauncher.BlastShare)}% damage, and {Percent(NeutronLauncher.SharePerStar)}% more for each star",
            nameof(NovaCannon) => $"Throws a small sun that hangs there for {Seconds(NovaCannon.SunTicks)} seconds, burns what is near and grows. Shoot it and it goes off: {Percent(NovaCannon.LeastShare)}% damage when it is new, {Percent(NovaCannon.MostShare)}% when it is full",
            nameof(AntimatterCannon) => $"Matter, {(int)AntimatterCannon.MatterPace} times as quick. Where the two meet a hollow sphere is born: it goes on through everything, wipes out the foes' shots and hits for {Percent(AntimatterCannon.HollowShare)}% damage",
            nameof(CelestialBeam) => $"Hangs a prism in the air for {Seconds(CelestialBeam.PrismTicks)} seconds: every ray you put through it comes out in seven colours, and each bends to a foe for {Percent(CelestialBeam.ColourShare)}% damage",
            nameof(SingularityRifle) => $"Opens a hole at your cursor that swallows the foes' shots, up to {SingularityRifle.HoleMost}, and then spits back {SingularityRifle.HoleLeast} of its own and one for each it ate, {Percent(SingularityRifle.SpitShare)}% damage each",
            nameof(StellarRailgun) => $"Everything goes quiet while it gathers {StellarRailgun.QuietShots} shots, and then they leave as one: {Percent(StellarRailgun.BlowShare)}% damage to everything in line, however far",
            _ => "",
        };
    }
}

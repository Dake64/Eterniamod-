using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using Eternia.Content.Items.Weapons.Promotion;
using Eternia.Content.Items.Weapons.Ranger;

namespace Eternia.Content.Progression
{
    // WHAT EACH GUN DOES (D-077, 2026-12-24), in the words of its tooltip, with the numbers its code uses (D-040). By
    // the gun's own name: Left is what its trigger does, Right its right button (empty: it has none).
    public static class GunSignatures
    {
        public static readonly Color LineColor = new Color(255, 196, 104);

        private static int Percent(float share) => (int)(share * 100f + 0.5f);

        private static int Seconds(int ticks) => (ticks + 30) / 60;

        private static int Tiles(float pixels) => (int)(pixels / 16f + 0.5f);

        public static string LeftOf(string gun) => gun switch
        {
            nameof(ScrapPistol) => $"Holds {ScrapPistol.Rounds} rounds. Empty, it is thrown: it bursts for {Percent(ScrapPistol.ThrowShare)}% damage, and its bits fly home and are a pistol again",
            nameof(TwinDerringer) => $"LEFT CLICK - The left gun. Fire them in turn: each shot from the other hand comes {Percent(TwinDerringer.RhythmPace)}% faster, up to {Percent(TwinDerringer.RhythmPace * TwinDerringer.RhythmMost)}%. The same hand twice loses the rhythm",
            nameof(Chatterbox) => $"A foe at its very mouth is bitten, for {Percent(Chatterbox.BiteShare)}% of a pellet's damage; what it chewed makes the next Both Barrels twice as fast",
            nameof(MythrilRipper) => $"{MythrilRipper.Rounds} rounds, and the cylinder over your head fills again by itself",
            nameof(Autoloader) => $"In the air, every blast carries the {Autoloader.ExtraPellets} extra pellets",
            nameof(Suppressor) => $"Hold your fire for a moment and you fade: foes look for somebody else, and the bullet out of the shadow hits for {Percent(Suppressor.ShadowShare)}% damage. If it kills, you stay hidden",
            nameof(TwinVortexSMG) => "With a foe behind you, one of the two guns fires there",
            nameof(StormMinigun) => $"Its barrels gather a storm over you, and its bolts fall where you aim, for up to {Percent(StormMinigun.BoltShare)}% damage. Whole, let go: all of it falls at once, for {Percent(StormMinigun.BreakShare)}%",
            nameof(SingularityBarrage) => $"Each second it fires, a cannon opens in the air behind you and fires with you, {SingularityBarrage.Cannons} at most, for {Percent(SingularityBarrage.CannonShare)}% damage each",
            _ => "",
        };

        public static string RightOf(string gun) => gun switch
        {
            nameof(TrainingPistol) => $"Call the foe at your cursor to a duel. When the watch snaps shut, DRAW: that shot hits for {Percent(TrainingPistol.DrawShare)}% damage. Fire too soon and the duel is off",
            nameof(ScrapPistol) => $"Throw it now: {Percent(ScrapPistol.RoundShare)}% more damage for every round left in it",
            nameof(TwinDerringer) => "The right gun",
            nameof(Chatterbox) => $"Both Barrels: {Chatterbox.BothBarrelsPellets} pellets in a tighter cone, half as often; the blast throws you back",
            nameof(RattlerSMG) => $"The viper strikes, up to {Tiles(RattlerSMG.ViperReach)} tiles, for {Percent(RattlerSMG.ViperShare)}% damage, and stays on its foe: for {Seconds(RattlerSMG.ViperTicks)} seconds your fangs slither to it, hit {Percent(RattlerSMG.MarkBonus)}% harder and always poison",
            nameof(HellfireRepeater) => $"Throw the lever: the rifle goes round your hand in a ring of fire, for {Percent(HellfireRepeater.TwirlShare)}% damage, and the next shot hits for {Percent(HellfireRepeater.HotShare)}% and bursts for {Percent(HellfireRepeater.BlastShare)}% more",
            nameof(MythrilRipper) => $"Fan every round at once, {Percent(MythrilRipper.FanShare)}% damage each. While it fills, press it in the bright stretch: the cylinder shuts at once, and its first round is golden, {Percent(MythrilRipper.GoldenShare)}% damage",
            nameof(Autoloader) => $"The blast throws you the other way, {Autoloader.Jumps} times before you must land",
            nameof(FrostSweeper) => $"Stand a wall of ice at the cursor for {Seconds(FrostSweeper.WallTicks)} seconds: light foes and their shots stop at it. Blast through it and it flies on in {FrostSweeper.Splinters} splinters, {Percent(FrostSweeper.SplinterShare)}% of a pellet's damage each",
            nameof(ChlorophyteAutogun) => $"Plant its bulb: for {Seconds(ChlorophyteAutogun.FlowerTicks)} seconds a flower shoots when you shoot, for {Percent(ChlorophyteAutogun.SeedShare)}% damage",
            nameof(SpectralShredder) => $"Leave your ghost where you stand for {Seconds(SpectralShredder.GhostTicks)} seconds: it shoots when you do, for {Percent(SpectralShredder.GhostShare)}% damage. Again: change places with it, once",
            nameof(TwinVortexSMG) => $"Gun kata: both guns fire every way at once. For its first moment nothing touches you, and a blow dodged makes it longer",
            nameof(StormMinigun) => "Turn the barrels without firing: the storm gathers sooner",
            nameof(SingularityBarrage) => $"Call every cannon to the cursor: they collapse into one there, {Percent(SingularityBarrage.CollapseShare)}% damage for each",
            nameof(NullsteelRepeater) => $"A bolt with a cable. A wall: it takes you there. A light foe: it brings it. A heavy one: it takes you to it, boots first, for {Percent(NullsteelRepeater.KickShare)}% damage",
            _ => "",
        };

        // After the item's own numbers, before its words.
        public static void AddLines(Mod mod, List<TooltipLine> tooltips, string gun) => AddLines(mod, tooltips, LeftOf(gun), RightOf(gun));

        public static void AddLines(Mod mod, List<TooltipLine> tooltips, string left, string right, string last = "")
        {
            var lines = new List<TooltipLine>();

            if (left.Length > 0)
            {
                lines.Add(new TooltipLine(mod, "GunSignature", left) { OverrideColor = LineColor });
            }

            if (right.Length > 0)
            {
                lines.Add(new TooltipLine(mod, "GunSecond", $"RIGHT CLICK - {right}") { OverrideColor = LineColor });
            }

            if (last.Length > 0)
            {
                lines.Add(new TooltipLine(mod, "GunLast", last) { OverrideColor = LineColor });
            }

            int at = tooltips.FindLastIndex(t => t.Mod == "Terraria" && (t.Name == "Knockback" || t.Name == "Speed" || t.Name == "CritChance" || t.Name == "Damage"));
            tooltips.InsertRange(at >= 0 ? at + 1 : tooltips.Count, lines);
        }
    }
}

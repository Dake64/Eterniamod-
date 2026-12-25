using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using Eternia.Content.Items.Weapons.Promotion;
using Eternia.Content.Items.Weapons.Ranger;

namespace Eternia.Content.Progression
{
    // WHAT EACH BOW DOES (D-077, 2026-12-24), in the words of its tooltip, with the numbers its code uses (D-040). By
    // the bow's own name: Left is what its string does, Right its right button (empty: it has none).
    public static class BowSignatures
    {
        public static readonly Color LineColor = new Color(176, 226, 128);

        private static int Percent(float share) => (int)(share * 100f + 0.5f);

        private static int Seconds(int ticks) => (ticks + 30) / 60;

        public static string LeftOf(string bow) => bow switch
        {
            nameof(TrainingBow) => $"HOLD - Draw it, and let go right when the string clicks: {Percent(TrainingBow.ClickShare)}% damage and a faster arrow",
            nameof(HuntersBranch) => $"Shoots {Percent(HuntersBranch.MovingPace - 1f)}% faster on the run or in the air; standing still its arrows fly straight and hit {Percent(HuntersBranch.StillBonus)}% harder",
            nameof(WoodlandLongbow) => $"Hits harder the farther the foe: from 15 tiles away, up to {Percent(WoodlandLongbow.FarBonus)}% at 40",
            nameof(ReveniteLongbow) => $"HOLD - Fully drawn it looses a stake for {Percent(ReveniteLongbow.StakeShare)}% damage: it carries a light foe off, nails it to the wall and drives in for {Percent(ReveniteLongbow.DriveShare)}% more",
            nameof(FalconBow) => $"Every third arrow is a falcon: it stoops on the foe nearest your cursor for {Percent(1f + FalconBow.Bonus)}% damage, with {FalconBow.BonusCrit}% more critical strike chance, and stays with you",
            nameof(WindWhisper) => $"HOLD - Your arrows in the air follow your cursor; each strikes up to {WindWhisper.Passes + 1} foes, up to {Percent(WindWhisper.SpeedBonus)}% harder at full speed",
            nameof(JungleStinger) => $"Its arrow stays in the foe as a hive: every arrow after it shakes out a wasp for {Percent(JungleStinger.WaspShare)}% damage. Its foe dead, the hive falls and goes on stinging",
            nameof(CorruptHunter) => $"An arrow in the ground goes on under it and leaps out through the nearest foe for {Percent(CorruptHunter.LeapShare)}% damage",
            nameof(CrimsonHunter) => $"Its arrows stay in the foe on threads of blood, up to {CrimsonHunter.Barbs}. Critical strikes give back 3 life",
            nameof(MoltenLongbow) => $"An arrow in the ground raises a curtain of fire, {MoltenLongbow.Curtains} at most. Your arrows that cross it hit {Percent(MoltenLongbow.AlightBonus)}% harder and burst like a Perfect Shot",
            nameof(Longbow) => $"HOLD - Stand still and take {Longbow.Breaths} breaths: {Percent(Longbow.ShareOf(1))}%, {Percent(Longbow.ShareOf(2))}% and {Percent(Longbow.ShareOf(3))}% damage. Moving loses the breath you were on",
            nameof(MythrilPrecisionBow) => $"Strike the ring where its arrow is stuck: {Percent(MythrilPrecisionBow.DepthBonus)}% more damage for each arrow on the spot, and the {Ordinal(MythrilPrecisionBow.Deepest)} goes out the other side for {Percent(MythrilPrecisionBow.ThroughShare)}% more",
            nameof(Frostpiercer) => $"{Frostpiercer.IceArrows} arrows close a foe in ice; the next one breaks it for {Percent(Frostpiercer.BreakShare)}% more, and its shards strike those around for {Percent(Frostpiercer.ShardShare)}%",
            nameof(ChlorophyteSniperBow) => $"Every arrow plants a root; what strikes one rooted foe strikes the others for {Percent(ChlorophyteSniperBow.RootShare)}%",
            nameof(EclipseRecurve) => $"Looses suns, that burst around their foe for {Percent(EclipseRecurve.SunShare)}%. Suns and moons gather over it, up to {EclipseRecurve.Most}; the first of the other kind makes an eclipse, {Percent(EclipseRecurve.EclipseShare)}% for each",
            nameof(TempleJudgement) => $"An arrow in the ground stands up as a pillar, {TempleJudgement.Pillars} at most; beams of the sun run between them and strike for {Percent(TempleJudgement.BeamShare)}%",
            nameof(DragonboneBow) => $"HOLD - Drawn until the bones creak it looses two dragons coiled around the shot, through walls and foes, each for {Percent(DragonboneBow.CoilShare)}% damage",
            nameof(CelestialHorizon) => $"While its ring of stars is open your arrows go up and fall in it, {CelestialHorizon.Falling} stars to each, for {Percent(CelestialHorizon.FallShare)}% each. The ring closes as it rains",
            nameof(EternalHorizon) => $"HOLD - The bow grows in light. Whole, one shot cuts the sky from side to side for {Percent(EternalHorizon.CutShare)}% damage, through walls and half of all defense",
            _ => "",
        };

        public static string RightOf(string bow) => bow switch
        {
            nameof(HuntersBranch) => $"Spring back from the cursor, loosing {HuntersBranch.SpringArrows} arrows",
            nameof(WoodlandLongbow) => $"Shoot at the sky: the arrow falls on the cursor, over any wall, for {Percent(WoodlandLongbow.HighShare)}% damage",
            nameof(FalconBow) => $"Whistle: your falcons, up to {FalconBow.Flock}, stoop at once for {Percent(FalconBow.WhistleShare)}% damage each",
            nameof(CrimsonHunter) => $"Tear them all out: {Percent(CrimsonHunter.BarbShare)}% damage for each, and you drink {CrimsonHunter.DrinkPerBarb} life for each, {CrimsonHunter.DrinkMost} at most",
            nameof(ChlorophyteSniperBow) => $"Pull the roots tight: {Percent(ChlorophyteSniperBow.SqueezeShare)}% damage for each arrow that fed them, up to {ChlorophyteSniperBow.RootDepth}, drawing light foes together",
            nameof(EclipseRecurve) => $"Loose moons instead: they pass through {EclipseRecurve.MoonPasses} foes, {Percent(EclipseRecurve.PassBonus)}% harder for each",
            nameof(TempleJudgement) => "Send a pillar to stand in the air at the cursor",
            nameof(CelestialHorizon) => $"Open the ring at the cursor for {Seconds(CelestialHorizon.ChartTicks)} seconds; it drifts after it. Call it on yourself to close it",
            _ => "",
        };

        private static string Ordinal(int n) => n switch { 2 => "second", 3 => "third", 4 => "fourth", 5 => "fifth", _ => n + "th" };

        // After the item's own numbers, before its words.
        public static void AddLines(Mod mod, List<TooltipLine> tooltips, string bow)
        {
            var lines = new List<TooltipLine>();
            string left = LeftOf(bow), right = RightOf(bow);

            if (left.Length > 0)
            {
                lines.Add(new TooltipLine(mod, "BowSignature", left) { OverrideColor = LineColor });
            }

            if (right.Length > 0)
            {
                lines.Add(new TooltipLine(mod, "BowSecond", $"RIGHT CLICK - {right}") { OverrideColor = LineColor });
            }

            int at = tooltips.FindLastIndex(t => t.Mod == "Terraria" && (t.Name == "Knockback" || t.Name == "Speed" || t.Name == "CritChance" || t.Name == "Damage"));
            tooltips.InsertRange(at >= 0 ? at + 1 : tooltips.Count, lines);
        }
    }
}

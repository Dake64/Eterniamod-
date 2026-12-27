using System;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Items.Accessories;

namespace Eternia.Content.Items
{
    // THE CLASS LINES (D-095, 2026-12-27; the owner: "si puedes mete mas accesorios"). Every accessory of the mod served one
    // subclass; between a class's Soul (the first night) and its Eternal piece (after the Moon Lord) there was nothing for
    // somebody who had not chosen yet, or who changes. These are four lines of three steps, one a class, that ask nothing of
    // the subclass: each step is made from the one before, gives all it gave, and will not be worn beside it (D-032).
    //
    //   Warrior   First Blood Spur    -> Headsman's Buckle  -> Giantfall Gorget     how a foe opens, ends and falls
    //   Mage      Inkwell of Stars    -> Leyline Lantern    -> Starfall Astrolabe   what mana gives back
    //   Ranger    Fletcher's Satchel  -> Longshot Monocle   -> Ricochet Compass     the shot, its distance, its last foe
    //   Summoner  Shepherd's Bell     -> Menagerie Ring     -> Choirstone           a herd that listens and sings
    //
    // What they do is in ClassLinePlayer.
    public static class ClassLines
    {
        private static int[][] lines;

        private static int[][] Lines => lines ??= new[]
        {
            new[] { ModContent.ItemType<FirstBloodSpur>(), ModContent.ItemType<HeadsmansBuckle>(), ModContent.ItemType<GiantfallGorget>() },
            new[] { ModContent.ItemType<InkwellOfStars>(), ModContent.ItemType<LeylineLantern>(), ModContent.ItemType<StarfallAstrolabe>() },
            new[] { ModContent.ItemType<FletchersSatchel>(), ModContent.ItemType<LongshotMonocle>(), ModContent.ItemType<RicochetCompass>() },
            new[] { ModContent.ItemType<ShepherdsBell>(), ModContent.ItemType<MenagerieRing>(), ModContent.ItemType<Choirstone>() },
        };

        // Two pieces of one line are the same piece twice.
        public static bool CanEquipTogether(Item equipped, Item incoming)
        {
            foreach (int[] line in Lines)
            {
                if (Array.IndexOf(line, equipped.type) >= 0 && Array.IndexOf(line, incoming.type) >= 0)
                {
                    return false;
                }
            }

            return true;
        }
    }
}

using Microsoft.Xna.Framework;

using Eternia.Content.Affixes;

namespace Eternia.Content.Rarities
{
    // THE LOOK OF A RARITY (D-081): one colour, its shades, and how far up the ladder it stands.
    // The same seven looks dress a rare enemy (EterniaGlobalNPC), a rare weapon on the ground
    // (EterniaAffixGlobalItem), its name in a tooltip and the screen of a rare boss
    // (UI.BossRarityBannerUI), so a rarity is learned once.
    //
    // `tier` is the number both ladders share: EnemyRarity and AffixTier run Common 0 to
    // Nightmare 7 in the same order. The main colour is AffixTable's (and GetRarityColor's): it
    // means something and it never changes here; only its shades are this table's.
    public readonly struct RarityLook
    {
        public const int Common = 0;
        public const int Uncommon = 1;
        public const int Rare = 2;
        public const int SuperRare = 3;
        public const int Legendary = 4;
        public const int Mythic = 5;
        public const int Ancient = 6;
        public const int Nightmare = 7;

        public readonly Color Main;
        public readonly Color Light;
        public readonly Color Dark;
        public readonly Color Deep;

        private RarityLook(int tier, Color light, Color dark, Color deep)
        {
            Main = AffixTable.TierColor((AffixTier)tier);
            Light = light;
            Dark = dark;
            Deep = deep;
        }

        private static readonly RarityLook[] Looks =
        {
            new RarityLook(Common, new Color(245, 245, 245), new Color(120, 120, 128), new Color(28, 28, 34)),
            new RarityLook(Uncommon, new Color(232, 248, 255), new Color(92, 138, 168), new Color(22, 40, 58)),
            new RarityLook(Rare, new Color(226, 255, 222), new Color(62, 148, 84), new Color(12, 44, 28)),
            new RarityLook(SuperRare, new Color(255, 248, 200), new Color(196, 132, 16), new Color(62, 34, 6)),
            new RarityLook(Legendary, new Color(255, 214, 110), new Color(170, 30, 12), new Color(58, 8, 8)),
            new RarityLook(Mythic, new Color(248, 216, 255), new Color(112, 30, 168), new Color(38, 8, 62)),
            new RarityLook(Ancient, new Color(206, 255, 246), new Color(24, 124, 126), new Color(8, 34, 42)),
            new RarityLook(Nightmare, new Color(255, 150, 130), new Color(112, 6, 28), new Color(12, 2, 8)),
        };

        public static RarityLook Of(int tier)
        {
            return Looks[tier < 0 ? 0 : tier >= Looks.Length ? Looks.Length - 1 : tier];
        }
    }
}

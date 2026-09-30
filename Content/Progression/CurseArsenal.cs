using System.Collections.Generic;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Players;

namespace Eternia.Content.Progression
{
    // THE CURSED MAGE'S ARSENAL: what may draw on Cursed Energy (2026-09-30). The owner: "haz que
    // algunas del vanilla sean de energia maldita solo las que tengan el aspecto de eso" -- and of
    // the three ways to treat every other magic weapon he chose "solo las malditas": once Dark
    // Ritual turns a Mage's mana into Cursed Energy, the curse spells are the only magic weapons
    // that cast (CurseArsenalGlobalItem). They are the mod's curse weapons (ICurseWeapon: the twelve
    // and the promotion's tome) and the vanilla spells that look cursed -- the evil biomes', the
    // demons', the shadows', the dead's. Every other Soul uses all of them as usual.
    public static class CurseArsenal
    {
        public static readonly HashSet<int> VanillaCurses = new HashSet<int>
        {
            // Before the Wall
            ItemID.Vilethorn, ItemID.CrimsonRod, ItemID.DemonScythe, ItemID.BookofSkulls,

            // Hardmode
            ItemID.CursedFlames, ItemID.ClingerStaff, ItemID.GoldenShower, ItemID.SoulDrain,
            ItemID.UnholyTrident, ItemID.ShadowFlameHexDoll, ItemID.ShadowbeamStaff,
            ItemID.SpectreStaff, ItemID.BatScepter, ItemID.InfernoFork,
        };

        public static bool IsCurseSpell(Item item) =>
            item != null && !item.IsAir && (item.ModItem is ICurseWeapon || VanillaCurses.Contains(item.type));

        // A magic weapon that is no curse, in the hands of a Soul whose mana is Cursed Energy: it
        // does not cast.
        public static bool IsBarredFor(Player player, Item item) =>
            item != null && !item.IsAir && item.damage > 0
            && item.DamageType.CountsAsClass(DamageClass.Magic)
            && !IsCurseSpell(item)
            && player.GetModPlayer<CursedMagePlayer>().EnergyUnlocked;
    }
}

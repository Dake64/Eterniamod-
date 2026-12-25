using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;

using Eternia.Content.Players;

namespace Eternia.Content.Projectiles.Infinity
{
    // Mana's own colours, brightest first, and what an Infinity weapon hands back.
    public static class PureMana
    {
        public static readonly Color[] Blue = { new Color(244, 251, 255), new Color(158, 212, 255), new Color(74, 138, 246), new Color(34, 52, 158) };
        public static readonly Color[] Gold = { new Color(255, 252, 226), new Color(255, 218, 112), new Color(232, 150, 46), new Color(122, 62, 30) };
        public static readonly Color[] Violet = { new Color(252, 240, 255), new Color(216, 166, 255), new Color(148, 84, 236), new Color(62, 30, 128) };
        public static readonly Color[] Rose = { new Color(255, 244, 252), new Color(255, 176, 226), new Color(232, 88, 184), new Color(108, 28, 104) };
        public static readonly Color[] Green = { new Color(242, 255, 250), new Color(150, 255, 218), new Color(56, 208, 178), new Color(18, 88, 110) };
        public static readonly Color Rim = new Color(16, 18, 58);

        // On the caster's client: mana back, and Overflow for an Infinity Mage.
        public static void GiveBack(Player owner, int mana, float overflow)
        {
            int amount = System.Math.Min(mana, owner.statManaMax2 - owner.statMana);

            if (amount > 0)
            {
                owner.statMana += amount;
                owner.ManaEffect(amount);
            }

            if (overflow > 0f)
            {
                owner.GetModPlayer<InfinityMagePlayer>().FeedOverflow(overflow);
            }
        }

        // An Infinity Mage in the Arcane Overload.
        public static bool Overloaded(Player owner)
        {
            var mage = owner.GetModPlayer<InfinityMagePlayer>();
            return mage.IsActiveInfinityMage() && mage.Overloaded;
        }

        // A blow that took a life worth paying for.
        public static bool Killed(NPC target) => target.life <= 0 && !target.SpawnedFromStatue && !target.friendly && target.type != NPCID.TargetDummy;
    }
}

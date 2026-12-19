using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Prototype-01's Warrior form drops it (D-070, 2026-12-18): the pauldron off the Vessel of the
    // Blade, for ANY Warrior -- Swordsman, Fighter and Guardian alike. Its trick is the boss's own
    // lesson, punishing the opening a blow leaves: when you are hit its chains answer, and your next
    // melee or shield strike within 3 seconds deals 50% more damage (ChainboundPauldronPlayer).
    // No recipe: it drops, one for every player, when the 01 fought as a Warrior
    // (PrototypeFormDropCondition). Pre-Hardmode, between Skeletron and the Wall of Flesh: a little
    // more than the crafted Soul of Steel (+6% melee damage, +3% crit, +4 defense) plus the answer.
    public class ChainboundPauldron : WarriorAccessory
    {
        public const float MeleeDamage = 0.06f;
        public const int Defense = 5;

        public override string Texture => "ETERNIA/Content/Items/Accessories/ChainboundPauldron";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.LightRed, 200);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Melee) += MeleeDamage;
            player.statDefense += Defense;
            player.GetModPlayer<ChainboundPauldronPlayer>().Worn = true;
        }
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Post-Plantera: the Falcon Eye and the Steady Nerve mounted in ONE brass scope -- the whole
    // hunt family on a single slot (HuntFamily, the Archer pass, 2026-10-02). What both gave (the
    // Lens counted once): +10% ranged damage, +4% ranged crit and +5 defense, Concentration 25%
    // faster; the Hawk's Eye a second longer and its Perfect Shots 15% harder; a blow rattling the
    // bar 65% less, and every arrow that strikes your prey filling a quarter more. And what
    // neither had: after the Hawk's Eye closes, the key rests a second less. Two slots become one;
    // that is the reward. Refuses every piece it absorbs.
    public class HuntmastersScope : RangerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/HuntmastersScope";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Lime, 420);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var archer = player.GetModPlayer<ArcherPlayer>();

            // The Lens's share, once
            archer.AccFocusRegenMult *= 1.25f;
            player.GetCritChance(DamageClass.Ranged) += 4f;

            // The Falcon Eye's share
            player.GetDamage(DamageClass.Ranged) += 0.06f;
            archer.AccEyeBonusTicks += 60;
            archer.AccPerfectDamage += 0.15f;

            // The Nerve's share
            player.GetDamage(DamageClass.Ranged) += 0.04f;
            player.statDefense += 5;
            archer.AccFocusLossMult *= 0.35f;
            archer.AccPreyFocusMult += 0.25f;

            // The scope's own
            archer.AccEyeRestCut += 60;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            HuntFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<FalconEye>(1)
                .AddIngredient<SteadyNerve>(1)
                .AddIngredient(ItemID.ShroomiteBar, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

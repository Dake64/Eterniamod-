using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Hardmode, the hunt family's PREY half (HuntFamily): the Hunter's Lens strapped to an
    // archer's bracer. It carries the Lens (Concentration 25% faster, +4% ranged crit) and adds the
    // steady arm's own: a blow rattles Concentration 65% less, and every arrow that strikes your
    // prey fills a quarter more -- the bar you build by hunting survives the brawl -- with +4%
    // ranged damage and +5 defense for any Ranger. It held the blow alone until 2026-10-02 (the
    // Archer pass), and the Lens could be worn beside it, counted twice.
    public class SteadyNerve : RangerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/SteadyNerve";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Pink, 220);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var archer = player.GetModPlayer<ArcherPlayer>();

            // The Lens's share
            archer.AccFocusRegenMult *= 1.25f;
            player.GetCritChance(DamageClass.Ranged) += 4f;

            // The Nerve's own
            player.GetDamage(DamageClass.Ranged) += 0.04f;
            player.statDefense += 5;
            archer.AccFocusLossMult *= 0.35f;
            archer.AccPreyFocusMult += 0.25f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            HuntFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<HuntersLens>(1)
                .AddIngredient(ItemID.CrossNecklace, 1)
                .AddIngredient(ItemID.HallowedBar, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

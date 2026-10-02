using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Pre-Hardmode, the hunt family's first piece (HuntFamily): Concentration fills 25% faster
    // -- for any Ranger, who learns it before the Wall -- and +4% ranged crit. Cut into the Falcon
    // Eye or steadied into the Steady Nerve, each of which carries it.
    public class HuntersLens : RangerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/HuntersLens";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Green, 60);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<ArcherPlayer>().AccFocusRegenMult *= 1.25f;

            player.GetCritChance(DamageClass.Ranged) += 4f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            HuntFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Aglet, 1)
                .AddIngredient(ItemID.Leather, 8)
                .AddIngredient(ItemID.Feather, 10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}

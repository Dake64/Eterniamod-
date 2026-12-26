using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // After the mechanical bosses: THE HERALD'S HORN (HostFamily, D-052, step 4) -- the Commander's
    // Sigil hung on a horn of hallowed brass. What the sigil gave, a slot, and its own: the Ascension
    // lasts a second longer. Refuses the sigil it was forged from. (Until D-087 it asked for the
    // Papyrus Scarab, which cannot be made before Plantera, though the souls are the mechanical ones.)
    // The class keeps its old name, OverclockGovernor, so the saves that hold one keep it; only its
    // name in the game changed (en-US.hjson). It lengthened the Overclock until the Ascension
    // replaced it.
    public class OverclockGovernor : SummonerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/OverclockGovernor";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Yellow, 300);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var host = player.GetModPlayer<AdvancedSummonerPlayer>();

            // The sigil's share
            host.AccCommandRateMult *= 1.30f;
            player.GetDamage(DamageClass.Summon) += 0.05f;

            // The horn's own
            player.maxMinions += 1;
            host.AccAscensionBonusTicks += 60;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            HostFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<CommandersSigil>(1)
                .AddIngredient(ItemID.HallowedBar, 8)
                .AddIngredient(ItemID.SoulofSight, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

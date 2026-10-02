using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Hardmode, the hunt family's EYE half (HuntFamily): the Hunter's Lens cut into a falcon's
    // eye. It carries the Lens (Concentration 25% faster, +4% ranged crit) and adds the Hawk's
    // Eye's own: a second longer, its Perfect Shots 15% harder -- and +6% ranged damage for any
    // Ranger, since a Ranger Emblem went into it. Until 2026-10-02 (the Archer pass) it was "the
    // bar 40% faster, Perfect Shots 25% harder", and the Lens could be worn beside it, counted twice.
    public class FalconEye : RangerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/FalconEye";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Pink, 200);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var archer = player.GetModPlayer<ArcherPlayer>();

            // The Lens's share
            archer.AccFocusRegenMult *= 1.25f;
            player.GetCritChance(DamageClass.Ranged) += 4f;

            // The Falcon Eye's own
            player.GetDamage(DamageClass.Ranged) += 0.06f;
            archer.AccEyeBonusTicks += 60;
            archer.AccPerfectDamage += 0.15f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            HuntFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<HuntersLens>(1)
                .AddIngredient(ItemID.MagicQuiver, 1)
                .AddIngredient(ItemID.RangerEmblem, 1)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Post-Moon Lord: the Infinity Loop and the Eternal Grimoire bound into ONE covenant -- the
    // whole well family, and the Mage capstone with it, on a single slot. Everything the Loop
    // gave (+20 mana, a twentieth off the cost, the well slower to settle and faster to fill,
    // the Overload longer, its echo stronger, a sixth more of the well kept), everything the
    // Grimoire gives (+14% magic damage, +60 mana, and its gifts to the other Mages -- the
    // Elementalist's switch and Surge, the Cursed Mage's Corruption, the Necromancer's toll --
    // so it stays the capstone whichever subclass you took), and the covenant's own: the
    // Arcane Overload hits a tenth harder. Three slots become one; that is the reward. Refuses
    // every piece it absorbs (WellFamily), and the other two covenants, which carry the Grimoire
    // too (HexFamily and ElementFamily list it).
    public class BoundlessCovenant : MageAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/BoundlessCovenant";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Purple, 900);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var mage = player.GetModPlayer<InfinityMagePlayer>();

            // Infinity Mage (the Loop's share and the Grimoire's, together)
            player.statManaMax2 += 20;
            player.manaCost -= 0.05f;
            mage.AccOverflowDecayMult *= 0.85f;
            mage.AccOverflowGainMult *= 1.25f;
            mage.AccOverloadDurationMult *= 1.20f;
            mage.AccEchoDamage += 0.10f;
            mage.AccOverloadKeep += 0.15f;
            mage.AccBrimDamage += 0.05f;

            // The Grimoire's share for every Mage (and the Core's +6%)
            player.GetDamage(DamageClass.Magic) += 0.20f;
            player.statManaMax2 += 60;

            // Elementalist (the Grimoire's share)
            var elem = player.GetModPlayer<ElementalistPlayer>();
            elem.AccSwitchCooldownCut += 15;
            elem.AccSurgeBonusTicks += 120;

            // Cursed Mage (the Grimoire's share)
            player.GetModPlayer<CursedMagePlayer>().BaseCorruption += 35;

            // Necromancer (the Grimoire's share)
            var necro = player.GetModPlayer<NecromancerPlayer>();
            necro.AccReserveMult *= 0.80f;
            necro.AccManaDrainMult *= 0.70f;

            // The covenant's own
            mage.AccOverloadPower += 0.10f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            WellFamily.CanEquipTogether(equippedItem, incomingItem) && HexFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<InfinityLoop>(1)
                .AddIngredient<EternalGrimoire>(1)
                .AddIngredient(ItemID.LunarBar, 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}

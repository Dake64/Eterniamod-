using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Post-Moon Lord: the Ruinstone and the Eternal Grimoire bound into ONE covenant -- the whole
    // curse family, and the Mage capstone with it, on a single slot. Everything the Ruinstone
    // gave (a Cursed Energy more a second, +14% magic damage for 30 of your maximum life, 40
    // worn Corruption, a tenth more per cast, the Burst a quarter harder and 20 more energy
    // back, the Collapse line 10 higher), everything the Grimoire gives (+14% magic damage, +60
    // mana, and its gifts to the other Mages -- the Elementalist's switch and Surge, the Cursed
    // Mage's Corruption, the Necromancer's toll, the Infinity Mage's well -- so it stays a
    // capstone whichever subclass you took), and the covenant's own: the Collapse drains at half
    // the rate. Three slots become one; that is the reward. Refuses every piece it absorbs, and
    // the Boundless Covenant, which carries the Grimoire too (HexFamily) -- and the Primordial
    // Covenant, the third, refuses it in ElementFamily.
    public class RuinCovenant : MageAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/RuinCovenant";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Purple, 900);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var cursed = player.GetModPlayer<CursedMagePlayer>();

            // Cursed Mage (the Ruinstone's share)
            cursed.AccEnergyRegen += 1;
            cursed.BaseCorruption += 40;
            cursed.AccCorruptionGain += 0.10f;
            player.statLifeMax2 -= 30;
            cursed.AccBurstDamage += 0.25f;
            cursed.AccBurstRefund += 20;
            cursed.AccCollapseHeadroom += 10;

            // The Grimoire's share for every Mage (and the stone's +14%)
            player.GetDamage(DamageClass.Magic) += 0.28f;
            player.statManaMax2 += 60;

            // Cursed Mage (the Grimoire's share)
            cursed.BaseCorruption += 35;

            // Elementalist (the Grimoire's share)
            var elem = player.GetModPlayer<ElementalistPlayer>();
            elem.AccSwitchCooldownCut += 15;
            elem.AccSurgeBonusTicks += 120;

            // Necromancer (the Grimoire's share)
            var necro = player.GetModPlayer<NecromancerPlayer>();
            necro.AccReserveMult *= 0.80f;
            necro.AccManaDrainMult *= 0.70f;

            // Infinity Mage (the Grimoire's share)
            player.GetModPlayer<InfinityMagePlayer>().AccBrimDamage += 0.05f;

            // The covenant's own
            cursed.AccCollapseDrainMult *= 0.5f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            HexFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Ruinstone>(1)
                .AddIngredient<EternalGrimoire>(1)
                .AddIngredient(ItemID.LunarBar, 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}

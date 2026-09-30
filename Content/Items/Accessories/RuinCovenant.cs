using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Post-Moon Lord: the Ruinstone and the Eternal Grimoire bound into ONE covenant -- the whole
    // curse family, and the Mage capstone with it, on a single slot. The Ruinstone's share is what
    // a curse accessory is since 2026-09-30, Corruption and a curse (95 worn Corruption, a tenth
    // of your speed, a quarter of your potions' healing, 30 of your life); the Grimoire's is
    // everything it gives (+14% magic damage, +60 mana, 35 more Corruption for you, and its gifts
    // to the other Mages -- the Elementalist's switch and Surge, the Necromancer's toll, the
    // Infinity Mage's well -- so it stays a capstone whichever subclass you took). Three slots
    // become one; that is the reward. (Its own gift was the Collapse draining at half the rate,
    // and the stone's old bonuses rode along: +14% magic damage, the Burst's, a Cursed Energy a
    // second.) Refuses every piece it absorbs, and the Boundless Covenant, which carries the
    // Grimoire too (HexFamily) -- and the Primordial Covenant, the third, refuses it in
    // ElementFamily.
    public class RuinCovenant : MageAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/RuinCovenant";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Purple, 900);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var cursed = player.GetModPlayer<CursedMagePlayer>();

            // Cursed Mage (the Ruinstone's share)
            cursed.BaseCorruption += 95;
            cursed.CurseSpeed += 0.10f;
            cursed.CurseHealing += 0.25f;
            cursed.CurseLife += 30;

            // The Grimoire's share for every Mage
            player.GetDamage(DamageClass.Magic) += 0.14f;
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

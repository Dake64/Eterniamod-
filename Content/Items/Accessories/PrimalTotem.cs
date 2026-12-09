using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Taming;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Hardmode: Alpha's Fang bound into a totem with griffin feathers (PackFamily, D-053, step 7) --
    // the FORM. What the Fang gave, a slot, and for a Beast Tamer the PRIMAL FORM hits 10% harder
    // (BeastTamerPlayer.FormDamage). Refuses the Fang.
    //
    // Until 2026-12-08 it was the form 25% harder and a slot, loose, from the Fang and a Papyrus
    // Scarab (the Herald's Horn's own ingredient).
    public class PrimalTotem : SummonerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/PrimalTotem";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Pink, 200);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var tamer = player.GetModPlayer<BeastTamerPlayer>();

            // The fang's share
            tamer.AccFerocityGainMult *= 1.30f;
            player.GetDamage(DamageClass.Summon) += 0.05f;

            // The totem's own
            player.maxMinions += 1;
            tamer.AccFrenzyDamage += 0.10f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            PackFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<AlphasFang>(1)
                .AddIngredient<GriffinFeather>(4)
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

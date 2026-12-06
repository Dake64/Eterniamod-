using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Hardmode: the Coolant Rig plated against the red (ReactorFamily, D-051). What the rig gave, and
    // its own: an overheat burns HALF and +6 defense. It no longer shrugs the overheat off -- if the
    // overheat cost nothing, filling to 100% would be the only play (D-051, section 6). Refuses the
    // rig it was forged from. Hallowed bars, not Plasma Cores: Martians come long after it.
    public class RefractoryPlating : RangerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/RefractoryPlating";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Pink, 200);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var energy = player.GetModPlayer<EnergyShooterPlayer>();

            // The rig's share
            energy.AccHeatPerShotMult *= 0.90f;
            player.GetCritChance(DamageClass.Ranged) += 4f;

            // The plating's own
            energy.AccBurnMult *= 0.5f;
            player.statDefense += 6;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            ReactorFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<CoolantRig>(1)
                .AddIngredient(ItemID.ObsidianShield, 1)
                .AddIngredient(ItemID.HallowedBar, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}

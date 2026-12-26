using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // HARDMODE, AFTER GOLEM -- GUARDIAN (the Escudero), the DEFINITIVE set before the Moon Lord
    // (the Guardian pass, 2026-09-18; the same rung Titanfist is for the Fighter and Carnifex
    // for the Swordsman).
    //
    // Rampart is the wall itself: the top of the ladder that starts at Wardplate (the aura
    // hits harder and reaches further) and Aegis Bulwark (the same, with the defense that
    // feeds it). It is the heaviest plate in the mod, and because the aura and the
    // Retaliation both scale with Defense, every point of it is damage. What neither rung
    // below has: the Bastion holds a quarter longer, the Retaliation reaches a quarter further,
    // and Guard builds a fifth faster -- the first things to pull those hooks.
    // Beetle Husks (Golem) + Nullsteel (the top of Eternia's ore ladder) + Souls of Might:
    // craftable right after Golem, so it carries you through Fishron, the Empress, the Cultist
    // and the Pillars, and it is what you wear into the Moon Lord fight.
    [AutoloadEquip(EquipType.Head)]
    public class RampartHelm : WarriorArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/RampartHelm";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 24, rare: ItemRarityID.Cyan, valueSilver: 520);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player)
        {
            player.statDefense += 4;
            player.GetModPlayer<GuardianPlayer>().AccAuraDamage += 0.10f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<RampartChest>() &&
            legs.type == ModContent.ItemType<RampartGreaves>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus =
                "Your Bastion holds 25% longer and the Retaliation reaches 25% further; Guard builds 20% faster. " +
                "The aura and the Retaliation scale with Defense.";

            var guardian = player.GetModPlayer<GuardianPlayer>();
            guardian.AccBastionDurationMult *= 1.25f;
            guardian.AccRetaliationRadiusMult *= 1.25f;
            guardian.AccGuardGainMult *= 1.2f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<AegisBulwarkHelm>(1)
                .AddIngredient(ItemID.BeetleHusk, 4)
                .AddIngredient<NullsteelBar>(6)
                .AddIngredient(ItemID.SoulofMight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class RampartChest : WarriorArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/RampartChest";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 32, rare: ItemRarityID.Cyan, valueSilver: 680);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player)
        {
            player.statDefense += 6;
            player.endurance += 0.06f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<AegisBulwarkChest>(1)
                .AddIngredient(ItemID.BeetleHusk, 6)
                .AddIngredient<NullsteelBar>(8)
                .AddIngredient(ItemID.SoulofMight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class RampartGreaves : WarriorArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/RampartGreaves";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 23, rare: ItemRarityID.Cyan, valueSilver: 520);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.statDefense += 4;
            player.lifeRegen += 4;
            player.moveSpeed += 0.06f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<AegisBulwarkGreaves>(1)
                .AddIngredient(ItemID.BeetleHusk, 4)
                .AddIngredient<NullsteelBar>(7)
                .AddIngredient(ItemID.SoulofMight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

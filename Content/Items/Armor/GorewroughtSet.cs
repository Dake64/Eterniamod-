using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // HARDMODE, AFTER THE MECHANICAL BOSSES -- SWORDSMAN, second rung of the ladder.
    //
    // The Swordsman used to wear Hemocarnage from the Wall of Flesh to the Moon Lord (owner,
    // 2026-09-12: "en hardmode se ocupa la misma armadura"). The ladder is now three sets with
    // three identities, so the choice is never just "more defense":
    //
    //   Hemocarnage (Adamantite)   the ECONOMY   -- Trail x1.6, the technique is always loaded.
    //   Gorewrought (Hallowed)     the WOUND     -- +20% against bleeding foes, wounds last 3 s
    //                                              longer, the execution hits twice as hard.
    //   Carnifex    (Beetle Husk)  the EXECUTIONER -- everything, a little, and a toll per kill.
    //
    // Gorewrought gives up Hemocarnage's Trail gain on purpose: it is the "harder hits" answer
    // to Hemocarnage's "more executions", and the player picks. Its numbers reach the mechanic
    // through the same equipment hooks the accessories use (WarriorBleedPlayer.Acc*,
    // SwordsmanSkillPlayer.Acc*), so armour and accessories compose instead of fighting.
    [AutoloadEquip(EquipType.Head)]
    public class GorewroughtHelm : WarriorArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/GorewroughtHelm";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 16, rare: ItemRarityID.Lime, valueSilver: 300);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player) =>
            player.GetCritChance(DamageClass.Melee) += 10f;

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<GorewroughtChest>() &&
            legs.type == ModContent.ItemType<GorewroughtGreaves>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus =
                "+20% damage against bleeding foes, your wounds bleed 3 seconds longer, " +
                "and Crimson Execution hits twice as hard";

            var bleed = player.GetModPlayer<WarriorBleedPlayer>();
            bleed.AccBleedingTargetDamage += 0.20f;
            bleed.AccBleedDurationBonus += 180;

            player.GetModPlayer<SwordsmanSkillPlayer>().AccExecutionDamageMult *= 2f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<HemocarnageHelm>(1)
                .AddIngredient(ItemID.HallowedBar, 8)
                .AddIngredient(ItemID.SoulofFright, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class GorewroughtChest : WarriorArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/GorewroughtChest";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 21, rare: ItemRarityID.Lime, valueSilver: 380);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Melee) += 0.14f;
            player.GetAttackSpeed(DamageClass.Melee) += 0.06f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<HemocarnageChest>(1)
                .AddIngredient(ItemID.HallowedBar, 13)
                .AddIngredient(ItemID.SoulofFright, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class GorewroughtGreaves : WarriorArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/GorewroughtGreaves";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 16, rare: ItemRarityID.Lime, valueSilver: 300);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Melee) += 8f;
            player.moveSpeed += 0.10f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<HemocarnageGreaves>(1)
                .AddIngredient(ItemID.HallowedBar, 10)
                .AddIngredient(ItemID.SoulofFright, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

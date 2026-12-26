using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // HARDMODE, AFTER GOLEM -- SWORDSMAN, the DEFINITIVE set before the Moon Lord.
    // (Owner, 2026-09-12: "una armadura definitiva pre-Moon Lord".)
    //
    // Carnifex is the Roman executioner. This is the top rung of the ladder that starts at
    // Hemocarnage (economy) and Gorewrought (the wound): it does everything, a little, and
    // adds the thing neither of them has -- a TOLL. Every enemy the execution kills hands
    // 15 Trail back, so in a crowd the technique chains, which is exactly the "wipe a zone"
    // fantasy the Hemorrhage and Annihilation tiers build toward. Bosses never die to the
    // burst, so against a boss the toll pays nothing and the gauge is still earned by hand.
    //
    // Its Trail gain (x1.3) is deliberately BELOW Hemocarnage's x1.6: moving up the ladder
    // trades a little economy for a lot of damage, so the 2026-09-12 "the bar fills too fast"
    // playtest is not undone by the endgame set.
    //
    // Beetle Husks (Golem) + Nullsteel (the top of Eternia's ore ladder) + Souls of Fright:
    // craftable right after Golem, so it carries you through Fishron, the Empress, the
    // Cultist and the Pillars, and it is what you wear into the Moon Lord fight.
    [AutoloadEquip(EquipType.Head)]
    public class CarnifexHood : WarriorArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/CarnifexHood";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 22, rare: ItemRarityID.Cyan, valueSilver: 500);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Melee) += 12f;
            player.GetDamage(DamageClass.Melee) += 0.06f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<CarnifexPlate>() &&
            legs.type == ModContent.ItemType<CarnifexGreaves>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus =
                "Crimson Trail builds 30% faster and you deal +25% damage against bleeding foes. " +
                "Crimson Execution hits 150% harder, and every foe it kills refunds 15 Trail";

            player.GetModPlayer<CrimsonTrailPlayer>().AccTrailGainMult *= 1.30f;

            player.GetModPlayer<WarriorBleedPlayer>().AccBleedingTargetDamage += 0.25f;

            var skill = player.GetModPlayer<SwordsmanSkillPlayer>();
            skill.AccExecutionDamageMult *= 2.5f;
            skill.AccExecutionKillRefund += 15;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<GorewroughtHelm>(1)
                .AddIngredient(ItemID.BeetleHusk, 4)
                .AddIngredient<NullsteelBar>(6)
                .AddIngredient(ItemID.SoulofFright, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class CarnifexPlate : WarriorArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/CarnifexPlate";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 29, rare: ItemRarityID.Cyan, valueSilver: 650);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Melee) += 0.18f;
            player.GetAttackSpeed(DamageClass.Melee) += 0.10f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<GorewroughtChest>(1)
                .AddIngredient(ItemID.BeetleHusk, 6)
                .AddIngredient<NullsteelBar>(8)
                .AddIngredient(ItemID.SoulofFright, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class CarnifexGreaves : WarriorArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/CarnifexGreaves";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 21, rare: ItemRarityID.Cyan, valueSilver: 500);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Melee) += 8f;
            player.moveSpeed += 0.12f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<GorewroughtGreaves>(1)
                .AddIngredient(ItemID.BeetleHusk, 4)
                .AddIngredient<NullsteelBar>(7)
                .AddIngredient(ItemID.SoulofFright, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

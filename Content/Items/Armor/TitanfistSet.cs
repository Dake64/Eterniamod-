using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // HARDMODE, AFTER GOLEM -- FIGHTER, the DEFINITIVE set before the Moon Lord (the Fighter
    // pass, 2026-09-13; the same rung Carnifex is for the Swordsman).
    //
    // Titanfist is the finisher's set: the top of the ladder that starts at Ironknuckle (the
    // chain) and Ironchain (the chain holds). It does everything, a little, and adds what
    // neither of them has -- the gate stays open a quarter longer (since the Gates, 2026-09-17;
    // the first thing to pull AccGateDurationMult) and burns a quarter stronger (since their
    // balance, 2026-10-03), and the Gancho lands half again as hard and a stride further.
    // Beetle Husks (Golem) + Nullsteel (the top of Eternia's ore ladder) + Souls of Might:
    // craftable right after Golem, so it carries you through Fishron, the Empress, the Cultist
    // and the Pillars, and it is what you wear into the Moon Lord fight.
    [AutoloadEquip(EquipType.Head)]
    public class TitanfistHelm : WarriorArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/TitanfistHelm";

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
            body.type == ModContent.ItemType<TitanfistChest>() &&
            legs.type == ModContent.ItemType<TitanfistGreaves>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus =
                "+10 max Combo and a 2s longer window. " +
                "Your gates stay open 25% longer and burn 25% stronger; the Hook hits 50% harder and reaches 4 tiles further";

            var fighter = player.GetModPlayer<FighterPlayer>();
            fighter.AccBonusMaxCombo += 10;
            fighter.AccBonusComboDuration += 120;

            var skill = player.GetModPlayer<FighterSkillPlayer>();
            skill.AccRemateDamageMult *= 1.5f;
            skill.AccRemateRadiusBonus += 64f;

            // 2026-09-17, after the Gates: the definitive set touches the PRIZE, not only the
            // opening blow -- the gate stays open a quarter longer.
            skill.AccGateDurationMult *= 1.25f;

            // 2026-10-03, the gates' balance: their power fell, and the set you wear into the
            // Moon Lord fight gives a quarter of it back (the first thing to pull the hook).
            skill.AccGatePowerMult *= 1.25f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<IronchainHelm>(1)
                .AddIngredient(ItemID.BeetleHusk, 4)
                .AddIngredient<NullsteelBar>(6)
                .AddIngredient(ItemID.SoulofMight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class TitanfistChest : WarriorArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/TitanfistChest";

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
                .AddIngredient<IronchainChest>(1)
                .AddIngredient(ItemID.BeetleHusk, 6)
                .AddIngredient<NullsteelBar>(8)
                .AddIngredient(ItemID.SoulofMight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class TitanfistGreaves : WarriorArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/TitanfistGreaves";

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
                .AddIngredient<IronchainGreaves>(1)
                .AddIngredient(ItemID.BeetleHusk, 4)
                .AddIngredient<NullsteelBar>(7)
                .AddIngredient(ItemID.SoulofMight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

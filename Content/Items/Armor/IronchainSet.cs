using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // HARDMODE, AFTER THE MECHANICAL BOSSES -- FIGHTER, second rung of the ladder.
    //
    // Until the Fighter pass (2026-09-13) Ironchain sat at the same rung as Ironknuckle -- both
    // Adamantite, both "+cap, +window" -- so the Peleador had two first sets and nothing after.
    // The ladder is now three sets with three identities, like the Swordsman's:
    //
    //   Ironknuckle (Adamantite)   the CHAIN     -- +8 cap, +2 s window: more to build.
    //   Ironchain   (Hallowed)     the chain HOLDS -- a hit taken costs a quarter instead of
    //                                              half, the Remate gives a quarter back.
    //   Titanfist   (Beetle Husk)  the FINISHER  -- everything, a little, and a Remate that
    //                                              lands half again as hard and further.
    [AutoloadEquip(EquipType.Head)]
    public class IronchainHelm : WarriorArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/IronchainHelm";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 16, rare: ItemRarityID.Lime, valueSilver: 300);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player) =>
            player.GetCritChance(DamageClass.Melee) += 8f;

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<IronchainChest>() &&
            legs.type == ModContent.ItemType<IronchainGreaves>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus =
                "+6 max Combo; a hit taken costs a quarter of your Combo instead of half, " +
                "and a sacrifice gives back a quarter of the Combo it spends";

            var fighter = player.GetModPlayer<FighterPlayer>();
            fighter.AccBonusMaxCombo += 6;
            fighter.AccHurtComboKeep = System.Math.Max(fighter.AccHurtComboKeep, 0.75f);

            player.GetModPlayer<FighterSkillPlayer>().AccRemateRefundFraction += 0.25f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<IronknuckleHelm>(1)
                .AddIngredient(ItemID.HallowedBar, 8)
                .AddIngredient(ItemID.SoulofMight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class IronchainChest : WarriorArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/IronchainChest";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 21, rare: ItemRarityID.Lime, valueSilver: 380);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player) =>
            player.GetDamage(DamageClass.Melee) += 0.10f;

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<IronknuckleChest>(1)
                .AddIngredient(ItemID.HallowedBar, 13)
                .AddIngredient(ItemID.SoulofMight, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class IronchainGreaves : WarriorArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/IronchainGreaves";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 16, rare: ItemRarityID.Lime, valueSilver: 300);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetAttackSpeed(DamageClass.Melee) += 0.10f;
            player.moveSpeed += 0.08f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<IronknuckleGreaves>(1)
                .AddIngredient(ItemID.HallowedBar, 10)
                .AddIngredient(ItemID.SoulofMight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

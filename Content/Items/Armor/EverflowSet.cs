using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // HARDMODE -- INFINITY MAGE (Overflow).
    // No Acc* hook, so the set reads the live Overflow: while the well brims, casting is nearly
    // free and every spell hits harder -- the "you never run dry" fantasy turned on the moment
    // you have filled it. Inert for any other class, and inert until the well is full.
    [AutoloadEquip(EquipType.Head)]
    public class EverflowCrown : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/EverflowCrown";

        // A circlet, not a helm: the hair shows under it.
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            if (!Main.dedServ)
            {
                ArmorIDs.Head.Sets.DrawFullHair[Item.headSlot] = true;
            }
        }

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 10, rare: ItemRarityID.LightPurple, valueSilver: 200);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Magic) += 0.08f;
            player.statManaMax2 += 20;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<EverflowRobe>() &&
            legs.type == ModContent.ItemType<EverflowLeggings>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "While your Overflow brims: spells cost 20% less mana and hit 12% harder";

            var mage = player.GetModPlayer<InfinityMagePlayer>();

            // "Brims" = at or near full, NOT exactly full: Overflow is pushed to Max during
            // ItemCheck (after this UpdateArmorSet runs) and then decays 0.12/frame in
            // PostUpdate, so it is never observed at exactly Max here. 90% reads as brimming
            // while you keep casting, and drops off once you stop -- which is the intent.
            if (mage.IsActiveInfinityMage() && mage.Brimming)
            {
                player.manaCost *= 0.80f;
                player.GetDamage(DamageClass.Magic) += 0.12f;
            }
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<ManaweaveHat>(1)
                .AddIngredient(ItemID.HallowedBar, 8)
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class EverflowRobe : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/EverflowRobe";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 13, rare: ItemRarityID.LightPurple, valueSilver: 260);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Magic) += 0.12f;
            player.manaRegenBonus += 10;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<ManaweaveRobe>(1)
                .AddIngredient(ItemID.HallowedBar, 13)
                .AddIngredient(ItemID.SoulofLight, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class EverflowLeggings : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/EverflowLeggings";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 10, rare: ItemRarityID.LightPurple, valueSilver: 200);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Magic) += 6f;
            player.moveSpeed += 0.08f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<ManaweaveLeggings>(1)
                .AddIngredient(ItemID.HallowedBar, 10)
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

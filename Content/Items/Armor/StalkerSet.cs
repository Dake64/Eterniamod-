using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // EARLY HARDMODE -- ARCHER (the prey), the first rung of the ladder (2026-10-02, the Archer
    // pass), from the first bars the Wall of Flesh opens. A freshly promoted Archer's hunt starts
    // at the mark, so this set is THE PREY: your arrows hit it harder, and every arrow that strikes
    // it fills more Concentration -- the first Hawk's Eyes come from hunting, not from waiting.
    // Attuner's place in the Elementalist's ladder, Hexbinder's in the Cursed Mage's.
    //
    // Inert for any other class -- the pieces' own bonuses are plain Ranger power, as every
    // ladder's are; only the set bonus is the subclass's, and it gates on being one.
    // A cocked hunter's cap with a long red feather, studded leather and tall boots, in a
    // stalker's charcoal: not a hood (the Ranger's other two leather sets wear one).
    [AutoloadEquip(EquipType.Head)]
    public class StalkerCap : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/StalkerCap";

        // A cap, not a hood: the hair shows below it, the way vanilla draws its hats.
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            if (!Main.dedServ)
            {
                ArmorIDs.Head.Sets.DrawHatHair[Item.headSlot] = true;
            }
        }

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 8, rare: ItemRarityID.Pink, valueSilver: 160);
            Item.headSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Ranged) += 0.06f;
            player.GetCritChance(DamageClass.Ranged) += 4f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<StalkerJerkin>() &&
            legs.type == ModContent.ItemType<StalkerLeggings>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "Your arrows hit your prey 10% harder, and every arrow that strikes it fills 50% more Concentration";

            var archer = player.GetModPlayer<ArcherPlayer>();

            if (!archer.IsActiveArcher())
            {
                return;
            }

            archer.AccPreyBonus += 0.10f;
            archer.AccPreyFocusMult += 0.50f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<HuntersGarbHood>(1)
                .AddRecipeGroup("EterniaAdamantite", 7)
                .AddIngredient(ItemID.SoulofNight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class StalkerJerkin : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/StalkerJerkin";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 11, rare: ItemRarityID.Pink, valueSilver: 210);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Ranged) += 0.08f;
            player.GetCritChance(DamageClass.Ranged) += 4f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<HuntersGarbChest>(1)
                .AddRecipeGroup("EterniaAdamantite", 10)
                .AddIngredient(ItemID.SoulofNight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class StalkerLeggings : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/StalkerLeggings";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 8, rare: ItemRarityID.Pink, valueSilver: 160);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Ranged) += 4f;
            player.moveSpeed += 0.08f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<HuntersGarbLeggings>(1)
                .AddRecipeGroup("EterniaAdamantite", 8)
                .AddIngredient(ItemID.SoulofNight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

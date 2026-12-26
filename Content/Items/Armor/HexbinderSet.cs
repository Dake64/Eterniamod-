using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // EARLY HARDMODE -- CURSED MAGE (the climb). The first rung of the ladder, from the first
    // bars the Wall of Flesh opens: it does not touch the Burst at all, it makes the CLIMB -- after
    // a Burst the Corruption comes back a fifth faster, and the energy comes back faster, which is
    // the half of the loop a freshly promoted Cursed Mage lives in (the Burst needs 25 and rests
    // ten seconds). Every cast built a fifth more Corruption until 2026-09-30, when the weapons
    // stopped building any. Manaweave's place in the Infinity Mage's ladder, for the curse.
    //
    // Inert for any other class -- the pieces' own bonuses are plain Mage power, as every
    // ladder's are; only the set bonus is the subclass's, and it gates on being one.
    // A crooked witch's hat, not the Mage's wizard hat: the hex-caster, not the scholar.
    [AutoloadEquip(EquipType.Head)]
    public class HexbinderHat : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/HexbinderHat";

        // A hat, not a hood: the hair shows under the brim, the way vanilla draws its hats.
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
            player.GetDamage(DamageClass.Magic) += 0.06f;
            player.GetCritChance(DamageClass.Magic) += 4f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs) =>
            body.type == ModContent.ItemType<HexbinderRobe>() &&
            legs.type == ModContent.ItemType<HexbinderLeggings>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "After a Cursed Burst your Corruption comes back 20% faster, and you regain 1 more Cursed Energy a second";

            var cursed = player.GetModPlayer<CursedMagePlayer>();

            if (!cursed.IsActiveCursedMage())
            {
                return;
            }

            cursed.AccRegrowSpeed += 0.20f;
            cursed.AccEnergyRegen += 1;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<RitualistHood>(1)
                .AddRecipeGroup("EterniaAdamantite", 7)
                .AddIngredient(ItemID.SoulofNight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class HexbinderRobe : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/HexbinderRobe";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 11, rare: ItemRarityID.Pink, valueSilver: 210);
            Item.bodySlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Magic) += 0.09f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<RitualistRobe>(1)
                .AddRecipeGroup("EterniaAdamantite", 10)
                .AddIngredient(ItemID.SoulofNight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class HexbinderLeggings : MageArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/HexbinderLeggings";

        public override void SetDefaults()
        {
            SetArmorDefaults(defense: 8, rare: ItemRarityID.Pink, valueSilver: 160);
            Item.legSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
        }

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Magic) += 5f;
            player.moveSpeed += 0.06f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<RitualistLeggings>(1)
                .AddRecipeGroup("EterniaAdamantite", 8)
                .AddIngredient(ItemID.SoulofNight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}

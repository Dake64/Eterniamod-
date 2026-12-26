using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Armor
{
    // EARLY HARDMODE -- GUNSLINGER (the sight), the first rung of the ladder (2026-10-07, the
    // Gunslinger pass), from the first bars the Wall of Flesh opens. A freshly promoted Gunslinger's
    // craft starts at SEEING the weak points, so this set is THE SIGHT: the points look bigger to your
    // bullets, and every verb they do lasts longer. Stalker's place in the Archer's ladder.
    //
    // Inert for any other class -- the pieces' own bonuses are plain Ranger power, as every
    // ladder's are; only the set bonus is the subclass's, and it gates on being one.
    // A crimson frock coat laced in silver, its tails hanging behind, wrapped boots, and a tricorne
    // cocked into two points: the duel, not the trail (the Rig) or the law (the Marshal).
    [AutoloadEquip(EquipType.Head)]
    public class DuelistTricorne : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/DuelistTricorne";

        // A hat: the hair shows below it, the way vanilla draws its hats.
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
            body.type == ModContent.ItemType<DuelistCoat>() &&
            legs.type == ModContent.ItemType<DuelistBoots>();

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "Weak points look 20% bigger to your bullets, and every verb they do lasts 20% longer";

            var gunslinger = player.GetModPlayer<GunslingerPlayer>();

            if (!gunslinger.IsActiveGunslinger())
            {
                return;
            }

            gunslinger.AccRadiusMult += 0.20f;
            gunslinger.AccEffectMult += 0.20f;
        }

        public override void AddRecipes() =>
            CreateRecipe()
                .AddIngredient<HuntersGarbHood>(1)
                .AddRecipeGroup("EterniaAdamantite", 7)
                .AddIngredient(ItemID.SoulofLight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Body)]
    public class DuelistCoat : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/DuelistCoat";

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
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }

    [AutoloadEquip(EquipType.Legs)]
    public class DuelistBoots : RangerArmor
    {
        public override string Texture => "ETERNIA/Content/Items/Armor/DuelistBoots";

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
                .AddIngredient(ItemID.SoulofLight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
    }
}
